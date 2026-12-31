using Mc.Tuan.Entity;
using Mc.Tuan.Enum;
using Mc.Tuan.MP.Business;
using Mc.Tuan.MP.WebSite.Filter;
using Mc.Tuan.MP.WebSite.Models;
using Mc.Tuan.MP.WebSite.Models.Model.Tuan;
using Mc.Tuan.MP.WebSite.Models.Tuan.Params;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Tuan.MP.WebSite.Controllers.Api
{
    /// <summary>
    /// 团购API接口
    /// </summary>
    //[AllowCrossSiteJsonApi]
    [EnableCors("Cors")]
    public class TuanApiController : BasicApiController
    {
        /// <summary>
        /// 此接口要求有团购查看的权限
        /// </summary>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.tuan_List)]
        [HttpPost]
        public async Task<ResponseModel<List<GetTuanListByIdsResponse>>> GetTuanListByIds(GetTuanListByIdsRequest request)
        {
            ResponseModel<List<GetTuanListByIdsResponse>> result = new ResponseModel<List<GetTuanListByIdsResponse>>();
            result.Code = 1;
            result.Data = new List<GetTuanListByIdsResponse>();
            try
            {
                List<TuanOffer> tuanList = await TuanBusiness.GetTuanListByIds(request.MallId, request.TuanIdList);
                var categoryIds = tuanList.Select(l => l.CategoryId).Distinct().ToList();
                List<Category> categoryList = await TuanBusiness.GetCategoryByIds(request.MallId, categoryIds);
                tuanList.ForEach(l =>
                {
                    result.Data.Add(new GetTuanListByIdsResponse()
                    {
                        CategoryName = categoryList.First(m => m.ID == l.CategoryId).Name,
                        EndTime = l.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        ID = l.ID,
                        Name = l.Name,
                        Price = l.Price,
                        ShelfStatus = (int)l.ShelfStatus,
                        Stock = l.Stock,
                        Type = l.Type.GetDescription(),
                        UpdateTime = l.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        Updator = l.Updator,
                        StartTime = l.BeginTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        Status = (int)l.Status
                    });
                });
            }
            catch (Exception) { }
            return result;
        }
    }
}