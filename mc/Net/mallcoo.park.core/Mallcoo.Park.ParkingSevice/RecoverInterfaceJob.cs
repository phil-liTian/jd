using MallCoo.Framework.MongoDB;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.Service;
using Mc.Park.ThirdParty.Util;
using MongoDB.Driver;
using Newtonsoft.Json;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mallcoo.Park.ParkingSevice
{
    ///
    /// 接口熔断恢复
    /// </summary>
    [DisallowConcurrentExecutionAttribute]
    public class RecoverInterfaceJob : IJob
    {
        private readonly ILogger _logger = RepositoryContainer.Resolve<ILoggerFactory>().CreateLogger<RecoverInterfaceJob>();
        InterfaceFuseLogRepo interfaceFuseLogRepo = RepositoryContainer.Resolve<InterfaceFuseLogRepo>();
        InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        InterfaceRecoverLogRepo interfaceRecoverLogRepo = RepositoryContainer.Resolve<InterfaceRecoverLogRepo>();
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
            //1天内 熔断的记录 最近10条
            List<InterfaceFuseLog> fuseLogList = await interfaceFuseLogRepo.GetListAsync(x => x.CreateTime > date && x.FuseType == 0 && x.RecoverState != 1, null, x => x.CreateTime, SortType.Descending, 10, readPreference: ReadPreference.PrimaryPreferred);
            if (fuseLogList?.Count > 0)
            {
                //按商场、接口、是否恢复分组
                var ls2 = from ps in fuseLogList
                          group ps by new { ps.MallID, ps.MethodName }
                          into g
                          select new
                          {
                              Name = g.Key,
                              Count = g.Count(),
                              ID = g.First().ID,
                              MallID = g.First().MallID,
                              MethodName = g.First().MethodName,
                              IsRecover = g.First().IsRecovery,
                              NextRunTime = g.First().NextRunTime,
                              IsRecoveredCount = g.Count(x => x.IsRecovery),
                              IsNotRecoveredCount = g.Count(x => !x.IsRecovery),
                          };

                foreach (var item in ls2)
                {
                    if ((!item.MethodName.StartsWith("GetParkingPaymentInfo") && !item.MethodName.StartsWith("PayParkingFee")) || item.IsRecover || item.NextRunTime.HasValue)
                        continue;

                    //如果有未恢复的记录，表示可以继续
                    if (item.IsNotRecoveredCount > 0)
                    {
                        var count = item.IsRecoveredCount + item.IsNotRecoveredCount;
                        if (count == 1)
                        {
                            await interfaceFuseLogRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(u => u.NextRunTime, DateTime.Now).Set(u => u.NextRunInterval, 0), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                        }
                        else if (count == 2)
                        {
                            await interfaceFuseLogRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(u => u.NextRunTime, DateTime.Now.AddMinutes(5)).Set(u => u.NextRunInterval, 5), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                        }
                        else //if (count >= 3 && count <= 5)
                        {
                            await interfaceFuseLogRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(u => u.NextRunTime, DateTime.Now.AddMinutes(10)).Set(u => u.NextRunInterval, 10), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                        }
                        //else
                        //{
                        //    //不做处理
                        //}
                    }

                    //Console.WriteLine(item.Name + ": " + item.Count);
                }

                await InvokeMethods(date);
            }
        }

        /// <summary>
        /// 创建待恢复记录
        /// </summary>
        /// <returns></returns>
        public async Task InvokeMethods(DateTime date)
        {
            var now = DateTime.Now;
            List<InterfaceFuseLog> fuseLogList = await interfaceFuseLogRepo.GetListAsync(x => x.CreateTime > date && x.FuseType == 0 && x.RecoverState == 0 && x.NextRunTime.HasValue && x.NextRunTime.Value < now, null, x => x.CreateTime, SortType.Descending, 10, readPreference: ReadPreference.PrimaryPreferred);

            if (fuseLogList?.Count > 0)
            {
                foreach (var item in fuseLogList)
                {
                    //log.Error("熔断创建待恢复记录 s interfaceFuseLog.ID=" + item.ID + " RecoverState=" + item.RecoverState);

                    //多台部署，防止执行多次
                    var entity = await interfaceFuseLogRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.RecoverState == 0, x => x.Set(y => y.RecoverState, 1), writeConcern: WriteConcern.Acknowledged);
                    if (entity == null)
                        continue;

                    var irl = new InterfaceRecoverLog();
                    irl.MallID = item.MallID;
                    irl.MethodName = item.MethodName;
                    irl.InterfaceID = item.InterfaceID;
                    irl.InterfaceFuseLogID = item.ID;
                    irl.NextRunTime = item.NextRunTime;
                    irl.NextRunInterval = item.NextRunInterval;
                    irl.Remark = "1.恢复中";
                    await interfaceRecoverLogRepo.InsertAsync(irl, WriteConcern.Acknowledged);

                    //log.Error("熔断创建待恢复记录 e interfaceFuseLog.ID=" + item.ID + " RecoverState=" + entity.RecoverState);
                    //await interfaceFuseLogRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(y => y.RecoverState, 1), writeConcern: WriteConcern.Acknowledged);
                }
            }
        }
    }
}

