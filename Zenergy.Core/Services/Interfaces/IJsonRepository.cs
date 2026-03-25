using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zenergy.Entity.DomainModels;

namespace Zenergy.Core.Services.Interfaces
{
    /// <summary>
    /// JSON 数据仓储接口
    /// 提供对 JSON 文件数据的增删改查操作
    /// </summary>
    /// <typeparam name="TEntity">实体类型，必须继承自 JsonEntityBase</typeparam>
    public interface IJsonRepository<TEntity> where TEntity : JsonEntityBase
    {
        /// <summary>
        /// 异步保存数据到文件
        /// </summary>
        /// <returns>异步任务</returns>
        Task SaveDataAsync();

        /// <summary>
        /// 创建新的实体
        /// </summary>
        /// <param name="entity">要创建的实体</param>
        /// <returns>创建后的实体</returns>
        TEntity Create(TEntity entity);

        /// <summary>
        /// 异步创建新的实体
        /// </summary>
        /// <param name="entity">要创建的实体</param>
        /// <returns>创建后的实体</returns>
        Task<TEntity> CreateAsync(TEntity entity);

        /// <summary>
        /// 批量创建实体
        /// </summary>
        /// <param name="entities">要创建的实体集合</param>
        /// <returns>创建后的实体集合</returns>
        ObservableCollection<TEntity> CreateRange(ObservableCollection<TEntity> entities);

        /// <summary>
        /// 根据ID获取实体
        /// </summary>
        /// <param name="id">实体ID</param>
        /// <returns>找到的实体，如果不存在则返回null</returns>
        public TEntity GetById(string id);

        /// <summary>
        /// 获取所有实体（不包含已删除的）
        /// </summary>
        /// <returns>实体集合</returns>
        public ObservableCollection<TEntity> GetAll();

        /// <summary>
        /// 分页获取实体
        /// </summary>
        /// <param name="pageIndex">页码（从0开始）</param>
        /// <param name="pageSize">每页大小</param>
        /// <param name="predicate">过滤条件（可选）</param>
        /// <returns>实体集合和总记录数</returns>
        (ObservableCollection<TEntity> Data, int TotalCount) GetPaged(int pageIndex, int pageSize,
           Func<TEntity, bool> predicate = null);

        /// <summary>
        /// 根据条件查询实体集合
        /// </summary>
        /// <param name="predicate">查询条件</param>
        /// <returns>符合条件的实体集合</returns>
        ObservableCollection<TEntity> Find(Func<TEntity, bool> predicate);

        /// <summary>
        /// 根据条件查询单个实体
        /// </summary>
        /// <param name="predicate">查询条件</param>
        /// <returns>符合条件的第一个实体，如果不存在则返回null</returns>
        TEntity FirstOrDefault(Func<TEntity, bool> predicate);

        /// <summary>
        /// 更新实体
        /// </summary>
        /// <param name="entity">要更新的实体</param>
        /// <returns>更新是否成功</returns>
        bool Update(TEntity entity);

        /// <summary>
        /// 异步更新实体
        /// </summary>
        /// <param name="entity">要更新的实体</param>
        /// <returns>更新是否成功</returns>
        Task<bool> UpdateAsync(TEntity entity);

        /// <summary>
        /// 部分更新实体
        /// </summary>
        /// <param name="id">实体ID</param>
        /// <param name="updateAction">更新操作</param>
        /// <returns>更新是否成功</returns>
        public bool UpdatePartial(string id, Action<TEntity> updateAction);

        /// <summary>
        /// 软删除实体（标记为已删除）
        /// </summary>
        /// <param name="id">实体ID</param>
        /// <returns>删除是否成功</returns>
        public bool SoftDelete(string id);

        /// <summary>
        /// 硬删除实体（从文件中彻底删除）
        /// </summary>
        /// <param name="id">实体ID</param>
        /// <returns>删除是否成功</returns>
        public bool HardDelete(string id);

        /// <summary>
        /// 批量删除实体
        /// </summary>
        /// <param name="predicate">删除条件</param>
        /// <param name="softDelete">是否软删除，默认为true</param>
        /// <returns>删除的记录数</returns>
        public int DeleteRange(Func<TEntity, bool> predicate, bool softDelete = true);

        /// <summary>
        /// 检查指定ID的实体是否存在
        /// </summary>
        /// <param name="id">实体ID</param>
        /// <returns>是否存在</returns>
        public bool Exists(string id);

        /// <summary>
        /// 检查符合条件的实体是否存在
        /// </summary>
        /// <param name="predicate">查询条件</param>
        /// <returns>是否存在</returns>
        public bool Exists(Func<TEntity, bool> predicate);

        /// <summary>
        /// 获取实体总数
        /// </summary>
        /// <returns>实体总数</returns>
        int Count();

        /// <summary>
        /// 获取符合条件的实体数量
        /// </summary>
        /// <param name="predicate">查询条件</param>
        /// <returns>符合条件的实体数量</returns>
        int Count(Func<TEntity, bool> predicate);

        /// <summary>
        /// 清空所有数据
        /// </summary>
        void Clear();

        /// <summary>
        /// 获取JSON文件信息
        /// </summary>
        /// <returns>文件信息对象</returns>
        FileInfo GetFileInfo();
    }
}