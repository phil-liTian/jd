using Mc.Mall.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 秒杀活动
    /// </summary>
    public class SeckillRepository : ShoppingMallBaseLogRepository_Mongo<Seckill, long>
    {
        private FilterDefinition<Seckill> GetFilter(long mallId, long shopId, SeckillClassify classify, string name, DateTime? activityDate, SeckillType type = SeckillType.TimePeriod, int actStatus = 0)
        {
            var filterList = new List<FilterDefinition<Seckill>>();
            filterList.Add(Filter.Where(x => x.MallID == mallId && x.Status == Status.Normal && x.ActivityType == type &&x.Classify==classify));
            if (shopId > 0) {
                filterList.Add(Filter.Where(t => t.ShopID == shopId));
            }
            if (!string.IsNullOrEmpty(name))
            {
                filterList.Add(Filter.Where(t => t.Name.Contains(name)));
            }

            if (activityDate.HasValue)
            {
                filterList.Add(Filter.Where(t => t.ActivityDate == activityDate));
            }
            if (actStatus == 1)//已上线
            {
                filterList.Add(Filter.Where(t => t.IsOnline));
            }
            else if (actStatus == 2) //待审核
            {
                filterList.Add(Filter.Where(t => !t.IsOnline &&t.AuditStatus==AuditStatusEnum.UnAudit));
            }else if (actStatus == 3) //已下线
            {
                filterList.Add(Filter.Where(t => !t.IsOnline &&t.AuditStatus==AuditStatusEnum.None));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        public List<Seckill> GetList(long mallId,long shopId, SeckillClassify classify, string name, DateTime? activityDate, SeckillType type = SeckillType.TimePeriod,int actStatus=0, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId, shopId, classify, name, activityDate, type, actStatus);
            var sort=Sort.Combine(new List<SortDefinition<Seckill>> {
                         Sort.Descending(t=>t.Rank),
                        Sort.Descending(t=>t.CreateTime) });
            return this.GetPageList(filter, pageIndex, pageSize, sort);
        }

        public long GetCount(long mallId, long shopId, SeckillClassify classify, string name, DateTime? activityDate, int actStatus = 0, SeckillType type = SeckillType.TimePeriod)
        {
            var filter = GetFilter(mallId, shopId, classify, name, activityDate, type,actStatus);
            return this.Count(filter);
        }

        /// <summary>
        /// 是否已存在同时段sku（排除指定秒杀）
        /// </summary>
        /// <param name="ID">排除指定秒杀id</param>
        /// <returns>返回已存在的specIDs</returns>
        public List<long> GetDuplicateSpecIDsByPeriod(long ID, long mallID, DateTime beginTime, DateTime endTime, List<long> specIDs)
        {

            var filterList = new List<FilterDefinition<Seckill>>();
            filterList.Add(Filter.Where(x => x.MallID == mallID && x.Status == Status.Normal));
            if (ID > 0)
            {
                filterList.Add(Filter.Where(t => t.ID != ID));
            }
            //filterList.Add(Filter.Where(t => t.BeginTime == beginTime && t.EndTime == endTime));
            filterList.Add(Filter.Where(x =>
            (beginTime <= x.BeginTime && x.BeginTime <= endTime) ||
            (x.EndTime >= beginTime && x.EndTime <= endTime) ||
             (beginTime >= x.BeginTime && beginTime <= x.EndTime) || (endTime >= x.BeginTime && endTime <= x.EndTime)
            ));
            filterList.Add(Filter.ElemMatch(t => t.Items, s => specIDs.Contains(s.SpecID)));
            var filter = Filter.And(filterList);

            var list = GetList(filter);
            var existSpecIds = list.SelectMany(t => t.Items.Select(s => s.SpecID)).Where(t => specIDs.Contains(t)).Distinct().ToList();
            return existSpecIds;
        }

        /// <summary>
        /// 获取活动时间重叠的活动下的所有PropertyValueIds集合
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="sTime"></param>
        /// <param name="eTime"></param>
        /// <returns></returns>
        public List<string> GetJoinedProductIds(long mallID, DateTime sTime, DateTime eTime)
        {
            var filterList = new List<FilterDefinition<Seckill>>();
            filterList.Add(Filter.Where(x => x.MallID == mallID && x.Status == Status.Normal));
            filterList.Add(Filter.Where(x =>
            (sTime<=x.BeginTime && x.BeginTime<=eTime) ||
            (x.EndTime >= sTime && x.EndTime <= eTime) ||
             (sTime >= x.BeginTime && sTime <= x.EndTime) ||(eTime >= x.BeginTime && eTime <= x.EndTime)
            ));
            var filter = Filter.And(filterList);
            var project = Projection.Include(x => x.Items);
            var list = GetList(filter, project);
            return list.SelectMany(x => x.Items).Select(x => x.PropertyValueIds).ToList();
        }

        /// <summary>
        /// 商户活动审核
        /// </summary>
        /// <param name="id"></param>
        /// <param name="isPass"></param>
        /// <param name="rejectReason"></param>
        /// <param name="uid"></param>
        /// <param name="userName"></param>
        public void UpdateAuditStatus(long id, bool isPass, string rejectReason,long uid,string userName)
        {
            var filter = Filter.Where(x => x.ID == id);
            var auditStatus = AuditStatusEnum.Pass;
            var isOnline = true;
            if (!isPass) {
                auditStatus = AuditStatusEnum.Reject;
                isOnline=false;
            }
            var update = Update.Set(x => x.AuditStatus, auditStatus)
                .Set(x=>x.IsOnline, isOnline)
                .Set(x=>x.UpdatorID,uid)
                .Set(x=>x.Updator,userName)
                .Set(x=>x.UpdateTime,DateTime.Now);
            if (!isPass)
            {
                update = update.Set(x => x.RejectReason, rejectReason);
            }
            this.UpdateOne(filter, update);
        }
    }
}
