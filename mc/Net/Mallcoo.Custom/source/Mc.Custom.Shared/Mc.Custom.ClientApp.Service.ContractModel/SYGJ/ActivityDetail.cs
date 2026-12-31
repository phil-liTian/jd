using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.SYGJ
{
    public class ActivityDetailRequest : BaseMallIdUIDRequest
    {
        /// <summary>
        /// 活动id
        /// </summary>
        public long ActivityId { get; set; }
        /// <summary>
        /// 活动唯一编号
        /// </summary>
        public string Code { get; set; }
        public override string verify()
        {
            if (ActivityId <= 0)
            {
                return "活动id不能为空";
            }
            if (string.IsNullOrEmpty(Code))
            {
                return "Code不能为空";
            }
            if (Mallid <= 0)
            {
                return "Mallid不能为空";
            }
            return base.verify();
        }
    }

    public class ActivityDetail
    {
        /// <summary>
        /// 主图
        /// </summary>
        public string MainImg { get; set; }
        /// <summary>
        /// 活动标题
        /// </summary>
        public string Titile { get; set; }
        /// <summary>
        /// 活动开始时间
        /// </summary>
        public DateTime Begin { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime End { get; set; }
        /// <summary>
        /// 活动说明
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 奖励券列表
        /// </summary>
        public List<CouponDetail> CouponIds { get; set; }
        /// <summary>
        /// 活动状态
        /// -1未开始
        /// 1正常
        /// 2已过期
        /// </summary>
        public int TimeStatus
        {
            get
            {
                if (DateTime.Now < Begin)
                {
                    return -1;
                }
                else if (DateTime.Now > End)
                {
                    return 2;
                }
                else
                {
                    return 1;
                }
            }
        }
        /// <summary>
        /// Code是否可用
        /// </summary>
        public bool CodeStatus { get; set; }
        /// <summary>
        /// 活动的数量上限
        /// 为false时表示当前活动领取券操作已达上限
        /// </summary>
        public bool CountStatus { get; set; }
        /// <summary>
        /// 当前用户是否领取过
        /// </summary>
        public bool IsReceive { get; set; }
    }
    public class CouponDetail
    {
        /// <summary>
        /// 券投放id
        /// </summary>
        public long CouponId { get; set; }
        /// <summary>
        /// 券数量
        /// </summary>
        public int Count
        {
            get;set;
        }
    }
}
