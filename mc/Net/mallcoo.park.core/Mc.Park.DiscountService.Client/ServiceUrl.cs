using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.DiscountService.Client
{
    /// <summary>
    /// 接口地址
    /// </summary>
    internal class ServiceUrl
    {
        /// <summary>
        /// 获取优惠 
        /// </summary>
        internal const string GetDiscounts = "DiscountCore/Query";

        /// <summary>
        /// 核销优惠
        /// </summary>
        internal const string DeductDiscounts = "DiscountCore/Deduct";

        /// <summary>
        /// 回滚优惠
        /// </summary>
        internal const string RollBackDiscounts = "DiscountCore/RollBack";

        /// <summary>
        /// 获取核销信息
        /// </summary>
        internal const string GetDeductInfo = "DiscountCore/GetDeductInfo";

        /// <summary>
        /// 获取列表配置信息
        /// </summary>
        internal const string GetDiscountSettingList = "DiscountCore/GetDiscountSettingList"; 
        
        /// <summary>
        /// 获取可用优惠
        /// </summary>
        internal const string GetMallRightsDiscountList = "DiscountCore/GetMallRightsDiscountList";

        /// <summary>
        /// 设置标准优惠规则
        /// </summary>
        internal const string SetDiscountDic = "DiscountCore/SetDiscountDic"; 
        
        /// <summary>
        /// 设置标准优惠规则
        /// </summary>
        internal const string SetDiscountDicMulti = "DiscountCore/SetDiscountDicMulti";
       
        /// <summary>
        /// 获取配置按钮信息
        /// </summary>
        internal const string GetDSInfo = "DiscountCore/GetDSInfo";


        /// <summary>
        /// 设置配置按钮信息
        /// </summary>
        internal const string SetDSInfo = "DiscountCore/SetDSInfo";

        /// <summary>
        /// 获取核销回滚记录
        /// </summary>
        internal const string GetDiscountUseInfo = "DiscountCore/GetDiscountUseInfo";

        #region 资格类

        /// <summary>
        /// 查询
        /// </summary>
        internal const string DiscountQuery = "Discount/Query";

        /// <summary>
        /// 核销
        /// </summary>
        internal const string DiscountDeduct = "Discount/Deduct";


        /// <summary>
        /// 回滚
        /// </summary>
        internal const string DiscountRollBack = "Discount/RollBack";

        /// <summary>
        /// 设置规则信息
        /// </summary>
        internal const string DiscountSetInfo = "Discount/SetDiscountInfo";


        #endregion
    }
}
