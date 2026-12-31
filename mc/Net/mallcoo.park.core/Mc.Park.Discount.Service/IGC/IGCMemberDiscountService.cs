using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// IGC会员根据卡等级消费优惠
    /// </summary>
    [ParameterCheck(false)]
    public class IGCMemberDiscountService : BaseDiscountService, IDiscountService
    {
        DZMemberRightUseInfoRepo dzMemberRightsUseInfoRepo = RepositoryContainer.Resolve<DZMemberRightUseInfoRepo>();
        static readonly int pageSize = 2000;

        public IGCMemberDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;

            if (request.CardNo == Code.CodeEnum.Exception.GetDesc() || request.Mobile == Code.CodeEnum.Exception.GetDesc())
            {
                result.Data.Status = false;
                result.Data.IsShow = true;
                RightsModel rm = new RightsModel();
                rm.OrderRecord = request.OrderRecord;
                rm.RightsID = "";
                rm.Amount = 0;
                rm.Minutes = 0;
                rm.RightsType = 0;
                result.Data.RightsList.Add(rm);
                result.Data.ListTips = "系统异常暂无法为您提供优惠";
                return result;
            }

            var rightsSet = await dzCommonRightsSetRepo.GetAsync(x => x.MallID == request.MallID);
            if (rightsSet == null || rightsSet.IGCMemberSet == null || rightsSet.IGCMemberSet.CardSetList == null || rightsSet.IGCMemberSet.CardSetList?.Count == 0)
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = "未配置优惠规则";
                return result;
            }

            var memberRightConfig = rightsSet.IGCMemberSet.CardSetList.Find(x => x.CardID == request.CardTypeID);
            if (memberRightConfig == null || memberRightConfig.ConsumAmount == 0
                && ((memberRightConfig.RightType == Enum.MallAllowanceType.Cash && memberRightConfig.FreeAmount == 0)
                || (memberRightConfig.RightType == Enum.MallAllowanceType.Time && memberRightConfig.FreeTime == 0))
                )
            {
                result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
                result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc();
                return result;
            }
            // 获取当前使用记录
            var memberRights = await dzMemberRightsUseInfoRepo.GetAsync(x => x.MallID == request.MallID && (x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date)
          && x.UID == request.UID);
            if (memberRights != null && memberRights.Status == Park.Enum.Status.Freezed)
            {
                result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                result.Message = "该权益已被使用";//Code.CodeEnum.RightHasUsed.GetDesc();
                result.Data.IsShow = true;
                result.Data.Status = false;
                result.Data.RightsList.Add(new RightsModel());
                return result;
            }

            double consumeTotalAmount = 0;
            // 根据消费记录进行优惠发放
            try
            {
                // 接口返回金额为元
                var list = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetConsumeBonusListAsync(new ClientUser.Service.ContractModel.GetConsumeBonusModelRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UID,
                    ConsumeStartTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd") + " 00:00:00"),
                    ConsumeEndTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd") + " 23:59:59"),
                    PageSize = pageSize,
                });
                if (list.Code == 1 && list.Data?.Count > 0)
                {
                    var cList = list.Data.ConsBonusDetailList;
                    if (cList?.Count > 0)
                    {
                        consumeTotalAmount = (cList.Sum(x => x.Amount) * 100);
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Data.Status = false;
                result.Data.IsShow = false;
                RightsModel rm = new RightsModel();
                rm.OrderRecord = request.OrderRecord;
                rm.RightsID = "";
                rm.Amount = 0;
                rm.Minutes = 0;
                rm.RightsType = 0;
                result.Data.RightsList.Add(rm);
                result.Data.ListTips = ex.Message;
                return result;
            }

            if (consumeTotalAmount >= memberRightConfig.ConsumAmount)
            {
                if (memberRights == null)
                {
                    memberRights = new DZMemberRightUseInfo(request.MallID, request.UID, request.Mobile, "", "", "");
                    memberRights.Right.CardTypeID = request.CardTypeID;
                    memberRights.Right.MemberAmount = memberRightConfig.RightType == Enum.MallAllowanceType.Cash ? (int)memberRightConfig.FreeAmount : 0;
                    memberRights.Right.MemberTime = memberRightConfig.RightType == Enum.MallAllowanceType.Cash ? 0 : memberRightConfig.FreeTime;
                    memberRights.Right.RightType = memberRightConfig.RightType;
                    memberRights.RightsID = Guid.NewGuid().ToString("N");
                    await dzMemberRightsUseInfoRepo.InsertAsync(memberRights, MongoDB.Driver.WriteConcern.Acknowledged);
                }
                else
                {
                    if (memberRights.Right.GetKey() != memberRightConfig.GetKey())
                    {
                        MemberRight newRight = new MemberRight()
                        {
                            CardTypeID = memberRightConfig.CardID,
                            MemberLevel = memberRightConfig.CardTitle,
                            RightType = memberRightConfig.RightType,
                            MemberAmount = memberRightConfig.FreeAmount,
                            MemberTime = memberRightConfig.FreeTime
                        };
                        await dzMemberRightsUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == memberRights.ID,
                            x => x.Set(u => u.Right, newRight).Set(u => u.UpdateTime, DateTime.Now));
                    }
                }
            }
            else
            {
                if (memberRights != null)
                {
                    await dzMemberRightsUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == memberRights.ID,
                        x => x.Set(u => u.Status, Park.Enum.Status.Deleted).Set(u => u.UpdateTime, DateTime.Now));
                }
                result.Data.Status = false;
                result.Data.IsShow = true;
                RightsModel rm = new RightsModel();
                rm.OrderRecord = request.OrderRecord;
                result.Data.RightsList.Add(new RightsModel());
                result.Data.ListTips = $"{request.CardTitle}卡会员消费满{(memberRightConfig.ConsumAmount / 100.0).ToString("0.##")}元，即可享受权益";
                return result;
            }

            result.Data.ShowType = 0;
            result.Data.IsShow = true;//展示
            result.Data.IsIntellegent = rightsSet.IGCMemberSet.IsIntellegent;
            result.Data.Status = true;
            RightsModel m = new RightsModel();
            m.OrderRecord = request.OrderRecord;
            m.RightsID = memberRights.ID;
            m.RightsType = memberRightConfig.RightType == Enum.MallAllowanceType.Cash ? 0 : 1;
            m.Amount = memberRightConfig.RightType == Enum.MallAllowanceType.Cash ? (int)memberRightConfig.FreeAmount : 0;
            m.Minutes = memberRightConfig.RightType == Enum.MallAllowanceType.Cash ? 0 : memberRightConfig.FreeTime;
            if (memberRightConfig.RightType == 0)
            {
                m.RightsName = $"消费满{(memberRightConfig.ConsumAmount / 100.0).ToString("0.##")}元，享受{(m.Amount / (double)100.0).ToString("0.##")}元停车优惠";
            }
            else if ((int)memberRightConfig.RightType == 1)
            {
                m.RightsName = $"消费满{(memberRightConfig.ConsumAmount / 100.0).ToString("0.##")}元，享受{Revert(m.Minutes)}停车优惠";
            }
            result.Data.RightsList.Add(m);

            return result;
        }

        /// <summary>
        /// 核销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            ParkFeeOrder order = null;
            try
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null || order.ID == 0)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                string rightID = request.RightID;
                double amount = request.Amount;
                int minutes = request.Minutes;
                if (string.IsNullOrEmpty(rightID))
                {
                    var rightModel = GetRightsInfo(request.OrderRecord, order);
                    rightID = rightModel.RightsID;
                    amount = rightModel.Amount;
                    minutes = rightModel.Minutes;
                }
                if (!string.IsNullOrWhiteSpace(rightID) && (amount > 0 || minutes > 0))
                {
                    var rightsSet = await dzCommonRightsSetRepo.GetAsync(x => x.MallID == request.MallID);
                    if (rightsSet == null || rightsSet.IGCMemberSet == null || rightsSet.IGCMemberSet.CardSetList?.Count == 0)
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = CodeEnum.Fail.GetDesc() + ":定制权益配置为空";
                        return result;
                    }
                    DZMemberRightUseInfo memberRights = await dzMemberRightsUseInfoRepo.GetAsync(x => x.ID == rightID && x.UID == order.UID);
                    if (memberRights == null)
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = CodeEnum.Fail.GetDesc() + ":权益记录为空";
                        return result;
                    }
                    if (memberRights != null && memberRights.Status == Park.Enum.Status.Freezed)
                    {
                        result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                        result.Message = "该权益已被使用";//Code.CodeEnum.RightHasUsed.GetDesc();
                        return result;
                    }
                    var ibcmConfigSet = rightsSet.IGCMemberSet.CardSetList.FirstOrDefault(x => x.CardID == memberRights.Right.CardTypeID);
                    if (ibcmConfigSet.RightType == Enum.MallAllowanceType.Cash && ibcmConfigSet.FreeAmount != amount
                        || ibcmConfigSet.RightType == Enum.MallAllowanceType.Time && memberRights.Right.MemberTime != minutes)
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = CodeEnum.Fail.GetDesc() + ":优惠信息有变更";
                        return result;
                    }

                    await dzMemberRightsUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == memberRights.ID, x => x
                        .Set(u => u.Status, Park.Enum.Status.Freezed)
                        .Set(u => u.UpdateTime, DateTime.Now));

                    result.Data = new DeductRightsModel();
                    result.Data.RightsID = rightID;
                }
                else
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = $"订单优惠项{request.OrderRecord}为空";
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 回滚
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            ParkFeeOrder order = null;
            try
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId);
                if (order == null || order.ID == 0)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                var rightModel = GetRightsInfo(request.OrderRecord, order);
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && (rightModel.Amount > 0 || rightModel.Minutes > 0))
                {
                    await dzMemberRightsUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == rightModel.RightsID, x => x
                        .Set(u => u.Status, Park.Enum.Status.Normal)
                        .Set(u => u.UpdateTime, DateTime.Now));
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }

    }
}
