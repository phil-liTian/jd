using Mc.Mall.Code;
using Mc.MallCardHelper;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using MongoDB.Driver;

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 定制优惠规则，可设置会员每日使用次数，车牌每日使用次数
    /// 分车场配置，车场使用
    /// </summary>
    public class MemberRightsCustomParkDiscountService : BaseDiscountService, IDiscountService
    {
        CustomizedMemberRightSetRepo customizedMemberRightSetRepo = RepositoryContainer.Resolve<CustomizedMemberRightSetRepo>();
        DZMemberRightUseInfoRepo dzMemberRightUseInfoRepo = RepositoryContainer.Resolve<DZMemberRightUseInfoRepo>();

        public MemberRightsCustomParkDiscountService(long mallID)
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
            result.Data.RuleName = string.IsNullOrWhiteSpace(request.DiscountName) ? "会员权益" : request.DiscountName;
            result.Data.ShowType = 2;
            result.Data.Status = true;

            #region 基础判断

            if (request.CardNo == Code.CodeEnum.Exception.GetDesc() || request.Mobile == Code.CodeEnum.Exception.GetDesc()
                 || request.RefID == Code.CodeEnum.Exception.GetDesc()
                 || request.CardTitle == Code.CodeEnum.Exception.GetDesc()
                )
            {
                result.Data.Status = false;
                result.Data.IsShow = true;
                RightsModel m = new RightsModel();
                m.OrderRecord = request.OrderRecord;
                m.RightsID = "";
                m.Amount = 0;
                m.Minutes = 0;
                m.RightsType = 0;
                result.Data.RightsList.Add(m);
                result.Data.ListTips = "系统异常暂无法为您提供优惠";
                return result;
            }
            if (request.Bonus == -2)
            {
                result.Data.IsShow = false;//不展示
                result.Data.Status = false;
                result.Data.ListTips = $"您的会员卡已冻结";
                return result;
            }

            if (string.IsNullOrEmpty(request.ExtendFields))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc() + "|ExtendFields";
                return result;
            }
            var extend = JObject.Parse(request.ExtendFields);
            if (string.IsNullOrEmpty((string)extend["PlateNo"]) && string.IsNullOrEmpty((string)extend["Barcode"]))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc() + "|ExtendFields|PlateNo";
                return result;
            }

            string plateNo = string.Empty;
            if (!string.IsNullOrWhiteSpace((string)extend["PlateNo"]))
            {
                plateNo = ((string)extend["PlateNo"]).ToUpper();
            }
            else
            {
                plateNo = ((string)extend["Barcode"]).ToUpper();
            }

            if (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            // 基础信息
            var park = await parkRepo.GetAsync(x => x.MallID == request.MallID && x.Status == Park.Enum.Status.Normal && x.ID == request.ParkID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }
            var memberRightSet = await customizedMemberRightSetRepo.GetAsync(x => x.MallID == request.MallID && x.ParkID == request.ParkID);
            if (memberRightSet == null)
            {
                result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                return result;
            }
            var memberRightConfig = memberRightSet.MemberRights.Find(x => x.CardTypeID == request.CardTypeID);
            if (memberRightConfig == null)
            {
                memberRightConfig = memberRightSet.MemberRights.Find(x => x.MemberLevel == request.CardTitle);
            }
            if (memberRightConfig == null)
            {
                result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
                result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc();
                return result;
            }
            if ((memberRightConfig.RightType == Enum.MallAllowanceType.Cash && memberRightConfig.MemberAmount == 0)
                || (memberRightConfig.RightType == Enum.MallAllowanceType.Time && memberRightConfig.MemberTime == 0))
            {
                result.Code = Code.CodeEnum.RightNotExsit.GetValue();
                result.Message = Code.CodeEnum.RightNotExsit.GetDesc();
                return result;
            }

            #endregion

            // 查看优惠信息，进行更新
            memberRightConfig.MemberAmount = memberRightConfig.RightType == Enum.MallAllowanceType.Time ? 0 : memberRightConfig.MemberAmount;
            memberRightConfig.MemberTime = memberRightConfig.RightType == Enum.MallAllowanceType.Cash ? 0 : memberRightConfig.MemberTime;

            var memberRight = await dzMemberRightUseInfoRepo.GetModelPark(request.MallID, request.ParkID, DateTime.Now.Date, DateTime.Now.AddDays(1).Date, request.UID, request.CardNo, request.Mobile);
            if (memberRight != null)
            {
                if (memberRightSet.IsLimitMember)
                {
                    long UserCount = await dzMemberRightUseInfoRepo.GetCountPark(request.MallID, request.ParkID, DateTime.Now.Date, DateTime.Now.AddDays(1).Date, request.UID, "", Park.Enum.Status.Freezed);
                    if (UserCount >= memberRightSet.LimitMemberCount)
                    {
                        result.Code = Code.CodeEnum.NotEnoughUse.GetValue();
                        result.Message = Code.CodeEnum.NotEnoughUse.GetDesc() + $"|LimitMemberCount({UserCount},{memberRightSet.LimitMemberCount})";
                        return result;
                    }
                }

                if (memberRightSet.IsLimitPlate)
                {
                    // 检查出入车牌是否受限
                    long plateCount = await dzMemberRightUseInfoRepo.GetCountPark(request.MallID, request.ParkID, DateTime.Now.Date, DateTime.Now.AddDays(1).Date, 0, plateNo, Park.Enum.Status.Freezed);
                    if (plateCount >= memberRightSet.LimitPlateCount)
                    {
                        result.Code = Code.CodeEnum.NotEnoughUse.GetValue();
                        result.Message = Code.CodeEnum.NotEnoughUse.GetDesc() + $"|LimitPlateCount({plateCount},{memberRightSet.LimitPlateCount})";
                        return result;
                    }
                }

                if (plateNo == memberRight.PlateNo.ToUpper() || !memberRightSet.IsLimitPlate)
                {
                    if (memberRight.Right.GetHashCode() != memberRightConfig.GetHashCode())
                    {
                        await dzMemberRightUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == memberRight.ID, x => x.Set(u => u.Right, memberRightConfig)
                       .Set(u => u.UpdateTime, DateTime.Now).Set(u => u.PlateNo, plateNo));
                    }
                    else if(!memberRightSet.IsLimitPlate)
                    {
                        await dzMemberRightUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == memberRight.ID, x => x.Set(u => u.PlateNo, plateNo));
                    }
                }
                else
                {
                    // 更新车牌
                    if (memberRight.Right.GetHashCode() != memberRightConfig.GetHashCode())
                    {
                        await dzMemberRightUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == memberRight.ID, x => x.Set(u => u.Right, memberRightConfig)
                       .Set(u => u.UpdateTime, DateTime.Now).Set(u => u.PlateNo, plateNo));
                    }
                    else
                    {
                        await dzMemberRightUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == memberRight.ID, x => x.Set(u => u.PlateNo, plateNo));
                    }
                }

                memberRight.Right = memberRightConfig;

                #region 返回值处理

                result.Data.IsIntellegent = memberRightSet.IsIntellegent;
                result.Data.IntellegentType = 1;
                result.Data.ShowType = 0;
                result.Data.IsShow = true;//展示
                result.Data.Status = true;

                RightsModel m = new RightsModel();
                m.OrderRecord = request.OrderRecord;
                m.RightsID = memberRight.ID;
                m.RightsType = (int)memberRight.Right.RightType;
                m.Amount = (int)memberRight.Right.MemberAmount;
                m.Minutes = (int)memberRight.Right.MemberTime;
                if (m.RightsType == 0)
                {
                    m.RightsName = $"{request.CardTitle}会员停车享受{(m.Amount / (double)100.0).ToString("0.##")}元优惠";
                }
                else if (m.RightsType == 1)
                {
                    m.RightsName = $"{request.CardTitle}会员停车享受{Revert(m.Minutes)}优惠";
                }
                result.Data.RightsList.Add(m);

                #endregion

                return result;
            }
            else
            {
                if (memberRightSet.IsLimitMember)
                {
                    long UserCount = await dzMemberRightUseInfoRepo.GetCountPark(request.MallID, request.ParkID, DateTime.Now.Date, DateTime.Now.AddDays(1).Date, request.UID, "", Park.Enum.Status.Freezed);
                    if (UserCount >= memberRightSet.LimitMemberCount)
                    {
                        result.Code = Code.CodeEnum.NotEnoughUse.GetValue();
                        result.Message = Code.CodeEnum.NotEnoughUse.GetDesc() + $"|LimitMemberCount({UserCount},{memberRightSet.LimitMemberCount})";
                        return result;
                    }
                }

                if (memberRightSet.IsLimitPlate)
                {
                    // 检查出入车牌是否受限
                    long plateCount = await dzMemberRightUseInfoRepo.GetCount(request.MallID, DateTime.Now.Date, DateTime.Now.AddDays(1).Date, 0, plateNo, Park.Enum.Status.Freezed);
                    if (plateCount >= memberRightSet.LimitPlateCount)
                    {
                        result.Code = Code.CodeEnum.NotEnoughUse.GetValue();
                        result.Message = Code.CodeEnum.NotEnoughUse.GetDesc() + $"|LimitPlateCount({plateCount},{memberRightSet.LimitPlateCount})";
                        return result;
                    }
                }

                // 生成记录
                
                memberRight = new Entity.DZMemberRightUseInfo(request.MallID, request.UID, request.Mobile, request.RefID, request.CardNo);
                memberRight.ParkID = request.ParkID;
                memberRight.PlateNo = plateNo;
                memberRight.Right = memberRightConfig;
                memberRight.Right.MemberLevel = request.CardTitle;
                memberRight.Right.CardTypeID = request.CardTypeID;
                await dzMemberRightUseInfoRepo.InsertAsync(memberRight, MongoDB.Driver.WriteConcern.Acknowledged);

                #region 返回值处理

                result.Data.IsIntellegent = memberRightSet.IsIntellegent;
                result.Data.IntellegentType = 1;
                result.Data.ShowType = 0;
                result.Data.IsShow = true;//展示
                result.Data.Status = true;

                RightsModel m = new RightsModel();
                m.OrderRecord = request.OrderRecord;
                m.RightsID = memberRight.ID;
                m.RightsType = (int)memberRight.Right.RightType;
                m.Amount = (int)memberRight.Right.MemberAmount;
                m.Minutes = (int)memberRight.Right.MemberTime;
                if (m.RightsType == 0)
                {
                    m.RightsName = $"{request.CardTitle}会员停车享受{(m.Amount / (double)100.0).ToString("0.##")}元优惠";
                }
                else if (m.RightsType == 1)
                {
                    m.RightsName = $"{request.CardTitle}会员停车享受{Revert(m.Minutes)}优惠";
                }
                result.Data.RightsList.Add(m);

                #endregion

                return result;
                
            }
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
                    if (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile))
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }

                    //此处需要验证memberrightsid与uid相匹配
                    var memberRight = await dzMemberRightUseInfoRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID && x.ID == rightID, readPreference: ReadPreference.PrimaryPreferred);
                    if (memberRight == null)
                    {
                        result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                        result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                        return result;
                    }
                    if (memberRight.CreateTime < DateTime.Now.Date || memberRight.CreateTime >= DateTime.Now.AddDays(1).Date)
                    {
                        result.Code = Code.CodeEnum.RightHasExpired.GetValue();
                        result.Message = Code.CodeEnum.RightHasExpired.GetDesc();
                        return result;
                    }
                    if ((memberRight.Status != Park.Enum.Status.Normal))
                    {
                        result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                        result.Message = Code.CodeEnum.RightHasUsed.GetDesc();
                        return result;
                    }
                    if ((memberRight.Right.RightType == Enum.MallAllowanceType.Cash && memberRight.Right.MemberAmount != amount)
                        || (memberRight.Right.RightType == Enum.MallAllowanceType.Time && memberRight.Right.MemberTime != minutes))
                    {
                        result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                        result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                        return result;
                    }

                    var memberRightSet = await customizedMemberRightSetRepo.GetAsync(x => x.MallID == request.MallID && x.ParkID == request.ParkID);
                    if (memberRightSet == null)
                    {
                        result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                        result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                        return result;
                    }

                    // 核销检查数量
                    if (memberRightSet.IsLimitMember)
                    {
                        long UserCount = await dzMemberRightUseInfoRepo.GetCountPark(request.MallID, request.ParkID, DateTime.Now.Date, DateTime.Now.AddDays(1).Date, request.UID, "", Park.Enum.Status.Freezed);
                        if (UserCount >= memberRightSet.LimitMemberCount)
                        {
                            result.Code = Code.CodeEnum.NotEnoughUse.GetValue();
                            result.Message = Code.CodeEnum.NotEnoughUse.GetDesc() + $"|LimitMemberCount({UserCount},{memberRightSet.LimitMemberCount})";
                            return result;
                        }
                    }

                    if (memberRightSet.IsLimitPlate)
                    {
                        if (order == null)
                        {
                            order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                        }
                        // 检查出入车牌是否受限
                        long plateCount = await dzMemberRightUseInfoRepo.GetCountPark(request.MallID, request.ParkID, DateTime.Now.Date, DateTime.Now.AddDays(1).Date, 0, (!string.IsNullOrWhiteSpace(order.PlateNo) ? order.PlateNo : order.Barcode), Park.Enum.Status.Freezed);
                        if (plateCount >= memberRightSet.LimitPlateCount)
                        {
                            result.Code = Code.CodeEnum.NotEnoughUse.GetValue();
                            result.Message = Code.CodeEnum.NotEnoughUse.GetDesc() + $"|LimitPlateCount({plateCount},{memberRightSet.LimitPlateCount})";
                            return result;
                        }
                    }

                    await dzMemberRightUseInfoRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == rightID, updateExp: u => u.Set(x => x.Status, Park.Enum.Status.Freezed).Set(x => x.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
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
        /// 回滚权益优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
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
                    if (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile))
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }

                    var memberRight = await dzMemberRightUseInfoRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID && x.ID == rightModel.RightsID, readPreference: ReadPreference.PrimaryPreferred);
                    if (memberRight == null)
                    {
                        result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                        result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                        return result;
                    }

                    await dzMemberRightUseInfoRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == rightModel.RightsID, updateExp: u => u.Set(x => x.Status, Park.Enum.Status.Normal).Set(x => x.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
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

    }
}
