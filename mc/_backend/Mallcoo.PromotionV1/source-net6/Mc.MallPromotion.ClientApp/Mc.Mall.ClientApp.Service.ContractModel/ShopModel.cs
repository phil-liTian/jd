using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    internal class ShopModel
    {
    }
    public class PModel
    {
        /// <summary>
        /// 标识
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 头图
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 优惠开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 优惠结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 按照规定格式展示开始和结束时间（冗余）
        /// </summary>
        public string TimeShow { get; set; }

        #region 新天地小程序开发时添加的字段        
        /// <summary>
        /// 活动进行状态
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 一级分类ID
        /// </summary>
        public long CategoryID { get; set; }

        /// <summary>
        /// 一级分类名称
        /// </summary>
        public string CategoryName { get; set; }

        /// <summary>
        /// 二级分类ID
        /// </summary>
        public long SubCategoryID { get; set; }

        /// <summary>
        /// 二级分类名称
        /// </summary>
        public string SubCategoryName { get; set; }
        #endregion
    }

    public class PGModelIndex
    {
        public List<PModel> PModelList { get; set; }

        /// <summary>
        /// 活动列表
        /// </summary>
        public List<PModel> AModelList { get; set; }

        /// <summary>
        /// 团购列表
        /// </summary>
        public List<GModel> GModelList { get; set; }
    }
    public class GModel
    {
        /// <summary>
        /// 标识
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 图片路径
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 团购市场价
        /// </summary>
        public double MarketPrice { get; set; }

        /// <summary>
        /// 团购实际价格
        /// </summary>
        public double Price { get; set; }
    }


    public class PGResponse : ResponseModel<PGModelIndex>
    {

    }
}
