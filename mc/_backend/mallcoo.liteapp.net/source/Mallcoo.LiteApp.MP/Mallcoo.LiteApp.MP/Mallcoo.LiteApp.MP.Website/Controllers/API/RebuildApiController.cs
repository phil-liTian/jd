using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Core;
using Mallcoo.LiteApp.MP.Filters;
using Mallcoo.LiteApp.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers.Api
{
    /// <summary>
    /// 刷数据
    /// </summary>
    public class RebuildApiController : BasicApiController
    {

        private WxMiniAppService miniappService = new WxMiniAppService();
        private WxMiniAppService wxMiniAppService = new WxMiniAppService();
        private static AliMiniAppService aliMiniAppService = new AliMiniAppService();

        /// <summary>
        /// 刷新平台码
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<string> ReBuildOrderCenterPage()
        {
            //获取所有的小程序
            var apps = await wxMiniAppService.GetWxMiniApps(new Entity.WxMiniApp(), 0, 2000);
            int successCount = 0;
            int failCount = 0;
            List<string> miniAppidRecord = new List<string>();

            foreach (var miniapp in apps.Data)
            {
                await wxMiniAppService.AddOrderCenterPage(miniapp.ID, "pages/order/order");
                successCount++;
            }
            return "ok数量:" + successCount;
        }


        /// <summary>
        /// 刷新平台码
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<string> ReBuildCommonCode()
        {
            //获取所有的小程序
            var apps = await wxMiniAppService.GetWxMiniApps(new Entity.WxMiniApp(), 0, 1000);
            int successCount = 0;
            int failCount = 0;
            List<string> miniAppidRecord = new List<string>();

            foreach (var miniapp in apps.Data)
            {
                var result = await ReBuildCommonCodeForMiniApp(miniapp);
                if (result.Item1)
                {
                    successCount++;
                }
                else
                {
                    failCount++;
                    miniAppidRecord.Add(miniapp.ID + result.Item2 + "     ");
                }

            }
            return "ok数量:" + successCount + ",fail数量：" + failCount + ":" + string.Join(",", miniAppidRecord);
        }

        /// <summary>
        /// 刷新平台码2
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<string> ReBuildWxMiniCommonCode2()
        {
            //获取所有的小程序
            var apps = await wxMiniAppService.GetWxMiniApps(new Entity.WxMiniApp(), 0, 1000);
            int successCount = 0;
            int failCount = 0;
            List<string> miniAppidRecord = new List<string>();

            foreach (var miniapp in apps.Data)
            {
                var result = await ReBuildNewCommonCodeForWxMini2(miniapp);
                if (result.Item1)
                {
                    successCount++;
                }
                else
                {
                    failCount++;
                    miniAppidRecord.Add(miniapp.ID + result.Item2 + "     ");
                }
            }
            return "ok数量:" + successCount + ",fail数量：" + failCount + ":" + string.Join(",", miniAppidRecord);
        }

        [HttpGet]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<string> DeleteWxMiniCommonCode2()
        {
            //获取所有的小程序
            var apps = await wxMiniAppService.GetWxMiniApps(new Entity.WxMiniApp(), 0, 1000);
            int successCount = 0;
            int failCount = 0;
            List<string> miniAppidRecord = new List<string>();

            foreach (var miniapp in apps.Data)
            {
                var result = await DeleteNewCommonCodeForWxMini2(miniapp);
                if (result.Item1)
                {
                    successCount++;
                }
                else
                {
                    failCount++;
                    miniAppidRecord.Add(miniapp.ID + result.Item2 + "     ");
                }
            }
            return "ok数量:" + successCount + ",fail数量：" + failCount + ":" + string.Join(",", miniAppidRecord);
        }

        [HttpGet]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<string> DeleteAllWxMiniCommonCode(string appId)
        {
            var result = await DeleteAllCommonCodeForWxMini(appId);
            return "ok";
        }

        private async Task<Tuple<bool, string>> DeleteAllCommonCodeForWxMini(string appId)
        {
            //获取当前的平台码，确认是否包含设置了平台码
            var minitoken = await GetMiniToken(appId);
            var qrCodeRule = await miniappService.GetQrCodeRule(minitoken);
            if (qrCodeRule != null && qrCodeRule.Rule_List != null)
            {
                List<string> code2List = qrCodeRule.Rule_List.Select(l => l.prefix).ToList();
                foreach (var code2Url in code2List)
                {
                    await wxMiniAppService.RemoveSimpleQRCode(minitoken, code2Url);
                }
            }
            return new Tuple<bool, string>(true, "");
        }


        /// <summary>
        /// 刷新平台码2
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<string> ReBuildAliMiniCommonCode2()
        {
            //获取所有的小程序
            var apps = await aliMiniAppService.GetAliMiniApps(new Entity.MiniApp.AliMiniApp(), 0, 1000);
            int successCount = 0;
            int failCount = 0;
            List<string> miniAppidRecord = new List<string>();

            foreach (var miniapp in apps.Data)
            {
                var result = await ReBuildCommonCodeForAliMini2(miniapp);
                if (result.Item1)
                {
                    successCount++;
                }
                else
                {
                    failCount++;
                    miniAppidRecord.Add(miniapp.ID + result.Item2 + "     ");
                }
            }
            return "ok数量:" + successCount + ",fail数量：" + failCount + ":" + string.Join(",", miniAppidRecord);
        }

        /// <summary>
        /// 删除特定微信小程序的地址
        /// </summary>
        /// <param name="miniApId"></param>
        /// <param name="appId"></param>
        /// <param name="customCode"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<string> RemoveCustomWxMiniCode(string appId, string customCode)
        {
            //获取当前的平台码，确认是否包含设置了平台码
            var minitoken = await GetMiniToken(appId);
            var qrCodeRule = await miniappService.GetQrCodeRule(minitoken);
            if (qrCodeRule != null && qrCodeRule.Rule_List != null)
            {
                var rules = qrCodeRule.Rule_List.Where(l => l.prefix.Contains(customCode)).ToList();
                foreach (var rule in rules)
                {
                    await wxMiniAppService.RemoveSimpleQRCode(minitoken, rule.prefix);
                }
            }
            return "OK";
        }

        /// <summary>
        /// 删除特定支付宝小程序的地址
        /// </summary>
        /// <param name="miniApId"></param>
        /// <param name="appId"></param>
        /// <param name="customCode"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<string> RemoveCustomAliMiniCode(long miniAppId, string appId, string customCode)
        {
            var minitoken = await GetAlipayMiniToken(appId);
            await aliMiniAppService.RemoveQrCode(miniAppId, minitoken, customCode);
            return "OK";
        }


        /// <summary>
        /// 删除特定支付宝小程序的地址
        /// </summary>
        /// <param name="miniApId"></param>
        /// <param name="appId"></param>
        /// <param name="customCode"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<string> RemoveCustomAliMiniCodeWhenError(long miniAppId, string appId, string customCode)
        {
            var minitoken = await GetAlipayMiniToken(appId);
            await aliMiniAppService.RemoveQrCodeWhenError(miniAppId, minitoken, customCode);
            return "OK";
        }

        /// <summary>
        /// 更新单个小程序平台码
        /// </summary>
        /// <param name="miniappId"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<string> ReBuildCommonCodeTest(long miniappId)
        {
            var miniapp = await wxMiniAppService.GetWxMiniApp(miniappId);
            var result = await ReBuildCommonCodeForMiniApp(miniapp);
            return result.Item1 + result.Item2;
        }

        private async Task<Tuple<bool, string>> ReBuildCommonCodeForMiniApp(Entity.WxMiniApp miniapp)
        {
            if (string.IsNullOrEmpty(miniapp.Version) && miniapp.Version == "系统中暂无此版本")
            {
                return new Tuple<bool, string>(false, "未发布");
            }
            try
            {
                //获取当前的平台码，确认是否包含设置了平台码
                var minitoken = await GetMiniToken(miniapp.AppID);
                var qrCodeRule = await miniappService.GetQrCodeRule(minitoken);
                string commonCodeUrl = "https://m.mallcoo.cn/a/code/" + miniapp.ID + "/";
                if (qrCodeRule != null)
                {
                    var ruleList = qrCodeRule.Rule_List?.Where(x => x.state == "2").Select(it => it.prefix).ToList();
                    if (ruleList.Count > 100)
                    {
                        return new Tuple<bool, string>(false, "数量超过限制");
                    }
                    if (!ruleList.Any(l => l.Contains("a/code/")))//没有配置平台码
                    {
                        List<Tuple<string, long>> codeArray = new List<Tuple<string, long>>();
                        foreach (var rule in ruleList)
                        {
                            codeArray.Add(new Tuple<string, long>(rule, miniapp.MallID));
                        }
                        codeArray.Add(new Tuple<string, long>(commonCodeUrl, miniapp.MallID));
                        await wxMiniAppService.SetQrCode(miniapp.ID, minitoken, miniapp.AppID, "系统", codeArray);
                    }
                }

                return new Tuple<bool, string>(true, "");
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, ex.Message);
            }
        }

        private async Task<Tuple<bool, string>> ReBuildCommonCodeForWxMini2(Entity.WxMiniApp miniapp)
        {
            if (string.IsNullOrEmpty(miniapp.Version) && miniapp.Version == "系统中暂无此版本")
            {
                return new Tuple<bool, string>(false, "未发布");
            }
            try
            {
                //获取当前的平台码，确认是否包含设置了平台码
                var minitoken = await GetMiniToken(miniapp.AppID);
                var qrCodeRule = await miniappService.GetQrCodeRule(minitoken);
                string commonCodeUrl = "https://m.mallcoo.cn/a/code2/" + miniapp.ID + "/";
                if (qrCodeRule != null && qrCodeRule.Rule_List != null)
                {
                    var ruleList = qrCodeRule.Rule_List?.Where(x => x.state == "2").Select(it => it.prefix).ToList();
                    if (ruleList.Count > 100)
                    {
                        return new Tuple<bool, string>(false, "数量超过限制");
                    }
                    if (!ruleList.Any(l => l.Contains("a/code2/")))//没有配置平台码
                    {
                        List<Tuple<string, long>> codeArray = new List<Tuple<string, long>>();
                        foreach (var rule in ruleList)
                        {
                            codeArray.Add(new Tuple<string, long>(rule, miniapp.MallID));
                        }
                        codeArray.Add(new Tuple<string, long>(commonCodeUrl, miniapp.MallID));
                        await wxMiniAppService.SetQrCode(miniapp.ID, minitoken, miniapp.AppID, "系统", codeArray);
                    }
                }

                return new Tuple<bool, string>(true, "");
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, ex.Message);
            }
        }


        private async Task<Tuple<bool, string>> ReBuildNewCommonCodeForWxMini2(Entity.WxMiniApp miniapp)
        {
            if (string.IsNullOrEmpty(miniapp.Version) && miniapp.Version == "系统中暂无此版本")
            {
                return new Tuple<bool, string>(false, "未发布");
            }
            try
            {
                //获取当前的平台码，确认是否包含设置了平台码
                var minitoken = await GetMiniToken(miniapp.AppID);
                var qrCodeRule = await miniappService.GetQrCodeRule(minitoken);
                List<string> envList = EnvUtil.getEnvList(1);
                foreach (var env in envList)
                {
                    string commonCodeUrl = "https://m.mallcoo.cn/a/code2/" + env + "/" + miniapp.ID + "/";
                    await wxMiniAppService.AddSimpleQRCode(miniapp, minitoken, commonCodeUrl, "系统");
                }
                return new Tuple<bool, string>(true, "");
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, ex.Message);
            }
        }

        private async Task<Tuple<bool, string>> DeleteNewCommonCodeForWxMini2(Entity.WxMiniApp miniapp)
        {
            if (string.IsNullOrEmpty(miniapp.Version) && miniapp.Version == "系统中暂无此版本")
            {
                return new Tuple<bool, string>(false, "未发布");
            }
            try
            {
                //获取当前的平台码，确认是否包含设置了平台码
                var minitoken = await GetMiniToken(miniapp.AppID);
                var qrCodeRule = await miniappService.GetQrCodeRule(minitoken);
                if (qrCodeRule != null && qrCodeRule.Rule_List != null)
                {
                    List<string> code2List = qrCodeRule.Rule_List.Where(l => l.prefix.Contains("a/code2")).Select(l => l.prefix).ToList();
                    foreach (var code2Url in code2List)
                    {
                        await wxMiniAppService.RemoveSimpleQRCode(minitoken, code2Url);
                    }

                }
                return new Tuple<bool, string>(true, "");
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, ex.Message);
            }
        }





        private async Task<Tuple<bool, string>> ReBuildCommonCodeForAliMini2(Entity.MiniApp.AliMiniApp aliApp)
        {
            if (string.IsNullOrEmpty(aliApp.Version) && aliApp.Version == "系统中暂无此版本")
            {
                return new Tuple<bool, string>(false, "未发布");
            }
            try
            {
                //获取当前的平台码，确认是否包含设置了平台码
                var minitoken = await GetAlipayMiniToken(aliApp.AppID);
                List<int> mallIds = aliApp.Malls.Select(l => l.MallId).ToList();

                foreach (var mallId in mallIds)
                {
                    //获取对应的wxminiAppId
                    var wxMiniApps = await wxMiniAppService.GetLiteAppMalls(mallId);

                    foreach (var wxMiniApp in wxMiniApps)
                    {
                        if (wxMiniApp.Malls != null && wxMiniApp.ReleaseType == ReleaseType.Product && wxMiniApp.Malls.Any(m => m.MallId == mallId))
                        {
                            if (!string.IsNullOrEmpty(wxMiniApp.Version) && wxMiniApp.Version != "系统中暂无此版本")
                            {
                                List<string> commonUrlList = EnvUtil.getEnvList(2).Select(l => $"https://m.mallcoo.cn/a/code2/{l}/{wxMiniApp.ID}/{mallId}/").ToList();
                                await aliMiniAppService.SetAliCommonQrCode2(aliApp.ID, minitoken, Identity.CMSUser.Name, commonUrlList);
                            }
                        }
                    }
                }

                return new Tuple<bool, string>(true, "");
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, ex.Message);
            }
        }

        /// <summary>
        /// 重新申请隐私接口能力
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<string> ReApplyPrivacyInterface()
        {
            //获取所有的小程序
            var apps = await wxMiniAppService.GetWxMiniApps(new Entity.WxMiniApp() { }, 0, 1000);
            int successCount = 0;
            int failCount = 0;
            List<string> miniAppidRecord = new List<string>();

            foreach (var miniapp in apps.Data)
            {
                var result = await ReApplyPrivacyInterfaceForMiniApp(miniapp, true);
                if (result)
                {
                    successCount++;
                }

            }
            return "ok数量:" + successCount;
        }

        /// <summary>
        /// 重新申请隐私接口能力
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<string> ReApplyPrivacyInterfaceJustGet()
        {
            //获取所有的小程序
            var apps = await wxMiniAppService.GetWxMiniApps(new Entity.WxMiniApp() { }, 0, 1000);
            int successCount = 0;
            int failCount = 0;
            List<string> miniAppidRecord = new List<string>();

            foreach (var miniapp in apps.Data)
            {
                var result = await ReApplyPrivacyInterfaceForMiniApp(miniapp, false);
                if (result)
                {
                    successCount++;
                }

            }
            return "ok数量:" + successCount;
        }


        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="wxMiniApp"></param>
        private async Task<bool> ReApplyPrivacyInterfaceForMiniApp(Entity.WxMiniApp wxMiniApp, bool justGet)
        {
            try
            {
                return await wxMiniAppService.UpdatePrivacyInterface(wxMiniApp, await GetMiniToken(wxMiniApp.AppID), justGet);
            }
            catch (Exception)
            {
                return false;
            }
        }

        [HttpGet]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<string> AddCategory()
        {
            //获取所有的小程序
            var apps = await wxMiniAppService.GetWxMiniApps(new Entity.WxMiniApp() { }, 0, 1000);
            int successCount = 0;
            int failCount = 0;
            List<string> miniAppidRecord = new List<string>();

            foreach (var miniapp in apps.Data)
            {
                if (miniapp.PrivacyInterfaceApply != null && miniapp.PrivacyInterfaceApply.Any(l => l.ApiName == "wx.getLocation" && l.FailReason.Contains("类目")))
                {
                    var result = await wxMiniAppService.AddCategory(await GetMiniToken(miniapp.AppID));
                    if (result)
                    {
                        successCount++;
                    }
                }
            }
            return "ok数量:" + successCount;
        }

        [HttpGet]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<string> ReNameMiniAppName()
        {
            //获取所有的小程序
            var apps = await wxMiniAppService.GetWxMiniApps(new Entity.WxMiniApp() { }, 0, 1000);
            int successCount = 0;
            int failCount = 0;
            List<string> miniAppidRecord = new List<string>();

            foreach (var miniapp in apps.Data)
            {
                string miniToken = await GetMiniToken(miniapp.AppID);
                await wxMiniAppService.UpdateMiniAppName(miniapp.ID, miniToken);
            }
            return "ok数量:" + successCount;
        }
    }
}