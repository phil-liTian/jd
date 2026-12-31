using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.Request
{
    /// <summary>
    /// 获取商户列表请求参数
    /// </summary>
    [DataContract]
    public class GetShopFlxListRequest : BasePageRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        [DataMember(Name = "mallId")]
        public long MallID { get; set; }

        /// <summary>
        ///商户ID列表
        /// </summary>
        [DataMember(Name = "shopIdList")]
        public List<long> ShopIDList { get; set; }

        /// <summary>
        ///查询状态
        /// </summary>
        [DataMember(Name = "statusList")]
        public List<int> StatusList { get; set; }

        /// <summary>
        ///商户类型列表  1|普通商户，非餐饮影院ktv 2|餐饮  3|影院  4|KTV  5|冰场
        /// </summary>
        [DataMember(Name = "shopTypeList")]
        public List<int> ShopTypeList { get; set; }

        /// <summary>
        ///商户模式  1|实体商户， 2|虚拟商户
        /// </summary>
        [DataMember(Name = "shopModeList")]
        public List<int> ShopModeList { get; set; }

        /// <summary>
        ///下架状态
        /// </summary>
        [DataMember(Name = "shelfOff")]
        public bool? ShelfOff { get; set; }

        /// <summary>
        ///楼层ID
        /// </summary>
        [DataMember(Name = "floorId")]
        public int? FloorId { get; set; }

        /// <summary>
        ///街区ID
        /// </summary>
        [DataMember(Name = "blockId")]
        public int? BlockId { get; set; }

        /// <summary>
        ///一级业态ID
        /// </summary>
        [DataMember(Name = "commercialTypeId")]
        public int? CommercialTypeID { get; set; }

        /// <summary>
        ///关键字
        /// </summary>
        [DataMember(Name = "keywords")]
        public string Keywords { get; set; }

        /// <summary>
        ///自定义查询字段
        /// </summary>
        [DataMember(Name = "fields")]
        public List<string> Fields { get; set; }

        /// <summary>
        ///字段查询类型 1：Include  2：ExClude
        /// </summary>
        [DataMember(Name = "fieldCludeType")]
        public int? FieldCludeType { get; set; }
    }
}
