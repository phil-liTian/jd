using Mallcoo.ClientUser.WebApi.UserRiskControl;
using Mallcoo.ClientUser.WebApi.UserRiskControl.Model;
using Mc.ClientUser.Cache;
using Mc.ClientUser.Service.HostWeb.Filters;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.MultiMedia.Upload.Exceptions;
using Newtonsoft.Json;

namespace Mc.ClientUser.API.HostCore.Util
{
    public static class UserRiskControlUtil
    {
        public static void InterceptRegister(long mallId, string mobile, int snsType = 0, bool useComponent = false)
        {
			try
			{
				var res =UserRiskControlClient.GetInstance.InterceptRegister(mallId, mobile, useComponent, snsType);

                DisposeInterceptResponse(res);
            }
            catch (Exception ex)
			{
                if (ex is UserRiskControlException)
                {
                    throw;
                }
                Loger.GetInstance.LogInfo("黑名单拦截失败(-1)：" + ex);
                //未知的异常，不能影响到用户中心的注册登录功能，所以需要放开
            }
        }

        public static void InterceptLogin(long mallId, string mobile, int snsType = 0, bool useComponent = false, string openId="")
        {
            try
            {
                var res = UserRiskControlClient.GetInstance.InterceptLogin(mallId, mobile, useComponent, snsType);

                DisposeInterceptResponse(res, openId);
            }
            catch (Exception ex)
            {
                if (ex is UserRiskControlException)
                {
                    throw;
                }
                Loger.GetInstance.LogInfo("黑名单拦截失败(-1)：" + ex);
                //未知的异常，不能影响到用户中心的注册登录功能，所以需要放开
            }
        }

        private static void DisposeInterceptResponse(UserInterceptResponse res, string openId="")
        {
            if (res.Code != 1 || res.Data == null)
            {
                //网关Code不等于1时，放行
                return;
            }
            if (res.Data.BizCode != 1 || res.Data.Data == null)
            {
                //业务BizCode不等于1时，放行
                return;
            }
            // 0 - 表示不做任何拦截
            //10 - 用户冻结， 不做任何处理，维持原来拦截(拦截登录)
            //20 -【黑名单】禁止登录或者注册，作引导 - 【您使用的手机号存在风险 - 请前往客服台寻找工作人员处理】
            //30 -【号段(禁止) 】禁止登录或者注册，进行引导(与20一致) - 【您使用的手机号存在风险 -请前往客服台寻找工作人员处理】
            //31 -【号段(需小程序组件登录)】禁止登录或者注册，进行引导 - 小程序环境 -【请使用 快捷登录 完成注册登录】
            //31 -【号段(需小程序组件登录)】禁止登录或者注册，进行引导 - h5等其它环境 -【请从小程序中登录并使用】
            if (res.Data.Data.InterceptCode == 20 || res.Data.Data.InterceptCode == 30 || res.Data.Data.InterceptCode == 31)
            {
                string signId = "";
                if (!string.IsNullOrEmpty(openId))
                {
                    signId = AesOpenIdUtil.FromDecrypt(openId).EncryptID;
                }
                throw new UserRiskControlException(res.Data.Data.InterceptCode, res.Data.Data.ServiceMobile, openId, signId);
            }
        }

        public static async Task InterceptByOpenId(long mallId, string openId)
        {
            var blackUserRes = await BlackUserCache.Instance.GetAsync(mallId, openId);
            if (!string.IsNullOrWhiteSpace(blackUserRes))
            {
                try
                {
                    var cModel = JsonConvert.DeserializeObject<UserResikControlCModel>(blackUserRes);
                    var signId = AesOpenIdUtil.FromDecrypt(openId).EncryptID;
                    throw new UserRiskControlException(cModel.InterceptCode, cModel.ServiceMobile,openId,signId);
                }
                catch (Exception ex)
                {
                    if (ex is UserRiskControlException)
                    {
                        throw;
                    }
                    Loger.GetInstance.LogInfo("黑名单拦截失败(-1)：" + ex);
                    //未知的异常，不能影响到用户中心的注册登录功能，所以需要放开
                }
            }
        }
    }
}