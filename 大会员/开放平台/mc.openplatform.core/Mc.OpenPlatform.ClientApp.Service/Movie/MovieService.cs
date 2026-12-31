using Mc.Mall.Client;
using Mc.Mall.Enum;
using Mc.Mall.Service.ContractModel;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Movie.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmitMapper;
using EmitMapper.MappingConfiguration;

namespace Mc.OpenPlatform.ClientApp.Service.Movie
{
    /// <summary>
    /// 电影 电影接口 Movie已经下线，所以这部分不用迭代2023-11-03，查了一下2023-01-01到2023-11-03都没有访问记录 by wulefu
    /// </summary>
    public class MovieService
    {
        //#region 获取影院列表

        ///// <summary>
        ///// 获取影院列表
        ///// </summary>
        ///// <param name="mallId">商场编号</param>
        ///// <returns>影院列表</returns>
        //public async Task<APIResponse<IEnumerable<CinemaModel>>> GetCinemaList(long mallId)
        //{
        //    var result = new APIResponse<IEnumerable<CinemaModel>>();
        //    var request = new GetShopListRequest() { MallID = mallId, ShopType = ShopType.Cinema };
        //    var response = await APIClient.GetInstance.GetShopListAsync(request);
        //    if (response.Code != 1)
        //    {
        //        result.Code = -1;
        //        result.Message = response.Message;
        //        return result;
        //    }
        //    if (response.Data == null || response.Data.Count == 0)
        //    {
        //        return ResponseBuilder.Create<IEnumerable<CinemaModel>>(ClientCode.DataIsNull);
        //    }

        //    result.Code = 1;
        //    result.Data = response.Data.Select(t => new CinemaModel
        //    {
        //        McShopID = t.ShopID,
        //        Name = t.ShopName,
        //        Logo = Mc.Web.Util.ImageUtility.GetPhotoByUrl(t.Logo),
        //        Photo = Mc.Web.Util.ImageUtility.GetPhotoByUrl(t.Photo),
        //        FloorID = t.FloorID,
        //        FloorName = t.FloorName,
        //        DoorNo = t.DoorNo
        //    }).ToList();

        //    return result;
        //}


        //#endregion

        //#region 获取影院详情

        ///// <summary>
        ///// 获取影院详情
        ///// </summary>
        ///// <param name="shopId">商户编号</param>
        ///// <param name="mallId">商场编号</param>
        ///// <returns>商户信息</returns>
        //public async Task<APIResponse<CinemaDetailModel>> GetCinemaDetail(long mallId, long shopId)
        //{
        //    var result = new APIResponse<CinemaDetailModel>();

        //    var request = new GetShopInfoRequest() { MallID = mallId, ShopID = shopId };
        //    var response = await APIClient.GetInstance.GetShopInfoAsync(request);
        //    if (response.Code != 1)
        //    {
        //        result.Code = -1;
        //        result.Message = response.Message;
        //        return result;
        //    }

        //    if (response.Data == null)
        //    {
        //        return ResponseBuilder.Create<CinemaDetailModel>(ClientCode.DataIsNull);
        //    }

        //    //获取电影配置信息
        //    var movieConfig = await GetMovieConfig(shopId);

        //    result.Code = 1;
        //    result.Data = new CinemaDetailModel
        //    {
        //        McShopID = response.Data.ShopID,
        //        Name = response.Data.ShopName,
        //        Logo = Mc.Web.Util.ImageUtility.GetPhotoByUrl(response.Data.Logo),
        //        Photo = Mc.Web.Util.ImageUtility.GetPhotoByUrl(response.Data.Photo),
        //        FloorID = response.Data.FloorID,
        //        FloorName = response.Data.BlockName,
        //        DoorNo = response.Data.DoorNo,
        //        Phone = response.Data.Phone,
        //        Desc = response.Data.Desc,

        //        //EnableThirdPartyAPI = movieConfig.EnableThirdPartyAPI,
        //        EnableSellTicket= movieConfig.EnableSellTicket
        //    };

        //    return result;
        //}
        //#endregion


        //#region 影院配置（关联猫酷商家和蜘蛛网影院）

        //public async Task<MovieConfigModel> GetMovieConfig(long shopId)
        //{
        //    var config = new MovieConfigModel();

        //    var requestMovie = new MovieClientModel.GetMovieConfigRequest() { ShopID = shopId };
        //    var responseMovie = await Mc.Movie.Client.APIClient.GetInstance.GetMovieConfigAsync(requestMovie);
        //    if (responseMovie.Code == 1 && responseMovie.Data != null)
        //    {
        //        config.EnableThirdPartyAPI = responseMovie.Data.ConfigType == ConfigType.Other ? true : false;
        //        config.EnableSellTicket = responseMovie.Data.IsStateType == IsStateType.Ticket ? true : false;
        //        config.CinemaID = responseMovie.Data.PartnerMovieID;
        //    }
        //    else
        //    {
        //        config.EnableThirdPartyAPI = false;
        //        config.EnableSellTicket = false;
        //    }

        //    return config;
        //}

        //#endregion

        //#region 影片列表（某天或所有影片）

        ///// <summary>
        ///// 影片列表
        ///// </summary>
        ///// <param name="shopId">商家ID</param>
        ///// <param name="dt">日期</param>
        ///// <returns></returns>
        //public async Task<APIResponse<List<FilmModel>>> GetFilmList(long shopId, DateTime? dt)
        //{
        //    var result = new APIResponse<List<FilmModel>>();

        //    //获取电影配置信息
        //    var movieConfig = await GetMovieConfig(shopId);
        //    if (movieConfig == null || !movieConfig.EnableThirdPartyAPI)
        //    {
        //        return ResponseBuilder.Create<List<FilmModel>>(ClientCode.DisableThirdPartyAPI);
        //    }

        //    var request = new MovieClientModel.SpiderOneDayMovieRequest() { cinemaID= movieConfig.CinemaID, dt=dt };
        //    var response = await Mc.Movie.Client.APIClient.GetInstance.GetCinemaMovieListAsync(request);
        //    if (response.Code != 1)
        //    {
        //        result.Code = -1;
        //        result.Message = response.Message;
        //        return result;
        //    }
        //    if (response.Data == null || response.Data.Count == 0)
        //    {
        //        return ResponseBuilder.Create<List<FilmModel>>(ClientCode.DataIsNull);
        //    }
            
        //    var playLis = ObjectMapperManager.DefaultInstance.GetMapper<List<MovieClientModel.SpiderMovieModel>, List<FilmModel>>(
        //         new DefaultMapConfig().MatchMembers((x, y) => {
        //             return x.ToLower() == y.ToLower() ? true : x == y;
        //         })).Map(response.Data);

        //    //影片列表
        //    var filmList = new List<FilmModel>();
        //    IEnumerable<IGrouping<string, FilmModel>> filmGroupList = playLis.OrderBy(s => s.FilmID).GroupBy(m => m.FilmID);
        //    foreach (var item in filmGroupList)
        //    {
        //        filmList.Add(item.FirstOrDefault());
        //    }

        //    result.Code = 1;
        //    result.Data = filmList;

        //    return result;
        //}

        //#endregion

        //#region 影片详情

        ///// <summary>
        ///// 影片详情
        ///// </summary>
        ///// <param name="shopId">商家ID</param>
        ///// <param name="filmId"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<FilmDetailModel>> GetFilmDetail(long shopId,string filmId)
        //{
        //    var result = new APIResponse<FilmDetailModel>();

        //    //获取电影配置信息
        //    var movieConfig = await GetMovieConfig(shopId);
        //    if (movieConfig == null || !movieConfig.EnableThirdPartyAPI)
        //    {
        //        return ResponseBuilder.Create<FilmDetailModel>(ClientCode.DisableThirdPartyAPI);
        //    }

        //    var request = new MovieClientModel.SpiderMovieDatailRequest() {  filmId = filmId };
        //    var response = await Mc.Movie.Client.APIClient.GetInstance.GetCinemaMovieDetailAsync(request);
        //    if (response.Code != 1)
        //    {
        //        result.Code = -1;
        //        result.Message = response.Message;
        //        return result;
        //    }
        //    if (response.Data == null )
        //    {
        //        return ResponseBuilder.Create<FilmDetailModel>(ClientCode.DataIsNull);
        //    }

        //    result.Code = 1;
        //    result.Data = ObjectMapperManager.DefaultInstance.GetMapper<MovieClientModel.SpiderMovieDatailModel, FilmDetailModel>(
        //         new DefaultMapConfig().MatchMembers((x, y) => {
        //             return x.ToLower() == y.ToLower() ? true : x == y;
        //         })).Map(response.Data);

        //    return result;
        //}
        //#endregion

        //#region 排片计划（某个影片某天）

        ///// <summary>
        ///// 排片计划
        ///// </summary>
        ///// <param name="shopId"></param>
        ///// <param name="filmId"></param>
        ///// <param name="dt"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<List<FilmPlayModel>>> GetPlayList(long shopId,string filmId, DateTime? dt)
        //{
        //    var result = new APIResponse<List<FilmPlayModel>>();

        //    //获取电影配置信息
        //    var movieConfig = await GetMovieConfig(shopId);
        //    if (movieConfig == null || !movieConfig.EnableThirdPartyAPI)
        //    {
        //        return ResponseBuilder.Create<List<FilmPlayModel>>(ClientCode.DisableThirdPartyAPI);
        //    }

        //    var request = new MovieClientModel.SpiderMoviePlayRequest() { cinemaID = movieConfig.CinemaID,filmId=filmId, dt = dt };
        //    var response = await Mc.Movie.Client.APIClient.GetInstance.GetMoviePlayListAsync(request);
        //    if (response.Code != 1)
        //    {
        //        result.Code = -1;
        //        result.Message = response.Message;
        //        return result;
        //    }
        //    if (response.Data == null || response.Data.Count==0)
        //    {
        //        return ResponseBuilder.Create<List<FilmPlayModel>>(ClientCode.DataIsNull);
        //    }

        //    result.Code = 1;
        //    result.Data = ObjectMapperManager.DefaultInstance.GetMapper<List<MovieClientModel.SpiderMovieModel>, List<FilmPlayModel>>(
        //         new DefaultMapConfig().MatchMembers((x, y) => {
        //             return x.ToLower() == y.ToLower() ? true : x == y;
        //         })).Map(response.Data);

        //    return result;
        //}
        //#endregion

    }
}
