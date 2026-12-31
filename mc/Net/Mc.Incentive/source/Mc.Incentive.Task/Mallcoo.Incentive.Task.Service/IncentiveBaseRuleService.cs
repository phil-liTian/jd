using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Mc.Incentive.Entity;
using Mc.Incentive.Enum;
using Mc.Incentive.Task.Repository;
using Mc.Incentive.Task.Repository.Rule;
using MongoDB.Driver;
using MongoDB.Repository;

namespace Mc.Incentive.Task.Service
{
    public class IncentiveBaseRuleService
    {
        private static readonly Lazy<IncentiveBaseRuleService> _lazy = new Lazy<IncentiveBaseRuleService>(() => new IncentiveBaseRuleService());
        public static IncentiveBaseRuleService GetInstance => _lazy.Value;

        private IncentiveBaseRuleService()
        {
        }

        private readonly MallRepository _mallRepo = RepositoryContainer.Resolve<MallRepository>();
        private readonly IncentiveBaseRuleRepositoryAsync _incentiveBaseRuleRepo = RepositoryContainer.Resolve<IncentiveBaseRuleRepositoryAsync>();


        #region { 刷新集团版数据 }

        public async System.Threading.Tasks.Task RefreshFieldsForLevelTypeAndJoinMallListAsync()
        {
            var limit = 1000;
            var count = await _incentiveBaseRuleRepo.CountAsync(x => x.LevelType == LevelType.None || x.JoinMallList.Count < 1);
            while (count > 0)
            {
                var entities = await _incentiveBaseRuleRepo.GetListAsync(x => x.LevelType == LevelType.None || x.JoinMallList.Count < 1, limit: limit);
                var mallIDs = entities.Select(x => x.MallID).Distinct();
                // TODO: add cache
                var malls = await _mallRepo.GetListAsync(x => mallIDs.Contains(x.ID));
                foreach (var entity in entities)
                {
                    var mall = malls.FirstOrDefault(x => x.ID == entity.MallID);
                    entity.LevelType = LevelType.Mall;
                    if (!entity.JoinMallList.Any())
                    {
                        entity.JoinMallList = new List<JoinMall>()
                        {
                            new JoinMall()
                            {
                                ID = entity.MallID,
                                Name = mall?.Name,
                                Logo = mall?.Logo
                            }
                        };
                    }

                    if (entity.JoinShopList?.Any() ?? false)
                    {
                        foreach (var joinShop in entity.JoinShopList)
                        {
                            joinShop.MallID = entity.MallID;
                        }
                    }

                    if (entity.JoinYeTaiList?.Any() ?? false)
                    {
                        foreach (var joinYeTai in entity.JoinYeTaiList)
                        {
                            joinYeTai.MallID = entity.MallID;
                        }
                    }

                    await _incentiveBaseRuleRepo.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }

                count = await _incentiveBaseRuleRepo.CountAsync(x => x.LevelType == LevelType.None || x.JoinMallList.Count < 1, readPreference: ReadPreference.Primary);
            }
        }

        #endregion
    }
}