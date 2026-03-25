using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Zenergy.Core.Extensions.Asm
{
    public static class TypeInspector
    {
        // 获取程序集中的所有类型
        public static Type[] GetAllTypesInAssembly(this Assembly assembly)
        {
            return assembly.GetTypes().ToArray();
        }

        /// <summary>
        /// 获取继承与基类的类型
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="assembly"></param>
        /// <returns></returns>
        public static Type [] GetAllTypesInAssembly<TBaseType>(this Assembly assembly)
        {
             return  assembly.GetTypes().Where(x=>x.BaseType==typeof(TBaseType)).ToArray();
        }

        // 获取特定类型的类
        public static  List<Type> GetClassesByBaseType(this Assembly assembly, Type baseType)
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
        public static List<Type> GetClassesWithAttribute<TAttribute>(this Assembly assembly) where TAttribute : Attribute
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
