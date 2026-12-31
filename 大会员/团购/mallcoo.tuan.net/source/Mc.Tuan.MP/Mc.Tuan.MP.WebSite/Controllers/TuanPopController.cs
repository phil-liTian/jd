using Mc.Tuan.MP.Business;
using Mc.Tuan.MP.WebSite.Models;
using Mc.Tuan.MP.WebSite.Util;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Xml;

namespace Mc.Tuan.MP.WebSite.Controllers
{
    [EnableCors("Cors")]
    public class TuanPopController : BaseController
    {

        /// <summary>
        /// 团购组件获取团购列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<ActionResult> PopList(long mallId)
        {
            ViewBag.currentMallId = mallId;
            ViewBag.CategoryList = await TuanBusiness.GetList(mallId);
            return View();
        }

        public async Task<ActionResult> PopListView(long mallId,string tuanName,string categoryId, string type, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var tupleItem = await TuanBusiness.GetPopTuanList(mallId, tuanName, categoryId, type, pageIndex, pageSize);
            var list = new List<PopTuanListResponse>();
            PopTuanListResponse tDto;

            if (tupleItem != null && tupleItem.Item1 != null && tupleItem.Item1.Count > 0)
            {
                foreach (var tuan in tupleItem.Item1)
                {
                    tDto = new PopTuanListResponse();
                    tDto.ID = tuan.ID;
                    tDto.TuanName = tuan.Name;
                    tDto.BeginTime = tuan.BeginTime;
                    tDto.EndTime = tuan.EndTime;
                    tDto.ShowBeginTime = tuan.ShowBeginTime;
                    tDto.ShowEndTime = tuan.ShowEndTime;
                    tDto.CategoryId = tuan.CategoryId;
                    tDto.MallId = tuan.MallId;       
                    tDto.ShelfStatus = tuan.ShelfStatus;
                    tDto.Status = tuan.Status;
                    tDto.Stock = tuan.Stock;
                    tDto.Type = tuan.Type;
                    tDto.SmallImage = tuan.SmallImage;
                    tDto.BigImage = tuan.BigImage;
                    tDto.MarketPrice = tuan.MarketPrice;
                    tDto.GroupPrice = tuan.GroupPrice;
                    tDto.Price = tuan.Price;
                    tDto.GroupMasterPrice = tuan.GroupMasterPrice;
                    list.Add(tDto);
                }
            }
            ViewBag.TuanList = list;
            ViewBag.CategoryList = tupleItem.Item3;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tupleItem.Item2, jsFunc + "({0})");

            return View();
        }
    }
}