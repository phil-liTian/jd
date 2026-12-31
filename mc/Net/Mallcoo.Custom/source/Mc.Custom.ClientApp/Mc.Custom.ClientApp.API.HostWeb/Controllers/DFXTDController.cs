using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Repository.DFXTD;
using Mc.Custom.ClientApp.Service.ContractModel.DFXTD;
using Mc.Custom.Entity.DFXTD;
using Mc.MallCardHelper;
using Mc.OpenPlatform.ClientApp.Code;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    /// <summary>
    /// 东方新天地
    /// </summary>
    public class DFXTDController : BaseApiController
    {
        private static DFXTDShopRepo _DFXTDShopRepo => RepositoryContainer.Resolve<DFXTDShopRepo>();
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<string>> GetPrevBonus(DFXTDShopRequest request)
        {
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.Mallid,
                UserID = UID
            });
            if (user.Code != 1)
                return new ResponseModel<string> { Code = (int)ClientCode.Fail, Message = "查询会员信息失败" };
            var args = new List<string>();
            args.Add(user.Data.Mobile);
            var res = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam { Method = "GetMemberInfoByCardNo", MallID = request.Mallid, Args = args });
            return new ResponseModel<string> { Code = res.Code, Data = res.Data };
        }
        /// <summary>
        /// 获取商铺
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<DFXTDShop>>> GetShops(DFXTDShopListRequest request)
        {
            if (request.ShopIds == null)
                return new ResponseModel<List<DFXTDShop>>();
            var shops = await _DFXTDShopRepo.GetListAsync(d =>request.ShopIds.Contains(d.ShopID)&& d.MallID == request.Mallid && d.IsDel == false);
            return new ResponseModel<List<DFXTDShop>> { Code = (int)ClientCode.Success, Data = shops };
        }
    }
}
