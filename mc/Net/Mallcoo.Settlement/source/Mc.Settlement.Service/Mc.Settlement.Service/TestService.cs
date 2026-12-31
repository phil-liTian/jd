using MallCoo.Framework.MongoDB;
using Mc.Settlement.Repository.Implements;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Settlement.Service
{
    public class TestService
    {
        private readonly CashPoolingRepository _cashPoolingRepository;
        private readonly CashPoolingDetailRepository _cashPoolingDetailRepository;
        private readonly BusinessCashDetailRepository _businessCashDetailRepository;
        private readonly BusinessUseDetailRepository _businessUseDetailRepository;
        public TestService(CashPoolingRepository cashPoolingRepository, CashPoolingDetailRepository cashPoolingDetailRepository,
            BusinessCashDetailRepository businessCashDetailRepository, BusinessUseDetailRepository businessUseDetailRepository)
        {
            _cashPoolingRepository = cashPoolingRepository;
            _cashPoolingDetailRepository = cashPoolingDetailRepository;
            _businessCashDetailRepository = businessCashDetailRepository;
            _businessUseDetailRepository = businessUseDetailRepository;
        }
        public async Task RefreshCashPoolingMchNo()
        {
            var data = await _cashPoolingRepository.GetAsync(x => x.MchNo == null);
            if (data == null)
                return;
            long gtID = 0;
            long ltID = 1000;
            long inc = 0;
            bool isgo = true;
            long exeCount = 0;

            Console.WriteLine("RefreshCashPoolingMchNo Start :" + DateTime.Now);
            do
            {
                var rvRecordList = await _cashPoolingRepository.GetListAsync(t => t.ID > gtID && t.ID <= ltID && t.MchNo == null);
                if (rvRecordList == null || rvRecordList.Count == 0)
                {
                    var rvRecord = await _cashPoolingRepository.GetAsync(t => t.ID > ltID && t.MchNo == null, sortExp: t => t.ID, sortType: SortType.Ascending, includeFieldExp: t => new { t.ID });
                    if (rvRecord == null)
                    {
                        isgo = false;
                    }
                    else
                    {
                        gtID = rvRecord.ID - 1;
                        ltID = gtID + 1000;
                    }
                }
                else
                {
                    gtID = ltID;
                    ltID = ltID + 1000;
                    inc = rvRecordList.OrderBy(t => t.ID).LastOrDefault().ID;
                    exeCount += rvRecordList.Count;
                    foreach (var rv in rvRecordList)
                    {
                        await _cashPoolingRepository.UpdateOneAsync(x => x.ID == rv.ID, CashPoolingRepository.Update.Set("MchNo", "1273887201").Set("ChannelName", "猫酷微信支付默认服务商").Set("Channel", 8));
                    }
                    Console.WriteLine("RefreshCashPoolingMchNo：" + inc);
                }

            } while (isgo);
            Console.WriteLine("RefreshCashPoolingMchNo End ExeCount: " + exeCount);
        }
        public async Task RefreshCashPoolingDetailMchNo()
        {
            var data = await _cashPoolingDetailRepository.GetAsync(x => x.MchNo == null);
            if (data == null)
                return;
            long gtID = 0;
            long ltID = 1000;
            long inc = 0;
            bool isgo = true;
            long exeCount = 0;

            Console.WriteLine("RefreshCashPoolingDetailMchNo Start :" + DateTime.Now);
            do
            {
                var rvRecordList = await _cashPoolingDetailRepository.GetListAsync(t => t.ID > gtID && t.ID <= ltID && t.MchNo == null);
                if (rvRecordList == null || rvRecordList.Count == 0)
                {
                    var rvRecord = await _cashPoolingDetailRepository.GetAsync(t => t.ID > ltID && t.MchNo == null, sortExp: t => t.ID, sortType: SortType.Ascending, includeFieldExp: t => new { t.ID });
                    if (rvRecord == null)
                    {
                        isgo = false;
                    }
                    else
                    {
                        gtID = rvRecord.ID - 1;
                        ltID = gtID + 1000;
                    }
                }
                else
                {
                    gtID = ltID;
                    ltID = ltID + 1000;
                    inc = rvRecordList.OrderBy(t => t.ID).LastOrDefault().ID;
                    exeCount += rvRecordList.Count;
                    foreach (var rv in rvRecordList)
                    {
                        await _cashPoolingDetailRepository.UpdateOneAsync(x => x.ID == rv.ID, CashPoolingDetailRepository.Update.Set("MchNo", "1273887201").Set("ChannelName", "猫酷微信支付默认服务商").Set("Channel", 8));
                    }
                    Console.WriteLine("RefreshCashPoolingDetailMchNo：" + inc);
                }

            } while (isgo);
            Console.WriteLine("RefreshCashPoolingDetailMchNo End ExeCount: " + exeCount);
        }

        public async Task RefreshBusinessCashDetailMchNo()
        {
            var data = await _businessCashDetailRepository.GetAsync(x => x.MchNo == null);
            if (data == null)
                return;
            long gtID = 0;
            long ltID = 1000;
            long inc = 0;
            bool isgo = true;
            long exeCount = 0;

            Console.WriteLine("RefreshBusinessCashDetailMchNo Start :" + DateTime.Now);
            do
            {
                var rvRecordList = await _businessCashDetailRepository.GetListAsync(t => t.ID > gtID && t.ID <= ltID && t.MchNo == null);
                if (rvRecordList == null || rvRecordList.Count == 0)
                {
                    var rvRecord = await _businessCashDetailRepository.GetAsync(t => t.ID > ltID && t.MchNo == null, sortExp: t => t.ID, sortType: SortType.Ascending, includeFieldExp: t => new { t.ID });
                    if (rvRecord == null)
                    {
                        isgo = false;
                    }
                    else
                    {
                        gtID = rvRecord.ID - 1;
                        ltID = gtID + 1000;
                    }
                }
                else
                {
                    gtID = ltID;
                    ltID = ltID + 1000;
                    inc = rvRecordList.OrderBy(t => t.ID).LastOrDefault().ID;
                    exeCount += rvRecordList.Count;
                    foreach (var rv in rvRecordList)
                    {
                        await _businessCashDetailRepository.UpdateOneAsync(x => x.ID == rv.ID, BusinessCashDetailRepository.Update.Set("MchNo", "1273887201"));
                    }
                    Console.WriteLine("RefreshBusinessCashDetailMchNo：" + inc);
                }

            } while (isgo);
            Console.WriteLine("RefreshBusinessCashDetailMchNo End ExeCount: " + exeCount);
        }
        public async Task RefreshBusinessUseDetailMchNo()
        {
            var data = await _businessUseDetailRepository.GetAsync(x => x.MchNo == null);
            if (data == null)
                return;
            long gtID = 0;
            long ltID = 1000;
            long inc = 0;
            bool isgo = true;
            long exeCount = 0;

            Console.WriteLine("RefreshBusinessUseDetailMchNo Start :" + DateTime.Now);
            do
            {
                var rvRecordList = await _businessUseDetailRepository.GetListAsync(t => t.ID > gtID && t.ID <= ltID && t.MchNo == null);
                if (rvRecordList == null || rvRecordList.Count == 0)
                {
                    var rvRecord = await _businessUseDetailRepository.GetAsync(t => t.ID > ltID && t.MchNo == null, sortExp: t => t.ID, sortType: SortType.Ascending, includeFieldExp: t => new { t.ID });
                    if (rvRecord == null)
                    {
                        isgo = false;
                    }
                    else
                    {
                        gtID = rvRecord.ID - 1;
                        ltID = gtID + 1000;
                    }
                }
                else
                {
                    gtID = ltID;
                    ltID = ltID + 1000;
                    inc = rvRecordList.OrderBy(t => t.ID).LastOrDefault().ID;
                    exeCount += rvRecordList.Count;
                    foreach (var rv in rvRecordList)
                    {
                        await _businessUseDetailRepository.UpdateOneAsync(x => x.ID == rv.ID, BusinessUseDetailRepository.Update.Set("MchNo", "1273887201"));
                    }
                    Console.WriteLine("RefreshBusinessUseDetailMchNo：" + inc);
                }

            } while (isgo);
            Console.WriteLine("RefreshBusinessUseDetailMchNo End ExeCount: " + exeCount);
        }
    }
}
