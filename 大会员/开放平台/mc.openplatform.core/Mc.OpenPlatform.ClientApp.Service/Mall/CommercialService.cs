using Mc.Mall.Client;
using Mc.Mall.Service.ContractModel;
using Mc.OpenPlatform.ClientApp.Business;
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
    public  class CommercialService
    {
        /// <summary>
        /// 获取商场业态列表 单日800
        /// </summary>
        /// <param name="MallID"></param>
        /// <returns></returns>
        public async Task<APIResponse<IEnumerable<openModel.CommercialModel>>> GetListAsync(long MallID)
        {
            var result = new APIResponse<IEnumerable<openModel.CommercialModel>>();

            var request = new GetMallCateListRequest() { MallID = MallID };
            var response = await APIClient.GetInstance.GetMallCategoryListAsync(request);
            if (response.Code != 1)
            {
                result.Code = -1;
                result.Message = response.Message;
                return result;
            }
            if (response.Data == null)
            {
                return ResponseBuilder.Create<IEnumerable<openModel.CommercialModel>>(ClientCode.DataIsNull);
            }

            result.Code = 1;
            result.Data = response.Data.Select(t => new openModel.CommercialModel
            {
                ID = t.Code,
                Name = t.Name,
                Icon = Mc.Web.Util.ImageUtility.GetPhotoByUrl(t.Icon),
            }).ToList();

            return result;
        }


        /// <summary>
        /// 更新商场业态（同步） 单日40
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse> UpdateAsync(long mallID,UpdateCommercialListParam param)
        {
            var result = new APIResponse();

            var request = new UpdateMallCategoryListRequest()
            {
                MallID = mallID,
                MallCaregoryModelList = param.CommercialList.Select(o => new Mc.Mall.Service.ContractModel.UpdateMallCategoryModel() {

                    CategoryID=o.ID,
                    Name= HttpUtility.UrlDecode(o.Name),
                    ParentCategoryID=o.ParentID,
                    Level=o.Type,
                    Status=o.Status

                }).ToList()
            };

            var response = await APIClient.GetInstance.UpdateMallCategoryListAsync(request);
            if (response.Code != 1)
            {
                result.Code = -1;
                result.Message = response.Message;
                return result;
            }

            result = ResponseBuilder.Create(ClientCode.Success);

            return result;
        }


        /// <summary>
        /// 新增业态 一年没有访问量
        /// </summary>
        /// <param name="param"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<APIResponse<openModel.MallCategoryV2Model>> InsertMallCategory(InsertMallCateParam param, long mallID)
        {
            var result = new APIResponse<openModel.MallCategoryV2Model>();

            var icon = "";
            try
            {
                if (!string.IsNullOrWhiteSpace(param.Icon) && !param.ParentID.HasValue)
                {
                    var imgUpload2 = ImageTools.Upload2(param.Icon);
                    if (!string.IsNullOrEmpty(imgUpload2.err) && imgUpload2.filePath == null)
                    {
                        result.Code = -1;
                        result.Message = "图片上传失败:" + imgUpload2.err;
                        return result;
                    }
                    icon = "sp_mall/" + imgUpload2.filePath;
                }
                else
                {
                    icon = param.Icon;
                }
                
            }
            catch (Exception e)
            {
                result.Code = -1;
                result.Message = "图片上传失败:" + e.Message;
                return result;

            }

            var request = new InsertMallCateRequest()
            {
                MallID = mallID,
                ParentID = param.ParentID,
                Name = HttpUtility.UrlDecode(param.Name, Encoding.UTF8),
                Icon = icon,
                Order = param.Order,
                CategoryType =param.CategoryType
            };
            var response = await APIClient.GetInstance.InsertMallCategoryAsync(request);
            if (response.Code != 1)
            {
                result.Code = -1;
                result.Message = response.Message;
                return result;
            }
            if (response.Data == null)
            {
                return ResponseBuilder.Create<openModel.MallCategoryV2Model>(ClientCode.DataIsNull);
            }

            result.Code = 1;
            result.Data = new openModel.MallCategoryV2Model() {
                ParentID = response.Data.ParentID,
                ParentName = response.Data.ParentName,
                ID = response.Data.ID,
                Name = response.Data.Name,
                Icon = response.Data.Icon,
                Order = response.Data.Order,
                CategoryType = response.Data.CategoryType
            };

            return result;
        }

        /// <summary>
        /// 更新业态 一年没有访问量
        /// </summary>
        /// <param name="param"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<APIResponse<openModel.MallCategoryV2Model>> UpdateMallCategory(UpdateMallCateParam param, long mallID)
        {
            var result = new APIResponse<openModel.MallCategoryV2Model>();
            var icon = "";
            try
            {
                if (!string.IsNullOrWhiteSpace(param.Icon))
                {
                    var imgUpload2 = ImageTools.Upload2(param.Icon);
                    if (!string.IsNullOrEmpty(imgUpload2.err) && imgUpload2.filePath == null)
                    {
                        result.Code = -1;
                        result.Message = "图片上传失败:" + imgUpload2.err;
                        return result;
                    }
                    icon = "sp_mall/" + imgUpload2.filePath;
                }
                else
                {
                    icon = param.Icon;
                }

            }
            catch (Exception e)
            {
                result.Code = -1;
                result.Message = "图片上传失败:" + e.Message;
                return result;

            }

            var request = new UpdateMallCateRequest()
            {
                ID = param.ID,
                MallID = mallID,
                Name = HttpUtility.UrlDecode(param.Name, Encoding.UTF8),
                Icon = icon,
                Order = param.Order,
                CategoryType = param.CategoryType
            };
            var response = await APIClient.GetInstance.UpdateMallCategoryAsync(request);
            if (response.Code != 1)
            {
                result.Code = -1;
                result.Message = response.Message;
                return result;
            }
            if (response.Data == null)
            {
                return ResponseBuilder.Create<openModel.MallCategoryV2Model>(ClientCode.DataIsNull);
            }

            result.Code = 1;
            result.Data = new openModel.MallCategoryV2Model()
            {
                ParentID = response.Data.ParentID,
                ParentName = response.Data.ParentName,
                ID = response.Data.ID,
                Name = response.Data.Name,
                Icon = response.Data.Icon,
                Order = response.Data.Order,
                CategoryType = response.Data.CategoryType
            };

            return result;
        }



    }
}
