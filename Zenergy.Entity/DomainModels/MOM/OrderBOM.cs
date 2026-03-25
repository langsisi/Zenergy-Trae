using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zenergy.Entity.DomainModels.MOM
{
    /// <summary>
    /// 工单BOM实体类
    /// </summary>
    public class OrderBOM
    {
        /// <summary>
        /// 序号
        /// </summary>
        public int Id { get; set; }
        
        /// <summary>
        /// 物料编码
        /// </summary>
        public string MaterialCode { get; set; }
        
        /// <summary>
        /// 物料名称
        /// </summary>
        public string MaterialName { get; set; }
        
        /// <summary>
        /// 理论数量
        /// </summary>
        public decimal TheoreticalQuantity { get; set; }
        
        /// <summary>
        /// 单位
        /// </summary>
        public string Unit { get; set; }
        
        /// <summary>
        /// 替代料标识
        /// </summary>
        public string AlternativeMaterialFlag { get; set; }
    
        public string State { get; set; }
    }
}