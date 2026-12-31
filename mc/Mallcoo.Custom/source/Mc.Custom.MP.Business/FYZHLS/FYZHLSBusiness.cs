using Mc.Custom.Entity.CommonModel;
using Mc.Custom.Entity.FYZHLS;
using Mc.Custom.Enum.Common;
using Mc.Custom.MP.Repository.Common;
using Mc.Custom.MP.Repository.FYZHLS;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.FYZHLS
{
    public class FYZHLSBusiness : BaseBusiness
    {
        private static FYZHLSMedalRepository _FYZHLSMedalRepository => RepositoryContainer.Resolve<FYZHLSMedalRepository>();
        private static ComponentsConfigRepository _ComponentsRepository => RepositoryContainer.Resolve<ComponentsConfigRepository>();


        public async Task EditMedal(FYZHLSMedal medal)
        {
            if (medal.ID > 0)
            {
                await _FYZHLSMedalRepository.UpdateOneAsync(m => m.ID == medal.ID, medal);
            }
            else
            {
                medal.CreateTime = DateTime.Now;
                await _FYZHLSMedalRepository.InsertAsync(medal);
            }
        }
        public async Task UpdateMedalStatus(FYZHLSMedal medal)
        {
            await _FYZHLSMedalRepository.UpdateOneAsync(m => m.ID == medal.ID, medal);
        }

        public async Task<Tuple<List<FYZHLSMedal>, long>> GetMedalList(long mallID, string title, int pageIndex = 1, int pageSize = 10)
        {
            var filter = FYZHLSMedalRepository.Filter.Where(o => o.MallID == mallID && o.Status != Status.Delete);
            if (!string.IsNullOrEmpty(title))
            {
                filter = FYZHLSMedalRepository.Filter.And(filter, FYZHLSMedalRepository.Filter.Where(o => o.Tag.Name.Contains(title)));
            }
            var count = await _FYZHLSMedalRepository.CountAsync(filter);
            var sort = FYZHLSMedalRepository.Sort.Descending(x => x.Rank).Descending(x => x.UpdateTime);
            var list = await _FYZHLSMedalRepository.GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<FYZHLSMedal>, long>(list, count);
        }

        public async Task<FYZHLSMedal> GetMedalByID(long aID)
        {
            return await _FYZHLSMedalRepository.GetAsync(d => d.ID == aID);
        }
        public async Task<List<FYZHLSMedal>> GetMedalList(long mallID)
        {
            return await _FYZHLSMedalRepository.GetListAsync(d => d.MallID == mallID&&d.Status!=Status.Delete);
        }

        #region 定制组件配置
        public async Task<List<ComponentsConfig>> GetComponentsConfig(long mallId)
        {
            return await _ComponentsRepository.GetListAsync(x => x.MallID == mallId && !x.IsDel && x.Status == Mc.Mall.Enum.Status.Normal && (x.ModelType == ComponentsModelType.BannerModelType || x.ModelType == ComponentsModelType.LeftImageModelType || x.ModelType == ComponentsModelType.RightImageModelType));
        }

        public async Task<Tuple<bool, string>> SaveComponentConfig(List<ComponentsConfig> components)
        {
            try
            {
                foreach (var item in components)
                {
                    ComponentsConfig entity = DefaultVal<ComponentsConfig>(item);
                    if (entity.ID > 0)
                    {
                        entity.UpdateTime = DateTime.Now;
                        entity.UpdatorID = CurrentUser.UserId;
                        entity.Updator = CurrentUser.UserName;
                        await _ComponentsRepository.UpdateOneAsync(x => x.ID == entity.ID, x => x.Set(f => f.IsDel, entity.IsDel)
                                                    .Set(f => f.UpdateTime, DateTime.Now).Set(f => f.Updator, entity.Updator)
                                                    .Set(f => f.UpdatorID, entity.UpdatorID)
                                                    .Set(f => f.UpdateTime, entity.UpdateTime)
                                                    .Set(f => f.JumpUrl, entity.JumpUrl)
                                                    .Set(f => f.JumpUrlTitle, entity.JumpUrlTitle)
                                                    .Set(f => f.JumpUrlRes, entity.JumpUrlRes)
                                                    );

                    }
                    else
                    {
                        entity.CreateTime = DateTime.Now;
                        entity.CreatorID = CurrentUser.UserId;
                        entity.Creator = CurrentUser.UserName;
                        await _ComponentsRepository.InsertAsync(entity);
                    }
                }

                return new Tuple<bool, string>(true, string.Empty);
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, ex.Message);
            }
        }

        #endregion

    }
}
