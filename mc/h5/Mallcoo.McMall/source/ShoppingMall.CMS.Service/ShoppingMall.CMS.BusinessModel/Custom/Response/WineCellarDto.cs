using ShoppingMall.Enum.Custom;
using System;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    /// <summary>
    /// 酒窖相关
    /// </summary>
    public class WineCellarDto
    {
        public long ID { get; set; }

        /// <summary>
        /// 当前寄存配置名称
        /// </summary>
        public string DepositName { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 手机
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 定制订单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 定制订单明细ID
        /// </summary>
        public long COrderDetailID { get; set; }

        /// <summary>
        /// 寄存开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime? ExpireTime { get; set; }

        /// <summary>
        /// 开始续期时间
        /// </summary>
        public DateTime? LastPayTime { get; set; }

        /// <summary>
        /// 开始回收时间
        /// </summary>
        public DateTime? RecycleTime { get; set; }

        /// <summary>
        /// 酒窖状态
        /// </summary>
        public CellarStatus CellarStatus { get; set; }


        /// <summary>
        /// 是否是转赠
        /// </summary>
        public bool IsGift { get; set; }
    }
}