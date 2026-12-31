using Mc.Custom.Entity.HT;
using Mc.Custom.Enum.HT;
using Mc.Custom.MP.Repository.HTang;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class HTangBusiness
    {
        private static HTRechargeLogsRepository _hTRechargeLogs
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<HTRechargeLogsRepository>(); }
        }

        public static async Task<Tuple<long, List<HTRechargeLogs>>> GetPayList(long mallid, string CardNo, string OrderNo, string Mobile, double? MoneyStart, double? MoneyEnd, DateTime? TimeStart, DateTime? TimeEnd, HTRechargeStatus? Status, int? PayChannel, int pageIndex = 1, int pageSize = 10)
        {

            var filter = HTRechargeLogsRepository.Filter.Where(e => e.MallID == mallid);

            if (!string.IsNullOrEmpty(CardNo))
            {
                filter = HTRechargeLogsRepository.Filter.And(filter, HTRechargeLogsRepository.Filter.Where(e => e.CardNo == CardNo));
            }

            if (!string.IsNullOrEmpty(OrderNo))
            {
                filter = HTRechargeLogsRepository.Filter.And(filter, HTRechargeLogsRepository.Filter.Where(e => e.OrderNo == OrderNo));
            }
            if (!string.IsNullOrEmpty(Mobile))
            {
                filter = HTRechargeLogsRepository.Filter.And(filter, HTRechargeLogsRepository.Filter.Where(e => e.Mobile == Mobile));
            }
            if (Status.HasValue)
            {
                filter = HTRechargeLogsRepository.Filter.And(filter, HTRechargeLogsRepository.Filter.Where(e => e.Status == Status));
            }
            if (PayChannel.HasValue)
            {
                if (PayChannel == 2)
                {
                    filter = HTRechargeLogsRepository.Filter.And(filter, HTRechargeLogsRepository.Filter.Where(e => e.PayChannel == Mall.Enum.PayType.AliAppPay || e.PayChannel == Mall.Enum.PayType.AliJsPay || e.PayChannel == Mall.Enum.PayType.AliNoSec || e.PayChannel == Mall.Enum.PayType.AliPay || e.PayChannel == Mall.Enum.PayType.AliPayWap || e.PayChannel == Mall.Enum.PayType.AliWapPay));
                }
                else
                {
                    filter = HTRechargeLogsRepository.Filter.And(filter, HTRechargeLogsRepository.Filter.Where(e => e.PayChannel == Mall.Enum.PayType.WeixinPay || e.PayChannel == Mall.Enum.PayType.MpPay || e.PayChannel == Mall.Enum.PayType.WftWx || e.PayChannel == Mall.Enum.PayType.WxNoSec || e.PayChannel == Mall.Enum.PayType.WxMin));
                }
            }
            if (MoneyStart.HasValue)
            {
                filter = HTRechargeLogsRepository.Filter.And(filter, HTRechargeLogsRepository.Filter.Where(e => e.Amount >= MoneyStart));
            }
            if (MoneyEnd.HasValue)
            {
                filter = HTRechargeLogsRepository.Filter.And(filter, HTRechargeLogsRepository.Filter.Where(e => e.Amount <= MoneyEnd));
            }
            if (TimeStart.HasValue)
            {
                filter = HTRechargeLogsRepository.Filter.And(filter, HTRechargeLogsRepository.Filter.Gte(e => e.PayTime, TimeStart.Value));
            }
            if (TimeEnd.HasValue)
            {
                var endtime = TimeEnd.Value.AddDays(1).AddSeconds(-1);
                filter = HTRechargeLogsRepository.Filter.And(filter, HTRechargeLogsRepository.Filter.Lte(e => e.PayTime, endtime));
            }

            var sort = HTRechargeLogsRepository.Sort.Descending(e => e.ID);

            if (pageIndex == 0)
            {
                var allList = await _hTRechargeLogs.GetListAsync(filter, sort: sort);
                return new Tuple<long, List<HTRechargeLogs>>(0, allList);
            }

            var list = await _hTRechargeLogs.GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            var count = await _hTRechargeLogs.CountAsync(filter);

            return new Tuple<long, List<HTRechargeLogs>>(count, list);
        }

        public static async Task<HTRechargeLogs> GetPayOrder(long mallid, string OrderNo)
        {
            return await _hTRechargeLogs.GetAsync(HTRechargeLogsRepository.Filter.Where(o => o.MallID == mallid && o.OrderNo == OrderNo));
        }

        public static async Task<HTRechargeLogs> UpdatePayOrder(long mallid, string OrderNo, HTRechargeStatus status)
        {
            var logs = await _hTRechargeLogs.GetAsync(e => e.OrderNo == OrderNo && e.MallID == mallid);
            string desc = string.Format("业务系统 ---> 充值成功，订单状态变更为:充值成功 --->手动修改状态。");
            logs.Logs.Add(new OrderLogs()
            {
                Operation = desc,
                CreateTime = DateTime.Now,
            });

            return await _hTRechargeLogs.FindOneAndUpdateAsync(HTRechargeLogsRepository.Filter.Where(o => o.MallID == mallid && o.OrderNo == OrderNo), HTRechargeLogsRepository.Update.Set(e => e.Status, status).Set(e => e.Logs, logs.Logs));

        }
    }
}
