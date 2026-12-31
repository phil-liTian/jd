using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.PutIn
{
    /// <summary>
    /// 初始投放，或者投放修改模型
    /// </summary>
    public class PutInCouponsParam : BaseParam
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 操作人姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 新增的卡券投放
        /// </summary>
        public List<PutInCouponEntity> AddPutInCoupon { get; set; }

        /// <summary>
        /// 修改的卡券投放信息
        /// </summary>
        public List<PutInCouponEntity> UpdatePutInCoupon { get; set; }

        /// <summary>
        /// 删除的卡券投放信息，回收此投放的库存，并且将库存状态置为删除
        /// </summary>
        public List<PutInCouponEntity> DeletePutInCoupon { get; set; }

        /// <summary>
        /// 初始化
        /// </summary>
        public PutInCouponsParam()
        {
            AddPutInCoupon = new List<PutInCouponEntity>();
            UpdatePutInCoupon = new List<PutInCouponEntity>();
            DeletePutInCoupon = new List<PutInCouponEntity>();
        }

    }
}
