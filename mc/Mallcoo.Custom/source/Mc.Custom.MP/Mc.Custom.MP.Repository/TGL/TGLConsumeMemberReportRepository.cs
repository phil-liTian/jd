using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.TGL;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.Extensions;

namespace Mc.Custom.MP.Repository.TGL
{
    public class TGLConsumeMemberReportRepository : CustomBaseRepository_Mongo<TGLConsumeMemberReport, long>
    {
        public async Task ImportMemberHistory(List<TGLConsumeMemberReport> entitys)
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
                        }
                    });
                }
                else
                {
                    await InsertAsync(entity);
                }
            }
        }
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

        //public async Task ImportMonthIncreased(List<TGLConsumeMemberReport> entitys)
        //{
        //    foreach (var entity in entitys)
        //    {
        //        var old = await GetAsync(o => o.MallID == entity.MallID && o.Date == entity.Date);
        //        if (old != null && old.Datas != null)
        //        {
        //            old.Datas.ForEach(o =>
        //            {
        //                if (entity.Datas.ContainsKey(o.Key))
        //                {
        //                    o.Value.Increased = entity.Datas[o.Key].Increased;
        //                }
        //            });
        //        }
        //        else
        //        {
        //            await InsertAsync(entity);
        //        }
        //    }
        //}

        public async Task UpdateListAsync(List<TGLConsumeMemberReport> entitys)
        {
            foreach (var entity in entitys)
            {
                await UpdateOneAsync(o => o.ID == entity.ID, entity);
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

    }
}
