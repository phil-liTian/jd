using Mc.CardVoucher.Enum;
using Mc.Coupon.API.ClientCode;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Gift.Entity;
using Mc.Gift.Enum;
using Mc.Gift.MP.Repository;
using MongoDB.Driver;
using MongoDB.Repository;
using Quartz;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Gift.GiftService
{
    /// <summary>
    /// 券统计服务
    /// </summary>
    public class CouponTj
    {
        private  GiftInfoRepo giftInfoRepo = RepositoryContainer.Resolve<GiftInfoRepo>();
        private  GiftOrderRepo giftOrderRepo = RepositoryContainer.Resolve<GiftOrderRepo>();
        private  GiftExchangeRecordRepo recordRepo = RepositoryContainer.Resolve<GiftExchangeRecordRepo>();
        private  GiftExchangeRecordLogRepo recordLogRepo = RepositoryContainer.Resolve<GiftExchangeRecordLogRepo>();

        public async Task NotSendCoupon() {
            // 写入文本
            var sw = new StreamWriter(@"d:\tjdyc20171222.txt");
            var filter = GiftExchangeRecordRepo.Filter.Where(e => e.MallID == 10023 && (e.GiftID == 5629 || e.GiftID == 5628) && e.Status == OrderRecordStatus.ExchangeSuccess);
            filter = GiftExchangeRecordRepo.Filter.And(filter, GiftExchangeRecordRepo.Filter.Where(e=>e.CreateTime>=DateTime.Today.AddDays(-5)&& e.CreateTime <= DateTime.Today.AddDays(-2)));
            var recordList = await recordRepo.GetListAsync(filter);
            sw.WriteLine($"开始");
            Console.WriteLine("开始");
            var index = 0;
            foreach (var record in recordList)
            {
                var logList = await recordLogRepo.GetListAsync(e=>e.RecordID == record.ID);
                if (logList == null || logList.Count == 0)
                {
                    Console.WriteLine($"{record.CreateTime.ToString("yyyyMMdd")}-{record.Mobile}-{record.GiftName}-{record.Bonus}-{record.ID}");
                    //log.Error($"{record.Mobile}-{record.GiftName}-{record.Bonus}-{record.ID}");
                    sw.WriteLine($"{record.CreateTime.ToString("yyyyMMdd")}-{record.Mobile}-{record.GiftName}-{record.Bonus}-{record.ID}");
                }
                index++;
                Console.WriteLine("-----" + index);
            }
            Console.WriteLine("结束");
            sw.WriteLine($"结束"); var 
            sw.Close();
        }
    }
}
