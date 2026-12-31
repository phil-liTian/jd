using Mallcoo.Lib.Enum;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.ThirdProductSync
{
    /// <summary>
    /// 昂捷商品导入
    /// </summary>
    public class RMISProductService : IThirdProductService
    {
        #region GetInstance

        private static Lazy<RMISProductService> _instance = new Lazy<RMISProductService>(() => new RMISProductService());
        public static RMISProductService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        private RMISProductService()
        { }
        #endregion

        #region 仓储

        /// <summary>
        /// JD商品导入任务表
        /// </summary>
        JDProductImportTaskRepository JDProductImportTaskRep { get { return RepositoryContainer.Resolve<JDProductImportTaskRepository>(); } }

        /// <summary>
        /// 运费模板
        /// </summary>
        DeliverTemplateRepository DeliverTemplateRep { get { return RepositoryContainer.Resolve<DeliverTemplateRepository>(); } }


        #endregion

        /// <summary>
        /// 商品导入
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result Import3tpProducts(Import3tpProductRequest request, OperatorUser user)
        {
            Result result = new Result();
            try
            {
                //如果存在，则不创建，返回错误信息
                var same = JDProductImportTaskRep.Get(x => x.MallID == request.MallID
                && (x.ImportJDProductStatus == ImportJDProductStatus.Created || x.ImportJDProductStatus == ImportJDProductStatus.Processing || (x.ImportJDProductStatus == ImportJDProductStatus.Failed && x.ExcuteCount < 3)));

                if (same != null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "该商场正在导入中，请稍后操作";
                    return result;
                }

                long deliverTemplateID = 0;
                using (UnitOfWork work = new UnitOfWork())
                {
                    var defaultDeliverTemplate = DeliverTemplateRep.Get(x => x.MallID == request.MallID && x.ShopID == request.ShopID && x.Status == Status.Normal);

                    if (defaultDeliverTemplate == null)
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "该商户暂未配置运费模板，请先配置后再尝试导入";
                        return result;
                    }

                    deliverTemplateID = defaultDeliverTemplate.ID;
                }

                #region 创建JD商品导入任务表
                JDProductImportTask jdProductTask = new JDProductImportTask()
                {
                    MallID = request.MallID,
                    ShopID = request.ShopID,
                    ProductCategoryMapList = request.ProductCategoryMapList,
                    DeliverTemplateID = deliverTemplateID,
                    isAllImport = request.isAllImport,
                    skuIDList = request.skuIDList,
                    importSkuCount = request.importSkuCount,
                    Creator = user.Name,
                    CreatorID = user.UID,
                    Updator = user.Name,
                    UpdatorID = user.UID,
                    ProductSource3TP = request.ProductSource3TP

                };
                JDProductImportTaskRep.Insert(jdProductTask);

                #endregion  
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }
    }
}
