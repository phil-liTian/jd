using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.SYGJ
{
    public class SYGJCollectionRecord: LAPIMallCardEntity
    {
        /// <summary>
        /// 二维码参数
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActivityId { get; set; }
    }
}
