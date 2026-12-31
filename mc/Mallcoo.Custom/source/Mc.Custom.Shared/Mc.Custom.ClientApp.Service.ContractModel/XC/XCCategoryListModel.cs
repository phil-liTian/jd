using Mc.Custom.ClientApp.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XC
{
    public class XCCategoryListResponse
    {
        /// <summary>
        /// 集合
        /// </summary>
        public List<XCCategoryListModel> l { get; set; }
    }
    public class XCCategoryListModel
    {
        /// <summary>
        /// title
        /// </summary>
        public string t { get; set; }
        /// <summary>
        /// 副标题
        /// </summary>
        public string st { get; set; }
        /// <summary>
        /// 列表大图
        /// </summary>
        public string p { get; set; }
        /// <summary>
        /// 列表小图
        /// </summary>
        public string ps { get; set; }
        /// <summary>
        /// 数据ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 父级id
        /// </summary>
        public long pid { get; set; }
    }




    public class XCCategoryRequest : BaseMallIdRequest
    {
        /// <summary>
        /// 父级Id
        /// </summary>
        public long pid { get; set; }
        /// <summary>
        /// pageIndex
        /// </summary>
        public int pi { get; set; }
        /// <summary>
        /// pageSize
        /// </summary>
        public int ps { get; set; }
    }
}
