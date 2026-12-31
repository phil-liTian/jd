using Mc.Park.BaseRepository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    /// <summary>
    /// 停车发票仓储
    /// </summary>
    public class ParkFeeInvoiceRepo : ParkBaseRepository_Mongo<Mc.Park.Entity.ParkFeeInvoice, string>
    {
        /// <summary>
        /// 获取车费订单列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="status"></param>
        /// <param name="key"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="exportType"></param>
        /// <returns></returns>
        public async Task<List<Entity.ParkFeeInvoice>> GetList(long? mallID, DateTime? applyStartTime, DateTime? applyEndTime, DateTime? getStartTime, DateTime? getEndTime, bool? isGetInvoice, string keyword, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallID, applyStartTime, applyEndTime, getStartTime, getEndTime, isGetInvoice, keyword);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 获取车费订单列表Count
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="status"></param>
        /// <param name="key"></param>
        /// <param name="exportType"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallID, DateTime? applyStartTime, DateTime? applyEndTime, DateTime? getStartTime, DateTime? getEndTime, bool? isGetInvoice, string keyword)
        {
            var filter = GetFilter(mallID, applyStartTime, applyEndTime, getStartTime, getEndTime, isGetInvoice, keyword);
            long count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="status"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public FilterDefinition<Mc.Park.Entity.ParkFeeInvoice> GetFilter(long? mallID, DateTime? applyStartTime, DateTime? applyEndTime, DateTime? getStartTime, DateTime? getEndTime, bool? isGetInvoice, string keyword)
        {
            List<FilterDefinition<Entity.ParkFeeInvoice>> filterList = new List<FilterDefinition<Mc.Park.Entity.ParkFeeInvoice>>();

            if (mallID.HasValue)
            {
                filterList.Add(Filter.Where(x => x.MallID == mallID.Value));
            }

            if (applyStartTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime >= applyStartTime.Value));
            }
            if (applyEndTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime <= applyEndTime.Value.AddDays(1)));
            }

            if (getStartTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.GetInvoiceTime >= getStartTime.Value));
            }
            if (getEndTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.GetInvoiceTime <= getEndTime.Value.AddDays(1)));
            }

            if (isGetInvoice.HasValue)
            {
                filterList.Add(Filter.Where(x => x.IsGetInvoice == isGetInvoice.Value));
            }

            // 关键字（会员卡号，手机号，凭证码）
            if (!string.IsNullOrEmpty(keyword))
            {
                filterList.Add(Filter.Where(x => x.ApplicantCardNo.Contains(keyword) || x.ApplicantMobile.Contains(keyword) || x.VCode.Contains(keyword)));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        /// <summary>
        /// 根据停车场id和验证码获取记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="vcode"></param>
        /// <returns></returns>
        public async Task<Mc.Park.Entity.ParkFeeInvoice> GetByMallDAndVCode(long mallID, string vcode)
        {
            var filter = Filter.Where(p => p.MallID == mallID && p.VCode.Equals(vcode));
            return await GetAsync(filter, null, Sort.Descending(x => x.ID));
        }

        /// <summary>
        /// 根据订单编号获取记录
        /// </summary>
        /// <param name="OrderNo"></param>
        /// <returns></returns>
        public async Task<Mc.Park.Entity.ParkFeeInvoice> GetByOrderNo(string OrderNo)
        {
            var filter = Filter.Where(p => p.VCode == OrderNo);
            return await GetAsync(filter, null, Sort.Descending(x => x.ID));
        }
    }
}
