using Mc.Mall.Client;
using Mc.Mall.Service.ContractModel;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using openModel=Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Mall.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Mall.Param;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.OpenPlatform.ClientApp.Service.Mall
{
    public  class CommercialServiceV2
    {
        /// <summary>
        /// 获取业态列表V2 单日2000
        /// </summary>
        /// <param name="param"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<openModel.MallCategoryV2Model>>> GetMallCategoryListV2(GetMallCateListV2Param param, long mallID)
        {
            var result = new APIResponse<List<openModel.MallCategoryV2Model>>();

            var request = new GetMallCateListV2Request()
            {
                MallID = mallID,
                Level = param.Level,
                ParentID = param.ParentID,
                PageIndex = param.PageIndex,
                PageSize = param.PageSize
            };
            var response = await APIClient.GetInstance.GetMallCategoryListV2Async(request);
            if (response.Code != 1)
            {
                result.Code = -1;
                result.Message = response.Message;
                return result;
            }
            if (response.Data == null)
            {
                return ResponseBuilder.Create<List<openModel.MallCategoryV2Model>>(ClientCode.DataIsNull);
            }

            result.Code = 1;
            result.Data = response.Data.Select(t => new openModel.MallCategoryV2Model
            {
                ParentID = t.ParentID,
                ParentName = t.ParentName,
                ID = t.ID,
                Name = t.Name,
                Icon = Mc.Web.Util.ImageUtility.GetPhotoByUrl(t.Icon),
                Order = t.Order,
                CategoryType = t.CategoryType
            }).ToList();

            return result;
        }



    }
}
