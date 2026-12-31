using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.Entity.Receipt;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.ContractModel.MPAPI;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.ClientUser.MP.Service
{
    /// <summary>
    /// 小票模板/积分作废原因配置读取接口
    /// </summary>
    public static class ReceiptTemplateService
    {
        private static readonly MemoryCache TemplateCache = new MemoryCache(new MemoryCacheOptions());
        private static readonly TimeSpan TemplateTtl = TimeSpan.FromSeconds(60);

        #region 仓储
        private static ShopReceiptTemplateRepo shopReceiptTemplateRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopReceiptTemplateRepo>();
            }
        }

        private static BonusDiscardReasonRepo bonusDiscardReasonRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusDiscardReasonRepo>();
            }
        }
        #endregion

        /// <summary>
        /// 获取店铺小票模板（mall+shop 缓存 60s）
        /// </summary>
        public static async Task<ShopReceiptTemplateGetResponse> GetShopTemplate(ShopReceiptTemplateGetRequest request)
        {
            ShopReceiptTemplateGetResponse res = new ShopReceiptTemplateGetResponse() { Data = new ShopReceiptTemplateGetCModel() };
            if (request == null || request.MallID == 0 || request.ShopID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var cacheKey = "ShopReceiptTemplate_" + request.MallID + "_" + request.ShopID;
            if (TemplateCache.TryGetValue(cacheKey, out ShopReceiptTemplateGetResponse cached) && cached != null)
            {
                return cached;
            }

            ShopReceiptTemplate entity = null;
            try
            {
                entity = await shopReceiptTemplateRepo.GetAsync(t => t.MallID == request.MallID && t.ShopID == request.ShopID && t.Status == Status.Normal);
            }
            catch
            {
                //读取失败≠无模板，前端必须提示重试不得放行；失败响应不缓存
                res.Code = -1;
                res.Message = "模板读取失败，请重新加载";
                return res;
            }

            if (entity == null)
            {
                res.Data.HasTemplate = false;
                TemplateCache.Set(cacheKey, res, new MemoryCacheEntryOptions().SetAbsoluteExpiration(TemplateTtl));
                return res;
            }

            res.Data.HasTemplate = true;
            res.Data.ShopID = entity.ShopID;
            res.Data.ShopName = entity.ShopName;
            res.Data.ShopCode = entity.ShopCode;
            res.Data.IsMallReceipt = entity.IsMallReceipt;
            res.Data.InnerTemplatePhoto = entity.InnerTemplatePhoto;
            res.Data.InnerRemark = entity.InnerRemark;
            res.Data.CustomerTemplatePhoto = entity.CustomerTemplatePhoto;
            res.Data.CustomerRemark = entity.CustomerRemark;
            TemplateCache.Set(cacheKey, res, new MemoryCacheEntryOptions().SetAbsoluteExpiration(TemplateTtl));
            return res;
        }

        /// <summary>
        /// 获取积分作废原因列表
        /// </summary>
        public static async Task<DiscardReasonListResponse> DiscardReasonList(DiscardReasonListRequest request)
        {
            DiscardReasonListResponse res = new DiscardReasonListResponse() { Data = new DiscardReasonListCModel() };
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var config = await bonusDiscardReasonRepo.GetAsync(t => t.MallID == request.MallID);
            if (config == null || config.ReasonList == null)
            {
                res.Data.OnlySelectReason = false;
                res.Data.ReasonList = new List<BonusDiscardReasonItem>();
                return res;
            }

            res.Data.OnlySelectReason = config.OnlySelectReason;
            res.Data.ReasonList = config.ReasonList.OrderBy(x => x.Sort).ToList();
            return res;
        }
    }
}
