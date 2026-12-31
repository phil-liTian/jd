using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.Entity.Lease;
using Mc.Custom.Enum.Lease;
using Mc.Custom.MP.Repository.Lease;
using MongoDB.Driver;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class LeaseBusiness
    {
        private static LeaseConfigRepository leaseConfigRepository = MongoDB.Repository.RepositoryContainer.Resolve<LeaseConfigRepository>();
        private static LeaseItemInfoRepository leaseItemInfoRepository = MongoDB.Repository.RepositoryContainer.Resolve<LeaseItemInfoRepository>();
        private static LeaseOrderRepository leaseOrderRepository = MongoDB.Repository.RepositoryContainer.Resolve<LeaseOrderRepository>();
        private static BookStatisticsRepository bookStatisticsRepository = MongoDB.Repository.RepositoryContainer.Resolve<BookStatisticsRepository>();

        public static async Task<LeaseConfig> GetConfigAsync(long mallId)
        {
            return await leaseConfigRepository.GetAsync(mallId);
        }

        public static async Task<bool> ConfigExists(long mallId)
        {
            return await leaseConfigRepository.ExistsAsync(mallId);
        }

        public static async Task AddConfigAsync(LeaseConfig leaseConfig)
        {
            await leaseConfigRepository.AddAsync(leaseConfig);
        }
        public static async Task<List<StockAddress>> GetLeaseItemStockAddress(long lid)
        {
            var result = await leaseItemInfoRepository.GetAsync(d => d.ID == lid);
            return result.StockAddressList;
        }

        public static async Task UpdateConfigAsync(LeaseConfig leaseConfig)
        {
            await leaseConfigRepository.UpdateAsync(leaseConfig);
        }
        public static async Task UpdateAddressAsync(LeaseConfig leaseConfig)
        {
            //更新物品中地址
            List<LeaseItemInfo> items = await leaseItemInfoRepository.GetListAsync(d => d.MallID == leaseConfig.MallID && d.Status != LeaseItemStatus.Delete);
            if (items != null && items.Count > 0)
            {
                var result = await leaseConfigRepository.GetAsync(d => d.MallID == leaseConfig.MallID);
                if (result != null && result.AddressList != null && result.AddressList.Count > 0)
                {

                    var addressMap = result.AddressList.ToDictionary(a => a.AddressId, a => a);

                    foreach (LeaseItemInfo itemInfo in items)
                    {
                        if (itemInfo.StockAddressList != null)
                        {
                            // 先移除不在 addressMap 中的地址
                            itemInfo.StockAddressList.RemoveAll(a => !addressMap.ContainsKey(a.AddressId));

                            foreach (StockAddress addressInfo in itemInfo.StockAddressList)
                            {                               
                                if (addressMap.TryGetValue(addressInfo.AddressId, out StockAddress updatedAddress))
                                {
                                    addressInfo.Address = updatedAddress.Address;
                                    addressInfo.IsDefault = updatedAddress.IsDefault;
                                }
                            }
                            await leaseItemInfoRepository.UpdateAddressListAsync(itemInfo);
                        }
                    }

                    //bool isUpdate = false;
                    //foreach (StockAddress address in result.AddressList)
                    //{
                    //    foreach (LeaseItemInfo itemInfo in items)
                    //    {
                    //        isUpdate = false;
                    //        foreach (StockAddress addressInfo in itemInfo.StockAddressList)
                    //        {
                    //            if (addressInfo.AddressId == address.AddressId)
                    //            {
                    //                isUpdate = true;
                    //                addressInfo.Address = address.Address;
                    //                addressInfo.IsDefault = address.IsDefault;
                    //            }
                    //        }
                    //        if (isUpdate)
                    //        {
                    //            //更新iteminfo
                    //            await leaseItemInfoRepository.UpdateAddressListAsync(itemInfo);
                    //        }
                    //    }
                    //}

                }

            }

        }

        public static async Task<Tuple<List<LeaseItemInfo>, long>> GetLeaseItemListAsync(long mallId, int pageIndex, int pageSize, string name, long? id, LeaseDateLimit? leaseDateLimit, LeaseItemStatus? leaseItemStatus, LeaseItemListSortType leaseItemListSortType = LeaseItemListSortType.IdDesc)
        {
            return await leaseItemInfoRepository.GetListAsync(mallId, pageIndex, pageSize, name, id, leaseDateLimit, leaseItemStatus, leaseItemListSortType);
        }

        public static async Task<LeaseItemInfo> GetLeaseItemAsync(long mallId, long id)
        {

            return await leaseItemInfoRepository.GetAsync(mallId, id);
        }
        public static async Task<List<StockAddress>> GetStocks(long mallId)
        {
            var result = await leaseConfigRepository.GetAsync(d => d.MallID == mallId);
            if (result != null && result.AddressList != null)
            {
                return result.AddressList;

            }
            return new List<StockAddress>();
        }
        public static async Task<bool> ItemInfoExists(long mallId, long id)
        {
            return await leaseItemInfoRepository.ExistsAsync(mallId, id);
        }
        public static async Task AddItemAsync(LeaseItemInfo itemInfo)
        {
            await leaseItemInfoRepository.AddAsync(itemInfo);
        }
        public static async Task UpdateItemAsync(LeaseItemInfo itemInfo)
        {
            await leaseItemInfoRepository.UpdateAsync(itemInfo);
        }
        public static async Task ItemChangeStatusAsync(LeaseItemInfo itemInfo)
        {
            await leaseItemInfoRepository.ChangeStatusAsync(itemInfo);
        }
        public static async Task ItemChangeRankAsync(LeaseItemInfo itemInfo, int rank)
        {
            await leaseItemInfoRepository.ItemChangeRankAsync(itemInfo, rank);
        }
        public static async Task<bool> ItemChangeInventoryAsync(LeaseItemInfo itemInfo, int num)
        {
            return await leaseItemInfoRepository.ItemChangeInventoryAsync(itemInfo, num);
        }
        public static async Task<bool> ItemChangeStockAddressInventoryAsync(LeaseItemInfo itemInfo)
        {
           return await leaseItemInfoRepository.ItemChangeStockAddressInventoryAsync(itemInfo);
        }
        public static async Task<LeaseOrder> GetOrderAsync(long mallId, string orderNo)
        {
            return await leaseOrderRepository.GetAsync(mallId, orderNo);
        }
        public static async Task<LeaseOrder> GetOrderAsync(long mallId, long id)
        {
            return await leaseOrderRepository.GetAsync(mallId, id);
        }
        public static async Task<Tuple<List<LeaseOrder>, long>> GetOrderListAsync(long mallId, DateTime? leaseTimeStart, DateTime? leaseTimeEnd, DateTime? payTimeStart, DateTime? payTimeEnd, DateTime? remandTimeStart, DateTime? remandTimeEnd, DateTime? reservationTimeStart, DateTime? reservationTimeEnd, LeaseOrderStatus? status, string cardNo, string lName, string mobile, string orderNo, Mc.Mall.Enum.PayType? payType, string receivekAddress, string remandAddress, int pageIndex = 1, int pageSize = 10)
        {
            return await leaseOrderRepository.GetListAsync(mallId, leaseTimeStart, leaseTimeEnd, payTimeStart, payTimeEnd, remandTimeStart, remandTimeEnd, reservationTimeStart, reservationTimeEnd, status, cardNo, lName, mobile, orderNo, payType, receivekAddress, remandAddress, pageIndex, pageSize);
        }

        /// <summary>
        /// 单独记录 归还点，不归还库存
        /// </summary>
        /// <param name="config"></param>
        /// <param name="order"></param>
        /// <param name="addressId"></param>
        /// <returns></returns>
        public static async Task RemandUpdateOrderRemandAddress(LeaseConfig config, LeaseOrder order, string addressId)
        {
            var leaseItem = await leaseItemInfoRepository.GetAsync(order.MallID, order.LID);

            // 归还点
            if (leaseItem.StockAddressList != null && leaseItem.StockAddressList.Any())
            {
                var addressInfo = leaseItem.StockAddressList.FirstOrDefault(d => d.AddressId == addressId);
                //记录归还点
                order.RemandAddress = addressInfo;
                await leaseOrderRepository.RemandUpdateOrderRemandAddressAsync(order);
            }
        }

        /// <summary>
        /// 租借流程-强制退押金-恢复库存
        /// </summary>
        /// <param name="config"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        public static async Task OverItemRevertStock(LeaseConfig config, LeaseOrder order)
        {
            if (order != null && order.RemandAddress != null)
            {
                var leaseItem = await leaseItemInfoRepository.IncInventory(order.LID, order.Num, order.RemandAddress.AddressId);

                if (config != null && config.LeaseCountLimit > 0)
                {
                    await bookStatisticsRepository.UpdateAllBookCount(order.MallID, order.UID, -order.Num);
                }
                // 租借数量限制
                if (leaseItem.LeaseLimit > 0)
                {
                    await bookStatisticsRepository.UpdateBookCount(order.MallID, order.LID, order.UID, -order.Num);
                }
            }

           
        }

        /// <summary>
        /// 租借流程-恢复库存
        /// </summary>
        /// <param name="config"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        public static async Task RevertStock(LeaseConfig config, LeaseOrder order, string addressId)
        {
            var leaseItem = await leaseItemInfoRepository.IncInventory(order.LID, order.Num, addressId);

            // 归还点
            if (leaseItem.StockAddressList != null && leaseItem.StockAddressList.Any())
            {
                var addressInfo = leaseItem.StockAddressList.FirstOrDefault(d => d.AddressId == addressId);
                //记录归还点
                order.RemandAddress = addressInfo;
                await leaseOrderRepository.RemandUpdateOrderRemandAddressAsync(order);
            }

            if (config.LeaseCountLimit > 0)
            {
                await bookStatisticsRepository.UpdateAllBookCount(order.MallID, order.UID, -order.Num);
            }
            // 租借数量限制
            if (leaseItem.LeaseLimit > 0)
            {
                await bookStatisticsRepository.UpdateBookCount(order.MallID, order.LID, order.UID, -order.Num);
            }
        }
        /// <summary>
        /// 租借流程 - 物品遗失操作 - 释放之前锁定顾客的租借数量
        /// </summary>
        /// <param name="config"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        public static async Task RevertStockByBookStatistics(LeaseConfig config, LeaseOrder order)
        {
            var leaseItem = await leaseItemInfoRepository.GetAsync(order.MallID, order.LID);
            if (leaseItem.IsLossReturned)
            {
                //租借 总数限制           
                if (config.LeaseCountLimit > 0)
                {
                    await bookStatisticsRepository.UpdateAllBookCount(order.MallID, order.UID, -order.Num);
                }
                // 租借数量限制
                if (leaseItem.LeaseLimit > 0)
                {
                    await bookStatisticsRepository.UpdateBookCount(order.MallID, order.LID, order.UID, -order.Num);
                }

            }
        }

        #region 猫管家

        public static async Task<List<LeaseOrder>> GetOrderList(long mallId, List<LeaseOrderStatus> status, string orderNo, string mobile, int pageIndex = 1, int pageSize = 10)
        {
            return await leaseOrderRepository.GetListAsync(mallId, status, orderNo, mobile, pageIndex, pageSize);
        }

        public static async Task<PayLeaseItemInfoModel> GetPayLeaseItemInfo(long mallId, string orderNo)
        {
            var model = new PayLeaseItemInfoModel();
            var orderInfo = await leaseOrderRepository.GetAsync(d => d.OrderNo == orderNo);
            var leaseItemInfo = await leaseItemInfoRepository.GetAsync(d => d.ID == orderInfo.LID);
            var globalConfig = await leaseConfigRepository.GetAsync(d => d.MallID == mallId);
            var userBonus = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetBonusAsync(new BonusGetRequest
            {
                MallID = mallId,
                UserID = orderInfo.UID
            });
            if (userBonus.Code == 1)
                model.TotleBonus = userBonus.Data.TotleBonus;

            //根据订单用户卡级，查询对应所需使用费金额； 押金直接读取订单记录支付的押金 2022.4.15
            //var userInfo = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            //{
            //    MallID = mallId,
            //    UserID = orderInfo.UID
            //});
            ////根据卡级获取使用费使用费（这个方案有异议） 2022.4.15, 考虑到租借期间 卡级变更的情况导致后续租借服务无法正常处理，所以直接读取下单时候的相关费用；
            //decimal useMoney = leaseItemInfo.ServiceCharge.Money;
            //if (userBonus.Code == 1 && userInfo.Data.CardTypeID.HasValue && leaseItemInfo.ServiceCharge != null)
            //{
            //    if (leaseItemInfo.ServiceCharge.CardLevelMoneyList.Count > 0)
            //    {
            //        useMoney = (decimal)leaseItemInfo.ServiceCharge.CardLevelMoneyList[0].Money;
            //        //查询 卡级对应使用费
            //        foreach (var moneyInfo in leaseItemInfo.ServiceCharge.CardLevelMoneyList)
            //        {
            //            if (moneyInfo.CardID == userInfo.Data.CardTypeID.Value)
            //            {
            //                useMoney = (decimal)moneyInfo.Money;
            //            }
            //        }
            //    }
            //    else
            //    {
            //        useMoney = leaseItemInfo.ServiceCharge.Money;
            //    }
            //}
            model.ServiceCharge = orderInfo.ServiceCharge;// leaseItemInfo.ServiceCharge;//使用费直接读取订单记录支付的使用费 2022.4.15
            model.BonusExchange = globalConfig.BonusExchange;
            model.LID = leaseItemInfo.ID;
            model.UseEndTime = DateTime.Now;
            model.UseStartTime = orderInfo.LeaseTime.Value;
            model.UseTime = Convert.ToDecimal(Math.Round((model.UseEndTime - model.UseStartTime).TotalHours, 2));
            model.IsOpenBonusExchange = leaseItemInfo.IsOpenBonusExchange;
            model.Amount = orderInfo.Amount;// leaseItemInfo.Amount;//押金直接读取订单记录支付的押金 2022.4.15
            model.Num = orderInfo.Num;
            model.Status = orderInfo.Status;
            if (model.ServiceCharge.ServiceType == ServiceChargeEnum.Time)
            {
                model.UseTime = Convert.ToDecimal((model.UseEndTime - model.UseStartTime).TotalMinutes / 30.0);
                model.UseMoney = model.UseTime * model.ServiceCharge.Money;
                //model.UseMoney = model.UseTime * (decimal)useMoney;// model.ServiceCharge.Money;//使用费 2022.4.15，
            }
            else
            {
                model.UseMoney = model.ServiceCharge.Money;
                //model.UseMoney = (decimal)useMoney;// model.ServiceCharge.Money;//使用费 2022.4.15
            }
            //TODO::判断超时
            if (DateTime.Now > orderInfo.RemandLimitTime)
            {
                var b = Convert.ToDecimal((model.UseEndTime - orderInfo.RemandLimitTime.Value).TotalMinutes / 30.0);
                if (b <= 1M)
                    model.OverTime = decimal.Floor(b);
                else
                    model.OverTime = decimal.Ceiling(b);
                model.OverMoney = Math.Round(model.OverTime * leaseItemInfo.OverTimeMoney, 2);
                if (leaseItemInfo.OverTimeMoneyLimit.HasValue && model.OverMoney > leaseItemInfo.OverTimeMoneyLimit.Value)
                {
                    model.OverMoney = leaseItemInfo.OverTimeMoneyLimit.Value;
                }
                model.OverTime = model.OverTime / 2;
            }

            //model.AvailableMoney = Convert.ToDecimal(Convert.ToInt32(model.TotleBonus / model.BonusExchange));
            //model.AvailableBonus = Convert.ToDouble(model.AvailableMoney * model.BonusExchange);
            var totalMoney = model.UseMoney + model.OverMoney;
            if (model.BonusExchange > 0 && leaseItemInfo.IsOpenBonusExchange && totalMoney * model.BonusExchange > Convert.ToDecimal(model.TotleBonus))
            {
                model.AvailableBonus = Convert.ToInt32(model.TotleBonus / model.BonusExchange) * model.BonusExchange;
            }
            else if (model.BonusExchange > 0 && leaseItemInfo.IsOpenBonusExchange)
            {
                model.AvailableBonus = Math.Floor(Convert.ToDouble(totalMoney * model.BonusExchange));
            }
            model.TotalMoney = totalMoney;
            return model;

        }
        public static async Task<LeaseConfig> GetStockAddresses(long mallId)
        {
            var result = await leaseConfigRepository.GetAsync(mallId);
            return result;
        }
        public static async Task<List<StockAddress>> GetStockCount(long mallId, long id)
        {
            var itemInfo = await leaseItemInfoRepository.GetAsync(d => d.ID == id && d.MallID == mallId);
            if (itemInfo != null)
                return itemInfo.StockAddressList;
            else
                return null;
        }
        public static async Task LeaseByOrderNoAsync(LeaseOrder entity)
        {
            await leaseOrderRepository.LeaseByOrderNoAsync(entity);
        }
        public static async Task<Tuple<int, string>> ReduceStockCount(long mallId, long lid, string addressId)
        {
            var entity = await leaseItemInfoRepository.GetAsync(d => d.MallID == mallId && d.ID == lid);
            if (entity == null)
                return new Tuple<int, string>(0, "物品不存在");
            if (entity.StockAddressList == null)
                return new Tuple<int, string>(0, "库存地点不存在");
            var stock = entity.StockAddressList.FirstOrDefault(d => d.AddressId == addressId);
            if (stock == null || stock.Count <= 0)
                return new Tuple<int, string>(0, "库存不能为0");

            var filter = Builders<LeaseItemInfo>.Filter.Where(e => e.MallID == mallId && e.ID == lid)
                & Builders<LeaseItemInfo>.Filter.ElemMatch(
                    e => e.StockAddressList,
                    s => s.AddressId == addressId && s.Count >= 1);
            var update = LeaseItemInfoRepository.Update.Inc("StockAddressList.$.Count", -1);
            var result = await leaseItemInfoRepository.FindOneAndUpdateAsync(filter, update);
            if (result == null)
                return new Tuple<int, string>(0, "库存不能为0");
            return new Tuple<int, string>(1, "");
        }

        public static async Task<Tuple<int, string>> RefreshData(long mallId)
        {
            var config = await leaseConfigRepository.GetAsync(d => d.MallID == mallId);
            if (config == null)
                return Tuple.Create(0, "未查询到全局配置");
            var stockAddress = new StockAddress { Address = "服务台1" };
            if (config.AddressList == null || config.AddressList.Count <= 0)
            {
                config.AddressList = new List<StockAddress>();
                config.AddressList.Add(stockAddress);
                config = await leaseConfigRepository.FindOneAndUpdateAsync(d => d.ID == config.ID,
                LeaseConfigRepository.Update.Set(d => d.AddressList, config.AddressList));
                var litems = await leaseItemInfoRepository.GetListAsync(d => d.MallID == mallId);

                foreach (var item in litems)
                {
                    if (item.StockAddressList == null || item.StockAddressList.Count == 0)
                    {
                        var inventory = item.Inventory;
                        item.StockAddressList = new List<StockAddress>();
                        stockAddress.Count = inventory;
                        item.StockAddressList.Add(stockAddress);
                        item.ServiceCharge = new ServiceCharge { ServiceType = ServiceChargeEnum.Count, Money = 0 };
                        await leaseItemInfoRepository.UpdateOneAsync(d => d.ID == item.ID, LeaseItemInfoRepository.Update
                            .Set(a => a.StockAddressList, item.StockAddressList)
                            .Set(a => a.ServiceCharge, item.ServiceCharge)
                            );
                    }
                }
            }
            return Tuple.Create(1, "success");

        }
        public static async Task RemandByOrderNoAsync(LeaseOrder entity)
        {
            await leaseOrderRepository.RemandByOrderNoAsync(entity);
        }
        public static async Task LossItemAsync(LeaseOrder entity)
        {
            await leaseOrderRepository.LossItemAsync(entity);
        }
        public static async Task ChangeOrderStatus(LeaseOrder entity)
        {
            await leaseOrderRepository.ChangeStatusByOrderNoAsync(entity);
        }

        public static async Task OrderRefund(LeaseOrder entity)
        {
            await leaseOrderRepository.Refund(entity);
        }

        public static async Task OrderRefundSuccess(LeaseOrder entity)
        {
            await leaseOrderRepository.RefundSuccess(entity);
        }

        public static async Task OrderRefundFaild(LeaseOrder entity)
        {
            await leaseOrderRepository.RefundFaild(entity);
        }

        #endregion

        #region test refresh

        public static async Task RefreshBookStatistics(long mallId, long uid, int num, long lid)
        {
            if (mallId > 0 && uid > 0 && num > 0)
            {
                if (lid == 0)
                {
                    await bookStatisticsRepository.UpdateAllBookCount(mallId, uid, -num);
                }
                else
                {
                    await bookStatisticsRepository.UpdateBookCount(mallId, lid, uid, -num);
                }
            }
        }

        #endregion


        #region 查询当前地址 是否有未完结订单
        public static async Task<bool> CheckItemAddress(long mallID, long lid, string addressID)
        {
            var result = await leaseOrderRepository.GetListByAddressAsync(mallID, lid, addressID);
            if (result != null && result.Count > 0)
            {
                return true;
            }
            return false;
        }
        #endregion

        public static async Task<bool> BookStatisticsChangeCountAsync(long mid, string id, int count)
        {
            await bookStatisticsRepository.ChangeBookCount(mid, id, count);
            return true;
        }

    }

    public class PayLeaseItemInfoModel
    {
        public ServiceCharge ServiceCharge { get; set; }
        public decimal OverMoney { get; set; }
        public decimal UseMoney { get; set; }
        public decimal AvailableMoney { get; set; }
        public double AvailableBonus { get; set; }
        public bool IsOpenBonusExchange { get; set; }
        public int BonusExchange { get; set; }
        public LeaseOrderStatus Status { get; set; }
        /// <summary>
        /// 使用时间
        /// </summary>
        public decimal UseTime { get; set; }
        /// <summary>
        /// 超时时间
        /// </summary>
        public decimal OverTime { get; set; }
        public double TotleBonus { get; set; }
        public DateTime UseStartTime { get; set; }

        public DateTime UseEndTime { get; set; }
        public long LID { get; set; }
        public double Amount { get; set; }
        public int Num { get; set; }

        public decimal TotalMoney { get; set; }

    }
}
