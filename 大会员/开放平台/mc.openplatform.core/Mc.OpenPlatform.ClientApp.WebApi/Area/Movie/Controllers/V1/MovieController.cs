using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Movie.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Movie.Param;
using Mc.OpenPlatform.ClientApp.WebApi.Core;
using Mc.OpenPlatform.ClientApp.Service.Movie;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Movie.Controllers.V1
{
    /// <summary>
    /// 电影接口
    /// </summary>
    [Route("Movie/v1")]
    public class MovieController : BaseController
    {
        //#region 初始化

        ///// <summary>
        ///// 电影服务
        ///// </summary>
        //private static MovieService movieService = new MovieService();

        //#endregion


        //#region 影院列表

        ///// <summary>
        ///// 获取影院列表
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("GetCinemaList")]
        //public async Task<APIResponse<IEnumerable<CinemaModel>>> GetCinemaList()
        //{
        //    var result = new APIResponse<IEnumerable<CinemaModel>>();
        //    var BasicInfo = GetBasicInfo();

        //    if (BasicInfo.MallID <= 0)
        //    {
        //        return ResponseBuilder.Create<IEnumerable<CinemaModel>>(ClientCode.ParamsError);
        //    }

        //    result = await movieService.GetCinemaList(BasicInfo.MallID);

        //    return result;
        //}
        //#endregion

        //#region 影院详情

        ///// <summary>
        ///// 影院详情
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("GetCinemaDetail")]
        //public async Task<APIResponse<CinemaDetailModel>> GetCinemaDetail([FromBody]GetCinemaDetailParam param)
        //{
        //    var result = new APIResponse<CinemaDetailModel>();

        //    var BasicInfo = GetBasicInfo();
        //    if (BasicInfo == null)
        //    {
        //        return ResponseBuilder.Create<CinemaDetailModel>(ClientCode.BasicInfoIsNull);
        //    }

        //    if (BasicInfo.MallID <= 0)
        //    {
        //        return ResponseBuilder.Create<CinemaDetailModel>(ClientCode.ParamsError);
        //    }
        //    if (param==null || param.McShopID <= 0)
        //    {
        //        return ResponseBuilder.Create<CinemaDetailModel>(ClientCode.ParamsError);
        //    }

        //    result = await movieService.GetCinemaDetail(BasicInfo.MallID, param.McShopID);
        //    if (result.Data != null)
        //    {
        //        string url = string.Format("{0}a/home/{1}/shop/detail?id={2}", WebConfig.SiteDomain_WebSite, BasicInfo.MallID, param.McShopID);
        //        result.Data.Url = result.Data.EnableSellTicket ? url : string.Empty;
        //    }

        //    return result;
        //}
        //#endregion

        //#region 影片列表（某天）

        ///// <summary>
        ///// 影片列表
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("GetFilmList")]
        //public async Task<APIResponse<List<FilmModel>>> GetFilmList([FromBody]GetFilmListParam param)
        //{
        //    var result = new APIResponse<List<FilmModel>>();

        //    if (param == null || param.McShopID <= 0)
        //    {
        //        return ResponseBuilder.Create<List<FilmModel>>(ClientCode.ParamsError);
        //    }

        //    result = await movieService.GetFilmList(param.McShopID,param.ShowDate);

        //    return result;
        //}
        //#endregion

        //#region 影片详情

        ///// <summary>
        ///// 影片详情
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("GetFilmDetail")]
        //public async Task<APIResponse<FilmDetailModel>> GetFilmDetail([FromBody]GetFilmDetailParam param)
        //{
        //    var result = new APIResponse<FilmDetailModel>();

        //    if (param == null || param.McShopID <= 0 || string.IsNullOrWhiteSpace(param.FilmID))
        //    {
        //        return ResponseBuilder.Create< FilmDetailModel> (ClientCode.ParamsError);
        //    }

        //    result = await movieService.GetFilmDetail(param.McShopID,param.FilmID);

        //    return result;
        //}

        //#endregion

        //#region 排片计划（某天）

        ///// <summary>
        ///// 排片计划
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("GetPlayList")]
        //public async Task<APIResponse<List<FilmPlayModel>>> GetPlayList([FromBody]GetPlayListParam param)
        //{
        //    var result = new APIResponse<List<FilmPlayModel>>();

        //    if (param == null || param.McShopID <= 0 || string.IsNullOrWhiteSpace(param.FilmID))
        //    {
        //        return ResponseBuilder.Create<List<FilmPlayModel>>(ClientCode.ParamsError);
        //    }

        //    result = await movieService.GetPlayList(param.McShopID,param.FilmID, param.ShowDate);

        //    return result;
        //}
        //#endregion

       

    }
}
