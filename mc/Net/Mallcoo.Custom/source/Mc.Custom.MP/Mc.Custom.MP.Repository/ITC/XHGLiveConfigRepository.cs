using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.ITC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.ITC
{
    public class XHGLiveConfigRepository: CustomBaseRepository_Mongo<XHGLiveConfig, long>
    {
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public XHGLiveConfigRepository() : base()
        {

        }
    }
}
