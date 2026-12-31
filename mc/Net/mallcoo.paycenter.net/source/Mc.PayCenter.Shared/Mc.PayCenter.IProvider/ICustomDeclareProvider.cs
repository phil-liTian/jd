using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.CustomDeclare;
using Mc.PayCenter.SDK.McNotify;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.IProvider
{
    public interface ICustomDeclareProvider
    {
        /// <summary>
        /// 订单报关
        /// </summary>
        /// <param name="shareOrder"></param>
        /// <returns></returns>
        Task<bool> OrderCustomDeclare(CustomDeclareOrder order,PaymentOrder paymentOrder);

        /// <summary>
        /// 查询报关
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<bool> QueryCustomDeclare(CustomDeclareOrder order, PaymentOrder paymentOrder);
    }
}
