using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Entity
{
    public class WxMiniAppHistory : BaseEntity, IAutoIncr<long>
    {
        /// <summary>
        /// 小程序创建修改历史ID
        /// </summary>
        public long ID { get; set; }
    }
}
