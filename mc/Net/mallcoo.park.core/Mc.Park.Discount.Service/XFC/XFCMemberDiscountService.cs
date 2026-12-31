using Mc.Mall.Code;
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
    /// 雄峰城,会员权益定制
    /// 分周期
    /// </summary>
    [ParameterCheck(false)]
    public class XFCMemberDiscountService : XFCServiceBase, IDiscountService
    {
        public XFCMemberDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        private string type = "XFCMember";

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

            #region 基础判断

            if ((string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile)) || request.CardTypeID == 0)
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

            var right = await GetRightSet(request.MallID, request.ParkID);
            if (right == null || right.MemberRights == null)
            {
                result.Code = CodeEnum.ConfigIsError.GetValue();
                result.Message = CodeEnum.ConfigIsError.GetDesc();
                return result;
            }

            var memberRight = await GetRightByUID(request.MallID, request.ParkID, request.UID);
            if (memberRight == null)
            {
                memberRight = new DZMemberRightUseInfo(request.MallID, request.UID, request.Mobile, request.RefID, request.CardNo);
                memberRight.ParkID = request.ParkID;
                memberRight.Right.MemberLevel = request.CardTitle;
                memberRight.Right.CardTypeID = request.CardTypeID;
                await InsertModel(memberRight);
            }
            if (memberRight.Status != Park.Enum.Status.Normal)
            {
                result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                result.Message = "已使用";
                result.Data.IsShow = true;
                result.Data.Status = false;
                result.Data.RightsList.Add(new RightsModel());
                return result;
            }

            #region 会员优惠配置信息
            XFCMemberRight memberRightConfig = await GetCurrentRight(right, request.CardTypeID);
            if (memberRightConfig == null)
            {
                result.Code = Code.CodeEnum.AllowanceNotExsit.GetValue();
                result.Message = Code.CodeEnum.AllowanceNotExsit.GetDesc();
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
            {
                await FindAndUpdate(memberRight, memberRightConfig);
            }

            #endregion

            result.Data.IsIntellegent = right.IsIntellegent;
            result.Data.IntellegentType = 1;
            result.Data.ShowType = 0;
            result.Data.IsShow = true;//展示
            result.Data.Status = true;
            RightsModel r = new RightsModel();
            r.OrderRecord = request.OrderRecord;
            r.RightsID = memberRight.ID;
            r.RightsType = (int)memberRightConfig.RightType;
            r.Amount = (int)memberRightConfig.MemberAmount;
            r.Minutes = (int)memberRightConfig.MemberTime;
            if (r.RightsType == 0)
            {
                r.RightsName = $"{request.CardTitle}会员停车享受{(r.Amount / (double)100.0).ToString("0.##")}元优惠";
            }
            else if (r.RightsType == 1)
            {
                r.RightsName = $"{request.CardTitle}会员停车享受{Revert(r.Minutes)}优惠";
            }
            result.Data.RightsList.Add(r);
            
            #endregion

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
                    if ((string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile)) || request.CardTypeID == 0)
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


                    var rightsSet = await GetRightSet(request.MallID, request.ParkID);
                    if (rightsSet == null)
                    {
                        result.Code = Code.CodeEnum.NoConfigInfo.GetValue();
                        result.Message = Code.CodeEnum.NoConfigInfo.GetDesc();
                        return result;
                    }
                    var rightCurrent = await GetCurrentRight(rightsSet, request.CardTypeID);
                    if (rightCurrent == null)
                    {
                        result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                        result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                        return result;
                    }

                    //此处需要验证memberrightsid与uid相匹配
                    var memberRight = await GetNormalRightByID(request.MallID, request.ParkID,  rightID, request.UID);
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
                    if (rightCurrent.MemberAmount != memberRight.Right.MemberAmount || rightCurrent.MemberTime != memberRight.Right.MemberTime
                        || rightCurrent.MemberAmount != amount || rightCurrent.MemberTime != minutes)
                    {
                        result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
                        result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc();
                        return result;
                    }
                    await ChangeStatus(rightID);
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
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && (rightModel.Amount > 0 || rightModel.Minutes > 0))
                {
                    if (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile))
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }
                    var memberRight = await GetNormalRightByID(order.MallID, order.ParkID, rightModel.RightsID, order.UID);
                    if (memberRight == null)
                    {
                        result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                        result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                        return result;
                    }
                    await ChangeStatus(rightModel.RightsID, Enum.Status.Normal);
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
    }
}
