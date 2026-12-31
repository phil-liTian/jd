using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Base
{
    public class BaseMallIDRequest : BaseRequest
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return $"mallid:{MallID}";
        }
    }
}
