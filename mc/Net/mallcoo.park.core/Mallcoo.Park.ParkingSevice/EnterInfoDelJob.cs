using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using Mc.PayCenter.Client;
using Microsoft.Extensions.Logging;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Park.ParkingSevice
{
    ///
    /// 入场数据删除 10008-苏JB951E  3天之前
    /// </summary>
    [DisallowConcurrentExecutionAttribute]
    public class EnterInfoDelJob : IJob
    {
        private readonly ILogger _logger=RepositoryContainer.Resolve<ILoggerFactory>().CreateLogger<EnterInfoDelJob>();
        private EnterInfoRepo enterInfoRepo = RepositoryContainer.Resolve<EnterInfoRepo>();
        const long mallID = 10008;
        const string plateNo = "苏JB951E";

        public async Task Execute(IJobExecutionContext context)
        {
            try
            {
                await Run();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }
        }

        private async Task Run()
        {
            var date = DateTime.Now.Date.AddDays(-3);
            var enterList = await enterInfoRepo.GetListAsync(x => x.MallID == mallID && x.PlateNo == plateNo && x.CreateTime < date);
            if (enterList?.Count > 0)
            {
                //log.Error("入场数据删除 count=" + enterList.Count);
                foreach (var item in enterList)
                {
                    await enterInfoRepo.DeleteOneAsync(item.ID, MongoDB.Driver.WriteConcern.Acknowledged);

                }
            }
        }
    }
}
