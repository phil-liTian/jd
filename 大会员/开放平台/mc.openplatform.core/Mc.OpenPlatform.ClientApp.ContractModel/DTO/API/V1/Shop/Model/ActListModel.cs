using Mc.OpenPlatform.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shop.Model
{
    #region 优惠和团购简略信息

    public class SPModel
    {
        /// <summary>
        /// 优惠ID
        /// </summary>
        public long PromotionID { get; set; }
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

    }

    public class SAModel
    {
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActivityID { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 头图
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

    }

    public class SGModel
    {
        /// <summary>
        /// 团购ID
        /// </summary>
        public long GrouponID { get; set; }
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
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 团购实际价格
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 团购开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 团购结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 剩余库存
        /// </summary>
        public int Stock { get; set; }
        
    }

    public class ActListsModel
    {
        /// <summary>
        /// 优惠列表
        /// </summary>
        public List<SPModel> SPModelList { get; set; }

        /// <summary>
        /// 活动列表
        /// </summary>
        public List<SAModel> SAModelList { get; set; }

        /// <summary>
        /// 团购列表
        /// </summary>
        public List<SGModel> SGModelList { get; set; }


    }

    #endregion

}


