using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Job.Repository;
using Mallcoo.LiteApp.Manager.LiteApp2;
using Mallcoo.LiteApp.Wechat;
using Mallcoo.LiteApp.WechatEnity;
using Mallcoo.LiteApp.WechatEnity.BaseInfo.Request;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Text.RegularExpressions;

namespace Mallcoo.LiteApp.Job.Service
{
    [DependencyIoc(typeof(WxMiniAppAutoUpgradeService))]
    public class WxMiniAppAutoUpgradeService
    {
        private const string CARCENTERAPPID = "wxbcad394b3d99dac9";//车主平台小程序的appid
        private const string INVOICEAPPID = "wx9db2c16d0633c2e7";//开票小程序的appid
        private const string UPDATOR = "系统自动升级";
        private const string SYSTEMUPDATOR = "系统";
        private SourceCodeUtil sourceUtil = new SourceCodeUtil(new LiteLogService());
        private BaseInfoUtil baseInfoUtil = new BaseInfoUtil(new LiteLogService());
        private WxMiniAppRepository wxMiniAppRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppRepository>();
        private WxMiniAppAutoUpgradeRecordRepository autoUpgradeRecordRep =
            GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppAutoUpgradeRecordRepository>();
        private WxMiniAppBatchRepository batchRepository = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppBatchRepository>();
        private WxMiniAppAutoUpgradeTaskRepository upgradeTaskRepository =
            GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppAutoUpgradeTaskRepository>();
        private TemplateService templateService = GlobalAppContext.ServiceProvider.GetRequiredService<TemplateService>();
        private ConfigRepository configRepo = GlobalAppContext.ServiceProvider.GetRequiredService<ConfigRepository>();
        private TemplateRepository templateRepo = GlobalAppContext.ServiceProvider.GetRequiredService<TemplateRepository>();
        private HistoryService historyService = GlobalAppContext.ServiceProvider.GetRequiredService<HistoryService>();
        private WxMiniAppService wxMiniAppService = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppService>();

        /// <summary>
        /// 获取当前任务升级版本是否是最新版本相关数据
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private async Task<Tuple<bool, WxMiniAppAutoUpgradeRecord>> GetIsLatestVersionData(WxMiniAppAutoUpgradeTask task)
        {
            if (task == null)
            {
                return new Tuple<bool, WxMiniAppAutoUpgradeRecord>(false, null);
            }
            if (task.AppIdDataList == null || task.AppIdDataList.Count == 0)
            {
                await upgradeTaskRepository.UpdateState(task.ID, AutoUpgradeTaskState.Close);
                return new Tuple<bool, WxMiniAppAutoUpgradeRecord>(false, null);
            }
            //看有没有最新版本
            var newestRecord = await autoUpgradeRecordRep.GetNewestRecord();
            if (newestRecord == null)//没有最新版本数据，直接结束，返回，数据异常
            {
                await upgradeTaskRepository.UpdateState(task.ID, AutoUpgradeTaskState.Close);
                return new Tuple<bool, WxMiniAppAutoUpgradeRecord>(false, null);
            }

            var isNewLastestVersion = true;
            if (newestRecord.ID != task.UpgradeVersionNo)//当前task版本和最新版本不一样，说明不是最新版本
            {
                isNewLastestVersion = false;
                await upgradeTaskRepository.UpdateState(task.ID, AutoUpgradeTaskState.Close);
            }
            return new Tuple<bool, WxMiniAppAutoUpgradeRecord>(isNewLastestVersion, newestRecord);
        }

        #region  创建自动升级批量任务

        public async Task CreateAutoUpgradeBatchTask()
        {
            var newestTemplate = await templateService.GetNewestStabilityTemplate();
            //没有最新
            if (newestTemplate == null) return;
            //最新的没有超过一天
            if (newestTemplate.LastUpdateTime.HasValue &&
                newestTemplate.LastUpdateTime.Value.AddDays(1) > DateTime.Now) return;
            //获取最新的版本升级记录
            var newestRecord = await autoUpgradeRecordRep.GetNewestRecord();
            if (newestRecord == null || newestTemplate.ID != newestRecord.TemplateId) //说明有新版本
            {
                //获取批次数据
                var wxMiniAppBatchData = await CreateWxMiniAppBatchData(newestTemplate.Version);
                //没有批次数据，就直接结束
                if (wxMiniAppBatchData == null || (wxMiniAppBatchData.BatchOneAppIds.Count == 0 &&
                    wxMiniAppBatchData.BatchTwoAppIds.Count == 0 &&
                    wxMiniAppBatchData.BatchThreeAppIds.Count == 0)) return;
                //创建升级记录数据
                var newRecord = new WxMiniAppAutoUpgradeRecord()
                {
                    TemplateId = newestTemplate.ID,
                    UpgradeVersion = newestTemplate.Version,
                    BeginUpgradeTime = DateTime.Now,
                    UpgradeBatchNo = wxMiniAppBatchData.ID
                };
                await autoUpgradeRecordRep.InsertAsync(newRecord);
                //每5个appId批量创建三个批次任务
                var taskList = new List<WxMiniAppAutoUpgradeTask>();
                taskList.AddRange(CreateTasks(AutoUpgradeTaskType.BatchOne, newRecord.ID,
                    wxMiniAppBatchData.BatchOneAppIds));
                taskList.AddRange(CreateTasks(AutoUpgradeTaskType.BatchTwo, newRecord.ID,
                    wxMiniAppBatchData.BatchTwoAppIds));
                taskList.AddRange(CreateTasks(AutoUpgradeTaskType.BatchThree, newRecord.ID,
                    wxMiniAppBatchData.BatchThreeAppIds));
                if (taskList.Count > 0)
                {
                    await upgradeTaskRepository.InsertBatchAsync(taskList);
                }
            }
        }

        /// <summary>
        /// 拉取一次WxMiniApp里配置的加入批次的AppId数据,创建一个新批次数据
        /// </summary>
        /// <returns></returns>
        private async Task<WxMiniAppBatch> CreateWxMiniAppBatchData(string upgradeVersion)
        {
            var autoUpgradeApps = await wxMiniAppRep.GetJoinAutoUpgradeWxMiniApps();
            if (autoUpgradeApps.IsEmptyList()) return null;

            //如果需要升级的版本号>线上版本号，并且也>提交的版本号，才能继续升级
            autoUpgradeApps = autoUpgradeApps.Where(x => GetFormatVersion(upgradeVersion).CompareTo(GetFormatVersion(x.Version)) == 1 && GetFormatVersion(upgradeVersion).CompareTo(GetFormatVersion(x.CurrentVersion)) == 1).ToList();
            if (autoUpgradeApps.IsEmptyList()) return null;

            //过滤掉线上版本号为空的数据（当前正在进行第一次发版的数据，第一次发版数据，不进行自动升级），改到直接数据库查询条件里去
            //autoUpgradeApps = autoUpgradeApps.Where(x => !string.IsNullOrEmpty(x.Version)).ToList();
            //if (autoUpgradeApps.IsEmptyList()) return null;
            var wxMiniAppBatchData = new WxMiniAppBatch();
            Func<List<WxMiniApp>, List<AppData>> func = apps => apps.Select(x => new AppData() { Id = x.ID, AppId = x.AppID }).ToList();
            var goupData = autoUpgradeApps.GroupBy(x => x.AutoUpgradeBatch).ToList();
            foreach (var item in goupData)
            {
                var groupValue = item.ToList();
                if (groupValue.IsEmptyList()) continue;
                switch (item.Key)
                {
                    case (int)AutoUpgradeTaskType.BatchOne:
                        wxMiniAppBatchData.BatchOneAppIds.AddRange(func(groupValue));
                        break;
                    case (int)AutoUpgradeTaskType.BatchTwo:
                        wxMiniAppBatchData.BatchTwoAppIds.AddRange(func(groupValue));
                        break;
                    case (int)AutoUpgradeTaskType.BatchThree:
                        wxMiniAppBatchData.BatchThreeAppIds.AddRange(func(groupValue));
                        break;
                    case 0:
                        wxMiniAppBatchData.BatchThreeAppIds.AddRange(func(groupValue));
                        break;
                }
            }
            await batchRepository.InsertAsync(wxMiniAppBatchData);
            return wxMiniAppBatchData;
        }

        private string GetFormatVersion(string version)
        {
            version = Regex.Replace(version, @"0*(\d+)", "$1");//先去掉每段版本号前边的0，23.1
            version = Regex.Replace(version, @"(\d+)", "00$1");//再给每个段子版本号的数字加上两个00,  0023.001 
            version = Regex.Replace(version, @"0*(\d{3})", "$1");//然后将每个数字用它的后3位替换，023.001
            version = version.Replace("DZ.", "").Replace(".Live", "").Replace(".BC", "");
            return version;
        }

        /// <summary>
        /// 每5个appId创建一个任务，根据小程序后台配置确定所属批次
        /// </summary>
        /// <param name="taskType"></param>
        /// <param name="upgradeVersionId"></param>
        /// <param name="batchAppIds"></param>
        /// <returns></returns>
        private List<WxMiniAppAutoUpgradeTask> CreateTasks(AutoUpgradeTaskType taskType, long upgradeVersionId,
            List<AppData> batchAppIds)
        {
            var planExecuteTime = DateTime.Now;
            const int twoDayExecute = 2;
            const int sevenDayExecute = 7;
            switch (taskType)
            {
                case AutoUpgradeTaskType.BatchTwo:
                    planExecuteTime = planExecuteTime.AddDays(twoDayExecute);
                    break;
                case AutoUpgradeTaskType.BatchThree:
                    planExecuteTime = planExecuteTime.AddDays(sevenDayExecute);
                    break;
            }

            const int pageSize = 5;
            List<AppData> tmpAppIds;
            var taskList = new List<WxMiniAppAutoUpgradeTask>();
            do
            {
                //这边判断会有问题，这边会死循环
                if (batchAppIds.Count >= pageSize)
                {
                    tmpAppIds = batchAppIds.GetRange(0, pageSize);
                    batchAppIds.RemoveRange(0, pageSize);
                }
                else
                {
                    tmpAppIds = batchAppIds;
                }
                if (tmpAppIds != null && tmpAppIds.Count > 0)
                {
                    taskList.Add(new WxMiniAppAutoUpgradeTask()
                    {
                        PlanExecuteTime = planExecuteTime,
                        TaskType = taskType,
                        UpgradeVersionNo = upgradeVersionId,
                        State = AutoUpgradeTaskState.None,
                        AppIdDataList =
                            tmpAppIds.Select(x => new AppIdData() { Id = x.Id, AppId = x.AppId, State = AutoUpgradeTaskState.None })
                                .ToList()
                    });
                }
            } while (tmpAppIds.Count == pageSize);

            return taskList;
        }

        #endregion

        #region 自动升级第一步数据修改

        public async Task<List<WxMiniAppAutoUpgradeTask>> GetPageAutoUpgradeBatchTask(int pageIndex, int pageSize)
        {
            var tasks = await upgradeTaskRepository.GetPageAutoUpgradeBatchTask(pageIndex, pageSize, AutoUpgradeTaskState.None);
            return tasks;
        }

        public async Task AutoUpgradeTask(WxMiniAppAutoUpgradeTask task)
        {
            var islastVersionData = await GetIsLatestVersionData(task);
            //不是最新版本直接结束
            if (!islastVersionData.Item1) return;
            var n = 0;
            foreach (var appIdData in task.AppIdDataList)
            {
                n++;
                if (appIdData.State != AutoUpgradeTaskState.None) continue;
                await AutoUpgradeMiniApp(appIdData, islastVersionData.Item2.TemplateId);
                if (n < task.AppIdDataList.Count)//最后一项数据和外边修改语句一起执行
                {
                    await upgradeTaskRepository.UpdateAppIdDataState(task.ID, task.AppIdDataList);
                }
            }
            await upgradeTaskRepository.UpdateAppIdDataState(task.ID, task.AppIdDataList, AutoUpgradeTaskState.NotSubmitExp);
        }

        /// <summary>
        /// 完善小程序用户保护隐私
        /// </summary>
        /// <param name="miniToken"></param>
        private async Task<Tuple<bool, string>> ResetPrivacy(string miniToken, long miniAppId)
        {
            var miniApp = await wxMiniAppRep.GetAsync(miniAppId);
            if (miniApp != null && miniApp.Malls != null && miniApp.Malls.Count() > 0)
            {
                var privacyResponse = await Manager.LiteApp2.LiteApp2ServiceClient.GetInstance.GetPrivacySettingDefaultAsync(new GetPrivacySettingDefaultRequest()
                {
                    MiniAppType = 1,
                    MallId = miniApp.Malls.First().MallId,
                    AppId = miniApp.AppID
                });
                if (privacyResponse.Code == 1 && privacyResponse.Data != null)
                {
                    SetPrivacySettingRequest settingRequest = new SetPrivacySettingRequest()
                    {
                        access_token = miniToken,
                        privacy_ver = 2,//只设置开发版本
                        owner_setting = new SetPrivacySettingOwnerSetting()
                        {
                            notice_method = "小程序弹窗",
                        },
                        setting_list = new List<SetPrivacySettingSettingList>() { }
                    };
                    //如果协议未变更，则不会进行同步协议
                    if (miniApp.PrivacyVersion >= privacyResponse.Data.Version)
                    {
                        return new Tuple<bool, string>(true, "");
                    }

                    //填写联系方式
                    if (privacyResponse.Data.ContractList.Any(l => l.ContractType == 1))
                    {
                        settingRequest.owner_setting.contact_email = privacyResponse.Data.ContractList.First(l => l.ContractType == 1).ContractAddress;
                    }

                    if (privacyResponse.Data.ContractList.Any(l => l.ContractType == 2))
                    {
                        settingRequest.owner_setting.contact_phone = privacyResponse.Data.ContractList.First(l => l.ContractType == 2).ContractAddress;
                    }

                    if (privacyResponse.Data.ContractList.Any(l => l.ContractType == 3))
                    {
                        settingRequest.owner_setting.contact_qq = privacyResponse.Data.ContractList.First(l => l.ContractType == 3).ContractAddress;
                    }

                    if (privacyResponse.Data.ContractList.Any(l => l.ContractType == 4))
                    {
                        settingRequest.owner_setting.contact_weixin = privacyResponse.Data.ContractList.First(l => l.ContractType == 4).ContractAddress;
                    }

                    foreach (var item in privacyResponse.Data.PrivacyFieldList)
                    {
                        settingRequest.setting_list.Add(new SetPrivacySettingSettingList()
                        {
                            privacy_key = item.FieldKey,
                            privacy_text = item.FieldValue
                        });
                    }
                    if (privacyResponse.Data.CustomPrivacyContext.CustomPrivacyType != null && !string.IsNullOrEmpty(privacyResponse.Data.CustomPrivacyContext.PrivacyContent))
                    {
                        //需要上传协议
                        var uploadResult = await baseInfoUtil.Uploadprivacyextfile(new UploadprivacyextfileRequest()
                        {
                            access_token = miniToken,
                            privacyContent = privacyResponse.Data.CustomPrivacyContext.PrivacyContent,
                            MiniAppName = miniApp.Name + "用户隐私协议"
                        });
                        if (!uploadResult.IsSuccess())
                        {
                            throw new McException(ApiReponseCode.UploadPrivacyFail, ApiReponseCode.UploadPrivacyFail.GetDesc() + ":" + uploadResult.errmsg);
                        }
                        settingRequest.owner_setting.ext_file_media_id = uploadResult.ext_file_media_id;
                    }
                    await baseInfoUtil.SetPrivacySetting(settingRequest);
                    await wxMiniAppRep.UpdatePrivacyVersion(miniAppId, privacyResponse.Data.Version);
                }
            }

            return new Tuple<bool, string>(true, "");
        }

        private async Task AutoUpgradeMiniApp(AppIdData appIdData, long templateId)
        {
            appIdData.LastUpdateTime = DateTime.Now;
            try
            {
                var app = await wxMiniAppRep.GetWxMiniApp(appIdData.Id);
                if (app == null)
                {
                    appIdData.State = AutoUpgradeTaskState.Close;
                    appIdData.Desc = Code.ApiReponseCode.GetLiteAppFail.GetDesc();
                    return;
                }

                if (app.ConfigParams != null && app.ConfigParams.Count > 0)
                {
                    //获取配置文件
                    var config = await configRepo.GetAsync(app.ConfigID);
                    if (config == null || string.IsNullOrEmpty(config.ExtJson))
                    {
                        //参数错误
                        appIdData.State = AutoUpgradeTaskState.Close;
                        appIdData.Desc = Code.ApiReponseCode.GetConfigError.GetDesc();
                        return;
                    }

                    //获取默认配置参数
                    var analysisResult = MiniAppBuilder.AnalysisConfig(config.ExtJson);
                    var textFieldList = analysisResult.Select(it => it.Item1).ToList();
                    //添加之前的参数
                    var configParams = new Dictionary<string, string>();

                    foreach (var item in app.ConfigParams)
                    {
                        if (textFieldList.Contains(item.Key))
                        {
                            configParams.Add(item.Key, item.Value);
                        }
                    }

                    app.ConfigParams = new Dictionary<string, string>();
                    app.ConfigParams = configParams;
                }

                var beforeVersion = app.CurrentVersion;
                var upgradeTemplate = await templateRepo.GetAsync(templateId);
                if (upgradeTemplate == null)
                {
                    appIdData.State = AutoUpgradeTaskState.Close;
                    appIdData.Desc = Code.ApiReponseCode.OneClickUpgradeMiniAppFail.GetDesc() + ":未设置稳定版模板";
                    return;
                }

                //对一些需要修改的变量进行赋值
                app.ConfigID = upgradeTemplate.ConfigID;
                app.CurrentState = ReleaseState.NotSubmitExp;
                app.CurrentVersion = upgradeTemplate.Version;
                app.LastUpdateTime = DateTime.Now;
                app.Op_TemplateID = upgradeTemplate.OP_TemplateID;
                app.Remark = "";
                app.TemplateID = upgradeTemplate.ID;
                app.Updator = UPDATOR;
                await wxMiniAppRep.UpdateOne(app);
                var desc = string.Format(MiniAppHistoryDesc.SystemAutoUpgrade.GetDesc(), beforeVersion,
                    upgradeTemplate.Version);
                await historyService.AddHistory(app.ID, MiniAppEventType.SystemAutoUpgrade, app.Updator,
                    beforeVersion, upgradeTemplate.Version, desc);
                appIdData.State = AutoUpgradeTaskState.NotSubmitExp;
            }
            catch (Exception ex)
            {
                appIdData.State = AutoUpgradeTaskState.Close;
                appIdData.Desc = Code.ApiReponseCode.OneClickUpgradeMiniAppFail.GetDesc() + ":发生异常" + ex.ToString();
            }
        }

        #endregion

        #region 自动升级第二步提交体验版

        public async Task<List<WxMiniAppAutoUpgradeTask>> GetPageNotSubmitExpSuccessBatchTask(int pageIndex, int pageSize)
        {
            var tasks = await upgradeTaskRepository.GetPageAutoUpgradeBatchTask(pageIndex, pageSize, AutoUpgradeTaskState.NotSubmitExp);
            return tasks;
        }

        public async Task SubmitExpTask(WxMiniAppAutoUpgradeTask task)
        {
            //不是最新版本直接结束
            if (!(await GetIsLatestVersionData(task)).Item1) return;
            var n = 0;
            foreach (var appIdData in task.AppIdDataList)
            {
                n++;
                if (appIdData.State != AutoUpgradeTaskState.NotSubmitExp) continue;
                var miniToken = await TokenUtils.GetMiniToken(appIdData.AppId);
                await SubmitExpMiniApp(appIdData, miniToken);
                if (n < task.AppIdDataList.Count)
                {
                    await upgradeTaskRepository.UpdateAppIdDataState(task.ID, task.AppIdDataList);
                }
            }

            if (task.AppIdDataList.All(x => x.State == AutoUpgradeTaskState.Close))
            {
                await upgradeTaskRepository.UpdateAppIdDataState(task.ID, task.AppIdDataList, AutoUpgradeTaskState.Close);
            }
            else
            {
                await upgradeTaskRepository.UpdateAppIdDataState(task.ID, task.AppIdDataList, AutoUpgradeTaskState.SubmitExpSuccess);
            }
        }


        private async Task SubmitExpMiniApp(AppIdData appIdData, string miniToken)
        {
            appIdData.LastUpdateTime = DateTime.Now;
            try
            {
                var app = await wxMiniAppRep.GetAsync(appIdData.Id);
                var config = await configRepo.GetAsync(app.ConfigID);

                if (config == null)
                {
                    throw new McException(Code.ApiReponseCode.GetPageConfigFail, "请重新添加配置文件");
                }

                //覆盖默认的配置选项
                var configParams = GetNormalParams(app);

                if (app.ConfigParams != null)
                {
                    //整理小程序的appidlist，顺便兼容以前的数据
                    if (app.ConfigParams.Any(l => l.Key == "navigateToMiniProgramAppIdList"))
                    {
                        app.ConfigParams["navigateToMiniProgramAppIdList"] = ArrangeAppList(app.ConfigParams["navigateToMiniProgramAppIdList"]);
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
                var pluginDic = await wxMiniAppService.GetAppliedPluginList(app);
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
                await wxMiniAppRep.UpdateWxMiniAppState(appIdData.Id, ReleaseState.SubmitExpSuccess);
                await historyService.AddHistory(appIdData.Id, MiniAppEventType.SubmitCode, UPDATOR,
                  app.CurrentVersion, app.CurrentVersion, string.Format(MiniAppHistoryDesc.SubmitCode.GetDesc(), app.CurrentVersion));
                appIdData.State = AutoUpgradeTaskState.SubmitExpSuccess;
            }
            catch (Exception ex)
            {
                appIdData.State = AutoUpgradeTaskState.Close;
                appIdData.Desc = Code.ApiReponseCode.SubmitExpFail.GetDesc() + ":发生异常" + ex.Message;
            }
        }

        /// <summary>
        /// 一般的参数列表，后面转入配置中,最好还是转入数据库中
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        private Dictionary<string, string> GetNormalParams(WxMiniApp app)
        {

            var homePageUrl = ConfigurationManager.AppSettings["HomePageUrl"] ?? "";
            var domain = ConfigurationManager.AppSettings["DomainUrl"] ?? "";
            var domain_res = ConfigurationManager.AppSettings["Domain_ResUrl"] ?? "";
            var domain_dynamicImagePath = ConfigurationManager.AppSettings["domain_dynamicImagePath"] ?? "";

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
            result.Add("secretAppId", "");
            result.Add("secretKeyPub", "");
            result.Add("secretKeyPri", "");
            return result;
        }

        /// <summary>
        /// 整理小程序的跳转小程序列表
        /// </summary>
        /// <returns></returns>
        private string ArrangeAppList(string applist)
        {
            string[] defaultAppIDs = new string[] { CARCENTERAPPID, INVOICEAPPID };//wx12e08615b315e107 为车主平台的appid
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

        #region 自动升级第三步提交审核

        public async Task<List<WxMiniAppAutoUpgradeTask>> GetPageSubmitExpSuccessBatchTask(int pageIndex, int pageSize)
        {
            var tasks = await upgradeTaskRepository.GetPageAutoUpgradeBatchTask(pageIndex, pageSize, AutoUpgradeTaskState.SubmitExpSuccess);
            return tasks;
        }

        public async Task SubmitAuditTask(WxMiniAppAutoUpgradeTask task)
        {
            //不是最新版本直接结束
            if (!(await GetIsLatestVersionData(task)).Item1) return;
            var n = 0;
            foreach (var appIdData in task.AppIdDataList)
            {
                n++;
                if (appIdData.State != AutoUpgradeTaskState.SubmitExpSuccess) continue;
                var miniToken = await TokenUtils.GetMiniToken(appIdData.AppId);
                //这边检查用户隐私保护指引
                await ResetPrivacy(miniToken, appIdData.Id);
                await SubmitAuditMiniApp(appIdData, miniToken);
                if (n < task.AppIdDataList.Count)
                {
                    await upgradeTaskRepository.UpdateAppIdDataState(task.ID, task.AppIdDataList);
                }
            }

            if (task.AppIdDataList.All(x => x.State == AutoUpgradeTaskState.Close))
            {
                await upgradeTaskRepository.UpdateAppIdDataState(task.ID, task.AppIdDataList, AutoUpgradeTaskState.Close);
            }
            else
            {
                await upgradeTaskRepository.UpdateAppIdDataState(task.ID, task.AppIdDataList, AutoUpgradeTaskState.SubmitAudit);
            }

        }

        private async Task SubmitAuditMiniApp(AppIdData appIdData, string miniToken)
        {
            appIdData.LastUpdateTime = DateTime.Now;
            try
            {
                //获取小程序提交代码页面
                WxaGetPageRequest requestForWxgetPage = new WxaGetPageRequest()
                {
                    access_token = miniToken
                };
                var resultForWxGetPage = await sourceUtil.WxaGetPage(requestForWxgetPage);
                if (resultForWxGetPage.errcode != 0)
                {
                    //参数错误
                    appIdData.State = AutoUpgradeTaskState.Close;
                    appIdData.Desc = Code.ApiReponseCode.GetPageConfigFail.GetDesc() + ":" + resultForWxGetPage.errmsg;
                    return;
                }

                //获取小程序的可选类目
                WxaGetCategoryRequest requestForCategory = new WxaGetCategoryRequest()
                {
                    access_token = miniToken
                };
                var resultForCategory = await sourceUtil.WxaGetCategory(requestForCategory);
                if (resultForCategory.errcode != 0)
                {
                    //参数错误  //获取小程序提交代码的可选类目出错
                    appIdData.State = AutoUpgradeTaskState.Close;
                    appIdData.Desc = Code.ApiReponseCode.GetCategoryFail.GetDesc() + ":" + resultForCategory.errmsg;
                    return;
                }

                //获取小程序名称
                var miniapp = await wxMiniAppRep.GetAsync(appIdData.Id);
                if (miniapp == null || miniapp.CurrentState != ReleaseState.SubmitExpSuccess)
                {
                    //小程序未找到或当前状态不对
                    appIdData.State = AutoUpgradeTaskState.Close;
                    appIdData.Desc = Code.ApiReponseCode.GetLiteAppFail.GetDesc();
                    return;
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
                    //小程序未找到或当前状态不对
                    appIdData.State = AutoUpgradeTaskState.Close;
                    appIdData.Desc = Code.ApiReponseCode.WxaSubmitAuditFail.GetDesc() + ":" + result.errmsg;
                    return;
                }

                //修改状态
                await wxMiniAppRep.UpdateWxMiniAppState(appIdData.Id, ReleaseState.SubmitAudit);
                await historyService.AddHistory(appIdData.Id, MiniAppEventType.SumbitAudit, UPDATOR,
                    miniapp.CurrentVersion, miniapp.CurrentVersion, string.Format(MiniAppHistoryDesc.SumbitAudit.GetDesc(), miniapp.CurrentVersion));
                appIdData.State = AutoUpgradeTaskState.SubmitAudit;
            }
            catch (Exception ex)
            {
                appIdData.State = AutoUpgradeTaskState.Close;
                appIdData.Desc = Code.ApiReponseCode.WxaSubmitAuditFail.GetDesc() + ":发生异常" + ex.ToString();
            }
        }
        #endregion

        #region 自动刷新审核状态

        public async Task<List<WxMiniApp>> GetSubmitAuditWxMiniApps(int pageIndex, int pageSize)
        {
            return await wxMiniAppRep.GetSubmitAuditWxMiniApps(pageIndex, pageSize);
        }

        public async Task RefreshMiniAppState(WxMiniApp miniApp)
        {
            //获取最新的状态
            var request = new WxaGetLatestAuditStatusRequest()
            {
                access_token = await TokenUtils.GetMiniToken(miniApp.AppID)
            };
            var result = await sourceUtil.WxaGetLatestAuditStatus(request);
            if (result.errcode != 0)
            {
                //小程序获取最新的审核状态失败
                throw new McException(Code.ApiReponseCode.WxaGetLatestAuditStatusFail, "AppId:" + miniApp.ID + ":" + result.errmsg);
            }

            switch (result.status)
            {
                //审核成功
                case 0:
                    await wxMiniAppRep.UpdateWxMiniAppState(miniApp.ID, ReleaseState.AuditSuccess);
                    if (miniApp.IsJoinAutoUpgrade)
                    {
                        await UpdateTaskAuditSuccess(miniApp.ID);
                    }
                    await historyService.AddHistory(miniApp.ID, MiniAppEventType.AuditPass, SYSTEMUPDATOR, miniApp.CurrentVersion,
                        miniApp.CurrentVersion, string.Format(MiniAppHistoryDesc.AuditPass.GetDesc(), miniApp.CurrentVersion));
                    break;
                //审核失败
                case 1:
                    await wxMiniAppRep.UpdateWxMiniAppState(miniApp.ID, ReleaseState.SubmitExpSuccess, result.reason);
                    await historyService.AddHistory(miniApp.ID, MiniAppEventType.AuditFailed, SYSTEMUPDATOR, miniApp.CurrentVersion,
                        miniApp.CurrentVersion, result.reason);
                    break;
                //审核中
                case 2: break;
                default:
                    //审核异常
                    throw new McException(Code.ApiReponseCode.SubmitAuditException, "AppId:" + miniApp.ID + ":" + " 状态是：" + result.status);
            }
        }

        /// <summary>
        /// 审核成功后，把任务里的APP数据状态也改为审核成功，因为自动发布时候，只获取已经审核通过的数据
        /// </summary>
        /// <param name="miniAppID"></param>
        /// <returns></returns>
        private async Task UpdateTaskAuditSuccess(long miniAppID)
        {
            var newestRecord = await autoUpgradeRecordRep.GetNewestRecord();
            if (newestRecord == null) //没有最新版本数据，直接结束，返回，数据异常
            {
                return;
            }
            var taskList = await upgradeTaskRepository.GetTaskIncludeWxMinApp(newestRecord.ID, miniAppID);
            if (taskList.IsEmptyList()) return;
            foreach (var task in taskList)
            {
                if (task.AppIdDataList.IsEmptyList()) continue;
                var app = task.AppIdDataList.FirstOrDefault(x => x.Id == miniAppID);
                if (app == null) continue;
                app.State = AutoUpgradeTaskState.AuditSuccess;//修改状态
                await upgradeTaskRepository.UpdateOneAsync(x => x.ID == task.ID, task);//修改数据
            }
        }

        #endregion

        #region 自动发布小程序

        public async Task<List<WxMiniApp>> GetPageAuditSuccessWxMiniApp(int pageIndex, int pageSize)
        {
            var newestRecord = await autoUpgradeRecordRep.GetNewestRecord();
            if (newestRecord == null) //没有最新版本数据，直接结束，返回，数据异常
            {
                return null;
            }
            var tasks = await upgradeTaskRepository.GetTaskIncludeAuditSuccess(newestRecord.ID);
            var wxMiniAppIds = new List<long>();
            foreach (var task in tasks)
            {
                //把每个任务下状态为审核通过的wxminiappId获取出来
                if (task.AppIdDataList.IsEmptyList()) continue;
                var idList = task.AppIdDataList.Where(x => x.State == AutoUpgradeTaskState.AuditSuccess).Select(x => x.Id).ToList();
                if (idList.IsEmptyList()) continue;
                wxMiniAppIds.AddRange(idList);
            }

            if (wxMiniAppIds.IsEmptyList()) return null;
            return await wxMiniAppRep.GetPageAutoUpgradeAuditSuccessWxMiniApps(wxMiniAppIds, pageIndex, pageSize, newestRecord.UpgradeVersion);
        }

        public async Task ReleaseMiniApp(WxMiniApp miniApp)
        {
            if (miniApp.CurrentState != ReleaseState.AuditSuccess)
            {
                //或当前状态不对
                throw new McException(Code.ApiReponseCode.WxaReleseFail, "AppId:" + miniApp.ID + "状态不是审核通过");
            }

            var request = new WxaReleseRequest()
            {
                access_token = await TokenUtils.GetMiniToken(miniApp.AppID)
            };
            var result = await sourceUtil.WxaRelese(request);
            if (result.errcode != 0 && result.errcode != 85052)//85052，是已经发布小程序（app is already released hint），也当成发布成功
            {
                throw new McException(Code.ApiReponseCode.WxaReleseFail, "AppId:" + miniApp.ID + ":" + result.errmsg);
            }

            //更新小程序状态
            await wxMiniAppRep.UpdateWxMiniAppState(miniApp.ID, ReleaseState.Release);
            await historyService.AddHistory(miniApp.ID, MiniAppEventType.Release, UPDATOR,
                    miniApp.CurrentVersion, miniApp.CurrentVersion,
                    string.Format(MiniAppHistoryDesc.Release.GetDesc(), miniApp.CurrentVersion));
        }

        #endregion

    }
}
