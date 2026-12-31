using Mallcoo.Lib.Enum;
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
        public Result GetList(ProductChannelSearch search)
        {
            return ProductChannelBusiness.GetInstance.GetList(search);
        }

        /// <summary>
        /// 通过ChannelID 获取渠道信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Result GetChannels(long id)
        {
            return ProductChannelBusiness.GetInstance.GetChannels(id);
        }

        [HttpPost]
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
        public Result AddUpdateEntity(ProductChannel entity)
        {
            return ProductChannelBusiness.GetInstance.AddUpdateEntity(entity, this.ToUser());
        }

        #endregion


        [HttpPost]
        public Result<string> GetAccountBalance()
        {
            return ProductChannelBusiness.GetInstance.GetAccountBalance();
        }


        /// <summary>
        /// 获取指定渠道的清结算中心资金池余额集合
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PCL_ChannelList)]
        public async Task<Result<List<SettlementBalanceModel>>> GetSettlementBalanceList(GetSettlementBalanceListRequest request)
        {
            return await ProductChannelBusiness.GetInstance.GetSettlementBalanceList(request);
        }
    }
}
