using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.TGL;
using Mc.Custom.Extensions;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Taikoo
{
    public class TGLConsumeMemberReportRepo : CustomBaseRepository_Mongo<TGLConsumeMemberReport, long>
    {
        public async Task ImportMemberHistoryFromSPLBI(List<TGLConsumeMemberReport> entitys)
        {
            foreach (var entity in entitys)
            {
                var old = await GetAsync(o => o.MallID == entity.MallID && o.Date == entity.Date);
                if (old != null && old.Datas != null)
                {
                    old.Datas.ForEach(o =>
                    {
                        if (entity.Datas.ContainsKey(o.Key))
                        {
                            o.Value.ConsumeMember = entity.Datas[o.Key].ConsumeMember;
                            o.Value.Increased = entity.Datas[o.Key].Increased;
                            o.Value.YearIncreased = entity.Datas[o.Key].YearIncreased;
                        }
                    });
                    await UpdateOneAsync(o => o.ID == old.ID, old);
                }
                else
                {
                    await InsertAsync(entity);
                }
            }
        }
        public async Task ImportCRMConsume(List<TGLConsumeMemberReport> entitys)
        {
            foreach (var entity in entitys)
            {
                var old = await GetAsync(o => o.MallID == entity.MallID && o.Date == entity.Date);
                if (old != null && old.Datas != null)
                {
                    old.Datas.ForEach(o =>
                    {
                        if (entity.Datas.ContainsKey(o.Key))
                        {
                            o.Value.CRMConsumeAmount = entity.Datas[o.Key].CRMConsumeAmount;
                            o.Value.YearCRMConsumeAmount = entity.Datas[o.Key].YearCRMConsumeAmount;
                            o.Value.NorthCRMConsumeAmount = entity.Datas[o.Key].NorthCRMConsumeAmount;
                            o.Value.NorthYearCRMConsumeAmount = entity.Datas[o.Key].NorthYearCRMConsumeAmount;
                            o.Value.SouthCRMConsumeAmount = entity.Datas[o.Key].SouthCRMConsumeAmount;
                            o.Value.SouthYearCRMConsumeAmount = entity.Datas[o.Key].SouthYearCRMConsumeAmount;
                        }
                    });
                    await UpdateOneAsync(o => o.ID == old.ID, old);
                }
            }
        }

        public async Task ImportNewMember(List<TGLConsumeMemberReport> entitys)
        {
            foreach (var entity in entitys)
            {
                var old = await GetAsync(o => o.MallID == entity.MallID && o.Date == entity.Date);
                if (old != null && old.Datas != null)
                {
                    old.Datas.ForEach(o =>
                    {
                        if (entity.Datas.ContainsKey(o.Key))
                        {
                            o.Value.NewMember = entity.Datas[o.Key].NewMember;
                            o.Value.YearNewMember = entity.Datas[o.Key].YearNewMember;
                        }
                    });
                    await UpdateOneAsync(o => o.ID == old.ID, old);
                }
            }
        }
        public async Task ImportActiveMember(List<TGLConsumeMemberReport> entitys)
        {
            foreach (var entity in entitys)
            {
                var old = await GetAsync(o => o.MallID == entity.MallID && o.Date == entity.Date);
                if (old != null && old.Datas != null)
                {
                    old.Datas.ForEach(o =>
                    {
                        if (entity.Datas.ContainsKey(o.Key))
                        {
                            o.Value.Active = entity.Datas[o.Key].Active;
                            o.Value.YearActive = entity.Datas[o.Key].YearActive;
                        }
                    });
                    await UpdateOneAsync(o => o.ID == old.ID, old);
                }
            }
        }
        //public async Task<TGLConsumeMemberReport> GetAsync(System.Linq.Expressions.Expression<Func<TGLConsumeMemberReport, bool>> expWhere, System.Linq.Expressions.Expression<Func<TGLConsumeMemberReport, object>> sortExp = null, SortType sortType = SortType.Ascending)
        //{
        //    return await base.GetAsync(expWhere, sortExp: sortExp, sortType: sortType);
        //}
        public async Task<TGLConsumeMemberReport> GetPrevMonthAsync(long mallId, DateTime date)
        {
            return await GetAsync(o => o.MallID == mallId && o.Date < date, sortExp: o => o.Date, sortType: MongoDB.Repository.SortType.Descending);
        }
    }
}
