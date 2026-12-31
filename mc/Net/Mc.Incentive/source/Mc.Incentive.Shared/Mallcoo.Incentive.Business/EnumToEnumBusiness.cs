using Mc.Mall.Enum;

namespace Mc.Incentive.ClientApp.Business
{
    /// <summary>
    /// 不同业务的枚举值转换
    /// </summary>
    public class EnumToEnumBusiness
    {
        #region 将标准DataSource转换成卡券需要的平台类别
        /// <summary>
        /// 将标准DataSource转换成卡券需要的平台类别
        /// </summary>
        /// <param name="dataSource">标准DataSource</param>
        /// <returns></returns>
        public static int ToCouponPlatformEnum(DataSource dataSource)
        {
            int platFormType = 2;
            switch (dataSource)
            {
                case DataSource.Android:
                    platFormType = 5;
                    break;
                case DataSource.IOS:
                    platFormType = 4;
                    break;
                case DataSource.Web:
                    platFormType = 2;
                    break;
                case DataSource.Weixin:
                    platFormType = 3;
                    break;
                default:
                    platFormType = 7;
                    break;
            }
            return platFormType;
        }
        #endregion
    }
}
