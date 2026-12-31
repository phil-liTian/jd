using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Business.Restaurant.RestaurantBus
{
    public class QueueFactory
    {
        public static IQueue CreateShopQueue(QueuePlatForm queuePlatForm)
        {
            switch (queuePlatForm)
            {
                case QueuePlatForm.MeiWeiBuYongDeng:
                    return new MeiWeiQueTac();
                default: return null;
            }
        }
    }
}
