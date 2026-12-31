using Mc.CardVoucher.ContractModel.CMS;
using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 校验VCode返回结果
    /// </summary>
    public class CheckVCodeModel
    {
        /// <summary>
        /// 卡券信息实体
        /// </summary>
        public CouponInfoModel CouponInfo { get; set; }

        /// <summary>
        /// 商户相关信息 item1:商户信息 item2:业态信息 item3:是否开启口令验证
        /// </summary>
        public Tuple<List<Shop>, List<MallCommercialType>, bool?> ShopInfo { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public CheckVCodeModel()
        {
            CouponInfo = new CouponInfoModel();
            ShopInfo = new Tuple<List<Shop>, List<MallCommercialType>, bool?>(null, null, null);
        }
    }
}
