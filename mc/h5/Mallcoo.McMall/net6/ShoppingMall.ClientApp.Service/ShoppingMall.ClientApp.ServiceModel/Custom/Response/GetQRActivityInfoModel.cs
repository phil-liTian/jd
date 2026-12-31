using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 二维码活动明细
    /// </summary>
    public class GetQRActivityInfoModel
    {

        /// <summary>
        /// 券领取说明
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string CouponName { get; set; }

        /// <summary>
        /// 券编号
        /// </summary>
        public string CouponCode { get; set; }

        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 券类型
        /// </summary>
        public int CouponType { get; set; }

        /// <summary>
        /// 券类型 描述
        /// </summary>
        public string CouponTypeDesc { get; set; }

        /// <summary>
        /// 券面值
        /// </summary>
        public double CouponFaceValue { get; set; }

    }
}
