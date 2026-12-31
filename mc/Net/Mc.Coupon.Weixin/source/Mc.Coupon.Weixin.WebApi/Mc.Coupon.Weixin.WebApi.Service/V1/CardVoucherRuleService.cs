using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Entity.CouponCenter;
using Mc.Coupon.Weixin.Enum;
using Mc.Coupon.Weixin.Enum.ConponCenter;
using Mc.Coupon.Weixin.WebApi.ContractModel.V1.Stocks;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.Coupon.Weixin.API.Repository.WxCoupon;
using Mc.Coupon.Weixin.Util;
using Mc.Coupon.Weixin.WebApi.ContractModel.V1.Coupon;
using Mc.Coupon.Weixin.WebApi.Repository.SPMall;
using Mc.Coupon.Weixin.Entity.SPMall;
using Mc.Coupon.Weixin.WebApi.Repository.Error;
using Newtonsoft.Json;

namespace Mc.Coupon.Weixin.WebApi.Service.V1
{
    public class CardVoucherRuleService
    {
        #region 仓储服务
        /// <summary>
        /// 商户DB
        /// </summary>
        private static ShopRepositoryAsync shopRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<ShopRepositoryAsync>(); }
        }

        /// <summary>
        /// 券模板DB访问
        /// </summary>
        private static CardVoucherRuleRepoAsync ruleRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<CardVoucherRuleRepoAsync>(); }
        }

        /// <summary>
        /// 错误日志
        /// </summary>
        private static ErrorLogRepositoryAsync errRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<ErrorLogRepositoryAsync>(); }
        }
        #endregion

        /// <summary>
        /// 清结算中心服务
        /// </summary>
        OccupyOrderService occupyService = new OccupyOrderService();

        #region 券中心查询
        /// <summary>
        /// 券中心查询券规则列表（仅访问DB）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Tuple<long, List<CardVoucherRule>>> GetCVRListAsync(GetRulesParam request)
        {
            return await ruleRepo.GetPageListAsync(request.MallID, request.Name, request.PlatformRuleNo, request.IsOnlyValidData, request.pageSize, request.pageIndex);
        }
        /// <summary>
        /// 查询微信券批次StockId
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<CardVoucherRule>> GetRuleStockIds(GetRulesParam request)
        {
            return await ruleRepo.GetNotStopVoucherRule(request.MallID);
        }

        /// <summary>
        /// ID列表查询券规则列表（访问DB）
        /// </summary>
        /// <param name="IdList"></param>
        /// <returns></returns>
        public async Task<List<CardVoucherRule>> GetCVRListByIdsAsync(IEnumerable<long> IdList)
        {
            return await ruleRepo.GetListByIdsAsync(IdList);
        }

        #endregion

        #region 券规则相关简单操作
        /// <summary>
        /// 根据主键或者微信批次ID查询一条券规则
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="ruleNo">微信批次ID</param>
        /// <returns></returns>
        public async Task<CardVoucherRule> GetRuleByIdAsync(long id = 0, string ruleNo = "")
        {
            return await ruleRepo.GetRuleByIdAsync(id, ruleNo);
        }

        /// <summary>
        /// 单条更新
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="old"></param>
        /// <returns></returns>
        public async Task UpdateAsync(CardVoucherRule newRule, CardVoucherRule oldRule)
        {
            try
            {
                await ruleRepo.UpdateRule(newRule, oldRule);
            }
            catch (Exception ex)
            {
                var param = JsonConvert.SerializeObject(newRule);
                await errRepo.InsertExceptionLogAsync("CardVoucherRuleService.UpdateAsync", "数据更新失败：" + ex.Message, ex, param);
            }
        }

        /// <summary>
        /// 单条新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task InsertAsync(CardVoucherRule entity)
        {
            try
            {
                entity.RuleID = IdBuilder.CreateRuleId(entity.RuleNo);
                await ruleRepo.InsertAsync(entity);
            }
            catch (Exception ex)
            {
                var param = JsonConvert.SerializeObject(entity);
                await errRepo.InsertExceptionLogAsync("CardVoucherRuleService.InsertAsync", "数据新增失败：" + ex.Message, ex, param);
            }

        }


        /// <summary>
        /// 更新商户信息
        /// </summary>
        /// <param name="id">券规则ID</param>
        /// <param name="ShopList">猫酷商户列表</param>
        /// <param name="Merchants">微信方商户号</param>
        /// <returns></returns>
        public async Task UpdateShop(long id, List<JoinShop> shopList = null, List<string> merchants = null)
        {
            try
            {
                await ruleRepo.UpdateShop(id, shopList, merchants);
            }
            catch (Exception ex)
            {
                var param = JsonConvert.SerializeObject(new { id, shopList, merchants });
                await errRepo.InsertExceptionLogAsync("CardVoucherRuleService.UpdateShop", "更新商户信息失败", ex, param);
            }
        }

        /// <summary>
        /// 判断商户相等
        /// </summary>
        /// <param name="newShops"></param>
        /// <param name="oldShops"></param>
        /// <returns></returns>
        public bool ShopEq(List<JoinShop> newShops, List<JoinShop> oldShops)
        {
            if (newShops == null && oldShops == null)
            {
                return true;
            }
            if (newShops != null)
            {
                if (oldShops != null)
                {
                    if (newShops.Count == 0 && oldShops.Count == 0)
                    {
                        return true;
                    }
                    if (newShops.Count == oldShops.Count)
                    {
                        var newShopIds = newShops.Select(x => x.ID).ToList();
                        var oldShopIds = oldShops.Select(x => x.ID).ToList();
                        var intersectIds = newShopIds.Intersect(oldShopIds).ToList();
                        if (intersectIds.Count == newShopIds.Count)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// 更新商户版本号
        /// </summary>
        /// <param name="id">券模板主键</param>
        /// <param name="versionId">商户版本号</param>
        /// <returns></returns>
        public async Task UpdateVersionId(long id, long versionId)
        {
            try
            {
                await ruleRepo.UpdateVersionId(id, versionId);
            }
            catch (Exception ex)
            {
                var param = JsonConvert.SerializeObject(new { id, versionId });
                await errRepo.InsertExceptionLogAsync("CardVoucherRuleService.UpdateVersionId", "更新商户版本号失败", ex, param);
            }

        }

        /// <summary>
        /// 获取所有已绑定商场的批次
        /// </summary>
        /// <returns></returns>
        public async Task<List<CardVoucherRule>> GetHasMallRule(long mallId, string stockid)
        {
            return await ruleRepo.GetHasMallRule(mallId, stockid);
        }

        #endregion

        #region 商户表相关
        /// <summary>
        /// ID列表查询商户（访问商户表）
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<Shop>> GetShopListByIds(List<long> ids)
        {
            return await shopRepo.GetShopListByIds(ids);
        }
        #endregion
    }
}
