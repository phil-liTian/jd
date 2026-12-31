using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YiJia.Tenant.Entity;
using YiJia.Tenant.Repository.Mongo;

namespace YiJia.Tenant.Repository.Custom
{
    public class MallInfoRepo : CustomBaseRepository_Mongo<MallInfo, long>
    {

        public MallInfoRepo() : base(collectionName: "WYWeChatMallInfo")
        {
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<MallInfo> GetAsync(long mallId)
        {
            return await GetAsync(o => o.MallID == mallId);
        }
        public async Task Save(MallInfo entity)
        {
            if (entity.ID == 0)
            {
                entity.CreateTime = DateTime.Now;
                if (await ExistsAsync(o => o.MallID == entity.MallID))
                {
                    throw new Exception("该商场已存在");
                }
                await InsertAsync(entity);
            }
            else
            {
                entity.Updator = entity.Creator;
                entity.UpdatorID = entity.CreatorID;
                entity.UpdateTime = DateTime.Now;
                await UpdateOneAsync(Filter.Where(o => o.ID == entity.ID), Update
                    .Set(o => o.MallID, entity.MallID)
                    .Set(o => o.MallName, entity.MallName)
                    .Set(o => o.PinYin, entity.PinYin)
                    .Set(o => o.HasSub, entity.HasSub)
                    .Set(o => o.SubAppID, entity.SubAppID)
                    .Set(o => o.SubAppSecret, entity.SubAppSecret)
                    .Set(o => o.Updator, entity.Updator)
                    .Set(o => o.UpdatorID, entity.UpdatorID)
                    .Set(o => o.UpdateTime, entity.UpdateTime)
                    );
            }
        }
    }
}
