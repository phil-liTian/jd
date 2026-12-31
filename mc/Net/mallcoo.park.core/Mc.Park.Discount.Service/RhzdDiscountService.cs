using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using MallCoo.Framework.MongoDB;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 仁恒置地 会员权益
    /// </summary>
    [ParameterCheck(false)]
    public class RhzdDiscountService : BaseDiscountService, IDiscountService
    {
        DZMemberRightSetRepo dzMemberRightSetRepo = RepositoryContainer.Resolve<DZMemberRightSetRepo>();
        DZMemberRightUseInfoRepo dzMemberRightUseInfoRepo = RepositoryContainer.Resolve<DZMemberRightUseInfoRepo>();

        public RhzdDiscountService(long mallID)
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
            result.Data.Checked = true;
            //string cardGrade = request.MallID == 10069 ? "钻石卡" : "铂金卡";
            string cardGrade = "铂金卡";

            if (request == null || request.UID <= 0 || (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile)))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            if (request.CardNo == Code.CodeEnum.Exception.GetDesc() || request.Mobile == Code.CodeEnum.Exception.GetDesc()
                 || request.RefID == Code.CodeEnum.Exception.GetDesc() || request.CardTitle == Code.CodeEnum.Exception.GetDesc())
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
            var joPars = JObject.Parse(request.ExtendFields);
            var plateNo = (string)joPars["PlateNo"];
            if(string.IsNullOrEmpty(plateNo) || (plateNo.Length != 7 && plateNo.Length != 8 && plateNo != "无牌"))
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = CodeEnum.Fail.GetDesc()+":车牌有误";
                return result;
            }
            //铂金卡不限制使用权益
            DZMemberRightUseInfo memberRight = null;
            var memberRightList = !string.IsNullOrWhiteSpace(request.Mobile)
                ? await dzMemberRightUseInfoRepo.GetListAsync(x => x.MallID == request.MallID && ((x.Mobile == request.Mobile && x.UID == request.UID) || x.PlateNo == plateNo) && x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date, sortExp: x => x.CreateTime, sortType: SortType.Descending)
                : await dzMemberRightUseInfoRepo.GetListAsync(x => x.MallID == request.MallID && ((x.CardNo == request.CardNo && x.UID == request.UID) || x.PlateNo == plateNo) && x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date, sortExp: x => x.CreateTime, sortType: SortType.Descending);
            if (memberRightList?.Count > 0)
            {
                DZMemberRightUseInfo memberRightByPlateNo = memberRightList.FirstOrDefault(x => x.PlateNo == plateNo && x.UID != request.UID);
                if (request.CardTitle != cardGrade && memberRightByPlateNo != null && memberRightByPlateNo.Status == Park.Enum.Status.Freezed)
                {
                    result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                    result.Message = "该权益已被使用";//Code.CodeEnum.RightHasUsed.GetDesc();
                    result.Data.IsShow = true;
                    result.Data.Status = false;
                    result.Data.RightsList.Add(new RightsModel());
                    return result;
                }
                memberRight = memberRightList.FirstOrDefault(x => x.UID == request.UID);
            }
            //铂金卡不限制使用权益
            if (memberRight == null || (request.CardTitle == cardGrade && memberRight.Status == Park.Enum.Status.Freezed))
            {
                //与之前的区别在于，这里不再重复取会员数据,同时不判断卡等级
                memberRight = new DZMemberRightUseInfo(request.MallID, request.UID, request.Mobile, request.RefID, request.CardNo, plateNo);
                memberRight.Right.MemberLevel = request.CardTitle;
                await dzMemberRightUseInfoRepo.InsertAsync(memberRight, MongoDB.Driver.WriteConcern.Acknowledged);
            }
            if (request.CardTitle != cardGrade && memberRight.Status == Park.Enum.Status.Freezed)
            {
                result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                result.Message = "该权益已被使用";//Code.CodeEnum.RightHasUsed.GetDesc();
                result.Data.IsShow = true;
                result.Data.Status = false;
                result.Data.RightsList.Add(new RightsModel());
                return result;
            }

            var memberRightSet = await dzMemberRightSetRepo.GetAsync(x => x.MallID == request.MallID && x.ParkID == request.ParkID);
            if (memberRightSet == null)
            {
                result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                return result;
            }

            var memberRightConfig = memberRightSet.MemberRights.Find(x => x.MemberLevel == request.CardTitle);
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
            if (memberRight.Right.GetHashCode() != memberRightConfig.GetHashCode() || memberRight.PlateNo != plateNo)
                await dzMemberRightUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == memberRight.ID, x => x.Set(u => u.Right, memberRightConfig).Set(u => u.PlateNo, plateNo).Set(u => u.UpdateTime, DateTime.Now));
            memberRight.Right = memberRightConfig;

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

            //result.Data.Status = false;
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
            string cardGrade = "铂金卡";
            try
            {
                if (request == null || request.UID <= 0 || (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile)))
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = CodeEnum.ParamsError.GetDesc();
                    return result;
                }

                string rightID = request.RightID;
                //double amount = request.Amount;
                //int minutes = request.Minutes;
                //if (string.IsNullOrEmpty(rightID))
                //{
                order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null || order.ID == 0)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }
                //    var rightModel = GetRightsInfo(request.OrderRecord, order);
                //    rightID = rightModel.RightsID;
                //    amount = rightModel.Amount;
                //    minutes = rightModel.Minutes;
                //}
                if (!string.IsNullOrWhiteSpace(rightID)/* && (amount > 0 || minutes > 0)*/)
                {
                    DZMemberRightUseInfo memberRight = null;
                    var memberRightList = await dzMemberRightUseInfoRepo.GetListAsync(x => x.MallID == request.MallID && ((x.Mobile == request.Mobile && x.UID == request.UID) || x.PlateNo == order.PlateNo) && x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date, sortExp: x => x.CreateTime, sortType: SortType.Descending);
                    if(memberRightList?.Count > 0)
                    {
                        DZMemberRightUseInfo memberRightByPlateNo = memberRightList.FirstOrDefault(x => x.PlateNo == order.PlateNo && x.ID != rightID);
                        if (request.CardTitle != cardGrade && memberRightByPlateNo != null && memberRightByPlateNo.Status == Park.Enum.Status.Freezed)
                        {
                            result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                            result.Message = "该权益已被使用";//Code.CodeEnum.RightHasUsed.GetDesc();
                            return result;
                        }
                        memberRight = memberRightList.FirstOrDefault(x => x.ID == rightID);
                    }

                    //memberRight = await dzMemberRightUseInfoRepo.GetAsync(x => x.MallID == request.MallID && (x.CardNo == request.CardNo || x.Mobile == request.Mobile) && x.UID == request.UID && x.ID == rightID, readPreference: ReadPreference.PrimaryPreferred);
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
                    if (memberRight.Status == Park.Enum.Status.Freezed)
                    {
                        result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                        result.Message = "该权益已被使用";//Code.CodeEnum.RightHasUsed.GetDesc();
                        return result;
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
                if (request == null || request.UID <= 0 || (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile)))
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = CodeEnum.ParamsError.GetDesc();
                    return result;
                }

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
                    var memberRight = await dzMemberRightUseInfoRepo.GetAsync(x => x.MallID == request.MallID && (x.CardNo == request.CardNo || x.Mobile == request.Mobile) && x.UID == request.UID && x.ID == rightModel.RightsID, readPreference: ReadPreference.PrimaryPreferred);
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
            return result;
        }
    }
}
