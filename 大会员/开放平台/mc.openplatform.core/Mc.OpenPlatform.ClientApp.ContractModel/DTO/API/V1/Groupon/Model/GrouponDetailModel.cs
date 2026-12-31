using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/****************************************************************

*   作者：景江涛
*   创建时间：2018/3/28 16:10:39
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Groupon.Model
{
    public class GrouponDetailModel//:GrouponModel
    {


        #region GrouponModel
        /// <summary>
        /// 团购ID
        /// </summary>
        public long GrouponID { get; set; }

        /// <summary>
        /// 团购名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 分类名称
        /// </summary>
     //   public string CategoryName { get; set; }
        /// 分类Id
        /// </summary>
        public long CategoryID { get; set; }
        /// <summary>
        /// 类型(1.普通2秒杀)
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 上下架状态[1|上架，0|下架]
        /// </summary>
        public int ShelfStatus { get; set; }
        /// <summary>
        /// 团购开始时间（有效开始时间）
        /// </summary>
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 团购结束时间  （有效结束时间）
        /// </summary>
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 展示开始时间
        /// </summary>
        public DateTime ShowStartTime { get; set; }
        /// <summary>
        /// 展示结束时间
        /// </summary>
        public DateTime ShowEndTime { get; set; }
        /// <summary>
        ///  头图(大图)
        /// </summary>
        public string BigImage { get; set; }
        /// <summary>
        /// 团购价
        /// </summary>
        public double Price { get; set; }
        /// <summary>
        /// 市场价
        /// </summary>
        public double MarketPrice { get; set; }
        /// <summary>
        /// 已团人数（已购人数）
        /// </summary>
        public int Saled { get; set; }
      
        /// <summary>
        /// 是否支持退款
        /// </summary>
        public bool Refundable { get; set; }

        /// <summary>
        /// 是否在列表中展示
        /// </summary>
        public bool Showable { get; set; }
        /// <summary>
        /// 是否限制购买权限
        /// </summary>
        public bool NeedMallCard { get; set; }

        #endregion




        /// <summary>
        /// 限购数量(0 表示不限购)
        /// </summary>
        public int BuyLimit { get; set; }
        /// <summary>
        /// 起步购数量
        /// </summary>
        public int BuyMinLimit { get; set; }
      
        /// <summary>
        /// 购买等级
        /// </summary>
        public long[] MallCardIDs { get; set; }
        /// <summary>
        /// 团购详情
        /// </summary>
        public string TuanDetail { get; set; }
        /// <summary>
        /// 购买须知
        /// </summary>
        public string TuanReadme { get; set; }
        /// <summary>
        /// 团购url
        /// </summary>
        public string TuanUrl { get; set; }
        /// <summary>
        /// 剩余库存
        /// </summary>
        public int Stock { get; set; }
        


    }
}
