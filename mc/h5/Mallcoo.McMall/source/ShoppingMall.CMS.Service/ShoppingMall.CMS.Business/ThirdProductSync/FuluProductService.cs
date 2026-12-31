using ShoppingMall.CMS.BusinessModel;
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
    /// 福禄商品导入
    /// </summary>
    public class FuluProductService : IThirdProductService
    {

        #region GetInstance

        private static Lazy<FuluProductService> _instance = new Lazy<FuluProductService>(() => new FuluProductService());
        public static FuluProductService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        private FuluProductService()
        { }
        #endregion

        #region 仓储
        /// <summary>
        /// JD商品导入任务表
        /// </summary>
        JDProductImportTaskRepository JDProductImportTaskRep { get { return RepositoryContainer.Resolve<JDProductImportTaskRepository>(); } }

        #endregion

        /// <summary>
        /// 商品导入
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result Import3tpProducts(Import3tpProductRequest request, OperatorUser user)
        {
            //如果存在，则不创建，返回错误信息
            var same = JDProductImportTaskRep.Get(x => x.MallID == request.MallID && x.ProductSource3TP == request.ProductSource3TP
            && (x.ImportJDProductStatus == ImportJDProductStatus.Created || x.ImportJDProductStatus == ImportJDProductStatus.Processing || (x.ImportJDProductStatus == ImportJDProductStatus.Failed && x.ExcuteCount < 3)));

            if (same != null)
            {
                return Result.Error(CodeEnum.Error, "正在导入中，请稍后操作"); ;
            }
            List<JDProductImportTask> tasks = new List<JDProductImportTask>();
            foreach (var item in request.skuIDList)
            {
                JDProductImportTask task = new JDProductImportTask()
                {
                    MallID = request.MallID,
                    ShopID = request.ShopID,
                    ProductCategoryMapList = request.ProductCategoryMapList,
                    DeliverTemplateID = 0,
                    skuIDList = new List<string>() { item },
                    importSkuCount = 1,
                    Creator = user.Name,
                    CreatorID = user.UID,
                    Updator = user.Name,
                    UpdatorID = user.UID,
                    ProductSource3TP = request.ProductSource3TP
                };
                tasks.Add(task);
            }
            if (tasks.Count > 0)
            {
                JDProductImportTaskRep.InsertBatch(tasks);
            }
            return Result.Success();
        }
    }
}
