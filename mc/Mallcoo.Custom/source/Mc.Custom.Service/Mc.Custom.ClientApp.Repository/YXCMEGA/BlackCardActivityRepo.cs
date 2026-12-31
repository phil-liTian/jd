using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.YXCMEGA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Driver;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.YXCMEGA
{
    public class BlackCardActivityConfigRepo : CustomBaseRepository_Mongo<YXCBlackCardConfig, long>
    {
        /// <summary>
        ///获取配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<YXCBlackCardConfig> GetBlackCardConfig(long mallId, long configID)
        {
            return await base.GetAsync(Filter.Where(x => x.MallID == mallId && x.ID == configID));
        }
    }



    /// <summary>
    /// 参与记录表
    /// </summary>
    public class BlackCardActivityRecordRepo : CustomBaseRepository_Mongo<YXCBlackCardRecord, long>
    {
        /// <summary>
        ///获取 二维码信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<YXCBlackCardRecord> GetBlackCardRecord(long mallId, string vcode)
        {
            return await base.GetAsync(Filter.Where(x => x.MallID == mallId && x.VCode == vcode));
        }
        public async Task<YXCBlackCardRecord> GetBlackCardRecordByUID(long mallId,long configID, long uid)
        {
            return await base.GetAsync(Filter.Where(x => x.MallID == mallId && x.ConfigID == configID && x.UID == uid));
        }

        public async Task<MongoDB.Driver.UpdateResult> UpdateBlackCardRecord(YXCBlackCardRecord model)
        {
            return await UpdateOneAsync(e => e.MallID == model.MallID && e.ID == model.ID && e.IsUse == false, x => x.Set(f => f.CardNo, model.CardNo)
                                                      .Set(f => f.Mobile, model.Mobile)
                                                      .Set(f => f.UID, model.UID)
                                                      .Set(f => f.RewardTime, DateTime.Now)
                                                      .Set(f => f.IsUse, true)
                                                      .Set(f => f.MemberTagState, model.MemberTagState)
                                                      .Set(f => f.CRMTagState, model.CRMTagState));
        }
    }

}
