using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Zenergy.Core.Utilities.Asm
{
    public class MemberInspector
    {
        // 获取类型的所有成员
        public void InspectTypeMembers(Type type)
        {
            Console.WriteLine($"=== 类型 {type.FullName} 的成员 ===");

            // 获取所有公共方法
            MethodInfo[] methods = type.GetMethods(
                BindingFlags.Public |
                BindingFlags.Instance |
                BindingFlags.Static |
                BindingFlags.DeclaredOnly
            );

            Console.WriteLine($"\n公共方法 ({methods.Length} 个):");
            foreach (var method in methods)
            {
                Console.WriteLine($"  {GetMethodSignature(method)}");
            }

            // 获取所有属性
            PropertyInfo[] properties = type.GetProperties(
                BindingFlags.Public |
                BindingFlags.Instance |
                BindingFlags.Static
            );

            Console.WriteLine($"\n属性 ({properties.Length} 个):");
            foreach (var property in properties)
            {
                Console.WriteLine($"  {property.PropertyType.Name} {property.Name} " +
                                $"(可读: {property.CanRead}, 可写: {property.CanWrite})");
            }

            // 获取所有字段
            FieldInfo[] fields = type.GetFields(
                BindingFlags.Public |
                BindingFlags.Instance |
                BindingFlags.Static
            );

            Console.WriteLine($"\n字段 ({fields.Length} 个):");
            foreach (var field in fields)
            {
                Console.WriteLine($"  {field.FieldType.Name} {field.Name}");
            }
        }

        private string GetMethodSignature(MethodInfo method)
        {
            var parameters = method.GetParameters();
            var paramStrings = parameters.Select(p =>
                $"{p.ParameterType.Name} {p.Name}");

            return $"{method.ReturnType.Name} {method.Name}({string.Join(", ", paramStrings)})";
        }
    }
}
