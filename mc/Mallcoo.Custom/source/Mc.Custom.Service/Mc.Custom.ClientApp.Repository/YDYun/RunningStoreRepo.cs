using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.YDYun;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository
{
    public class RunningStoreRepo : CustomBaseRepository_Mongo<RunningStore, string>
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> Add(RunningStore entity)
        {
            await base.InsertAsync(entity);
            return !string.IsNullOrEmpty(entity.ID);
        }
    }
}
