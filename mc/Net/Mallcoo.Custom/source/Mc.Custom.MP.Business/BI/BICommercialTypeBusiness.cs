using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.BI;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.BI
{
    public class BICommercialTypeBusiness
    {
        Lazy<MLong_CustomRepostory<BICommercialType>> BICommercialTypeRepository = new Lazy<MLong_CustomRepostory<BICommercialType>>(() =>
        {
            return MongoDB.Repository.RepositoryContainer.Resolve<MLong_CustomRepostory<BICommercialType>>();
        });


        public async Task SaveBICommercialTypeAsync(BICommercialType biCommercialType)
        {
            biCommercialType.CreateTime = biCommercialType.UpdateTime = DateTime.Now;
            if (biCommercialType.ID == 0)
            {
                await BICommercialTypeRepository.Value.InsertAsync(biCommercialType);
            }
            else
            {
                await BICommercialTypeRepository.Value.UpdateOneAsync(o => o.MallID == biCommercialType.MallID && o.ID == biCommercialType.ID,
                    update: MLong_CustomRepostory<BICommercialType>.Update
                    .Set(o => o.Name, biCommercialType.Name)
                    .Set(o => o.ParentId, biCommercialType.ParentId)
                    .Set(o => o.ParentName, biCommercialType.ParentName)
                    .Set(o => o.Level, biCommercialType.Level)
                    .Set(o => o.MallName, biCommercialType.MallName)
                    .Set(o => o.UpdateTime, biCommercialType.UpdateTime)
                    .Set(o => o.UpdatorID, biCommercialType.UpdatorID)
                    .Set(o => o.Updator, biCommercialType.Updator)
                    );
            }
        }
        public async Task<BICommercialType> GetBICommercialTypeAsync(long mallId, long id)
        {
            return await BICommercialTypeRepository.Value.GetAsync(o => o.MallID == mallId && o.ID == id);
        }
        public async Task<List<BICommercialType>> GetBICommercialTypeWithAllParentsAsync(long mallId, long id)
        {
            List<BICommercialType> list = new List<BICommercialType>();
            var entity = await BICommercialTypeRepository.Value.GetAsync(o => o.MallID == mallId && o.ID == id);
            await BuildBICommercialTypeWithAllParents(entity, list);
            list.Reverse();
            return list;
        }

        public async Task<List<Tuple<BICommercialType, List<BICommercialType>>>> GetBICommercialTypeListWithAllParentsAsync(long mallId, long id)
        {
            List<Tuple<BICommercialType, List<BICommercialType>>> result = new List<Tuple<BICommercialType, List<BICommercialType>>>();
            List<BICommercialType> list = new List<BICommercialType>();
            var entity = await BICommercialTypeRepository.Value.GetAsync(o => o.MallID == mallId && o.ID == id);
            if (entity == null)
            {
                list.Add(new BICommercialType());
            }
            else
            {
                await BuildBICommercialTypeWithAllParents(entity, list);
                list.Reverse();
            }
            foreach (var item in list)
            {
                var _list = await BICommercialTypeRepository.Value.GetListAsync(o => o.MallID == mallId && o.ParentId == item.ParentId);
                result.Add(new Tuple<BICommercialType, List<BICommercialType>>(item, _list));
            }
            return result;
        }

        private async Task BuildBICommercialTypeWithAllParents(BICommercialType thisCommType, List<BICommercialType> list)
        {
            if (thisCommType != null)
            {
                list.Add(thisCommType);
                if (thisCommType.ParentId != 0)
                {
                    var entity = await BICommercialTypeRepository.Value.GetAsync(o => o.MallID == thisCommType.MallID && o.ID == thisCommType.ParentId);
                    if (entity != null)
                    {
                        await BuildBICommercialTypeWithAllParents(entity, list);
                    }
                }
            }
        }

        public async Task<List<BICommercialType>> GetBICommercialTypeListAsync(long mallId)
        {
            return await BICommercialTypeRepository.Value.GetListAsync(o => o.MallID == mallId);
        }
        public async Task<List<BICommercialType>> GetBICommercialTypeListAsync(long mallId, long parentId)
        {
            return await BICommercialTypeRepository.Value.GetListAsync(o => o.MallID == mallId && o.ParentId == parentId);
        }
        public async Task<List<BICommercialType>> GetBICommercialTypeListByLevelAsync(long mallId, string level = null)
        {
            if (string.IsNullOrWhiteSpace(level))
            {
                return await BICommercialTypeRepository.Value.GetListAsync(o => o.MallID == mallId);
            }
            return await BICommercialTypeRepository.Value.GetListAsync(o => o.MallID == mallId && o.Level == level);
        }

        public async Task<Tuple<List<BICommercialType>, long>> GetBICommercialTypeTupleListAsync(long mallId, int pageIndex, int pageSize, string name, string level)
        {
            var filter = MLong_CustomRepostory<BICommercialType>.Filter.Eq(o => o.MallID, mallId);
            if (!string.IsNullOrWhiteSpace(name))
            {
                filter = MLong_CustomRepostory<BICommercialType>.Filter.And(filter, MLong_CustomRepostory<BICommercialType>.Filter.Eq(o => o.Name, name));
            }
            if (!string.IsNullOrWhiteSpace(level))
            {
                filter = MLong_CustomRepostory<BICommercialType>.Filter.And(filter, MLong_CustomRepostory<BICommercialType>.Filter.Eq(o => o.Level, level));
            }
            return await BICommercialTypeRepository.Value.TupleList(filter, pageIndex: pageIndex, pageSize: pageSize);
        }
    }
}
