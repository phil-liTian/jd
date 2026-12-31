using Mc.Mall.Code;
using Mc.Park.Enum;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.Service.ContractModel;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MallCoo.Framework.MongoDB;

namespace Mc.Park.Service
{
    /// <summary>
    /// 停车费减免
    /// </summary>
    public class ShopReductionService : BasicParkService
    {
        protected static ShopReductionTaskService _shopReductionTaskService = RepositoryContainer.Resolve<ShopReductionTaskService>(); 
        protected static ParkFeeService _parkFeeService = RepositoryContainer.Resolve<ParkFeeService>();
        protected static CalculateDiscountService _calculateDiscountService = RepositoryContainer.Resolve<CalculateDiscountService>();

        /// <summary>
        /// 获取余额
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetBalanceResponse> GetBalance(long mallID, long shopID)
        {
            GetBalanceResponse result = new GetBalanceResponse();
            result.Data = new BalanceModel();
            var model = await shopReductionBudgetRepo.GetModel(mallID, shopID);
            if (model != null)
            {
                result.Data.Amount = model.LeftAmount;
            }
            return result;
        }

        /// <summary>
        /// 查询额度变动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetChangeListResponse> GetChangeList(long mallID, long shopID, int pageIndex, int pageSize)
        {
            GetChangeListResponse result = new GetChangeListResponse();
            result.Data = new List<SPListModel>();
            var list = await shopReductionFactoryRepo.GetChangeList(mallID, shopID, pageIndex, pageSize);
            if (list?.Count > 0)
            {
                list.ForEach(item => {
                    result.Data.Add(new SPListModel()
                    {
                        Date = item.OperateTime.ToString("yyyy-MM-dd HH:mm"),
                        Desc = item.Desc,
                        LeftAmount = item.LeftAmount,
                        Amount = item.Amount,
                        Type = item.OperateType == Enum.OperateType.Decrease ? 0 : 1
                    });
                });
            }
            return result;
        }


        /// <summary>
        /// 获取统计订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetGroupOrderListResponse> GetGroupOrderList(long mallID, long shopID, int pageIndex, int pageSize)
        {
            GetGroupOrderListResponse result = new GetGroupOrderListResponse();
            result.Data = new List<SPStaticListModel>();
            var list = await shopReductionDayStatisticRepo.GetGroupOrderList(mallID, shopID, pageIndex, pageSize);
            if (list?.Count > 0)
            {
                list.ForEach(item => {
                    result.Data.Add(new SPStaticListModel()
                    {
                        Date = $"{item.CreateTime.ToString("yyyy-MM-dd")}{(item.CreateTime.Date == DateTime.Now.Date ? "（今天）" : "")}",
                        TotalAmount = item.TotalOrderPrice,
                        Count = item.TotalCount
                    });
                });
            }
            return result;
        }

        /// <summary>
        /// 取订单列表 (当天订单)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="date"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<GetOrderListByDayResponse> GetOrderListByDay(long mallID, long shopID, string dateT, int pageIndex, int pageSize)
        {
            GetOrderListByDayResponse result = new GetOrderListByDayResponse();
            result.Data = new List<SPStaticDetailListModel>();
            if (string.IsNullOrWhiteSpace(dateT))
            {
                return result;
            }
            DateTime date = DateTime.Parse(dateT);
            var list = await shopReductionFactoryRepo.GetOrderListByDay(mallID, shopID, date, pageIndex, pageSize);
            if (list?.Count > 0)
            {
                list.ForEach(item => {
                    result.Data.Add(new SPStaticDetailListModel()
                    {
                        PlateNo = item.PlateNo,
                        CarInputType = item.CarInput,
                        IsAll = item.IsAll,
                        Date = item.OperateTime.ToString("HH:mm"),
                        AccountName = item.Operator,
                        CarAmount = item.OrderPrice,
                        Amount = item.Amount,
                        State = item.Status.GetDesc()
                    });
                });
            }
            return result;
        }

        /// <summary>
        /// 获取二维码
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<GetWXCodeUrlResopnse> GetWXCodeUrl(long mallID)
        {
            GetWXCodeUrlResopnse result = new GetWXCodeUrlResopnse();
            result.Data = new GetWXCodeUrlModel();
            result.Data.WXCodeUrl = "";
            var res = await Mc.OPService.Client.APIClient.GetInstance.GetPerQrCodeForMallAsync(new OPService.ContractModel.MPConfigRequest()
            {
                MallID = mallID
            });
            if (res.Code == OPService.Code.CodeEnum.Success)
            {
                result.Data.WXCodeUrl = res.Data;
            }
            return result;
        }
        
        /// <summary>
        /// 发放权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CommitShopReductionResponse> PayParkFee(CommitShopReductionRequest request)
        {
            CommitShopReductionResponse result = new CommitShopReductionResponse();
            result.Data = new CommitShopReductionModel();
            try
            {
                var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }

                string OrderRecord = "7";
                var mallRight = await mallRightsRepo.GetAsync(x => x.mallID == request.MallID);
                if (mallRight == null || !((mallRight.Standard != null && mallRight.Standard.Exists(x => x.OrderRecord == OrderRecord && x.isOpen))
                    || (mallRight.Nosec != null && mallRight.Nosec.Exists(x => x.OrderRecord == OrderRecord && x.isOpen)))
                    )
                {
                    result.Code = Code.CodeEnum.ThirdPartyIsNotSupport.GetValue();
                    result.Message = "当前商场尚未开启停车费减免功能，请联系商场管理员";
                    return result;
                }

                if (request.IsAll)
                {
                    var parkFeeRes = await _calculateDiscountService._GetParkFee(request.MallID, request.ParkID, 0, request.PlateNo, "", 0, 0, park, null);
                    if (parkFeeRes.Code != 1)
                    {
                        result.Code = parkFeeRes.Code;
                        result.Message = parkFeeRes.Message;
                        return result;
                    }
                    var parkFee = parkFeeRes.Data;

                    if (parkFee.NeedPayAmount != request.OrderPrice)
                    {
                        result.Code = Code.CodeEnum.OrderPriceError.GetValue();
                        result.Message = Code.CodeEnum.OrderPriceError.GetDesc();
                        return result;
                    }
                    // 发放权益
                    var SRID = await SendShopReduction(request.PlateNo, request.CarInputType, request.MallID, request.ShopID, request.OrderPrice
                        , request.MallName, request.ShopName, request.AccountName, request.AccountID, true);
                    if (SRID == 0)
                    {
                        result.Code = Code.CodeEnum.NoEnough.GetValue();
                        result.Message = Code.CodeEnum.NoEnough.GetDesc();
                        return result;
                    }
                    // 生成Order,通知车场
                    ParkFeeOrder order = await _calculateDiscountService._CreateOrder(string.IsNullOrWhiteSpace(parkFee.PlateNo) ? request.PlateNo : parkFee.PlateNo, parkFee.FeeId, 0, parkFee.PaidAmount,
                        parkFee.ParkingFee, parkFee.ParkingTotalFee, parkFee.ParkingMinutes, parkFee.EntryTime.ToString("yyyy-MM-dd HH:mm:ss"), "", PayType.NoSelect, park, "");
                    order.FreeAmount = request.OrderPrice;
                    order.TotalDiscount = (int)order.FreeAmount;
                    order.ParkOrderStatus = ParkOrderStatus.WaitPay;
                    order.PayChannel = 4;
                    order.CarInputType = request.CarInputType;

                    #region 订单中增加流水号

                    var enterInfo = await enterInfoRepo.GetAsync(x => x.MallID == order.MallID && x.PlateNo == order.PlateNo && x.ParkID == order.ParkID && x.CarStatus == 1, null, x => x.ID, SortType.Descending);
                    if (enterInfo != null)
                    {
                        order.SerialNumber = enterInfo.TradeID;
                    }
                    #endregion
                    await parkFeeOrderRepo.InsertAsync(order, MongoDB.Driver.WriteConcern.Acknowledged);
                    ParkFeeOrderLog log = new ParkFeeOrderLog(order, $"成功创建停车场订单");

                    #region 核销权益
                    var isDedcut = await shopReductionFactoryRepo.DeductGrant(SRID, order.OrderTradeNo, order.PlateNo, order.ParkingFee);
                    if (!isDedcut)
                    {
                        result.Code = Code.CodeEnum.NoEnough.GetValue();
                        result.Message = Code.CodeEnum.NoEnough.GetDesc();
                        return result;
                    }
                    // 停车费减免的OrderRecord为7
                    string RightsName = "停车费减免";
                    _calculateDiscountService.SetModelValue($"StandardFeeIDs{OrderRecord}", SRID.ToString(), order);
                    _calculateDiscountService.SetModelValue($"StandardFeeName{OrderRecord}", RightsName, order);
                    _calculateDiscountService.SetModelValue($"StandardFeeAmountOffest{OrderRecord}", request.OrderPrice.ToString(), order);
                    _calculateDiscountService.SetModelValue($"StandardFeeTimeOffset{OrderRecord}", "0", order);
                    _calculateDiscountService.SetModelValue($"StandardFeeRuleShowType{OrderRecord}", (request.ShopID > 0 ? "1" : "0"), order);
                    #region 兼容以前版本，接口有使用order.DeductionDetails
                    try
                    {
                        order.DeductionDetails.Add(new DeductionDetail((DeductionType)int.Parse(OrderRecord), SRID.ToString(), 0, request.OrderPrice, OrderRecord, RightsName));
                    }
                    catch (Exception){}
                    #endregion
                    #endregion

                    var payNotify = await _parkFeeService.PayNotifyBySR(order.OrderTradeNo, order.OrderPrice, "", DateTime.Now, PayType.NoSelect, order);
                    if (payNotify.Code != 1)
                    {
                        result.Code = payNotify.Code;
                        result.Message = payNotify.Message;
                        // 原有优惠作废，生成对应的缴费失败退回记录，统计进行回退
                        await shopReductionFactoryRepo.UpdateStatus(SRID, RightsStatus.FailReturned);
                        ShopReduction entity = new ShopReduction();
                        entity.MallID = request.MallID;
                        entity.MallName = request.MallName;
                        entity.ShopID = request.ShopID;
                        entity.ShopName = request.ShopName;
                        entity.OperationIdentity = request.ShopID == 0 ? OperationIdentity.Mall : OperationIdentity.Shop;
                        entity.OperateType = OperateType.FailBack;
                        entity.Status = RightsStatus.Normal;
                        entity.CreateTime = DateTime.Now;
                        entity.IsAll = true;
                        entity.OrderPrice = request.OrderPrice;
                        entity.OperateTime = DateTime.Now;
                        entity.OperateID = request.AccountID;
                        entity.Operator = request.AccountName;
                        entity.Amount = request.OrderPrice;
                        entity.FundInOutNo = await IncrementedService.GetInstance.GetTradeNo(request.MallID);
                        var resID = await shopReductionFactoryRepo.AddModel(entity);
                        if (resID > 0)
                        {
                            await shopReductionBudgetRepo.OperateItem(request.MallID, request.ShopID, request.OrderPrice, false);
                            await _shopReductionTaskService.AddTask(entity, 1);
                        }
                    }
                    else
                    {
                        result.Data.OrderID = order.ID;
                    }
                }
                else
                {
                    // 发放权益
                    var SRID = await SendShopReduction(request.PlateNo, request.CarInputType, request.MallID, request.ShopID, request.OrderPrice
                         , request.MallName, request.ShopName, request.AccountName, request.AccountID);
                    if (SRID == 0)
                    {
                        result.Code = Code.CodeEnum.NoEnough.GetValue();
                        result.Message = Code.CodeEnum.NoEnough.GetDesc();
                        return result;
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        /// <summary>
        /// 发放权益
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        private async Task<long> SendShopReduction(string plateNo, int carInput, long mallID, long shopID, int Amount
            , string mallName, string shopName, string accountName, long accountID, bool IsAll = false)
        {
            long SRID = 0;
            bool flag = false;
            flag = await shopReductionBudgetRepo.OperateItem(mallID, shopID, Amount);
            if (flag)
            {
                ShopReduction entity = new ShopReduction();
                entity.MallID = mallID;
                entity.PlateNo = plateNo;
                entity.CarInput = carInput;
                entity.MallName = mallName;
                entity.ShopID = shopID;
                entity.ShopName = shopName;
                entity.OperationIdentity = shopID == 0 ? OperationIdentity.Mall : OperationIdentity.Shop;
                entity.OperateType = OperateType.Grant;
                entity.Status = RightsStatus.Normal;
                entity.CreateTime = DateTime.Now;
                entity.IsAll = IsAll;
                entity.OrderPrice = IsAll ? Amount : 0;
                entity.OperateTime = DateTime.Now;
                entity.OperateID = accountID;
                entity.Operator = accountName;
                entity.Amount = Amount;
                entity.FundInOutNo = await IncrementedService.GetInstance.GetTradeNo(mallID);
                SRID = await shopReductionFactoryRepo.AddModel(entity);
                if (SRID == 0)
                {
                    await shopReductionBudgetRepo.OperateItem(mallID, shopID, Amount, false);
                }
                else
                {
                    await _shopReductionTaskService.AddTask(entity);
                }
            }
            return SRID;
        }


    }
}
