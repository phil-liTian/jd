using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.Request
{
    /// <summary>
    /// 新增商场业态请求
    /// </summary>
    [DataContract]
    public class AddMallCategoryRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        [DataMember(Name = "mallId")]
        public long MallId { get; set; }


        /// <summary>
        /// 父业态Code (-1是all|全部的值)
        /// </summary>
        [DataMember(Name = "parentId")]
        public int? ParentId { get; set; }

        /// <summary>
        /// 编号
        /// </summary>
        [DataMember(Name = "code")]
        public int Code { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        [DataMember(Name = "name")]
        public string Name { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        [DataMember(Name = "icon")]
        public string Icon { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        [DataMember(Name = "order")]
        public int Order { get; set; }

        /// <summary>
        /// 业态类型，默认:0或者null，餐饮:1
        /// </summary>
        [DataMember(Name = "categoryType")]
        public int CategoryType { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        [DataMember(Name = "creatorID")]
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [DataMember(Name = "creator")]
        public string Creator { get; set; }

    }
}
