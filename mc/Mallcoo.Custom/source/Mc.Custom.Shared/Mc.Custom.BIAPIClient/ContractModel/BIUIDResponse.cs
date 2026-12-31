using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.BIAPIClient.ContractModel
{
    public class BIUIDResponse
    {
        /// <summary>
        /// 用户id
        /// </summary>
        public string _uid_dim { get; set; }
        public long userId
        {
            get
            {
                long.TryParse(_uid_dim, out long uid);
                return uid;
            }
        }
    }
}
