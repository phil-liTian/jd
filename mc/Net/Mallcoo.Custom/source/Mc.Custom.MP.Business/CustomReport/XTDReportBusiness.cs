using Mc.Custom.Entity.CustomReport;
using Mc.Custom.MP.Repository.CustomReport;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.Code;

namespace Mc.Custom.MP.Business.CustomReport
{
    public class XTDReportBusiness
    {
        private static NewWorldBonusStatRepository newWorldBonusStatRepository => RepositoryContainer.Resolve<NewWorldBonusStatRepository>();

        public static async Task<List<NewWorldBonusStat>> GetList(IEnumerable<string> mallNames, string time, int type)
        {
            var list = await newWorldBonusStatRepository.GetListAsync(mallNames, time, type);
            switch (type)
            {
                case 1:
                    list = list.OrderBy(o => o.MallName).ThenBy(o => o.CardLevel).ThenByDescending(o => o.BonusRange.ToFirstInt()).ToList();
                    break;
                case 2:
                    list = list.OrderBy(o => o.MallName).ThenBy(o => o.CardLevel).ThenByDescending(o => o.BonusRange.ToFirstInt()).ToList();
                    break;
                case 3:
                    list = list.OrderBy(o => o.MallName).ThenBy(o => o.CardLevel).ThenByDescending(o => o.YearlyConsumeRange.ToFirstInt()).ThenBy(o => o.DailyConsumeRange).ToList();
                    break;
            }
            return list;
        }
    }
}
