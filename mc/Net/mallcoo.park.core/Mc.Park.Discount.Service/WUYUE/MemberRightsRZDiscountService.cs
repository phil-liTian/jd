using Mc.Mall.Code;
using Mc.MallCardHelper;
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
    public class MemberRightsRZDiscountService : BaseDiscountService, IDiscountService
    {
        DZMemberRightSetRepo dzMemberRightSetRepo = RepositoryContainer.Resolve<DZMemberRightSetRepo>();
        DZMemberRightUseInfoRepo dzMemberRightUseInfoRepo = RepositoryContainer.Resolve<DZMemberRightUseInfoRepo>();

        public MemberRightsRZDiscountService(long mallID)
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
            result.Data.RuleName = "会员权益";
            result.Data.ShowType = 2;
            result.Data.Status = true;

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
                    ? await dzMemberRightUseInfoRepo.GetAsync(x => x.MallID == request.MallID && x.CardNo == request.CardNo && (x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date) && x.UID == request.UID)
                    : await dzMemberRightUseInfoRepo.GetAsync(x => x.MallID == request.MallID && x.Mobile == request.Mobile && (x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date) && x.UID == request.UID);
                if (memberRight == null)
                {
                    //与之前的区别在于，这里不再重复取会员数据,同时不判断卡等级
                    memberRight = new Entity.DZMemberRightUseInfo(request.MallID, request.UID, request.Mobile, request.RefID, request.CardNo);
                    memberRight.Right.MemberLevel = request.CardTitle;
                    memberRight.Right.CardTypeID = request.CardTypeID;
                    await dzMemberRightUseInfoRepo.InsertAsync(memberRight, MongoDB.Driver.WriteConcern.Acknowledged);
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
                var park = await parkRepo.GetAsync(x => x.MallID == request.MallID && x.Status == Park.Enum.Status.Normal && x.ID == request.ParkID);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }
                var memberRightSet = await dzMemberRightSetRepo.GetAsync(x => x.MallID == request.MallID && x.ParkID == request.ParkID);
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
                memberRightConfig.MemberAmount = memberRightConfig.RightType == Enum.MallAllowanceType.Time ? 0 : memberRightConfig.MemberAmount;
                memberRightConfig.MemberTime = memberRightConfig.RightType == Enum.MallAllowanceType.Cash ? 0 : memberRightConfig.MemberTime;

                if (memberRight.Right.GetHashCode() != memberRightConfig.GetHashCode())
                    await dzMemberRightUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == memberRight.ID, x => x.Set(u => u.Right, memberRightConfig).Set(u => u.UpdateTime, DateTime.Now));
                memberRight.Right = memberRightConfig;

                result.Data.IsIntellegent = memberRightSet.IsIntellegent;
                result.Data.IntellegentType = 1;
                result.Data.ShowType = 0;
                result.Data.IsShow = true;//展示
                result.Data.Status = true;

                #region 检查是否实名认证

                var response = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "GetUnionMemberInfo",
                    Args = new List<string> { request.Mobile, "0" }
                })).ConfigureAwait(false);
                result.Data.Status = IsValidated(response);
                result.Data.ListTips = !result.Data.Status ? "尚未实名认证" : "";

                #endregion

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

                    #region 检查是否实名认证

                    var response = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                    {
                        MallID = request.MallID,
                        Method = "GetUnionMemberInfo",
                        Args = new List<string> { request.Mobile, "0" }
                    })).ConfigureAwait(false);
                    if (!IsValidated(response))
                    {
                        result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                        result.Message = "尚未进行实名认证，无法使用权益";
                        return result;
                    }
                    #endregion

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
                //await WriteLog(result, order);
            }
            return result;
        }


        private bool IsValidated(MVip.Contract.Model.ApiResult<string> response)
        {
            bool isFlag = false;
            try
            {
                if (response.Code == 1 && !string.IsNullOrWhiteSpace(response.Data))
                {
                    var dataObj = Newtonsoft.Json.JsonConvert.DeserializeObject<reulstModelWrap>(response.Data);
                    isFlag = dataObj.data != null && dataObj.data.validated.HasValue && dataObj.data.validated.Value == 1;
                }
            }
            catch
            {
            }
            return isFlag;
        }


        public class reulstModelWrap
        {
            public int code { get; set; }

            public reslutModel data { get; set; }
        }

        public class reslutModel
        {
            public int? validated { get; set; }
        }
    }
}
