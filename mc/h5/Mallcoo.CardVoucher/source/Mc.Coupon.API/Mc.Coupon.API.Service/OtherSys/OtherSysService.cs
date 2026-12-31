using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCVR;
using Mc.Coupon.API.Repository;
using Mc.Mall.Entity;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Service
{
    /// <summary>
    /// OtherSys系统相关服务
    /// </summary>
    public class OtherSysService
    {
        #region Init

        private static readonly Lazy<OtherSysService> _lazy = new Lazy<OtherSysService>(() => { return new OtherSysService(); });
        public static OtherSysService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private OtherSysService() { }

        #endregion

        #region 初始化

        /// <summary>
        /// 卡券模板信息-异步仓储
        /// </summary>
        private CardVoucherRuleRepositoryAsync cvrRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>();
            }
        }

        /// <summary>
        /// 商户信息-异步仓储
        /// </summary>
        private ShopRepositoryReaderAsync shopRep
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepositoryReaderAsync>();
            }
        }

        /// <summary>
        /// 商户优惠表-异步仓储
        /// </summary>
        private ShopPromotionRepositoryAsync spRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<ShopPromotionRepositoryAsync>();
            }
        }

        /// <summary>
        /// 商户团购表-异步仓储
        /// </summary>
        private ShopGrouponRepositoryAsync sgRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<ShopGrouponRepositoryAsync>();
            }
        }

        /// <summary>
        /// 投放券管理仓储
        /// </summary>
        private PutInCouponManageRepositoryAsync picmRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<PutInCouponManageRepositoryAsync>();
            }
        }

        /// <summary>
        /// 商户与活动表-异步仓储
        /// </summary>
        private ShopActivityRepositoryAsync saRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<ShopActivityRepositoryAsync>();
            }
        }

        /// <summary>
        /// 商场配置信息
        /// </summary>
        private MallConfigRepositoryReaderAsync mallConfigRep = RepositoryContainer.Resolve<MallConfigRepositoryReaderAsync>();


        /// <summary>
        /// 商户配置表
        /// </summary>
        private ShopConfigRepositoryAsync shopConfigRep = RepositoryContainer.Resolve<ShopConfigRepositoryAsync>();

        #endregion

        #region 更新商户表是否有团购

        /// <summary>
        /// 更新商户表是否有团购
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="cvrID">券模板ID[投放时必填]</param>
        /// <param name="isPutin">是否为投放调用</param>
        /// <param name="grouponID">团购ID</param>
        /// <param name="picmID">投放ID</param>
        /// <returns></returns>
        public async Task UpdateShopHasGroupon(long mallID, long cvrID, bool isPutin, long grouponID = 0, long picmID = 0)
        {
            //是否为投放调用
            if (isPutin)
            {
                //获取券模板信息
                var cvrinfo = await cvrRepAsync.GetByCVRIDAndMallID(cvrID, mallID).ConfigureAwait(false);
                //判断是否为商户核销
                if (cvrinfo.Verification == VerificationType.ShopVerification)
                {
                    if (cvrinfo.JoinShopList.Count < 1) { return; }
                    //取得商户ID集合
                    var shopIDList = cvrinfo.JoinShopList.Select(x => x.ID).ToList();
                    if (shopIDList.Count < 1) { return; }
                    //更新
                    await shopRep.UpdateHasGroupon(mallID, shopIDList, true).ConfigureAwait(false);

                    #region 批量新增商户与团购的关系数据

                    List<ShopGroupon> sgList = new List<ShopGroupon>();
                    ShopGroupon sg;
                    foreach (var item in shopIDList)
                    {
                        sg = new ShopGroupon();
                        sg.CVRID = cvrID;
                        sg.MallID = mallID;
                        sg.GrouponID = grouponID;
                        sg.ShopID = item;
                        sg.PICMID = picmID;
                        sgList.Add(sg);
                    }
                    await sgRepAsync.InsertBatchAsync(sgList);

                    #endregion
                }
            }
            else
            {
                //查询出当前商场下投放到优惠渠道的券模板数据
                var picmList = await picmRepAsync.GetListAsync(x => x.MallID == mallID & x.PutInChannelID == 4 & x.CardVoucherRuleID == cvrID, y => new { y.ID, y.CardVoucherRuleID, y.ThirdPartyID });

                if (picmList == null || picmList.Count == 0)
                {
                    return;
                }

                //取得已经投放到优惠渠道的券模板ID集合
                var cvrIDList = picmList.Select(x => x.CardVoucherRuleID).ToList();
                if (cvrIDList.Count == 0) { return; }

                var cvr = await cvrRepAsync.GetAsync(x => x.ID == cvrID, y => new { y.ID, y.JoinShopList });

                var shopIDList = cvr.JoinShopList.Select(x => x.ID).ToList();
                if (shopIDList.Count < 1) { return; }
                //更新
                await shopRep.UpdateHasGroupon(mallID, shopIDList, true);

                //取得上面查出投放信息所有的投放ID
                var picmIDList = picmList.Select(x => x.ID).ToList();
                //通过投放ID删除团购与商户的关系数据
                await sgRepAsync.DeleteManyAsync(x => picmIDList.Contains(x.PICMID));

                #region 批量新增商户与团购的关系数据

                List<ShopGroupon> sgList = new List<ShopGroupon>();
                ShopGroupon sg;
                foreach (var item0 in picmList)
                {
                    foreach (var item1 in cvr.JoinShopList)
                    {
                        sg = new ShopGroupon();
                        sg.CVRID = cvrID;
                        sg.MallID = mallID;
                        sg.GrouponID = Convert.ToInt64(item0.ThirdPartyID);
                        sg.ShopID = item1.ID;
                        sg.PICMID = item0.ID;
                        sgList.Add(sg);
                    }
                }

                await sgRepAsync.InsertBatchAsync(sgList);

                #endregion
            }
        }

        #endregion

        #region 更新商户表是否有活动

        /// <summary>
        /// 更新商户表是否有活动
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="cvrID">券模板ID[投放时必填]</param>
        /// <param name="isPutin">是否为投放调用</param>
        /// <param name="activityID">活动ID</param>
        /// <param name="picmID">投放ID</param>
        /// <returns></returns>
        public async Task UpdateShopHasActivity(long mallID, long cvrID, bool isPutin, long activityID = 0, long picmID = 0)
        {
            //是否为投放调用
            if (isPutin)
            {
                //获取券模板信息
                var cvrinfo = await cvrRepAsync.GetByCVRIDAndMallID(cvrID, mallID).ConfigureAwait(false);
                //判断是否为商户核销
                if (cvrinfo.Verification == VerificationType.ShopVerification)
                {
                    if (cvrinfo.JoinShopList.Count < 1) { return; }
                    //取得商户ID集合
                    var shopIDList = cvrinfo.JoinShopList.Select(x => x.ID).ToList();
                    if (shopIDList.Count < 1) { return; }
                    //更新
                    await shopRep.UpdateHasActivity(mallID, shopIDList, true).ConfigureAwait(false);

                    #region 批量新增商户与活动的关系数据

                    List<ShopActivity> saList = new List<ShopActivity>();
                    ShopActivity sa;
                    foreach (var item in shopIDList)
                    {
                        sa = new ShopActivity();
                        sa.CVRID = cvrID;
                        sa.MallID = mallID;
                        sa.ActivityID = activityID;
                        sa.ShopID = item;
                        sa.PICMID = picmID;
                        saList.Add(sa);
                    }
                    await saRepAsync.InsertBatchAsync(saList);

                    #endregion
                }
            }
            else
            {
                //查询出当前商场下投放到优惠渠道的券模板数据
                var picmList = await picmRepAsync.GetListAsync(x => x.MallID == mallID & x.PutInChannelID == 4 & x.CardVoucherRuleID == cvrID, y => new { y.ID, y.CardVoucherRuleID, y.ThirdPartyID });

                if (picmList == null || picmList.Count == 0)
                {
                    return;
                }

                //取得已经投放到优惠渠道的券模板ID集合
                var cvrIDList = picmList.Select(x => x.CardVoucherRuleID).ToList();
                if (cvrIDList.Count == 0) { return; }

                var cvr = await cvrRepAsync.GetAsync(x => x.ID == cvrID, y => new { y.ID, y.JoinShopList });

                var shopIDList = cvr.JoinShopList.Select(x => x.ID).ToList();
                if (shopIDList.Count < 1) { return; }
                //更新
                await shopRep.UpdateHasActivity(mallID, shopIDList, true);

                //取得上面查出投放信息所有的投放ID
                var picmIDList = picmList.Select(x => x.ID).ToList();
                //通过投放ID删除活动与商户的关系数据
                await saRepAsync.DeleteManyAsync(x => picmIDList.Contains(x.PICMID));

                #region 批量新增商户与活动的关系数据

                List<ShopActivity> saList = new List<ShopActivity>();
                ShopActivity sa;
                foreach (var item0 in picmList)
                {
                    foreach (var item1 in cvr.JoinShopList)
                    {
                        sa = new ShopActivity();
                        sa.CVRID = cvrID;
                        sa.MallID = mallID;
                        sa.ActivityID = Convert.ToInt64(item0.ThirdPartyID);
                        sa.ShopID = item1.ID;
                        sa.PICMID = item0.ID;
                        saList.Add(sa);
                    }
                }

                await saRepAsync.InsertBatchAsync(saList);

                #endregion
            }
        }

        #endregion

        #region 更新商户表是否有优惠

        /// <summary>
        /// 更新商户表是否有优惠
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="cvrID">券模板ID[投放时必填]</param>
        /// <param name="isPutin">是否为投放调用</param>
        /// <param name="promotionID">优惠ID</param>
        /// <param name="picmID">投放ID</param>
        /// <returns></returns>
        public async Task UpdateShopHasPromotion(long mallID, long cvrID, bool isPutin, long promotionID = 0, long picmID = 0)
        {
            //是否为投放调用
            if (isPutin)
            {
                //获取券模板信息
                var cvrinfo = await cvrRepAsync.GetByCVRIDAndMallID(cvrID, mallID);
                //判断是否为商户核销
                if (cvrinfo.Verification == VerificationType.ShopVerification)
                {
                    if (cvrinfo.JoinShopList.Count < 1) { return; }
                    //取得商户ID集合
                    var shopIDList = cvrinfo.JoinShopList.Select(x => x.ID).ToList();
                    if (shopIDList.Count < 1) { return; }
                    //更新
                    await shopRep.UpdateHasPromotion(mallID, shopIDList, true);

                    #region 批量新增商户与优惠的关系数据

                    List<ShopPromotion> spList = new List<ShopPromotion>();
                    ShopPromotion sp;
                    foreach (var item in shopIDList)
                    {
                        sp = new ShopPromotion();
                        sp.CVRID = cvrID;
                        sp.MallID = mallID;
                        sp.PromotionID = promotionID;
                        sp.ShopID = item;
                        sp.PICMID = picmID;
                        spList.Add(sp);
                    }
                    await spRepAsync.InsertBatchAsync(spList);

                    #endregion
                }
            }
            else
            {
                //查询出当前商场下投放到优惠渠道的券模板数据
                var picmList = await picmRepAsync.GetListAsync(x => x.MallID == mallID & x.PutInChannelID == 3 & x.CardVoucherRuleID == cvrID, y => new { y.ID, y.CardVoucherRuleID, y.ThirdPartyID });

                if (picmList == null || picmList.Count == 0)
                {
                    return;
                }

                //取得已经投放到优惠渠道的券模板ID集合
                var cvrIDList = picmList.Select(x => x.CardVoucherRuleID).ToList();
                if (cvrIDList.Count == 0) { return; }

                var cvr = await cvrRepAsync.GetAsync(x => x.ID == cvrID, y => new { y.ID, y.JoinShopList });

                var shopIDList = cvr.JoinShopList.Select(x => x.ID).ToList();
                if (shopIDList.Count < 1) { return; }
                //更新
                await shopRep.UpdateHasPromotion(mallID, shopIDList, true);

                //取得上面查出投放信息所有的投放ID
                var picmIDList = picmList.Select(x => x.ID).ToList();
                //通过投放ID删除优惠与商户的关系数据
                await spRepAsync.DeleteManyAsync(x => picmIDList.Contains(x.PICMID));

                #region 批量新增商户与优惠的关系数据

                List<ShopPromotion> spList = new List<ShopPromotion>();
                ShopPromotion sp;
                foreach (var item0 in picmList)
                {
                    foreach (var item1 in cvr.JoinShopList)
                    {
                        sp = new ShopPromotion();
                        sp.CVRID = cvrID;
                        sp.MallID = mallID;
                        sp.PromotionID = Convert.ToInt64(item0.ThirdPartyID);
                        sp.ShopID = item1.ID;
                        sp.PICMID = item0.ID;
                        spList.Add(sp);
                    }
                }

                await spRepAsync.InsertBatchAsync(spList);

                #endregion
            }
        }

        #endregion

        #region 获取商户验证控件相关数据

        /// <summary>
        /// 获取商户验证控件相关数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopIDs">商户ID集合</param>
        /// <returns></returns>
        public async Task<Tuple<List<ShopVerificationModel>, List<MallCommercialType>, bool?>> GetShopVerification(long mallID,IEnumerable<long> shopIDs)
        {
            if (mallID < 1 || shopIDs == null || shopIDs.Count() == 0)
            {
                return null;
            }

            var mallConfig = await mallConfigRep.GetAsync(x => x.MallID == mallID);
            mallConfig = mallConfig == null ? new Mall.Entity.MallConfig() { HasPasswordForVerify = false } : mallConfig;

            //var shopList = await shopRep.GetList(mallID);
            var shopList = await shopRep.GetListCommercialType(shopIDs);
            var shopIds = shopList.Select(x => x.ID).Distinct().ToArray();
            var shopConfigList = await shopConfigRep.GetListAsync(x => x.MallID == mallID && shopIds.Contains(x.ShopID));
            //根据ShopID去重
            shopConfigList = shopConfigList.Where((x, i) => shopConfigList.FindIndex(z => z.ShopID == x.ShopID) == i).ToList();
            var shopConfigDict = shopConfigList.Distinct().ToDictionary(x => x.ShopID);

            //判断业态数据是否为独有业态和商户数据是否存在
            if (shopList != null)
            {
                #region 独有业态

                List<MallCommercialType> MCList = new List<MallCommercialType>();
                List<ShopVerificationModel> SList = new List<ShopVerificationModel>();
                //通过一级业态ID分组
                var query = shopList.GroupBy(p => p.CommercialTypeID);

                //循环取得分组后的业态数据
                foreach (var item in query)
                {
                    MCList.Add(new MallCommercialType() { ID = item.ToList()[0].CommercialTypeID, ParentId = 0, Name = item.ToList()[0].CommercialTypeName });
                }
                //循环生成传输实体
                foreach (var item in shopList)
                {
                    bool hasPasswordForVerify = false;

                    if (shopConfigDict.ContainsKey(item.ID))
                    {
                        hasPasswordForVerify = !string.IsNullOrWhiteSpace(shopConfigDict[item.ID].PasswordForVerify);
                    }

                    SList.Add(new ShopVerificationModel() { ID = item.ID, Name = item.Name, Logo = item.Logo, MCT = new MallCommercialType() { ID = item.CommercialTypeID, Name = item.CommercialTypeName, ParentId = 0 }, HasPasswordForVerify = hasPasswordForVerify, FunModuleList = null });
                }

                return new Tuple<List<ShopVerificationModel>, List<MallCommercialType>, bool?>(SList, MCList, mallConfig.HasPasswordForVerify);

                #endregion
            }
            else
            {
                return new Tuple<List<ShopVerificationModel>, List<MallCommercialType>, bool?>(null, null, mallConfig.HasPasswordForVerify);
            }
        }

        #endregion
    }
}
