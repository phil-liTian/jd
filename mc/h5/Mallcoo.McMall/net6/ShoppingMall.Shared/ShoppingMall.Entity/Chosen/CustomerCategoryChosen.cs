using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 首页-分类精选
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomerCategoryChosen : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        
        /// <summary>
        /// 分类列表
        /// </summary>
        public List<CustomerCategoryChosenItem> ChosenCategoryItemList { get; set; }

        #region other
        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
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
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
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
        public CustomerCategoryChosen()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            ChosenCategoryItemList = new List<CustomerCategoryChosenItem>();
        }
    }

    /// <summary>
    /// 分类列表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomerCategoryChosenItem
    {
        /// <summary>
        ///分类ID（Refer to collection CustomerCategory）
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

        ///// <summary>
        ///// 备注
        ///// </summary>
        //public string Desc { get; set; }
    }
}
