using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shop.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shop.Param
{
    public class UpdateShopListParam : BaseParam
    {
        /// <summary>
        /// 商家列表
        /// </summary>
        public List<UpdateShopModel> ShopList;

    }
}
