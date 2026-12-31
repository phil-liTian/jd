using Newtonsoft.Json;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.Entity;
using ShoppingMall.General.GeneralRepository;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Impl.Fulu.Response;
using ShoppingMall.ThirdParty.Service.Impl.Fulu.Service;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business.Fulu
{
    /// <summary>
    /// 福禄商品模板信息
    /// </summary>
    public class ProductTemplateBusiness
    {
        #region GetInstance
        private static Lazy<ProductTemplateBusiness> _lazy = new Lazy<ProductTemplateBusiness>(() => { return new ProductTemplateBusiness(); });
        public static ProductTemplateBusiness GetInstance => _lazy.Value;
        private ProductTemplateBusiness() { }


        #endregion

        #region 仓储

        private FuluAccountConfigRepository fuluAccountConfigRepo = RepositoryContainer.Resolve<FuluAccountConfigRepository>();
        private ProductExpandRepository productExpandRepo = RepositoryContainer.Resolve<ProductExpandRepository>();
        #endregion

        /// <summary>
        /// 获取商品模板信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<ProductTemplate>> GetTemplate(GetProductTplDataRequest request)
        {
            var template = new ProductTemplate();
            Product product;
            using (UnitOfWork work=new UnitOfWork())
            {
                product= work.ProductRep.Get(x => x.ID == request.ProductID);
                if (product == null) {
                    return ResponseModel<ProductTemplate>.Error(Code.CodeEnum.Error, "参数错误，未获取到商品信息");
                }

                if (product.ProductSource3TP != Enum.ProductSource3TP.Fulu) {
                    return ResponseModel<ProductTemplate>.Success(template);
                }
            }
            var productExpand = productExpandRepo.Get(x => x.ProductId == request.ProductID) ?? new Entity.ProductExpand();
            if (string.IsNullOrWhiteSpace(productExpand.ThirdProductTemplateID)) {
                return ResponseModel<ProductTemplate>.Success(template);
            }

            //当商场商品进来时，product是对应商场的，当公共库商品进来时，product是对应公共库的（MallID为0）
            long mallID = product.MallID;
            var config = fuluAccountConfigRepo.GetByMallId(mallID);

            var res = await FuluProductTemplateService.GetInstance.Execute(new ThirdParty.Service.Impl.Fulu.Request.FuluProductTemplateRequest
            {
                templateId = productExpand.ThirdProductTemplateID
            }, config, mallID, request.ProductID.ToString());

            if (!res.IsSuccess())
            {
                return ResponseModel<ProductTemplate>.Error(Code.CodeEnum.Error, "获取模板失败");
            }
            var temp = res.data;
            var elementInfo = JsonConvert.DeserializeObject<ElementInfo>(temp.elementInfo);
           
            template.Inputs = ModelConverter.ConvertObject<List<InputInfo>, List<InputModel>>(elementInfo.Inputs);
            template.IsServiceArea = temp.isServiceArea;
            if (temp.isServiceArea) {
                template.GameTplPreviewList = JsonConvert.DeserializeObject<List<GameTplPreviewModel>>(temp.gameTplPreviewList, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                });
            }
            template.ShowType = Enum.ClientShowType.Fulu_Product;
            return ResponseModel<ProductTemplate>.Success(template);
        }
    }
}
