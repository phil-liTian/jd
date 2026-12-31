using Mallcoo.BzLog.AOP;
using Mc.Custom.Entity.CommonModel;
using Mc.Custom.Entity.Deposit;
using Mc.Custom.Enum.Deposit;
using Mc.Custom.MP.Repository;
using Mc.Custom.MP.Repository.Common;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class DepositBusiness
    {
        #region Desposit Config 
        private static DepositConfigRepository configRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<DepositConfigRepository>(); }
        }
        //DepositCouponOrder
        static DepositCouponOrderRepository _DepositCouponOrderRepo = MongoDB.Repository.RepositoryContainer.Resolve<DepositCouponOrderRepository>();

        static DepositShopRepository _DepositShopRepo = MongoDB.Repository.RepositoryContainer.Resolve<DepositShopRepository>();

        public static async Task<DepositConfig> GetConfig(long mallid)
        {
            return await configRepository.GetAsync(e => e.MallID == mallid);
        }

        public static async Task Update(DepositConfig configModel)
        {
            await configRepository.UpdateConfig(configModel.ID, configModel);
        }

        public static async Task Insert(DepositConfig model)
        {
            await configRepository.InsertAsync(model);
        }
        #endregion

        #region Deposit Member List
        private static DepositMemberInfoRepository memberInfoRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<DepositMemberInfoRepository>(); }
        }
        public static async Task<Tuple<long, List<DepositMember>>> GetMemberList(long mallid, string CardNo, DateTime? CardTimeStart, DateTime? CardTimeEnd, string Mobile, double? MoneyStart, double? MoneyEnd, string HadChild, int pageIndex = 1, int pageSize = 10)
        {

            var filter = DepositMemberInfoRepository.Filter.Where(e => e.MallID == mallid);

            if (!string.IsNullOrEmpty(CardNo))
            {
                filter = DepositMemberInfoRepository.Filter.And(filter, DepositMemberInfoRepository.Filter.Where(e => e.CardNo == CardNo));
            }
            if (CardTimeStart.HasValue)
            {
                filter = DepositMemberInfoRepository.Filter.And(filter, DepositMemberInfoRepository.Filter.Gte(e => e.OpenCardTime, CardTimeStart.Value));
            }
            if (CardTimeEnd.HasValue)
            {
                var endtime = CardTimeEnd.Value.AddDays(1).AddSeconds(-1);
                filter = DepositMemberInfoRepository.Filter.And(filter, DepositMemberInfoRepository.Filter.Lte(e => e.OpenCardTime, endtime));
            }
            if (!string.IsNullOrEmpty(Mobile))
            {
                filter = DepositMemberInfoRepository.Filter.And(filter, DepositMemberInfoRepository.Filter.Where(e => e.Mobile == Mobile));
            }
            if (MoneyStart.HasValue)
            {
                filter = DepositMemberInfoRepository.Filter.And(filter, DepositMemberInfoRepository.Filter.Where(e => e.Balance >= MoneyStart));
            }
            if (MoneyEnd.HasValue)
            {
                filter = DepositMemberInfoRepository.Filter.And(filter, DepositMemberInfoRepository.Filter.Where(e => e.Balance <= MoneyEnd));
            }
            if (!string.IsNullOrEmpty(HadChild))
            {
                var hasChild = int.Parse(HadChild);
                if (hasChild >= 1)
                {//有孩子，多个
                    filter = DepositMemberInfoRepository.Filter.And(filter, DepositMemberInfoRepository.Filter.Where(e => e.HadChild >= hasChild));

                }
                else
                {
                    filter = DepositMemberInfoRepository.Filter.And(filter, DepositMemberInfoRepository.Filter.Where(e => e.HadChild == hasChild));
                }
            }

            var sort = DepositMemberInfoRepository.Sort.Descending(e => e.ID);

            if (pageIndex == 0)
            {
                var allList = await memberInfoRepository.GetListAsync(filter, sort: sort);
                return new Tuple<long, List<DepositMember>>(0, allList);
            }

            var list = await memberInfoRepository.GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            var count = await memberInfoRepository.CountAsync(filter);

            return new Tuple<long, List<DepositMember>>(count, list);

        }
        public static async Task<DepositMember> GetMemberInfo(long mallid, string vipcode)
        {
            return await memberInfoRepository.GetAsync(e => e.MallID == mallid && e.CardNo == vipcode);
        }
        public static async Task<DepositMember> GetMemberInfoByID(long mallid, long ID)
        {
            return await memberInfoRepository.GetAsync(e => e.MallID == mallid && e.ID == ID);
        }

        #endregion

        #region Deposit Pay List 
        private static DepositPayListRepository payListRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<DepositPayListRepository>(); }
        }
        public static async Task<Tuple<long, List<DepositPay>>> GetPayList(long mallid, string CardNo, string OrderNo, string Mobile, double? MoneyStart, double? MoneyEnd, DateTime? TimeStart, DateTime? TimeEnd, DepositPayStatus? Status, DepositPayType? PayType, int? PayChannel, int pageIndex = 1, int pageSize = 10)
        {
            var filter = DepositPayListRepository.Filter.Where(e => e.MallID == mallid);

            if (!string.IsNullOrEmpty(CardNo))
            {
                filter = DepositPayListRepository.Filter.And(filter, DepositPayListRepository.Filter.Where(e => e.CardNo == CardNo));
            }

            if (!string.IsNullOrEmpty(OrderNo))
            {
                filter = DepositPayListRepository.Filter.And(filter, DepositPayListRepository.Filter.Where(e => e.OrderNo == OrderNo));
            }
            if (!string.IsNullOrEmpty(Mobile))
            {
                filter = DepositPayListRepository.Filter.And(filter, DepositPayListRepository.Filter.Where(e => e.Mobile == Mobile));
            }
            if (Status.HasValue)
            {
                filter = DepositPayListRepository.Filter.And(filter, DepositPayListRepository.Filter.Where(e => e.Status == Status));
            }
            if (PayType.HasValue)
            {
                filter = DepositPayListRepository.Filter.And(filter, DepositPayListRepository.Filter.Where(e => e.PayType == PayType));
            }
            if (PayChannel.HasValue)
            {
                if (PayChannel == 2)
                {
                    filter = DepositPayListRepository.Filter.And(filter, DepositPayListRepository.Filter.Where(e => e.PayChannel == Mall.Enum.PayType.AliAppPay || e.PayChannel == Mall.Enum.PayType.AliJsPay || e.PayChannel == Mall.Enum.PayType.AliNoSec || e.PayChannel == Mall.Enum.PayType.AliPay || e.PayChannel == Mall.Enum.PayType.AliPayWap || e.PayChannel == Mall.Enum.PayType.AliWapPay));
                }
                else
                {
                    filter = DepositPayListRepository.Filter.And(filter, DepositPayListRepository.Filter.Where(e => e.PayChannel == Mall.Enum.PayType.WeixinPay || e.PayChannel == Mall.Enum.PayType.MpPay || e.PayChannel == Mall.Enum.PayType.WftWx || e.PayChannel == Mall.Enum.PayType.WxNoSec || e.PayChannel == Mall.Enum.PayType.WxMin));
                }
            }
            if (MoneyStart.HasValue)
            {
                filter = DepositPayListRepository.Filter.And(filter, DepositPayListRepository.Filter.Where(e => e.PayMoney >= MoneyStart));
            }
            if (MoneyEnd.HasValue)
            {
                filter = DepositPayListRepository.Filter.And(filter, DepositPayListRepository.Filter.Where(e => e.PayMoney <= MoneyEnd));
            }
            if (TimeStart.HasValue)
            {
                filter = DepositPayListRepository.Filter.And(filter, DepositPayListRepository.Filter.Gte(e => e.CreateTime, TimeStart.Value));
            }
            if (TimeEnd.HasValue)
            {
                var endtime = TimeEnd.Value.AddDays(1).AddSeconds(-1);
                filter = DepositPayListRepository.Filter.And(filter, DepositPayListRepository.Filter.Lte(e => e.CreateTime, endtime));
            }

            var sort = DepositPayListRepository.Sort.Descending(e => e.ID);

            if (pageIndex == 0)
            {
                var allList = await payListRepository.GetListAsync(filter, sort: sort);
                return new Tuple<long, List<DepositPay>>(0, allList);
            }

            var list = await payListRepository.GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            var count = await payListRepository.CountAsync(filter);

            return new Tuple<long, List<DepositPay>>(count, list);
        }

        public static async Task<DepositPay> GetPayOrder(long mallid, string OrderNo)
        {
            return await payListRepository.GetAsync(DepositPayListRepository.Filter.Where(o => o.MallID == mallid && o.OrderNo == OrderNo));
        }

        public static async Task<DepositPay> UpdatePayOrder(long mallid, string OrderNo, DepositPayStatus status)
        {
            return await payListRepository.FindOneAndUpdateAsync(DepositPayListRepository.Filter.Where(o => o.MallID == mallid && o.OrderNo == OrderNo), DepositPayListRepository.Update.Set(e => e.Status, status));
        }

        #endregion

        #region   Deposit RedEnvelope List
        private static DepositRedEnvelopePayRepository depositRedEnvelopePayRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<DepositRedEnvelopePayRepository>(); }
        }
        /// <summary>
        /// 获取列表
        /// pageindex==0表示不分页
        /// </summary>
        public static async Task<Tuple<List<DepositRedEnvelopePay>, long>> GetRedEnvelopePayList(long MallID, string CardNo, string OrderNo, string Mobile, double? MoneyStart, double? MoneyEnd, DateTime? TimeStart, DateTime? TimeEnd, DepositRedEnvelopePayStatus? Status, int? PayChannel, string RedEnvelopeID, int pageIndex, int pageSize)
        {
            var filter = DepositRedEnvelopePayRepository.Filter.Where(x => x.MallID == MallID);
            if (!string.IsNullOrEmpty(CardNo))
            {
                filter = DepositRedEnvelopePayRepository.Filter.And(DepositRedEnvelopePayRepository.Filter.Where(x => x.CardNo == CardNo), filter);
            }
            if (!string.IsNullOrEmpty(OrderNo))
            {
                filter = DepositRedEnvelopePayRepository.Filter.And(DepositRedEnvelopePayRepository.Filter.Where(x => x.OrderNo == OrderNo), filter);
            }
            if (!string.IsNullOrEmpty(Mobile))
            {
                filter = DepositRedEnvelopePayRepository.Filter.And(DepositRedEnvelopePayRepository.Filter.Where(x => x.Mobile == Mobile), filter);
            }
            if (MoneyStart.HasValue)
            {
                filter = DepositRedEnvelopePayRepository.Filter.And(filter, DepositRedEnvelopePayRepository.Filter.Where(e => e.PayMoney >= MoneyStart));
            }
            if (MoneyEnd.HasValue)
            {
                filter = DepositRedEnvelopePayRepository.Filter.And(filter, DepositRedEnvelopePayRepository.Filter.Where(e => e.PayMoney <= MoneyEnd));
            }
            if (TimeStart.HasValue)
            {
                filter = DepositRedEnvelopePayRepository.Filter.And(filter, DepositRedEnvelopePayRepository.Filter.Gte(e => e.CreateTime, TimeStart.Value));
            }
            if (TimeEnd.HasValue)
            {
                var endtime = TimeEnd.Value.AddDays(1).AddSeconds(-1);
                filter = DepositRedEnvelopePayRepository.Filter.And(filter, DepositRedEnvelopePayRepository.Filter.Lte(e => e.CreateTime, endtime));
            }
            if (Status.HasValue)
            {
                filter = DepositRedEnvelopePayRepository.Filter.And(filter, DepositRedEnvelopePayRepository.Filter.Where(x => x.Status == Status));
            }
            if (PayChannel.HasValue)
            {
                if (PayChannel == 2)
                {
                    filter = DepositRedEnvelopePayRepository.Filter.And(filter, DepositRedEnvelopePayRepository.Filter.Where(e => e.PayChannel == Mall.Enum.PayType.AliAppPay || e.PayChannel == Mall.Enum.PayType.AliJsPay || e.PayChannel == Mall.Enum.PayType.AliNoSec || e.PayChannel == Mall.Enum.PayType.AliPay || e.PayChannel == Mall.Enum.PayType.AliPayWap || e.PayChannel == Mall.Enum.PayType.AliWapPay));
                }
                else
                {
                    filter = DepositRedEnvelopePayRepository.Filter.And(filter, DepositRedEnvelopePayRepository.Filter.Where(e => e.PayChannel == Mall.Enum.PayType.WeixinPay || e.PayChannel == Mall.Enum.PayType.MpPay || e.PayChannel == Mall.Enum.PayType.WftWx || e.PayChannel == Mall.Enum.PayType.WxNoSec || e.PayChannel == Mall.Enum.PayType.WxMin));
                }
            }
            if (!string.IsNullOrEmpty(RedEnvelopeID))
            {
                filter = DepositRedEnvelopePayRepository.Filter.And(filter, DepositRedEnvelopePayRepository.Filter.Where(x => x.RedEnvelopeID == RedEnvelopeID));
            }
            var sort = DepositRedEnvelopePayRepository.Sort.Descending(e => e.ID);

            if (pageIndex == 0)
            {
                var allList = await depositRedEnvelopePayRepository.GetListAsync(filter, sort: sort);
                return new Tuple<List<DepositRedEnvelopePay>, long>(allList, 0);
            }
            return await depositRedEnvelopePayRepository.TupleList(filter, sort, pageIndex, pageSize);
        }
        /// <summary>
        /// 获取红包充值详情
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="OrderNo"></param>
        /// <returns></returns>
        public static async Task<DepositRedEnvelopePay> GetRedEnvelopePayOrder(long mallid, string OrderNo)
        {
            return await depositRedEnvelopePayRepository.GetAsync(DepositRedEnvelopePayRepository.Filter.Where(o => o.MallID == mallid && o.OrderNo == OrderNo));
        }
        #endregion


        #region【park1903】【储值卡业务+券核销】

        public static async Task<Tuple<List<DepositCouponOrder>, long>> GetOrderListAsync(long mallId, DepositCouponOrderStatus? status, string cardNo, string mobile, string shopName, string couponID, string orderNo, DateTime? payTimeStart, DateTime? payTimeEnd, int pageIndex = 1, int pageSize = 10)
        {
            var filter = DepositCouponOrderRepository.Filter.Where(d => d.MallID == mallId);
            if (status.HasValue)
            {
                if (status.Value == DepositCouponOrderStatus.Success)
                {
                    filter = DepositCouponOrderRepository.Filter.And(filter, DepositCouponOrderRepository.Filter.Where(d => d.OrderStatus == status));
                }
                else
                {
                    filter = DepositCouponOrderRepository.Filter.And(filter, DepositCouponOrderRepository.Filter.Where(d => d.OrderStatus != DepositCouponOrderStatus.Success));
                }
            }
            if (!string.IsNullOrEmpty(mobile))
                filter = DepositCouponOrderRepository.Filter.And(filter, DepositCouponOrderRepository.Filter.Where(d => d.Mobile == mobile));
            if (!string.IsNullOrEmpty(cardNo))
                filter = DepositCouponOrderRepository.Filter.And(filter, DepositCouponOrderRepository.Filter.Where(d => d.CardNo == cardNo));
            if (!string.IsNullOrEmpty(orderNo))
                filter = DepositCouponOrderRepository.Filter.And(filter, DepositCouponOrderRepository.Filter.Where(d => d.OrderNo == orderNo));
            if (!string.IsNullOrEmpty(shopName))
                filter = DepositCouponOrderRepository.Filter.And(filter, DepositCouponOrderRepository.Filter.Where(d => d.ShopName.Contains(shopName)));
            if (!string.IsNullOrEmpty(couponID))
                filter = DepositCouponOrderRepository.Filter.And(filter, DepositCouponOrderRepository.Filter.Where(d => d.CouponID == long.Parse(couponID)));
            if (payTimeStart.HasValue && payTimeEnd.HasValue)
                filter = DepositCouponOrderRepository.Filter.And(filter, DepositCouponOrderRepository.Filter.Where(d => d.CreateTime >= payTimeStart && d.CreateTime <= payTimeEnd));
            var sort = DepositCouponOrderRepository.Sort.Descending(o => o.ID);
            var count = await _DepositCouponOrderRepo.CountAsync(filter);
            if (pageIndex == 0)
            {
                var allList = await _DepositCouponOrderRepo.GetListAsync(filter, sort: sort);
                return new Tuple<List<DepositCouponOrder>, long>(allList, count);
            }
            var data = await _DepositCouponOrderRepo.GetListAsync(filter, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<DepositCouponOrder>, long>(data, count);

        }
        public static async Task<DepositCouponOrder> GetOrderAsync(long mallId, string orderNo)
        {
            var filter = DepositCouponOrderRepository.Filter.Where(d => d.MallID == mallId && d.OrderNo == orderNo);
            return await _DepositCouponOrderRepo.GetAsync(filter);
        }


        public static async Task<Tuple<List<DepositShop>, long>> GetShopListAsync(long mallId, string shopName, int pageIndex = 1, int pageSize = 10)
        {
            var filter = DepositShopRepository.Filter.Where(d => d.MallID == mallId && d.IsDel == false);
            if (!string.IsNullOrEmpty(shopName))
                filter = DepositShopRepository.Filter.And(filter, DepositShopRepository.Filter.Where(d => d.ShopName.Contains(shopName)));

            var sort = DepositShopRepository.Sort.Descending(o => o.ID);
            var count = await _DepositShopRepo.CountAsync(filter);
            if (pageIndex == 0)
            {
                var allList = await _DepositShopRepo.GetListAsync(filter, sort: sort);
                return new Tuple<List<DepositShop>, long>(allList, count);
            }
            var data = await _DepositShopRepo.GetListAsync(filter, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<DepositShop>, long>(data, count);

        }


        public static async Task DelShop(long modelID)
        {
            var updateFilter = DepositShopRepository.Update
            .Set(d => d.IsDel, true);
            await _DepositShopRepo.UpdateOneAsync(e => e.ID == modelID, updateFilter);
        }

        public static async Task InsertShop(DepositShop model)
        {
            await _DepositShopRepo.InsertAsync(model);
        }

        #endregion

        #region 储值卡金额兑换积分
        private static DepositExchangeConfigRepository exchangeConfigRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<DepositExchangeConfigRepository>(); }
        }
        private static DepositExchangeOrderRepository exchangeOrderRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<DepositExchangeOrderRepository>(); }
        }
        private static CommonOrderLogRepository orderLogRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<CommonOrderLogRepository>(); }
        }

        

        public static async Task<DepositExchangeConfig> GetExchangeConfig(long mallid)
        {
            return await exchangeConfigRepository.GetAsync(e => e.MallID == mallid);
        }

        public static async Task<(bool, string)> SaveExchangeConfig(DepositExchangeConfig entity)
        {
            try
            {
                await exchangeConfigRepository.UpdateExchangeConfig(entity.ID, entity);

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
        public static async Task InsertExchangeConfig(DepositExchangeConfig model)
        {
            await exchangeConfigRepository.InsertAsync(model);
        }

        public static async Task<Tuple<List<DepositExchangeOrder>, long>> GetExchangeListAsync(long MallID, string OrderNo, long? UserID, DateTime? TimeStart, DateTime? TimeEnd, DepositExchangeOrderStatus? Status, int pageIndex, int pageSize)
        {
            var filter = DepositExchangeOrderRepository.Filter.Where(d => d.MallID == MallID);
            if (UserID.HasValue)
            {
                filter = DepositExchangeOrderRepository.Filter.And(DepositExchangeOrderRepository.Filter.Where(x => x.UID == UserID), filter);
            }
            if (!string.IsNullOrEmpty(OrderNo))
            {
                filter = DepositExchangeOrderRepository.Filter.And(DepositExchangeOrderRepository.Filter.Where(x => x.OrderNo == OrderNo), filter);
            }
            if (TimeStart.HasValue)
            {
                filter = DepositExchangeOrderRepository.Filter.And(filter, DepositExchangeOrderRepository.Filter.Gte(e => e.CreateTime, TimeStart.Value));
            }
            if (TimeEnd.HasValue)
            {
                var endtime = TimeEnd.Value.AddDays(1).AddSeconds(-1);
                filter = DepositExchangeOrderRepository.Filter.And(filter, DepositExchangeOrderRepository.Filter.Lte(e => e.CreateTime, endtime));
            }
            if (Status.HasValue)
            {
                filter = DepositExchangeOrderRepository.Filter.And(filter, DepositExchangeOrderRepository.Filter.Where(x => x.OrderStatus == Status));
            }

            var sort = DepositExchangeOrderRepository.Sort.Descending(o => o.ID);
            var count = await exchangeOrderRepository.CountAsync(filter);
            if (pageIndex == 0)
            {
                var allList = await exchangeOrderRepository.GetListAsync(filter, sort: sort);
                return new Tuple<List<DepositExchangeOrder>, long>(allList, count);
            }
            var data = await exchangeOrderRepository.GetListAsync(filter, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<DepositExchangeOrder>, long>(data, count);

        }

        public static async Task<List<CommonOrderLog>> GetExchangeOrderLogAsync(long mallId, string orderNo)
        {
            var filter = CommonOrderLogRepository.Filter.Where(d => d.MallID == mallId && d.OrderNo == orderNo);
            return await orderLogRepository.GetListAsync(filter);
        }

        public static async Task<DepositExchangeOrder> GetExchangeOrderAsync(long mallId, string orderNo)
        {
            var filter = DepositExchangeOrderRepository.Filter.Where(d => d.MallID == mallId && d.OrderNo == orderNo);
            return await exchangeOrderRepository.GetAsync(filter);
        }

        public static async Task InsertExchangeOrderLog(CommonOrderLog model)
        {
            await orderLogRepository.InsertAsync(model);
        }


        public static async Task<DepositExchangeOrder> UpdateExchangeOrder(long mallid, string OrderNo, DepositExchangeOrderStatus status)
        {
            return await exchangeOrderRepository.FindOneAndUpdateAsync(DepositExchangeOrderRepository.Filter.Where(o => o.MallID == mallid && o.OrderNo == OrderNo), DepositExchangeOrderRepository.Update
                .Set(e => e.OrderStatus, status)
                .Set(e => e.UpdateTime, DateTime.Now));
        }

        #endregion  储值卡金额兑换积分
    }
}
