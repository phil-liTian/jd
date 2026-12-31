using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Seckill;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 秒杀
    /// </summary>
    public class SeckillController : BaseApiController
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        [CheckPermission(PermissionType.SeckillList)]
        [HttpPost]
        [CheckUltraVires]
        public Result<List<SeckillModel>, long> GetList(SeckillsRequestModel request)
        {
            return SeckillBusiness.GetInstance.GetList(request);
        }

        /// <summary>
        /// 获取秒杀活动详情
        /// </summary>
        [CheckPermission(PermissionType.SeckillList)]
        [HttpPost]
        [CheckUltraVires]
        public Result<GetSeckillReponse> GetDetail(SeckillGetDetailRequest request)
        {
            return SeckillBusiness.GetInstance.GetDetail(request);
        }

        /// <summary>
        /// 保存秒杀活动
        /// </summary>
        [CheckPermission(PermissionType.SeckillEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result<Seckill> Save(SeckillSaveRequest entity)
        {
            return SeckillBusiness.GetInstance.Save(entity);
        }


        /// <summary>
        /// 是否已存在同时段sku（排除指定秒杀）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.SeckillEdit)]
        [CheckUltraVires]
        public Result<List<long>> ExistSamePeriod(ExistSamePeriodRequest request)
        {
            return SeckillBusiness.GetInstance.ExistSamePeriod(request);
        }

        /// <summary>
        /// 秒杀上线
        /// </summary>
        [CheckPermission(PermissionType.SeckillEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result Online(SeckillOnlineRequest request)
        {
            return SeckillBusiness.GetInstance.Online(request, CurrentUID, CurrentUName);
        }

        /// <summary>
        /// 秒杀下线
        /// </summary>
        [CheckPermission(PermissionType.SeckillEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result Offline(SeckillOfflineRequest request)
        {
            return SeckillBusiness.GetInstance.Offline(request, CurrentUID, CurrentUName);
        }

        /// <summary>
        /// 删除
        /// </summary>
        [CheckPermission(PermissionType.SeckillEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result Delete(SeckillDeleteRequest request)
        {
            return SeckillBusiness.GetInstance.Delete(request, CurrentUID, CurrentUName);
        }

        /// <summary>
        /// 修改权重
        /// </summary>
        [CheckPermission(PermissionType.SeckillEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result ChangeRank(SeckillChangeRankRequest request)
        {
            return SeckillBusiness.GetInstance.ChangeRank(request, CurrentUID, CurrentUName);
        }

        #region 秒杀配置

        /// <summary>
        /// 保存配置
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionType.SeckillEdit)]
        [CheckUltraVires]
        public Result<SeckillSetting> SaveSetting(SeckillSetting entity)
        {
            return SeckillBusiness.GetInstance.SaveSetting(entity);
        }

        /// <summary>
        /// 获取配置
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionType.SeckillEdit)]
        [CheckUltraVires]
        public Result<SeckillSetting> GetSetting(GetSettingRequest request)
        {
            return SeckillBusiness.GetInstance.GetSetting(request);
        }

        #endregion

        #region 获取秒杀库存
        /// <summary>
        /// 获取秒杀库存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.SeckillList)]
        [HttpPost]
        [CheckUltraVires]
        public Result<GetSeckillroductStockResponse> GetSeckillStock(GetSeckillProductStockRequest request)
        {
            var result = new Result<GetSeckillroductStockResponse>();
            try
            {
                result.Data = SeckillBusiness.GetInstance.GetSeckillStock(request);
            }
            catch (Exception e)
            {
                result.Code = CodeEnum.Error;
                result.Message = e.Message;
            }
            return result;
        }
        #endregion

        #region 秒杀二期
        /// <summary>
        /// 获取秒杀活动 选中商品弹出层
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.SeckillEdit)]
        [CheckUltraVires]
        public Result<SelectProductModel> GetSeckillSelectProduct(GetSeckillProductAndSpecRequest request) {
            return SeckillBusiness.GetInstance.GetSeckillSelectProduct(request.MallID, request.ShopID, request.ProductIDs,request.Keyword,request.STime,request.ETime, request.PageIndex, request.PageSize, isSupportCoupon: true,IsFilterBannedShop:true,includeGroup:false);
        }
        #endregion


        /// <summary>
        /// 秒杀活动导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.SeckillList)]
        [CheckUltraVires]
        public async Task<Result> Export(SeckillsRequestModel request) {
            return await SeckillBusiness.GetInstance.Export(request,this.CurrentCMSUser, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey);
        }

        #region 商户秒杀

        /// <summary>
        /// 秒杀审批通过
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.SeckillEdit)]
        [CheckUltraVires]
        public Result Approve(SeckillAuditRequest request) {
            return SeckillBusiness.GetInstance.SeckillAudit(request, true, this.CurrentCMSUser);
        }

        /// <summary>
        /// 秒杀审批驳回
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.SeckillEdit)]
        [CheckUltraVires]
        public Result Reject(SeckillAuditRequest request) {
            return SeckillBusiness.GetInstance.SeckillAudit(request, false, this.CurrentCMSUser);
        }

        #endregion
    }
}
