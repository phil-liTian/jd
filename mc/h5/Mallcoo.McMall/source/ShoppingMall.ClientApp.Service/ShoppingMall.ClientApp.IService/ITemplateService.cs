using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.IService
{
    public interface ITemplateService
    {
        ResponseModel<FocusPhotosList> GetFocusPhotosList(long mid);
    }
}
