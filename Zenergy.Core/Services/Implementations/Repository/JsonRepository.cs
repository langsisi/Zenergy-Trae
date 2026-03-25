using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Zenergy.Core.Services.Interfaces;
using Zenergy.Core.UserManage;
using Zenergy.Entity.DomainModels;

namespace Zenergy.Core.Services.Implementations.Repository
{
    /// <summary>
    /// JSON 数据仓储实现类
    /// 提供对 JSON 文件数据的增删改查操作
    /// </summary>
    /// <typeparam name="T">实体类型，必须继承自 JsonEntityBase</typeparam>
    /// <remarks>
    /// 功能特性：
    /// 1. 线程安全：使用锁机制确保数据一致性
    /// 2. 软删除：支持标记删除而非物理删除
    /// 3. 审计字段：自动记录创建者和修改者信息
    /// 4. 数据备份：文件损坏时自动备份
    /// 5. 原子写入：使用临时文件确保数据安全
    /// </remarks>
    public class JsonRepository<T> : IJsonRepository<T> where T : JsonEntityBase
    {
        private readonly string _filePath;
        private ObservableCollection<T> _data = new();
        private bool _isDirty = false;
        private readonly JsonSerializerSettings _settings;
        private readonly object _lock = new();

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <remarks>
        /// 文件路径格式：data/{实体名称}.json
        /// </remarks>
        public JsonRepository()
        {
            // 设置文件路径
            _filePath  = "data/" + typeof(T).Name + ".json";

            // 配置JSON序列化选项
            _settings = new JsonSerializerSettings
            {
                Formatting = Formatting.Indented,
                NullValueHandling = NullValueHandling.Ignore,
                DefaultValueHandling = DefaultValueHandling.Populate,
                DateFormatString = "yyyy-MM-dd HH:mm:ss"
            };

            // 加载数据
            LoadData();
        }

        /// <summary>
        /// 从文件加载数据
        /// </summary>
        /// <remarks>
        /// 如果文件不存在，创建空集合
        /// 如果文件损坏，自动备份并创建空集合
        /// </remarks>
        private void LoadData()
        {
            lock (_lock)
            {
                if (!File.Exists(_filePath))
                {
                    _data = new ObservableCollection<T>();
                    return;
                }

                try
                {
                    string json = File.ReadAllText(_filePath, Encoding.UTF8);
                    if (!string.IsNullOrWhiteSpace(json))
                    {
                        _data = JsonConvert.DeserializeObject<ObservableCollection<T>>(json, _settings)
                            ?? new ObservableCollection<T>();
                    }
                }
                catch (Exception ex)
                {
                    // 备份损坏的文件
                    BackupCorruptedFile();
                    _data = new ObservableCollection<T>();
                    throw new JsonException($"加载JSON文件失败: {ex.Message}", ex);
                }
            }
        }

        /// <summary>
        /// 保存数据到文件
        /// </summary>
        /// <exception cref="IOException">保存失败时抛出</exception>
        /// <remarks>
        /// 使用临时文件 + 原子替换的方式确保数据安全
        /// </remarks>
        private void SaveData()
        {
            lock (_lock)
            {
                try
                {
                    string json = JsonConvert.SerializeObject(_data, _settings);
                    string directory = Path.GetDirectoryName(_filePath);

                    if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                    {
                        Directory.CreateDirectory(directory);
                    }

                    // 先写入临时文件，再替换，确保数据安全
                    string tempFile = _filePath + ".tmp";
                    File.WriteAllText(tempFile, json, Encoding.UTF8);

                    if (File.Exists(_filePath))
                    {
                        File.Replace(tempFile, _filePath, _filePath + ".bak", true);
                    }
                    else
                    {
                        File.Move(tempFile, _filePath);
                    }

                    _isDirty = false;
                }
                catch (Exception ex)
                {
                    throw new IOException($"保存JSON文件失败: {ex.Message}", ex);
                }
            }
        }

        /// <summary>
        /// 异步保存数据
        /// </summary>
        /// <returns>异步任务</returns>
        public async Task SaveDataAsync()
        {
            await Task.Run(() => SaveData());
        }

        /// <summary>
        /// 备份损坏的文件
        /// </summary>
        /// <remarks>
        /// 备份文件名格式：{原文件名}.corrupted.{时间戳}.bak
        /// </remarks>
        private void BackupCorruptedFile()
        {
            if (File.Exists(_filePath))
            {
                string backupPath = $"{_filePath}.corrupted.{DateTime.Now:yyyyMMddHHmmss}.bak";
                File.Copy(_filePath, backupPath, true);
            }
        }

        /// <summary>
        /// 创建新的实体
        /// </summary>
        /// <param name="entity">要创建的实体</param>
        /// <returns>创建后的实体</returns>
        /// <exception cref="ArgumentNullException">entity 为 null 时抛出</exception>
        /// <remarks>
        /// 自动设置：
        /// - Id（如果为空）
        /// - Creator
        /// - CreateDate
        /// - Modifier
        /// - ModifyDate
        /// </remarks>
        public T Create(T entity)
        {
            if (entity == null)                
                throw new ArgumentNullException(nameof(entity));

            if (string.IsNullOrEmpty(entity.Id))
                entity.Id = Guid.NewGuid().ToString();
            entity.Creator = UserContext.UserInfo.UserName;
            entity.CreateDate = DateTime.Now;
            entity.Modifier = UserContext.UserInfo.UserName;
            entity.ModifyDate = DateTime.Now;


            lock (_lock)
            {
                _data.Add(entity);
                _isDirty = true;
            }

            SaveData();
            return entity;
        }

        /// <summary>
        /// 异步创建新的实体
        /// </summary>
        /// <param name="entity">要创建的实体</param>
        /// <returns>创建后的实体</returns>
        public async Task<T> CreateAsync(T entity)
        {
            return await Task.Run(() => Create(entity));
        }

        /// <summary>
        /// 批量创建实体
        /// </summary>
        /// <param name="entities">要创建的实体集合</param>
        /// <returns>创建后的实体集合</returns>
        public ObservableCollection<T> CreateRange(ObservableCollection<T> entities)
        {
            var result = new ObservableCollection<T>();

            foreach (var entity in entities)
            {
                result.Add(Create(entity));
            }

            return result;
        }

        /// <summary>
        /// 根据ID获取实体
        /// </summary>
        /// <param name="id">实体ID</param>
        /// <returns>找到的实体，如果不存在则返回null</returns>
        public T GetById(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;

            lock (_lock)
            {
                return _data.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
            }
        }

        /// <summary>
        /// 获取所有实体（不包含已删除的）
        /// </summary>
        /// <returns>实体集合</returns>
        public ObservableCollection<T> GetAll()
        {
            lock (_lock)
            {
                return new ObservableCollection<T>( _data.Where(x => !x.IsDeleted));
            }
        }

        /// <summary>
        /// 分页获取实体
        /// </summary>
        /// <param name="pageIndex">页码（从1开始）</param>
        /// <param name="pageSize">每页大小</param>
        /// <param name="predicate">过滤条件（可选）</param>
        /// <returns>实体集合和总记录数</returns>
        public (ObservableCollection<T> Data, int TotalCount) GetPaged(int pageIndex, int pageSize,
            Func<T, bool> predicate = null)
        {
            lock (_lock)
            {
                var query = new ObservableCollection<T>( _data.Where(x => !x.IsDeleted));

                if (predicate != null)
                    query = new ObservableCollection<T>(query.Where(predicate));

                int totalCount = query.Count();
                var data = query
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize);

                return  (new ObservableCollection<T>(data), totalCount);
            }
        }

        /// <summary>
        /// 根据条件查询实体集合
        /// </summary>
        /// <param name="predicate">查询条件</param>
        /// <returns>符合条件的实体集合</returns>
        public ObservableCollection<T> Find(Func<T, bool> predicate)
        {
            lock (_lock)
            {
                return new ObservableCollection<T>( _data.Where(x => !x.IsDeleted).Where(predicate));
            }
        }

        /// <summary>
        /// 获取指定字段的所有值
        /// </summary>
        /// <param name="fieldName">字段名称</param>
        /// <returns>字段值列表</returns>
        /// <remarks>
        /// 用于下拉框数据关联实现数据关系绑定
        /// </remarks>
        public List<string> FindField(string fieldName)
        {

            // 构建表达式：x => x.FieldName
            var parameter = Expression.Parameter(typeof(T), "x");
            var property = Expression.Property(parameter, fieldName);
            var lambda = Expression.Lambda(property, parameter);

            // 调用Select方法
            var selectMethod = typeof(Queryable).GetMethods()
                .First(m => m.Name == "Select" && m.GetParameters().Length == 2)
                .MakeGenericMethod(typeof(T), typeof(string));

            // 先获取所有数据
            var allData = Find(x => true).AsQueryable();

            // 调用Select
            var selectedData = (IQueryable<string>)selectMethod.Invoke(null, new object[] { allData, lambda });

            return selectedData.ToList();
        }

        /// <summary>
        /// 根据条件查询单个实体
        /// </summary>
        /// <param name="predicate">查询条件</param>
        /// <returns>符合条件的第一个实体，如果不存在则返回null</returns>
        public T FirstOrDefault(Func<T, bool> predicate)
        {
            lock (_lock)
            {
                return _data.Where(x => !x.IsDeleted).FirstOrDefault(predicate);
            }
        }

        /// <summary>
        /// 更新实体
        /// </summary>
        /// <param name="entity">要更新的实体</param>
        /// <returns>更新是否成功</returns>
        /// <remarks>
        /// 自动保留创建时间和创建者信息
        /// 自动更新修改时间和修改者信息
        /// </remarks>
        public bool Update(T entity)
        {
            if (entity == null || string.IsNullOrEmpty(entity.Id))
                return false;

            lock (_lock)
            {
                var existing = _data.FirstOrDefault(x => x.Id == entity.Id && !x.IsDeleted);
                if (existing == null)
                    return false;

                // 保留创建时间
                entity.CreateDate = existing.CreateDate;
                entity.Creator = existing.Creator;
                entity.ModifyDate = DateTime.Now;
                entity.Modifier = UserContext.UserInfo.UserName;
                // 更新属性（排除ID）
                var index = _data.IndexOf(existing);
                _data[index] = entity;
                _isDirty = true;
            }

            SaveData();
            return true;
        }

        /// <summary>
        /// 异步更新实体
        /// </summary>
        /// <param name="entity">要更新的实体</param>
        /// <returns>更新是否成功</returns>
        public async Task<bool> UpdateAsync(T entity)
        {
            return await Task.Run(() => Update(entity));
        }

        /// <summary>
        /// 部分更新实体
        /// </summary>
        /// <param name="id">实体ID</param>
        /// <param name="updateAction">更新操作</param>
        /// <returns>更新是否成功</returns>
        public bool UpdatePartial(string id, Action<T> updateAction)
        {
            if (string.IsNullOrEmpty(id) || updateAction == null)
                return false;

            lock (_lock)
            {
                var entity = _data.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
                if (entity == null)
                    return false;

                updateAction(entity);
                entity.ModifyDate = DateTime.Now;
                _isDirty = true;
            }

            SaveData();
            return true;
        }

        /// <summary>
        /// 软删除实体（标记为已删除）
        /// </summary>
        /// <param name="id">实体ID</param>
        /// <returns>删除是否成功</returns>
        public bool SoftDelete(string id)
        {
            return UpdatePartial(id, entity =>
            {
                entity.IsDeleted = true;
                entity.ModifyDate = DateTime.Now;
            });
        }

        /// <summary>
        /// 硬删除实体（从文件中彻底删除）
        /// </summary>
        /// <param name="id">实体ID</param>
        /// <returns>删除是否成功</returns>
        public bool HardDelete(string id)
        {
            if (string.IsNullOrEmpty(id))
                return false;

            lock (_lock)
            {
                var entity = _data.FirstOrDefault(x => x.Id == id);
                if (entity == null)
                    return false;

                _data.Remove(entity);
                _isDirty = true;
            }

            SaveData();
            return true;
        }

        /// <summary>
        /// 批量删除实体（已废弃，请使用 DeleteRange(Func&lt;T, bool&gt;, bool)）
        /// </summary>
        /// <param name="TEntitys">要删除的实体集合</param>
        /// <returns>删除后的实体集合</returns>
        [Obsolete("请使用 DeleteRange(Func<T, bool>, bool) 方法")]
        public ObservableCollection<T> DeleteRange(List<T> TEntitys)
        {
            foreach (var entity in TEntitys) 
            {
                Update(entity);
                DeleteRange(x=>x.IsDeleted==true);
            }
            return Find(x=>1==1);
        }

        /// <summary>
        /// 批量删除实体
        /// </summary>
        /// <param name="predicate">删除条件</param>
        /// <param name="softDelete">是否软删除，默认为true</param>
        /// <returns>删除的记录数</returns>
        public int DeleteRange(Func<T, bool> predicate, bool softDelete = true)
        {
            int deletedCount = 0;

            lock (_lock)
            {
                var toDelete = _data.Where(predicate).ToList();

                foreach (var entity in toDelete)
                {
                    if (softDelete)
                    {
                        entity.IsDeleted = true;
                        entity.ModifyDate = DateTime.Now;
                    }
                    else
                    {
                        _data.Remove(entity);
                    }
                    deletedCount++;
                }

                if (deletedCount > 0)
                    _isDirty = true;
            }

            if (_isDirty)
                SaveData();

            return deletedCount;
        }

        /// <summary>
        /// 检查指定ID的实体是否存在
        /// </summary>
        /// <param name="id">实体ID</param>
        /// <returns>是否存在</returns>
        public bool Exists(string id)
        {
            lock (_lock)
            {
                return _data.Any(x => x.Id == id && !x.IsDeleted);
            }
        }

        /// <summary>
        /// 检查符合条件的实体是否存在
        /// </summary>
        /// <param name="predicate">查询条件</param>
        /// <returns>是否存在</returns>
        public bool Exists(Func<T, bool> predicate)
        {
            lock (_lock)
            {
                return _data.Any(x => !x.IsDeleted && predicate(x));
            }
        }

        /// <summary>
        /// 获取实体总数
        /// </summary>
        /// <returns>实体总数</returns>
        public int Count()
        {
            lock (_lock)
            {
                return _data.Count(x => !x.IsDeleted);
            }
        }

        /// <summary>
        /// 获取符合条件的实体数量
        /// </summary>
        /// <param name="predicate">查询条件</param>
        /// <returns>符合条件的实体数量</returns>
        public int Count(Func<T, bool> predicate)
        {
            lock (_lock)
            {
                return _data.Count(x => !x.IsDeleted && predicate(x));
            }
        }

        /// <summary>
        /// 清空所有数据
        /// </summary>
        public void Clear()
        {
            lock (_lock)
            {
                _data.Clear();
                _isDirty = true;
            }
            SaveData();
        }

        /// <summary>
        /// 获取JSON文件信息
        /// </summary>
        /// <returns>文件信息对象</returns>
        public FileInfo GetFileInfo()
        {
            return new FileInfo(_filePath);
        }
    }
}