using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shop.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shop.Param;
using Mc.OpenPlatform.ClientApp.WebApi.Area;
using Mc.OpenPlatform.ClientApp.Service.Shop;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using Mc.Tuan.API.ContractModel;


namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Shop.Controllers.V1
{
    /// <summary>
    /// 商家
    /// </summary>
    [Route("Shop/v1")]
    public class ShopController : BaseController
    {

        #region 初始化

        /// <summary>
        /// 商家服务
        /// </summary>
        private static ShopService shopService = new ShopService();

        #endregion



        /// <summary>
        /// 获取商家列表(Suggest)
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Suggest")]
        public async Task<APIResponse<IEnumerable<ShopSuggestModel>>> Suggest([FromBody]GetShopListParam param)
        {
            var result = new APIResponse<IEnumerable<ShopSuggestModel>>();
            var BasicInfo = GetBasicInfo();

            if (BasicInfo.MallID <= 0)
            {
                return ResponseBuilder.Create<IEnumerable<ShopSuggestModel>>(ClientCode.ParamsError);
            }

            result = await shopService.GetListSuggest(BasicInfo.MallID, HttpUtility.UrlDecode(param.Keyword), param.Count, param.FloorID);

            return result;
        }


        /// <summary>
        /// 获取商家列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetList")]
        public async Task<APIResponse<IEnumerable<ShopModel>>> GetList([FromBody]GetShopListParam param)
        {
            var result = new APIResponse<IEnumerable<ShopModel>>();
            var BasicInfo = GetBasicInfo();

            if (BasicInfo.MallID <= 0)
            {
                return ResponseBuilder.Create<IEnumerable<ShopModel>>(ClientCode.ParamsError);
            }

            param.PageSize = param.PageSize.HasValue ? param.PageSize : int.MaxValue;
            result = await shopService.GetListAsync(BasicInfo.MallID, HttpUtility.UrlDecode(param.Keyword), param.FloorID, param.BlockID, param.CommercialTypeID, param.PageIndex, param.PageSize.Value);

            return result;
        }

        /// <summary>
        /// 商场ID获取商家列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetListByMall")]
        public async Task<APIResponse<IEnumerable<ShopModelByMall>>> GetListByMall([FromBody]GetShopListByMallParam param)
        {
            var result = new APIResponse<IEnumerable<ShopModelByMall>>();
            if (param.MallID <= 0)
            {
                return ResponseBuilder.Create<IEnumerable<ShopModelByMall>>(ClientCode.ParamsError);
            }
            param.PageSize = param.PageSize.HasValue ? param.PageSize : int.MaxValue;
            result = await shopService.GetListByMallAsync(param.MallID, param.PageIndex, param.PageSize.Value);
            return result;
        }

        /// <summary>
        /// 获取商家详情
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetDetail")]
        public async Task<APIResponse<ShopDetailModel>> GetDetail([FromBody]GetShopDetailParam param)
        {
            var result = new APIResponse<ShopDetailModel>();

            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                return ResponseBuilder.Create<ShopDetailModel>(ClientCode.BasicInfoIsNull);
            }

            if (BasicInfo.MallID <= 0)
            {
                return ResponseBuilder.Create<ShopDetailModel>(ClientCode.ParamsError);
            }
            if (param.McShopID.HasValue && param.McShopID <= 0)
            {
                return ResponseBuilder.Create<ShopDetailModel>(ClientCode.ParamsError);
            }
            if (!param.McShopID.HasValue && string.IsNullOrWhiteSpace(param.CrmShopID) && string.IsNullOrWhiteSpace(param.DevShopID))
            {
                return ResponseBuilder.Create<ShopDetailModel>(ClientCode.ParamsError);
            }

            //换取商家ID
            var shopId = await shopService.GetShopID(BasicInfo.MallID, param.McShopID, param.CrmShopID, param.DevShopID, BasicInfo.DevID);
            if (shopId == 0)
            {
                return ResponseBuilder.Create<ShopDetailModel>(ClientCode.ShopDataIsNull);
            }

            //获取商家详情
            result = await shopService.GetDetailAsync(BasicInfo.MallID, shopId);

            return result;
        }



        /// <summary>
        /// 同步商家数据
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Update")]
        public async Task<APIResponse> Update([FromBody]UpdateShopListParam param)
        {
            var result = new APIResponse();

            if (param == null || param.ShopList == null || !param.ShopList.Any())
                return ResponseBuilder.Create(ClientCode.ParamsError);

            var BasicInfo = GetBasicInfo();
            if (BasicInfo.MallID <= 0)
            {
                return ResponseBuilder.Create(ClientCode.ParamsError);
            }

            result = await shopService.UpdateAsync(BasicInfo.MallID, BasicInfo.AppID, param);

            return result;
        }

        /// <summary>
        /// 同步商户属性字段
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Update/ByID")]
        public async Task<APIResponse> UpdateShopField([FromBody]UpdateShopFieldParam param)
        {
            var result = new APIResponse();

            if (param == null)
                return ResponseBuilder.Create(ClientCode.ParamsError);

            var BasicInfo = GetBasicInfo();
            if (BasicInfo.MallID <= 0)
            {
                return ResponseBuilder.Create(ClientCode.ParamsError);
            }
            if (param.McShopID.HasValue && param.McShopID <= 0)
            {
                return ResponseBuilder.Create(ClientCode.ParamsError);
            }
            if (!param.McShopID.HasValue && string.IsNullOrWhiteSpace(param.CrmShopID) && string.IsNullOrWhiteSpace(param.DevShopID))
            {
                return ResponseBuilder.Create(ClientCode.ParamsError);
            }

            //获取商家ID
            var shopId = await shopService.GetShopID(BasicInfo.MallID, param.McShopID, param.CrmShopID, param.DevShopID, BasicInfo.DevID);
            if (shopId == 0)
            {
                return ResponseBuilder.Create(ClientCode.ShopDataIsNull);
            }

            result = await shopService.UpdateShopField(BasicInfo.MallID, BasicInfo.AppID, shopId, param);

            return result;
        }



        /// <summary>
        /// 获取商户活动优惠团购
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetActList")]
        public async Task<APIResponse<ActListsModel>> GetActList([FromBody]GetActListParam param)
        {
            var result = new APIResponse<ActListsModel>();
            result.Data = new ActListsModel();

            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                return ResponseBuilder.Create<ActListsModel>(ClientCode.BasicInfoIsNull);
            }

            if (BasicInfo.MallID <= 0)
            {
                return ResponseBuilder.Create<ActListsModel>(ClientCode.ParamsError);
            }
            if (param.McShopID.HasValue && param.McShopID <= 0)
            {
                return ResponseBuilder.Create<ActListsModel>(ClientCode.ParamsError);
            }
            if (!param.McShopID.HasValue && string.IsNullOrWhiteSpace(param.CrmShopID) && string.IsNullOrWhiteSpace(param.DevShopID))
            {
                return ResponseBuilder.Create<ActListsModel>(ClientCode.ParamsError);
            }

            //换取商家ID
            var shopId = await shopService.GetShopID(BasicInfo.MallID, param.McShopID, param.CrmShopID, param.DevShopID, BasicInfo.DevID);
            if (shopId == 0)
            {
                return ResponseBuilder.Create<ActListsModel>(ClientCode.ShopDataIsNull);
            }

            var SGModelList = new List<SGModel>();
            var SAModelList = new List<SAModel>();
            var SPModelList = new List<SPModel>();

            try
            {
                var request = new GetShopTuanListRequest() { MallID = BasicInfo.MallID, ShopID = shopId };
                var res = await Mc.Tuan.Service.Client.APIClient.GetInstance.GetShopTuanListAsync(request);

                if (res.Code == 1 && res.Data.Tuans != null && res.Data.Tuans.Any())
                {
                    SGModelList = res.Data.Tuans.Select(o => new SGModel()
                    {
                        GrouponID = o.ID,
                        Name = o.Name,
                        Photo = Mc.Web.Util.ImageUtility.GetPhotoByUrl(o.BigImage),
                        MarketPrice = o.MarketPrice,
                        Price = o.Price,
                        StartTime = o.BeginTime,
                        EndTime = o.EndTime,
                        Stock = o.Stock
                    }).ToList();
                }

                var actRes = await shopService.GetActListAsync(BasicInfo.MallID, shopId);

                if (actRes != null && actRes.Code == 1)
                {
                    if (actRes.Data != null && actRes.Data.SAModelList != null && actRes.Data.SAModelList.Any())
                    {
                        SAModelList = actRes.Data.SAModelList.Select(t => new SAModel()
                        {
                            ActivityID = t.ID,
                            Name = t.Name,
                            Photo = Mc.Web.Util.ImageUtility.GetPhotoByUrl(t.Photo),
                            StartTime = t.StartTime,
                            EndTime = t.EndTime
                        }).ToList();
                    }

                    if (actRes.Data != null && actRes.Data.SPModelList != null && actRes.Data.SPModelList.Any())
                    {
                        SPModelList = actRes.Data.SPModelList.Select(t => new SPModel()
                        {
                            PromotionID = t.ID,
                            Name = t.Name,
                            Photo = Mc.Web.Util.ImageUtility.GetPhotoByUrl(t.Photo),
                            StartTime = t.StartTime,
                            EndTime = t.EndTime
                        }).ToList();
                    }
                }
            }
            catch (Exception e)
            {
                return ResponseBuilder.Create<ActListsModel>(ClientCode.Error);
            }
            result.Code = 1;
            result.Data.SAModelList = SAModelList;
            result.Data.SPModelList = SPModelList;
            result.Data.SGModelList = SGModelList;


            return result;
        }

        /// <summary>
        /// 根据商户ID获取第三方商户信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ThirdParty/GetList")]
        public async Task<APIResponse<ThirdPartyShopListModel>> GetThirdPartyShopListByShopID([FromBody]GetThirdPartyShopListParam param)
        {
            APIResponse<ThirdPartyShopListModel> result = new APIResponse<ThirdPartyShopListModel>();
            result.Data = new ThirdPartyShopListModel();

            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                return ResponseBuilder.Create<ThirdPartyShopListModel>(ClientCode.BasicInfoIsNull);
            }

            if (BasicInfo.MallID <= 0)
            {
                return ResponseBuilder.Create<ThirdPartyShopListModel>(ClientCode.ParamsError);
            }
            if (param.McShopID.HasValue && param.McShopID <= 0)
            {
                return ResponseBuilder.Create<ThirdPartyShopListModel>(ClientCode.ParamsError);
            }
            if (!param.McShopID.HasValue && string.IsNullOrWhiteSpace(param.CrmShopID) && string.IsNullOrWhiteSpace(param.DevShopID))
            {
                return ResponseBuilder.Create<ThirdPartyShopListModel>(ClientCode.ParamsError);
            }

            //换取商家ID
            var shopId = await shopService.GetShopID(BasicInfo.MallID, param.McShopID, param.CrmShopID, param.DevShopID, BasicInfo.DevID);
            if (shopId == 0)
            {
                return ResponseBuilder.Create<ThirdPartyShopListModel>(ClientCode.ShopDataIsNull);
            }

            result = await shopService.GetThirdPartyShopListByShopID(shopId, BasicInfo.MallID);

            return result;
        }


    }
}
