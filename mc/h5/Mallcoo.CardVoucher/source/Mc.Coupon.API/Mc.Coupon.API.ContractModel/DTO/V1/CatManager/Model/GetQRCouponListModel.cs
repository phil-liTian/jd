using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1
{
    /// <summary>
    /// 查询卡券
    /// </summary>
    public class GetQRCouponListModel
    {
        /// <summary>
        /// 冻结表ID
        /// </summary>
        public long FreezeID { get; set; }

        /// <summary>
        /// 选择的券记录
        /// </summary>

        public List<GenerateCouponQREntity> CouponRecordList { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public GetQRCouponListModel()
        {
            CouponRecordList = new List<GenerateCouponQREntity>();
        }
    }
}
