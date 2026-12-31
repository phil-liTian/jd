using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD
{
    public abstract class BaseRequest
    {
        public abstract bool InvalidParams();

        public abstract string DisposeResponseContent(string JsonResponse);
    }
}
