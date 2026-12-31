using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    /// <summary>
    /// 首页--分类精选
    /// </summary>
    [DataContract]
    public class ChosenCustomerCategoryBModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 分类列表
        /// </summary>
        public List<CustomerCategoryChosenItemBModel> ChosenCategoryItemList { get; set; }

        #region other
        /// <summary>
        /// 记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public ChosenCustomerCategoryBModel()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            ChosenCategoryItemList = new List<CustomerCategoryChosenItemBModel>();
        }
    }

    /// <summary>
    /// 分类列表
    /// </summary>
    public class CustomerCategoryChosenItemBModel
    {
        /// <summary>
        /// 分类ID（Refer to collection Category）
        /// </summary>
        public long CustomerCategoryID { get; set; }

        /// <summary>
        /// 中文名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string SubName { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public long Rank { get; set; }
    }
}
