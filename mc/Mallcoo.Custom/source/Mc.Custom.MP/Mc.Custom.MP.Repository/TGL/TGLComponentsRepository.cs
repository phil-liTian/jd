using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.TGL;
using Mc.Custom.Entity.XC;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.TGL
{

    /// <summary>
    /// 首页定制
    /// </summary>
    public class TGLComponentsCustomRepository : CustomBaseRepository_Mongo<TGLComponentsConfig, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public TGLComponentsCustomRepository() : base()
        {

        }
        #endregion
        [BzLogAdviceAsync(
            BzType = 37,
            ConnName = "MongoDB_SP_Mall",
            DBName = "SP_Custom",
            EntityName = "Mc.Custom.Entity.TGL.TGLComponentsConfig")]
        public async Task<bool> UpdateHomeConfigAsync(long id, TGLComponentsConfig model)
        {
            return await FindOneAndUpdateAsync(e => e.ID == id, model) != null;
        }
    }


}
