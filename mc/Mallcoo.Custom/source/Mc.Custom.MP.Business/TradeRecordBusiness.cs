using Mc.Custom.Entity;
using Mc.Custom.Entity.YDYun;
using Mc.Custom.Enum;
using Mc.Custom.MP.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using Mc.Custom.Enum.XC;

namespace Mc.Custom.MP.Business
{
    /// <summary>
    /// 扫码记录
    /// </summary>
    public class TradeRecordBusiness
    {
        private static TradeRecordRepository tradeRecordRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<TradeRecordRepository>(); }
        }

        public static async Task<Tuple<long, List<TradeRecord>>> GetRecordList(long mallID, string CardNo, string Mobile, 
            DateTime? TimeStart, DateTime? TimeEnd, DateTime? CreateStart, DateTime? CreateEnd, string TicketNumber, string ShopName,
            int pageIndex, int pageSize,TradeRecordStatus? Status,string TradeNo)
        {
            var filter = TradeRecordRepository.Filter.Where(e => e.MallID == mallID);
            
            if (!string.IsNullOrEmpty(CardNo))
            {
                filter = TradeRecordRepository.Filter.And(filter, TradeRecordRepository.Filter.Where(e => e.CardNo.Contains(CardNo)));
            }
            if (!string.IsNullOrEmpty(Mobile))
            {
                filter = TradeRecordRepository.Filter.And(filter, TradeRecordRepository.Filter.Where(e => e.Mobile.Contains(Mobile)));
            }
            if (CreateStart.HasValue)
            {
                filter = TradeRecordRepository.Filter.And(filter, TradeRecordRepository.Filter.Where(e => e.CreateTime >= CreateStart));
            }
            if (CreateEnd.HasValue)
            {
                CreateEnd = CreateEnd.Value.AddDays(1);
                filter = TradeRecordRepository.Filter.And(filter, TradeRecordRepository.Filter.Where(e => e.CreateTime < CreateEnd));
            }

            if (TimeStart.HasValue)
            {
                filter = TradeRecordRepository.Filter.And(filter, TradeRecordRepository.Filter.Where(e => e.TradeTime >= TimeStart));
            }
            if (TimeEnd.HasValue)
            {
                TimeEnd = TimeEnd.Value.AddDays(1);
                filter = TradeRecordRepository.Filter.And(filter, TradeRecordRepository.Filter.Where(e => e.TradeTime < TimeEnd));
            }
            if (!string.IsNullOrEmpty(TicketNumber))
            {
                filter = TradeRecordRepository.Filter.And(filter, TradeRecordRepository.Filter.Where(e => e.TicketNumber.Contains(TicketNumber)));
            }
            if (!string.IsNullOrEmpty(ShopName))
            {
                filter = TradeRecordRepository.Filter.And(filter, TradeRecordRepository.Filter.Where(e => e.ShopName.Contains(ShopName)));
            }

            if (Status.HasValue)
            {
                filter = TradeRecordRepository.Filter.And(filter, TradeRecordRepository.Filter.Where(e => e.Status == Status));
            }
            if (!string.IsNullOrEmpty(TradeNo))
            {
                filter = TradeRecordRepository.Filter.And(filter, TradeRecordRepository.Filter.Where(e => e.TradeNo == TradeNo));
            }
            var count = await tradeRecordRepository.CountAsync(filter);
            var list = await tradeRecordRepository.GetListAsync(filter, sort: TradeRecordRepository.Sort.Descending(e => e.ID), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<TradeRecord>>(count, list);
        }
    }
}
