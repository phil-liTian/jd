using Mc.PayCenter.Enum;

namespace Mc.PayCenter.Util.Const
{
    /// <summary>
    /// 支付平台能力对应关系
    /// </summary>
    public class PayPlatformAbilityRelationConst
    {
        public static Dictionary<int, List<int>> PlatformPayAbilityRelationDict = null;

        static PayPlatformAbilityRelationConst()
        {
            PlatformPayAbilityRelationDict = new Dictionary<int, List<int>>();
            //2:App,3:轻应用,5:微信,10:微信小程序
            PlatformPayAbilityRelationDict.Add((int)PayPlatformType.WeChat, new List<int>() { 2, 3, 5, 10 });
            //2:App,3:轻应用,7:支付宝,12:支付宝小程序
            PlatformPayAbilityRelationDict.Add((int)PayPlatformType.Alipay, new List<int>() { 2, 3, 7, 12 });
        }
    }
}
