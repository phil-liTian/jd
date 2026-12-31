using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Http;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.DataAccess;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Manager.LiteApp2;
using Mallcoo.LiteApp.Wechat;
using Mallcoo.LiteApp.WechatEnity;
using Mallcoo.LiteApp.WechatEnity.BaseInfo.Request;
using Mallcoo.LiteApp.WechatEnity.Privacy;
using Mallcoo.OPService.Entity.WxMini;
using Mc.Mall.Service.ContractModel;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using System.Configuration;
using System.Data;
using System.Text.RegularExpressions;
using Mallcoo.LiteApp.Mp.Repository.lite;

namespace Mallcoo.LiteApp.Service
{
    public class WxMiniAppService
    {
        #region init

        private TemplateUtil tempUtil = new TemplateUtil(new LiteLogService());

        private SourceCodeUtil sourceUtil = new SourceCodeUtil(new LiteLogService());
        private QRCodeUtil qrcodeUtil = new QRCodeUtil(new LiteLogService());
        private BaseInfoUtil baseInfoUtil = new BaseInfoUtil(new LiteLogService());
        private PrivacyUtil privacyUtil = new PrivacyUtil(new LiteLogService());
        private const int WXSUCCESSCODE = 0;
        private const string CARCENTERAPPID = "wxbcad394b3d99dac9"; //车主平台小程序的appid
        private const string INVOICEAPPID = "wx9db2c16d0633c2e7"; //开票小程序的appid

        //小程序功能页面
        private readonly string LiteAppActionPath = "pages/index/index";

        private WxMiniAppRepository miniAppRep =
            GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppRepository>();

        private SpeedupAuditRecordRepository spAuditRep =
            GlobalAppContext.ServiceProvider.GetRequiredService<SpeedupAuditRecordRepository>();


        /// <summary>
        /// 开放平台
        /// </summary>
        private WxMiniAppAuthRepository op_miniAppRep =
            GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppAuthRepository>();

        /// <summary>
        /// 小程序配置
        /// </summary>
        private ConfigRepository configRep = GlobalAppContext.ServiceProvider.GetRequiredService<ConfigRepository>();

        /// <summary>
        /// 认证文件
        /// </summary>
        private AuthFileRepository authFileRep =
            GlobalAppContext.ServiceProvider.GetRequiredService<AuthFileRepository>();

        private WxMiniAppBatchRepository wxAppBatch =
            GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppBatchRepository>();

        private ExportTaskRepository exportTaskRepository =
            GlobalAppContext.ServiceProvider.GetRequiredService<ExportTaskRepository>();

        private TemplateRepository templateRepo = GlobalAppContext.ServiceProvider.GetRequiredService<TemplateRepository>();


        private readonly string QRCodePlaceHolder = "mallid";
        private readonly string QRCodePlaceHolder_miniAppId = "miniAppId";

        private HistoryService historyService = new HistoryService();

        #endregion

        /// <summary>
        /// 按条件查询小程序列表
        /// </summary>
        /// <returns></returns>
        public async Task<Pager<WxMiniApp>> GetWxMiniApps(WxMiniApp liteApp, int pageSize, int pageIndex)
        {
            var result = await miniAppRep.GetWxMiniApps(liteApp, pageSize, pageIndex);
            return result;
        }

        public async Task<string> ExportWxMiniApps(WxMiniApp liteApp)
        {
            var apps = await miniAppRep.GetExportWxMiniApps(liteApp);
            if (apps.IsEmptyList())
            {
                throw new McException(ApiReponseCode.ExportFail, "当前查询条件下无任何数据");
            }

            var releaseHistories = await historyService.GetReleaseHistories();
            //生成DataTable
            var dataTable = GetLiteAppsDataTable(apps, releaseHistories);
            //Excel文件名称
            var fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
            //导出Excel
            var relativePath = "ExcelExport/";
            var absolutePath = HttpHelper.GetServerPath(relativePath);
            Util.ExportExcel(dataTable, absolutePath, fileName);
            return Path.Combine(absolutePath,fileName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="liteAppList"></param>
        /// <returns></returns>
        private DataTable GetLiteAppsDataTable(List<WxMiniApp> liteAppList, List<History> releaseHistories)
        {
            var table = new DataTable();
            table.Columns.Add("ID", typeof(string));
            table.Columns.Add("小程序昵称", typeof(string));
            table.Columns.Add("Appid", typeof(string));
            table.Columns.Add("商场", typeof(string));
            table.Columns.Add("线上版本", typeof(string));
            table.Columns.Add("创建时间", typeof(string));
            table.Columns.Add("第一次发布时间", typeof(string));
            table.Columns.Add("更改时间", typeof(string));
            table.Columns.Add("是否标准", typeof(string));
            table.Columns.Add("是否正式", typeof(string));

            foreach (var item in liteAppList)
            {
                var row = table.NewRow();
                row["ID"] = item.ID;
                row["小程序昵称"] = item.Name;
                row["Appid"] = item.AppID;
                row["商场"] = GetAllMallId(item);
                row["线上版本"] = (item.Version == null || item.Version == "系统中暂无此版本") ? "" : item.Version;
                row["第一次发布时间"] = GetFirstReleaseTime(releaseHistories, item.ID);
                row["创建时间"] = item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["更改时间"] = item.LastUpdateTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? "";
                row["是否标准"] = item.VersionType.GetDesc();
                row["是否正式"] = item.ReleaseType.GetDesc();
                table.Rows.Add(row);
            }

            return table;
        }

        private string GetFirstReleaseTime(List<History> releaseHistories, long id)
        {
            if (releaseHistories.IsEmptyList()) return "";
            var appReleaseHistories = releaseHistories.Where(x => x.MiniAppID == id).ToList();
            if (appReleaseHistories.IsEmptyList()) return "";
            appReleaseHistories = appReleaseHistories.OrderBy(x => x.LastUpdateTime).ToList();
            var lastUpdateTime = appReleaseHistories.First().LastUpdateTime;
            if (!lastUpdateTime.HasValue) return "";
            var result = lastUpdateTime.Value.ToString("yyyy-MM-dd HH:mm:ss");
            return result;
        }

        private static string GetAllMallId(WxMiniApp liteApp)
        {
            var mallId = liteApp.MallID.ToString();
            if (liteApp.Malls.IsEmptyList()) return mallId;
            var mallIds = string.Join(",", liteApp.Malls.Where(x => x.MallId != 0).Select(x => x.MallId));
            mallId += "," + mallIds;
            return mallId;
        }

        public async Task<List<string>> GetLiteAppCustomList(string appId)
        {
            //获取小程序提交代码页面
            var requestForWxgetPage = new WxaGetPageRequest()
            {
                access_token = await TokenUtils.GetMiniToken(appId)
            };
            var resultForWxGetPage = await sourceUtil.WxaGetPage(requestForWxgetPage);
            if (resultForWxGetPage.errcode != 0)
            {
                //获取小程序提交代码的页面配置出错
                throw new McException(Code.ApiReponseCode.GetPageConfigFail, resultForWxGetPage.errmsg);
            }

            var data = resultForWxGetPage.page_list;
            if (data.IsEmptyList()) return null;
            var regex = new Regex("^custom[.]*");
            var result = data.Where(x => regex.IsMatch(x)).ToList();
            return result;
        }

        /// <summary>
        /// 给已经发布的小程序提供回滚能力
        /// </summary>
        /// <param name="access_token"></param>
        /// <returns></returns>
        public async Task<Tuple<string, string>> Revert(long miniAppId, string access_token)
        {
            var miniapp = await miniAppRep.GetAsync(miniAppId);
            if (miniapp == null) //不在判断小程序的状态
            {
                //小程序未找到或当前状态不对
                throw new McException(Code.ApiReponseCode.GetLiteAppFail, "");
            }

            WxaRevertCodeReleaseRequest request = new WxaRevertCodeReleaseRequest()
            {
                access_token = access_token
            };
            var response = await sourceUtil.WxaRevertCodeRelease(request);
            if (response.errcode != WXSUCCESSCODE)
            {
                switch (response.errcode)
                {
                    case (int)WxErrorCode.RevertFailed:
                        throw new McException(Code.ApiReponseCode.WxInvokeFail, WxErrorCode.RevertFailed.GetDesc());
                    case (int)WxErrorCode.RevertFailedGrayReleased:
                        throw new McException(Code.ApiReponseCode.WxInvokeFail,
                            WxErrorCode.RevertFailedGrayReleased.GetDesc());
                    default:
                        throw new McException(ApiReponseCode.WxInvokeFail, response.errmsg);
                }
            }

            var revertToVersion = await historyService.GetLastestHistoryReleaseVersion(miniAppId);
            if (!string.IsNullOrEmpty(revertToVersion))
            {
                await miniAppRep.UpdateWxMiniAppVersion(miniAppId, revertToVersion);
            }

            return new Tuple<string, string>(miniapp.CurrentVersion, revertToVersion);
        }

        /// <summary>
        /// 获取小程序相关二维码
        /// </summary>
        /// <returns></returns>
        public string GetQrCode(string access_token)
        {
            WxaGetQrcodeRequest request = new WxaGetQrcodeRequest()
            {
                access_token = access_token
            };
            string result = sourceUtil.WxaGetQrcode(request);
            return result;
        }

        /// <summary>
        /// 获取小程序相关信息
        /// </summary>
        /// <param name="appid"></param>
        /// <returns></returns>
        public async Task<WxMiniApp> GetWxMiniApp(long miniAppId)
        {
            return await miniAppRep.GetWxMiniApp(miniAppId);
        }

        /// <summary>
        /// 查询开放平台授权的小程序列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<WxMiniAppAuth>, long>> GetOpLiteAppList(long mallId, int pageIndex, int pageSize)
        {
            return await op_miniAppRep.GetOpLiteAppList(mallId, pageIndex, pageSize);
        }

        public async Task<GetAccountBasicInfoResponse> GetAccountBasicInfo(string miniToken)
        {
            GetAccountBasicInfoRequest request = new GetAccountBasicInfoRequest()
            {
                access_token = miniToken
            };
            var accountBasicInfo = await baseInfoUtil.GetAccountBasicInfo(request);
            return accountBasicInfo;
        }

        /// <summary>
        /// 添加小程序
        /// </summary>
        /// <param name="liteApp"></param>
        /// <returns></returns>
        public async Task AddWxMiniApp(WxMiniApp liteApp, string miniToken)
        {
            await miniAppRep.AddOne(liteApp);
        }

        /// <summary>
        /// 更新当前小程序的信息
        /// </summary>
        /// <param name="miniApp"></param>
        /// <returns></returns>
        public async Task UpdateMiniApp(WxMiniApp miniApp, string miniToken)
        {
            await miniAppRep.UpdateOne(miniApp);
        }

        /// <summary>
        /// 更新小程序的昵称
        /// </summary>
        /// <param name="miniId"></param>
        /// <param name="miniToken"></param>
        /// <returns></returns>
        public async Task UpdateMiniAppName(long miniId, string miniToken)
        {
            var accountInfo = await GetAccountBasicInfo(miniToken);
            if (accountInfo.IsSuccess())
            {
                if (!string.IsNullOrEmpty(accountInfo?.nickname))
                {
                    await miniAppRep.UpdateName(miniId, accountInfo.nickname);
                }
            }
        }

        #region 提交体验版

        /// <summary>
        /// 提交体验版
        /// </summary>
        /// <returns></returns>
        public async Task<string> SubmitExp(long wxMiniAppID, string miniToken,
            Dictionary<string, object> pluginDic)
        {
            var app = await miniAppRep.GetAsync(wxMiniAppID);
            var config = await configRep.GetAsync(app.ConfigID);
            if (config == null)
            {
                throw new McException(Code.ApiReponseCode.GetPageConfigFail, "请重新添加配置文件");
            }

            //检查隐私协议，如果隐私协议有变更，就同步协议内容
            if (app.Malls != null && app.Malls.Any())
            {
                var newVersion =
                    await ResetUserPrivacy(miniToken, app.Malls.First().MallId, app.AppID, app.PrivacyVersion);
                if (newVersion != app.PrivacyVersion)
                {
                    await miniAppRep.UpdatePrivacyVersion(app.ID, newVersion);
                }
            }

            //覆盖默认的配置选项
            var configParams = GetNormalParams(app);
            if (app.ConfigParams != null)
            {
                //整理小程序的appidlist，顺便兼容以前的数据
                if (app.ConfigParams.Any(l => l.Key == "navigateToMiniProgramAppIdList"))
                {
                    app.ConfigParams["navigateToMiniProgramAppIdList"] =
                        ArrangeAppList(app.ConfigParams["navigateToMiniProgramAppIdList"]);
                }

                foreach (var item in app.ConfigParams)
                {
                    if (configParams.Any(l => l.Key == item.Key))
                    {
                        configParams[item.Key] = item.Value;
                    }
                    else
                    {
                        configParams.Add(item.Key, item.Value);
                    }
                }
            }

            var calcExtJson = MiniAppBuilder.CalculateExtJson(config.ExtJson, configParams);
            var dictionary = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, object>>(calcExtJson);
            dictionary.Add("plugins", pluginDic);
            calcExtJson = Newtonsoft.Json.JsonConvert.SerializeObject(dictionary);
            WxaCommitRequest request = new WxaCommitRequest()
            {
                access_token = miniToken,
                ext_json = calcExtJson,
                template_id = app.Op_TemplateID,
                user_desc = app.Name,
                user_version = app.CurrentVersion
            };

            var result = await sourceUtil.WxaCommit(request);
            if (result.errcode != 0)
            {
                //小程序体验版提交失败
                throw new McException(Code.ApiReponseCode.SubmitExpFail, result.errmsg);
            }

            //更新发布状态
            await miniAppRep.UpdateWxMiniAppState(wxMiniAppID, ReleaseState.SubmitExpSuccess);
            return app.CurrentVersion;
        }

        /// <summary>
        /// 重新设置用户隐私保护指引
        /// </summary>
        /// <param name="miniToken"></param>
        /// <returns></returns>
        public async Task<int> ResetUserPrivacy(string miniToken, long mallId, string appId, int privacyVersion)
        {
            var privacyResponse =
                await Manager.LiteApp2.LiteApp2ServiceClient.GetInstance.GetPrivacySettingDefaultAsync(
                    new GetPrivacySettingDefaultRequest()
                    {
                        MiniAppType = 1,
                        MallId = mallId,
                        AppId = appId
                    });
            if (privacyResponse != null && privacyResponse.Code == 1 && privacyResponse.Data != null)
            {
                SetPrivacySettingRequest settingRequest = new SetPrivacySettingRequest()
                {
                    access_token = miniToken,
                    privacy_ver = 2, //只设置开发版本
                    owner_setting = new SetPrivacySettingOwnerSetting()
                    {
                        notice_method = "小程序弹窗",
                    },
                    setting_list = new List<SetPrivacySettingSettingList>() { }
                };
                //如果协议未变更，则不会进行同步协议
                if (privacyVersion >= privacyResponse.Data.Version)
                {
                    return privacyVersion;
                }

                //填写联系方式
                if (privacyResponse.Data.ContractList.Any(l => l.ContractType == 1))
                {
                    settingRequest.owner_setting.contact_email = privacyResponse.Data.ContractList
                        .First(l => l.ContractType == 1).ContractAddress;
                }

                if (privacyResponse.Data.ContractList.Any(l => l.ContractType == 2))
                {
                    settingRequest.owner_setting.contact_phone = privacyResponse.Data.ContractList
                        .First(l => l.ContractType == 2).ContractAddress;
                }

                if (privacyResponse.Data.ContractList.Any(l => l.ContractType == 3))
                {
                    settingRequest.owner_setting.contact_qq = privacyResponse.Data.ContractList
                        .First(l => l.ContractType == 3).ContractAddress;
                }

                if (privacyResponse.Data.ContractList.Any(l => l.ContractType == 4))
                {
                    settingRequest.owner_setting.contact_weixin = privacyResponse.Data.ContractList
                        .First(l => l.ContractType == 4).ContractAddress;
                }

                foreach (var item in privacyResponse.Data.PrivacyFieldList)
                {
                    settingRequest.setting_list.Add(new SetPrivacySettingSettingList()
                    {
                        privacy_key = item.FieldKey,
                        privacy_text = item.FieldValue
                    });
                }

                if (privacyResponse.Data.CustomPrivacyContext?.CustomPrivacyType != null &&
                    !string.IsNullOrEmpty(privacyResponse.Data.CustomPrivacyContext.PrivacyContent))
                {
                    //需要上传协议
                    var uploadResult = await baseInfoUtil.Uploadprivacyextfile(new UploadprivacyextfileRequest()
                    {
                        access_token = miniToken,
                        privacyContent = privacyResponse.Data.CustomPrivacyContext.PrivacyContent,
                    });
                    if (uploadResult == null || !uploadResult.IsSuccess())
                    {
                        throw new McException(ApiReponseCode.UploadPrivacyFail,
                            ApiReponseCode.UploadPrivacyFail.GetDesc() + ":" + (uploadResult?.errmsg) ?? "");
                    }

                    settingRequest.owner_setting.ext_file_media_id = uploadResult.ext_file_media_id;
                }

                await baseInfoUtil.SetPrivacySetting(settingRequest);
            }
            else
            {
                throw new McException(ApiReponseCode.PrivacyGetFail,
                    ApiReponseCode.PrivacyGetFail.GetDesc() + ":" + privacyResponse.Message);
            }

            return (privacyResponse.Data?.Version) ?? 0;
        }

        /// <summary>
        /// 一般的参数列表，后面转入配置中,最好还是转入数据库中
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        private Dictionary<string, string> GetNormalParams(WxMiniApp app)
        {
            var homePageUrl = GlobalConfigContainerUtil.Instance().HomePageUrl ?? "";
            var domain = GlobalConfigContainerUtil.Instance().DomainUrl ?? "";
            var domain_res = GlobalConfigContainerUtil.Instance().Domain_ResUrl ?? "";
            var domain_dynamicImagePath = GlobalConfigContainerUtil.Instance().domain_dynamicImagePath ?? "";

            Dictionary<string, string> result = new Dictionary<string, string>();
            result.Add("appid", app.AppID);
            result.Add("mallid", app.MallID.ToString());
            result.Add("homePageUrl", homePageUrl + app.MallID.ToString());
            result.Add("needLogin", "true");
            result.Add("domain", domain);
            result.Add("domain_res", domain_res);
            result.Add("shareTitle", "");
            result.Add("shareImrUrl", "");
            result.Add("appName", app.Name);
            result.Add("homePageRoute", "/views/home/index/index");
            result.Add("currentVersion", app.CurrentVersion);
            result.Add("authPageRoute", "/pages/identity/identity");
            result.Add("navigateToMiniProgramAppIdList", "\"" + CARCENTERAPPID + "\"," + "\"" + INVOICEAPPID + "\"");
            result.Add("jifenText", "积分");
            result.Add("goldParadise", "false");
            result.Add("isGroup", "false");
            result.Add("notGetWXLocation", "false");
            result.Add("notSwitchMallByLocation", "false");
            result.Add("domain_dynamicImagePath", domain_dynamicImagePath);
            result.Add("apiurl_hui", GlobalConfigContainerUtil.Instance().HuiApiUrl);
            result.Add("apiurl_tuan", GlobalConfigContainerUtil.Instance().TuanApiUrl);
            result.Add("secretAppId","");
            result.Add("secretKeyPub","");
            result.Add("secretKeyPri","");
            return result;
        }

        /// <summary>
        /// 整理小程序的跳转小程序列表
        /// </summary>
        /// <returns></returns>
        private string ArrangeAppList(string applist)
        {
            string[] defaultAppIDs = new string[] { CARCENTERAPPID, INVOICEAPPID }; //wx12e08615b315e107 为车主平台的appid
            Regex regexForAppID = new Regex("\\w+");
            List<string> list = new List<string>();
            var collection = regexForAppID.Matches(applist);
            foreach (Match item in collection)
            {
                list.Add(item.Value);
            }

            list = list.Union(defaultAppIDs.ToList()).ToList();
            if (list.Count() > 10)
            {
                //目前小程序规定，小程序可以跳转第三方的小程序数量为10个，如果传过来的appid里面包含10个就需要有异常提示
                throw new McException(ApiReponseCode.AppIdListExceedLimit, "当前小程序配置的跳转第三方小程序数量超过微信限制");
            }

            string result = "\"" + string.Join("\",\"", list) + "\"";
            return result;
        }

        #endregion

        /// <summary>
        /// 提交审核小程序
        /// </summary>
        /// <param name="miniToken"></param>
        /// <returns></returns>
        public async Task<string> SubmitAudit(long miniAppId, string miniToken)
        {
            //获取小程序提交代码页面
            WxaGetPageRequest requestForWxgetPage = new WxaGetPageRequest()
            {
                access_token = miniToken
            };
            var resultForWxGetPage = await sourceUtil.WxaGetPage(requestForWxgetPage);
            if (resultForWxGetPage.errcode != 0)
            {
                //获取小程序提交代码的页面配置出错
                throw new McException(Code.ApiReponseCode.GetPageConfigFail, resultForWxGetPage.errmsg);
            }

            //获取小程序的可选类目
            WxaGetCategoryRequest requestForCategory = new WxaGetCategoryRequest()
            {
                access_token = miniToken
            };
            var resultForCategory = await sourceUtil.WxaGetCategory(requestForCategory);
            if (resultForCategory.errcode != 0)
            {
                //获取小程序提交代码的可选类目出错
                throw new McException(Code.ApiReponseCode.GetCategoryFail, resultForCategory.errmsg);
            }

            //获取小程序名称
            var miniapp = await miniAppRep.GetAsync(miniAppId);
            if (miniapp == null || miniapp.CurrentState != ReleaseState.SubmitExpSuccess)
            {
                //小程序未找到或当前状态不对
                throw new McException(Code.ApiReponseCode.GetLiteAppFail, "");
            }

            var template = await templateRepo.GetAsync(miniapp.TemplateID);
            if (template==null||template.IsDel) {
                //模板已删除
                throw new McException(Code.ApiReponseCode.WxaSubmitAuditFail, "未找到模板");
            }
            if (template.IsTrial) {
                //模板是体验版
                throw new McException(Code.ApiReponseCode.WxaSubmitAuditFail, "当前模板为体验版，禁止提交审核，详情请联系研发");
            }

            WxaSubmitAuditRequest request = new WxaSubmitAuditRequest()
            {
                access_token = miniToken,
                item_list = new List<Item>(),
                order_path = miniapp.OrderCenterPage
            };

            foreach (var item in resultForCategory.category_list.Take(5))
            {
                request.item_list.Add(new Item()
                {
                    address = resultForWxGetPage.page_list[0],
                    first_class = item.first_class,
                    first_id = item.first_id,
                    second_class = item.second_class,
                    second_id = item.second_id,
                    tag = miniapp.Name,
                    third_class = item.third_class,
                    third_id = item.third_id,
                    title = miniapp.Name
                });
            }

            var result = await sourceUtil.WxaSubmitAudit(request);
            if (result.errcode != 0)
            {
                //小程序提交审核失败
                throw new McException(Code.ApiReponseCode.WxaSubmitAuditFail, result.errmsg);
            }

            //修改状态
            await miniAppRep.UpdateWxMiniAppState(miniAppId, ReleaseState.SubmitAudit);
            return miniapp.CurrentVersion;
        }

        /// <summary>
        /// 撤销小程序审核
        /// </summary>
        /// <param name="miniToken"></param>
        /// <returns></returns>
        public async Task<string> UndoCodeAudit(long miniAppId, string miniToken)
        {
            //获取小程序
            var miniapp = await miniAppRep.GetAsync(miniAppId);
            if (miniapp == null || miniapp.CurrentState != ReleaseState.SubmitAudit)
            {
                //小程序未找到或当前状态不对
                throw new McException(Code.ApiReponseCode.GetLiteAppFail, "");
            }

            var request = new WxaUndoCodeAuditRequest()
            {
                access_token = miniToken
            };

            var result = await sourceUtil.WxaUndoCodeAudit(request);
            if (result.errcode != 0)
            {
                //小程序撤销审核失败
                if (result.errcode == (int)WxErrorCode.UndoAuditTimesLimit)
                {
                    throw new McException(Code.ApiReponseCode.WxaUndoCodeAuditFail,
                        WxErrorCode.UndoAuditTimesLimit.GetDesc());
                }
                else
                {
                    throw new McException(Code.ApiReponseCode.WxaUndoCodeAuditFail, result.errmsg);
                }
            }

            //修改状态
            await miniAppRep.UpdateWxMiniAppState(miniAppId, ReleaseState.SubmitExpSuccess);
            return miniapp.CurrentVersion;
        }

        /// <summary>
        /// 获取小程序的审核状态
        /// </summary>
        /// <param name="miniToken"></param>
        /// <returns></returns>
        public async Task<Tuple<int, string, string, string>> RefreshMiniAppState(long miniAppId, string miniToken)
        {
            //判断是否是审核中的状态，如果不是直接返回成功
            var miniapp = await miniAppRep.GetAsync(miniAppId);
            if (miniapp.CurrentState != ReleaseState.SubmitAudit)
            {
                return new Tuple<int, string, string, string>(-1, "", "", "");
            }

            //获取最新的状态
            WxaGetLatestAuditStatusRequest request = new WxaGetLatestAuditStatusRequest()
            {
                access_token = miniToken
            };
            var result = await sourceUtil.WxaGetLatestAuditStatus(request);
            if (result.errcode != 0)
            {
                //小程序获取最新的审核状态失败
                throw new McException(Code.ApiReponseCode.WxaGetLatestAuditStatusFail, result.errmsg);
            }

            var failReason = "";
            switch (result.status)
            {
                //审核成功
                case 0:
                    await miniAppRep.UpdateWxMiniAppState(miniAppId, ReleaseState.AuditSuccess);
                    break;
                //审核失败
                case 1:
                    await miniAppRep.UpdateWxMiniAppState(miniAppId, ReleaseState.SubmitExpSuccess, result.reason);
                    failReason = result.reason;
                    break;
                //审核中
                case 2: break;
                default:
                    //审核异常
                    throw new McException(Code.ApiReponseCode.SubmitAuditException, " 状态是：" + result.status);
            }

            return new Tuple<int, string, string, string>(result.status, miniapp.CurrentVersion, result.auditid,
                failReason);
        }

        /// <summary>
        /// 手动更新小程序状态，当特殊情况下状态不对的时候
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <param name="releaseState"></param>
        /// <returns></returns>
        public async Task UpdateMiniState(long miniAppId, ReleaseState releaseState)
        {
            //更新小程序状态
            await miniAppRep.UpdateWxMiniAppState(miniAppId, releaseState);
        }

        /// <summary>
        /// 加急审核
        /// </summary>
        /// <param name="miniToken"></param>
        /// <returns></returns>
        public async Task SpeedupAudit(long miniAppId, string miniToken, string auditId, long userId, string userName)
        {
            //判断是否是审核中的状态，如果不是直接返回成功
            var miniapp = await miniAppRep.GetAsync(miniAppId);

            if (miniapp == null || miniapp.CurrentState != ReleaseState.SubmitAudit)
            {
                throw new McException(Code.ApiReponseCode.SpeedupAuditFail, ApiReponseCode.GetLiteAppFail.GetDesc());
            }

            //调用接口，加急审核
            WxaSpeedupAuditRequest request = new WxaSpeedupAuditRequest()
            {
                access_token = miniToken,
                auditid = Convert.ToInt32(auditId)
            };
            await spAuditRep.InsertAsync(new SpeedupAuditRecord()
            {
                MallId = miniapp.MallID,
                MiniAppID = miniAppId,
                UserId = userId,
                UserName = userName
            });
            var result = await sourceUtil.WxaSpeedupAudit(request);

            if (result.errcode == 89405)
            {
                //小程序加急审核失败
                throw new McException(Code.ApiReponseCode.SpeedupAuditFail,
                    WxErrorCode.SpeedupAuditQuotaFail.GetDesc());
            }
            else if (result.errcode != 0)
            {
                //小程序加急审核失败
                throw new McException(Code.ApiReponseCode.SpeedupAuditFail, result.errmsg);
            }
        }

        /// <summary>
        /// 发布小程序
        /// </summary>
        /// <returns></returns>
        public async Task<string> ReleaseLiteApp(long miniAppId, string miniToken)
        {
            //检查小程序目前是否是已经微信审核通过
            var miniApp = await miniAppRep.GetAsync(miniAppId);
            if (miniApp == null)
            {
                //参数错误
                throw new McException(Code.ApiReponseCode.ParameterError, "");
            }

            //状态不对，直接返回
            if (miniApp.CurrentState != ReleaseState.AuditSuccess)
            {
                return "";
            }

            WxaReleseRequest request = new WxaReleseRequest()
            {
                access_token = miniToken
            };
            var result = await sourceUtil.WxaRelese(request);
            if (result.errcode != 0 && result.errcode != 85052) //85052，是已经发布小程序（app is already released hint），也当成发布成功
            {
                //发布小程序失败
                throw new McException(Code.ApiReponseCode.WxaReleseFail, result.errmsg);
            }

            //更新小程序状态
            await miniAppRep.UpdateWxMiniAppState(miniAppId, ReleaseState.Release);
            return miniApp.CurrentVersion;
        }

        /// <summary>
        /// 移除小程序
        /// </summary>
        /// <returns></returns>
        public async Task DeleteLiteApp(long miniAppId)
        {
            await miniAppRep.DeleteMiniApp(miniAppId);
        }

        public async Task<Tuple<string, string>> UpdateMiniAppVisibility(long miniAppId, string miniToken)
        {
            var miniApp = await miniAppRep.GetAsync(miniAppId);
            if (miniApp == null)
            {
                //参数错误
                throw new McException(Code.ApiReponseCode.ParameterError, "");
            }

            ////状态不对
            //if (miniApp.CurrentState != ReleaseState.Release)
            //{
            //    //小程序未找到或代码未发布
            //    throw new McException(Code.ApiReponseCode.IsNotExistOrNotRelaseError, "");
            //}

            var action = "";
            if (miniApp.IsVisibility.HasValue && !miniApp.IsVisibility.Value)
            {
                //不可见改为可见
                action = "open";
            }
            else
            {
                //可见改为不可见
                action = "close";
            }

            var request = new WxaChangeVisitStatusRequest()
            {
                access_token = miniToken,
                action = action
            };
            var result = await sourceUtil.WxaChangeVisitStatus(request);
            if (result.errcode != 0)
            {
                //发布小程序失败
                throw new McException(Code.ApiReponseCode.WxaChangeVisitStatusFail, result.errmsg);
            }

            //更新小程序可见性
            await miniAppRep.UpdateWxMiniAppVisibility(miniAppId, action == "open" ? true : false);
            var desc = action == "open"
                ? MiniAppHistoryDesc.ModifyingVisible.GetDesc()
                : MiniAppHistoryDesc.ModifyingInvisible.GetDesc();
            return new Tuple<string, string>(miniApp.CurrentVersion, string.Format(desc, miniApp.CurrentVersion));
        }

        public async Task<QRCodeJumpGetResponse> GetQrCodeRule(string miniToken)
        {
            //获取已设置的二维码规则
            QRCodeJumpGetRequest request = new QRCodeJumpGetRequest
            {
                access_token = miniToken
            };
            QRCodeJumpGetResponse response = await qrcodeUtil.QRCodeJumpGet(request);
            return response;
        }

        /// <summary>
        /// 检查校验文件
        /// </summary>
        /// <returns></returns>
        private async Task checkAuthFile(WxMiniApp liteApp, string miniToken, string updator)
        {
            #region 获取校验文件内容,并存入数据库中

            //获取校验文件内容
            QRCodeJumpDownloadRequest requestForQRCode = new QRCodeJumpDownloadRequest()
            {
                access_token = miniToken
            };
            var resultForQRCode = await qrcodeUtil.QRCodeJumpDownload(requestForQRCode);
            if (resultForQRCode.errcode != 0)
            {
                //获取获取校验文件名称及内容出错
                throw new McException(Code.ApiReponseCode.GetAuthFileFail, resultForQRCode.errmsg);
            }

            //小程序校验文件和内容存入小程序数据库中
            if (!await authFileRep.IsExists(liteApp.MallID, liteApp.AppID))
            {
                var authFile = new AuthFile()
                {
                    Name = resultForQRCode.file_name.Replace(".txt", ""),
                    AppID = liteApp.AppID,
                    AuthContent = resultForQRCode.file_content,
                    MallID = liteApp.MallID,
                    CreateTime = DateTime.Now,
                    Creator = updator,
                    IsDel = false,
                    LastUpdateTime = DateTime.Now,
                    Updator = updator
                };
                await authFileRep.AddOne(authFile);
            }

            #endregion
        }

        /// <summary>
        /// 设置普通二维码
        /// </summary>
        /// <param name="miniToken"></param>
        /// <returns></returns>
        public async Task SetQrCode(long miniAppId, string miniToken, string appID, string name,
            List<Tuple<string, long>> codeArray)
        {
            //获取小程序名称
            var liteApp = await miniAppRep.GetAsync(miniAppId);
            if (liteApp == null || string.IsNullOrEmpty(liteApp.Version) || liteApp.Version == "系统中暂无此版本")
            {
                //小程序未找到或代码未发布
                throw new McException(ApiReponseCode.IsNotExistOrNotRelaseError,
                    ApiReponseCode.IsNotExistOrNotRelaseError.GetDesc());
            }

            await checkAuthFile(liteApp, miniToken, name);


            //获取已设置的二维码规则
            QRCodeJumpGetRequest request = new QRCodeJumpGetRequest
            {
                access_token = miniToken
            };
            QRCodeJumpGetResponse response = await qrcodeUtil.QRCodeJumpGet(request);
            var prefixList =
                response.Rule_List?.Select(it => it.prefix)
                    .ToList()??new List<string>(); //这些数据包括已经发布的和未发布的，发布分二个步骤，第一先添加数据（未发布），第二再进行发布（发布），第二步可能出错

            #region 去重
            codeArray = codeArray.DistinctBy(t => new { t.Item1, t.Item2 }).ToList();
            #endregion
            foreach (var itemUrl in codeArray)
            {
                string prefixUrl =
                    MiniAppBuilder.NormalizeExtJson(itemUrl.Item1, QRCodePlaceHolder, itemUrl.Item2.ToString());
                prefixUrl = MiniAppBuilder.NormalizeExtJson(prefixUrl, QRCodePlaceHolder_miniAppId,
                    miniAppId.ToString()); //替换miniapp逻辑
                if (!prefixList.Contains(prefixUrl))
                {
                    #region 设置小程序二维码规则
                    //1、设置小程序二维码规则
                    QRCodeJumpAddRequest requestForQrCodeAdd = new QRCodeJumpAddRequest()
                    {
                        access_token = miniToken,
                        prefix = prefixUrl,
                        permit_sub_rule = "1",
                        path = LiteAppActionPath,
                        open_version = "3",
                        is_edit = "0"
                    };

                    var resultQrCode = await qrcodeUtil.QRCodeJumpAdd(requestForQrCodeAdd);
                    if (resultQrCode.errcode != 0)
                    {
                        //添加二维码规则失败
                        throw new McException(Code.ApiReponseCode.QRCodeJumpAddFail,
                            resultQrCode.errcode + " " + resultQrCode.errmsg);
                    }

                    #endregion

                    #region 发布小程序二维码规则

                    //2、发布小程序二维码规则

                    await QRCodeJumpPublish(requestForQrCodeAdd.prefix, miniToken);

                    #endregion
                }
                else //已经设置了数据，但是状态不处于发布状态，要重新发布一下
                {
                    var prefix = response.Rule_List.FirstOrDefault(x => x.prefix == prefixUrl);
                    if (prefix != null && prefix.state != "2")
                    {
                        await QRCodeJumpPublish(prefixUrl, miniToken);
                    }
                }
            }

            //删除没有选中的二维码规则
            foreach (var prefix in prefixList)
            {
                //不删除通用码的链接
                if (prefix.Contains("/a/code/") || prefix.Contains("/a/code2/"))
                {
                    continue;
                }

                var isExist = false;
                foreach (var itemUrl in codeArray)
                {
                    string prefixUrl =
                        MiniAppBuilder.NormalizeExtJson(itemUrl.Item1, QRCodePlaceHolder, itemUrl.Item2.ToString());
                    prefixUrl = MiniAppBuilder.NormalizeExtJson(prefixUrl, QRCodePlaceHolder_miniAppId,
                        miniAppId.ToString());
                    if (prefix == prefixUrl)
                    {
                        isExist = true;
                        break;
                    }
                }

                if (!isExist)
                {
                    //删除小程序二维码规则
                    QRCodeJumpDeleteRequest requestForQrCodeDelete = new QRCodeJumpDeleteRequest()
                    {
                        access_token = miniToken,
                        prefix = prefix
                    };
                    var resultQrCode = await qrcodeUtil.QRCodeJumpDelete(requestForQrCodeDelete);
                    if (resultQrCode.errcode != 0)
                    {
                        //删除二维码规则失败
                        throw new McException(Code.ApiReponseCode.QRCodeJumpDeleteFail,
                            resultQrCode.errcode + " " + resultQrCode.errmsg);
                    }
                }
            }

            return;
        }

        /// <summary>
        /// 添加普通二维码
        /// </summary>
        public async Task AddSimpleQRCode(WxMiniApp wxMiniApp, string miniToken, string prefixUrl, string updator)
        {
            await checkAuthFile(wxMiniApp, miniToken, updator);

            //1、设置小程序二维码规则
            QRCodeJumpAddRequest requestForQrCodeAdd = new QRCodeJumpAddRequest()
            {
                access_token = miniToken,
                prefix = prefixUrl,
                permit_sub_rule = "1",
                path = LiteAppActionPath,
                open_version = "3",
                is_edit = "0"
            };

            var resultQrCode = await qrcodeUtil.QRCodeJumpAdd(requestForQrCodeAdd);
            if (resultQrCode.errcode != 0 && resultQrCode.errcode != 85071) //85071 表示未发布
            {
                //添加二维码规则失败
                throw new McException(Code.ApiReponseCode.QRCodeJumpAddFail,
                    resultQrCode.errcode + " " + resultQrCode.errmsg);
            }

            //2、发布小程序二维码规则

            await QRCodeJumpPublish(requestForQrCodeAdd.prefix, miniToken);
        }

        /// <summary>
        /// 删除普通二维码
        /// </summary>
        public async Task RemoveSimpleQRCode(string miniToken, string prefix)
        {
            QRCodeJumpDeleteRequest requestForQrCodeDelete = new QRCodeJumpDeleteRequest()
            {
                access_token = miniToken,
                prefix = prefix
            };
            var resultQrCode = await qrcodeUtil.QRCodeJumpDelete(requestForQrCodeDelete);
            if (resultQrCode.errcode != 0)
            {
                //删除二维码规则失败
                throw new McException(Code.ApiReponseCode.QRCodeJumpDeleteFail,
                    resultQrCode.errcode + " " + resultQrCode.errmsg);
            }
        }


        private async Task QRCodeJumpPublish(string prefix, string miniToken)
        {
            QRCodeJumpPublishRequest requestForQrCodePublish = new QRCodeJumpPublishRequest()
            {
                prefix = prefix,
                access_token = miniToken
            };

            var resultPublish = await qrcodeUtil.QRCodeJumpPublish(requestForQrCodePublish);
            if (resultPublish.errcode != 0)
            {
                //发布二维码规则失败
                throw new McException(Code.ApiReponseCode.QRCodeJumpPublishFail,
                    resultPublish.errcode + " " + resultPublish.errmsg);
            }
        }

        #region 插件管理

        public async Task UpdateAppliedLive(long miniAppId)
        {
            await miniAppRep.UpdateAppliedLive(miniAppId);
        }

        public async Task<List<PluginData>> GetPluginList(string appId)
        {
            var request = new WxaPluginRequest()
            {
                access_token = await TokenUtils.GetMiniToken(appId),
                action = "list"
            };
            var response = await sourceUtil.WxaPlugin(request);
            if (response.errcode != 0) return null;
            return response.plugin_list;
        }


        /// <summary>
        /// 申请插件
        /// </summary>
        /// <param name="pluginAppId"></param>
        /// <param name="appId"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> ApplyPlugin(string pluginAppId, string appId)
        {
            var request = new WxaPluginRequest()
            {
                access_token = await TokenUtils.GetMiniToken(appId),
                action = "apply",
                plugin_appid = pluginAppId
            };
            var response = await sourceUtil.WxaPlugin(request);
            if (response.errcode != 0) return new Tuple<bool, string>(false, response.errmsg);
            return new Tuple<bool, string>(true, "");
        }

        /// <summary>
        /// 升级插件
        /// </summary>
        /// <param name="pluginAppId"></param>
        /// <param name="appId"></param>
        /// <param name="Version"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> UpgradePluginModel(string pluginAppId, string appId, string Version)
        {
            var request = new WxaPluginRequest()
            {
                access_token = await TokenUtils.GetMiniToken(appId),
                action = "update",
                plugin_appid = pluginAppId,
                user_version = Version
            };
            var response = await sourceUtil.WxaPlugin(request);
            if (response.errcode != 0) return new Tuple<bool, string>(false, response.errmsg);
            return new Tuple<bool, string>(true, "");
        }

        #endregion

        public async Task<List<WxMiniApp>> GetLiteAppMalls(long? mallId)
        {
            return await miniAppRep.GetLiteAppMalls(mallId);
        }

        public List<WxMiniApp> GetMallList()
        {
            int pageIndex = 1;
            int pageSize = 300;
            var allMalls = new List<WxMiniApp>();
            List<WxMiniApp> malls = null;
            do
            {
                malls = GetPageMallList(pageIndex, pageSize);
                if (malls.IsEmptyList()) break;
                allMalls.AddRange(malls);
                pageIndex++;
            } while (malls != null && pageSize == malls.Count);

            return allMalls;
        }

        private List<WxMiniApp> GetPageMallList(int pageIndex, int pageSize)
        {
            try
            {
                var request = new GetMallListRequest
                {
                    Status = 1,
                    PageIndex = pageIndex,
                    PageSize = pageSize
                };
                var result = Mc.Mall.Client.APIClient.GetInstance.GetMallList(request);
                if (result != null && result.Data != null & result.Data.Count > 0)
                {
                    return result.Data.Select(x => new WxMiniApp { MallID = x.MallID, MallName = x.MallName }).ToList();
                }

                return new List<WxMiniApp>();
            }
            catch (Exception ex)
            {
                return new List<WxMiniApp>();
            }
        }

        /// <summary>
        /// 修改小程序的模板是否可跳转小程
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <returns></returns>
        public async Task<Tuple<string, string>> UpdateJumpAttribute(long miniAppId)
        {
            var miniApp = await miniAppRep.GetAsync(miniAppId);
            if (miniApp == null)
            {
                //参数错误
                throw new McException(Code.ApiReponseCode.ParameterError, "");
            }

            var isCanJump = false;
            if ((!miniApp.IsCanJump.HasValue) || (miniApp.IsCanJump.HasValue && !miniApp.IsCanJump.Value))
            {
                //不可跳转改为可跳转
                isCanJump = true;
            }
            else if (miniApp.IsCanJump.HasValue && miniApp.IsCanJump.Value)
            {
                //可跳转改为不可跳转
                isCanJump = false;
            }

            //更新小程序模板是否可跳转小程序
            await miniAppRep.UpdateJumpAttribute(miniAppId, isCanJump);
            var desc = isCanJump == true
                ? MiniAppHistoryDesc.ModifyingJumpAttribute.GetDesc()
                : MiniAppHistoryDesc.ModifyingUnJumpAttribute.GetDesc();
            return new Tuple<string, string>(miniApp.CurrentVersion, string.Format(desc, miniApp.CurrentVersion));
        }

        /// <summary>
        /// 验证两个字典是否相等
        /// </summary>
        /// <param name="sourceDictionary"></param>
        /// <param name="targetDictionary"></param>
        /// <returns></returns>
        public bool EqualDictionary(Dictionary<string, string> sourceDictionary,
            Dictionary<string, string> targetDictionary)
        {
            //空字典直接返回False,即使是两个都是空字典,也返回False
            if (sourceDictionary == null && targetDictionary != null ||
                sourceDictionary != null && targetDictionary == null)
            {
                return false;
            }

            if (object.ReferenceEquals(sourceDictionary, targetDictionary))
            {
                return true;
            }

            //如果字典键值对书目不同，则不相等
            if (sourceDictionary.Count != targetDictionary.Count)
            {
                return false;
            }

            //比较两个字典的Key与Value
            foreach (var item in sourceDictionary)
            {
                //如果目标字典不包含源字典任意一项,则不相等
                if (!targetDictionary.ContainsKey(item.Key))
                {
                    return false;
                }

                //如果同一个字典项的值不相等,则不相等
                if (!targetDictionary[item.Key].Equals(item.Value))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 查询服务商的当月提审限额（quota）和加急次数
        /// </summary>
        /// <returns></returns>
        public async Task<WxaQueryQuotaResponse> GetMonthStatisticData()
        {
            var liteApps = await miniAppRep.GetLiteAppAppIds();
            if (liteApps.IsEmptyList()) return null;
            var app = liteApps.FirstOrDefault(x =>
                !string.IsNullOrEmpty(x.Version) && x.Version != "系统中暂无此版本" && !string.IsNullOrEmpty(x.AppID));
            if (app == null)
            {
                app = liteApps.FirstOrDefault(x => !string.IsNullOrEmpty(x.AppID));
                if (app == null) return null;
            }

            var result = await sourceUtil.WxMiniAppQueryQuota(new WxaQueryQuotaRequest()
            {
                access_token = await TokenUtils.GetMiniToken(app.AppID)
            });
            if (result.errcode != 0)
            {
                throw new McException(Code.ApiReponseCode.WxaQueryQuotaFail, result.errmsg);
            }

            return result;
        }


        #region 隐私接口更新

        /// <summary>
        /// 隐私接口更新
        /// </summary>
        /// <param name="wxMiniApp"></param>
        /// <param name="miniToken"></param>
        /// <returns></returns>
        public async Task<bool> UpdatePrivacyInterface(WxMiniApp wxMiniApp, string miniToken, bool justGet)
        {
            //如果申请成功了，就不用在申请了
            if (wxMiniApp.PrivacyInterfaceApplySuccess)
            {
                return true;
            }

            var setResult = false;
            var privacyInterfaceGetResponse = await privacyUtil.GetPrivacyInterface(new GetPrivacyInterfaceRequest()
            {
                access_token = miniToken
            });
            if (privacyInterfaceGetResponse != null)
            {
                List<PrivacyInterfaceApply> applies = privacyInterfaceGetResponse.interface_list.Select(l =>
                    new PrivacyInterfaceApply()
                    {
                        ApiName = l.api_name,
                        Status = l.status,
                        ApiDesc = l.api_desc,
                        ApplyTime = l.apply_time,
                        AuditId = l.audit_id,
                        FailReason = l.fail_reason
                    }).ToList();
                wxMiniApp.PrivacyInterfaceApply = applies;
                wxMiniApp.PrivacyInterfaceApplySuccess = false;
                if (applies.Any(l => l.ApiName == "wx.chooseAddress" && l.Status == "5") &&
                    applies.Any(l => l.ApiName == "wx.getLocation" && l.Status == "5"))
                {
                    wxMiniApp.PrivacyInterfaceApplySuccess = true;
                }

                await miniAppRep.UpdatePrivacyInterface(wxMiniApp);

                //直接跳转走
                if (!justGet)
                {
                    return setResult;
                }

                var chooseAddressItem =
                    privacyInterfaceGetResponse.interface_list.FirstOrDefault(l => l.api_name == "wx.chooseAddress");
                if (chooseAddressItem != null && (new string[] { "1", "2", "4" }).Contains(chooseAddressItem.status))
                {
                    var ApplyResultForChooseAddr = await privacyUtil.ApplyPrivacyInterface(
                        new ApplyPrivacyInterfaceRequest()
                        {
                            access_token = miniToken,
                            api_name = "wx.chooseAddress",
                            content = "商场在线上开展电商/积分商城等业务，需要向用户邮寄物品，故而需要使用到收货地址授权",
                            pic_list = new List<string>()
                                {
                                    "https://i1.mallcoo.cn/sp_mall/8f15p883-af17-464e-b894-53b0a674d9ca.jpg"
                                }
                        });
                    if (!ApplyResultForChooseAddr.IsSuccess())
                        await historyService.AddHistory(wxMiniApp.ID, MiniAppEventType.PrivateInterfaceApply, "系统管理员",
                            "", "", "wx.chooseAddress发起申请，提审ID：" + ApplyResultForChooseAddr.audit_id);
                    setResult = true;
                }

                var getLocationItem =
                    privacyInterfaceGetResponse.interface_list.FirstOrDefault(l => l.api_name == "wx.getLocation");
                if (getLocationItem != null && (new string[] { "1", "2", "4" }).Contains(getLocationItem.status))
                {
                    //集团版本
                    if (wxMiniApp.ConfigParams.Any(l => (l.Key.ToUpper() == "ISGROUP" && l.Value.ToUpper() == "TRUE")))
                    {
                        var applyResultForGetLocation = await privacyUtil.ApplyPrivacyInterface(
                            new ApplyPrivacyInterfaceRequest()
                            {
                                access_token = miniToken,
                                api_name = "wx.getLocation",
                                content = "提供商场内地图导航和支持券等依赖于地理位置业务的使用",
                                pic_list = new List<string>()
                                {
                                    "https://i1.mallcoo.cn/sp_mall/736du563-3055-49da-af4e-caeb723e0af6_500x1_3_0_0.png",
                                    "https://i1.mallcoo.cn/sp_mall/7d65u22a-5e4f-44ab-9411-e1663302aec6_500x1_3_0_0.jpg"
                                }
                            });
                        await historyService.AddHistory(wxMiniApp.ID, MiniAppEventType.PrivateInterfaceApply, "系统管理员",
                            "", "", "wx.getLocation发起申请，提审ID：" + applyResultForGetLocation.audit_id);
                    }
                    else
                    {
                        var applyResultForGetLocation = await privacyUtil.ApplyPrivacyInterface(
                            new ApplyPrivacyInterfaceRequest()
                            {
                                access_token = miniToken,
                                api_name = "wx.getLocation",
                                content = "提供商场内地图导航和支持券等依赖于地理位置业务的使用",
                                pic_list = new List<string>()
                                {
                                    "https://i1.mallcoo.cn/sp_mall/736du563-3055-49da-af4e-caeb723e0af6_500x1_3_0_0.png",
                                    "https://i1.mallcoo.cn/sp_mall/7d65u22a-5e4f-44ab-9411-e1663302aec6_500x1_3_0_0.jpg"
                                }
                            });
                        await historyService.AddHistory(wxMiniApp.ID, MiniAppEventType.PrivateInterfaceApply, "系统管理员",
                            "", "", "wx.getLocation发起申请，提审ID：" + applyResultForGetLocation.audit_id);
                    }

                    setResult = true;
                }
            }

            return setResult;
        }

        #endregion

        #region 刷小程序类目

        /// <summary>
        /// 添加小程序类目
        /// </summary>
        /// <param name="miniToken"></param>
        /// <returns></returns>
        public async Task<bool> AddCategory(string miniToken)
        {
            var result = await sourceUtil.WxaAddCategory(new WxaAddCategoryRequest()
            {
                access_token = miniToken,
                categories = new List<WxaAddCategoryEntity>()
                {
                    new WxaAddCategoryEntity()
                    {
                        first = 150,
                        second = 666
                    }
                }
            });
            return result.IsSuccess();
        }

        #endregion

        #region 刷订单中心页面

        /// <summary>
        /// 添加订单中心页面
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <param name="orderCenterPage"></param>
        /// <returns></returns>
        public async Task AddOrderCenterPage(long miniAppId, string orderCenterPage)
        {
            await miniAppRep.AddOrderCenterPage(miniAppId, orderCenterPage);
        }

        #endregion
    }
}