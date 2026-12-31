using System.Collections.Generic;

namespace Mc.MPUserIdentity.DataDict
{
    /// <summary>
    /// 第三方授权登录使用的字典
    /// </summary>
    public static class OAuthDataDict
    {
        /// <summary>
        /// 接口错误文本
        /// </summary>
        public readonly static Dictionary<int, string> CodeErrorMsgDic = new Dictionary<int, string>()
        {
            {-199,"没有权限"},
            {-1,"异常"},
            {1,"成功"},
            {2,"AppID错误"},
            {3,"时间戳错误"},
            {4,"签名字符串错误"},
            {5,"参数错误"},
            {6,"Ticket错误"},
            {7,"Ticket过期"},
            {8,""},
            {9,""},
            {10,""}
        };
    }
}
