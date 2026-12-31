using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Product;
using ShoppingMall.ContractModel.Request;
using ShoppingMall.ContractModel.Response;
using ShoppingMall.ContractModel.XinHe.Request;
using ShoppingMall.Entity.Record;
using ShoppingMall.Web.Util;
using ShoppingMallService.Business;
using ShoppingMallService.Business.Record;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service
{
    public class ProductService
    {
        #region GetInstance
        private static Lazy<ProductService> _lazy = new Lazy<ProductService>(() => { return new ProductService(); });
        public static ProductService GetInstance
        {
            get { return _lazy.Value; }
        }
        private ProductService() { }
        #endregion

        private readonly string Shopping_LiteAppUrl = ConfigurationManager.AppSettings[nameof(Shopping_LiteAppUrl)];

        /// <summary>
        /// 获取微信小程序商品详情页 太阳码
        /// </summary>
        /// <param name="request"></param>
        /// <param name="baseUrl"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetWxShortCodeDTO>> GetWxShortCode(GetWxShortCodeRequest request)
        {
            var result = new ResponseModel<GetWxShortCodeDTO>();
            ResponseModel checkResult = CheckData(request);
            if (checkResult.Code != CodeEnum.Success.GetValue())
            {
                result.Code = checkResult.Code;
                result.Message = checkResult.Message;
                return result;
            }
            result.Data = new GetWxShortCodeDTO();
            //先查找本地是否存在
            var record = GetWxShortCodeByLocal(request);
            if (record != null)
            {
                result.Data.ImgUrl = record.ImgUrl;
                return result;
            }
            string orignText = $"{Shopping_LiteAppUrl}/Product/Detail?mallId={request.MallId}&id={request.ProductId}&propertyValueIds={request.PropertyValueIds}&channelCode={request.ChannelCode}";
            var req = await LiteAppService.GetInstance.GetWxaShortCode(request.MallId, request.AppId, orignText);
            if (req.Code != Mallcoo.LiteApp.Code.Std.ApiReponseCode.Success)
            {
                result.Code = -1;
                result.Message = req.Message;
                return result;
            }
            try
            {
                string url = UploadImage(req.Data.Base64Image);
                SaveWxShortCodeRecord(request, url);
                result.Data.ImgUrl = url;
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
                return result;
            }

            return result;

        }
        private string uploadUrl = ConfigurationManager.AppSettings["Site_Upload"];
        private string uploadBaseKey = ConfigurationManager.AppSettings["ImageUpload_Folder"];
        private string UploadImage(string base64Image)
        {
            base64Image = "data:image//png;base64," + base64Image;
            string fileName = Guid.NewGuid().ToString("n") + ".png";
            var req = UploadHelper.UpLoadBase64(uploadUrl, base64Image, uploadBaseKey, fileName);
            return req.Item2;
        }

        private ResponseModel CheckData(GetWxShortCodeRequest request)
        {
            var result = new ResponseModel();
            if (string.IsNullOrEmpty(request.AppId))
            {
                result.Code = -1;
                result.Message = "缺少不要参数AppId";
            }
            else if (string.IsNullOrEmpty(request.PropertyValueIds))
            {
                result.Code = -1;
                result.Message = "缺少不要参数PropertyValueIds";
            }
            else if (request.ProductId < 0)
            {
                result.Code = -1;
                result.Message = "参数ProductId有误 请检查";
            }

            return result;
        }

        /// <summary>
        /// 插入太阳码记录
        /// </summary>
        /// <param name="request"></param>
        /// <param name="base64Image"></param>
        private void SaveWxShortCodeRecord(GetWxShortCodeRequest request, string ImgUrl)
        {
            string strText = string.Empty;
            if (string.IsNullOrEmpty(request.ChannelCode))
            {
                strText = $"{request.AppId}_{request.ProductId}_{request.PropertyValueIds}";
            }
            else
            {
                strText = $"{request.AppId}_{request.ProductId}_{request.PropertyValueIds}_{request.ChannelCode}";
            }
            string uniqueId = GetMD5(strText);
            var entity = new WxShortCodeRecord();
            entity.MallId = request.MallId;
            entity.UniqueId = uniqueId;
            entity.ImgUrl = ImgUrl;
            entity.Remark = strText;
            WxShortCodeRecordBusiness.GetInstance.InsertRecord(entity);
        }

        /// <summary>
        /// 获取本地太阳码记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private WxShortCodeRecord GetWxShortCodeByLocal(GetWxShortCodeRequest request)
        {
            string uniqueId = string.Empty;
            if (string.IsNullOrEmpty(request.ChannelCode))
            {
                uniqueId = GetMD5($"{request.AppId}_{request.ProductId}_{request.PropertyValueIds}");
            }
            else
            {
                uniqueId = GetMD5($"{request.AppId}_{request.ProductId}_{request.PropertyValueIds}_{request.ChannelCode}");
            }

            return WxShortCodeRecordBusiness.GetInstance.GetByUniqueId(uniqueId);
        }

        /// <summary>
        /// 获取MD5
        /// </summary>
        /// <param name="strText"></param>
        /// <returns></returns>
        private string GetMD5(string strText)
        {
            MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();
            string t2 = BitConverter.ToString(md5.ComputeHash(UTF8Encoding.Default.GetBytes(strText)), 4, 8);
            t2 = t2.Replace("-", "");

            t2 = t2.ToLower();

            return t2;
        }

        /// <summary>
        /// 获取商品列表 返回销售价最低的sku 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<GetProductListDTO>> GetListForSumPriceLowest(GetProductListRequest request)
        {
            return ProductBusiness.GetInstance.GetListForSumPriceLowest(request);
        }

        /// <summary>
        /// 获取商品详情 返回销售价格最低的sku
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<GetProductDTO> GetDetailForSumPriceLowest(GetDetailRequest request)
        {
            return ProductBusiness.GetInstance.GetDetailForSumPriceLowest(request);
        }

        /// <summary>
        /// 获取商品活动价格
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<GetActivityPriceDTO>> GetActivityPrice(GetActivityPriceRequest request)
        {
            return ProductBusiness.GetInstance.GetActivityPrice(request);
        }



        /// <summary>
        /// 获取商品详情 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<GetProductDetailDTO>> GetDetailList(GetProductDetailRequest request)
        {
            return ProductBusiness.GetInstance.GetDetailList(request);
        }

        /// <summary>
        /// 获取商品信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<PageBase<GetSpuListDto>> GetSpuList(GetSpuListRequest request)
        {
            return ProductBusiness.GetInstance.GetSpuList(request);
        }


        /// <summary>
        /// 星河商品信息同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> ProdutcSyncForXinHe(XinHeProdutcSyncRequest request)
        {
            if (request.MallID <= 0)
            {
                return ResponseModel.Fail("参数错误：mallID不能为0");
            }
            if (string.IsNullOrWhiteSpace(request.ProductName))
            {
                return ResponseModel.Fail("参数错误：商品名称不能为空");
            }
            if (string.IsNullOrWhiteSpace(request.SkuCode))
            {
                return ResponseModel.Fail("参数错误：SKU编码不能为空");
            }
            if (request.SkuSumPrice <= 0)
            {
                return ResponseModel.Fail("参数错误：销售价不正确");
            }
            if (request.SkuCostPrice < 0)
            {
                return ResponseModel.Fail("参数错误：成本价不正确");
            }
            if (request.SkuStoreCount < 0)
            {
                return ResponseModel.Fail("参数错误：库存不正确");
            }
            return await ProductBusiness.GetInstance.ProdutcSyncForXinHe(request);
        }
    }
}
