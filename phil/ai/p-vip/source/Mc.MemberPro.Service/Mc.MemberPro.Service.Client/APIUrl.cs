using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Service.Client
{
    internal class APIUrl
    {
        /// <summary>
        /// 冻结/解冻 指定的一个付费会员
        /// </summary>
        internal const string MemberPlusFreezeUrl = "MemberPlus/Operate/v1/Freeze";


        /// <summary>
        /// 生效 指定的一个付费会员
        /// </summary>
        internal const string MemberPlusTakeEffectUrl = "MemberPlus/Operate/v1/TakeEffect";

        /// <summary>
        /// 获取某个用户的付费会员信息
        /// </summary>
        internal const string MemberPlusGetInfoByUIDUrl = "MemberPlus/info/v1/GetInfo/ByUID";

        /// <summary>
        /// 上传权益发放记录
        /// </summary>
        internal const string PrivilegeRecordUploadDataUrl = "Privilege/info/v1/UploadData";

        #region 身份认证
        /// <summary>
        /// 身份认证
        /// </summary>
        internal const string IdCardCheckAuthenticationUrl = "IdCard/Operate/v1/CheckAuthentication";
        #endregion

        #region 付费会员相关配置
        /// <summary>
        /// 获取指定商场的付费会员相关配置信息
        /// </summary>
        internal const string MemberPlusGetConfigByMallIDUrl = "MemberPlus/Config/v1/GetConfig/ByMallID";
        #endregion

        #region 批量关闭指定的待支付订单
        /// <summary>
        /// 批量关闭指定的待支付订单
        /// </summary>
        internal const string BulkCloseExpiredOrdersUrl = "Order/Notify/v1/BulkClose/ExpiredOrders";
        #endregion

        #region 兑换码兑换完成
        /// <summary>
        /// 兑换码兑换完成
        /// </summary>
        internal const string ReleasedUrl = "Order/Notify/v1/Released";
        #endregion
    }
}
