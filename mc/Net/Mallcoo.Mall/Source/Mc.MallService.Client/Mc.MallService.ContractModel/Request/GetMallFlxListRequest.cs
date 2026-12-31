using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.Request
{
    /// <summary>
    /// 获取商场列表请求参数
    /// </summary>
    [DataContract]
    public class GetMallFlxListRequest : BasePageRequest
    {
        /// <summary>
        /// 集团ID集合
        /// </summary>
        [DataMember(Name = "groupIdList")]
        public List<long> GroupIDList { get; set; }

        /// <summary>
        /// 商场ID集合
        /// </summary>
        [DataMember(Name = "mallIdList")]
        public List<long> MallIDList { get; set; }

        /// <summary>
        ///查询状态
        /// </summary>
        [DataMember(Name = "statusList")]
        public List<int> StatusList { get; set; }

        /// <summary>
        ///所在城市
        /// </summary>
        [DataMember(Name = "city")]
        public string City { get; set; }

        /// <summary>
        ///关键字
        /// </summary>
        [DataMember(Name = "keywords")]
        public string Keywords { get; set; }

        /// <summary>
        ///自定义查询 key传字段，value传匹配值
        /// </summary>
        [DataMember(Name = "customQuery")]
        public Dictionary<string, object> CustomQuery { get; set; }

        /// <summary>
        ///自定义字段
        /// </summary>
        [DataMember(Name = "fields")]
        public List<string> Fields { get; set; }

        /// <summary>
        ///字段查询类型 1：Include  2：ExClude
        /// </summary>
        [DataMember(Name = "fieldCludeType")]
        public int FieldCludeType { get; set; }
    }
}
