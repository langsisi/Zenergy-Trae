using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;

namespace Zenergy.Core.Utilities.Asm
{
    // 定义插件接口
    public interface IPlugin
    {
        string Name { get; }
        string Version { get; }
        void Initialize();
        void Execute();
        void Cleanup();
    }

    // 特性标记插件
    [AttributeUsage(AttributeTargets.Class)]
    public class PluginAttribute : Attribute
    {
        public string Name { get; }
        public string Description { get; set; }

        public PluginAttribute(string name)
        {
            Name = name;
        }
    }

    // 插件加载器
    public class PluginLoader
    {
        private List<IPlugin> _plugins = new List<IPlugin>();

        public void LoadPlugins(string pluginsDirectory)
        {
            if (!Directory.Exists(pluginsDirectory))
            {
                Directory.CreateDirectory(pluginsDirectory);
                Console.WriteLine($"插件目录不存在，已创建: {pluginsDirectory}");
                return;
            }

            string[] dllFiles = Directory.GetFiles(pluginsDirectory, "*.dll");

            Console.WriteLine($"在目录 {pluginsDirectory} 中找到 {dllFiles.Length} 个DLL文件");

            foreach (string dllFile in dllFiles)
            {
                try
                {
                    Console.WriteLine($"\n加载插件: {Path.GetFileName(dllFile)}");

                    // 加载程序集
                    Assembly assembly = Assembly.LoadFrom(dllFile);

                    // 查找实现IPlugin接口的类型
                    var pluginTypes = assembly.GetTypes()
                        .Where(t => typeof(IPlugin).IsAssignableFrom(t) &&
                                    !t.IsInterface &&
                                    !t.IsAbstract)
                        .ToList();

                    Console.WriteLine($"找到 {pluginTypes.Count} 个插件实现");

                    foreach (Type pluginType in pluginTypes)
                    {
                        try
                        {
                            // 检查是否有Plugin特性
                            var pluginAttribute = pluginType.GetCustomAttribute<PluginAttribute>();
                            string pluginName = pluginAttribute?.Name ?? pluginType.Name;

                            Console.WriteLine($"  创建插件实例: {pluginName}");

                            // 创建实例
                            IPlugin plugin = (IPlugin)Activator.CreateInstance(pluginType);

                            // 初始化插件
                            plugin.Initialize();

                            _plugins.Add(plugin);
                            Console.WriteLine($"  ✓ 插件加载成功: {plugin.Name} v{plugin.Version}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"  ✗ 创建插件实例失败: {ex.Message}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  ✗ 加载DLL失败: {Path.GetFileName(dllFile)} - {ex.Message}");
                }
            }

            Console.WriteLine($"\n总共加载了 {_plugins.Count} 个插件");
        }

        public void ExecuteAllPlugins()
        {
            Console.WriteLine("\n=== 执行所有插件 ===");

            foreach (var plugin in _plugins)
            {
                try
                {
                    Console.WriteLine($"执行插件: {plugin.Name}");
                    plugin.Execute();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"执行插件 {plugin.Name} 失败: {ex.Message}");
                }
            }
        }

        public void CleanupAllPlugins()
        {
            Console.WriteLine("\n=== 清理所有插件 ===");

            foreach (var plugin in _plugins)
            {
                try
                {
                    plugin.Cleanup();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"清理插件 {plugin.Name} 失败: {ex.Message}");
                }
            }
        }
    }
}
