using Mc.Mall.Code;
using Mc.MemberPro.Code.Common;
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
using Mc.Park.Discount.Service;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.DiscountService.WebApi.StandardService
{
    [ParameterCheck]
    public class PaidMemberFactory : BasicParkService, IFactoryService
    {

        /// <summary>
        /// 获取付费会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetPaidMember(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            string name = request.DiscountName;
            string paidMemberMallConfigName = request.DiscountName;
            result.Data.RuleName = request.DiscountName;
            result.Data.ShowType = 0;
            result.Data.Checked = true; // 暂时保留，兼容1.0优惠

            #region 检查

            var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
            if (park == null || park.PaidMemberRight == null)//车场及付费会员存在检查
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }
            //会员检查
            if (request.UID == 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            //付费会员优惠项限制
            if ((park.PaidMemberRight.RightType == Enum.MallAllowanceType.Cash && park.PaidMemberRight.MemberAmount == 0)
                    || (park.PaidMemberRight.RightType == Enum.MallAllowanceType.Time && park.PaidMemberRight.MemberTime == 0))
            {
                result.Code = Code.CodeEnum.RightNotExsit.GetValue();
                result.Message = Code.CodeEnum.RightNotExsit.GetDesc();
                return result;
            }

            #endregion

            int deductionType = (park.PaidMemberRight.RightType == MallAllowanceType.Cash ? 0 : 1);
            park.PaidMemberNumber = 1;//暂时固定限定每日只可用一次
            //修改C端规则显示(2019-8-29后台配置去除park.PaidMemberTitle)
            //result.Data.RuleName = (!string.IsNullOrWhiteSpace(park.PaidMemberTitle) ? park.PaidMemberTitle : name);
            if (request.UID > 0)
            { 
                try
                {
                    var paidMemberInfo = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUIDAsync(new GetInfoByUIDRequest()
                    {
                        MallID = request.MallID,
                        UserID = request.UID
                    });
                    if(paidMemberInfo.Code == 1 && paidMemberInfo.Data  != null && paidMemberInfo.Data.MemberPlusStatus == MemberPlusStatusC.Take_Effect)
                    {

                        var paidMemberMallConfig = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallIDAsync(new GetConfigByMallIDRequest()
                        {
                            MallID = request.MallID
                        });
                        if(paidMemberMallConfig.Code == 1 && paidMemberMallConfig.Data != null)
                        {
                            name = paidMemberMallConfig.Data.Name + "权益";
                            paidMemberMallConfigName = paidMemberMallConfig.Data.Name;
                        }
                        result.Data.RuleName = name;
                        result.Data.IsShow = true;//展示
                        if (park.PaidMemberLimitType ==  0 || (park.PaidMemberLimitType == 1 && (await parkPaidMemberRepo.GetUseNumber(request.MallID, request.UID, DateTime.Now) < park.PaidMemberNumber)))
                        {
                            #region 
                            park.PaidMemberRight.MemberAmount = park.PaidMemberRight.RightType == MallAllowanceType.Cash ? park.PaidMemberRight.MemberAmount : 0;
                            park.PaidMemberRight.MemberTime = park.PaidMemberRight.RightType == MallAllowanceType.Time ? park.PaidMemberRight.MemberTime : 0;
                            
                            var parkPaidMember = await parkPaidMemberRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID && (x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date));
                            if(parkPaidMember == null)
                            {
                                parkPaidMember = new Entity.ParkPaidMember(request.MallID, request.UID, request.Mobile, request.RefID, request.CardNo);
                                parkPaidMember.Right = new MemberRight()
                                {
                                    RightType = park.PaidMemberRight.RightType,
                                    MemberAmount = park.PaidMemberRight.MemberAmount,
                                    MemberTime = park.PaidMemberRight.MemberTime,
                                    MemberLevel = park.PaidMemberRight.MemberLevel,
                                    CardTypeID = park.PaidMemberRight.CardTypeID
                                };
                                await parkPaidMemberRepo.InsertAsync(parkPaidMember, MongoDB.Driver.WriteConcern.Acknowledged);
                            }
                            else if (parkPaidMember.Right.GetHashCode() != park.PaidMemberRight.GetHashCode())
                            {
                                var Right = new MemberRight()
                                {
                                    RightType = park.PaidMemberRight.RightType,
                                    MemberAmount = park.PaidMemberRight.MemberAmount,
                                    MemberTime = park.PaidMemberRight.MemberTime,
                                    MemberLevel = park.PaidMemberRight.MemberLevel,
                                    CardTypeID = park.PaidMemberRight.CardTypeID
                                };
                                await parkPaidMemberRepo.FindOneAndUpdateAsync(x => x.ID == parkPaidMember.ID, x => x.Set(u => u.Right, Right)
                               .Set(u => u.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                            }

                            if (parkPaidMember.Status != Park.Enum.Status.Normal)
                            {
                                result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                                result.Message = Code.CodeEnum.RightHasUsed.GetDesc();
                                result.Data.IsShow = true;
                                result.Data.Status = false;
                                result.Data.RightsList.Add(new RightsModel());
                                return result;
                            }

                            #endregion
                            RightsModel m = new RightsModel();
                            m.OrderRecord = request.OrderRecord;
                            m.RightsID = parkPaidMember.ID;
                            m.Amount = deductionType == 0 ? (int)park.PaidMemberRight.MemberAmount : 0;
                            m.Minutes = deductionType == 1 ? (int)park.PaidMemberRight.MemberTime : 0;
                            m.RightsType = deductionType;
                            if (m.RightsType == 0)
                            {
                                m.RightsName = $"{paidMemberMallConfigName}停车享受{(m.Amount / (double)100.0).ToString("0.##")}元优惠";
                            }
                            else if (m.RightsType == 1)
                            {
                                m.RightsName = $"{paidMemberMallConfigName}停车享受{Revert(m.Minutes)}优惠";
                            }
                            result.Data.RightsList.Add(m);
                            result.Data.IsIntellegent = park.PaidMemberIsIntellegent;
                            result.Data.IntellegentType = 1;
                        }
                        else
                        {
                            result.Data.Status = false;
                        }
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    result.Data.Status = false;
                    result.Data.IsShow = true;
                    RightsModel m = new RightsModel();
                    m.OrderRecord = request.OrderRecord;
                    m.RightsID = "";
                    m.Amount = deductionType == 0 ? (int)park.PaidMemberRight.MemberAmount : 0;
                    m.Minutes = deductionType == 1 ? (int)park.PaidMemberRight.MemberTime : 0;
                    m.RightsType = deductionType;
                    result.Data.RightsList.Add(m);
                    result.Data.ListTips = "系统异常暂无法为您提供优惠";
                    return result;
                }
                result.Data.Status = false;
            }
            return result;
        }

        public async Task<DeductStandardRightsResponse> DeductPaidMember(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            ParkFeeOrderLog log = new ParkFeeOrderLog();
            ParkFeeOrder order = null;
            try
            {
                string rightID = request.RightID;
                double amount = request.Amount;
                int minutes = request.Minutes;
                if (string.IsNullOrEmpty(rightID))
                {
                    order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                    if (order == null || order.ID == 0)
                    {
                        result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                        result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                        return result;
                    }
                    var rightModel = GetRightsInfo(request.OrderRecord, order);
                    rightID = rightModel.RightsID;
                    amount = rightModel.Amount;
                    minutes = rightModel.Minutes;
                }
                if (!string.IsNullOrWhiteSpace(rightID) && (amount > 0 || minutes > 0))
                {
                    var paidMemberInfo = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUIDAsync(new GetInfoByUIDRequest()
                    {
                        MallID = request.MallID,
                        UserID = request.UID
                    });
                    if (paidMemberInfo.Code == 1 && paidMemberInfo.Data != null && paidMemberInfo.Data.MemberPlusStatus == MemberPlusStatusC.Take_Effect)
                    {
                        var parkPaidMember = await parkPaidMemberRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID && x.ID == rightID, readPreference: ReadPreference.PrimaryPreferred);
                        if (parkPaidMember == null)
                        {
                            result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                            result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                            return result;
                        }
                        if (parkPaidMember.CreateTime < DateTime.Now.Date || parkPaidMember.CreateTime >= DateTime.Now.AddDays(1).Date)
                        {
                            result.Code = Code.CodeEnum.RightHasExpired.GetValue();
                            result.Message = Code.CodeEnum.RightHasExpired.GetDesc();
                            return result;
                        }
                        if ((parkPaidMember.Status != Park.Enum.Status.Normal))
                        {
                            result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                            result.Message = Code.CodeEnum.RightHasUsed.GetDesc();
                            return result;
                        }
                        if ((request.Amount != parkPaidMember.Right.MemberAmount && parkPaidMember.Right.RightType == MallAllowanceType.Cash) || request.Minutes != parkPaidMember.Right.MemberTime && parkPaidMember.Right.RightType == MallAllowanceType.Time)
                        {
                            result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                            result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                            return result;
                        }
                        if (parkPaidMember.Right.RightType == MallAllowanceType.Cash)
                        {
                            await parkPaidMemberRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == rightID, updateExp: u => u.Set(x => x.Status, Park.Enum.Status.Freezed)
                         .Set(x => x.Right.MemberAmount, request.Amount)
                         .Set(x => x.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                        }
                        else if (parkPaidMember.Right.RightType == MallAllowanceType.Time)
                        {
                            await parkPaidMemberRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == rightID, updateExp: u => u.Set(x => x.Status, Park.Enum.Status.Freezed)
                         .Set(x => x.Right.MemberTime, request.Minutes)
                         .Set(x => x.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                        }
                        return result;
                    }
                    else
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = $"付费会员无效";
                        return result;
                    }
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
            finally
            {
                
            }
            return result;
        }

        public async Task<RollbackStandardRightsResponse> RollbackPaidMember(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            ParkFeeOrderLog log = new ParkFeeOrderLog();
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
                    if (request.UID == 0)
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }

                    var parkPaidMember = await parkPaidMemberRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID && x.ID == rightModel.RightsID, readPreference: ReadPreference.PrimaryPreferred);
                    if (parkPaidMember == null)
                    {
                        result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                        result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                        return result;
                    }

                    await parkPaidMemberRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == rightModel.RightsID, updateExp: u => u.Set(x => x.Status, Park.Enum.Status.Normal)
                    .Set(x => x.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            finally
            {
                
            }
            return result;
        }

        public async Task EditPaidMember(string id)
        {
            var parkPaidMember = await parkPaidMemberRepo.GetAsync(x => x.ID == id, readPreference: ReadPreference.PrimaryPreferred);
            if (parkPaidMember != null)
            {
                await parkPaidMemberRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == id, 
                    updateExp: u => u.Set(x => x.Right.MemberAmount, 1200)
                        .Set(x => x.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
            }
        }

        public PaidMemberFactory() { }

        public PaidMemberFactory(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        public Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            return GetPaidMember(request);
        }

        public Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            return DeductPaidMember(request);
        }

        public Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            return RollbackPaidMember(request);
        }
    }
}
