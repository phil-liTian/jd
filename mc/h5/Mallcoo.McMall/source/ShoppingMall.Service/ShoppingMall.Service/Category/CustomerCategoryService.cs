using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Category;
using ShoppingMall.ContractModel.Category.Request;
using ShoppingMall.Entity;
using ShoppingMall.Web.Util;
using ShoppingMallService.Business.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Category
{
    public class CustomerCategoryService
    {

        #region GetInstance
        private static Lazy<CustomerCategoryService> _instance = new Lazy<CustomerCategoryService>(() => new CustomerCategoryService());

        public static CustomerCategoryService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        /// <summary>
        /// 获取第一级分类接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<CategoryCustomerDTO>> GetParentCategoryList(GetParentCategoryRequest request)
        {
            var result = new ResponseModel<List<CategoryCustomerDTO>>();
            if (request.MallId <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "参数错误";
                return result;
            }
            var list = CustomerCategoryBusiness.GetInstance.GetParentCategoryList(request.MallId);
            if (list.Count == 0) return result;
            result.Data = ConvertDTO(request.MallId, list);
            return result;
        }

        /// <summary>
        /// 获取第二级分类接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<CategoryCustomerDTO>> GetChildrenCategoryList(GetChildrenCategoryRequest request)
        {
            var result = new ResponseModel<List<CategoryCustomerDTO>>();
            if (request.MallId <= 0 || request.ParentId < 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "参数错误";
                return result;
            }
            var list = CustomerCategoryBusiness.GetInstance.GetChildrenCategoryList(request.MallId, request.ParentId);
            if (list.Count == 0) return result;
            result.Data = ConvertDTO(request.MallId, list);
            return result;
        }

        /// <summary>
        /// 实体dto转换
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="list"></param>
        /// <returns></returns>
        private List<CategoryCustomerDTO> ConvertDTO(long mallId, List<CustomerCategory> list)
        {
            List<CategoryCustomerDTO> dtoList = ModelConverter.ConvertObject<List<CustomerCategory>, List<CategoryCustomerDTO>>(list);

            #region 推荐位 打开内容处理
            var sysUrlRequest = new Mc.Mall.Service.ContractModel.GetSysfunctionUrlListRequest()
            {
                MallID = mallId,
                SysfunctionResIDList = dtoList.Where(x => x.SysfunctionResID > 0).Select(x => x.SysfunctionResID).ToList()
            };
            var sysUrlResponse = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrlList(sysUrlRequest);
            foreach (var category in dtoList)
            {
                if (!string.IsNullOrEmpty(category.Picture))
                {
                    category.Picture = ImageUtility.GetPhotoByUrl(category.Picture);
                }
                if (sysUrlResponse.Code == (int)Code.CodeEnum.Success && sysUrlResponse.Data != null) {
                    var sysUrl = sysUrlResponse.Data.FirstOrDefault(x => x.SysfunctionResID == category.SysfunctionResID);
                    if (sysUrl == null) { continue; }
                    category.SysfunctionResUrl = sysUrl?.Url;
                }
            }
            #endregion

            return dtoList;

        }
    }
}
