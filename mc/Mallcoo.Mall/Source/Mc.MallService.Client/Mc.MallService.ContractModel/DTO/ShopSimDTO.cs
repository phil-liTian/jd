using Mc.MallService.Code;
using Mc.MallService.ContractModel.Pojo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.DTO
{
    /// <summary>
    /// 商家简单信息
    /// </summary>
    [DataContract]
    public class ShopSimDTO
    {
        /// <summary>
        /// 商家ID
        /// </summary>
        [DataMember(Name = "id")]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        [DataMember(Name = "name")]
        public string Name { get; set; }

        /// <summary>
        /// 主数据系统项目id
        /// </summary>
        [DataMember(Name = "mallId")]
        public long MallId { get; set; }

        /// <summary>
        /// 商户类型：1普通,2餐饮,3影院,4KTV,5冰场
        /// </summary>
        [DataMember(Name = "shopType")]
        public ShopType ShopType { get; set; }

        /// <summary>
        /// ShopCode(Crm)
        /// </summary>
        [DataMember(Name = "shopCode")]
        public string ShopCode { get; set; }

        /// <summary>
        /// Logo
        /// </summary>
        [DataMember(Name = "logo")]
        public string Logo { get; set; }

        /// <summary>
        /// 营业状态：营业中|1，停止营业|2，装修中|3,即将开业|4
        /// </summary>
        [DataMember(Name = "opStatus")]
        public int OpStatus { get; set; }

        /// <summary>
        /// 删除|-1,冻结|0,正常|1
        /// </summary>
        [DataMember(Name = "status")]
        public Status Status { get; set; }

        /// <summary>
        /// 是否下架
        /// </summary>
        [DataMember(Name = "shelfOff")]
        public bool ShelfOff { get; set; }

        /// <summary>
        /// 商户模式：实体商户|1，虚拟商户|2
        /// </summary>
        [DataMember(Name = "shopMode")]
        public ShopMode ShopMode { get; set; }
        
        /// <summary>
        /// 主数据系统商家id
        /// </summary>
        [DataMember(Name = "mainId")]
        public string MainId { get; set; }
    }
}
