using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zenergy.Entity.DomainModels.MOM
{
    /// <summary>
    /// 当前上料批次实体类
    /// </summary>
    public class CurrentLoadBatch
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
        /// 物料类型代码
        /// </summary>
        public string MaterialTypeCode { get; set; }
        
        /// <summary>
        /// 物料标签
        /// </summary>
        public string MaterialLabel { get; set; }
        
        /// <summary>
        /// 上料机构
        /// </summary>
        public string LoadingMechanism { get; set; }
        
        /// <summary>
        /// 当前剩余数量
        /// </summary>
        public decimal CurrentRemainingQuantity { get; set; }
        
        /// <summary>
        /// 单位
        /// </summary>
        public string Unit { get; set; }
    }
}