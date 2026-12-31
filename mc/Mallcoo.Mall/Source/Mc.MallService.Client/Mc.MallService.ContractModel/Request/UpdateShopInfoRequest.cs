using Mc.MallService.Code;
using Mc.MallService.ContractModel.Pojo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.Request
{
    /// <summary>
    /// 更新商场信息请求参数
    /// </summary>
    [DataContract]
    public class UpdateShopInfoRequest : BaseRequest
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        [DataMember(Name = "mallId")]
        public long MallID { get; set; }

        /// <summary>
        /// 商家ID
        /// </summary>
        [DataMember(Name = "shopId")]
        public long ShopID { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>
        [DataMember(Name = "name")]
        public string Name { get; set; }

        /// <summary>
        /// 补充名称(门店名称)(别名)
        /// </summary>
        [DataMember(Name = "secondaryName")]
        public string SecondaryName { get; set; }

        /// <summary>
        /// 商家编号
        /// </summary>
        [DataMember(Name = "shopCode")]
        public string ShopCode { get; set; }

        /// <summary>
        /// 面积
        /// </summary>
        [DataMember(Name = "area")]
        public double? Area { get; set; }

        /// <summary>
        /// 快速查询号
        /// </summary>
        [DataMember(Name = "searchNum")]
        public string SearchNum { get; set; }

        /// <summary>
        /// 拼音
        /// </summary>
        [DataMember(Name = "pinYin")]
        public string PinYin { get; set; }

        /// <summary>
        /// 业态ID 一级
        /// </summary>
        [DataMember(Name = "commercialTypeId")]
        public int CommercialTypeId { get; set; }

        /// <summary>
        /// 业态名称 一级
        /// </summary>
        [DataMember(Name = "commercialTypeName")]
        public string CommercialTypeName { get; set; }

        /// <summary>
        /// 业态ID 二级
        /// </summary>
        [DataMember(Name = "subCommercialTypeId")]
        public int SubCommercialTypeId { get; set; }

        /// <summary>
        /// 业态名称 二级
        /// </summary>
        [DataMember(Name = "subCommercialTypeName")]
        public string SubCommercialTypeName { get; set; }

        /// <summary>
        /// 商家类型：1普通,2餐饮,3影院,4KTV,5冰场
        /// </summary>
        [DataMember(Name = "shopType")]
        public ShopType? ShopType { get; set; }

        /// <summary>
        /// 商家模式：实体商户|1，虚拟商户|2
        /// </summary>
        [DataMember(Name = "shopMode")]
        public ShopMode? ShopMode { get; set; }

        /// <summary>
        /// 商家状态
        /// </summary>
        [DataMember(Name = "status")]
        public Status? Status { get; set; }

        /// <summary>
        /// 商家电话列表
        /// </summary>
        [DataMember(Name = "TelphoneList")]
        public List<TelPhone> telphoneList { get; set; }

        /// <summary>
        /// 简介
        /// </summary>
        [DataMember(Name = "desc")]
        public string Desc { get; set; }

        /// <summary>
        /// 商家地址
        /// </summary>
        [DataMember(Name = "address")]
        public string Address { get; set; }

        /// <summary>
        /// 商家Logo
        /// </summary>
        [DataMember(Name = "logo")]
        public string Logo { get; set; }

        /// <summary>
        /// 商家、品牌宣传图片(头图)
        /// </summary>
        [DataMember(Name = "photo")]
        public string Photo { get; set; }

        /// <summary>
        /// 商家楼层列表
        /// </summary>
        [DataMember(Name = "shopFloorList")]
        public List<ShopFloor> ShopFloorList { get; set; }

        /// <summary>
        /// 营业时间
        /// </summary>
        [DataMember(Name = "businessHours")]
        public string BusinessHours { get; set; }

        /// <summary>
        /// 街区ID
        /// </summary>
        [DataMember(Name = "blockId")]
        public long BlockId { get; set; }

        /// <summary>
        /// 街区名称
        /// </summary>
        [DataMember(Name = "blockName")]
        public string BlockName { get; set; }

        /// <summary>
        /// 主数据系统商家id
        /// </summary>
        [DataMember(Name = "mainId")]
        public string MainID { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        [DataMember(Name = "updatorId")]
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        [DataMember(Name = "updator")]
        public string Updator { get; set; }
    }
}
