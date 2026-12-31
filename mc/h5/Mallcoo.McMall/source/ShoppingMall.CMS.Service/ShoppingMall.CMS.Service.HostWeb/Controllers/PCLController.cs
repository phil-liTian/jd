using Mallcoo.Lib.Enum;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ShoppingMall.ThirdParty.Service.Model.JD.JDProduct;
using System.Threading.Tasks;
using ShoppingMall.CMS.Business.JDVOP;
using ShoppingMall.CMS.Business.JD;
using ShoppingMall.CMS.Business.Flush;
using System.Web;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.Entity.JDHK;
using ShoppingMall.CMS.Business.Fulu;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 公共商品库-商品
    /// </summary>
    public class PCLController : BaseApiController
    {
        #region 查询

        /// <summary>
        /// 通过条件查询公共商品库-商品信息
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ProductList)]
        public Result Search(ProductSearch search)
        {

            //Result<List<FindWareGroupsResponse>>  Groups=JDProductBusiness.GetInstance.FindWareGroups(1, 10);

            //Result<FindSkusByGroupCodeResponse> skuList= JDProductBusiness.GetInstance.FindSkusByGroupCode(Groups.Data[2].skuGroupCode, 1, 10);

            return PCLBusiness.GetInstance.Search(search);
        }

        #endregion

        #region JD商品导入

        /// <summary>
        /// 获取JD商品组
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ProductList)]
        public Result FindWareGroups(int pageNo = 1, int pageSize = 20)
        {
            return JDProductBusiness.GetInstance.FindWareGroups(pageNo, pageSize);
        }

        /// <summary>
        /// 获取商品组商品
        /// 1. 江湖后台商品
        /// 2. 开普勒商品
        /// </summary>
        /// <param name="groupCode">1.江湖后台商品为商品组Code, 2. 开普勒商品为云交易系统的渠道ID</param>
        /// <param name="name">商品名称</param>
        /// <param name="sku">sku</param>
        /// <param name="pageNo"></param>
        /// <param name="pageSize"></param>
        /// <param name="scrollId">es游标id</param>
        /// <param name="sourceType">来源类型</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ProductList)]
        public async Task<Result> FindSkusByGroupCode(string groupCode, string name, string sku, int pageNo = 1, int pageSize = 20, string scrollId = "", int sourceType = 0)
        {
            if (sourceType == (int)ProductSource3TP.JDCPT)
            {
                //开普勒商品
                return await JDCPTBusiness.GetInstance.FindJDCPTSkus(name, sku, pageNo, pageSize);

            }
            else if (sourceType == (int)ProductSource3TP.JDWorldwide)
            {
                //京东全球购商品
                return await JDWorldwideBusiness.GetInstance.FindJDWorldwideSkus(name, sku, pageNo, pageSize);
            }
            else if (sourceType == (int)ProductSource3TP.XKCUN)
            {
                return await XKCUNBusiness.GetInstance.FindXKCUNSkus(name, sku, pageNo, pageSize);
            }
            else if (sourceType == (int)ProductSource3TP.JDVOP)
            {
                return JDVOPBusiness.GetInstance.FindSkus(name, pageNo, pageSize);
            }
            else if (sourceType == (int)ProductSource3TP.Fulu)
            {
                //福禄
                return await FuluProductBusiness.GetInstance.FindFuluSkus(name, sku, pageNo, pageSize);
            }
            else
            {
                //江湖商品
                return JDProductBusiness.GetInstance.FindSkusByGroupCode(groupCode, pageNo, pageSize);
            }

        }

        /// <summary>
        /// 导入JD商品
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.JD_ProductImport)]
        public Result ImportJDProducts(ImportJDProductRequest request)
        {
            return JDProductBusiness.GetInstance.ImportJDProducts(request, this.ToUser());
        }

        /// <summary>
        /// 查询JD导入商品任务表集合
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JD_ProductImport)]
        public Result<JDProductImportTaskDomain> SearchJDProductImpoartTask(JDProductImportTaskSearch search)
        {
            return JDProductBusiness.GetInstance.SearchJDProductImpoartTask(search);
        }

        /// <summary>
        /// 获取一个导入任务
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.JD_ProductImport)]
        public Result GetOneJDImportTask(string taskID)
        {
            return JDProductBusiness.GetInstance.GetOneJDImportTask(taskID);
        }

        /// <summary>
        /// 重试导入
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.JD_ProductImport)]
        public Result ImportRetry(string taskID)
        {
            return JDProductBusiness.GetInstance.ImportRetry(taskID, this.ToUser());
        }

        #endregion

        #region JD商品接口AccessToken刷新 - 需要做成定时任务

        /// <summary>
        /// 刷新Token
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public Result ReGetAccessToken()
        {
            return JDProductBusiness.GetInstance.ReGetAccessToken();
        }

        #endregion

        #region 清除指定商场的公共库同步的数据

        /// <summary>
        /// 清除指定商场的公共库同步的数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        [HttpGet]
        public Result PCLClear(long mallID)
        {
            return PCLSyncBusiness.GetInstance.PCLClear(mallID);
        }
        #endregion

        #region  PCL商品等信息同步
        /// <summary>
        /// 同步公共商品数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        [HttpGet]
        public Result PCLSync(long mallID)
        {
            return PCLSyncBusiness.GetInstance.PCLSync(mallID);
        }

        /// <summary>
        /// 用于修复价格同步时的问题 - 后期修复价格同步异常后，需要删除该接口
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public Result FixProductSpecData(long id)
        {
            Result result = new Result();

            var product = ProductBusiness.GetInstance.GetEntity(id);

            //如果是公共商品新增，则做商品同步
            PCLSyncBusiness.GetInstance.ConductPublicProduct(product.Data);

            return result;
        }

        #endregion

        /// <summary>
        /// 将公共库数据完整同步给指定商场【手动同步】
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="source3TP">同步单类型</param>
        /// <returns></returns>
        [HttpGet]
        public Result MallSyncPCL(long mallID, ProductSource3TP? source3TP)
        {
            Result result = new Result();

            Result<Entity.MallConfig> mallConfigResult = MallConfigBusiness.GetInstance.Get(mallID);

            result.Message = PCLSyncBusiness.GetInstance.ConductMall(mallConfigResult.Data, source3TP);

            return result;
        }


        #region 海库京东POP店商品

        /// <summary>
        /// 获取导入记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public PageResult<List<JDPOPHKImportRecord>> GetImportList(GetJDPOPHKRecordRequest request)
        {
            return PCLSyncBusiness.GetInstance.GetImportList(request);
        }

        /// <summary>
        /// 京东POP店商品导入
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public Result JDPOPProductImport()
        {
            var result = new Result();
            HttpFileCollection files = HttpContext.Current.Request.Files;
            if (files == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "文件不能为空";
                return result;
            }
            var file = files[0];
            string currFileExtension = file.FileName.Substring(file.FileName.LastIndexOf("."));
            if (currFileExtension != ".xlsx" && currFileExtension != ".xls")
            {
                result.Code = CodeEnum.Error;
                result.Message = "请上传Excel文件";
                return result;
            }
            string categoryIds = HttpContext.Current.Request.Form["categoryIds"];
            if (string.IsNullOrWhiteSpace(categoryIds))
            {
                result.Code = CodeEnum.Error;
                result.Message = "请选择商品分类";
                return result;
            }
            return PCLSyncBusiness.GetInstance.ImportJDPOPProduct(file.InputStream, categoryIds, currFileExtension == ".xlsx", CurrentCMSUser);
        }

        #endregion
    }
}
