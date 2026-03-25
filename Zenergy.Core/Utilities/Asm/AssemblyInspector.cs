using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Zenergy.Core.Utilities.Asm
{
    public static class AssemblyInspector
    {
        public static Assembly[] GetAllAssemblyInAssembly()
        {
            // 获取当前执行文件的目录
            string currentDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

            // 获取当前目录下Zenergy.的全部DLL文件
            string[] dllFiles = Directory.GetFiles(currentDirectory, "*.dll").Where(x => x.Split('\\')[x.Split('\\').Length - 1].Contains("Zenergy.")).ToArray();
            //通过名称加载全部程序集
            List<Assembly> assemblies = new List<Assembly>();
            foreach (string dllFile in dllFiles)
            {
                try
                {
                    Assembly assembly = Assembly.LoadFrom(dllFile);
                    assemblies.Add(assembly);
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
            return assemblies.ToArray();
        }
    }
}
