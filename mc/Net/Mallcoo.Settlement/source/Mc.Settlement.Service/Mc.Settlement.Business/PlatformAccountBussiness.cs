using Mallcoo.Transfer.Protocol;
using Mallcoo.Transfer.Service.Client;
using Mc.PayCenter.Enum.Std;
using Mc.PayCenter.Protocol.Std;
using Mc.Settlement.Repository.Implements;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Settlement.Business
{
    public class PlatformAccountBussiness
    {
        private PlatformAccountRepository _platformAccountRepository;
        public PlatformAccountBussiness(PlatformAccountRepository platformAccountRepository)
        {

            _platformAccountRepository = platformAccountRepository;
        }
        public async Task<PayResponse<PlatformAccountResult>> GetPlatformAccount(long mallId, long platformID)
        {
            var res = new PayResponse<PlatformAccountResult>();
            //微信
            if (platformID == 1)
            {
                var req = new PlatformAccountRequest
                {
                    MallId = mallId
                };
                res = await Mc.PayCenter.Client.PayService.Instance.GetPlatformAccountsAsync(req);
                var resTransfer = await GetTransferService(mallId);
                if (resTransfer != null && resTransfer.Accounts != null && resTransfer.Accounts.Count > 0)
                {
                    var transferServiceList = resTransfer.Accounts.Select(x => new PlatformAccountEntity
                    {
                        Channel = (int)PayChannel.None,//冗余付款中心渠道暂定为0
                        ChannelName = x.ChannelName,
                        MchNo = x.MchNo
                    }).ToList();
                    res.Data.PlatformAccounts.AddRange(transferServiceList);
                }
            }
            //京东
            else if (platformID == 2)
            {
                var platformaccouts = await _platformAccountRepository.GetListAsync(t => t.Platform == 2 && t.Status == Enum.Status.Normal);
                if (platformaccouts != null)
                {
                    res.Code = 1;
                    res.Data = new PlatformAccountResult() { PlatformAccounts = new List<PlatformAccountEntity>() };
                    foreach (var platform in platformaccouts)
                    {
                        res.Data.PlatformAccounts.Add(new PlatformAccountEntity()
                        {
                            Channel = platform.Channel,
                            ChannelName = platform.ChannelName,
                            MchNo = platform.MchNo
                        });
                    }
                };
            }
            return res;
        }
    /// <summary>
    /// 获取付款中心服务商
    /// </summary>
    /// <param name="mallId"></param>
    /// <returns></returns>
    private async Task<GetMallAccountsModel> GetTransferService(long mallId)
    {
        try
        {
            var req = new GetMallAccountsRequest
            {
                MallId = mallId
            };
            var res = await TransferAsyncClient.Instance.GetMallAccounts(req);
            if (res.Code == Mallcoo.Transfer.Enum.ResponseCode.Success)
                return res.Data;
            return null;
        }
        catch (Exception ex)
        {
            return null;
        }
    }
}
}
