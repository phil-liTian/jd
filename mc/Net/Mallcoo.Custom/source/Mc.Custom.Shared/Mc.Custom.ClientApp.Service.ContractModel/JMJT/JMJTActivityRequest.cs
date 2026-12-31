using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.JMJT
{
    public class JMJTActivityRequest: BaseMallIdUIDRequest
    {
        /// <summary>
        /// 活动id
        /// </summary>
        public long ActivityId { get; set; }
        public override string verify()
        {
            if (ActivityId<=0)
            {
                return "活动id不正确";
            }
            return base.verify();
        }
    }

    public class JMJTActivitySuccessRequest: JMJTActivityRequest
    {
        public override string verify()
        {

            return base.verify();
        }
    }
}
