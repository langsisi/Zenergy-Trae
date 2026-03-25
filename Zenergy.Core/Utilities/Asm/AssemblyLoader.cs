using System.Reflection;
using System.IO;

namespace Zenergy.Core.Utilities.Asm
{


    public class AssemblyLoader
    {
        // 方法1：加载指定路径的DLL
        public Assembly LoadAssemblyFromPath(string dllPath)
        {
            try
            {
                // 检查文件是否存在
                if (!File.Exists(dllPath))
                {
                    Console.WriteLine($"文件不存在: {dllPath}");
                    return null;
                }

                // 加载程序集
                Assembly assembly = Assembly.LoadFrom(dllPath);
                Console.WriteLine($"成功加载程序集: {assembly.FullName}");
                return assembly;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"加载程序集失败: {ex.Message}");
                return null;
            }
        }

        // 方法2：使用LoadFile（不会加载依赖项）
        public Assembly LoadAssemblyWithLoadFile(string dllPath)
        {
            try
            {
                Assembly assembly = Assembly.LoadFile(dllPath);
                Console.WriteLine($"使用LoadFile加载: {assembly.FullName}");
                return assembly;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"LoadFile失败: {ex.Message}");
                return null;
            }
        }

        // 方法3：使用Load（需要程序集名称）
        public static Assembly LoadAssemblyByName(string assemblyName)
        {
            try
            {
                Assembly assembly = Assembly.Load(assemblyName);
                
                Console.WriteLine($"使用Load加载: {assembly.FullName}");
                return assembly;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Load失败: {ex.Message}");
                return null;
            }
        }
    }
}
