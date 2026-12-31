using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel
{
    public class QueryParkInfoRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNo { get; set; }
    }


    public class ParkDetailRes
    {
        public string err_code { get; set; }

        public string err_code_des { get; set; }
        /// <summary>
        /// 支付链接
        /// </summary>
        public string pay_url { get; set; }
        /// <summary>
        /// <summary>
        /// 优惠金额
        /// </summary>
        public int discount_fee { get; set; }
        /// <summary>
        /// 应收费用
        /// </summary>
        public int service_fee { get; set; }
        /// <summary>
        /// 实收费用
        /// </summary>
        public int total_fee { get; set; }
        /// <summary>
        /// 优惠时长
        /// </summary>
        public float discount_time { get; set; }

        public string carno { get; set; }

        public string stay_time { get; set; }

        public string entryTime { get; set; }

        public string entryTime_s
        {
            get
            {
                var start = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Local);
                return DateTime.ParseExact(entryTime, "yyyyMMddHHmmss", System.Threading.Thread.CurrentThread.CurrentCulture).ToString("yyyy-MM-dd HH:mm:ss");
            }
        }
    }


    public class CouponRes
    {
        public string result_code { get; set; }
        public List<CouponDetail> data { get; set; }
    }

    public class CouponDetail
    {
        /// <summary>
        /// 车牌号码
        /// </summary>
        public string car_no { get; set; }
        /// <summary>
        /// 标识
        /// </summary>
        public string coupon_id { get; set; }
        /// <summary>
        /// 减免费用
        /// </summary>
        public int discount_fee { get; set; }
        /// <summary>
        /// 减免时长
        /// </summary>
        public int discount_time { get; set; }
        /// <summary>
        /// 有效期
        /// </summary>
        public string effective_deadline { get; set; }

        public string effective_deadline_s
        {
            get
            {
                var start = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Local);
                return DateTime.ParseExact(effective_deadline, "yyyyMMddHHmmss", System.Threading.Thread.CurrentThread.CurrentCulture).ToString("yyyy-MM-dd HH:mm:ss");
            }
        }

        /// <summary>
        /// 状态 可用
        /// </summary>
        public string status { get; set; }
        public string type { get; set; }
    }

    public class QueryParkInfoResponse : ResponseModel<QueryParkInfoModel> { }

    public class QueryParkInfoModel
    {
        public ParkDetailRes ParkDetail { get; set; }
        public List<CouponDetail> CouponList { get; set; }
    }
}
