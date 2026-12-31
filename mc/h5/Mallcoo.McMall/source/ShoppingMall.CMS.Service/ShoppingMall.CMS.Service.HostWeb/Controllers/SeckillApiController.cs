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

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 猫管家 秒杀接口
    /// </summary>
    public class SeckillApiController : BaseApiController
    {

        /// <summary>
        /// 获取列表
        /// </summary>
        [CheckPermission(PermissionType.ShopSeckill)]
        [HttpPost]
        [CheckUltraVires]
        public Result<List<SeckillModel>, long> GetList(SeckillsRequestModel request)
        {
            if (request.ShopID <= 0)
            {
                return new Result<List<SeckillModel>, long>() { Code = CodeEnum.ParamError, Message = "参数错误" };
            }
            return SeckillBusiness.GetInstance.GetList(request);
        }

        /// <summary>
        /// 获取秒杀活动详情
        /// </summary>
        [CheckPermission(PermissionType.ShopSeckill)]
        [HttpPost]
        [CheckUltraVires]
        public Result<GetSeckillReponse> GetDetail(SeckillGetDetailRequest request)
        {
            if (request.ShopID <= 0)
            {
                return Result<GetSeckillReponse>.Error(CodeEnum.ParamError, "参数错误");
            }
            return SeckillBusiness.GetInstance.GetDetail(request);
        }


        /// <summary>
        /// 保存秒杀活动
        /// </summary>
        [CheckPermission(PermissionType.ShopSeckill)]
        [CheckUltraVires]
        [HttpPost]
        public Result<Seckill> Save(SeckillSaveRequest request)
        {
            if (request.ShopID <= 0)
            {
                return Result<Seckill>.Error(CodeEnum.ParamError, "参数错误");
            }
            return SeckillBusiness.GetInstance.Save(request);
        }


        /// <summary>
        /// 秒杀上线
        /// </summary>
        [CheckPermission(PermissionType.ShopSeckill)]
        [CheckUltraVires]
        [HttpPost]
        public Result Online(SeckillOnlineRequest request)
        {
            if (request.ShopID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            return SeckillBusiness.GetInstance.Online(request, CurrentUID, CurrentUName);
        }

        /// <summary>
        /// 秒杀下线
        /// </summary>
        [CheckPermission(PermissionType.ShopSeckill)]
        [CheckUltraVires]
        [HttpPost]
        public Result Offline(SeckillOfflineRequest request)
        {
            if (request.ShopID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            return SeckillBusiness.GetInstance.Offline(request, CurrentUID, CurrentUName);
        }

        /// <summary>
        /// 删除
        /// </summary>
        [CheckPermission(PermissionType.ShopSeckill)]
        [CheckUltraVires]
        [HttpPost]
        public Result Delete(SeckillDeleteRequest request)
        {
            if (request.ShopID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            return SeckillBusiness.GetInstance.Delete(request, CurrentUID, CurrentUName);
        }

        /// <summary>
        /// 修改权重
        /// </summary>
        [CheckPermission(PermissionType.ShopSeckill)]
        [CheckUltraVires]
        [HttpPost]
        public Result ChangeRank(SeckillChangeRankRequest request)
        {
            if (request.ShopID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            return SeckillBusiness.GetInstance.ChangeRank(request, CurrentUID, CurrentUName);
        }

        /// <summary>
        /// 获取秒杀活动 选中商品弹出层
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ShopSeckill)]
        [CheckUltraVires]
        [HttpPost]
        public Result<SelectProductModel> GetSeckillSelectProduct(GetSeckillProductAndSpecRequest request)
        {
            if (request.ShopID <= 0)
            {
                return Result<SelectProductModel>.Error(CodeEnum.ParamError, "参数错误");
            }
            return SeckillBusiness.GetInstance.GetSeckillSelectProduct(request.MallID, request.ShopID, request.ProductIDs, request.Keyword, request.STime, request.ETime, request.PageIndex, request.PageSize, isSupportCoupon: true, IsFilterBannedShop: true);
        }


    }
}
