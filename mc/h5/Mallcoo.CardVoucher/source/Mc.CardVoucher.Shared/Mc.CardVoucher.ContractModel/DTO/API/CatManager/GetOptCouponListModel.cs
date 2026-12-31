using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 选择的券列表
    /// </summary>
    public class GetOptCouponListModel
    {
        /// <summary>
        /// 冻结表ID
        /// </summary>
        public long FreezeID { get; set; }

        /// <summary>
        /// 选择的券记录
        /// </summary>

        public List<SelCouponRecord> CouponRecordList { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public GetOptCouponListModel()
        {
            CouponRecordList = new List<SelCouponRecord>();
        }

    }
}
