using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shopping.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Service;
using ShoppingMall.ContractModel.Category.Request;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.Code;

namespace Mc.OpenPlatform.ClientApp.Service.Shopping
{
    /// <summary>
    /// 电商分类
    /// </summary>
    public class ShoppingCategoryService
    {

        /// <summary>
        /// 获取第一级分类，一年3次
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<List<ParentCategoryModel>>> GetParentCategoryList(long mallId)
        {
            var result = new APIResponse<List<ParentCategoryModel>>();
            var req = await ShoppingMall.Service.Client.APIClient.GetInstance.GetParentCategoryList(new GetParentCategoryRequest
            {
                MallId = mallId
            });
            if (req.Code != 1)
            {
                return ResponseBuilder.Create<List<ParentCategoryModel>>(ClientCode.Error, result.Message);
            }
            result.Code = 1;
            //拼接结果集
            var data = req.Data?.Select(x => new ParentCategoryModel
            {
                ID = x.ID,
                Name = x.Name,
                Picture = x.Picture,
                IsSupportJumpOtherUrl = x.IsSupportJumpOtherUrl,
                SysfunctionResUrl = x.SysfunctionResUrl
            }).ToList()??new List<ParentCategoryModel>();
            result.Data = data;
            return result;
        }

        /// <summary>
        /// 获取第二级分类，一年一次
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<List<ChildrenCategoryModel>>> GetChildrenCategoryList(long mallId, long parentId)
        {
            var result = new APIResponse<List<ChildrenCategoryModel>>();
            var req = await ShoppingMall.Service.Client.APIClient.GetInstance.GetChildrenCategoryList(new GetChildrenCategoryRequest
            {
                MallId = mallId,
                ParentId=parentId
            });
            if (req.Code != 1)
            {
                return ResponseBuilder.Create<List<ChildrenCategoryModel>>(ClientCode.Error, result.Message);
            }
            result.Code = 1;
            var data = req.Data?.Select(x => new ChildrenCategoryModel
            {
                ID = x.ID,
                Name = x.Name,
                Picture = x.Picture,
                ParentID=x.ParentID,
                IsChosen=x.IsChosen,
                IsSupportJumpOtherUrl = x.IsSupportJumpOtherUrl,
                SysfunctionResUrl = x.SysfunctionResUrl
            }).ToList() ?? new List<ChildrenCategoryModel>();
            result.Data = data;
            return result;
        }
    }
}
