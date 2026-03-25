using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Zenergy.Core.Utilities.Asm
{
    public static class ReflectionExtensions
    {
        // 判断类型是否具有特定特性
        public static bool HasAttribute<T>(this Type type) where T : Attribute
        {
            return type.GetCustomAttribute<T>() != null;
        }

        // 获取类型的友好名称
        public static string GetFriendlyName(this Type type)
        {
            if (!type.IsGenericType)
                return type.Name;

            string name = type.Name.Substring(0, type.Name.IndexOf('`'));
            var genericArgs = type.GetGenericArguments();

            return $"{name}<{string.Join(", ", genericArgs.Select(GetFriendlyName))}>";
        }

        // 安全地获取程序集类型
        public static Type[] SafeGetTypes(this Assembly assembly)
        {
            try
            {
                return assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                return ex.Types.Where(t => t != null).ToArray();
            }
        }

        // 获取程序集的信息
        public static string GetAssemblyInfo(this Assembly assembly)
        {
            var name = assembly.GetName();
            var attributes = assembly.GetCustomAttributes();

            var titleAttr = attributes.OfType<AssemblyTitleAttribute>().FirstOrDefault();
            var versionAttr = attributes.OfType<AssemblyVersionAttribute>().FirstOrDefault();
            var descriptionAttr = attributes.OfType<AssemblyDescriptionAttribute>().FirstOrDefault();

            return $"""
            {name.Name}
            版本: {name.Version}
            标题: {titleAttr?.Title ?? "N/A"}
            描述: {descriptionAttr?.Description ?? "N/A"}
            位置: {assembly.Location}
            """;
        }
    }
}
