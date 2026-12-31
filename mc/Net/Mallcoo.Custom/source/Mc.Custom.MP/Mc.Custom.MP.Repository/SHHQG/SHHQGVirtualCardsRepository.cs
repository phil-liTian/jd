using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.SHHQG;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.SHHQG
{
    public class SHHQGVirtualCardsRepository: CustomBaseRepository_Mongo<SHHQGVirtualCards, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public SHHQGVirtualCardsRepository() : base()
        {

        }

        #endregion
    }
}
