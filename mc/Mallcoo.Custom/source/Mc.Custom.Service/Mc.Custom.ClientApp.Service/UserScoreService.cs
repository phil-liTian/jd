using Mc.Custom.ClientApp.Repository.User;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.OpenAPI;
using Mc.Custom.Entity.User;
using MongoDB.Driver.Linq;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 消费
    /// </summary>
    public class UserScoreService
    {
        /// <summary>
        /// 进BI消费信息
        /// </summary>
        private static UserScoreBIRecordRepo consumeBIRecordRepo => RepositoryContainer.Resolve<UserScoreBIRecordRepo>();

        /// <summary>
        /// 保存进BI的数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task SaveBIImportData(ContractModel.OpenAPI.UserScoreBIImportRequest request)
        {
            var entity = new UserScoreBIRecord()
            {
                MallID = request.MallID,
                UID = request.UID,
                ShopId = request.ShopId,
                PosID = request.PosID,
                TradeSerialNo = request.TradeSerialNo,
                Amount = request.Amount,
                ConsumeTime = request.ConsumeTime,
                IsReturn = request.IsReturn,
                BIImportData = request.BIImportData,
            };
            await consumeBIRecordRepo.UpdateOneAsync(o => o.MallID == request.MallID && o.TradeSerialNo == request.TradeSerialNo, entity, isUpsert: true);
        }

        /// <summary>
        /// 查询保存的记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<UserScoreGetBIImportDataResponseModel>> GetBIImportData(UserScoreGetBIImportDataRequest request)
        {
            var entity = await consumeBIRecordRepo.GetBIImportData(request.MallID, request.ShopId, request.ConsumeTime, request.TradeSerialNo, request.PosID);
            if (entity != null)
            {
                if (entity.IsReturn == false)
                {
                    return new ResponseModel<UserScoreGetBIImportDataResponseModel>()
                    {
                        Data = new UserScoreGetBIImportDataResponseModel()
                        {
                            ID = entity.ID,
                            Data = entity.BIImportData,
                        }
                    };
                }
                else
                {
                    return new ResponseModel<UserScoreGetBIImportDataResponseModel>()
                    {
                        Code = 2,
                        Data = new UserScoreGetBIImportDataResponseModel()
                        {
                            ID = entity.ID,
                            Data = entity.BIImportData,
                        }
                    };
                }
            }
            return new ResponseModel<UserScoreGetBIImportDataResponseModel>() { Code = 0, Message = "无记录" };
        }

        /// <summary>
        /// 退货退积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> ReturnByBIImportData(UserScoreReturnByBIImportDataRequest request)
        {
            await consumeBIRecordRepo.ReturnByBIImportData(request.MallID, request.ShopId, request.RecordID, request.ReturnTradeID, request.ReturnAmount, request.ReturnTime);
            return new ResponseModel();
        }
    }
}
