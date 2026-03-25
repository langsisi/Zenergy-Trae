using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Text;

namespace Zenergy.Core.BaseProvider
{
    /// <summary>
    /// 提供服务
    /// </summary>
    public static class Provider
    {
        public static IHost Host { get; set; }

    }
}
