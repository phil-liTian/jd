using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.API.ContractModel.DTO
{
    /// <summary>
    /// 确认发券返回值
    /// </summary>
    public class SendCatCouponModel
    {
        /// <summary>
        /// 冻结ID
        /// </summary>
        public long FrozenID { get; set; }

        /// <summary>
        /// 成功数量
        /// </summary>
        public int SuccessCount { get; set; }

        /// <summary>
        /// 失败数量
        /// </summary>
        public int FaileCount { get; set; }

        /// <summary>
        /// 成功
        /// </summary>
        public List<SendCouponItemDetailEntity> SuccessList { get; set; }

        /// <summary>
        /// 失败
        /// </summary>
        public List<SendCouponItemDetailEntity> FaileList { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public SendCatCouponModel()
        {
            SuccessList = new List<SendCouponItemDetailEntity>();
            FaileList = new List<SendCouponItemDetailEntity>();
        }
    }
}
