using Mc.Custom.ClientApp.Repository.IMS;
using Mc.Custom.ClientApp.Service.ContractModel.OpenAPI;
using Mc.Custom.Entity.IMS;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// IMS计划触达记录
    /// </summary>
    public class MarketingTaskService
    {
        private static CYDYCService cYDYCService = new CYDYCService();
        private static MarketingTaskRecordRepo marketingTaskRecordRepo => RepositoryContainer.Resolve<MarketingTaskRecordRepo>();
        public static async Task SaveRecord(MarketingTaskRecord entity)
        {
            await marketingTaskRecordRepo.InsertAsync(entity);
        }

        public static async Task SaveMitRecord(List<MarketingTaskRecord> entitys)
        {
            await marketingTaskRecordRepo.InsertBatchAsync(entitys);
        }

        public static async Task<List<MarketingTaskRecord>> GetListByUserAndPlanID(long mallId, long uid, long planId = 0)
        {
            if (planId == 0)
            {
                return await marketingTaskRecordRepo.GetListAsync(o => o.MallID == mallId && o.UserID == uid);
            }
            else
            {
                return await marketingTaskRecordRepo.GetListAsync(o => o.MallID == mallId && o.UserID == uid && o.PlanID == planId);
            }
        }

        public static async Task<MarketingTaskCheckResponse> MarketingTaskCheck(MarketingTaskCheckRequest request)
        {
            //获取会员
            var memberRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile,
                CardNO = request.CardNo,
            });
            if (memberRes.Code != 1)
            {
                return new MarketingTaskCheckResponse() { Code = memberRes.Code, Message = memberRes.Message };
            }
            var list = await GetListByUserAndPlanID(request.MallID, memberRes.Data.UID, request.PlanID);
            if (list != null)
            {
                return new MarketingTaskCheckResponse()
                {
                    Data = list.Select(o => new MarketingTaskCheckItemModel()
                    {
                        TaskID = o.ID,
                        PlanID = o.PlanID,
                        Time = o.Time.ToString("yyyy-MM-dd HH:mm:ss")
                    }).ToList()
                };
            }
            return new MarketingTaskCheckResponse() { };
        }


        public static async Task<ContractModel.MQ.MQNoResultResponse> MQSaveRecord(ContractModel.MQ.MarketingTaskRequestModel request)
        {
            if (request.SendCount > 1)
            {
                var list = new List<MarketingTaskRecord>();
                for (int i = 0; i < request.SendCount; i++)
                {
                    list.Add(new MarketingTaskRecord()
                    {
                        MallID = request.MallID,
                        UserID = request.UserID,
                        PlanID = request.PlanID,
                        Time = DateTime.Now
                    });
                }
                await SaveMitRecord(list);
            }
            else
            {
                await SaveRecord(new MarketingTaskRecord()
                {
                    MallID = request.MallID,
                    UserID = request.UserID,
                    PlanID = request.PlanID,
                    Time = DateTime.Now
                });
            }
            return new ContractModel.MQ.MQNoResultResponse();
        }

        public static async Task<ContractModel.MQ.MQNoResultResponse> MQSaveRecord(ContractModel.MQ.MQMarketingRuleActiveModel request)
        {
            if (request.SendCount > 1)
            {
                var list = new List<MarketingTaskRecord>();
                for (int i = 0; i < request.SendCount; i++)
                {
                    list.Add(new MarketingTaskRecord()
                    {
                        MallID = request.MallID,
                        UserID = request.UserID,
                        PlanID = request.PlanID,
                        Time = DateTime.Now
                    });
                }
                await SaveMitRecord(list);
            }
            else
            {
                await SaveRecord(new MarketingTaskRecord()
                {
                    MallID = request.MallID,
                    UserID = request.UserID,
                    PlanID = request.PlanID,
                    Time = DateTime.Now
                });
            }
          await  cYDYCService.SaveCustomTaskSchedule(request);
            return new ContractModel.MQ.MQNoResultResponse();
        }

    }
}
