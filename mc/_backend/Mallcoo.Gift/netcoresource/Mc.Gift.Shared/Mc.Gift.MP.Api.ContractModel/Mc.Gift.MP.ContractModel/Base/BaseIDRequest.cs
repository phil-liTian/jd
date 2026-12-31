using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Base
{
    public class BaseIDRequest : BaseMallIDRequest
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return $"ID:{ID},MallID:{MallID}";
        }
    }
}
