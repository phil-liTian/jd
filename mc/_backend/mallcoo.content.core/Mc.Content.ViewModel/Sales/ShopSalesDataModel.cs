using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ViewModel.Sales
{
    public class ShopSalesDataModel
    {

        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商家ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 楼层系统id
        /// </summary>
        public int FloorID;

        /// <summary>
        ///所在楼层
        /// </summary>
        public string FloorName;

        /// <summary>
        /// 铺位号
        /// </summary>
        public string DoorNo;

        /// <summary>
        /// 上报状态  1|审核通过(已上报)  其他:未上报
        /// </summary>
        public int ApproveStatus;

        /// <summary>
        /// 上报时间
        /// </summary>
        public DateTime? CreateTime { get; set; }

        /// <summary>
        /// 交易日期
        /// </summary>
        public DateTime? IncomeDate { get; set; }
    }
}
