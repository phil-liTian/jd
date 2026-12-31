using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Models;
using Mc.PayCenter.Repository;
using Mc.PayCenter.Repository.PayChannels;

namespace Mc.PayCenter.Service
{
    public class TransactionFlowService
    {
        private  readonly TransactionFlowRepository _repository = new TransactionFlowRepository();
        private readonly ChannelInfoRepository channelInfoRepository = new ChannelInfoRepository();

        public async Task<Tuple<List<InOutTradeFlow>, long, decimal, decimal>> GetListAsync(SearchTransactionFlowModel model ,int pageIndex,int pageSize,bool queryAmount)
        {
            var result = await _repository.GetListAsync(model.MallId, model.PayTarget, model.TradeType, model.Channel, model.StartTime.GetValueOrDefault(), model.EndTime.GetValueOrDefault().AddDays(1), pageIndex, pageSize,queryAmount);
            var channelInfoList =await channelInfoRepository.GetListAsync();
            var list = result.Item1;
            list.ForEach(f =>
            {
                int channelInt;
                if (int.TryParse(f.PayChannel, out channelInt))
                {
                    f.PayChannel = channelInfoList.First(l => l.EnumValue == int.Parse(f.PayChannel)).DisplayName;
                } 
            });
            return result;
        }
    }
}
