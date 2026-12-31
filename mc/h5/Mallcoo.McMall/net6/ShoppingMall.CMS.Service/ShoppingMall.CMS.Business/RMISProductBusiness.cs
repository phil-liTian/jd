using Mc.Mall.Enum;
using Mc.MPUserIdentity.ContractModel;
//using CMS.Auth.ServiceModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Api.Pgae;
using ShoppingMall.CMS.BusinessModel.Api.Request;
using ShoppingMall.CMS.BusinessModel.Api.Response;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ShoppingMall.Entity.Other;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Response.Product;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Request.Product;
using ShoppingMall.ThirdParty.Service.Impl.RMIS;
using MongoDB.Driver;
using ShoppingMall.CMS.Business.ThirdProductSync;
using MallCoo.Framework.MongoDB;

namespace ShoppingMall.CMS.Business
{
    public class RMISProductBusiness
    {
        #region GetInstance

        private static Lazy<RMISProductBusiness> _instance = new Lazy<RMISProductBusiness>(() => new RMISProductBusiness());
        public static RMISProductBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        private RMISProductBusiness()
        { }
        #endregion

        #region 仓储初始化

        /// <summary>
        /// JD商品导入任务表
        /// </summary>
        JDProductImportTaskRepository JDProductImportTaskRep { get { return RepositoryContainer.Resolve<JDProductImportTaskRepository>(); } }


        /// <summary>
        /// 运费模板
        /// </summary>
        DeliverTemplateRepository DeliverTemplateRep { get { return RepositoryContainer.Resolve<DeliverTemplateRepository>(); } }

        /// <summary>
        /// 昂捷商品同步任务
        /// </summary>
        RMISSyncTaskRepository RMISSyncTaskRep => RepositoryContainer.Resolve<RMISSyncTaskRepository>();
        #endregion
        /// <summary>
        /// 查询昂捷商品
        /// </summary>
        /// <param name="pageNo"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Result<GetPrdBaseInfoResponse> FindRMISProductList(long mallId, string name, string sku, int pageNo = 1, int pageSize = 20)
        {
            Result<GetPrdBaseInfoResponse> result = new Result<GetPrdBaseInfoResponse>();

            try
            {
                GetPrdBaseInfoRequest request = new GetPrdBaseInfoRequest()
                {
                    IsNotPage = false,
                    CurrentPage = pageNo,
                    PageSize = pageSize,
                    Tag = new ThirdParty.Service.Model.RMIS.Tag
                    {
                        GdsCode = sku,
                        GdsName = name,
                    }
                };

                var getPrdBaseInfoRes = RMIS_ProductService.GetInstance.GetPrdBaseInfo(mallId, request);

                if (getPrdBaseInfoRes.IsSuccess)
                {
                    result.Data = getPrdBaseInfoRes.ObjectData;

                    using (UnitOfWork work = new UnitOfWork())
                    {
                        var skuIDList = result.Data.ReturnObject.Select(x => x.c_gcode).Distinct().ToList();
                        var importedProductSpecList = work.ProductSpec.GetList(x => x.MallID == mallId && x.ProductSource3TP == ProductSource3TP.RMIS && skuIDList.Contains(x.Code) && x.Status == Status.Normal).GroupBy(x => x.Code).ToDictionary(x => x.Key);

                        foreach (var skuItem in result.Data.ReturnObject)
                        {
                            if (importedProductSpecList.ContainsKey(skuItem.c_gcode))
                            {
                                skuItem.isImported = true;
                            }
                            else
                            {
                                skuItem.isImported = false;
                            }
                        }
                    }
                }
                else
                {
                    result.Code = CodeEnum.Error;
                    result.Message = getPrdBaseInfoRes.Message;
                }

            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 导入第三方商品
        /// </summary>
        /// <param name="pageNo"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Result Import3tpProducts(Import3tpProductRequest request, OperatorUser user)
        {
            Result result = new Result();
            if (request.MallID <= 0)
            {
                return Result.Error(CodeEnum.Error, "参数错误");
            }
            if (request.skuIDList == null || request.skuIDList.Count == 0)
            {
                return Result.Error(CodeEnum.Error, "请选择商品");
            }
            if (request.ShopID <= 0)
            {
                return Result.Error(CodeEnum.Error, "请选择导入商户");
            }
            if (request.ProductCategoryMapList == null || request.ProductCategoryMapList.Count == 0)
            {
                return Result.Error(CodeEnum.Error, "请选择导入商品分类");
            }
            var service = ThirdProductFactory.GetInstance.GetService(request.ProductSource3TP);
            if (service == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "当前仅支持导入";
                return result;
            }
            return service.Import3tpProducts(request, user);
        }

        /// <summary>
        /// 同步渠道商品
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentUser"></param>
        /// <returns></returns>
        public Result Sync3tpProduct(Sync3tpProductRequest request, OperatorUser user)
        {
            var result = new Result();
            try
            {
                var lastSycnTask = RMISSyncTaskRep.Get(x => x.MallID == request.MallID && x.Status != Status.Deleted, sortExp: x => x.ManualSyncTime, sortType: SortType.Descending);

                if (lastSycnTask != null && DateTime.Today == new DateTime(lastSycnTask.ManualSyncTime.Year, lastSycnTask.ManualSyncTime.Month, lastSycnTask.ManualSyncTime.Day))
                {
                    result.Exception = new Exception("今日手动同步次数已用完");
                    result.Code = CodeEnum.Error;
                    return result;
                }

                RMISSyncTaskRep.UpdateMany(x => x.MallID == request.MallID && x.Status == Status.Freezed, t => t.Set(x => x.Status, Mc.Mall.Enum.Status.Normal)
                               .Set(x => x.ExcuteCount, 0).Set(x => x.Message, "").Set(x => x.UpdateTime, DateTime.Now).Set(x => x.ManualSyncTime, DateTime.Now));

            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }
            return result;
        }
    }
}
