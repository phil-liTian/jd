using Mc.Mall.Service.ContractModel;
using Mc.Mall.Service.HostCore.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Mall.Service.HostCore.Controllers
{
    /// <summary>
    /// 地图
    /// </summary>
    [TracingLog]
    public class MapController : BaseApiController
    {
        /// <summary>
        /// 获取地图公共设施列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [AcceptVerbs("GET", "POST")]
        public async Task<MapFacilityResponse> GetFacilityList(long MallID)
        {
            var result = new MapFacilityResponse();
            var request = new MapFacilityRequest() { MallID= MallID };

            if (request == null || request.MallID <= 0)
            {
                result.Code = -1;
                result.Message = "参数异常";
                return result;
            }

            var list=await MapService.GetFacilityList(request);

            result.Code = 1;
            result.Message = "成功";
            result.Data = list.Select(o => new MapFacilityModel()
            {
                ID = o.ID,
                ClassID = o.ClassID,
                Name = o.Name,
                IconForSearch = Mc.Web.Util.ImageUtility.GetPhotoByUrl(o.IconForSearch),
                IconForMap = Mc.Web.Util.ImageUtility.GetPhotoByUrl(o.IconForMap),

            }).ToList();

            return result;
        }


    }

}
