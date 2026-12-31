using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.HJ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.HJ
{

    public class HJComponentsCustomRepository : CustomBaseRepository_Mongo<HJComponentsConfig, long>
    {
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public HJComponentsCustomRepository() : base()
        {

        }

    }
}