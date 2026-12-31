using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Apply;
using Mc.Custom.Entity.HGY;
using Mc.Custom.Entity.LD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{

    public class RegisterRewardRepository : CustomBaseRepository_Mongo<RegisterReward, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public RegisterRewardRepository() : base()
        {

        }
        #endregion

        [BzLogAdviceAsync(
           BzType = 37,
           ConnName = "MongoDB_SP_Mall",
           DBName = "SP_Custom",
           EntityName = "Mc.Custom.Entity.HGY.RegisterReward")]
        public async Task<bool> UpdateRegisterRewardAsync(long id, RegisterReward reward)
        {
            return await base.UpdateOneAsync(o => o.ID == id, reward) != null;
        }
    }

    public class RegisterTypeRepository : CustomBaseRepository_Mongo<RegisterType, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public RegisterTypeRepository() : base()
        {

        }
        #endregion

        [BzLogAdviceAsync(
            BzType = 37,
            ConnName = "MongoDB_SP_Mall",
            DBName = "SP_Custom",
            EntityName = "Mc.Custom.Entity.HGY.RegisterType")]
        public async Task<bool> UpdateRegisterTypeAsync(long id,RegisterType type)
        {
            return await base.UpdateOneAsync(o => o.ID == id, type) != null;
        }
    }
}
