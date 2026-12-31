using Mallcoo.LiteApp.Alipay;
using Mallcoo.LiteApp.AlipayEntity.BaseInfo;
using Mallcoo.LiteApp.AlipayEntity.SourceCode;
using Mallcoo.LiteApp.AlipayEntity.Url;
using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Http;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.DataAccess;
using Mallcoo.LiteApp.DataAccess.lite;
using Mallcoo.LiteApp.DataAccess.op;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Entity.MiniApp;
using Mallcoo.LiteApp.Enum;
using Mallcoo.OPService.Entity;
using Mc.Mall.Service.ContractModel;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;

namespace Mallcoo.LiteApp.Service
{
    public class AliMiniAppService
    {
        #region init

        private AliSourceCodeUtil sourceUtil = new AliSourceCodeUtil(new LiteLogService());
        private AliQRCodeUtil qrcodeUtil = new AliQRCodeUtil(new LiteLogService());
        private AliBaseInfoUtil baseInfoUtil = new AliBaseInfoUtil(new LiteLogService());
        private const int AliSUCCESSCODE = 0;

        //小程序功能页面
        private readonly string LiteAppActionPath = "v/index/index";

        private AliMiniAppRepository miniAppRep = GlobalAppContext.ServiceProvider.GetRequiredService<AliMiniAppRepository>();

        /// <summary>
        /// 开放平台
        /// </summary>
        private AppAuthRepository op_miniAppRep = GlobalAppContext.ServiceProvider.GetRequiredService<AppAuthRepository>();

        /// <summary>
        /// 小程序配置
        /// </summary>
        private ConfigRepository configRep = GlobalAppContext.ServiceProvider.GetRequiredService<ConfigRepository>();

        private TemplateRepository templateRepository = GlobalAppContext.ServiceProvider.GetRequiredService<TemplateRepository>();
        private BindQrCodeRepository bindQrCodeRepository = GlobalAppContext.ServiceProvider.GetRequiredService<BindQrCodeRepository>();
        private QRCodeBusinessConfigRepository qRCodeBusinessConfigRepository = GlobalAppContext.ServiceProvider.GetRequiredService<QRCodeBusinessConfigRepository>();

        /// <summary>
        /// 认证文件
        /// </summary>
        private AuthFileRepository authFileRep = GlobalAppContext.ServiceProvider.GetRequiredService<AuthFileRepository>();

        private readonly string QRCodePlaceHolder = "mallid";
        private readonly string QRCodePlaceHolder_miniAppId = "miniAppId";

        private HistoryService historyService = new HistoryService();
        private TemplateRepository templateRepo = GlobalAppContext.ServiceProvider.GetRequiredService<TemplateRepository>();

        #endregion

        /// <summary>
        /// 按条件查询小程序列表
        /// </summary>
        /// <returns></returns>
        public async Task<Pager<AliMiniApp>> GetAliMiniApps(AliMiniApp liteApp, int pageSize, int pageIndex)
        {
            var result = await miniAppRep.GetAliMiniApps(liteApp, pageSize, pageIndex);
            return result;
        }

        public async Task<string> ExportAliMiniApps(AliMiniApp liteApp)
        {
            var apps = await miniAppRep.GetExportAliMiniApps(liteApp);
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
        private DataTable GetLiteAppsDataTable(List<AliMiniApp> liteAppList, List<History> releaseHistories)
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

        private static string GetAllMallId(AliMiniApp liteApp)
        {
            var mallId = liteApp.MallID.ToString();
            if (liteApp.Malls.IsEmptyList()) return mallId;
            var mallIds = string.Join(",", liteApp.Malls.Where(x => x.MallId != 0).Select(x => x.MallId));
            if (liteApp.Malls.Any(l => l.MallId == liteApp.MallID))
            {
                return mallIds;
            }
            else
            {
                mallId += "," + mallIds;
            }
            return mallId;
        }

        /// <summary>
        /// 给已经发布的小程序提供回滚能力
        /// </summary>
        /// <param name="access_token"></param>
        /// <returns></returns>
        public async Task<Tuple<string, string>> Revert(long miniAppId, string access_token)
        {
            var miniapp = await miniAppRep.GetAsync(miniAppId);
            if (miniapp == null)//不在判断小程序的状态
            {
                //小程序未找到或当前状态不对
                throw new McException(Code.ApiReponseCode.GetLiteAppFail, "");
            }
            MiniVersionRollbackEntity request = new MiniVersionRollbackEntity()
            {
                authToken = access_token,
                app_version = miniapp.Version
            };
            var response = await sourceUtil.MiniVersionRollback(request);
            if (!response.IsSuccess())
            {
                throw new McException(Code.ApiReponseCode.AliMiniAppRevertFail, ApiReponseCode.AliMiniAppRevertFail.GetDesc());
            }
            var revertToVersion = await historyService.GetAliLastestHistoryReleaseVersion(miniAppId);
            if (!string.IsNullOrEmpty(revertToVersion))
            {
                await miniAppRep.UpdateAliMiniAppVersion(miniAppId, revertToVersion);
            }
            return new Tuple<string, string>(miniapp.CurrentVersion, revertToVersion);
        }

        /// <summary>
        /// 体验版查询接口，可获取小程序相关二维码
        /// </summary>
        /// <returns></returns>
        public async Task<string> RefreshExp(long miniAppId, string access_token)
        {
            var miniapp = await miniAppRep.GetAsync(miniAppId);
            if (miniapp == null)//不在判断小程序的状态
            {
                //小程序未找到或当前状态不对
                throw new McException(Code.ApiReponseCode.GetLiteAppFail, "");
            }
            MiniExperienceQueryEntity entity = new MiniExperienceQueryEntity()
            {
                app_version = miniapp.CurrentVersion,
                authToken = access_token
            };
            var response = await sourceUtil.MiniExperienceQuery(entity);
            if (response.IsSuccess())
            {
                //修改状态
                await miniAppRep.UpdateAliMiniAppState(miniAppId, ReleaseState.SubmitExpSuccess, "", response.exp_qr_code_url);
            }
            return miniapp.CurrentVersion;
        }

        /// <summary>
        /// 获取小程序相关信息
        /// </summary>
        /// <param name="appid"></param>
        /// <returns></returns>
        public async Task<AliMiniApp> GetAliMiniApp(long miniAppId)
        {
            return await miniAppRep.GetAliMiniApp(miniAppId);
        }



        /// <summary>
        /// 查询支付宝授权的小程序列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<AppAuth>, long>> GetOpAliLiteAppList(long mallId, int pageIndex, int pageSize)
        {
            return await op_miniAppRep.GetAliLiteAppList(mallId, pageIndex, pageSize);
        }

        /// <summary>
        /// 添加小程序
        /// </summary>
        /// <param name="liteApp"></param>
        /// <returns></returns>
        public async Task AddAliMiniApp(AliMiniApp liteApp, string miniToken)
        {
            await miniAppRep.AddOne(liteApp);
        }

        /// <summary>
        /// 更新当前小程序的信息
        /// </summary>
        /// <param name="miniApp"></param>
        /// <returns></returns>
        public async Task UpdateMiniApp(AliMiniApp miniApp, string miniToken)
        {
            await miniAppRep.UpdateOne(miniApp);
        }


        #region 提交构建

        /// <summary>
        /// 提交体验版
        /// </summary>
        /// <returns></returns>
        public async Task<string> SubmitBuild(long AliMiniAppID, string miniToken)
        {
            var app = await miniAppRep.GetAsync(AliMiniAppID);
            var config = await configRep.GetAsync(app.ConfigID);

            if (config == null)
            {
                throw new McException(Code.ApiReponseCode.GetPageConfigFail, "请重新添加配置文件");
            }

            //覆盖默认的配置选项
            var configParams = GetNormalParams(app);

            if (app.ConfigParams != null)
            {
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
            MiniVersionUploadEntity request = new MiniVersionUploadEntity()
            {
                authToken = miniToken,
                //这个地方支持修改成随机的版本号
                app_version = app.CurrentVersion,
                ext = calcExtJson.Replace("\n", ""),
                template_id = GlobalConfigContainerUtil.Instance().AliTemplateMiniAppId,
                template_version = app.CurrentVersion
            };
            var result = await sourceUtil.miniVersionUpload(request);
            if (!result.IsSuccess())
            {
                //小程序体验版提交失败
                throw new McException(Code.ApiReponseCode.SubmitBuildFail, result.msg);
            }
            //更新发布状态 todo:这边的状态不是体验版本，是构建中的版本，构建成功之后才会将数据更新成体验版本
            await miniAppRep.UpdateAliMiniAppState(AliMiniAppID, ReleaseState.BuildSubmitSuccess);
            return app.CurrentVersion;
        }

        private string GetTempVersion(AliMiniApp app)
        {
            return "1.1." + (app.TempVersion + 1);
        }

        #endregion



        #region 提交体验版

        /// <summary>
        /// 提交体验版
        /// </summary>
        /// <returns></returns>
        public async Task<string> SubmitExp(long AliMiniAppID, string miniToken)
        {
            var app = await miniAppRep.GetAsync(AliMiniAppID);
            MiniExperienceCreateEntity request = new MiniExperienceCreateEntity()
            {
                authToken = miniToken,
                app_version = app.CurrentVersion
            };

            var result = await sourceUtil.MiniExperienceCreate(request);
            if (!result.IsSuccess())
            {
                //小程序体验版提交失败
                throw new McException(Code.ApiReponseCode.SubmitExpFail, result.msg);
            }
            //更新发布状态 todo:这边的状态不是体验版本，是构建中的版本，构建成功之后才会将数据更新成体验版本
            await miniAppRep.UpdateAliMiniAppState(AliMiniAppID, ReleaseState.SubmitExping);
            return app.CurrentVersion;
        }

        /// <summary>
        /// 一般的参数列表，后面转入配置中,最好还是转入数据库中
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        private Dictionary<string, string> GetNormalParams(AliMiniApp app)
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
            result.Add("jifenText", "积分");
            result.Add("goldParadise", "false");
            result.Add("isGroup", "false");
            result.Add("notGetAliLocation", "false");
            result.Add("domain_dynamicImagePath", domain_dynamicImagePath);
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
            //获取小程序名称
            var miniapp = await miniAppRep.GetAsync(miniAppId);
            if (miniapp == null || miniapp.CurrentState != ReleaseState.SubmitExpSuccess)
            {
                //小程序未找到或当前状态不对
                throw new McException(Code.ApiReponseCode.GetLiteAppFail, "");
            }
            var template = await templateRepo.GetAsync(miniapp.TemplateID);
            if (template == null || template.IsDel)
            {
                //模板已删除
                throw new McException(Code.ApiReponseCode.WxaSubmitAuditFail, "未找到模板");
            }
            if (template.IsTrial)
            {
                //模板是体验版
                throw new McException(Code.ApiReponseCode.WxaSubmitAuditFail, "当前模板为体验版，禁止提交审核，详情请联系研发");
            }

            MiniVersionAuditApplyEntity miniVersionAuditApplyEntity = new MiniVersionAuditApplyEntity()
            {
                app_version = miniapp.CurrentVersion,
                authToken = miniToken,
                version_desc = template.Introduce
            };

            var auditResult = await sourceUtil.MiniVersionAuditApply(miniVersionAuditApplyEntity);
            if (!auditResult.IsSuccess())
            {
                //小程序提交审核失败
                throw new McException(Code.ApiReponseCode.WxaSubmitAuditFail, auditResult.msg);
            }

            //修改状态
            await miniAppRep.UpdateAliMiniAppState(miniAppId, ReleaseState.SubmitAudit);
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

            MiniVersionAuditCancelEntity miniVersionAuditCancelEntity = new MiniVersionAuditCancelEntity()
            {
                appId = miniapp.AppID,
                authToken = miniToken
            };
            var auditCancelResult = await sourceUtil.MiniVersionAuditCancel(miniVersionAuditCancelEntity);
            if (!auditCancelResult.IsSuccess())
            {
                throw new McException(Code.ApiReponseCode.WxaUndoCodeAuditFail, auditCancelResult.msg);
            }

            //修改状态
            await miniAppRep.UpdateAliMiniAppState(miniAppId, ReleaseState.SubmitExpSuccess);
            return miniapp.CurrentVersion;
        }

        /// <summary>
        /// 刷新构建状态
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <param name="miniToken"></param>
        /// <returns></returns>
        public async Task<Tuple<string, string, string>> RefreshBuildState(long miniAppId, string miniToken)
        {
            //判断是否是审核中的状态，如果不是直接返回成功
            var miniapp = await miniAppRep.GetAsync(miniAppId);
            string failReason = string.Empty;
            MiniVersionBuildQueryEntity entity = new MiniVersionBuildQueryEntity()
            {
                app_version = miniapp.CurrentVersion,
                authToken = miniToken
            };
            var miniVersionBuildQueryResult = await sourceUtil.MiniVersionBuildQuery(entity);
            if (!miniVersionBuildQueryResult.IsSuccess())
            {
                //小程序获取最新的审核状态失败
                throw new McException(Code.ApiReponseCode.WxaGetLatestAuditStatusFail, miniVersionBuildQueryResult.msg);
            }
            //小程序版本状态
            //INIT-开发中，AUDITING-审核中，WAIT_RELEASE-审核通过，AUDIT_REJECT-审核驳回，RELEASE-已上架，GRAY-灰度中，OFFLINE-下架
            switch (miniVersionBuildQueryResult.create_status)
            {
                //审核成功
                case "2":
                case "6":
                    await miniAppRep.UpdateAliMiniAppState(miniAppId, ReleaseState.BuildSuccess);
                    break;
                //审核失败
                case "3":
                case "5":
                    await miniAppRep.UpdateAliMiniAppState(miniAppId, ReleaseState.NotSubmitExp, "");
                    failReason = "";
                    break;
            }
            return new Tuple<string, string, string>(miniVersionBuildQueryResult.create_status, miniapp.CurrentVersion, failReason);
        }



        /// <summary>
        /// 获取小程序的审核状态
        /// </summary>
        /// <param name="miniToken"></param>
        /// <returns></returns>
        public async Task<Tuple<string, string, string>> RefreshMiniAppAduitState(long miniAppId, string miniToken)
        {
            //判断是否是审核中的状态，如果不是直接返回成功
            var miniapp = await miniAppRep.GetAsync(miniAppId);
            string failReason = string.Empty;
            //if (miniapp.CurrentState != ReleaseState.SubmitExping)
            //{
            //    return new Tuple<string, string, string>("", "", "");
            //}

            MiniVersionDetailQueryEntity entity = new MiniVersionDetailQueryEntity()
            {
                app_version = miniapp.CurrentVersion,
                authToken = miniToken
            };
            var miniVersionDetailResult = await sourceUtil.MiniVersionDetailQuery(entity);
            if (!miniVersionDetailResult.IsSuccess())
            {
                //小程序获取最新的审核状态失败
                throw new McException(Code.ApiReponseCode.WxaGetLatestAuditStatusFail, miniVersionDetailResult.msg);
            }
            //小程序版本状态
            //INIT-开发中，AUDITING-审核中，WAIT_RELEASE-审核通过，AUDIT_REJECT-审核驳回，RELEASE-已上架，GRAY-灰度中，OFFLINE-下架
            switch (miniVersionDetailResult.status)
            {
                //审核成功
                case "WAIT_RELEASE":
                    await miniAppRep.UpdateAliMiniAppState(miniAppId, ReleaseState.AuditSuccess);
                    break;
                //审核失败
                case "AUDIT_REJECT":
                    await miniAppRep.UpdateAliMiniAppState(miniAppId, ReleaseState.SubmitExpSuccess, miniVersionDetailResult.reject_reason);
                    failReason = miniVersionDetailResult.reject_reason;
                    break;
                //审核中
                case "AUDITING": break;
                default:
                    //审核异常
                    throw new McException(Code.ApiReponseCode.SubmitAuditException, " 状态是：" + miniVersionDetailResult.status);
            }
            return new Tuple<string, string, string>(miniVersionDetailResult.status, miniapp.CurrentVersion, failReason);
        }

        /// <summary>
        /// 小程序退回开发
        /// </summary>
        /// <param name="miniAppID"></param>
        /// <param name="miniToken"></param>
        /// <returns></returns>
        public async Task<string> AuditedCancel(long miniAppID, string miniToken, string app_version = "")
        {
            var miniapp = await miniAppRep.GetAsync(miniAppID);
            MiniVersionAuditedCancelEntity entity = new MiniVersionAuditedCancelEntity()
            {
                authToken = miniToken,
                app_version = string.IsNullOrEmpty(app_version) ? miniapp.CurrentVersion : app_version
            };
            var response = await sourceUtil.MiniVersionAuditedCancel(entity);
            if (!response.IsSuccess())
            {
                throw new McException(ApiReponseCode.Fail, "撤回失败！");
            }
            return miniapp.CurrentVersion;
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
            await miniAppRep.UpdateAliMiniAppState(miniAppId, releaseState);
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

            MiniVersionOnlineEntity miniVersionOnlineEntity = new MiniVersionOnlineEntity()
            {
                authToken = miniToken,
                app_version = miniApp.CurrentVersion
            };

            var onlineResult = await sourceUtil.MiniVersionOnline(miniVersionOnlineEntity);
            if (!onlineResult.IsSuccess())
            {
                //发布小程序失败
                throw new McException(Code.ApiReponseCode.WxaReleseFail, onlineResult.msg);
            }

            //更新小程序状态
            await miniAppRep.UpdateAliMiniAppState(miniAppId, ReleaseState.Release);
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

        /// <summary>
        /// 获取小程序二维码规则
        /// </summary>
        /// <param name="miniToken"></param>
        /// <returns></returns>
        public async Task<QrCodeBindResponse> GetQrCodeRule(long miniAppId)
        {
            QrCodeBindResponse result = new QrCodeBindResponse();
            result.QrCodeBinds = new List<QrCodeBindEntity>();
            //检查小程序目前是否是已经微信审核通过
            var miniApp = await miniAppRep.GetAsync(miniAppId);
            if (miniApp == null)
            {
                //参数错误
                throw new McException(Code.ApiReponseCode.ParameterError, "");
            }
            var bindQrCodes = await bindQrCodeRepository.GetBindQrCodes(miniApp.AppID);
            bindQrCodes?.ForEach(l =>
            {
                result.QrCodeBinds.Add(new QrCodeBindEntity()
                {
                    AppId = l.AppId,
                    RedirectPage = l.RedirectPage,
                    RouteGroup = l.RouteGroup,
                    RouteUrl = l.RouteUrl
                });
            });
            return result;
        }

        /// <summary>
        /// 设置普通二维码
        /// </summary>
        /// <param name="miniToken"></param>
        /// <returns></returns>
        public async Task SetQrCode(long miniAppId, string miniToken, string appID, string name, List<Tuple<string, long, string>> codeArray)
        {
            //获取小程序名称
            var miniApp = await miniAppRep.GetAsync(miniAppId);
            if (miniApp == null || string.IsNullOrEmpty(miniApp.Version) || miniApp.Version == "系统中暂无此版本")
            {
                //小程序未找到或代码未发布
                throw new McException(ApiReponseCode.IsNotExistOrNotRelaseError, ApiReponseCode.IsNotExistOrNotRelaseError.GetDesc());
            }

            //获取已设置的二维码规则
            var bindQRcodes = await bindQrCodeRepository.GetBindQrCodes(miniApp.AppID);
            foreach (var itemUrl in codeArray)
            {
                string prefixUrl = MiniAppBuilder.NormalizeExtJson(itemUrl.Item1, QRCodePlaceHolder, itemUrl.Item2.ToString());
                prefixUrl = MiniAppBuilder.NormalizeExtJson(prefixUrl, QRCodePlaceHolder_miniAppId, miniAppId.ToString());

                MiniQrcodeBindEntity miniQrcodeBindEntity = new MiniQrcodeBindEntity()
                {
                    authToken = miniToken,
                    route_url = prefixUrl,
                    mode = "FUZZY",
                    page_redirection = LiteAppActionPath
                };

                var result = await qrcodeUtil.MiniQrcodeBind(miniQrcodeBindEntity);
                if (result.IsSuccess())
                {
                    await bindQrCodeRepository.AddBindQrCode(new Entity.ShortCode.BindQrCode()
                    {
                        AppId = miniApp.AppID,
                        BusinessId = itemUrl.Item3,
                        Creator = name,
                        CreateTime = DateTime.Now,
                        IsDel = false,
                        LastUpdateTime = DateTime.Now,
                        MiniAppType = MiniAppType.AliMini,
                        RedirectPage = LiteAppActionPath,
                        RouteGroup = result.route_group,
                        RouteUrl = prefixUrl,
                        Updator = name,
                    });
                }
            }

            //再设置所有差异的，将差异的删掉
            var unBindQrCodes = bindQRcodes.Where(l => !codeArray.Any(m => m.Item3 == l.BusinessId));
            foreach (var unBindCode in unBindQrCodes)
            {
                if (unBindCode.RouteUrl.Contains("/a/code/") || unBindCode.RouteUrl.Contains("/a/code2/"))
                {
                    continue;
                }
                MiniQrcodeUnbindRequest entity = new MiniQrcodeUnbindRequest()
                {
                    authToken = miniToken,
                    route_group = unBindCode.RouteGroup,
                };
                await qrcodeUtil.MiniQrcodeUnbind(entity);
                await bindQrCodeRepository.RemoveRouteGroup(miniApp.AppID, unBindCode.RouteGroup);
            }
            return;
        }

        public async Task RemoveQrCode(long miniAppId, string miniToken, string customCode)
        {
            //获取小程序名称
            var miniApp = await miniAppRep.GetAsync(miniAppId);
            if (miniApp == null || string.IsNullOrEmpty(miniApp.Version) || miniApp.Version == "系统中暂无此版本")
            {
                //小程序未找到或代码未发布
                throw new McException(ApiReponseCode.IsNotExistOrNotRelaseError, ApiReponseCode.IsNotExistOrNotRelaseError.GetDesc());
            }

            //获取已设置的二维码规则
            var bindQRcodes = await bindQrCodeRepository.GetBindQrCodes(miniApp.AppID);


            //再设置所有差异的，将差异的删掉
            var unBindQrCodes = bindQRcodes.Where(l => l.RouteUrl.Contains(customCode));
            foreach (var unBindCode in unBindQrCodes)
            {
                MiniQrcodeUnbindRequest entity = new MiniQrcodeUnbindRequest()
                {
                    authToken = miniToken,
                    route_group = unBindCode.RouteGroup,
                };
                await qrcodeUtil.MiniQrcodeUnbind(entity);
                await bindQrCodeRepository.RemoveRouteGroup(miniApp.AppID, unBindCode.RouteGroup);
            }
            return;
        }

        public async Task RemoveQrCodeWhenError(long miniAppId, string miniToken, string customCode)
        {
            //获取小程序名称
            var miniApp = await miniAppRep.GetAsync(miniAppId);
            if (miniApp == null || string.IsNullOrEmpty(miniApp.Version) || miniApp.Version == "系统中暂无此版本")
            {
                //小程序未找到或代码未发布
                throw new McException(ApiReponseCode.IsNotExistOrNotRelaseError, ApiReponseCode.IsNotExistOrNotRelaseError.GetDesc());
            }

            //获取已设置的二维码规则
            var bindQRcodes = await bindQrCodeRepository.GetBindQrCodes(miniApp.AppID, true);
            //再设置所有差异的，将差异的删掉
            var unBindQrCodes = bindQRcodes.Where(l => l.RouteUrl.Contains(customCode));
            foreach (var unBindCode in unBindQrCodes)
            {
                MiniQrcodeUnbindRequest entity = new MiniQrcodeUnbindRequest()
                {
                    authToken = miniToken,
                    route_group = unBindCode.RouteGroup,
                };
                await qrcodeUtil.MiniQrcodeUnbind(entity);
                await bindQrCodeRepository.RemoveRouteGroup(miniApp.AppID, unBindCode.RouteGroup);
            }
            return;
        }

        /// <summary>
        /// 设置通用二维码
        /// </summary>
        /// <param name="miniToken"></param>
        /// <returns></returns>
        public async Task SetAliCommonQrCode(long miniAppId, string miniToken, long useCommonMiniId, string name)
        {
            //获取小程序名称
            var miniApp = await miniAppRep.GetAsync(miniAppId);
            if (miniApp == null || string.IsNullOrEmpty(miniApp.Version) || miniApp.Version == "系统中暂无此版本")
            {
                //小程序未找到或代码未发布
                throw new McException(ApiReponseCode.IsNotExistOrNotRelaseError, ApiReponseCode.IsNotExistOrNotRelaseError.GetDesc());
            }

            //获取已设置的二维码规则
            var bindQRcodes = await bindQrCodeRepository.GetBindQrCodes(miniApp.AppID);
            if (bindQRcodes.Any(l => l.RouteUrl.Contains("a/code/")))
            {
                return;
            }

            //获取通用码相关配置
            var qrcodeBusinessConfigList = await qRCodeBusinessConfigRepository.GetListAsync();
            QRCodeBusinessConfig qrcodeBusinessConfig = null;
            if (!qrcodeBusinessConfigList.Any(l => l.IsAppLevel)) //没有App级别配置
            {
                throw new McException(ApiReponseCode.GetConfigError, "没有App级别的配置");
            }
            qrcodeBusinessConfig = qrcodeBusinessConfigList.First(l => l.IsAppLevel);
            string commonCodeUrl = qrcodeBusinessConfig.UrlParam.Replace("{miniAppId}", useCommonMiniId.ToString());

            //添加通用码
            MiniQrcodeBindEntity miniQrcodeBindEntity = new MiniQrcodeBindEntity()
            {
                authToken = miniToken,
                route_url = commonCodeUrl,
                mode = "FUZZY",
                page_redirection = LiteAppActionPath
            };

            var result = await qrcodeUtil.MiniQrcodeBind(miniQrcodeBindEntity);
            if (result.IsSuccess())
            {
                await bindQrCodeRepository.AddBindQrCode(new Entity.ShortCode.BindQrCode()
                {
                    AppId = miniApp.AppID,
                    BusinessId = qrcodeBusinessConfig.ID,
                    Creator = name,
                    CreateTime = DateTime.Now,
                    IsDel = false,
                    LastUpdateTime = DateTime.Now,
                    MiniAppType = MiniAppType.AliMini,
                    RedirectPage = LiteAppActionPath,
                    RouteGroup = result.route_group,
                    RouteUrl = commonCodeUrl,
                    Updator = name,
                });
            }
            return;
        }

        /// <summary>
        /// 设置通用二维码
        /// </summary>
        /// <param name="miniToken"></param>
        /// <returns></returns>
        public async Task SetAliCommonQrCode2(long miniAppId, string miniToken, string name, List<string> commonUrlList)
        {
            //获取小程序名称
            var miniApp = await miniAppRep.GetAsync(miniAppId);
            if (miniApp == null || string.IsNullOrEmpty(miniApp.Version) || miniApp.Version == "系统中暂无此版本")
            {
                //小程序未找到或代码未发布
                throw new McException(ApiReponseCode.IsNotExistOrNotRelaseError, ApiReponseCode.IsNotExistOrNotRelaseError.GetDesc());
            }

            //获取已设置的二维码规则
            //var bindQRcodes = await bindQrCodeRepository.GetBindQrCodes(miniApp.AppID);
            //if (bindQRcodes.Any(l => l.RouteUrl.Contains("a/code2/")))
            //{
            //    return;
            //}

            //获取通用码相关配置
            //var qrcodeBusinessConfigList = await qRCodeBusinessConfigRepository.GetListAsync();
            //QRCodeBusinessConfig qrcodeBusinessConfig = null;
            //if (!qrcodeBusinessConfigList.Any(l => l.IsAppLevel)) //没有App级别配置
            //{
            //    throw new McException(ApiReponseCode.GetConfigError, "没有App级别的配置");
            //}
            //qrcodeBusinessConfig = qrcodeBusinessConfigList.First(l => l.IsAppLevel);
            //string commonCodeUrl = qrcodeBusinessConfig.UrlParam.Replace("{miniAppId}", useCommonMiniId.ToString());

            foreach (var commonCode2Url in commonUrlList)
            {
                //添加通用码
                MiniQrcodeBindEntity miniQrcodeBindEntity = new MiniQrcodeBindEntity()
                {
                    authToken = miniToken,
                    route_url = commonCode2Url,
                    mode = "FUZZY",
                    page_redirection = LiteAppActionPath
                };

                var result = await qrcodeUtil.MiniQrcodeBind(miniQrcodeBindEntity);
                if (result.IsSuccess())
                {
                    await bindQrCodeRepository.AddBindQrCode(new Entity.ShortCode.BindQrCode()
                    {
                        AppId = miniApp.AppID,
                        BusinessId = "",
                        Creator = name,
                        CreateTime = DateTime.Now,
                        IsDel = false,
                        LastUpdateTime = DateTime.Now,
                        MiniAppType = MiniAppType.AliMini,
                        RedirectPage = LiteAppActionPath,
                        RouteGroup = result.route_group,
                        RouteUrl = commonCode2Url,
                        Updator = name,
                    });
                }
            }
            return;
        }

        private async Task QRCodeJumpPublish(string prefix, string miniToken)
        {
            //QRCodeJumpPublishRequest requestForQrCodePublish = new QRCodeJumpPublishRequest()
            //{
            //    prefix = prefix,
            //    access_token = miniToken
            //};

            //var resultPublish = await qrcodeUtil.QRCodeJumpPublish(requestForQrCodePublish);
            //if (resultPublish.errcode != 0)
            //{
            //    //发布二维码规则失败
            //    throw new McException(Code.ApiReponseCode.QRCodeJumpPublishFail, resultPublish.errcode + " " + resultPublish.errmsg);
            //}

        }


        public async Task<List<AliMiniApp>> GetLiteAppMalls(long? mallId)
        {
            return await miniAppRep.GetLiteAppMalls(mallId);
        }

        public List<AliMiniApp> GetMallList()
        {
            int pageIndex = 1;
            int pageSize = 300;
            var allMalls = new List<AliMiniApp>();
            List<AliMiniApp> malls = null;
            do
            {
                malls = GetPageMallList(pageIndex, pageSize);
                if (malls.IsEmptyList()) break;
                allMalls.AddRange(malls);
                pageIndex++;
            }
            while (malls != null && pageSize == malls.Count);
            return allMalls;
        }

        private List<AliMiniApp> GetPageMallList(int pageIndex, int pageSize)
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
                    return result.Data.Select(x => new AliMiniApp { MallID = x.MallID, MallName = x.MallName }).ToList();
                }
                return new List<AliMiniApp>();

            }
            catch (Exception ex)
            {
                return new List<AliMiniApp>();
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
            var desc = isCanJump == true ? MiniAppHistoryDesc.ModifyingJumpAttribute.GetDesc() : MiniAppHistoryDesc.ModifyingUnJumpAttribute.GetDesc();
            return new Tuple<string, string>(miniApp.CurrentVersion, string.Format(desc, miniApp.CurrentVersion));
        }

        /// <summary>
        /// 验证两个字典是否相等
        /// </summary>
        /// <param name="sourceDictionary"></param>
        /// <param name="targetDictionary"></param>
        /// <returns></returns>
        public bool EqualDictionary(Dictionary<string, string> sourceDictionary, Dictionary<string, string> targetDictionary)
        {
            //空字典直接返回False,即使是两个都是空字典,也返回False
            if (sourceDictionary == null && targetDictionary != null || sourceDictionary != null && targetDictionary == null)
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
        /// 查询小程序基础信息
        /// </summary>
        /// <param name="miniToken"></param>
        /// <returns></returns>
        public async Task<MiniBaseInfoQueryResponse> GetMiniBaseInfoQuery(string miniToken)
        {
            var response = await baseInfoUtil.MiniBaseInfoQuery(new AlipayEntity.BaseInfo.MiniBaseInfoQueryEntity()
            {
                authToken = miniToken
            });
            return response;
        }


        /// <summary>
        /// 更新MallId结构体
        /// </summary>
        /// <returns></returns>
        public async Task UpdateMiniMallId()
        {
            var miniApps = await miniAppRep.GetListAsync(l => l.MallID == 0);
            foreach (var item in miniApps)
            {
                if (item.Malls.Count() > 0)
                {
                    item.MallID = item.Malls.First().MallId;
                    item.MallName = item.Malls.First().MallId.ToString();
                    await miniAppRep.UpdateOneAsync(l => l.ID == item.ID, item);
                }
            }
        }

        /// <summary>
        /// 删除版本
        /// </summary>
        /// <param name="miniAppID"></param>
        /// <param name="miniToken"></param>
        /// <returns></returns>
        public async Task<string> VersionDelete(long miniAppID, string miniToken, string app_version = "")
        {
            var miniapp = await miniAppRep.GetAsync(miniAppID);
            MiniVersionDeleteEntity entity = new MiniVersionDeleteEntity()
            {
                authToken = miniToken,
                app_version = string.IsNullOrEmpty(app_version) ? miniapp.CurrentVersion : app_version
            };
            var response = await sourceUtil.MiniVersionDelete(entity);
            if (!response.IsSuccess())
            {
                throw new McException(ApiReponseCode.Fail, "删除失败！");
            }
            return miniapp.CurrentVersion;
        }
    }
}
