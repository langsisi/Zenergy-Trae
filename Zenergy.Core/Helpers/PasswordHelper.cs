using System;
using System.Security.Cryptography;
using System.Text;

namespace Zenergy.Core.Helpers
{
    /// <summary>
    /// 密码加密工具类
    /// 提供密码的加密和验证功能
    /// </summary>
    public static class PasswordHelper
    {
        /// <summary>
        /// 生成随机盐值
        /// </summary>
        /// <param name="size">盐值大小（字节）</param>
        /// <returns>生成的盐值</returns>
        private static byte[] GenerateSalt(int size = 16)
        {
            using var rng = new RNGCryptoServiceProvider();
            var salt = new byte[size];
            rng.GetBytes(salt);
            return salt;
        }

        /// <summary>
        /// 将密码加密为哈希值
        /// </summary>
        /// <param name="password">原始密码</param>
        /// <returns>加密后的密码（包含盐值）</returns>
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                throw new ArgumentNullException(nameof(password));
            }

            // 生成盐值
            var salt = GenerateSalt();

            // 使用盐值和密码生成哈希
            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256);
            var hash = pbkdf2.GetBytes(32);

            // 将盐值和哈希值组合成一个字符串
            var hashBytes = new byte[48];
            Array.Copy(salt, 0, hashBytes, 0, 16);
            Array.Copy(hash, 0, hashBytes, 16, 32);

            // 转换为Base64字符串返回
            return Convert.ToBase64String(hashBytes);
        }

        /// <summary>
        /// 验证密码是否正确
        /// </summary>
        /// <param name="password">原始密码</param>
        /// <param name="hashedPassword">加密后的密码（包含盐值）</param>
        /// <returns>密码是否正确</returns>
        public static bool VerifyPassword(string password, string hashedPassword)
        {
            if (string.IsNullOrEmpty(password))
            {
                throw new ArgumentNullException(nameof(password));
            }

            if (string.IsNullOrEmpty(hashedPassword))
            {
                throw new ArgumentNullException(nameof(hashedPassword));
            }

            // 检查hashedPassword是否是有效的Base64字符串
            if (!IsValidBase64String(hashedPassword))
            {
                // 如果不是有效的Base64字符串，可能是明文密码，直接比较
                return password == hashedPassword;
            }

            // 将加密后的密码转换为字节数组
            var hashBytes = Convert.FromBase64String(hashedPassword);

            // 检查hashBytes数组长度是否足够
            if (hashBytes.Length < 48)
            {
                // 如果长度不足，可能是明文密码或Base64编码的明文密码，尝试解码后比较
                try
                {
                    // 尝试将Base64字符串解码为明文密码
                    var decodedPassword = Encoding.UTF8.GetString(hashBytes);
                    return password == decodedPassword;
                }
                catch
                {
                    // 如果解码失败，直接比较
                    return password == hashedPassword;
                }
            }

            // 提取盐值
            var salt = new byte[16];
            Array.Copy(hashBytes, 0, salt, 0, 16);

            // 使用相同的盐值和密码生成哈希
            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256);
            var hash = pbkdf2.GetBytes(32);

            // 比较生成的哈希值和存储的哈希值
            for (int i = 0; i < 32; i++)
            {
                if (hashBytes[i + 16] != hash[i])
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 检查字符串是否是有效的Base64字符串
        /// </summary>
        /// <param name="input">要检查的字符串</param>
        /// <returns>是否是有效的Base64字符串</returns>
        private static bool IsValidBase64String(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return false;
            }

            // Base64字符串长度必须是4的倍数
            if (input.Length % 4 != 0)
            {
                return false;
            }

            // 检查是否只包含Base64允许的字符
            foreach (char c in input)
            {
                if (!((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '+' || c == '/' || c == '='))
                {
                    return false;
                }
            }

            // 尝试解码，看是否会抛出异常
            try
            {
                Convert.FromBase64String(input);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}