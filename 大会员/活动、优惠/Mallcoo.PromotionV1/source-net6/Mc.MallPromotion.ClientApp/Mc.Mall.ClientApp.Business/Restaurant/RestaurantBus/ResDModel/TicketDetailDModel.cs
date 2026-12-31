using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Business.Restaurant.RestaurantBus
{
    public class TicketDetailDModel
    {
        /// <summary>
        /// 领号(取消排号)成功
        /// </summary>
        public bool QueueSuccess { get; set; }

        /// <summary>
        /// 领号(取消排号)提示
        /// </summary>
        public string QueueMessage { get; set; }

        /// <summary>
        /// 来源平台的TicketID
        /// </summary>
        public string PartyTicketID { get; set; }
    }

    public class TicketDModel
    {
        public long MallID { get; set; }
        public long ShopID { get; set; }
        /// <summary>
        /// 票号
        /// </summary>
        public string TicketDisplay { get; set; }
        /// <summary>
        /// 票据状态
        /// </summary>
        public Enum.TicketStatus TicketStatus { get; set; }
        /// <summary>
        /// 商户端票据id
        /// </summary>
        public long ShopTicketID { get; set; }
        /// <summary>
        /// 座位类型
        /// </summary>
        public string SitType { get; set; }
        /// <summary>
        /// 排号人姓名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 当前叫号
        /// </summary>
        public string CurrentTicketDisplayNum { get; set; }

        /// <summary>
        /// 还需排号人数
        /// </summary>
        public int WaitCount { get; set; }
        /// <summary>
        /// 已等待时间(分钟)
        /// </summary>
        public int YesTicketMinute { get; set; }
        /// <summary>
        /// 领号时间
        /// </summary>
        public string TicketDate { get; set; }
        /// <summary>
        /// 还需等待（分钟）
        /// </summary>
        public int NoTicketMinute { get; set; }
        /// <summary>
        /// 人数
        /// </summary>
        public int PeopleNum { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
    }
}
