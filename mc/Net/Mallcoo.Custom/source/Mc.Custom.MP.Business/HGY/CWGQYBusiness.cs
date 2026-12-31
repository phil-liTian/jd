using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.HGY;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.HGY
{
    public class CWGQYBusiness:BaseBusiness
    {
        private MLong_CustomRepostory<CWGQY> CWGQYRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<CWGQY>>();

        public async Task<CWGQY> GetDetail(long mallid)
        {
            var entity= await CWGQYRepostory.GetAsync(x => x.MallID == mallid);
            if (entity == null)
            {
                entity = new CWGQY() { MallID=mallid, CardIds=new List<long>(), Weeks=new List<int>()};
            }
            return entity;
        }
        public async Task<(bool,string)> SaveCWGQY(CWGQY entity)
        {
            try
            {
                if (entity.ID > 0)
                {
                    await CWGQYRepostory.UpdateOneAsync(x => x.ID == entity.ID, entity);
                    return (true,"");
                }
                else
                {
                    await CWGQYRepostory.InsertAsync(entity);
                    return (true, "");
                }
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
