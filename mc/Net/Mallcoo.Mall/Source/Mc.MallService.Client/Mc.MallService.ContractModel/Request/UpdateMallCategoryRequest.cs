using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.Request
{
    /// <summary>
    /// 查询商场业态请求参数
    /// </summary>
    [DataContract]
    public class UpdateMallCategoryRequest : BaseRequest
    {
        /// <summary>
        /// 业态ID
        /// </summary>
        [DataMember(Name = "id")]
        public int ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        [DataMember(Name = "mallId")]
        public long MallID { get; set; }

        /// <summary>
        ///名称
        /// </summary>
        [DataMember(Name = "name")]
        public string Name { get; set; }

        /// <summary>
        ///排序
        /// </summary>
        [DataMember(Name = "order")]
        public int? Order { get; set; }

        /// <summary>
        ///图标
        /// </summary>
        [DataMember(Name = "icon")]
        public string Icon { get; set; }

        /// <summary>
        ///层级
        /// </summary>
        [DataMember(Name = "categoryType")]
        public int? CategoryType { get; set; }

        /// <summary>
        ///记录更新者id
        /// </summary>
        [DataMember(Name = "updatorId")]
        public long? UpdatorID { get; set; }

        /// <summary>
        ///记录更新者用户名
        /// </summary>
        [DataMember(Name = "updator")]
        public string Updator { get; set; }
    }
}
