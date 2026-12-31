using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.SHHQGCard;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.ClientApp.Service.ContractModel.SHHQGModel;
using Mc.Custom.Entity.SHHQG;
using Mc.Custom.Enum.SHHQG;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class HQGVirtualCardService
    {
        private SHHQGVirtualCardsRepo SHHQGVirtualCardsRepo => RepositoryContainer.Resolve<SHHQGVirtualCardsRepo>();

        /// <summary>
        /// 查询客户是否绑定储值卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<QueryBindVirtualCardRespose> QueryVirtualCardIsBind(QueryVirtualCardRequest request)
        {
            QueryBindVirtualCardRespose response = new QueryBindVirtualCardRespose();
            try
            {
                var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UserID, ISRealBonus = true };
                var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
                if (mallCardRes.Code != 1)
                {
                    response.Code = 0;
                    response.Data = new BindVirtualCard()
                    {
                        IsBind = false
                    };
                    response.Message = mallCardRes.Message;
                    return response;
                }

                var virtualCards = await SHHQGVirtualCardsRepo.GetListAsync(s => s.UserID == request.UserID && s.MallID == request.MallID && s.Status == 0);
                if (virtualCards != null && virtualCards.Any())
                {
                    List<VirtualCard> cardlist = new List<VirtualCard>();
                    foreach (var item in virtualCards)
                    {
                        cardlist.Add(new VirtualCard()
                        {
                            CardCode = item.CardCode,
                            Balance = item.Balance,
                            ExpiryDate = item.ExpiryDate,
                            Status = item.Status,
                            VirtualCardType = item.VirtualCardType.GetValue(),
                            VirtualCardTypeTitle = item.VirtualCardType.GetDesc()
                        });
                    }
                    response.Code = 1;
                    response.Data = new BindVirtualCard()
                    {
                        IsBind = true,
                        VirtualCards = cardlist
                    };
                    return response;
                }

                response.Code = 1;
                response.Data = new BindVirtualCard()
                {
                    IsBind = false
                };
                return response;

            }
            catch (Exception ex)
            {
                response.Code = 500;
                response.Message = ex.Message;
                return response;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<QueryVirtualCardRespose> QueryVirtualCardIsBindByCardCode(QueryVirtualCardRequest request)
        {
            QueryVirtualCardRespose response = new QueryVirtualCardRespose();
            try
            {
                var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UserID, ISRealBonus = true };
                var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
                if (mallCardRes.Code != 1)
                {
                    response.Code = 0;
                    response.Message = mallCardRes.Message;
                    return response;
                }

                var virtualCards = await SHHQGVirtualCardsRepo.GetAsync(s => s.UserID == request.UserID && s.MallID == request.MallID && s.Status == 0 && s.CardCode == request.CardCode);
                if (virtualCards != null)
                {
                    response.Code = 1;
                    response.Data = new VirtualCardInfo()
                    {
                        CardCode = request.CardCode
                    };
                    return response;
                }
                response.Code = 0;
                response.Message = "未查到相关数据";
                return response;
            }
            catch (Exception ex)
            {
                response.Code = 5000;
                response.Message = ex.Message;
                return response;
            }
        }

        /// <summary>
        /// 查询卡信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<QueryVirtualCardRespose> QueryVirtualCardAndBind(QueryVirtualCardRequest request)
        {
            QueryVirtualCardRespose queryVirtual = new QueryVirtualCardRespose();
            try
            {
                var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UserID, ISRealBonus = true };
                var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
                if (mallCardRes.Code != 1)
                {
                    queryVirtual.Code = 0;
                    queryVirtual.Message = mallCardRes.Message;
                    return queryVirtual;
                }
                var virtualCard = await SHHQGVirtualCardsRepo.GetListAsync(s => s.MallID == request.MallID && s.Status == 0 && s.CardCode == request.CardCode);
                if (virtualCard != null && virtualCard.Any())
                {
                    queryVirtual.Code = 0;
                    queryVirtual.Message = request.CardCode + "已被绑定";
                    return queryVirtual;
                }

                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "QueryVirtualCard",
                    Args = new List<string> { request.CardCode }
                })).ConfigureAwait(false);
                var result2 = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "VerifyCardPassWord",
                    Args = new List<string> { request.CardCode, request.CardPwd }
                })).ConfigureAwait(false);
                var virtualCardInfo = result.Data.ToObject<VirtualCardInfo>();
                if (result.Code != 1 || virtualCardInfo == null)
                {
                    queryVirtual.Code = 0;
                    queryVirtual.Message = result.Message;
                    return queryVirtual;
                }
                var pwd = result2.Data.ToObject<VirtualCardPwd>();
                if (pwd == null || pwd.retCode != "0000")
                {
                    queryVirtual.Code = 0;
                    queryVirtual.Message = result2.Message + pwd.retMsg;
                    return queryVirtual;
                }
                queryVirtual.Code = 1;
                queryVirtual.Data = virtualCardInfo;
                var mallExtentionConfig = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest { MallID = request.MallID, ConfigKey = "HQG_VirtualCardBin" });
                VirtualCardTypeConfig virtualCardType = new VirtualCardTypeConfig();
                if (mallExtentionConfig.Code == 1 && mallExtentionConfig.Data != null)
                {
                    virtualCardType = mallExtentionConfig.Data.ConfigValue.ToObject<VirtualCardTypeConfig>();
                }
                string cardbin = "";
                if (!string.IsNullOrWhiteSpace(request.CardCode) && request.CardCode.Length > 7)
                {
                    cardbin = request.CardCode.Trim(' ').Substring(0, 7);
                }
                SHHQGVirtualCards cards = new SHHQGVirtualCards()
                {
                    UserID = mallCardRes.Data.UID,
                    CardNo = mallCardRes.Data.CardNo,
                    MallID = mallCardRes.Data.MallID,
                    Mobile = mallCardRes.Data.Mobile,
                    CreateTime = DateTime.Now,
                    LastUpdateTime = null,
                    CardCode = virtualCardInfo.CardCode,
                    Balance = virtualCardInfo.Balance,
                    InitialBalance = virtualCardInfo.GetInitBalance(),//绑定时赋值 不再更新
                    ExpiryDate = virtualCardInfo.ExpiryDate,
                    UserName = mallCardRes.Data.UserName,
                    Status = 0
                };
                if (virtualCardType.GlobeLink.Any(s => s == cardbin))
                {
                    cards.VirtualCardType = VirtualCardType.GlobeLink;
                }
                if (virtualCardType.Holding.Any(s => s == cardbin))
                {
                    cards.VirtualCardType = VirtualCardType.Holding;
                }
                await SHHQGVirtualCardsRepo.InsertAsync(cards);
                return queryVirtual;

            }
            catch (Exception ex)
            {
                queryVirtual.Code = 500;
                queryVirtual.Message = ex.Message;
                return queryVirtual;
            }
        }

        /// <summary>
        /// 解绑
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<QueryVirtualCardRespose> VirtualCardDeleteBind(QueryVirtualCardRequest request)
        {
            QueryVirtualCardRespose queryVirtual = new QueryVirtualCardRespose() { Code = 1 };
            try
            {
                var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UserID, ISRealBonus = true };
                var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
                if (mallCardRes.Code != 1)
                {
                    queryVirtual.Code = 0;
                    queryVirtual.Message = mallCardRes.Message;
                    return queryVirtual;
                }
                await SHHQGVirtualCardsRepo.FindOneAndUpdateAsync(s => s.UserID == request.UserID && s.MallID == request.MallID && s.Status == 0 && s.CardCode == request.CardCode, x => x.Set(u => u.LastUpdateTime, DateTime.Now).Set(u => u.Status, 1));
                return queryVirtual;
            }
            catch (Exception ex)
            {
                queryVirtual.Code = 500;
                queryVirtual.Message = ex.Message;
                return queryVirtual;
            }
        }

        /// <summary>
        /// 查询卡信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<QueryVirtualCardRespose> QueryVirtualCard(QueryVirtualCardRequest request)
        {
            QueryVirtualCardRespose queryVirtual = new QueryVirtualCardRespose();
            try
            {
                var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UserID, ISRealBonus = true };
                var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
                if (mallCardRes.Code != 1)
                {
                    queryVirtual.Code = 0;
                    queryVirtual.Message = mallCardRes.Message;
                    return queryVirtual;
                }
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "QueryVirtualCard",
                    Args = new List<string> { request.CardCode }
                })).ConfigureAwait(false);
                var virtualCards = result.Data.ToObject<VirtualCardInfo>();
                if (result.Code != 1 || virtualCards == null)
                {
                    queryVirtual.Code = 0;
                    queryVirtual.Message = result.Message;
                    return queryVirtual;
                }
                //更新卡余额
                await SHHQGVirtualCardsRepo.FindOneAndUpdateAsync(s => s.UserID == request.UserID && s.MallID == request.MallID && s.Status == 0 && s.CardCode == request.CardCode, x => x.Set(u => u.Balance, virtualCards.Balance).Set(u => u.BalanceLastUpdateTime, DateTime.Now));

                queryVirtual.Code = 1;
                queryVirtual.Data = virtualCards;
                return queryVirtual;
            }
            catch (Exception ex)
            {
                queryVirtual.Code = 500;
                queryVirtual.Message = ex.Message;
                return queryVirtual;
            }
        }

        /// <summary>
        /// 查询卡支付
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<QueryVirtualCardPayRespose> QueryVirtualCardPay(QueryVirtualCardRequest request)
        {
            QueryVirtualCardPayRespose respose = new QueryVirtualCardPayRespose();
            try
            {
                var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UserID, ISRealBonus = true };
                var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
                if (mallCardRes.Code != 1)
                {
                    respose.Code = 0;
                    respose.Message = mallCardRes.Message;
                    return respose;
                }
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "QueryTokens",
                    Args = new List<string> { request.CardCode, request.TransNum }
                })).ConfigureAwait(false);
                var pay = result.Data.ToObject<VirtualCardPay>();
                if (result.Code != 1 || pay == null)
                {
                    respose.Code = 0;
                    respose.Message = result.Message;
                    return respose;
                }
                respose.Code = 1;
                respose.Data = pay;
                return respose;
            }
            catch (Exception ex)
            {
                respose.Code = 500;
                respose.Message = ex.Message;
                return respose;
            }
        }

        /// <summary>
        /// 卡交易消费明细查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<QueryConsumeLogResponse> QueryConsumeLog(QueryConsumeLogRequest request)
        {
            QueryConsumeLogResponse queryVirtual = new QueryConsumeLogResponse();
            try
            {
                var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UserID, ISRealBonus = true };
                var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
                if (mallCardRes.Code != 1)
                {
                    queryVirtual.Code = 0;
                    queryVirtual.Message = mallCardRes.Message;
                    return queryVirtual;
                }
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "QueryConsumeLog",
                    Args = new List<string> { request.CardCode, request.PageIndex, request.PageSize }
                })).ConfigureAwait(false);
                if (result.Code != 1)
                {
                    queryVirtual.Code = 0;
                    queryVirtual.Message = result.Message;
                    return queryVirtual;
                }
                var virtualCards = result.Data.ToObject<List<VirtualCardConsumeDetail>>();
                queryVirtual.Code = 1;
                queryVirtual.Data = virtualCards;
                return queryVirtual;

            }
            catch (Exception ex)
            {
                queryVirtual.Code = 500;
                queryVirtual.Message = ex.Message;
                return queryVirtual;
            }
        }

        /// <summary>
        /// 卡交易退货明细查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<QueryReturnLogResponse> QueryReturnLog(QueryConsumeLogRequest request)
        {
            QueryReturnLogResponse queryVirtual = new QueryReturnLogResponse();
            try
            {
                var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UserID, ISRealBonus = true };
                var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
                if (mallCardRes.Code != 1)
                {
                    queryVirtual.Code = 0;
                    queryVirtual.Message = mallCardRes.Message;
                    return queryVirtual;
                }
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "QueryReturnLog",
                    Args = new List<string> { request.CardCode, request.PageIndex, request.PageSize }
                })).ConfigureAwait(false);
                if (result.Code != 1)
                {
                    queryVirtual.Code = 0;
                    queryVirtual.Message = result.Message;
                    return queryVirtual;
                }
                var virtualCards = result.Data.ToObject<List<VirtualCardReturnDetail>>();
                queryVirtual.Code = 1;
                queryVirtual.Data = virtualCards;
                return queryVirtual;
            }
            catch (Exception ex)
            {
                queryVirtual.Code = 500;
                queryVirtual.Message = ex.Message;
                return queryVirtual;
            }
        }

        public static async Task<QueryVConsumeResultRespose> QueryVConsumeResult(QueryVConsumeResultRequest request)
        {
            QueryVConsumeResultRespose queryVConsume = new QueryVConsumeResultRespose();
            try
            {
                var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UserID, ISRealBonus = true };
                var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
                if (mallCardRes.Code != 1)
                {
                    queryVConsume.Code = mallCardRes.Code;
                    queryVConsume.Message = mallCardRes.Message;
                    return queryVConsume;
                }
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "QueryVConsumeResult",
                    Args = new List<string> { request.CardCode, request.VirtualCardPayToken }
                })).ConfigureAwait(false);
                if (result.Code != 1)
                {
                    queryVConsume.Code = 1;
                    queryVConsume.Message = result.Message;
                    return queryVConsume;
                }
                queryVConsume.Code = 1;
                queryVConsume.Data = result.Data.ToObject<QueryVConsumeResult>();
                return queryVConsume;
            }
            catch (Exception ex)
            {
                queryVConsume.Code = 500;
                queryVConsume.Message = ex.Message;
                return queryVConsume;
            }
        }
    }
}
