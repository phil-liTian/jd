using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;
using Repository.IEntity;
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
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 公共商品库-渠道
    /// </summary>
    public class ProductChannelController : BaseApiController
    {
        #region 查询

        /// <summary>
        /// 通过条件查询渠道信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions]
        public Result GetList(ProductChannelSearch search)
        {
            return ProductChannelBusiness.GetInstance.GetList(search);
        }

        /// <summary>
        /// 通过ChannelID 获取渠道信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermissions]
        public Result GetChannels([FromRouteAndQuery] long id)
        {
            return ProductChannelBusiness.GetInstance.GetChannels(id);
        }

        [HttpPost]
        [CheckPermission(PermissionType.PCL_ChannelList)]
        public Result GetChannelsBySourceType(ProductChannelSourceTypeSearch search)
        {
            return ProductChannelBusiness.GetInstance.GetChannelsBySourceType(search);
        }

        #endregion

        #region 渠道新增或修改

        /// <summary>
        /// 渠道新增或修改
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ChannelEdit)]
        [HttpPost]
        [CheckUltraViresPCL]
        public Result AddUpdateEntity(ProductChannel entity)
        {
            return ProductChannelBusiness.GetInstance.AddUpdateEntity(entity, this.ToUser());
        }

        #endregion


        [HttpPost]
        [CheckPermission(PermissionType.PCL_ChannelList)]
        [CheckUltraViresPCL]
        public async Task<Result<string>> GetAccountBalance(ProductSource3TP type = ProductSource3TP.JDVOP)
        {
            return await ProductChannelBusiness.GetInstance.GetAccountBalance(type);
        }


        /// <summary>
        /// 获取指定渠道的清结算中心资金池余额集合
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PCL_ChannelList)]
        [CheckUltraViresPCL]
        public async Task<Result<List<SettlementBalanceModel>>> GetSettlementBalanceList(GetSettlementBalanceListRequest request)
        {
            return await ProductChannelBusiness.GetInstance.GetSettlementBalanceList(request);
        }


        /// <summary>
        /// 通过条件查询渠道信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.PCL_ProductChosenCategoryList)]
        [CheckUltraViresPCL]
        public Result GetListForPCL(ProductChannelSearch search)
        {
            return ProductChannelBusiness.GetInstance.GetList(search);
        }


        #region 集团接口

        /// <summary>
        /// 集团层获取渠道列表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraViresGroup]
        public Result GetChannelsBySourceTypeForGroup(ProductChannelSourceTypeSearch search)
        {
            if (search.GroupID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            return ProductChannelBusiness.GetInstance.GetChannelsBySourceType(search);
        }

        /// <summary>
        /// 通过条件查询渠道信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraViresGroup]
        public Result GetListForGroup(ProductChannelSearch search)
        {
            if (search.GroupID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            return ProductChannelBusiness.GetInstance.GetList(search);
        }

        /// <summary>
        /// 渠道新增或修改
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraViresGroup]
        public Result AddUpdateEntityForGroup(ProductChannel entity)
        {
            if (entity.GroupID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            return ProductChannelBusiness.GetInstance.AddUpdateEntity(entity, this.ToUser());
        }

        /// <summary>
        /// 通过ChannelID 获取渠道信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckUltraViresGroup]
        public Result GetChannelsForGroup([FromQuery] long id,long groupId)
        {
          
            return ProductChannelBusiness.GetInstance.GetChannels(id, groupId);
        }

        #endregion

    }
}
