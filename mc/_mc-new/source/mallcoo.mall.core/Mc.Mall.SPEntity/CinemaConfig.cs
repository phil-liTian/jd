using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 影院配置表
    /// </summary>
    [Serializable]
    public class CinemaConfig
    {
        /// <summary>
        /// 配置ID
        /// </summary>
        public long ConfigID;

        /// <summary>
        /// 影院ID
        /// </summary>
        public string CinemaID;

        /// <summary>
        /// 影院名称
        /// </summary>
        public string CinemaName;

        /// <summary>
        /// 单笔网购限制张数（单次最多能购买多少张票）
        /// </summary>
        public int BuyNumLimit;

        /// <summary>
        /// 手续费
        /// </summary>
        public decimal HandleFee;

        /// <summary>
        /// 最多能获取场次天数
        /// </summary>
        public int PlayPeriod;

        /// <summary>
        /// 开场前多少分钟内不允许退票
        /// </summary>
        public int ForbidRefundMin;

        /// <summary>
        /// 是否开通网购 0—不开通 1—开通
        /// </summary>
        public int CanWebBuy;

        /// <summary>
        /// 是否允许非会员预定  0—不能 1—能
        /// </summary>
        public int CanBooking;

        /// <summary>
        /// 是否允许非会员预定  0—不能 1—能
        /// </summary>
        public int AllCanBooking;

        /// <summary>
        /// 每次最多能够预订的张数
        /// </summary>
        public int PerCanBooking;

        /// <summary>
        /// 网购预订必填项—姓名是否必填 0,1
        /// </summary>
        public int MustName;

        /// <summary>
        /// 网购预订必填项—手机是否必填 0,1
        /// </summary>
        public int MustPhone;

        /// <summary>
        /// 开场前不允许预订的时间 （分）
        /// </summary>
        public int NoBookingMin;

        /// <summary>
        /// 能否网上购票
        /// </summary>
        public int CanBuy;

        /// <summary>
        /// 开场前不允许网购的时间(分)
        /// </summary>
        public int NoBuyMin;

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime;

        /// <summary>
        /// 
        /// </summary>
        public CinemaConfig()
        {
            CanWebBuy = 1;
            AllCanBooking = 1;
            CanBooking = 1;
            MustName = 0;
            MustPhone = 1;
            NoBookingMin = 30;
            CanBuy = 1;
            NoBuyMin = 30;
        }
    }
}
