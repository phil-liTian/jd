using Mc.Mall.Enum;
using Mc.Promotion.Code;
using Mc.Promotion.Repository;
using Mc.Promotion.Service.ContractModel.Activity;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service
{
    /// <summary>
    /// 活动服务层
    /// </summary>
    public class ActivityService
    {
        /// <summary>
        /// 活动仓储
        /// </summary>
        private ActivityRepo activityRepo => RepositoryContainer.Resolve<ActivityRepo>();
        /// <summary>
        /// 商场仓储
        /// </summary>
        private MallRepo mallRepo => RepositoryContainer.Resolve<MallRepo>();
        /// <summary>
        /// 订单仓储
        /// </summary>
        private PromotionOrderRepo orderRepo => RepositoryContainer.Resolve<PromotionOrderRepo>();
        /// <summary>
        /// 订单仓储
        /// </summary>
        private PromotionSessionRepo promotionSessionRepo => RepositoryContainer.Resolve<PromotionSessionRepo>();

        /// <summary>
        /// 根据活动ID列表或集团ID查找活动
        /// </summary>
        /// <param name="activiIDList">活动ID列表</param>
        /// <param name="groupMallID">集团ID</param>
        /// <returns></returns>
        public async Task<ActivityBatchResponse> GetActivityListByIDList(List<long> activiIDList, long? groupMallID)
        {
            if (activiIDList == null || activiIDList.Count == 0)
            {
                //不传参你查什么
                return new ActivityBatchResponse
                {
                    Code = CodeEnum.ParamsError.GetValue(),
                    Message = CodeEnum.ParamsError.GetDesc()
                };
            }
            if (activiIDList.Count > 100)
            {
                //太多了查不了
                return new ActivityBatchResponse
                {
                    Code = CodeEnum.ParamsError.GetValue(),
                    Message = "请求ID不能超过一百"
                };
            }
            var mallIDList = new List<long>();
            if (groupMallID != null)
            {
                //查集团下的所有商场
                mallIDList = await mallRepo.GetMallIDByGroupID(groupMallID.Value);
            }
            var activityList = await activityRepo.GetActivityListByIDList(activiIDList, mallIDList);

            if (activityList.Count == 0)
            {
                return new ActivityBatchResponse
                {
                    Code = CodeEnum.DataIsNull.GetValue(),
                    Message = CodeEnum.DataIsNull.GetDesc(),
                };
            }
            var data = new List<ActivityModel>();
            foreach (var activity in activityList)
            {
                data.Add(Util.ModelConverter.ConvertObject<Mall.Entity.Promotion, ActivityModel>(activity));
            }
            return new ActivityBatchResponse
            {
                Code = CodeEnum.Success.GetValue(),
                Message = CodeEnum.Success.GetDesc(),
                Data = data
            };
        }

        /// <summary>
        /// 根据订单号查询订单详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetOrderByOrderNoResponse> GetOrderByOrderNo(string orderNo)
        {
            var order = await orderRepo.GetOrderByOrderNo(orderNo);
            var data = Util.ModelConverter.ConvertObject<Mall.Entity.PromotionOrder, PromotionOrderModel>(order);
            if (data == null)
            {
                return new GetOrderByOrderNoResponse
                {
                    Code = CodeEnum.DataIsNull.GetValue(),
                    Message = CodeEnum.DataIsNull.GetDesc(),
                };
            }
            return new GetOrderByOrderNoResponse
            {
                Code = CodeEnum.Success.GetValue(),
                Message = CodeEnum.Success.GetDesc(),
                Data = data
            };
        }

        #region 根据ID查询活动-优惠
        public async Task<InformationResponse> GetInformation(InformationRequest request)
        {
            var result = new InformationResponse();
            var modelList = new List<InformationModel>();
            if (request.MallID < 1 || request.PromotionIDList == null || request.PromotionIDList.Count < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var entityList = await activityRepo.GetByIDList(mallID: request.MallID, idList: request.PromotionIDList);
            if (entityList == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "获取商场活动异常";
                return result;
            }
            List<Mall.Entity.PromotionSession> sessionList = new List<Mall.Entity.PromotionSession>();
            var findActivityList = entityList.FindAll(x => x.UsedForType == PromotionUsedForType.Activity);
            if (findActivityList != null && findActivityList.Count > 0)
            {
                var activityIdList = findActivityList.Select(o => o.ID).ToList();
                sessionList = await promotionSessionRepo.GetIFSSessionList(mallID: request.MallID, activityIdList: activityIdList);

            }
            InformationModel model;
            foreach (var item in entityList)
            {
                model = new InformationModel();
                model.ID = item.ID;
                model.Name = item.Name;
                model.UsedForType = item.UsedForType;
                model.IsNeedSign = item.IsNeedSign;
                model.Photo = string.IsNullOrEmpty(item.PhotoForList) ? item.Photo : item.PhotoForList;
                model.PayAmount = Math.Round(item.PayAmount, 2);
                model.DeductionBonus = Math.Round(item.DeductionBonus, 2);
                if (item.UsedForType == PromotionUsedForType.Activity && item.IsNeedSign)
                {
                    var itemSessionList = sessionList.FindAll(x => x.PromotionID == item.ID);
                    if (itemSessionList != null && itemSessionList.Count > 0)
                    {
                        model.TotalCount = itemSessionList.Sum(o => o.TotalCount);
                        var surplusQuota = itemSessionList.Sum(o => o.RemainCount);
                        model.JoinCount = model.TotalCount - surplusQuota;
                        var effectSessionList = itemSessionList.FindAll(o => o.EnterEndTime > DateTime.Now);
                        if (effectSessionList != null && effectSessionList.Count > 0)
                        {
                            model.EffectCount = effectSessionList.Sum(o => o.RemainCount);
                        }
                    }
                }
                modelList.Add(model);
            }

            result.Data = modelList;
            return result;
        }
        #endregion
    }
}