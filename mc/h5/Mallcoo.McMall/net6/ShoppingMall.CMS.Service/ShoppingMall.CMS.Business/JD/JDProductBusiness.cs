using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

using ShoppingMall.Repository;
using ShoppingMall.Entity;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Enum;
using Mc.Mall.Enum;
using ShoppingMall.CMS.Repository.MongoDB;
using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.ThirdParty.Service.Model.JD.JDProduct;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using MongoDB.Driver;
using ShoppingMall.ThirdParty.Service.Common;
using System.Configuration;
//using CMS.Auth.ServiceModel;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 专用于京东江湖商品
    /// </summary>
    public class JDProductBusiness
    {
        #region GetInstance

        private static Lazy<JDProductBusiness> _instance = new Lazy<JDProductBusiness>(() => new JDProductBusiness());
        public static JDProductBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion
        private JDProductBusiness()
        {
        }

        #region 仓储初始化

        /// <summary>
        /// JD商品导入任务表
        /// </summary>
        JDProductImportTaskRepository JDProductImportTaskRep { get { return RepositoryContainer.Resolve<JDProductImportTaskRepository>(); } }

        #endregion

        #region 京东商品导入

        /// <summary>
        /// 查询商品组
        /// </summary>
        /// <param name="pageNo"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Result<List<FindWareGroupsResponse>> FindWareGroups(int pageNo = 1, int pageSize = 20)
        {
            Result<List<FindWareGroupsResponse>> result = new Result<List<FindWareGroupsResponse>>();

            try
            {
                FindWareGroupsRequest request = new FindWareGroupsRequest()
                {
                    pageNo = pageNo,
                    pageSize = pageSize
                };

                var findWareGroupsResult = JDProductService.GetInstance.InvokeJDAPI<List<FindWareGroupsResponse>>(request, JDUrlConfig.FindWareGroups);

                if (findWareGroupsResult.success)
                {
                    result.Data = findWareGroupsResult.value;

                    var skuGroupCodeList = result.Data.Select(x => Convert.ToInt64(x.skuGroupCode)).Distinct().ToList();

                    var existTaskList = JDProductImportTaskRep.GetList(x => skuGroupCodeList.Contains(x.SkuGroupCode)
                    && (x.ImportJDProductStatus == ImportJDProductStatus.Created || x.ImportJDProductStatus == ImportJDProductStatus.Processing || (x.ImportJDProductStatus == ImportJDProductStatus.Failed && x.ExcuteCount < 3)))
                    .ToDictionary(x => x.SkuGroupCode);

                    foreach (var item in result.Data)
                    {
                        item.ImportJDProductStatus = ImportJDProductStatus.None;
                        if (existTaskList.ContainsKey(Convert.ToInt64(item.skuGroupCode)))
                        {
                            item.ImportJDProductStatus = existTaskList[Convert.ToInt64(item.skuGroupCode)].ImportJDProductStatus;
                        }
                    }
                }
                else
                {
                    result.Code = CodeEnum.Error;//JD Error
                    result.Message = findWareGroupsResult.resultMsg;
                }

            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 查询商品组商品
        /// </summary>
        /// <param name="pageNo"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Result<FindSkusByGroupCodeResponse> FindSkusByGroupCode(string groupCode, int pageNo = 1, int pageSize = 20)
        {
            Result<FindSkusByGroupCodeResponse> result = new Result<FindSkusByGroupCodeResponse>();

            try
            {
                FindSkusByGroupCodeRequest request = new FindSkusByGroupCodeRequest()
                {
                    groupCode = groupCode,
                    pageNo = pageNo,
                    pageSize = pageSize
                };

                var response = JDProductService.GetInstance.InvokeJDAPI<FindSkusByGroupCodeResponse>(request, JDUrlConfig.FindSkusByGroupCode);

                if (response.success)
                {
                    using (UnitOfWork work = new UnitOfWork())
                    {
                        var skuIDList = response.value.skuList.Select(x => x.skuId).Distinct().ToList();
                        var importedProductSpecList = work.ProductSpec.GetList(x => skuIDList.Contains(x.Code) && x.Status == Status.Normal).GroupBy(x => x.Code).ToDictionary(x => x.Key);

                        foreach (var skuItem in response.value.skuList)
                        {
                            if (importedProductSpecList.ContainsKey(skuItem.skuId))
                            {
                                skuItem.isImported = true;
                            }
                            else
                            {
                                skuItem.isImported = false;
                            }
                        }
                    }
                    var skuList = response.value.skuList.OrderBy(x => x.spuId).ToList();
                    response.value.skuList = skuList;
                    result.Data = response.value;
                }
                else
                {
                    result.Code = CodeEnum.Error;//JD Error
                    result.Message = response.resultMsg;
                }

            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 导入JD商品
        /// </summary>
        /// <param name="pageNo"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Result ImportJDProducts(ImportJDProductRequest request, OperatorUser user)
        {
            Result result = new Result();

            try
            {
                //如果存在，则不创建，返回错误信息
                var same = JDProductImportTaskRep.Get(x => x.SkuGroupCode == request.SkuGroupCode && x.ProductSource3TP == request.ProductSource3TP && x.MallID == 0
                && (x.ImportJDProductStatus == ImportJDProductStatus.Created || x.ImportJDProductStatus == ImportJDProductStatus.Processing || (x.ImportJDProductStatus == ImportJDProductStatus.Failed && x.ExcuteCount < 3)));

                if (same != null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "该商品组正在导入中，请稍后操作";
                    return result;
                }

                //由于 部分第三方渠道 接口不支持批量查找 故拆成多个任务执行
                if (request.ProductSource3TP == ProductSource3TP.XKCUN || request.ProductSource3TP == ProductSource3TP.JDVOP || request.ProductSource3TP == ProductSource3TP.Fulu)
                {
                    long deliverTemplateID = 0;
                    if (request.ProductSource3TP == ProductSource3TP.JDVOP)
                    {
                        //获取渠道对应的运费模板
                        Result<long> getDeliverResult = GetDeliverTemplateIDByChannel(request.ChannelID, request.ProductSource3TP);
                        if (getDeliverResult.Code != CodeEnum.Success)
                        {
                            return result;
                        }
                        deliverTemplateID = getDeliverResult.Data;
                    }

                    List<JDProductImportTask> jdProductTasks = new List<JDProductImportTask>();
                    foreach (var item in request.skuIDList)
                    {
                        jdProductTasks.Add(new JDProductImportTask()
                        {
                            SkuGroupCode = request.SkuGroupCode,
                            SkuGroupName = request.SkuGroupName,
                            ProductCategoryMapList = request.ProductCategoryMapList,
                            ChannelID = request.ChannelID,
                            DeliverTemplateID = deliverTemplateID,
                            isAllImport = request.isAllImport,
                            skuIDList = new List<string> { item },
                            importSkuCount = request.importSkuCount,
                            Creator = user.Name,
                            CreatorID = user.UID,
                            Updator = user.Name,
                            UpdatorID = user.UID,
                            ProductSource3TP = request.ProductSource3TP
                        });
                    }
                    if (jdProductTasks.Count > 0) { JDProductImportTaskRep.InsertBatch(jdProductTasks); }
                }
                else
                {
                    //获取渠道对应的运费模板
                    Result<long> getDeliverResult = GetDeliverTemplateIDByChannel(request.ChannelID, request.ProductSource3TP);
                    if (getDeliverResult.Code != CodeEnum.Success)
                    {
                        return result;
                    }

                    #region 创建JD商品导入任务表
                    JDProductImportTask jdProductTask = new JDProductImportTask()
                    {
                        SkuGroupCode = request.SkuGroupCode,
                        SkuGroupName = request.SkuGroupName,
                        ProductCategoryMapList = request.ProductCategoryMapList,
                        ChannelID = request.ChannelID,
                        DeliverTemplateID = getDeliverResult.Data,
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
                }

                #endregion  
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 获取渠道对应的运费模板ID
        /// </summary>
        /// <param name="channelID"></param>
        /// <param name="productSource3TP"></param>
        /// <returns></returns>
        private Result<long> GetDeliverTemplateIDByChannel(long channelID, ProductSource3TP productSource3TP)
        {
            long deliverTemplateID = 0;
            using (UnitOfWork work = new UnitOfWork())
            {
                var productChannel = work.ProductChannelRep.Get(channelID);

                if (productChannel != null)
                {
                    deliverTemplateID = productChannel.DeliverTemplateID;
                }

                if (productChannel.SourceType != productSource3TP)
                {
                    return new Result<long>() { Code = CodeEnum.Error, Message = "渠道类型不符，请刷新后重试" };
                }
            }

            return new Result<long>() { Data = deliverTemplateID };
        }

        /// <summary>
        /// 获取一个导入任务
        /// </summary>
        /// <param name="taskID"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result<JDProductImportTask> GetOneJDImportTask(string taskID)
        {
            Result<JDProductImportTask> result = new Result<JDProductImportTask>();

            try
            {
                result.Data = JDProductImportTaskRep.Get(taskID);
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 查询JD导入商品任务表集合
        /// </summary>
        /// <param name="groupCode"></param>
        /// <param name="importJDProductStatus"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageNo"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Result<JDProductImportTaskDomain> SearchJDProductImpoartTask(JDProductImportTaskSearch search)
        {
            var result = new Result<JDProductImportTaskDomain>() { Data = new JDProductImportTaskDomain() };
            try
            {
                var filterList = new List<FilterDefinition<JDProductImportTask>>();
                filterList.Add(JDProductImportTaskRepository.Filter.Where(r => r.Status == Status.Normal));
                if (search.GroupCode.HasValue && search.GroupCode.Value > 0)
                {
                    filterList.Add(JDProductImportTaskRepository.Filter.Where(r => r.SkuGroupCode == search.GroupCode.Value));
                }
                if (search.ImportJDProductStatus.HasValue && search.ImportJDProductStatus > 0)
                {
                    var ImportJDProductStatus = (ImportJDProductStatus)search.ImportJDProductStatus;
                    filterList.Add(JDProductImportTaskRepository.Filter.Where(r => r.ImportJDProductStatus == ImportJDProductStatus));
                }
                if (search.StartTime.HasValue)
                {
                    filterList.Add(JDProductImportTaskRepository.Filter.Where(r => r.CreateTime >= search.StartTime.Value));
                }
                if (search.EndTime.HasValue)
                {
                    var time = search.EndTime.Value.AddDays(1).AddSeconds(-1);
                    filterList.Add(JDProductImportTaskRepository.Filter.Where(r => r.CreateTime <= time));
                }

                var sort = JDProductImportTaskRepository.Sort.Descending(r => r.CreateTime);
                var filter = JDProductImportTaskRepository.Filter.And(filterList);
                var projection = JDProductImportTaskRepository.Projection
                    .Include(x => x.ID)
                    .Include(x => x.ImportJDProductStatus)
                    .Include(x => x.CreateTime)
                    .Include(x => x.Updator)
                    .Include(x => x.SkuGroupName)
                    .Include(x => x.Message)
                    .Include(x => x.SkuGroupCode);
                int limit = search.PageSize;
                int skip = (search.PageNo - 1) * search.PageSize;

                var TaskList = new List<JDProductImportTask>();

                TaskList = JDProductImportTaskRep.GetList(filter, projection, sort, limit, skip);

                result.Data.JDProductImportTasks = TaskList;
                result.Data.Count = this.JDProductImportTaskRep.GetList(filter).Count;
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 导入JD商品- 重试
        /// </summary>
        /// <param name="taskID"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result ImportRetry(string taskID, OperatorUser user)
        {
            Result result = new Result();

            try
            {
                JDProductImportTaskRep.UpdateOne(x => x.ID == taskID,
                    u => u.Set(x => x.ImportJDProductStatus, ImportJDProductStatus.Created)
                    .Set(x => x.Status, Status.Normal)
                    .Set(x => x.UpdateTime, DateTime.Now)
                    .Set(x => x.Updator, user.Name)
                    .Set(x => x.UpdatorID, user.UID)
                    );
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }
        #endregion

        #region AccessToken

        /// <summary>
        /// 刷新Token
        /// </summary>
        /// <returns></returns>
        public Result ReGetAccessToken()
        {
            Result result = new Result();

            try
            {
                var res = JDAccessTokenService.GetInstance.ReGetAccessToken();

                if (res.Item1 == false)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = res.Item2;
                }

            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        #endregion
    }
}
