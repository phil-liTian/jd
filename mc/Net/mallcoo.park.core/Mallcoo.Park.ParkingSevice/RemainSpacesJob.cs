using Mc.Park.Enum;
using Mc.Park.BaseRepository;
using Mc.Park.Service.Repository;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Park.Entity;

namespace Mallcoo.Park.ParkingSevice
{
    /// 空余车位处理服务
    /// </summary>
    [DisallowConcurrentExecutionAttribute]
    public class RemainSpacesJob : IJob
    {
        private readonly ILogger _logger = RepositoryContainer.Resolve<ILoggerFactory>().CreateLogger<RemainSpacesJob>();
        private ParkRepo parkRepo = RepositoryContainer.Resolve<ParkRepo>();
        private InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        private RemainSpacesRepo remainSpacesRepo = RepositoryContainer.Resolve<RemainSpacesRepo>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        public async Task Execute(IJobExecutionContext context)
        {
            try
            {
                await UpdateRemainSpaces();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task UpdateRemainSpaces()
        {
            var parkList = await parkRepo.ParkList();
            var configList = await interfaceConfigRepo.GetListAsync(x => x.MethodConfigs.Any(i => i.Method.Equals("GetFreeSpaceNum")));

            foreach (var park in parkList)
            {
                try
                {
                    // 获取具体车场配置，如果没有，获取全局配置信息
                    var config = configList.Find(x => x.MallID == park.MallID && x.PID == park.ID);
                    if (config == null)
                    {
                        config = configList.Find(x => x.MallID == park.MallID && x.PID == 0);
                    }
                    if (config != null)
                    {
                        var methodConfig = config.MethodConfigs.FirstOrDefault(x => x.Method.Equals("GetFreeSpaceNum") && x.Status == Status.Normal);
                        if (methodConfig != null)
                        {
                            var parkSpaces = Mc.Park.Service.Client.ServiceClient.GetInstance.GetFreeSpaceNum(new Mc.Park.Service.ContractModel.GetFreeSpaceNumRequest() { MallID = config.MallID, ParkCode = park.ParkCode, ParkID = (int)park.ID });
                            if (parkSpaces.Code == 1)
                            {
                                var parkSpace = parkSpaces.Data.Where(x => x.ParkCode == park.ParkCode);
                                if (parkSpace != null && parkSpace.Any())
                                {
                                    //await remainSpacesRepo.DeleteManyAsync(x => x.MallID == config.MallID && x.ParkCode != park.ParkCode);
                                    await remainSpacesRepo.AddorUpdate(new Mc.Park.Entity.RemainSpaces()
                                    {
                                        MallID = config.MallID,
                                        ParkID = park.ID,
                                        ParkCode = park.ParkCode,
                                        RemainCount = parkSpace.Select(x => x.FreeSpaceNum).Sum(),
                                        UpdateTime = DateTime.Now
                                    });
                                }
                                else
                                {
                                    _logger.LogInformation(string.Format("MallID:{0}的商场停车场{1}获取剩余车位数失败，原因：{2},接口返回内容：{3}", park.MallID, park.ParkName, parkSpaces.Message, parkSpaces.Extension.First(o => o.Key.Equals("ThirdPartyResponse")).Value));
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(string.Format("MallID:{0}的商场停车场{1}获取剩余车位数异常，原因：{2}", park.MallID, park.ParkName, ex.Message));
                }
            }
        }
    }
}
