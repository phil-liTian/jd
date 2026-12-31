using Mc.Mall.Code;
using Mc.Tuan.API.ContractModel.Customization;
using Mc.Tuan.API.ContractModel.Dto;
using Mc.Tuan.API.ContractModel.TuanList;
using Mc.Tuan.Code;
using Mc.Tuan.Enum;
using Mc.Tuan.Service.Abstract;
using Mc.Tuan.Util;
using Mc.Tuan.Util.Cache;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using MySqlX.XDevAPI.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.Controllers
{
    /// <summary>
    /// 定制
    /// </summary>
    public class CustomizationController : BaseApiController
    {
        #region 业务与构造
        ITuanService _tuanService = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanService>();
        ITuanQueryService _tuanQueryService = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanQueryService>();
        #endregion

        #region 定制团购列表
        /// <summary>
        /// 定制团购列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<TuanListResponseModel> GetTuanList(GetTuanListRequest request)
        {
            var result = new TuanListResponseModel();
            if (request == null || request.MallID < 1)
            {
                result.Code = Code.APIResponseCode.ParamsError.GetValue();
                result.Message = "参数错误";
                return result;
            }
            List<CategoryDto> categoryList = 
            categoryList = await TradeCache.Instance().GetCache($"getcategorylist-{request.MallID}", async () =>
            {
                return await _tuanQueryService.CategoryList(request.MallID);
            }, 60, true);

            result = await TradeCache.Instance().GetCache(request.GetCacheKey(), async () =>
            {
                return await _tuanService.GetTuanList(request,categoryList);
            }, 5, request.PageIndex < 3);

            if (result.Code == APIResponseCode.Success.GetValue())
            {
                var globalconfig = await _tuanQueryService.GetGlobalConfig(request.MallID);
                result.Data.TuanListType = globalconfig == null ? 0 : (int)globalconfig.TuanListType;
                result.Data.ServerTime = Tuan.Util.Common.ConvertDateTimeInt(DateTime.Now);
                result.Data.ShowSoldout = globalconfig == null ? false : globalconfig.ShowSoldout;
                result.Data.TuanImageShowType = globalconfig == null || globalconfig.ImageShowType == TuanImageShowType.None ? 1 : (int)globalconfig.ImageShowType;
                return result;
            }
            else
            {
                return new TuanListResponseModel() { Code = result.Code, Message = result.Message };
            }
        }

        #endregion

    }
}
