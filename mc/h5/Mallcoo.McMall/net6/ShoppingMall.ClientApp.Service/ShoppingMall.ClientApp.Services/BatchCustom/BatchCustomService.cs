using EntityFramework.Repository;
using Mc.Mall.Entity;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.SModel;
using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Other;
using ShoppingMall.Web.Util;
using ShoppingMall.Web.Util.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.ClientApp.Business.Custom;
using ShoppingMall.ClientApp.Business.BatchCustom;
using ShoppingMall.ClientApp.ServiceModel.BatchCustom;
using ShoppingMall.Entity.BatchCustom;

namespace ShoppingMall.ClientApp.Service
{
    /// <summary>
    /// 酒鬼酒批量定制Service
    /// </summary>
    public class BatchCustomService
    {
        #region GetInstance

        private static Lazy<BatchCustomService> _instance = new Lazy<BatchCustomService>(() => new BatchCustomService());
        public static BatchCustomService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        /// <summary>
        /// 获取批量定制商品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetSkuListResponse>> GetSkuList(GetSkuListRequest request, long userID)
        {
            var res = new ResponseModel<GetSkuListResponse>();
            if (request.MallID == 0)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "参数错误";
                return res;
            }

            var act = CustomBusiness.GetInstance.getDefaultActivity(request.MallID);
            if (act == null)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "请先配置活动";
                return res;
            }

            var batchCustomConfig= BatchCustomBussiness.GetInstance.GetConfig(request.MallID);
            if (batchCustomConfig == null)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "请先配置批量活动";
                return res;
            }

            using (UnitOfWork work = new UnitOfWork())
            {
                var product = work.ProductRep.Get(act.ProductID);
                if (product == null)
                {
                    return res;
                }
                //获取商品对应的属性
                var productProperties = ProductBusiness.GetInstance.GetProductPropertyList(work, act.ProductID).ToList();
                //获取商品对应的属性值
                var productPropertyValues = ProductBusiness.GetInstance.GetProductPropertyValueList(work, act.ProductID).ToList();
                //获取商品对应的规格
                var productSpecs = ProductBusiness.GetInstance.GetProductSpecList(work, act.ProductID).ToList();
                //获取商品对应的售价体系
                var productSpecExpenseList = ProductBusiness.GetInstance.GetProductSpecExpensesList(work, act.ProductID).ToList();
                

                #region 拼接数据返回
                GetSkuListResponse data = new GetSkuListResponse()
                {
                    CAID = act.ID,
                    ProductID = act.ProductID,
                    ProductName = product.Name,
                    MallID = act.MallID,
                    ShopID = act.ShopID,
                    MinAmount=batchCustomConfig.MinAmount,
                    SpecSModelList = new List<SpecSModel>()
                };

                List<SpecSModel> specSModelList = new List<SpecSModel>();
                var productPhoto= PhotoBusiness.GetInstance.GetDefaultPhoto(product.ID, Enum.PhotoType.ProductPhoto);
                foreach (ProductSpec spec in productSpecs)
                {
                    //若没有开启销售 则不展示
                    if (!spec.IsSale)
                    {
                        continue;
                    }
                    SpecSModel specSModel = new SpecSModel();

                    var productSpecExpense = productSpecExpenseList.Where(x => x.ProductSpecID == spec.ID).FirstOrDefault();
                    if (productSpecExpense == null)
                    {
                        continue;
                    }
                    var pValueId = Convert.ToInt64(spec.PropertyValueIds.Split(',')[0]);
                    var ppValue = productPropertyValues.FirstOrDefault(x => pValueId==x.ID);

                    specSModel.SpecID = spec.ID;
                    specSModel.PropertyIds = spec.PropertyIds;
                    specSModel.PropertyNames = spec.PropertyNames;
                    specSModel.PropertyValueIds = spec.PropertyValueIds;
                    specSModel.PropertyValueNames = spec.PropertyValueNames;
                    var splits = specSModel.PropertyValueNames.Split(',');
                    specSModel.Property1ValueName = splits[0];
                    specSModel.Property2ValueName = splits.Length > 1 ? splits[1] : "";
                    specSModel.Photo= ppValue != null ? ppValue.ImgUrl : "";//取第一属性上的图片
                    specSModel.Price = productSpecExpense.Price;
                    specSModel.MarketPrice = productSpecExpense.MarketPrice;
                    specSModel.SumPrice = productSpecExpense.SumPrice;
                    specSModel.Points = productSpecExpense.Points;
                    specSModel.CurrentStock = spec.StoreCount;
                    if (string.IsNullOrWhiteSpace(specSModel.Photo)) {
                        specSModel.Photo = productPhoto.Url;
                    }
                 
                    specSModelList.Add(specSModel);
                }

                #endregion

                //叠加经销商库存
                await GetAgencyStock(specSModelList, request.MallID, act.ProductID, "", userID);
                if (request.OnlyShowValid.HasValue && request.OnlyShowValid.Value)
                {
                    specSModelList = specSModelList.Where(x => x.CurrentStock > 0).ToList();
                }

                data.SpecSModelList = specSModelList;
                res.Data = data;
                return res;
            }
        }

        /// <summary>
        /// 规格获取经销商库存
        /// </summary>
        /// <param name="specList"></param>
        /// <param name="mallID"></param>
        /// <param name="productID"></param>
        /// <param name="distributCode"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        private async Task GetAgencyStock(List<SpecSModel> specList, long mallID, long productID, string distributCode, long userID)
        {
            if (specList.Count == 0) { return; }
            await YODBusiness.GetInstance.GetAgencyStock(specList, mallID, productID, distributCode, userID);
        }

        /// <summary>
        /// 批量定制 - 配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<BatchCustomConfigModel>> GetConfig(GetBCConfigRequest request)
        {

            var res = new ResponseModel<BatchCustomConfigModel>();
            var batchCustomConfig = BatchCustomBussiness.GetInstance.GetConfig(request.MallID);
            if (batchCustomConfig == null)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "请先配置批量活动";
                return res;
            }

            var configModel = ModelConverter.ConvertObject<BatchCustomConfig, BatchCustomConfigModel>(batchCustomConfig);
            res.Data = configModel;

            return res;
        }

    }
}
