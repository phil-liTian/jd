using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 微信收券列表入参
    /// </summary>
    public class WXCallbackToCatManagerParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 商场ID【必传】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 冻结表ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 标识
        /// </summary>
        public string GUID { get; set; }

    }


    /// <summary>
    /// 点击确认回调猫管家2.0接口入参
    /// </summary>
    public class SureCallbackToCatManagerParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 冻结表ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID【必传】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 是否查询手机号
        /// </summary>
        public bool IsMobile { get; set; }

        /// <summary>
        /// 手机号或者会员卡号
        /// </summary>
        public string CardOrPhone { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public SureCallbackToCatManagerParam()
        {
            IsMobile = true;
        }

    }

    /// <summary>
    /// 扫二维码码回调猫管家2.0接口入参
    /// </summary>
    public class CallbackToCatManagerParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 商场ID【必传】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 微信带参二维码唯一ID【必传】
        /// </summary>
        public string QrID { get; set; }

        /// <summary>
        /// 扫码用户ID【必传】
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 微信OpenID
        /// </summary>
        public string OpenID { get; set; }
    }
}
