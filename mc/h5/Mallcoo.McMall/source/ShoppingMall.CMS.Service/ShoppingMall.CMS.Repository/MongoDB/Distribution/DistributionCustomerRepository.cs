using ShoppingMall.Entity;
using ShoppingMall.Enum.Distribution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    public class DistributionCustomerRepository : ShoppingMallBaseLogRepository_Mongo<DistributionCustomer, long>
    {
        public void UpdateBinding(long id, DisBindingStatus bindingStatus, DateTime bindingStartTime)
        {
            base.UpdateOne(t => t.ID == id, o => o
            .Set(t => t.BindingStatus, bindingStatus)
            .Set(t => t.BindingStartTime, bindingStartTime)
            );
        }
    }
}
