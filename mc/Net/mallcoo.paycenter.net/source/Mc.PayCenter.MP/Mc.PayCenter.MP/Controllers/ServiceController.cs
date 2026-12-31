using Mc.PayCenter.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.MP.Controllers
{

    public class ServiceController : BaseController
    {
        /// <summary>
        /// 查询SPMall库
        /// </summary>
        private SPMallService spMallBiz = new SPMallService();

        private RegionService regionService = new RegionService();

        public JsonResult GetMallList(string name, string city, int limit)
        {
            List<object> dataList = new List<object>();

            var mallList = spMallBiz.GetMallList(city, name, 1, limit);
            if (mallList != null)
            {
                foreach (var mall in mallList)
                {
                    dataList.Add(new
                    {
                        ID = mall.ID,
                        Name = mall.Name,
                        FullName = !string.IsNullOrWhiteSpace(city) ? string.Format("{0}|[{1}]|{2}", mall.City, mall.ID, mall.Name) : string.Format("[{0}]|{1}", mall.ID, mall.Name),
                        Logo = mall.Logo ?? "",
                    });
                }
            }

            return Json(new { total = mallList.Count(), malls = dataList });
        }

        [HttpPost]
        public JsonResult Import()
        {
            var file = Request.Form.Files["Filedata"];
            MemoryStream target = new MemoryStream();
            file?.CopyTo(target);
            byte[] data = target.ToArray();

            return Json(new { FileName = file.FileName, KeyContent = Convert.ToBase64String(data) });
        }

        /// <summary>
        /// 查看区相关地理位置信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetRegions([FromBody] int regionId=0)
        {
            var result = await regionService.GetWxPayRegions(regionId);
            return Json(result); 
        }

        /// <summary>
        /// 查询子区域列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetChildRegion([FromBody]int regionId)
        {
            var result = await regionService.GetWxPayChildRegion(regionId);
            return Json(result);
        }
    }
}