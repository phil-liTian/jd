using Mc.CardVoucher.ContractModel.CMS;
using Mc.CardVoucher.ContractModel.DTO.MP.Rule;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository;
using Mc.CardVoucher.MP.Repository.Shared;
using Mc.Mall.Entity;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SPMall = Mc.Mall.Entity.Mall;

namespace Mc.CardVoucher.MP.Service
{
    /// <summary>
    /// CMS系统相关服务
    /// </summary>
    public class CMSService
    {
        #region 初始化

        /// <summary>
        /// 商场信息-异步仓储
        /// </summary>
        private MallRepositoryAsync mrRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepositoryAsync>();
            }
        }

        /// <summary>
        /// 商户信息-异步仓储
        /// </summary>
        private ShopRepositoryReaderAsync srRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepositoryReaderAsync>();
            }
        }

        /// <summary>
        /// 商户配置表-异步仓储
        /// </summary>
        private ShopConfigRepositoryAsync shopConfigRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<ShopConfigRepositoryAsync>();
            }
        }

        /// <summary>
        /// 商场配置表-异步仓储
        /// </summary>
        private MallConfigRepositoryReaderAsync mallConfigRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepositoryReaderAsync>();
            }
        }

        /// <summary>
        /// 商场配置表-同步仓储
        /// </summary>
        private MallConfigRepository mallConfigRep
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepository>();
            }
        }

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
        /// 集团表 - 异步仓储
        /// </summary>
        private MallGroupRepositoryAsync mallGroupRepAsync => RepositoryContainer.Resolve<MallGroupRepositoryAsync>();

        #endregion

        #region 通过商户ID集合 获取其对应的商户基础信息
        /// <summary>
        /// 通过商户ID集合 获取其对应的商户基础信息
        /// </summary>
        /// <param name="shopIDList">商户ID集合</param>
        /// <returns></returns>
        public async Task<List<Mall.Entity.Shop>> GetShopListByIDs(IEnumerable<long> shopIDList)
        {
            return await srRepAsync.GetListByIDs(shopIDList);
        }
        #endregion

        #region 通过商户I 获取其对应的商户基础信息
        /// <summary>
        /// 通过商户I 获取其对应的商户基础信息
        /// </summary>
        /// <param name="shopIDList">商户ID集合</param>
        /// <returns></returns>
        public async Task<Mall.Entity.Shop> GetShopByID(long shopID)
        {
            List<long> shopIDList = new List<long>() { shopID };
            List<Mall.Entity.Shop> shopList = await srRepAsync.GetListByIDs(shopIDList);
            return shopList.FirstOrDefault();
        }
        #endregion

        #region 获取商户验证控件相关数据

        /// <summary>
        /// 获取商户验证控件相关数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<Tuple<List<ContractModel.CMS.Shop>, List<MallCommercialType>, bool?>> GetShopVerificationData(long mallID)
        {
            if (mallID < 1)
            {
                return new Tuple<List<ContractModel.CMS.Shop>, List<MallCommercialType>, bool?>(null, null, null);
            }

            var mallConfig = await mallConfigRepAsync.GetAsync(x => x.MallID == mallID);
            mallConfig = mallConfig == null ? new Mall.Entity.MallConfig() { HasPasswordForVerify = false } : mallConfig;

            var shopList = await srRepAsync.GetList(mallID);
            var shopIds = shopList.Select(x => x.ID).Distinct().ToArray();
            var shopConfigList = await shopConfigRepAsync.GetListAsync(x => x.MallID == mallID && shopIds.Contains(x.ShopID));
            //根据ShopID去重
            shopConfigList = shopConfigList.Where((x, i) => shopConfigList.FindIndex(z => z.ShopID == x.ShopID) == i).ToList();
            var shopConfigDict = shopConfigList.Distinct().ToDictionary(x => x.ShopID);

            //判断业态数据是否为独有业态和商户数据是否存在
            if (shopList != null)
            {
                #region 独有业态

                List<MallCommercialType> MCList = new List<MallCommercialType>();
                List<ContractModel.CMS.Shop> SList = new List<ContractModel.CMS.Shop>();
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

                    SList.Add(new ContractModel.CMS.Shop() { ID = item.ID, Name = item.Name, Logo = item.Logo, TypeID = item.CommercialTypeID, MCT = new MallCommercialType() { ID = item.CommercialTypeID, Name = item.CommercialTypeName, ParentId = 0 }, HasPasswordForVerify = hasPasswordForVerify, FunModuleList = null });
                }

                return new Tuple<List<ContractModel.CMS.Shop>, List<MallCommercialType>, bool?>(SList, MCList, mallConfig.HasPasswordForVerify);

                #endregion
            }
            else
            {
                return new Tuple<List<ContractModel.CMS.Shop>, List<MallCommercialType>, bool?>(null, null, mallConfig.HasPasswordForVerify);
            }
        }

        #endregion

        #region 获取商场名称

        /// <summary>
        /// 获取商场名称
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<string> GetByMallName(long mallID)
        {
            var mall = await mrRepAsync.GetMallBaseInfo(mallID);
            return mall == null ? "" : mall.Name;
        }

        #endregion

        #region 获取商场基础信息
        /// <summary>
        /// 获取商场基础信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<Mall.Entity.Mall> GetMallByID(long mallID)
        {
            return await mrRepAsync.GetMallBaseInfo(mallID);
        }
        #endregion

        #region 通过IDList获取商户
        /// <summary>
        /// 通过ID获取商户
        /// </summary>
        /// <param name="IDList"></param>
        /// <returns></returns>
        public async Task<List<long>> GetByIDList(List<long> IDList, long mid)
        {
            return await srRepAsync.GetByIDList(IDList: IDList, mid: mid);
        }

        #endregion 

        #region 通过ID查询shop名称

        /// <summary>
        /// 通过ID查询shop名称
        /// </summary>
        /// <param name="shopID">ID</param>
        /// <returns></returns>
        public async Task<string> GetShopName(long shopID)
        {
            var shopEntity = await srRepAsync.GetAsync(x => x.ID == shopID, x => new { x.ID, x.Name });
            if (shopEntity != null)
                return shopEntity.Name;
            else
                return "";
        }

        #endregion

        #region 通过商场ID查询商场配置

        /// <summary>
        /// 通过商场ID查询商场配置
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public MallConfig GetMallConfig(long mallID)
        {
            return mallConfigRep.Get(x => x.MallID == mallID);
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
            ////是否为投放调用
            //if (isPutin)
            //{
            //    //获取券模板信息
            //    var cvrinfo = await cvrRepAsync.GetByCVRIDAndMallID(cvrID, mallID);
            //    //判断是否为商户核销
            //    if (cvrinfo.Verification == Enum.VerificationType.ShopVerification)
            //    {
            //        if (cvrinfo.JoinShopList.Count < 1) { return; }
            //        //取得商户ID集合
            //        var shopIDList = cvrinfo.JoinShopList.Select(x => x.ID).ToList();
            //        if (shopIDList.Count < 1) { return; }
            //        //更新
            //        await srRepAsync.UpdateHasPromotion(mallID, shopIDList, true);

            //        #region 批量新增商户与优惠的关系数据

            //        List<ShopPromotion> spList = new List<ShopPromotion>();
            //        ShopPromotion sp;
            //        foreach (var item in shopIDList)
            //        {
            //            sp = new ShopPromotion();
            //            sp.CVRID = cvrID;
            //            sp.MallID = mallID;
            //            sp.PromotionID = promotionID;
            //            sp.ShopID = item;
            //            sp.PICMID = picmID;
            //            spList.Add(sp);
            //        }
            //        await spRepAsync.InsertBatchAsync(spList);

            //        #endregion
            //    }
            //}
            //else
            //{
            //查询出当前商场下投放到优惠渠道的券模板数据
            var picmList = await picmRepAsync.GetListAsync(x => x.MallID == mallID & x.PutInChannelID == 3 & x.CardVoucherRuleID == cvrID, y => new { y.ID, y.CardVoucherRuleID, y.ThirdPartyID, y.State });
            if (picmList == null || picmList.Count == 0)
            {
                return;
            }

            var cvr = await cvrRepAsync.GetAsync(x => x.ID == cvrID, y => new { y.ID, y.JoinShopList });
            var shopIDList = cvr.JoinShopList.Select(x => x.ID).ToList();
            if (shopIDList.Count < 1) { return; }
            //更新
            await srRepAsync.UpdateHasPromotion(mallID, shopIDList, true);

            //取得上面查出投放信息所有的投放ID
            var picmIDList = picmList.Select(x => x.ID).ToList();
            //通过投放ID删除优惠与商户的关系数据
            await spRepAsync.DeleteManyAsync(x => picmIDList.Contains(x.PICMID));

            #region 批量新增商户与优惠的关系数据
            //获取所有正常的投放（不包括删除的）
            List<PutInCouponManage> picmNormalList = picmList.Where(x => x.State != Enum.State.Deleted).ToList();
            if (picmNormalList == null || picmNormalList.Count == 0) { return; }
            List<ShopPromotion> spList = new List<ShopPromotion>();
            ShopPromotion sp;
            foreach (var picm in picmNormalList)
            {
                foreach (var item1 in cvr.JoinShopList)
                {
                    sp = new ShopPromotion();
                    sp.CVRID = cvrID;
                    sp.MallID = mallID;
                    sp.PromotionID = Convert.ToInt64(picm.ThirdPartyID);
                    sp.ShopID = item1.ID;
                    sp.PICMID = picm.ID;
                    spList.Add(sp);
                }
            }

            await spRepAsync.InsertBatchAsync(spList);
            #endregion
            //}
        }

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
            ////是否为投放调用
            //if (isPutin)
            //{
            //    //获取券模板信息
            //    var cvrinfo = await cvrRepAsync.GetByCVRIDAndMallID(cvrID, mallID).ConfigureAwait(false);
            //    //判断是否为商户核销
            //    if (cvrinfo.Verification == Enum.VerificationType.ShopVerification)
            //    {
            //        if (cvrinfo.JoinShopList.Count < 1) { return; }
            //        //取得商户ID集合
            //        var shopIDList = cvrinfo.JoinShopList.Select(x => x.ID).ToList();
            //        if (shopIDList.Count < 1) { return; }
            //        //更新
            //        await srRepAsync.UpdateHasGroupon(mallID, shopIDList, true).ConfigureAwait(false);

            //        #region 批量新增商户与团购的关系数据

            //        List<ShopGroupon> sgList = new List<ShopGroupon>();
            //        ShopGroupon sg;
            //        foreach (var item in shopIDList)
            //        {
            //            sg = new ShopGroupon();
            //            sg.CVRID = cvrID;
            //            sg.MallID = mallID;
            //            sg.GrouponID = grouponID;
            //            sg.ShopID = item;
            //            sg.PICMID = picmID;
            //            sgList.Add(sg);
            //        }
            //        await sgRepAsync.InsertBatchAsync(sgList);

            //        #endregion
            //    }
            //}
            //else
            //{
            //查询出当前商场下投放到优惠渠道的券模板数据
            var picmList = await picmRepAsync.GetListAsync(x => x.MallID == mallID & x.PutInChannelID == 4 & x.CardVoucherRuleID == cvrID, y => new { y.ID, y.CardVoucherRuleID, y.ThirdPartyID, y.State });
            if (picmList == null || picmList.Count == 0)
            {
                return;
            }

            var cvr = await cvrRepAsync.GetAsync(x => x.ID == cvrID, y => new { y.ID, y.JoinShopList });

            var shopIDList = cvr.JoinShopList.Select(x => x.ID).ToList();
            if (shopIDList.Count < 1) { return; }
            //更新
            await srRepAsync.UpdateHasGroupon(mallID, shopIDList, true);

            //取得上面查出投放信息所有的投放ID
            var picmIDList = picmList.Select(x => x.ID).ToList();
            //通过投放ID删除团购与商户的关系数据
            await sgRepAsync.DeleteManyAsync(x => picmIDList.Contains(x.PICMID));

            #region 批量新增商户与团购的关系数据
            //获取所有正常的投放（不包括删除的）
            List<PutInCouponManage> picmNormalList = picmList.Where(x => x.State != Enum.State.Deleted).ToList();
            if (picmNormalList == null || picmNormalList.Count == 0) { return; }
            List<ShopGroupon> sgList = new List<ShopGroupon>();
            ShopGroupon sg;
            foreach (var picm in picmNormalList)
            {
                foreach (var item1 in cvr.JoinShopList)
                {
                    sg = new ShopGroupon();
                    sg.CVRID = cvrID;
                    sg.MallID = mallID;
                    sg.GrouponID = Convert.ToInt64(picm.ThirdPartyID);
                    sg.ShopID = item1.ID;
                    sg.PICMID = picm.ID;
                    sgList.Add(sg);
                }
            }

            await sgRepAsync.InsertBatchAsync(sgList);
            #endregion
            //}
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
            ////是否为投放调用
            //if (isPutin)
            //{
            //    //获取券模板信息
            //    var cvrinfo = await cvrRepAsync.GetByCVRIDAndMallID(cvrID, mallID).ConfigureAwait(false);
            //    //判断是否为商户核销
            //    if (cvrinfo.Verification == Enum.VerificationType.ShopVerification)
            //    {
            //        if (cvrinfo.JoinShopList.Count < 1) { return; }
            //        //取得商户ID集合
            //        var shopIDList = cvrinfo.JoinShopList.Select(x => x.ID).ToList();
            //        if (shopIDList.Count < 1) { return; }
            //        //更新
            //        await srRepAsync.UpdateHasActivity(mallID, shopIDList, true).ConfigureAwait(false);

            //        #region 批量新增商户与活动的关系数据

            //        List<ShopActivity> saList = new List<ShopActivity>();
            //        ShopActivity sa;
            //        foreach (var item in shopIDList)
            //        {
            //            sa = new ShopActivity();
            //            sa.CVRID = cvrID;
            //            sa.MallID = mallID;
            //            sa.ActivityID = activityID;
            //            sa.ShopID = item;
            //            sa.PICMID = picmID;
            //            saList.Add(sa);
            //        }
            //        await saRepAsync.InsertBatchAsync(saList);

            //        #endregion
            //    }
            //}
            //else
            //{
            //查询出当前商场下投放到优惠渠道的券模板数据
            var picmList = await picmRepAsync.GetListAsync(x => x.MallID == mallID & x.PutInChannelID == 2 & x.CardVoucherRuleID == cvrID, y => new { y.ID, y.CardVoucherRuleID, y.ThirdPartyID, y.State });
            if (picmList == null || picmList.Count == 0)
            {
                return;
            }

            var cvr = await cvrRepAsync.GetAsync(x => x.ID == cvrID, y => new { y.ID, y.JoinShopList });

            var shopIDList = cvr.JoinShopList.Select(x => x.ID).ToList();
            if (shopIDList.Count < 1) { return; }
            //更新
            await srRepAsync.UpdateHasActivity(mallID, shopIDList, true);

            //取得上面查出投放信息所有的投放ID
            var picmIDList = picmList.Select(x => x.ID).ToList();
            //通过投放ID删除活动与商户的关系数据
            await saRepAsync.DeleteManyAsync(x => picmIDList.Contains(x.PICMID));

            #region 批量新增商户与活动的关系数据
            //获取所有正常的投放（不包括删除的）
            List<PutInCouponManage> picmNormalList = picmList.Where(x => x.State != Enum.State.Deleted).ToList();
            if (picmNormalList == null || picmNormalList.Count == 0) { return; }
            List<ShopActivity> saList = new List<ShopActivity>();
            ShopActivity sa;
            foreach (var picm in picmNormalList)
            {
                foreach (var item1 in cvr.JoinShopList)
                {
                    sa = new ShopActivity();
                    sa.CVRID = cvrID;
                    sa.MallID = mallID;
                    sa.ActivityID = Convert.ToInt64(picm.ThirdPartyID);
                    sa.ShopID = item1.ID;
                    sa.PICMID = picm.ID;
                    saList.Add(sa);
                }
            }

            await saRepAsync.InsertBatchAsync(saList);

            #endregion
            //}
        }

        #endregion

        #region 获取商场及其对应子集团基本信息
        /// <summary>
        /// 获取商场及其对应子集团基本信息
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <returns></returns>
        public async Task<GetMallListByGroupIDModel> GetMallListVerify(long groupID)
        {
            #region 拼接结果集
            GetMallListByGroupIDModel model = new GetMallListByGroupIDModel()
            {
                data = await GetMallBaseInfoList(groupID, 0),
                data2 = new List<SubGroupBaseInfoModel>()
            };

            #region 集团（注：crm3.0中已经没有子集团概念了）
            MallGroup mallGroup = await mallGroupRepAsync.GetByID(groupID);
            model.data2.Add(new SubGroupBaseInfoModel()
            {
                ID = mallGroup.ID,
                Name = mallGroup.Name
            });
            #endregion

            #endregion

            return model;
        }
        #endregion

        #region 获取带核销口令开关的商户基本数据集合
        /// <summary>
        /// 获取带核销口令开关的商户基本数据集合
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<List<ShopHasPwdInfoModel>> GetShopVerifyAndHasPwd(long groupID, long mallID)
        {
            var mallList = await mrRepAsync.GetMallBaseInfoList(groupID, mallID);
            IEnumerable<long> mallIDs = mallList.Select(x => x.ID);

            //获取其对应的商场配置信息
            var mallConfigList = await mallConfigRepAsync.GetListAsync(x => mallIDs.Contains(x.MallID), p => new { p.ID, p.MallID, p.HasPasswordForVerify });

            //获取其下的所有商户信息
            var shopList = await srRepAsync.GetListAsync(x => mallIDs.Contains(x.MallID) && x.Status == Mall.Enum.Status.Normal, p => new { p.ID, p.MallID, p.Name, p.Logo });
            IEnumerable<long> shopIDs = shopList.Select(x => x.ID);

            //获取所有商户对应的商户配置信息
            var shopConfigList = await shopConfigRepAsync.GetListAsync(x => shopIDs.Contains(x.ShopID));
            var shopConfigLookup = shopConfigList.ToLookup(x => x.ShopID);

            #region 拼接结果集
            List<ShopHasPwdInfoModel> shopHPInfoList = new List<ShopHasPwdInfoModel>();
            foreach (var shop in shopList)
            {
                ShopHasPwdInfoModel shopHPInfo = new ShopHasPwdInfoModel()
                {
                    ID = shop.ID,
                    MallID = shop.MallID,
                    Name = shop.Name,
                    Logo = shop.Logo,
                };
                shopHPInfoList.Add(shopHPInfo);

                //看商场配置中是否开启了口令核销，如果没有开启则不用管商户配置了
                var mallConfig = mallConfigList.FirstOrDefault(x => x.MallID == shop.MallID);
                if (mallConfig == null || !mallConfig.HasPasswordForVerify) { continue; }

                //如果商场开启了口令核销，还需要看商户是否开启口令核销
                if (shopConfigLookup.Contains(shop.ID))
                {
                    var shopConfig = shopConfigLookup[shop.ID].First();
                    shopHPInfo.HasPasswordForVerify = !string.IsNullOrWhiteSpace(shopConfig.PasswordForVerify);
                }
            }
            #endregion

            return shopHPInfoList;
        }
        #endregion

        #region 获取指定商场或集团下所有商场的基本信息
        /// <summary>
        /// 获取指定商场或集团下所有商场的基本信息
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<List<MallBaseInfoModel>> GetMallBaseInfoList(long groupID, long mallID)
        {
            var mallBaseInfoList = await mrRepAsync.GetMallBaseInfoList(groupID, mallID);

            #region 拼接结果集
            List<MallBaseInfoModel> mallInfoList = new List<MallBaseInfoModel>();
            foreach (var mall in mallBaseInfoList)
            {
                MallBaseInfoModel mallModel = new MallBaseInfoModel()
                {
                    ID = mall.ID,
                    Name = mall.Name,
                    Logo = mall.Logo,
                    GroupID = mall.GroupID ?? 0,
                    SubGroupID = mall.SubGroupID ?? 0
                };
                mallInfoList.Add(mallModel);
            }
            #endregion

            return mallInfoList;
        }
        #endregion

        #region 获取指定商场对应的集团ID
        /// <summary>
        /// 获取指定商场对应的集团ID
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<long> GetGroupIDByMall(long mallID)
        {
            var mall = await mrRepAsync.GetMallBaseInfo(mallID);
            if (mall == null || mall.GroupID == null)
            {
                return 0;
            }
            return mall.GroupID.Value;
        }
        #endregion

        #region 商户名自动补全
        /// <summary>
        /// 商户名自动补全
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="name">商户名</param>
        /// <param name="pageSize">返回结果条数</param>
        /// <returns></returns>
        public async Task<List<Mall.Entity.Shop>> AutoCompleteShop(long mallID, string name, int pageSize = 10)
        {
            return await srRepAsync.AutoComplete(mallID, name, pageSize);
        }
        #endregion

        #region 根据商场ID及商户名称集合获取商户基础信息
        /// <summary>
        /// 根据商场ID及商户名称集合获取商户基础信息（正常状态）
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="nameList">商户名称集合，为空时返回该商场全量商户</param>
        /// <returns></returns>
        public async Task<List<Mall.Entity.Shop>> GetShopsByNames(long mallID, IEnumerable<string> nameList)
        {
            var allShops = await srRepAsync.GetList(mallID);
            if (allShops == null || allShops.Count == 0)
                return new List<Mall.Entity.Shop>();
            var names = nameList?.ToList();
            if (names == null || names.Count == 0)
                return allShops;
            return allShops.Where(x => names.Contains(x.Name)).ToList();
        }
        #endregion

        /// <summary>
        /// 商户 - 根据ID集合获取正常状态的ID集合（用于剔除异常状态的商户）
        /// </summary>
        /// <param name="shopIDList"></param>
        /// <returns></returns>
        public async Task<List<Mall.Entity.Shop>> GetShopBaseListByIDsNormal(IEnumerable<long> shopIDList)
        {
            return await srRepAsync.GetBaseListByIDsNormal(shopIDList);
        }
    }
}
