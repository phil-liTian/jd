using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service.Open.ContractModel;
using Mc.Park.Service;
using Mc.Park.Service.Repository;
using Mc.Park.ThirdParty;
using Mc.Park.ThirdService.ContractModel;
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
    /// 会员权益  -  重庆IFS定制会员权益，仅用于无感停车，并同时支持时长优惠，时长通过线下车场接口来换算优惠金额
    /// 查询接口要做等待时间限制，1.5s超时，如果超时后，则不是使用该用户的会员权益。
    /// 该权益的使用要与标准的会员权益（老）是同一套核销记录，避免一个用户可以重复使用
    /// </summary>
    [ParameterCheck]
    public class CQIFSMemberDiscountService : BaseDiscountService, IDiscountService
    {
        public CQIFSMemberDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        private string type = "CQIFSMember";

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

            if (!request.isNoSec)
            {
                result.Data.IsShow = false;//不展示
                result.Data.Status = false;
                result.Data.ListTips = $"该优惠规则仅支持无感渠道";
                return result;
            }

            var park = await parkRepo.GetAsync(x => x.MallID == request.MallID && x.Status == Park.Enum.Status.Normal && x.ID == request.ParkID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }

            var rightLog = await memberRightsLogRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID
                        && (x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date));

            if (rightLog == null)
            {
                if (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile))
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = CodeEnum.ParamsError.GetDesc();
                    return result;
                }

                var memberRight = !string.IsNullOrWhiteSpace(request.CardNo)
                    ? await parkMemberRightsRepo.GetAsync(x => x.MallID == request.MallID && x.CardNo == request.CardNo && (x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date) && x.UID == request.UID)
                    : await parkMemberRightsRepo.GetAsync(x => x.MallID == request.MallID && x.Mobile == request.Mobile && (x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date) && x.UID == request.UID);
                if (memberRight == null)
                {
                    //与之前的区别在于，这里不再重复取会员数据,同时不判断卡等级
                    memberRight = new Entity.ParkMemberRight(request.MallID, request.UID, request.Mobile, request.RefID, request.CardNo);
                    memberRight.Right.MemberLevel = request.CardTitle;
                    memberRight.Right.CardTypeID = request.CardTypeID;
                    await parkMemberRightsRepo.InsertAsync(memberRight, MongoDB.Driver.WriteConcern.Acknowledged);
                }
                if (memberRight.Status != Park.Enum.Status.Normal)
                {
                    result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                    result.Message = Code.CodeEnum.RightHasUsed.GetDesc();
                    result.Data.IsShow = true;
                    result.Data.Status = false;
                    result.Data.RightsList.Add(new RightsModel());
                    return result;
                }
               
                string PlateNo = string.Empty;
                string barCode = string.Empty;
                if (!string.IsNullOrEmpty(request.ExtendFields))
                {
                    var extend = Newtonsoft.Json.Linq.JObject.Parse(request.ExtendFields);
                    try
                    {
                        PlateNo = (string)extend["PlateNo"];
                    }
                    catch (Exception ex) { }
                    try
                    {
                        barCode = (string)extend["Barcode"];
                    }
                    catch (Exception ex) { }
                }

                if (park.IsMemberRightsBindNeed)
                {
                    if (string.IsNullOrWhiteSpace(PlateNo) || !(await CanUseBindCar(park.IsMemberRightsBindNeed, request.MallID, request.UID, PlateNo)))
                    {
                        // 需要展示提示
                        result.Code = Code.CodeEnum.NotEnoughUse.GetValue();
                        result.Data.ListTips = !string.IsNullOrWhiteSpace(park.MemberRightsBindNeedDesc) ? park.MemberRightsBindNeedDesc : "绑定车牌才能享受优惠";
                        result.Data.IsShow = true;
                        result.Data.Status = false;
                        result.Data.RightsList.Add(new RightsModel());
                        return result;
                    }
                }

                var memberRightConfig = park.MemberRights.Find(x => x.CardTypeID == request.CardTypeID);
                if (memberRightConfig == null)
                {
                    memberRightConfig = park.MemberRights.Find(x => x.MemberLevel == request.CardTitle);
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
                memberRightConfig.MemberAmount = memberRightConfig.RightType == Enum.MallAllowanceType.Time ? 0 : memberRightConfig.MemberAmount;
                memberRightConfig.MemberTime = memberRightConfig.RightType == Enum.MallAllowanceType.Cash ? 0 : memberRightConfig.MemberTime;

                if (memberRight.Right.GetHashCode() != memberRightConfig.GetHashCode())
                    await parkMemberRightsRepo.FindOneAndUpdateAsync(x => x.ID == memberRight.ID, x => x.Set(u => u.Right, memberRightConfig).Set(u => u.UpdateTime, DateTime.Now));
                
                // 时长进行转化
                if (memberRightConfig.MemberTime > 0)
                {
                    if (string.IsNullOrWhiteSpace(PlateNo) && string.IsNullOrWhiteSpace(barCode))
                    {
                        result.Code = Code.CodeEnum.RightNotExsit.GetValue();
                        result.Message = "车牌信息有误";
                        return result;
                    }
                    var res = await GetAmount(park, PlateNo, barCode, (int)memberRightConfig.MemberTime);
                    if (res == null || (res != null && !res.Item1))
                    {
                        result.Code = Code.CodeEnum.RightNotExsit.GetValue();
                        result.Message = "线下车场接口查询信息有误";
                        return result;
                    }
                    // 重置优惠类型和金额
                    memberRightConfig.RightType = Enum.MallAllowanceType.Cash;
                    memberRightConfig.MemberAmount = res.Item2;
                    memberRightConfig.MemberTime = 0;
                }

                memberRight.Right = memberRightConfig;

                result.Data.IsIntellegent = park.MemberRightsIsIntellegent;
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

            }
            else
            {
                result.Data.RightsList.Add(new RightsModel());
                result.Data.IsShow = true;//展示
                result.Data.Status = false;//不可用
            }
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
            ParkFeeOrderLog log = new ParkFeeOrderLog();
            ParkFeeOrder order = null;
            try
            {
                if (!request.isNoSec)
                {
                    result.Code = Code.CodeEnum.PermissionDenied.GetValue();
                    result.Message = "该优惠规则仅支持无感渠道";
                    return result;
                }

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
                    if (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile))
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }
                    var park = await parkRepo.GetAsync(x => x.MallID == request.MallID && x.Status == Park.Enum.Status.Normal && x.ID == request.ParkID);
                    if (park == null)
                    {
                        result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                        result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                        return result;
                    }
                    if (park.IsMemberRightsBindNeed)
                    {
                        if (string.IsNullOrWhiteSpace(order.PlateNo) || !(await CanUseBindCar(park.IsMemberRightsBindNeed, request.MallID, request.UID, order.PlateNo)))
                        {
                            result.Code = Code.CodeEnum.NotEnoughUse.GetValue();
                            result.Message = "该车牌未绑定当前会员";
                            return result;
                        }
                    }

                    //此处需要验证memberrightsid与uid相匹配
                    var memberRight = await parkMemberRightsRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID && x.ID == rightID, readPreference: ReadPreference.PrimaryPreferred);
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
                    // 金额检查，时长检查需要查线下
                    if ((memberRight.Right.RightType == Enum.MallAllowanceType.Cash && memberRight.Right.MemberAmount != amount))
                    {
                        result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                        result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                        return result;
                    }
                    else if (memberRight.Right.RightType == Enum.MallAllowanceType.Time)
                    {
                        // 用时长换金额
                        var res = await GetAmount(park, order.PlateNo, order.Barcode, (int)memberRight.Right.MemberTime);
                        if (res == null || (res != null && !res.Item1))
                        {
                            result.Code = Code.CodeEnum.RightNotExsit.GetValue();
                            result.Message = "线下车场接口查询信息有误";
                            return result;
                        }
                        // 验证金额
                        if (amount != res.Item2)
                        {
                            result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                            result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                            return result;
                        }
                    }
                    await parkMemberRightsRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == rightID, updateExp: u => u.Set(x => x.Status, Park.Enum.Status.Freezed).Set(x => x.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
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
                //await WriteLog(result, order);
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
                //if (!string.IsNullOrWhiteSpace(order.MemberRightsID) && (order.MemberRightAmountOffset > 0 || order.MemberRightTimeOffset > 0))
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && (rightModel.Amount > 0 || rightModel.Minutes > 0))
                {
                    if (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile))
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }

                    var memberRight = await parkMemberRightsRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID && x.ID == rightModel.RightsID, readPreference: ReadPreference.PrimaryPreferred);
                    if (memberRight == null)
                    {
                        result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                        result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                        return result;
                    }

                    await parkMemberRightsRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == rightModel.RightsID, updateExp: u => u.Set(x => x.Status, Park.Enum.Status.Normal).Set(x => x.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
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

        protected static ParkThirdService parkThirdService = new ParkThirdService();

        private async Task<Tuple<bool, double>> GetAmount(Entity.Park park, string plateNo, string barCode, int munite)
        {
            double amount = 0;
            bool canUse = false;
            //
            GetParkFeeOpenResponse result = new GetParkFeeOpenResponse();

            GetPaymentRequest request = new GetPaymentRequest();
            request.MallID = park.MallID;
            request.PID = park.ID;
            request.PlateNo = plateNo;
            request.Barcode = barCode;
            request.CardNo = "";
            request.MemberCardID = "";
            request.MemberCardNo = "";
            request.MemberMobile = "";
            request.FreeMinutes = munite;
            request.FreeAmount = 0;
            request.ParkCode = park.ParkCode;
            // 设置超时时间
            request.Timeout = 1500;
            ThirdParty.ResponseModel<ParkingFeeInfo> parkFee = await parkThirdService.GetParkingPaymentInfo(request);
            if (parkFee.Code == 1)
            {
                amount = parkFee.Data.FreeAmount;
                canUse = true; ;
            }
            return new Tuple<bool, double>(canUse, amount);
        }
    }
}
