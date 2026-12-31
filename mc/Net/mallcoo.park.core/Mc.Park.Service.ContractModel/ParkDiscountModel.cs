using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    /// <summary>
    /// 会员支付停车费优惠
    /// </summary>
    public class ParkDiscountModel
    {
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///车场ID
        /// </summary>
        public long PID { get; set; }

        /// <summary>
        /// UID 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 会员手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 优惠分钟数
        /// </summary>
        public decimal DiscountMinutes { get; set; }

        /// <summary>
        /// 优惠总金额数，单位为分
        /// </summary>
        public decimal DiscountAmount { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }

    public class GetParkDiscountRequest : RequestModel, ISearchKey
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///车场ID
        /// </summary>
        public long PID { get; set; }

        /// <summary>
        /// UID 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 会员手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{UID}_{PID}";
        }
    }
    public class GetParkDiscountResponse : ResponseModel<List<ParkDiscountModel>>
    {

    }

    public class GetParkDiscountRemain: ResponseModel<ParkDiscountModel>
    {

    }
}
