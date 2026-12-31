using Mc.ClientUser.Business.ReturnConsumerCenter.Tactics;
using Mc.ClientUser.ThirdPartAgent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.ReturnConsumerCenter
{
    public class ReturnConsumeFactory
    {
        public static async Task<ReturnConsumeSuper> HandlerFactory(long mallID)
        {
            var userhelper = await ThirdPartContext.GetUserHelper(mallID);
            //if (userhelper.IsThirdCRM())
            //{
            //    var mytype = await userhelper.CRMType(mallID);
            //    if (mytype == 3)
            //    {
            //        return new GroupReturnConsumeTac();;
            //    }

            //    return new ThirdReturnConsumeTac();
            //}
            //else
            //{
            //    return new ReturnConsumeTac();
            //}
            var crmType = await userhelper.CRMType(mallID);
            bool isThirdCRM = userhelper.IsThirdCRM();
            if (crmType == 3)
            {
                return new CRM2ReturnConsumeTac();
            }
            else if (crmType == 2 || crmType == 4 || crmType == 5)
            {
                return new CRM0ReturnConsumeTac();
            }
            else if (crmType == 6)
            {
                return new CRM3ReturnConsumeTac();
            }
            else
            {
                return new CRM1ReturnConsumeTac();
            }
        }
    }
}
