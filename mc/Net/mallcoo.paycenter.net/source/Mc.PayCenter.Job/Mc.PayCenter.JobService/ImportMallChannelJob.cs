using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.PayChannels;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.Util;
using Quartz;

namespace Mc.PayCenter.JobService
{
    [DisallowConcurrentExecution]
    public class ImportMallChannelJob:DistributeJob
    {
        readonly IPayAccountConfigRepository _accountRepoy;
        readonly IMallChannelRepository _channelRepo;
        readonly IMallService _mallService;

        public ImportMallChannelJob()
        {
            var _services = GlobalAppContext.ServicesCollection;
            _accountRepoy = ObjectFactory.GetInstance<IPayAccountConfigRepository>(_services);
            _channelRepo = ObjectFactory.GetInstance<IMallChannelRepository>(_services);
            _mallService = ObjectFactory.GetInstance<IMallService>(_services);
            
        }

        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            var accounts =await _accountRepoy.GetListAsync(a => true);
            foreach (var account in accounts)
            {
                if (string.IsNullOrEmpty(account.AccountGroup?.PaPayAccount?.MerId))
                    continue;
                if(await _channelRepo.Exists($"{account.MallId}_{(int)PayChannel.PaPay}"))
                    continue;
                var paAccount = account.AccountGroup.PaPayAccount;
                var mallChannel = new MallChannelConfig
                {
                    ID = $"{account.MallId}_{(int)PayChannel.PaPay}",
                    Channel = (int)PayChannel.PaPay,
                    ChannelName = PayChannel.PaPay.Description(),
                    Description = paAccount.Description,
                    DisplayName = paAccount.PayName,
                    IconUrl = paAccount.IconUrl,
                    MallId = account.MallId,
                    MallName =await _mallService.GetMallNameById(account.MallId),
                    ShowDescription = true,
                    UpdateTime = DateTime.Now,
                    Updator = "System",
                    UpdatorId = 0,
                };
                await _channelRepo.InsertOrUpdateAsync(mallChannel);
            }
        }
    }
}
