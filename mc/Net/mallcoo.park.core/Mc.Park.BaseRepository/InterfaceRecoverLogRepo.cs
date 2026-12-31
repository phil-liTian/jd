using Mc.Park.BaseRepository.Model;
using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.BaseRepository
{
    /// <summary>
    /// 接口恢复记录
    /// </summary>
    public class InterfaceRecoverLogRepo : ExtParkBaseRepository_Mongo<InterfaceRecoverLog, string>
    {
        /// <summary>
        /// 恢复操作
        /// </summary>
        /// <param name="id"></param>
        /// <param name="updator"></param>
        /// <returns></returns>
        public async Task RecoveryAsync(string id, string updator)
        {
            await base.FindOneAndUpdateAsync(x => x.ID == id, x => x.Set(f => f.IsRecovery, true)
            //.Set(f => f.Remark, "手动恢复")
            .Set(f => f.UpdateTime, DateTime.Now)
            .Set(f => f.Updator, updator));
        }
    }
}
