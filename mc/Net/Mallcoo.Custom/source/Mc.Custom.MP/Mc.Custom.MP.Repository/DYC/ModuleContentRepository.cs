using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.DYC;
using Mc.Custom.Enum.DYC;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.DYC
{
    public class ModuleContentRepository: CustomBaseRepository_Mongo<ModuleContent, long>
    {
        /// <summary>
        /// 获取详情
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public async Task<ModuleContent> GetModuleContentByID(long ID)
        {
            var filter = Filter.Where(o => o.ID == ID && o.Status!= Status.Delete);
            return await base.GetAsync(filter);
        }

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Tuple<List<ModuleContent>, long>> GetModuleContentList(long mallID, int pageIndex, int pageSize,string title,long CID=0)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.Status != Status.Delete);
            if (!string.IsNullOrEmpty(title))
            {
                filter = Filter.And(filter, Filter.Where(o => o.Title.Contains(title)));
            }
            if (CID>0)
            {
                filter = Filter.And(filter, Filter.Where(o => o.CID== CID));
            }
            var count = await base.CountAsync(filter);
            var sort = Sort.Descending(x => x.Rank).Descending(x => x.UpdateTime);
            var list = await base.GetListAsync(filter,sort:sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<ModuleContent>, long>(list, count);
        }
        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task UpdateContent(ModuleContent model)
        {
            var filter = Filter.Where(x => x.ID == model.ID);
            var update = Builders<ModuleContent>.Update
                .Set(x => x.Title, model.Title)
                .Set(x => x.TagList, model.TagList)
                .Set(x => x.Picture, model.Picture)
                .Set(x=>x.Time,model.Time)
                .Set(x => x.SubTitle, model.SubTitle)
                .Set(x=>x.Price,model.Price)
                .Set(x => x.Integral, model.Integral)
                .Set(x => x.Rank, model.Rank)
                .Set(x => x.Url, model.Url)
                .Set(x => x.Updator, model.Updator)
                .Set(x => x.UpdatorID, model.UpdatorID)
                .Set(x => x.UpdateTime, model.UpdateTime);
            await base.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task updateStatus(ModuleContent model)
        {
            var filter = Filter.Where(x => x.ID == model.ID);
            var update = Builders<ModuleContent>.Update
                .Set(x => x.Status, model.Status)
                .Set(x => x.Updator, model.Updator)
                .Set(x => x.UpdatorID, model.UpdatorID)
                .Set(x => x.UpdateTime, model.UpdateTime);
            await base.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 插入信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task InsertContent(ModuleContent model)
        {
            await base.InsertAsync(model);
        }
        /// <summary>
        /// 批量更新状态
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cID">模板ID</param>
        /// <param name="Status"></param>
        /// <returns></returns>
        public async Task BatchUpdateStatus(long mallID,long cID, Status Status,long UpdatorID,string Updator)
        {
            var filter = Filter.Where(x => x.MallID == mallID&&x.CID== cID);
            var update = Builders<ModuleContent>.Update
                .Set(x => x.Status, Status)
                .Set(x => x.Updator, Updator)
                .Set(x => x.UpdatorID, UpdatorID)
                .Set(x => x.UpdateTime, DateTime.Now);
            await base.UpdateManyAsync(filter, update);
        }

    }
}
