using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Api.Pgae;
using ShoppingMall.CMS.BusinessModel.Api.Request;
using ShoppingMall.CMS.BusinessModel.Api.Response;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 商品接口 mp后台再调用 暂时先不加登录验证
    /// </summary>
    public class MallProductApiController : ApiController
    {
        #region 获取数据
        /// <summary>
        /// 获取商品库
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Result<List<ProductChannelResponse>> GetProductChangels(ProductChannelRequest request)
        {
            var result = new Result<List<ProductChannelResponse>>();
            try
            {
                var list = new List<ProductChannelResponse>();
                var data = ProductChannelBusiness.GetInstance.GetList(request ?? new ProductChannelRequest());
                list.Add(new ProductChannelResponse
                {
                    ID = -1,
                    Name = "自建"
                });
                foreach (var item in data)
                {
                    list.Add(new ProductChannelResponse
                    {
                        ID = item.ID,
                        Name = "公共商品库-" + item.Name
                    });
                }
                result.Data = list;
            }
            catch (Exception e)
            {
                result.Code = CodeEnum.Error;
                result.Message = e.Message;
            }

            return result;
        }

        /// <summary>
        /// 获取商品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Result<Page<MallProductResponse>> GetProductList(MallProductRequest request)
        {

            var result = new Result<Page<MallProductResponse>>();
            try
            {
                var data = MallProductBusiness.GetInstance.GetMallProductList(request);
                result.Data = data;
            }
            catch (Exception e)
            {

                result.Code = CodeEnum.Error;
                result.Message = e.Message;
            }
            return result;
        }

        /// <summary>
        /// 根据商品Id集合获取商品信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Result<List<ProductListByMallIdResponse>> GetProductListByIds(ProductByIdsRequest request)
        {
            var result = new Result<List<ProductListByMallIdResponse>>();
            try
            {
                var data = MallProductBusiness.GetInstance.GetProductListByIds(request);
                result.Data = data;
            }
            catch (Exception e)
            {

                result.Code = CodeEnum.Error;
                result.Message = e.Message;
            }
            return result;
        }

        #region 定制接口
        /// <summary>
        /// 商品组件获取商品信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Result<Page<ProductListByMallIdResponse>> GetMallProductListByMallID(MallProductRequest request)
        {
            var result = new Result<Page<ProductListByMallIdResponse>>();
            try
            {
                var data = MallProductBusiness.GetInstance.GetMallProductListByMallID(request);
                result.Data = data;
            }
            catch (Exception e)
            {

                result.Code = CodeEnum.Error;
                result.Message = e.Message;
            }
            return result;
        }
        #endregion
        #endregion


       
        
    }
}
