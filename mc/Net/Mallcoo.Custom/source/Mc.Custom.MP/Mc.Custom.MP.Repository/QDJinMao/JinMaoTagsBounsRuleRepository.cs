using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.QDJinMao;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.QDJinMao
{
    public class JinMaoTagsBounsRuleRepository : CustomBaseRepository_Mongo<JinMaoTagsBounsRule, long>
    {
        public async Task Insert(JinMaoTagsBounsRule bounsRule)
        {
            bounsRule.Status = 0;
            await base.InsertAsync(bounsRule);
        }

        public async Task UpdateStatus(long Id, int Status, string username)
        {
            await base.FindOneAndUpdateAsync(s => s.ID == Id, x => x.Set(u => u.Status, Status).Set(u => u.Updator, username).Set(u => u.UpdateTime, DateTime.Now));
        }

        public async Task<List<JinMaoTagsBounsRule>> GetTagsBounsRules(long mid)
        {
            return await base.GetListAsync(s => s.Status == 0 && s.MallID == mid);
        }

        public async Task UpdateTagsBounsRule(JinMaoTagsBounsRule jinMaoTagsBouns)
        {
            await base.FindOneAndUpdateAsync(s => s.MallID == jinMaoTagsBouns.MallID && s.ID == jinMaoTagsBouns.ID, x => x.Set(u => u.RuleTitle, jinMaoTagsBouns.RuleTitle).Set(u => u.BounsTimes, jinMaoTagsBouns.BounsTimes).Set(u => u.ExpirEndTime, jinMaoTagsBouns.ExpirEndTime).Set(u => u.ExpirStartTime, jinMaoTagsBouns.ExpirStartTime).Set(u => u.Tags, jinMaoTagsBouns.Tags).Set(u => u.UpdateTime, DateTime.Now).Set(u => u.Updator, jinMaoTagsBouns.Updator));
        }

        public async Task<JinMaoTagsBounsRule> GetTagsBounsRuleByID(long mid, long ID)
        {
            return await base.GetAsync(s => s.Status == 0 && s.ID == ID && s.MallID == mid);
        }

        public async Task<Tuple<long, List<JinMaoTagsBounsRule>>> GetTagsBounsRuleList(long mid, string ruletitle, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Where(e => e.MallID == mid);
            if (!string.IsNullOrWhiteSpace(ruletitle))
            {
                filter = Filter.And(filter, Filter.Where(e => e.RuleTitle.Contains(ruletitle)));
            }
            var sort = Sort.Descending(e => e.ID);

            if (pageIndex == 0)
            {
                var allList = await GetListAsync(filter, sort: sort);
                return new Tuple<long, List<JinMaoTagsBounsRule>>(0, allList);
            }

            var list = await GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            var count = await CountAsync(filter);

            return new Tuple<long, List<JinMaoTagsBounsRule>>(count, list);
        }
    }

    public class JinMaoTagsBounsMaxRepository : CustomBaseRepository_Mongo<JinMaoTagsBounsMax, long>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="id"></param>
        /// <param name="maxtiems"></param>
        /// <returns></returns>
        public async Task UpdateOrCreate(long mid, long id, double maxtiems, string username)
        {
            if (id <= 0)
            {
                JinMaoTagsBounsMax bounsMax = new JinMaoTagsBounsMax()
                {
                    MallID = mid,
                    MaxTimes = maxtiems,
                    CreateTime = DateTime.Now,
                    Creator = username,
                    UpdateTime = null,
                    Updator = ""
                };
                await base.InsertAsync(bounsMax);
            }
            else
            {
                await base.FindOneAndUpdateAsync(s => s.ID == id, x => x.Set(u => u.MaxTimes, maxtiems).Set(u => u.UpdateTime, DateTime.Now).Set(u => u.Updator, username));
            }
        }
    }
}
