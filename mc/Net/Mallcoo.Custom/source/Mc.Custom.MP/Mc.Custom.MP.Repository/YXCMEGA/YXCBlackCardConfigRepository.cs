using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.YXCMEGA;
using Mc.Custom.Enum;
using System;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Mc.Custom.MP.Repository.YXCMEGA
{
    public class YXCBlackCardConfigRepository : CustomBaseRepository_Mongo<YXCBlackCardConfig, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public YXCBlackCardConfigRepository() : base()
        {

        }
        #endregion
        [BzLogAdviceAsync(
            BzType = 37,
            ConnName = "MongoDB_SP_Mall",
            DBName = "SP_Custom",
            EntityName = "Mc.Custom.Entity.YXCMEGA.YXCBlackCardConfig")]
        public async Task UpdateConfigAsync(long id, YXCBlackCardConfig model)
        {
            await UpdateOneAsync(e => e.ID == id, x => x.Set(f => f.UpdateTime, model.UpdateTime).Set(f => f.UpdatorID, model.UpdatorID)
                                                        .Set(f => f.Updator, model.Updator).Set(f => f.Name, model.Name)
                                                        .Set(f => f.StartTime, model.StartTime).Set(f => f.EndTime, model.EndTime)
                                                        .Set(f => f.BGImage, model.BGImage).Set(f => f.CRMTagID, model.CRMTagID)
                                                        .Set(f => f.ExportedNum, model.ExportedNum).Set(f => f.Status, model.Status)
                                                        .Set(f => f.MemberTagID, model.MemberTagID).Set(f => f.MemberTagName, model.MemberTagName));
        }

        /// <summary>
        /// 获取列表分页数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<YXCBlackCardConfig>, long>> GetConfigList(long mallID, int pageIndex, int pageSize, string Name, DateTime? TimeStart, DateTime? TimeEnd, int? Status)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.IsDel == false);
            if (!string.IsNullOrEmpty(Name))
            {
                filter = Filter.And(filter, Filter.Where(o => o.Name.Contains(Name)));
            }
            if (TimeStart.HasValue)
            {
                filter = Filter.And(filter, Filter.Gte(e => e.CreateTime, TimeStart.Value));
            }
            if (TimeEnd.HasValue)
            {
                var endtime = TimeEnd.Value.AddDays(1).AddSeconds(-1);
                filter = Filter.And(filter, Filter.Lte(e => e.CreateTime, endtime));
            }
            if (Status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.Status == (BasicStatus)Status));
            }
            var count = await base.CountAsync(filter);
            var sort = Sort.Descending(x => x.UpdateTime);
            var list = await base.GetListAsync(filter, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<YXCBlackCardConfig>, long>(list, count);
        }
    }
}
