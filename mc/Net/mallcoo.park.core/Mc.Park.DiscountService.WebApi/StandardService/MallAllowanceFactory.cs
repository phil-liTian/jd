using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Park.DiscountService.ContractModel;
using Mc.Mall.Code;
using MongoDB.Driver;
using Mc.Park.Entity;
using System.Web;
using Mc.Park.Discount.Service;

namespace Mc.Park.DiscountService.WebApi.StandardService
{
    [ParameterCheck]
    public class MallAllowanceFactory : BasicParkService, IFactoryService
    {
        /// <summary>
        /// 新版查询商场补贴 add by wulefu 2018-07-17
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetMallAllowance(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();//IsShow = false/初始化为不显示（异常发生，参数不符合，补贴不在周期内），需要显示时修改该值
            result.Data.RuleName = request.DiscountName;
            //result.Data.DisplayOrder = 1;
            result.Data.Checked = true; // 暂时保留，兼容1.0优惠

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

            if ((request.UID == 0) || (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile)))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            // 验证车场
            var park = await parkRepo.GetAsync(x => x.ID == request.ParkID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }

            try
            {
                if (park.MallAllowanceStart <= DateTime.Now && DateTime.Now < park.MallAllowanceEnd)
                {

                    var startTime = park.MallAllowanceFrequency == 0 ? park.MallAllowanceStart.Value : DateTime.Now.Date;
                    var endTime = park.MallAllowanceFrequency == 0 ? park.MallAllowanceEnd.Value : DateTime.Now.AddDays(1).Date;

                    //修改后的逻辑为先查找是否使用过优惠，如果使用过则返回错误
                    //如果未使用优惠,则取当前1小时之内有效的商场补贴的数据，有可能之前没有生成
                    var mallAllowance = await parkMallAllowanceRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID && (x.CreateTime >= startTime && x.CreateTime < endTime) && x.Status == Park.Enum.Status.Freezed, readPreference: ReadPreference.PrimaryPreferred);
                    if (mallAllowance != null)
                    {
                        result.Code = Code.CodeEnum.AllowanceHasUsed.GetValue();
                        result.Message = Code.CodeEnum.AllowanceHasUsed.GetDesc();
                        result.Data.IsShow = true;
                        result.Data.Status = false;
                        result.Data.RightsList.Add(new RightsModel());
                        return result;
                    }
                    mallAllowance = await parkMallAllowanceRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID && (x.CreateTime >= startTime && x.CreateTime < endTime) && (x.CreateTime > DateTime.Now.AddHours(-1)) && x.Status == Park.Enum.Status.Normal && x.ExpireTime > DateTime.Now, readPreference: ReadPreference.PrimaryPreferred);

                    MallAllowance allowance = null;
                    if (!string.IsNullOrWhiteSpace(request.CardNo))
                        allowance = park.MallAllowances.Find(x => x.MallAllowanceTarget == Enum.MallAllowanceTarget.Member);
                    if (allowance == null)
                    {
                        if (request.Bonus == -2)
                        {
                            result.Data.IsShow = false;//不展示
                            result.Data.Status = false;
                            result.Data.ListTips = $"您的会员卡已冻结";
                            return result;
                        }
                        allowance = park.MallAllowances.Find(x => x.MallAllowanceTarget == Enum.MallAllowanceTarget.Register);
                    }
                    if (allowance == null)
                    {
                        result.Code = Code.CodeEnum.AllowanceConfigNotExsit.GetValue();
                        result.Message = Code.CodeEnum.AllowanceConfigNotExsit.GetDesc();
                        return result;
                    }

                    if ((allowance.MallAllowanceType == Enum.MallAllowanceType.Cash && allowance.MallAllowanceAmount == 0)
                        || (allowance.MallAllowanceType == Enum.MallAllowanceType.Time && allowance.MallAllowanceTime == 0))
                    {
                        result.Code = Code.CodeEnum.AllowanceNotExsit.GetValue();
                        result.Message = Code.CodeEnum.AllowanceNotExsit.GetDesc();
                        return result;
                    }

                    MallAllowance allowanceOld = mallAllowance != null ? mallAllowance.Allowance : new MallAllowance();

                    allowance.MallAllowanceAmount = allowance.MallAllowanceType == Enum.MallAllowanceType.Time ? 0 : allowance.MallAllowanceAmount;
                    allowance.MallAllowanceTime = allowance.MallAllowanceType == Enum.MallAllowanceType.Cash ? 0 : allowance.MallAllowanceTime;

                    if (mallAllowance == null)
                    {
                        mallAllowance = new Entity.ParkMallAllowance(request.MallID, request.UID, request.Mobile, request.RefID, request.CardNo, allowance, endTime);
                        await parkMallAllowanceRepo.InsertAsync(mallAllowance, MongoDB.Driver.WriteConcern.Acknowledged);
                    }
                    else
                    {
                        int oldHashCode = mallAllowance.GetHashCode();
                        mallAllowance.Mobile = request.Mobile ?? "";
                        mallAllowance.CardID = request.RefID ?? "";
                        mallAllowance.CardNo = request.CardNo ?? "";
                        mallAllowance.Allowance = allowance;
                        if ((oldHashCode != mallAllowance.GetHashCode()) || (mallAllowance.Allowance.GetHashCode() != allowanceOld.GetHashCode()))
                            await parkMallAllowanceRepo.FindOneAndUpdateAsync(x => x.ID == mallAllowance.ID,
                                x => x.Set(u => u.Mobile, mallAllowance.Mobile)
                                .Set(u => u.CardID, mallAllowance.CardID)
                                .Set(u => u.CardNo, mallAllowance.CardNo)
                                .Set(u => u.Allowance, allowance)
                                .Set(u => u.UpdateTime, DateTime.Now));
                    }

                    result.Data.ShowType = 0;
                    result.Data.IsShow = true;//展示
                    result.Data.Status = true;
                    RightsModel m = new RightsModel();
                    m.OrderRecord = request.OrderRecord;
                    m.RightsID = mallAllowance.ID;
                    m.RightsType = (int)mallAllowance.Allowance.MallAllowanceType;
                    m.Amount = (int)mallAllowance.Allowance.MallAllowanceAmount;
                    m.Minutes = (int)mallAllowance.Allowance.MallAllowanceTime;

                    //string discoutnDesc = string.Empty;
                    if (m.RightsType == 0)
                    {
                        m.RightsName = $"商场{(string.IsNullOrWhiteSpace(request.CardNo) ? "用户" : "会员")}停车享受{(m.Amount / (double)100.0).ToString("0.##")}元优惠";
                        //m.RightsName = string.Format("{1}免{0}元停车费", (m.Amount / (double)100.0).ToString("f2"), mallAllowance.Allowance.MallAllowanceTarget.GetDesc());
                    }
                    else if (m.RightsType == 1)
                    {
                        m.RightsName = $"商场{(string.IsNullOrWhiteSpace(request.CardNo) ? "用户" : "会员")}停车享受{Revert(m.Minutes)}优惠";
                        //m.RightsName = string.Format("{1}免{0}停车费", Revert(m.Minutes), mallAllowance.Allowance.MallAllowanceTarget.GetDesc());
                    }
                    //else
                    //{
                    //    m.RightsName = "无";
                    //    result.Data.Status = false;//不可用，当权益为0时，展示\不可用
                    //    result.Data.IsShow = true;//展示
                    //}
                    result.Data.RightsList.Add(m);
                }
                else
                {
                    result.Code = Code.CodeEnum.AllowanceNotExsit.GetValue();
                    result.Message = Code.CodeEnum.AllowanceNotExsit.GetDesc();
                    return result;
                }
                result.Data.IsIntellegent = park.MallAllowanceIsIntellegent;
                result.Data.IntellegentType = 1;
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = CodeEnum.Error.GetDesc();// ex.ToString();
                return result;
            }
            //result.Data.Status = false;
            return result;
        }


        /// <summary>
        /// 新版核销商场补贴 add by wulefu 2018-07-17
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> DeductMallAllowance(DeductStandardRightsRequest request)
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
                    //var mallAllowance = await parkMallAllowanceRepo.GetAsync(x => x.MallID == request.MallID && (x.CardNo == request.CardNo || x.Mobile == request.Mobile || x.UID == request.UID) && x.ID == order.MallAllowanceID, readPreference: ReadPreference.PrimaryPreferred);
                    var mallAllowance = await parkMallAllowanceRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID && x.ID == rightID, readPreference: ReadPreference.PrimaryPreferred);
                    if (mallAllowance == null)
                    {
                        result.Code = Code.CodeEnum.AllowanceRecordNotExist.GetValue();
                        result.Message = Code.CodeEnum.AllowanceRecordNotExist.GetDesc();
                        return result;
                    }
                    if (mallAllowance.ExpireTime < DateTime.Now.Date)
                    {
                        result.Code = Code.CodeEnum.AllowanceHasExpired.GetValue();
                        result.Message = Code.CodeEnum.AllowanceHasExpired.GetDesc();
                        return result;
                    }
                    if ((mallAllowance.Status != Park.Enum.Status.Normal))
                    {
                        result.Code = Code.CodeEnum.AllowanceHasUsed.GetValue();
                        result.Message = Code.CodeEnum.AllowanceHasUsed.GetDesc();
                        return result;
                    }
                    if ((mallAllowance.Allowance.MallAllowanceType == Enum.MallAllowanceType.Cash && mallAllowance.Allowance.MallAllowanceAmount != amount) 
                        || (mallAllowance.Allowance.MallAllowanceType == Enum.MallAllowanceType.Time && mallAllowance.Allowance.MallAllowanceTime != minutes))
                    {
                        result.Code = Code.CodeEnum.AllowanceRecordNotExist.GetValue();
                        result.Message = Code.CodeEnum.AllowanceRecordNotExist.GetDesc();
                        return result;
                    }
                    parkMallAllowanceRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == rightID, updateExp: u => u.Set(x => x.Status, Park.Enum.Status.Freezed).Set(x => x.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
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
        /// 
        /// </summary>
        /// <param name="res"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<string> WriteLog(DeductStandardRightsResponse res, ParkFeeOrder order)
        {
            string result = "";

            if (res.Code == 1)
            {
                string desc = string.Format("业务系统--->交易号为:{0}的订单商场补贴核销成功", order.OrderTradeNo);
                ParkFeeOrderLog log = new ParkFeeOrderLog(order, string.Format("{0}", desc));
                await parkFeeOrderLogRepo.InsertAsync(log);
            }
            else
            {
                if (order == null) { order = new ParkFeeOrder(); }
                //核销失败时记录到订单中
                order.VerifyStatus = Enum.VerifyStatus.RightVerifyFail;
                await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);


                string desc = string.Format("业务系统--->交易号为:{0}的订单商场补贴核销失败", order.OrderTradeNo);
                ParkFeeOrderLog log = new ParkFeeOrderLog(order, string.Format("{0},原因：{1}", desc, res.Message));
                await parkFeeOrderLogRepo.InsertAsync(log);
            }

            return result;
        }


        /// <summary>
        /// 新版回滚商场补贴 add by wulefu 2018-07-18
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackMallAllowance(RollbackStandardRightsRequest request)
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
                //if (!string.IsNullOrWhiteSpace(order.MallAllowanceID) && (order.MallAmountOffset > 0 || order.MallTimeOffset > 0))
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && (rightModel.Amount > 0 || rightModel.Minutes > 0))
                {
                    var mallAllowance = await parkMallAllowanceRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID && x.ID == rightModel.RightsID, readPreference: ReadPreference.PrimaryPreferred);
                    if (mallAllowance == null)
                    {
                        result.Code = Code.CodeEnum.AllowanceRecordNotExist.GetValue();
                        result.Message = Code.CodeEnum.AllowanceRecordNotExist.GetDesc();
                        return result;
                    }
                    if (mallAllowance.ExpireTime < DateTime.Now.Date)
                    {
                        result.Code = Code.CodeEnum.AllowanceHasExpired.GetValue();
                        result.Message = Code.CodeEnum.AllowanceHasExpired.GetDesc();
                        return result;
                    }
                    await parkMallAllowanceRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == rightModel.RightsID, updateExp: u => u.Set(x => x.Status, Park.Enum.Status.Normal).Set(x => x.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);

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

        public async Task<string> WriteLog(RollbackStandardRightsResponse res, ParkFeeOrder order)
        {
            string result = "";

            if (res.Code == 1)
            {
                string desc = string.Format("业务系统--->交易号为:{0}的订单商场补贴回滚成功", order.OrderTradeNo);
                ParkFeeOrderLog log = new ParkFeeOrderLog(order, string.Format("{0}", desc));
                await parkFeeOrderLogRepo.InsertAsync(log);
            }
            else
            {
                if (order == null) { order = new ParkFeeOrder(); }
                string desc = string.Format("业务系统--->交易号为:{0}的订单商场补贴回滚失败", order.OrderTradeNo);
                ParkFeeOrderLog log = new ParkFeeOrderLog(order, string.Format("{0},原因：{1}", desc, res.Message));
                await parkFeeOrderLogRepo.InsertAsync(log);
            }

            return result;
        }

        public MallAllowanceFactory() { }

        public MallAllowanceFactory(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        public Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            return GetMallAllowance(request);
        }

        public Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            return DeductMallAllowance(request);
        }

        public Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            return RollbackMallAllowance(request);
        }
    }
}
