using ShoppingMall.ContractModel;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Service.ThirdPlatform.Param;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.ThirdPlatform
{
    /// <summary>
    /// 第三方平台
    /// </summary>
    public interface IThirdPlatformService
    {

        ProductSource3TP ProductSource3TP { get; }

        Task<ResponseModel> OrderPreCheck(ThirdOrderCheckParam param);
    }
}
