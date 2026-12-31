using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.MySqlRepository
{
    /// <summary>
    /// 接口引用
    /// </summary>
    public interface IPaymentOrderRepository : IMySqlRepository<PaymentOrder>
    {
       
    }
}
