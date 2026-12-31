using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 大悦城
    /// </summary>
    [ParameterCheck(true, "UID,RefID,CardNo")]
    public class DycDiscountService : BaseDiscountService, IDiscountService
    {
        public DycDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        /// <summary>
        /// 优惠类型
        /// </summary>
        private static int BonusType = 1;

        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            result.Data.ShowType = 0;
            result.Data.Checked = true;
            //result.Data.DisplayOrder = 4;

            var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }

            DZFRXTDBouns data = null;

            if (request.NeedPayAmount > 0)
            {
                double needPayAmount = request.NeedPayAmount;
                //当前积分规则列表
                data = await dZFRXTDBounsRepo.GetDycData(request.MallID, request.ParkID, BonusType);

                //满减
                if (data != null && needPayAmount >= data.socre)
                {
                    result.Data.IsShow = true;//展示
                    var freeAmount = Math.Floor(needPayAmount / data.socre) * data.price;
                    if (data.OrderLimitType == 1 && freeAmount > data.OrderUseNumber)
                        freeAmount = data.OrderUseNumber;
                    if (freeAmount > needPayAmount)
                        freeAmount = needPayAmount;

                    RightsModel m = new RightsModel();
                    m.OrderRecord = request.OrderRecord;
                    m.RightsID = data.socre.ToString();
                    m.Amount = (int)freeAmount;
                    m.Minutes = 0;
                    m.RightsType = 0;
                    //m.RightsName = string.Format("每满{0}元减{1}元", (data.socre / 100).ToString("0.##"), (data.price / (double)100.0).ToString("0.##"));
                    m.RightsName = string.Format("商场会员本单立减{0}元", (freeAmount / 100).ToString("0.##"));
                    result.Data.RightsList.Add(m);
                }
            };
            return result;
        }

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
                    //当前积分规则列表
                    var data = await dZFRXTDBounsRepo.GetDycData(request.MallID, request.ParkID, BonusType);
                    if (data != null)
                    {
                        var freeAmount = Math.Floor(order.ParkingFee / data.socre) * data.price;
                        if (data.OrderLimitType == 1 && freeAmount > data.OrderUseNumber)
                            freeAmount = data.OrderUseNumber;
                        if (freeAmount > order.ParkingFee)
                            freeAmount = order.ParkingFee;
                        if (freeAmount != amount)
                        {
                            result.Code = 2;// Mc.CardVoucher.Enum.Code.Failure.GetValue();
                            result.Message = "核销失败";
                            return result;
                        }
                    }
                    else
                    {
                        result.Code = 2;// Mc.CardVoucher.Enum.Code.Failure.GetValue();
                        result.Message = "核销失败|配置为空";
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
            return result;
        }

        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            result.Message = "无需回滚";
            return result;
        }
    }
}
