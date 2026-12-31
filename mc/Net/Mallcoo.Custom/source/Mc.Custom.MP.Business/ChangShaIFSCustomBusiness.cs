using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.ChangShaIFS;
using MongoDB.Driver;
using MongoDB.Repository;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class ChangShaIFSCustomBusiness:BaseBusiness
    {
        private MLong_CustomRepostory<LotteryCustomManage> LotteryRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<LotteryCustomManage>>();

        public async Task<Tuple<List<LotteryCustomManage>, long>> SearchLottery(long mallid, string mobile, string Creater,long? LotterId,string menberName,string menberCard, int pageIndex , int pageSize )
        {
            return await SearchLotteryList(mallid, mobile, Creater, LotterId, menberName, menberCard,pageIndex,pageSize);
        }
        public async Task<Tuple<List<LotteryCustomManage>, long>> SearchLotteryList(long mallid, string mobile, string Creater, long? LotterId, string menberName, string menberCard, int? pageIndex, int? pageSize )
        {
            List<FilterDefinition<LotteryCustomManage>> filterList = new List<FilterDefinition<LotteryCustomManage>>();
            filterList.Add(MLong_CustomRepostory<LotteryCustomManage>.Filter.Eq(x => x.MallID, mallid));
            filterList.Add(MLong_CustomRepostory<LotteryCustomManage>.Filter.Eq(x => x.IsDel, false));
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(MLong_CustomRepostory<LotteryCustomManage>.Filter.Where(x => x.Mobile.Contains(mobile)));
            }
            if (!string.IsNullOrEmpty(Creater))
            {
                filterList.Add(MLong_CustomRepostory<LotteryCustomManage>.Filter.Where(x => x.Creator.Contains(Creater)));
            }
            if (LotterId.HasValue && LotterId > 0)
            {
                filterList.Add(MLong_CustomRepostory<LotteryCustomManage>.Filter.Where(x => x.LotteryId == LotterId));
            }
            if (!string.IsNullOrEmpty(menberName))
            {
                filterList.Add(MLong_CustomRepostory<LotteryCustomManage>.Filter.Where(x => x.UserName.Contains(menberName)));
            }
            if (!string.IsNullOrEmpty(menberCard))
            {
                filterList.Add(MLong_CustomRepostory<LotteryCustomManage>.Filter.Where(x => x.CardNo.Contains(menberCard)));
            }

            var filter = MLong_CustomRepostory<LotteryCustomManage>.Filter.And(filterList);
            if (pageIndex.HasValue && pageSize.HasValue)
            {
                return await LotteryRepostory.TupleList(filter, MLong_CustomRepostory<LotteryCustomManage>.Sort.Descending(x => x.CreateTime), pageIndex.Value, pageSize.Value);
            }
            else
            {
                return await LotteryRepostory.TupleList(filter, MLong_CustomRepostory<LotteryCustomManage>.Sort.Descending(x => x.CreateTime));
            }
        }

        public async Task<Tuple<bool, string>> SaveLotteryCustomDefaultManage(LotteryCustomManage entity)
        {
            try
            {
                entity = DefaultVal<LotteryCustomManage>(entity);
               var card= await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest() { MallID = entity.MallID, UserID = entity.UserID });
                if(card.Code==1&& card.Data != null)
                {
                    entity.CardNo = card.Data.CardNo;
                }
                if (entity.Count < 0)
                {
                    //抽奖服务 lottery.service.mallcoo.cn 已下线，查询/扣减机会调用暂时注释，直接返回失败但不阻断主流程
                    //var userChances = await Mc.Lottery.Service.Client.APIClient.GetInstance.GetUserChance(new Lottery.ContractModel.DTO.GetUserChanceParam()
                    //{
                    //    BiID = entity.LotteryId,
                    //    UserID = entity.UserID,
                    //    MallID = entity.MallID
                    //});
                    //if(userChances.Code== Lottery.Enum.Code.Success && userChances.Data.Count >= Math.Abs(entity.Count))
                    //{
                    //    var redurceRes = await Mc.Lottery.Service.Client.APIClient.GetInstance.ReduceUserChance(new Lottery.ContractModel.DTO.ReduceUserChanceParam()
                    //    {
                    //        BiID = entity.LotteryId,
                    //        Count = Math.Abs(entity.Count),
                    //        MallID = entity.MallID,
                    //        UserID = entity.UserID
                    //    });
                    //    if (redurceRes.Code == Lottery.Enum.Code.Success)
                    //    {
                    //        await LotteryRepostory.InsertAsync(entity);
                    //        return new Tuple<bool, string>(true, string.Empty);
                    //    }
                    //    return new Tuple<bool, string>(false, redurceRes.Message);
                    //}
                    //else
                    //{
                    //    return new Tuple<bool, string>(false, "当前用户没有足够的抽奖机会可扣除");
                    //}
                    return new Tuple<bool, string>(false, "抽奖服务已下线");
                }
                else
                {
                    //抽奖服务已下线，加机会调用暂时注释，直接返回失败但不阻断主流程
                    //var lotteryRes = await Mc.Lottery.Service.Client.APIClient.GetInstance.AddUserChance(new Lottery.ContractModel.DTO.AddUserChanceParam
                    //{
                    //    BiID = entity.LotteryId,
                    //    ChanceType = Lottery.Enum.ChanceType.Largess,
                    //    Count = entity.Count,
                    //    MallID = entity.MallID,
                    //    UserID = entity.UserID
                    //});
                    //if (lotteryRes.Code == Lottery.Enum.Code.Success)
                    //{
                    //    await LotteryRepostory.InsertAsync(entity);
                    //    return new Tuple<bool, string>(true, string.Empty);
                    //}
                    //return new Tuple<bool, string>(false, lotteryRes.Message);
                    return new Tuple<bool, string>(false, "抽奖服务已下线");
                }
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, ex.Message);
            }
        }

        public Task<List<KeyValue<string, long>>> LotterList(long mallid)
        {
            //抽奖服务 lottery.service.mallcoo.cn 已下线，列表查询调用暂时注释，返回空集合但不阻断主流程
            //var lotteryList = await Mc.Lottery.Service.Client.APIClient.GetInstance.GetPageLotteryList(new Lottery.ContractModel.GetBasicInformationLotteryParam()
            //{
            //    mallID = mallid,
            //    pageIndex = 1,
            //    pageSize = int.MaxValue
            //});
            //if (lotteryList.Code == Lottery.Enum.Code.Success && lotteryList.Data != null)
            //{
            //    return lotteryList.Data.Item1.Select(x => new KeyValue<string, long>() { Key = x.Name, Value = x.ID }).ToList();
            //}
            return Task.FromResult(new List<KeyValue<string, long>>());
        }


        public async Task<Tuple<ClientUser.Service.ContractModel.UserCModel,string>> GetMenberInfo(long mallid, string mobile)
        {
            string msg = string.Empty;

            var card = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest() { MallID = mallid, Mobile = mobile });
            if(card.Code==1&& card.Data != null)
            {
                var userInfo = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                {
                    MallID = mallid,
                    Mobile = mobile
                });
                if (userInfo.Code == 1 && userInfo.Data != null)
                {
                    return new Tuple<ClientUser.Service.ContractModel.UserCModel, string>(userInfo.Data, msg);
                }
                else
                {
                    msg = card.Message;
                }
            }
            else
            {
                msg = card.Message;
            }
            return new Tuple<ClientUser.Service.ContractModel.UserCModel, string>(null, msg);
        }

    }
}
