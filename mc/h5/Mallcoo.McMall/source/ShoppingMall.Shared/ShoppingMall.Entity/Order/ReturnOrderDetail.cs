using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    public class ReturnOrderDetail : Repository.IEntity.IEntity<long>
    {
        public long ID { get; set; }
    }
}
