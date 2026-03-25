using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Zenergy.Core.Utilities.Asm
{
    public class TypeInspector
    {
        // 获取程序集中的所有类型
        public void GetAllTypesInAssembly(Assembly assembly)
        {
            Console.WriteLine($"=== 程序集 {assembly.FullName} 中的类型 ===");

            try
            {
                Type[] types = assembly.GetTypes();

                foreach (Type type in types)
                {
                    Console.WriteLine($"类型: {type.FullName}");
                    Console.WriteLine($"命名空间: {type.Namespace}");
                    Console.WriteLine($"是否是类: {type.IsClass}");
                    Console.WriteLine($"是否是接口: {type.IsInterface}");
                    Console.WriteLine($"是否是抽象类: {type.IsAbstract}");
                    Console.WriteLine($"是否是值类型: {type.IsValueType}");
                    Console.WriteLine($"基类: {type.BaseType?.FullName ?? "无"}");
                    Console.WriteLine("---");
                }

                Console.WriteLine($"总共 {types.Length} 个类型");
            }
            catch (ReflectionTypeLoadException ex)
            {
                Console.WriteLine($"加载类型时发生异常: {ex.Message}");
                foreach (var loaderException in ex.LoaderExceptions)
                {
                    Console.WriteLine($"  加载异常: {loaderException?.Message}");
                }
            }
        }

        // 获取特定类型的类
        public List<Type> GetClassesByBaseType(Assembly assembly, Type baseType)
        {
            var result = new List<Type>();

            try
            {
                Type[] types = assembly.GetTypes();

                foreach (Type type in types)
                {
                    if (type.IsClass &&
                        !type.IsAbstract &&
                        baseType.IsAssignableFrom(type))
                    {
                        result.Add(type);
                    }
                }
            }
            catch (ReflectionTypeLoadException ex)
            {
                Console.WriteLine($"错误: {ex.Message}");
            }

            return result;
        }

        // 获取带有特定特性的类
        public List<Type> GetClassesWithAttribute<TAttribute>(Assembly assembly) where TAttribute : Attribute
        {
            var result = new List<Type>();

            try
            {
                Type[] types = assembly.GetTypes();

                foreach (Type type in types)
                {
                    if (type.IsClass &&
                        !type.IsAbstract &&
                        type.GetCustomAttribute<TAttribute>() != null)
                    {
                        result.Add(type);
                    }
                }
            }
            catch (ReflectionTypeLoadException ex)
            {
                Console.WriteLine($"错误: {ex.Message}");
            }

            return result;
        }
    }
}
