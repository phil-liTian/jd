using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.IService
{
    public interface IChosenService
    {
        ResponseModel<ChosenList> GetList(long mid);

        //ResponseModel<ChosenList> GetChosenCategoryList(long mid);

        //ResponseModel<ChosenList> GetProductCategoryList(long mid);

        //ResponseModel<ChosenList> GetProductList(long mid);
    }
}
