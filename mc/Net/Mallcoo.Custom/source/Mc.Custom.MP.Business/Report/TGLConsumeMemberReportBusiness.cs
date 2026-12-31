using Mc.Custom.Entity.TGL;
using Mc.Custom.Extensions;
using Mc.Custom.MP.Repository.TGL;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.Report
{
    public class TGLConsumeMemberReportBusiness
    {
        TGLConsumeMemberReportRepository consumeMemberReportRepo => MongoDB.Repository.RepositoryContainer.Resolve<TGLConsumeMemberReportRepository>();

        public async Task<Dictionary<int, TGLConsumeMemberReport>> GetYearDicAsync(long mallId, int year)
        {
            DateTime startTime = new DateTime(year, 1, 1);
            DateTime endTime = new DateTime(year, 12, 31);
            var list = await GetListAsync(o => o.MallID == mallId && o.Date >= startTime && o.Date <= endTime, sortExp: o => o.Date, sortType: SortType.Descending);
            if (list == null)
            {
                return null;
            }
            return list.OrderBy(o=>o.Date).ToDictionary(o => o.Month);
        }
        public async Task<List<TGLConsumeMemberReport>> GetListAsync(System.Linq.Expressions.Expression<Func<TGLConsumeMemberReport, bool>> expWhere, System.Linq.Expressions.Expression<Func<TGLConsumeMemberReport, object>> sortExp = null, SortType sortType = SortType.Ascending)
        {
            Dictionary<string, TGLConsumeMemberReportCardLevelItem> memberTypes = new Dictionary<string, TGLConsumeMemberReportCardLevelItem>();
            var res = await consumeMemberReportRepo.GetListAsync(expWhere, sortExp: sortExp, sortType: sortType);
            foreach (var item in res)
            {
                foreach (var d in item.Datas)
                {
                    if (!memberTypes.ContainsKey(d.Key))
                    {
                        memberTypes.Add(d.Key, new TGLConsumeMemberReportCardLevelItem() { Code = d.Value.Code, Level = d.Value.Level, Title = d.Value.Title });
                    }
                }
            }
            foreach (var item in res)
            {
                foreach (var m in memberTypes)
                {
                    if (!item.Datas.ContainsKey(m.Key))
                    {
                        item.Datas.Add(m.Key, new TGLConsumeMemberReportCardLevelItem() { Code = m.Value.Code, Level = m.Value.Level, Title = m.Value.Title });
                    }
                }
                item.Datas = item.Datas.OrderBy(o => o.Value.Level).ToDictionary(o => o.Key, o => o.Value);
            }

            return res;
        }
        public async Task<TGLConsumeMemberReport> GetAsync(System.Linq.Expressions.Expression<Func<TGLConsumeMemberReport, bool>> expWhere, System.Linq.Expressions.Expression<Func<TGLConsumeMemberReport, object>> sortExp = null, SortType sortType = SortType.Ascending)
        {
            return await consumeMemberReportRepo.GetAsync(expWhere, sortExp: sortExp, sortType: sortType);
        }
        public async Task<TGLConsumeMemberReport> GetPrevMonthAsync(long mallId, DateTime date)
        {
            return await consumeMemberReportRepo.GetAsync(o => o.MallID == mallId && o.Date < date, sortExp: o => o.Date, sortType: SortType.Descending);
        }
        public async Task<TGLConsumeMemberReport> GetComboineAsync(System.Linq.Expressions.Expression<Func<TGLConsumeMemberReport, bool>> expWhere)
        {
            var list = await consumeMemberReportRepo.GetListAsync(expWhere);
            if (list != null)
            {
                var lastIndex = list.Count - 1;
                for (int i = list.Count - 2; i > -1; i--)
                {
                    foreach (var item in list[i].Datas)
                    {
                        list[lastIndex].Datas[item.Key].Active += item.Value.Active;
                        list[lastIndex].Datas[item.Key].Increased += item.Value.Increased;
                        list[lastIndex].Datas[item.Key].NewMember += item.Value.NewMember;
                        list[lastIndex].Datas[item.Key].CRMConsumeAmount += item.Value.CRMConsumeAmount;
                        list[lastIndex].Datas[item.Key].NorthCRMConsumeAmount += item.Value.NorthCRMConsumeAmount;
                        list[lastIndex].Datas[item.Key].SouthCRMConsumeAmount += item.Value.SouthCRMConsumeAmount;
                    }
                }
                return list[lastIndex];
            }
            else
            {
                return null;
            }
        }


        public async Task ImportMemberHistory(List<TGLConsumeMemberReport> entitys)
        {
            await consumeMemberReportRepo.ImportMemberHistory(entitys);
        }
        public async Task ImportMemberHistoryFromSPLBI(List<TGLConsumeMemberReport> entitys)
        {
            await consumeMemberReportRepo.ImportMemberHistoryFromSPLBI(entitys);
        }
        //public async Task ImportMonthIncreased(List<TGLConsumeMemberReport> entitys)
        //{
        //    await consumeMemberReportRepo.ImportMonthIncreased(entitys);
        //}

        /// <summary>
        /// 构造2021年以前的年数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task BuildYearTotal(long mallId)
        {
            var list = await GetListAsync(o => o.MallID == mallId && o.Date < new DateTime(2021, 01, 01), o => o.Date);
            for (int i = 0; i < list.Count; i++)
            {
                if (i > 0)
                {
                    TGLConsumeMemberReport prevMonth = list[i - 1];
                    TGLConsumeMemberReport prevYear = list.LastOrDefault(o => o.Year == (list[i].Year - 1));
                    list[i].Datas.ForEach(o =>
                    {
                        o.Value.Increased = o.Value.ConsumeMember - prevMonth.Datas[o.Key].ConsumeMember;

                        if (prevMonth.Year == list[i].Year)
                        {
                            o.Value.YearNewMember = prevMonth.Datas[o.Key].YearNewMember + o.Value.NewMember;
                            o.Value.YearCRMConsumeAmount = prevMonth.Datas[o.Key].YearCRMConsumeAmount + o.Value.CRMConsumeAmount;
                            o.Value.SouthYearCRMConsumeAmount = prevMonth.Datas[o.Key].SouthYearCRMConsumeAmount + o.Value.SouthCRMConsumeAmount;
                            o.Value.NorthYearCRMConsumeAmount = prevMonth.Datas[o.Key].NorthYearCRMConsumeAmount + o.Value.NorthCRMConsumeAmount;
                        }
                        else
                        {
                            o.Value.YearNewMember = o.Value.NewMember;
                            o.Value.YearCRMConsumeAmount = o.Value.CRMConsumeAmount;
                            o.Value.SouthYearCRMConsumeAmount = o.Value.SouthCRMConsumeAmount;
                            o.Value.NorthYearCRMConsumeAmount = o.Value.NorthCRMConsumeAmount;
                        }

                        if (prevYear == null)
                        {
                            o.Value.YearIncreased = o.Value.ConsumeMember;
                        }
                        else
                        {
                            o.Value.YearIncreased = o.Value.ConsumeMember - prevYear.Datas[o.Key].ConsumeMember;
                        }
                    });
                }
                else
                {
                    list[i].Datas.ForEach(o =>
                    {
                        o.Value.Increased = o.Value.ConsumeMember;
                        o.Value.YearIncreased = o.Value.ConsumeMember;
                        o.Value.YearNewMember = o.Value.NewMember;
                        o.Value.YearCRMConsumeAmount = o.Value.CRMConsumeAmount;
                        o.Value.SouthYearCRMConsumeAmount = o.Value.SouthCRMConsumeAmount;
                        o.Value.NorthYearCRMConsumeAmount = o.Value.NorthCRMConsumeAmount;
                    });
                }
            }
            await consumeMemberReportRepo.UpdateListAsync(list);
        }

        public async Task BuildGrade(long mallId)
        {
            var list = await GetListAsync(o => o.MallID == mallId, o => o.Date);
            for (int i = 0; i < list.Count; i++)
            {
                if (i > 0)
                {
                    TGLConsumeMemberReport prevMonth = list[i - 1];
                    TGLConsumeMemberReport prevYear = list.LastOrDefault(o => o.Year == (list[i].Year - 1));
                    list[i].Datas.ForEach(o =>
                    {
                        o.Value.Increased = o.Value.ConsumeMember - prevMonth.Datas[o.Key].ConsumeMember;
                        if (prevYear == null)
                        {
                            o.Value.YearIncreased = o.Value.ConsumeMember;
                        }
                        else
                        {
                            o.Value.YearIncreased = o.Value.ConsumeMember - prevYear.Datas[o.Key].ConsumeMember;
                        }
                    });
                }
                else
                {
                    list[i].Datas.ForEach(o =>
                    {
                        o.Value.Increased = o.Value.ConsumeMember;
                        o.Value.YearIncreased = o.Value.ConsumeMember;
                    });
                }
            }
            await consumeMemberReportRepo.UpdateListAsync(list);
        }
        public async Task ImportCRMConsume(List<TGLConsumeMemberReport> entitys)
        {
            var list = entitys.OrderBy(o => o.Date).ToList();

            for (int i = 0; i < list.Count; i++)
            {
                if (i > 0)
                {
                    TGLConsumeMemberReport prevMonth = list[i - 1];
                    TGLConsumeMemberReport prevYear = list.LastOrDefault(o => o.Year == (list[i].Year - 1));
                    list[i].Datas.ForEach(o =>
                    {
                        o.Value.CRMConsumeAmount = o.Value.SouthCRMConsumeAmount + o.Value.NorthCRMConsumeAmount;
                        if (prevMonth.Year == list[i].Year)
                        {
                            var prevDatas = prevMonth.Datas[o.Key];
                            o.Value.YearCRMConsumeAmount = prevDatas.YearCRMConsumeAmount + o.Value.CRMConsumeAmount;
                            o.Value.SouthYearCRMConsumeAmount = prevDatas.SouthYearCRMConsumeAmount + o.Value.SouthCRMConsumeAmount;
                            o.Value.NorthYearCRMConsumeAmount = prevDatas.NorthYearCRMConsumeAmount + o.Value.NorthCRMConsumeAmount;
                        }
                        else
                        {
                            o.Value.YearCRMConsumeAmount = o.Value.CRMConsumeAmount;
                            o.Value.SouthYearCRMConsumeAmount = o.Value.SouthCRMConsumeAmount;
                            o.Value.NorthYearCRMConsumeAmount = o.Value.NorthCRMConsumeAmount;
                        }
                    });
                }
                else
                {
                    list[i].Datas.ForEach(o =>
                    {
                        o.Value.CRMConsumeAmount = o.Value.SouthCRMConsumeAmount + o.Value.NorthCRMConsumeAmount;
                        o.Value.YearCRMConsumeAmount = o.Value.CRMConsumeAmount;
                        o.Value.SouthYearCRMConsumeAmount = o.Value.SouthCRMConsumeAmount;
                        o.Value.NorthYearCRMConsumeAmount = o.Value.NorthCRMConsumeAmount;
                    });
                }
            }

            await consumeMemberReportRepo.ImportCRMConsume(list);
        }
        public async Task ImportCRMConsumeFromSPLBI(List<TGLConsumeMemberReport> entitys)
        {
            await consumeMemberReportRepo.ImportCRMConsume(entitys);
        }
        public async Task ImportNewMember(List<TGLConsumeMemberReport> entitys)
        {
            await consumeMemberReportRepo.ImportNewMember(entitys);
        }
        public async Task ImportActiveMember(List<TGLConsumeMemberReport> entitys)
        {
            await consumeMemberReportRepo.ImportActiveMember(entitys);
        }

        public async Task DeleteReport(System.Linq.Expressions.Expression<Func<TGLConsumeMemberReport, bool>> expWhere)
        {
            await consumeMemberReportRepo.DeleteManyAsync(expWhere);
        }

        public async Task DeleteConsumeMemberReport(long mallId, long id)
        {
            await consumeMemberReportRepo.DeleteOneAsync(o => o.ID == id && o.MallID == mallId);
        }
    }
}
