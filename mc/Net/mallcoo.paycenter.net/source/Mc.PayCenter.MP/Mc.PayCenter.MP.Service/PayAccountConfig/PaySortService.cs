using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Repository.PayAccountConfig;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.PayCenter.Service.PayAccountConfig
{

    [DependencyIoc(typeof(PaySortService))]
    public class PaySortService
    {
        static PaySortRepository _repoisotry = GlobalAppContext.ServiceProvider.GetRequiredService<PaySortRepository>();
        static PaySortService _instance;
        static MallSpecialChannelRepository _channelRepository=new MallSpecialChannelRepository();
        static PayChannelService _channelService=new PayChannelService();
        public static PaySortService Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (typeof(PaySortService))
                        _instance = new PaySortService();
                }
                return _instance;
            }
        }
        public async Task<PaySort> GetAsyncByMallId(long mallId)
        {
            var paysort = await _repoisotry.GetByMallId(mallId);
            var allSorts = await _channelService.GetGroups(mallId, 0);
            if (paysort == null)
            {
                paysort = new PaySort
                {
                    MallId = mallId,
                    GroupSorts = allSorts.OrderBy(a => a.Sort).ToList(),
                };
            }
            paysort.GroupSorts = paysort.GroupSorts ?? allSorts.OrderBy(a => a.Sort).ToList();
            var allIds = allSorts.Select(a => a.ID).ToList();
            var pIds = paysort.GroupSorts.Select(a => a.ID).ToList();
            //移除不在所有支付组中的数据
            paysort.GroupSorts = paysort.GroupSorts.Where(a => allIds.Contains(a.ID)).ToList();
            //添加所有组中有，而商场没有的支付组
            paysort.GroupSorts.AddRange(allSorts.Where(a => !pIds.Contains(a.ID)));
            paysort.GroupSorts = paysort.GroupSorts.OrderBy(g => g.Sort).ToList();
            var i = 0;
            foreach (var groupSort in paysort.GroupSorts)
            {
                groupSort.Sort = i;
                i++;
            }
            //var channels=new List<PayChannel>();
            //var special = await _channelRepository.GetAsync(mallId);
            //if (special != null && special.SpecialChannels.Any())
            //    channels = special.SpecialChannels;
            ////所有的特殊支付方式
            //var allSpecialChannels = PayChanelAll.GetSpecialChannels().Select(a => a.Channel).ToList();
            //var source = paysort.ChannelInfoList.Union(ChannelSortAll.All).ToList();
            ////移除掉不在商场定制支付方式的排序
            //source=source.Except(source.Where(a => allSpecialChannels.Contains(a.Channel)&&!channels.Contains(a.Channel))).ToList();
            //var addChannel = channels.Except(source.Select(a => a.Channel)).ToList();
            //if (addChannel.Any())
            //{
            //    source.AddRange(addChannel.ConvertAll(a=>new ChannelSort
            //    {
            //        Channel = a,
            //        SortID = 10,
            //        GroupName = a.GetChName(),
            //    }));
            //}
            //paysort.ChannelInfoList = source;
            if (string.IsNullOrEmpty(paysort.ID))
                await _repoisotry.InsertAsync(paysort);
            //await _repoisotry.Edit(paysort);
            return paysort;
        }
        public async Task<PaySort> Edit(PaySort entity)
        {
           return await _repoisotry.Edit(entity);
        }
    }
}
