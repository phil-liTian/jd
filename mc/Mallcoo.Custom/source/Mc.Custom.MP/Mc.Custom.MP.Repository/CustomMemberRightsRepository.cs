using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Article;
using Mc.Custom.Entity.YDYun;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    /// <summary>
    /// 内容管理配置仓储
    /// </summary>
    public class CustomMemberRightsRepository : CustomBaseRepository_Mongo<CustomMemberRights, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public CustomMemberRightsRepository() : base()
        {

        }
        #endregion
    }
 
}
