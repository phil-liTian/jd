using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.ZhuoYueGroup;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ZhuoYue
{
    public class ZhuoYueExchangeLogService:BaseBusiness
    {
        MString_CustomRepostory<ZhuoYueExchangeLog> mString_CustomRepostory => RepositoryContainer.Resolve<MString_CustomRepostory<ZhuoYueExchangeLog>>();
        public async void AddLog(ZhuoYueExchangeLog log)
        {
            log.CreateTime = DateTime.Now;
            await mString_CustomRepostory.InsertAsync(log);
        }
    }
}
