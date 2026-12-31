namespace Mc.PayCenter.JobService
{
    ///// <summary>
    /////导入CMS支付账号任务
    ///// </summary>
    //[DisallowConcurrentExecution]
    //public class ImportPayDataJob:IJob
    //{
    //    readonly IImportPayDataTaskRepository _importTaskRepository;
    //    readonly IAccountRouteConfigRepository _routeConfigRepository;
    //    readonly IPayAccountConfigRepository _payAccountConfigRepository;
    //    readonly IPayAccountVersionRepository _payAccountVersionRepository;
    //    readonly ISpMallRepository _spMallRepository;
    //    readonly IAppAccountRepository _appAccountRepository;
    //    readonly Log _log;
    //    static bool _isExctuing = false;


    //    public ImportPayDataJob()
    //    {
    //        _importTaskRepository = ObjectFactory.GetInstance<IImportPayDataTaskRepository>();
    //        _routeConfigRepository = ObjectFactory.GetInstance<IAccountRouteConfigRepository>();
    //        _payAccountConfigRepository = ObjectFactory.GetInstance<IPayAccountConfigRepository>();
    //        _payAccountVersionRepository = ObjectFactory.GetInstance<IPayAccountVersionRepository>();
    //        _appAccountRepository = ObjectFactory.GetInstance<IAppAccountRepository>();
    //        _spMallRepository = ObjectFactory.GetInstance<ISpMallRepository>();
    //        _log = new Log(nameof(ManualRefundNotifyJob));
    //    }

    //    public async void Execute(IJobExecutionContext context)
    //    {
    //        if (_isExctuing)
    //            return;
    //        _isExctuing = true;
    //        ImportPayDataTask task=null;
    //        try
    //        {
    //            task = await _importTaskRepository.GetOneTask();
    //            if (task == null)
    //                return;
    //           await ProcessTask(task);
    //            task.State=ImportDataState.Success;
    //            task.ProcessTime = DateTime.Now;
    //            await _importTaskRepository.InsertOrUpdateAsync(task);
    //        }
    //        catch (Exception ex)
    //        {
    //            try
    //            {
    //                if (task != null)
    //                {
    //                    task.ErrMsg = ex.Message;
    //                    task.State = ImportDataState.Failed;
    //                    await _importTaskRepository.InsertOrUpdateAsync(task);
    //                }
    //            }
    //            catch {
    //                //igrone
    //            }

    //            _log.Error(ex);
    //        }
    //        finally
    //        {
    //            _isExctuing = false;
    //        }
    //    }

    //    static int _pageSize = 1000;
    //    private async Task ProcessTask(ImportPayDataTask task)
    //    {
    //        var mallappAccounts = await _payAccountConfigRepository.GetListAsync(a => a.AppId == task.AppId&&a.AccountType==AccountType.MallApp);
    //        var existMids = mallappAccounts.Select(a => a.MallId).Distinct().ToList();
    //        var app = await _appAccountRepository.GetAsync(task.AppId);
    //        List<PayTypeConfig> mallConfigs;
    //        var lastId = "";
    //        do
    //        {
    //            //List<MallAppAccount> accounts=new List<MallAppAccount>();
    //            List<PayAccountConfig> accounts=new List<PayAccountConfig>();
    //            List<AccountRouteConfig> configs=new List<AccountRouteConfig>();
    //                //商场支付配置,每次最多取1000条
    //            mallConfigs = await _payTypeConfigRepository.GetUnImportConfig(existMids, task.PayTarget, _pageSize, lastId);
    //            if (mallConfigs?.Count > 0)
    //            {
    //                _log.Info($"mallconfigs.Count:{mallConfigs.Count}");
    //                var mids = mallConfigs.Select(a => a.MallID).Distinct().ToList();
    //                var malls = await _spMallRepository.GetMallsById(mids);
    //                _log.Info($"malls.Count:{malls.Count}");
    //                //var unImportMids = mallConfigs.Select(a => a.MallID).Distinct();
    //                var aliConfigs = await _aliPayConfigRepository.GetListByMall(mids, task.PayTarget);
    //                _log.Info($"aliconfigs.Count:{aliConfigs.Count}");
    //                var mpConfigs = await _mpPayConfigRepository.GetListByMall(mids, task.PayTarget);
    //                _log.Info($"mpConfigs.Count:{mpConfigs.Count}");
    //                var openConfigs = await _weixinPayConfigRepository.GetListByMall(mids, task.PayTarget);
    //                _log.Info($"openConfigs.Count:{openConfigs.Count}");
    //                foreach (var mc in mallConfigs)
    //                {
    //                    var aliConfig =
    //                        aliConfigs.FirstOrDefault(
    //                            a => a.MallID == mc.MallID && a.PayTargetList.Contains((int) task.PayTarget));
    //                    var mpConfig =
    //                        mpConfigs.FirstOrDefault(
    //                            a => a.MallID == mc.MallID && a.PayTargetList.Contains((int)task.PayTarget));
    //                    var openConfig =
    //                        openConfigs.FirstOrDefault(
    //                            a => a.MallID == mc.MallID && a.PayTargetList.Contains((int)task.PayTarget));
    //                    var allowChannels = GetAllowChannels(mc,task.PayTarget).ToList();
    //                    var mall = malls.FirstOrDefault(a => a.ID == mc.MallID);
    //                    configs.Add(GeneraterRouteConfig(mc.MallID,task,allowChannels,mall?.Name,app?.Name));
    //                    accounts.Add(GeneratorAccount(mc.MallID, task,aliConfig,mpConfig,openConfig));
    //                }
    //                if (accounts.Count > 0)
    //                {
    //                    var list = accounts.Select(a=>a.ToVersion());

    //                    await _payAccountConfigRepository.InsertMany(accounts);
    //                    _log.Info($"accounts.Count:{accounts.Count}");
    //                    await _routeConfigRepository.InsertMany(configs);
    //                    _log.Info($"configs.Count:{configs.Count}");
    //                    await _payAccountVersionRepository.InsertManyAsync(list);
    //                    _log.Info($"list.Count:{list.Count()}");
    //                }
    //                lastId = mallConfigs.Last().ID;
    //            }
    //        } while (mallConfigs==null||mallConfigs.Count==_pageSize);
    //    }

    //    private PayAccountConfig GeneratorAccount(long mallId,ImportPayDataTask task,AliPayConfig aliPayConfig,MpPayConfig mpConfig,WeixinPayConfig openConfig)
    //    {
    //        _log.Info($"生成支付账号：Id:MallApp_{mallId}_{task.AppId}");
    //        var aliPay = aliPayConfig == null ? new AliPayAccount() : new AliPayAccount
    //        {
    //            AppId = aliPayConfig.Partner,
    //            PrivateKey = aliPayConfig.Privatekey,
    //            PublicKey = aliPayConfig.PublicKey,
    //            SellerId = aliPayConfig.SellerID,
    //            Version = 0,
    //        };
    //        var mpPay = mpConfig == null ? new WxPayAccount() : new WxPayAccount
    //        {
    //            AppId = mpConfig.AppID,
    //            AppSecret=mpConfig.AppSecret,
    //            Certificate = null,
    //            CertificatePwd=mpConfig.MchID,
    //            IsSubAccount = mpConfig.IsSubAccount,
    //            MchId = mpConfig.MchID,
    //            ParentAppId = mpConfig.ParentAppID,
    //            ParentMchId = mpConfig.ParentMchID,
    //            ParentPayKey = mpConfig.AppKey,
    //            PayKey = mpConfig.AppKey,
    //            Version = 0,
    //        };
    //        var openPay = openConfig == null ? new WxPayAccount() : new WxPayAccount
    //        {
    //            AppId = openConfig.AppID,
    //            AppSecret = openConfig.AppSecret,
    //            Certificate = null,
    //            CertificatePwd = openConfig.MchID,
    //            IsSubAccount = openConfig.IsSubAccount,
    //            MchId = openConfig.MchID,
    //            ParentAppId = openConfig.ParentAppID,
    //            ParentMchId = openConfig.ParentMchID,
    //            ParentPayKey = openConfig.PartnerKey,
    //            PayKey = openConfig.PartnerKey,
    //            Version = 0,
    //        };
    //        var payGroup = new PayAccountGroup
    //        {
    //            Alipay = aliPay,
    //            AliOpenPay = new AliPayAccount(),
    //            MpPay = mpPay,
    //            OpenPay = openPay,
    //            Version = 0,
    //        };
    //        return new PayAccountConfig
    //        {
    //            ID = $"MallApp_{mallId}_{task.AppId}",
    //            RuleId = -4,
    //            AccountType = AccountType.MallApp,
    //            MallId = mallId,
    //            DisplayName = $"MallApp_{mallId}_{task.AppId}",
    //            Version = 0,
    //            AccountGroup = payGroup,
    //            AppId = task.AppId,
    //            CreateTime = task.CreateTime,
    //            CreateUserId = task.UserId,
    //            Creator =task.UserName,
    //            Paramers = new List<RouteParamer>(),
    //        };
    //    }

    //    //private AccountVersion GeneratorAccountVersion(MallAppAccount account)
    //    //{
    //    //    return new AccountVersion
    //    //    {
    //    //        ID = $"{account.ID}_{account.Version}",
    //    //        AppId = account.AppId,
    //    //        CustomPayAccount = account.CustomPayAccount,
    //    //        Enabled = account.Enabled,
    //    //        PayAccount = account.PayAccount,
    //    //        MallAccount = account.MallAccount,
    //    //        MallId = account.MallId,
    //    //        Name = account.Name,
    //    //        UpdateTime = account.UpdateTime,
    //    //        UpdateUserName = account.UpdateUserName,
    //    //        UpdateUserId = account.UpdateUserId,
    //    //        Version = account.Version,
    //    //    };
    //    //}

    //    private PayChannel[] GetAllowChannels(PayTypeConfig config,Mall.GeneralEntity.Pay.PayTarget payTarget)
    //    {
    //        var channels=new List<PayChannel>();
    //        var payTargetType = config.PayTargetPayTypeList.FirstOrDefault(a => a.PayTarget == payTarget); 
    //        if (payTargetType?.AppPayTypeList?.Contains(PayType.AliPay)==true)// config.PayTargetPayTypeList?.Where(a=>a.PayTarget==payTarget).Any(a => a.AppPayTypeList?.Contains(PayType.AliPay)==true)==true)
    //        {
    //            channels.Add(PayChannel.AliAppPayV1);
    //            channels.Add(PayChannel.AliAppPay);
    //        }
    //        if (payTargetType?.WebPayTypeList?.Contains(PayType.AliPayWap)==true)
    //        {
    //            channels.Add(PayChannel.AliWapPayV1);
    //            channels.Add(PayChannel.AliWapPay);
    //        }
    //        if (payTargetType?.WebPayTypeList?.Contains(PayType.MpPay) == true) 
    //            channels.Add(PayChannel.WxMpPay);
    //        if (payTargetType?.AppPayTypeList?.Contains(PayType.WeixinPay) == true)
    //            channels.Add(PayChannel.WxOpenPay);
    //        return channels.ToArray();
    //    }

    //    private AccountRouteConfig GeneraterRouteConfig(long mallId,ImportPayDataTask task,List<PayChannel> channels,string mallName,string appName )
    //    {
    //        _log.Info($"生成商场支付配置：Id:{mallId}_{task.AppId}");
    //        return new AccountRouteConfig
    //        {
    //            ID = $"{mallId}_{task.AppId}",
    //            AccountType = AccountType.MallApp,
    //            AccountName = $"{mallId}_{task.AppId}",
    //            AppId = task.AppId,
    //            AppName = appName,
    //            Channels = channels,
    //            CreateTime=task.CreateTime,
    //            CreateUserId = task.UserId,
    //            Creator = task.UserName,
    //            Enabled = true,
    //            IdFormat = $"MallApp_{mallId}_{task.AppId}",
    //            MallId = mallId,
    //            MallName = mallName,
    //            ProjectId = 0,
    //            RuleId = -4,
    //            RuleName = "商场应用账号",
    //            UpdateTime = task.CreateTime,
    //            UpdaorUserId = task.UserId,
    //            Updator = task.UserName,
    //        };
    //    }
    //}
}
