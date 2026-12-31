using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.IService
{
    public interface IExpressService
    {
        ResponseModel<ExpressList> GetList(long uid, long orderID);
    }
}
