using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Zenergy.Core.Utilities.Asm
{
    public class DynamicTypeLoader
    {
        // 动态创建实例
        public object CreateInstance(Assembly assembly, string typeName, params object[] args)
        {
            try
            {
                Type type = assembly.GetType(typeName);
                if (type == null)
                {
                    Console.WriteLine($"类型 {typeName} 未找到");
                    return null;
                }

                object instance = Activator.CreateInstance(type, args);
                Console.WriteLine($"成功创建实例: {typeName}");
                return instance;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"创建实例失败: {ex.Message}");
                return null;
            }
        }

        // 调用方法
        public object InvokeMethod(object instance, string methodName, params object[] parameters)
        {
            try
            {
                Type type = instance.GetType();
                MethodInfo method = type.GetMethod(methodName);

                if (method == null)
                {
                    Console.WriteLine($"方法 {methodName} 未找到");
                    return null;
                }

                object result = method.Invoke(instance, parameters);
                Console.WriteLine($"成功调用方法: {methodName}");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"调用方法失败: {ex.Message}");
                return null;
            }
        }

        // 获取/设置属性值
        public object GetPropertyValue(object instance, string propertyName)
        {
            try
            {
                Type type = instance.GetType();
                PropertyInfo property = type.GetProperty(propertyName);

                if (property == null)
                {
                    Console.WriteLine($"属性 {propertyName} 未找到");
                    return null;
                }

                object value = property.GetValue(instance);
                Console.WriteLine($"获取属性 {propertyName} = {value}");
                return value;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取属性失败: {ex.Message}");
                return null;
            }
        }

        public void SetPropertyValue(object instance, string propertyName, object value)
        {
            try
            {
                Type type = instance.GetType();
                PropertyInfo property = type.GetProperty(propertyName);

                if (property == null)
                {
                    Console.WriteLine($"属性 {propertyName} 未找到");
                    return;
                }

                if (!property.CanWrite)
                {
                    Console.WriteLine($"属性 {propertyName} 不可写");
                    return;
                }

                property.SetValue(instance, value);
                Console.WriteLine($"设置属性 {propertyName} = {value}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"设置属性失败: {ex.Message}");
            }
        }
    }
}
