using EmitMapper;
using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Redeem.Model;
using Mc.Gift.MP.ContractModel.Redeem.Request;
using Mc.Redeem.Entity;
using Mc.Redeem.MP.Repository;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.MP.Service.Redeem
{
    public  class RedeemRecordService:BaseService
    {

        RedeemRecordRepo redeemRecordRepo;
        public RedeemRecordService(RedeemRecordRepo _redeemRecordRepo) {
            redeemRecordRepo = _redeemRecordRepo;
        }
        public async Task<BasePageResponse<RedeemRecordModel>> GetRedeemRecordPageList(RedeemRecordPageRequest request)
        {
            if (request.EndTime.HasValue)
            {
                request.EndTime = request.EndTime.Value.Date.AddDays(1);
            }
            var list = redeemRecordRepo.GetList(request.MallID, request.ID, request.NickName, request.Mobile, request.StartTime, request.EndTime, request.PageIndex, request.PageSize);
            var count = redeemRecordRepo.GetListCount(request.MallID, request.ID, request.NickName, request.Mobile, request.StartTime, request.EndTime);
            await Task.WhenAll(list, count);
            return new BasePageResponse<RedeemRecordModel>()
            {
                Code=1,
                Data= ObjectMapperManager.DefaultInstance.GetMapper<List<RedeemRecord>,
                List<RedeemRecordModel>>().Map(list.Result),
                Count= count.Result
            };
        }


        public async Task<List<RedeemRecord>> GetList(RedeemRecordPageRequest request) {
            return  await redeemRecordRepo.GetList(request.MallID, request.ID, request.NickName, request.Mobile, request.StartTime, request.EndTime, 0, 0);
        }
    }
}
