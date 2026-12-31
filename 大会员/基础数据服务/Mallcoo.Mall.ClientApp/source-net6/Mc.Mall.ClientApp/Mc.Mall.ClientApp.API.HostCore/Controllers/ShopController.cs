using Mc.Mall.ClientApp.Service;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mobile.API.Util.Filters;
using Mc.Mall.ClientApp.API.HostCore.Util;
using Newtonsoft.Json.Linq;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 商户
    /// </summary>
    [ApiController]
    [Route("[controller]/[action]")]
    public class ShopController : BaseApiController
    {
        private readonly ShopService shopService;
        private readonly ShopConfigService scService;
        private readonly ShopQueueConfigService sqcService;
        private readonly MallCategoryService cateService;
        private readonly MallConfigService mcService;
        private readonly ShopCateringConfigService sccService;
        /// <summary>
        /// 赞
        /// </summary>
        private readonly LaudService laudService;
        /// <summary>
        /// 收藏
        /// </summary>
        private readonly FavoriteService favoriteService;

        public ShopController(ShopService shopService, ShopConfigService scService, ShopQueueConfigService sqcService, MallCategoryService cateService, MallConfigService mcService, ShopCateringConfigService sccService, LaudService laudService, FavoriteService favoriteService)
        {
            this.shopService = shopService;
            this.scService = scService;
            this.sqcService = sqcService;
            this.cateService = cateService;
            this.mcService = mcService;
            this.sccService = sccService;
            this.laudService = laudService;
            this.favoriteService = favoriteService;
        }

        #region 列表
        #region 商户列表
        /// <summary>
        /// 商户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<GetShopListResponse> GetList([FromBody]GetShopListRequest request)
        {
            return shopService.GetList(request);
        }
        #endregion

        #region 关键字搜索
        /// <summary>
        /// 关键字搜索
        /// </summary>
        /// <param name="request"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<GetShopListSearchResponse> GetListSearch(GetShopListRequest request)
        {
            return shopService.GetListSearch(request);
        }
        #endregion

        #region 业态列表
        /// <summary>
        /// 业态列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<GetMallCateListResponse> GetListMallCategory(GetMallCateListRequest request)
        {
            return cateService.GetList(request);
        }

        /// <summary>
        /// 二级业态列表（按一级业态Code查询）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<GetMallSubCateListResponse> GetListMallSubCategory(GetMallSubCateListRequest request)
        {
            return cateService.GetSubList(request);
        }
        #endregion

        #region 商户街区、楼层
        /// <summary>
        /// 商户街区、楼层
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<GetBlockAndFloorResponse> GetBlockAndFloor(GetBlockAndFloorRequest request)
        {
            return shopService.GetBlockAndFloor(request);
        }
        #endregion

        /// <summary>
        /// 商户街区
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<GetBlockResponse> GetBlock(GetBlockAndFloorRequest request)
        {
            return shopService.GetBlock(request);
        }
        #endregion

        #region 商户详情

        /// <summary>
        /// 获取该商户的ShopType
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<Enum.ShopType>> GetShopType(GetShopRequest request)
        {
            ResponseModel<Enum.ShopType> response = new ResponseModel<Enum.ShopType>();
            GetShopResponse result = await shopService.GetByMallIDAndShopID(request);
            response.Code = result.Code;
            response.Message = result.Message;
            if (result.Code == CodeEnum.Success.GetValue())
            {
                response.Data = result.Data.ShopType;
            }
            return response;
        }

        #region 影院商户相关接口
        /// <summary>
        /// 获取该商户的ShopType V2
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<Enum.ShopType>> GetShopTypeV2(GetShopRequest request)
        {
            var response = await shopService.GetByID(request.MallID, request.ID);
            return response;
        }

        ///// <summary>
        ///// 排片计划（某天某电影）列表
        ///// </summary>
        ///// <param name="cinemaID"></param>
        ///// <param name="filmId"></param>
        ///// <param name="sid"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<object> GetMoviePlayList(GetMoviePlayListRequest request)
        //{
        //    var nowTime = DateTime.Now;
        //    #region 获取时间
        //    switch (request.TimeType)
        //    {
        //        case 1: //今天

        //            break;
        //        case 2: //明天
        //            nowTime = nowTime.AddDays(1);
        //            break;
        //        case 3: //后天
        //            nowTime = nowTime.AddDays(2);
        //            break;
        //    }
        //    #endregion
        //    var movieRequest = new Movie.ClientApp.Service.ContractModel.SpiderMoviePlayRequest()
        //    {
        //        cinemaID = request.CinemaID,
        //        filmId = request.FilmId,
        //        mallID = request.MallID,
        //        shopId = request.ShopID,
        //        dt = nowTime
        //    };
        //    var response = await Mc.Movie.Client.APIClient.GetInstance.GetMoviePlayListAsync(movieRequest);
        //    return response;
        //}

        ///// <summary>
        ///// 电影海报列表
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<object> GetCinemaMoviePosterList(GetCinemaMoviePosterListRequest request)
        //{
        //    object response = null;
        //    var movieRequest = new Movie.ClientApp.Service.ContractModel.SpiderOneDayMovieRequest()
        //    {
        //        cinemaID = request.CinemaID,
        //        mallID = request.MallID,
        //        shopId = request.ShopID
        //    };
        //    //缓存键
        //    var cacheKey = Newtonsoft.Json.JsonConvert.SerializeObject(movieRequest);
        //    //缓存时间（2小时）
        //    int seconds = 2 * 60 * 60;
        //    response = await Service.Util.MemoryCacheUtil.GetInstance.GetValueAsync(cacheKey, async () =>
        //    {
        //        return await Mc.Movie.Client.APIClient.GetInstance.GetCinemaMoviePosterListAsync(movieRequest);
        //    }, seconds);
        //    return response;
        //}

        #endregion

        /// <summary>
        /// 商户详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetShopResponse> Get(GetShopRequest request)

        {
            GetShopResponse result = await shopService.GetByMallIDAndShopID(request);
            if (result.Code != CodeEnum.Success.GetValue())
            {
                return result;
            }

            ////商户配置信息（是否有评论）
            //GetShopConfigRequest reqSC = new GetShopConfigRequest()
            //{
            //    ShopID = request.ID,
            //    MallID = request.MallID
            //};
            //var resSC = await scService.GetByMallIDAndShopID(reqSC);
            //是否有评论配置
            var resMC = await mcService.Get(request.MallID);
            if (resMC == null)
            {
                result.Data.IsComment = true;
                //result.Code = resSC.Code;
                //result.Message = resSC.Message;
                //return result;
            }
            else
            {
                result.Data.IsComment = resMC.IsComment;
            }

            //是否有排号
            //GetShopQueueConfigRequest reqSQC = new GetShopQueueConfigRequest()
            //{
            //    ShopID = request.ID,
            //    MallID = request.MallID
            //};
            //var resSQC = await sqcService.GetByMallIDAndShopID(reqSQC);
            //if (resSQC.Code != CodeEnum.Success.GetValue())
            //{
            //    result.Data.HasQueue = false;
            //}
            //else
            //{
            //    result.Data.HasQueue = true;
            //}

            var res = await sccService.GetByMallIDAndShopID(new GetShopCateringConfigRequest { MallID = request.MallID, ShopID = request.ID });
            if (res.Code == 1)
            {
                result.Data.HasQueue = res.Data.HasQueue;
                result.Data.HasBook = res.Data.HasBook;
                result.Data.HasOrderDishes = res.Data.HasOrderDishes;
            }
            else
            {
                result.Data.HasQueue = false;
                result.Data.HasBook = false;
                result.Data.HasOrderDishes = false;
            }

            return result;
        }

        /// <summary>
        /// 根据ShopID获取BlockID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<long?> GetBlockIDByShopID(GetShopRequest request)
        {
            return await shopService.GetBlockIDByShopID(request);
        }
        #endregion

        #region 赞
        /// <summary>
        /// 查询是否已经点赞
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public Task<Service.ContractModel.ResponseModel<GetIsLaudData>> IsLaud(GetIsLaudModel request)
        {
            request.UID = UID;
            return laudService.IsLaud(request);
        }

        /// <summary>
        /// 点赞（或取消赞，暂无）
        /// </summary>
        /// <param name="request"></param>
        /// <returns>赞的数量</returns>
        [HttpPost]
        [CheckUserToken]
        public Task<Service.ContractModel.ResponseModel<long>> LaudInsertAsy(LaudModel request)
        {
            request.UID = UID;
            return laudService.InsertAsy(request);
        }
        #endregion

        #region 收藏
        [CheckUserToken]
        [HttpPost]
        public Task<GetShopListResponse> GetFavouriteList(GetFavouriteListRequest request)
        {
            request.Type = Enum.FavoriteType.Shop;
            request.UserID = UID;
            return shopService.GetFavouriteList(request);
        }

        /// <summary>
        /// 查询是否已经收藏
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public Task<Service.ContractModel.ResponseModel<bool>> IsCollection(GetIsCollectionModel request)
        {
            return favoriteService.IsCollection(request, UID);
        }

        /// <summary>
        /// 收藏或取消收藏
        /// </summary>
        /// <param name="request"></param>
        /// <param name="isCancel">true：取消；false：收藏</param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public Task<Service.ContractModel.ResponseModel<bool>> Favourite(FavouriteRequest request)
        {
            request.UID = UID;
            return favoriteService.InsertAsy(request);
        }
        #endregion

        #region 商户详情该商户所属的优惠和团购信息
        /// <summary>
        /// 商户详情该商户所属的优惠和团购信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<PGResponse> GetPG_ByShop(GetShopRequest shopRequest)
        {
            return await shopService.GetPG_ByShop(shopRequest);
        }

        /// <summary>
        /// XGZD 定制：商户详情该商户所属的优惠和团购信息（优惠仅展示一级分类为“会员礼遇”的数据）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<PGResponse> GetPG_ByShop_XGZD(GetShopRequest shopRequest)
        {
            return await shopService.GetPG_ByShop_XGZD(shopRequest);
        }
        #endregion

        #region 影院商户详情相关

        /// <summary>
        /// 影片滚屏
        /// </summary>
        /// <param name="shopRequest"></param>
        /// <returns></returns>
        [HttpPost]
        public JObject GetMoviePosterList(GetShopRequest shopRequest)
        {
            string url = string.Format("/Movie/ChinemaFilmList?sid={0}", shopRequest.ID);
            string result = ApiClient.Invoke(url);
            JObject jResult = JObject.Parse(result);
            return jResult;
        }

        /// <summary>
        /// 今日/明日/后天排片列表
        /// </summary>
        /// <param name="shopRequest"></param>
        /// <returns></returns>
        [HttpPost]
        public JObject GetMovieListOnScreenInDay(GetMovieShopRequest shopRequest)
        {
            DateTime dt = DateTime.Now;
            switch (shopRequest.Time)
            {
                case 1:
                    break;
                case 2:
                    dt = dt.AddDays(1);
                    break;
                case 3:
                    dt = dt.AddDays(2);
                    break;

            }
            string url = string.Format("/Movie/GetMovieListOnScreenInDayV1?sid={0}&fid={1}&dt={2}", shopRequest.ID, shopRequest.MovieID, dt);
            string result = ApiClient.Invoke(url);
            JObject jResult = JObject.Parse(result);
            return jResult;
        }

        #endregion
    }
}