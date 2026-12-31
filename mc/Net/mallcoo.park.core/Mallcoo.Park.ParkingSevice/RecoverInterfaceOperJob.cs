using MallCoo.Framework.MongoDB;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using MongoDB.Driver;
using Quartz;


namespace Mallcoo.Park.ParkingSevice
{
    ///
    /// 接口熔断恢复
    /// </summary>
    [DisallowConcurrentExecutionAttribute]
    public class RecoverInterfaceOperJob : IJob
    {
        private readonly ILogger _logger = RepositoryContainer.Resolve<ILoggerFactory>().CreateLogger<RecoverInterfaceOperJob>();
        InterfaceRecoverLogRepo interfaceRecoverLogRepo = RepositoryContainer.Resolve<InterfaceRecoverLogRepo>();
        InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        InterfaceFuseLogRepo interfaceFuseLogRepo = RepositoryContainer.Resolve<InterfaceFuseLogRepo>();
        //const string plateNo = "沪Z56789";
        //List<string> methods = new List<string>() { "GetParkingPaymentInfo", "PayParkingFee" };//查费，缴费

        public async Task Execute(IJobExecutionContext context)
        {
            try
            {
                var date = DateTime.Now.AddDays(-1);
                await Run(date);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }
        }

        public async Task Run(DateTime date)
        {
            var now = DateTime.Now;
            //1天内 熔断的记录 最近100条
            List<InterfaceRecoverLog> recoverLogList = await interfaceRecoverLogRepo.GetListAsync(x => x.CreateTime > date && x.IsRecovery == false && x.NextRunTime.HasValue && x.NextRunTime.Value < now, null, x => x.CreateTime, SortType.Descending, 100, readPreference: ReadPreference.PrimaryPreferred);
            if (recoverLogList?.Count > 0)
            {
                foreach (var item in recoverLogList)
                {
                    //log.Error("熔断恢复 s interfaceRecoverLog.ID=" + item.ID + " Executed=" + item.Executed);

                    //多台部署，防止执行多次
                    var entity = await interfaceRecoverLogRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && (!x.Executed.HasValue || x.Executed == false), x => x.Set(y => y.Executed, true), writeConcern: WriteConcern.Acknowledged);
                    if (entity == null)
                        continue;

                    var itfs = await interfaceConfigRepo.GetAsync(item.InterfaceID, readPreference: ReadPreference.PrimaryPreferred);
                    if (itfs != null && itfs.MethodConfigs?.Count > 0)
                    {
                        var methodConfigs = itfs.MethodConfigs;
                        var method = methodConfigs.Find(x => x.Method == item.MethodName && x.Status == Mc.Park.Enum.Status.Freezed);
                        if (method != null)
                        {
                            int succCount = 0;
                            var urlBase = ConfigInfo.EnvironmentType == 0 ? itfs.PreConfig.ParkFeeUrl : itfs.ProConfig.ParkFeeUrl;
                            var urlArray = urlBase.Split(';');
                            string remark = item.Remark + " 响应时长";
                            for (int j = 0; j < urlArray.Length; j++)
                            {
                                var url = urlArray[j] + method.RelativeUrl;
                                for (int i = 0; i < 10; i++)
                                {
                                    var res = await ParkServiceProxy.Request(item.MallID, item.MethodName, url, "", method.ContentType, "POST");
                                    remark += i + ":" + res.Mills + ":date:" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "|";
                                    succCount++;
                                    if (method.TimeOut - res.Mills >= 50)
                                    {
                                        //await Task.Delay(2000);
                                    }
                                    else { break; }
                                }
                            }
                            if (succCount == 10 * urlArray.Length)
                            {
                                method.Status = Mc.Park.Enum.Status.Normal;
                                await interfaceConfigRepo.FindOneAndUpdateAsync(x => x.ID == item.InterfaceID, x => x.Set(y => y.MethodConfigs, methodConfigs), writeConcern: WriteConcern.Acknowledged);

                                await interfaceFuseLogRepo.FindOneAndUpdateAsync(x => x.ID == item.InterfaceFuseLogID, x => x.Set(y => y.IsRecovery, true).Set(y => y.RecoverState, 2), writeConcern: WriteConcern.Acknowledged);

                                remark += "；2.已恢复；";
                                await interfaceRecoverLogRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(y => y.IsRecovery, true).Set(y => y.Remark, remark).Set(y => y.UpdateTime, DateTime.Now).Set(y => y.Updator, "RecoverInterfaceOperJob"), writeConcern: WriteConcern.Acknowledged);
                            }
                            else
                            {
                                //10次验证失败
                                var nextRunTime = item.NextRunInterval > 0 ? item.NextRunTime.Value.AddMinutes(item.NextRunInterval) : DateTime.Now;
                                if (remark.Length > 2000) { remark = "clear"; }
                                remark += "；2.验证失败；本次NextRunTime:" + item.NextRunTime + " 下次NextRunTime:" + nextRunTime;
                                await interfaceRecoverLogRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(y => y.NextRunTime, nextRunTime).Set(y => y.Remark, remark).Set(y => y.UpdateTime, DateTime.Now).Set(y => y.Executed, false), writeConcern: WriteConcern.Acknowledged);
                            }
                        }
                    }
                    //log.Error("熔断恢复 e interfaceRecoverLog.ID=" + item.ID + " Executed=" + entity.Executed);
                }
            }
        }

    }
}
