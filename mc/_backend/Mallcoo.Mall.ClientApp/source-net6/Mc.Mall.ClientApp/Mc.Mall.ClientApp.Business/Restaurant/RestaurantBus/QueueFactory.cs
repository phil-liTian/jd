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
        private readonly MeiWeiQueTac meiWeiQueTac;

        public QueueFactory(MeiWeiQueTac meiWeiQueTac)
        {
            this.meiWeiQueTac = meiWeiQueTac;
        }

        public IQueue CreateShopQueue(QueuePlatForm queuePlatForm)
        {
            switch (queuePlatForm)
            {
                case QueuePlatForm.MeiWeiBuYongDeng:
                    return meiWeiQueTac;
                default: return null;
            }
        }
    }
}
