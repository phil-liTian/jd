using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.XTD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.XTD
{
    /// <summary>
    /// 新天地自定义组件配置
    /// </summary>
    public class XTDComponentsRepository: CustomBaseRepository_Mongo<XTDComponents, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public XTDComponentsRepository() : base()
        {

        }
        #endregion
        [BzLogAdviceAsync(
            BzType = 37,
            ConnName = "MongoDB_SP_Mall",
            DBName = "SP_Custom",
            EntityName = "Mc.Custom.Entity.XTD.XTDComponents")]
        public async Task UpdateComponentAsync(long id, XTDComponents model)
        {
            await UpdateOneAsync(e => e.ID == id, model);
        }
    }
}
