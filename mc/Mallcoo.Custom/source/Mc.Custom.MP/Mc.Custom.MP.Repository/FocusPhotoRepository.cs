using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.Entity.MallExtentionConfig;
using Mc.Mall.Enum;
using Mc.Custom.Entity.YDYun;

namespace Mc.Custom.MP.Repository
{
    /// <summary>
    /// 轮播图配置仓储
    /// </summary>
    public class FocusPhotoRepository : CustomBaseRepository_Mongo<FocusPhoto, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public FocusPhotoRepository() : base()
        {

        }
        #endregion
    }
}
