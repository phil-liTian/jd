using Mc.CouponCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ViewModel
{
    public class ReturnCouponViewModel
    {
        public long PlanID { get; set; }
        public string PlanName { get; set; }
        //
        // 摘要:
        //     卡券展示码（相对地址，需要自己加上 “m-t.mallcoo.cn/a/home/service/”（示例） 拼接后使用）
        public string CodeUrl { get; set; }
        //
        // 摘要:
        //     券ID
        public long CouponID { get; set; }
        //
        // 摘要:
        //     券名称
        public string Name { get; set; }
        //
        // 摘要:
        //     券码展示类型（二维码、条形码、……）
        public CouponShowType ShowType { get; set; }
        //
        // 摘要:
        //     卡券状态
        public State State { get; set; }
        //
        // 摘要:
        //     券类型
        public CardVoucherType Type { get; set; }
        //
        // 摘要:
        //     使用状态（单券状态）
        public UseCouponState UseState { get; set; }
        //
        // 摘要:
        //     券有效期描述
        public string ValidityPeriodDesc { get; set; }
        //
        // 摘要:
        //     券码
        public string VCode { get; set; }
    }
}
