using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.Business.Fulu;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Api.Pgae;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.CMS.BusinessModel.Fulu;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Service.HostWeb.Core;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Response.Product;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    ///  商场产品列表
    /// </summary>
    public class MallProductController : BaseApiController
    {
        /// <summary>
        /// 查询商品列表数量
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckUltraVires]
        [HttpPost]
        [CheckPermissions(PermissionType.MallProductList, PermissionType.ProductList)]
        public Result SearchCount(ProductSearch search)
        {
            return MallProductBusiness.GetInstance.SearchCount(search);
        }

        /// <summary>
        /// 查询商品列表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckUltraVires]
        [HttpPost]
        [CheckPermissions(PermissionType.MallProductList,PermissionType.ProductList)]
        public Result Search(ProductSearch search)
        {
            //内部用户不做拦截
            //if (CurrentCMSUser.IdentityType != Mc.MPUserIdentity.Enum.CMSUserType.InnerUser && !CheckPMSAttribute.Check(search.MallID))
            //{
            //    return new Result<ProductDomain>
            //    {
            //        Data = new ProductDomain(),
            //        Code = CodeEnum.Success,
            //        Message= "(销控)项目过期"
            //    };
            //}
            return MallProductBusiness.GetInstance.Search(search,CurrentCMSUser);
        }

        /// <summary>
        /// 查询待审核商品列表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckUltraVires]
        [HttpPost]
        [CheckPermission(PermissionType.MallProductCheck)]
        public Result SearchForApprove(ProductSearch search)
        {
            //上架待审批
            search.OnSaleStatus = 4;
            //内部用户不做拦截
            if (CurrentCMSUser.IdentityType != Mc.MPUserIdentity.Enum.CMSUserType.InnerUser && !CheckPMSAttribute.Check(search.MallID))
            {
                return new Result<ProductDomain>
                {
                    Data = new ProductDomain(),
                    Code = CodeEnum.Success
                };
            }
            return MallProductBusiness.GetInstance.Search(search, CurrentCMSUser);
        }



        /// <summary>
        /// 查询商品列表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckUltraVires]
        [HttpPost]
        [CheckPermission(PermissionType.TiktokProduct)]
        public Result SearchForDY(ProductSearch search)
        {
            //内部用户不做拦截
            if (CurrentCMSUser.IdentityType != Mc.MPUserIdentity.Enum.CMSUserType.InnerUser && !CheckPMSAttribute.Check(search.MallID, TiktokProdCode))
            {
                return new Result<ProductDomain>
                {
                    Data = new ProductDomain(),
                    Code = CodeEnum.Success
                };
            }
            //写死
            search.sf = "CreateTime";
            search.sd = "desc";
            return MallProductBusiness.GetInstance.Search(search, CurrentCMSUser);
        }


        /// <summary>
        /// 查询商户
        /// </summary>
        /// <param name="id"></param>
        /// <param name="excludeDel">是否排除删除冻结商户</param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermissions]
        public Result GetShops([FromRouteAndQuery] long id, bool excludeDel = false,bool includeGroup=false)
        {
            var hasVires = CheckLoginUtil.CheckCurrentUserHasMallPermission(mallID:id);
            if (!hasVires)
            {
                return Result.Error(CodeEnum.Error, "无权限");
            }
            return MallProductBusiness.GetInstance.GetShops(id, excludeDel,includeGroup:false);
        }


        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.MallProductList)]
        [CheckUltraVires]
        [HttpPost]
        public Result Export(ProductSearch search)
        {
            return MallProductBusiness.GetInstance.Search(search, CurrentCMSUser);
        }

        /// <summary>
        /// 申请上架通过
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.MallProductCheck)]
        [CheckUltraVires]
        [HttpPost]
        [HttpGet]
        public Result ApproveOnSale([FromRouteAndQuery] long id,long mallId)
        {
            return MallProductBusiness.GetInstance.ApproveOnSale(id, mallId, this.CurrentCMSUser);
        }


        /// <summary>
        /// 申请上架驳回
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.MallProductCheck)]
        [CheckUltraVires]
        [HttpPost]
        [HttpGet]
        public Result RejctOnSale([FromRouteAndQuery] long id, long mallId)
        {
            return MallProductBusiness.GetInstance.RejctOnSale(id,mallId, this.CurrentCMSUser);
        }
        /// <summary>
        /// 新商品申请上架驳回
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.MallProductCheck)]
        [CheckUltraVires]
        [HttpPost]
        public Result RejctOnSaleNew(RejctOnSaleRequest request)
        {
            return MallProductBusiness.GetInstance.RejctOnSale(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 批量 申请上架通过  申请上架驳回
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.MallProductCheck)]
        [CheckUltraVires]
        [HttpPost]
        public Result ProductExamineBatch(ProductExamineBacthRequest request)
        {
            return MallProductBusiness.GetInstance.ProductExamineBatch(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 商品的商场排序修改
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.MallProductList)]
        [CheckUltraVires]
        [HttpPost]
        public Result ChangeMallRank(ChangeMallRankRequest request)
        {
            return MallProductBusiness.GetInstance.ChangeMallRank(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 获取昂捷商品列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="name"></param>
        /// <param name="sku"></param>
        /// <param name="pageNo"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.MallProductList)]
        [CheckUltraVires]
        [HttpPost]
        [HttpGet]
        public Result<GetPrdBaseInfoResponse> FindRMISProductList(long mallId, string name, string sku, int pageNo = 1, int pageSize = 20)
        {
            return RMISProductBusiness.GetInstance.FindRMISProductList(mallId, name, sku, pageNo, pageSize);
        }

        /// <summary>
        /// 导入第三方商品
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.MallProductList)]
        [CheckUltraVires]
        [HttpPost]
        public Result Import3tpProducts(Import3tpProductRequest request)
        {
            return RMISProductBusiness.GetInstance.Import3tpProducts(request, this.ToUser());
        }

        /// <summary>
        /// 同步渠道商品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.MallProductList)]
        [CheckUltraVires]
        [HttpPost]
        public Result Sync3tpProduct(Sync3tpProductRequest request)
        {
            return RMISProductBusiness.GetInstance.Sync3tpProduct(request, this.ToUser());
        }



        /// <summary>
        /// 获取商品列表 spu
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.MallProductList)]
        [CheckUltraVires]
        [HttpPost]
        public Result<Page<ProductModel>> SearchSpu(ProductSearch request)
        {
            return MallProductBusiness.GetInstance.SearchSpu(request);
        }

        /// <summary>
        /// 获取商品sku相关
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MallProductList)]
        [CheckUltraVires]
        public Result<ProductSkuDto> ProductSku(GetProductSkuRequest request)
        {
            return MallProductBusiness.GetInstance.GetProductSku(request.MallID, request.ProductId);
        }

        /// <summary>
        /// 新增商品同步配置【给指定商场增加指定的第三方渠道】
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="productSource3"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckUltraVires]
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public string AddSyncConifg(long mallId, ProductSource3TP productSource3)
        {
            MallProductBusiness.GetInstance.AddSyncConfig(mallId, productSource3);
            return "OK";
        }


        /// <summary>
        /// 新增商品同步配置【给指定商场加上所有常规渠道】
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckUltraVires]
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public string AddNormalSyncConifg(long mallId)
        {
            MallProductBusiness.GetInstance.AddNormalSyncConifg(mallId);
            return "OK";
        }


        /// <summary>
        /// 获取福禄商品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.MallProductList)]
        [CheckUltraVires]
        [HttpPost]
        public async Task<PageResult<List<GetFuluProductListModel>>> FindFuluProductList(GetFuluProductListRequest request)
        {
            return  await FuluProductBusiness.GetInstance.GetProductList(request);
        }

        /// <summary>
        /// 查询商户
        /// </summary>
        /// <param name="id"></param>
        /// <param name="excludeDel">是否排除删除冻结商户</param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermission(PermissionType.PCL_OperateTool)]
        [CheckUltraViresPCL]
        public Result GetShopsForPCL([FromRouteAndQuery] long id, bool excludeDel = false)
        {
            return MallProductBusiness.GetInstance.GetShops(id, excludeDel);
        }
    }
}