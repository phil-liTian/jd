using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ClientCode;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.CouponCenter.Enum;
using Mc.Mall.Enum;
using Mc.Tuan.AllClientService;
using Mc.Tuan.AllClientService.Entity;
using Mc.Tuan.Entity;
using Mc.Tuan.Entity.ViewModels;
using Mc.Tuan.Enum;
using Mc.Tuan.MP.ContracModel;
using Mc.Tuan.MP.Repository;
using Mc.Tuan.TaskLib;
using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Linq;
using System.Reflection;

namespace Mc.Tuan.MP.Business
{
    /// <summary>
    /// 团购信息业务逻辑
    /// </summary>
    public static class TuanBusiness
    {
        private static TaskCenter _taskCenter = GlobalAppContext.ServiceProvider.GetRequiredService<TaskCenter>();

        /// <summary>
        /// 团购分类
        /// </summary>
        private static CategoryRepository CategoryRep
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<CategoryRepository>(); }
        }

        /// <summary>
        /// 团购
        /// </summary>
        private static TuanRepository TuanRep
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<TuanRepository>(); }
        }

        /// <summary>
        /// 团购详情
        /// </summary>
        private static TuanDetailRepository TuanDetailRep
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<TuanDetailRepository>(); }
        }

        /// <summary>
        /// 团购券
        /// </summary>
        private static GoodsInfoRepository GoodsInfoRep
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<GoodsInfoRepository>(); }
        }

        /// <summary>
        /// 团购变更日志
        /// </summary>
        private static TuanOfferLogRepository TuanOfferLogRep
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<TuanOfferLogRepository>(); }
        }

        /// <summary>
        /// 全局设置
        /// </summary>
        private static GlobalConfigRepository GlobalConfigRep
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<GlobalConfigRepository>(); }
        }

        ///// <summary>
        ///// 图片
        ///// </summary>
        //private static PhotoRepository PhotoRep
        //{
        //    get { return GlobalAppContext.ServiceProvider.GetRequiredService<PhotoRepository>(); }
        //}

        /// <summary>
        /// 拼团
        /// </summary>
        private static GroupFoundRepository GroupRep
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<GroupFoundRepository>(); }
        }
        /// <summary>
        /// 营销活动
        /// </summary>
        private static TuanActivityRepository ActivityRep
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<TuanActivityRepository>(); }
        }
        /// <summary>
        /// 营销活动规则
        /// </summary>
        private static TuanActivityRuleRepository ActivityRuleRep
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<TuanActivityRuleRepository>(); }
        }




        private static GroupMsgTaskRepository MsgRepo => GlobalAppContext.ServiceProvider.GetRequiredService<GroupMsgTaskRepository>();


        #region 团购分类
        /// <summary>
        /// 团购分类列表分页
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyword"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<Tuple<List<Category>, long>> GetList(long mallID, string keyword, int pageIndex, int pageSize)
        {
            var list = await CategoryRep.GetList(mallID, keyword, pageIndex, pageSize);
            foreach (var ca in list.Item1)
            {
                var tuanList = await TuanRep.GetList(mallID, ca.ID);
                ca.TuanCount = tuanList.Count;
            }
            return list;
        }

        /// <summary>
        /// 团购分类列表不分页
        /// </summary>
        /// <returns></returns>
        public static async Task<List<Category>> GetList(long mallID, long? parentId = null)
        {
            var list = await CategoryRep.GetList(mallID);
            return list;
        }

        /// <summary>
        /// 根据id查询团购分类
        /// </summary>
        /// <returns></returns>
        public static async Task<Category> GetCategoryByID(long id)
        {
            Category category = await CategoryRep.GetAsync(id);

            return category;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        public static async Task InsertCategory(Category category)
        {
            var isExists = await CategoryRep.IsExists(category.ID, category.MallId, category.Name);
            if (isExists)
            {
                throw new Exception("分类名称已经存在");
            }
            await CategoryRep.InsertAsync(category);
        }

        public static async Task<long> AddCategory(Category category)
        {
            var isExists = await CategoryRep.IsExists(category.ID, category.MallId, category.Name);
            if (isExists)
            {
                throw new Exception("分类名称已经存在");
            }
            await CategoryRep.InsertAsync(category);
            return category.ID;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <returns></returns>
        public static async Task<bool> UpdateCategory(Category category)
        {
            var isExists = await CategoryRep.IsExists(category.ID, category.MallId, category.Name);
            if (isExists)
            {
                throw new Exception("分类名称已经存在");
            }
            return await CategoryRep.UpdateOneAsync(c => c.ID == category.ID, category) != null;
        }

        /// <summary>
        /// 修改是否列表内显示
        /// </summary>
        /// <returns></returns>
        public static async Task<bool> UpdateInList(long id, int inList)
        {
            //throw new Exception("修改是否列表内显示逻辑错误");
            return await CategoryRep.UpdateInList(id, inList == 1);
        }

        /// <summary>
        /// 修改团购分类状态
        /// </summary>
        /// <param name="id">分类ID</param>
        /// <returns></returns>
        public static async Task<bool> ChangeCategoryStatus(long id, Status status, long uid, string userName)
        {
            var res = false;
            if (res = await CategoryRep.ChangeStatus(id, status))
            {
                if (status == Status.Deleted)
                {
                    var tuanList = await TuanRep.GetList(id);
                    if (tuanList != null && tuanList.Count > 0)
                    {
                        foreach (var tuan in tuanList)
                        {
                            var tuanDetail = await TuanDetailRep.GetAsync(tuan.ID);
                            TuanOfferLog tuanLog = new TuanOfferLog(tuan, tuanDetail);
                            tuan.ShelfStatus = ShelfStatusType.ShelfOff;
                            await TuanRep.ChangeShelfStatus(tuan.ID, ShelfStatusType.ShelfOff, uid, userName);
                            await TuanRep.UpdateTuanVersion(tuan.ID);
                            Dictionary<long, string> dic = new Dictionary<long, string>();
                            dic.Add(id, "ChangeCategoryStatus_Deleted");
                            await InsertTuanOfferLog(tuanLog, tuan, tuanDetail, dic);
                        }
                    }
                }
            }
            return res;
        }

        /// <summary>
        /// 验证分类下是否有已上架的团购
        /// </summary>
        /// <param name="id">分类ID</param>
        /// <returns></returns>
        public static async Task<bool> ValidateTuanOffers(long id, Status status)
        {
            if (status == Status.Deleted)
            {
                var tuanList = await TuanRep.GetList(id);
                if (tuanList != null && tuanList.Count > 0)
                    return false;
            }
            return true;
        }

        ///// <summary>
        ///// 查询团购分类
        ///// </summary>
        ///// <param name="entity"></param>
        ///// <param name="skip"></param>
        ///// <param name="limit"></param>
        ///// <returns></returns>
        //public async Task<Tuple<List<Category>, long>> GetList(Category entity, int skip = 0, int limit = 10)
        //{
        //    long count = await GetSelectWhere(entity: entity);

        //    var list = await base.GetListAsync(filter: filter, skip: skip, limit: limit);

        //    return new Tuple<List<Category>, long>(list, count);
        //}

        ///// <summary>
        ///// 判断团购分类名称是否已经存在
        ///// </summary>
        ///// <param name="id"></param>
        ///// <param name="name"></param>
        ///// <returns></returns>
        //public async Task<bool> IsExists(long? id, string name)
        //{
        //    var filter = Filter.Eq(nameof(Category.Name), name) & Filter.Eq(nameof(Category.IsDeleted), false);
        //    if (id.HasValue)
        //    {
        //        filter = filter & Filter.Where(x => x.ID != id);
        //    }
        //    return (await base.GetAsync(filter: filter)) != null;
        //}

        #endregion

        #region 团购
        /// <summary>
        /// 团购分类列表分页
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyword"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<Tuple<List<TuanOffer>, long, List<Category>>> GetList(long mallID, string beginTime, string endTime, string showBeginTime, string showEndTime, string keyword, string id, string category, string type, string enableShareProfit, int pageIndex, int pageSize)
        {
            var tuple = await TuanRep.GetList(mallID, beginTime, endTime, showBeginTime, showEndTime, keyword, id, category, type, enableShareProfit, pageIndex, pageSize);
            List<Category> categoryList = await CategoryRep.GetList(mallID);
            Tuple<List<TuanOffer>, long, List<Category>> res = new Tuple<List<TuanOffer>, long, List<Category>>(tuple.Item1, tuple.Item2, categoryList);
            return res;
        }

        /// <summary>
        /// 查询团购列表Id
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanIds"></param>
        /// <returns></returns>
        public static async Task<List<TuanOffer>> GetTuanListByIds(long mallId, List<long> tuanIds)
        {
            return await TuanRep.GetTuanListByIds(mallId, tuanIds);
        }

        /// <summary>
        /// 查询团购
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="categoryIds"></param>
        /// <returns></returns>
        public static async Task<List<Category>> GetCategoryByIds(long mallId, List<long> categoryIds)
        {
            return await CategoryRep.GetByIds(categoryIds);
        }


        /// <summary>
        /// 根据团购id查询团购信息，券信息
        /// </summary>
        /// <returns></returns>
        public static async Task<Tuple<TuanOffer, TuanDetail, List<GoodsInfo>>> GetTuanByID(long mallID, long id)
        {
            TuanOffer tuan = await TuanRep.GetAsync(id);
            TuanDetail td = await TuanDetailRep.GetAsync(x => x.ID == id);
            List<GoodsInfo> giList = await GoodsInfoRep.GetListAsync(x => x.TuanId == id);

            //2.0升级
            var couponRuleList = new List<GetCouponRuleList_In>();
            //券Id集合
            var cardIds = new List<long>();
            giList.ForEach(gi =>
            {
                couponRuleList.Add(new GetCouponRuleList_In()
                {
                    CVRID = gi.CVRID,
                    PutInID = gi.CouponPutId,
                });

                cardIds.Add(gi.CVRID);
            });
            var param = new GetCouponRuleListParam()
            {
                GetCouponRuleInList = couponRuleList
            };
            var resDatas = await CouponService.GetCouponRuleList(param);

            //券详情
            var resCouponDataInfo = new List<Coupon.API.ContractModel.DTO.V1.QueryCVR.CVRByMallIDAndIDs>();
            if (mallID > 0 && cardIds.Count > 0)
            {
                resCouponDataInfo = await CouponService.GetBatchCVRByMallIDAndID(mallID, cardIds);
            }


            //List<CouponRuleInfoModel> couponRuleList = new List<CouponRuleInfoModel>();
            //giList.ForEach(gi =>
            //{
            //    couponRuleList.Add(new CouponRuleInfoModel()
            //    {
            //        ID = gi.CVRID,
            //        PutInID = gi.CouponPutId,
            //    });
            //});

            //var couponRes = await CouponService.GetCouponRuleList(couponRuleList);//await Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetCouponRuleList(couponRuleList);
            if (resDatas != null)
            {
                foreach (var gi in giList)
                {
                    //获取券信息
                    var coup = resDatas.Find(x => x.ID == gi.CVRID);
                    var coupDetail = resCouponDataInfo.Find(o => o.RuleNo == coup.RuleNo);
                    if (gi.Extended == null)
                        gi.Extended = new DynamicDictionary();
                    if (coup == null)
                        continue;
                    gi.Extended.CouponType = DataDict.CardVoucherTypeDict[coup.Type];
                    gi.Extended.CouponRuleNo = coup.RuleNo;
                    gi.Extended.CouponName = coup.Name;
                    gi.Extended.Verification = coup.Verification == VerificationType.ShopVerification ? "商家" : "商场";
                    gi.Extended.IsPwdForVerify = coup.IsPwdForVerify ? "是" : "否";
                    gi.Extended.ProvideShopList = string.Join("，", coup.JoinShopList.Select(a => a.Name));
                    gi.Extended.IsThirdVCode = coup.IsThirdVCode ? "是" : "否";
                    gi.Extended.StoreOverGount = coup.PutInStoreOverGount;
                    gi.Extended.StoreGount = coup.PutInStoreCount;

                    //券有效期
                    gi.Extended.YXQ = coupDetail?.ExpDate;
                    gi.Extended.FixedDateEnd = coupDetail?.FixedDateEnd;
                    gi.Extended.IsFixedDate = coupDetail?.IndateType == IndateType.Fixed ? true : false;


                    var couponAmount= Math.Round(gi.CouponAmount * Convert.ToDecimal("0.01"), 2);
                    gi.Extended.CouponAmount = tuan.EnableShareProfit.HasValue && tuan.EnableShareProfit==true ? couponAmount.ToString():"---";
                    gi.Extended.MallCommissionRate = tuan.EnableShareProfit.HasValue && tuan.EnableShareProfit == true ? gi.MallCommissionRate.ToString() : "---";

                    gi.Extended.MallCommission= "---";

                    double mallCommissionCent = 0;

                    if (gi.MallCommissionRate > 0)
                    {
                        //计算抽佣金额，以分为单位
                        mallCommissionCent = Math.Floor((gi.CouponAmount * gi.MallCommissionRate) / 100);
                        gi.Extended.MallCommission = tuan.EnableShareProfit.HasValue && tuan.EnableShareProfit == true ? Math.Round(Convert.ToDecimal(mallCommissionCent) * Convert.ToDecimal("0.01"), 2).ToString() : "---";
                    }
                    gi.Extended.ShopShareAmount= tuan.EnableShareProfit.HasValue && tuan.EnableShareProfit == true ? Math.Round(Convert.ToDecimal(gi.CouponAmount - mallCommissionCent) * Convert.ToDecimal("0.01"), 2).ToString():"---";
                }
            }

            //foreach (var gi in giList)
            //{
            //    //获取券信息
            //    Mc.CardVoucher.ContractModel.CouponCVRSearchParam coupon = new CouponCVRSearchParam() { CVRID = gi.CVRID, MallID = tuan.MallId };
            //    var couponRes = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetCVRByMallIDAndID(coupon);
            //    if (couponRes.Code == Code.Success)
            //    {
            //        var couponModel = couponRes.Data;
            //        //if (gi.Extended == null)
            //        //    gi.Extended = new Dictionary<string, string>();
            //        //gi.Extended.Add("CouponType", DataDict.CardVoucherTypeDict[couponModel.Type]);
            //        //gi.Extended.Add("CouponRuleNo", couponModel.RuleNo);
            //        //gi.Extended.Add("CouponName", couponModel.Name);
            //        //gi.Extended.Add("Verification", couponModel.Verification == VerificationType.ShopVerification ? "商家" : "商场");
            //        //gi.Extended.Add("IsPwdForVerify", couponModel.IsPwdForVerify ? "是" : "否");
            //        //gi.Extended.Add("ProvideShopList", string.Join("，", couponModel.shoplistdic.Values));
            //        if (gi.Extended == null)
            //            gi.Extended = new DynamicDictionary();
            //        gi.Extended.CouponType = DataDict.CardVoucherTypeDict[couponModel.Type];
            //        gi.Extended.CouponRuleNo = couponModel.RuleNo;
            //        gi.Extended.CouponName = couponModel.Name;
            //        gi.Extended.Verification = couponModel.Verification == VerificationType.ShopVerification ? "商家" : "商场";
            //        gi.Extended.IsPwdForVerify = couponModel.IsPwdForVerify ? "是" : "否";
            //        gi.Extended.ProvideShopList = string.Join("，", couponModel.shoplistdic.Values);
            //        gi.Extended.IsThirdVCode = couponModel.IsThirdVCode ? "是" : "否";
            //        gi.Extended.StoreOverGount = couponModel.StoreOverGount;
            //    }
            //}
            Tuple<TuanOffer, TuanDetail, List<GoodsInfo>> res = new Tuple<TuanOffer, TuanDetail, List<GoodsInfo>>(tuan, td, giList);
            return res;
        }

        /// <summary>
        /// 新增团购
        /// </summary>
        /// <param name="tuan"></param>
        /// <param name="td"></param>
        /// <param name="goodsInfoList"></param>
        /// <returns></returns>
        public static async Task<Dictionary<long, string>> InsertTuan(TuanOffer tuan, TuanDetail td, List<GoodsInfo> goodsInfoList)
        {
            Dictionary<long, string> dic = new Dictionary<long, string>();
            var category = await CategoryRep.GetAsync(tuan.CategoryId);
            if (category == null || category.Status != Status.Normal)
            {
                throw new Exception("该团购分类不存在");
            }
            //验证库存
            await ValidCoupons(tuan.Stock, goodsInfoList, dic);
            tuan.Version = 1;
            var tuanofferEn = await ExecuteTuan(tuan, goodsInfoList);
            if (tuanofferEn != null)
            {
                tuan.CouponRuleIdList = tuanofferEn.CouponRuleIdList;
                tuan.ScopeType = tuanofferEn.ScopeType;
                tuan.TuanCoupons = tuanofferEn.TuanCoupons;
                tuan.ShopIDList = tuanofferEn.ShopIDList;
            }

            await TuanRep.InsertAsync(tuan);
            if (tuan.ID > 0)
            {
                await InsertTuanDetail(tuan, td);
                await InsertGoodsInfo(tuan, goodsInfoList);
                await CategoryRep.UpdateTuanCount(tuan.CategoryId, 1);
                await PutInCoupon(tuan, goodsInfoList, dic);

                

                //全局配置
                await InsertGlobalConfig(tuan);
                //await ResetPutInCoupon(tuan, goodsInfoList, dic);
                if (dic.Where(x => x.Value != "").ToDictionary(k => k.Key, v => v.Value).Count > 0)
                {
                    await TuanRep.ChangeStatus(tuan.ID, Status.Freezed);
                }
                else
                {
                    await TuanRep.ChangeStatus(tuan.ID, Status.Normal);
                }

                TuanOfferLog tuanLog = new TuanOfferLog(tuan, td);
                await InsertTuanOfferLog(tuanLog, tuan, td, dic);
                //var failResAdd = dic.Where(x => x.Value != "").ToDictionary(k => k.Key, v => v.Value);
                //if (failResAdd.Count > 0)
                //{
                //    tuan.Status = Enum.TuanStatus.Frozen;
                //    await TuanRep.UpdateOneAsync(x => x.ID == tuan.ID, tuan);
                //}
            }
            return dic;
        }

        /// <summary>
        /// 更新团购
        /// </summary>
        /// <param name="tuan"></param>
        /// <param name="td"></param>
        /// <param name="goodsInfoList"></param>
        /// <returns></returns>
        public static async Task<Dictionary<long, string>> UpdateTuan(TuanOffer tuan, TuanDetail td/*, List<GoodsInfo> goodsInfoList*/)
        {
            Dictionary<long, string> dic = new Dictionary<long, string>();
            var category = await CategoryRep.GetAsync(tuan.CategoryId);
            if (category == null || category.Status != Status.Normal)
            {
                throw new Exception("该团购分类不存在");
            }
            TuanOffer u_tuan = await TuanRep.GetAsync(tuan.ID);
            if (u_tuan == null || u_tuan.Status == Status.Deleted)
            {
                throw new Exception("该团购不存在或已被删除");
            }
            else if (u_tuan.ShelfStatus == ShelfStatusType.ShelfOn)
            {
                throw new Exception("该团购已上架，编辑失败");
            }
            if (tuan.MallId != u_tuan.MallId)
            {
                throw new Exception(string.Format("该团购属于商场[{0}]，保存失败", u_tuan.MallId));
            }
            TuanDetail u_td = await TuanDetailRep.GetAsync(x => x.ID == tuan.ID);
            if (u_td == null)
            {
                throw new Exception("该团购详情不存在");
            }
            if (u_tuan.Version != tuan.Extended.InitVersion)
            {
                throw new Exception("该团购信息已变更，请刷新页面");
            }
            TuanOfferLog tuanLog = new TuanOfferLog(u_tuan, u_td);
            //var tuanClone = u_tuan.Clone() as TuanOffer;
            var upStock = tuan.Stock - u_tuan.Stock;
            //var upStock = tuan.Stock - tuan.Extended.InitStock;
            if (upStock != 0)
            {
                u_tuan.Stock = tuan.Stock;

                List<GoodsInfo> goodsInfoList = await GoodsInfoRep.GetListAsync(x => x.TuanId == u_tuan.ID);
                var isPutInGoodsList = goodsInfoList.Where(x => x.CouponPutId != 0).ToList();
                var noPutInGoodsList = goodsInfoList.Where(x => x.CouponPutId == 0).ToList();
                //验证库存
                await ValidCoupons(upStock, isPutInGoodsList, dic);
                //需要投放团购券
                if (noPutInGoodsList.Count() > 0)
                {
                    await PutInCoupon(u_tuan, noPutInGoodsList, dic);
                }
                //需要更新投放库存
                if (isPutInGoodsList.Count() > 0 && dic.Where(x => x.Value != "").ToDictionary(k => k.Key, v => v.Value).Count == 0)
                {
                    await PutInStockUpdate(u_tuan, isPutInGoodsList, dic, upStock);
                }
                //if (dic.Where(x => x.Value != "").ToDictionary(k => k.Key, v => v.Value).Count > 0)
                //{
                //    var succGoodIds = dic.Where(x => x.Value == "").Select(x => x.Key).ToList();
                //    var succGoodsInfoList = goodsInfoList.Where(x => succGoodIds.Exists(y => x.ID == y)).ToList();
                //    await PutInStockUpdate(u_tuan, succGoodsInfoList, dic, -upStock);
                //}
                //await ResetPutInCoupon(u_tuan, goodsInfoList, dic);
                if (dic.Where(x => x.Value != "").ToDictionary(k => k.Key, v => v.Value).Count > 0)
                {
                    //u_tuan.Status = Status.Freezed;
                    //await TuanRep.ChangeStatus(u_tuan.ID, Status.Freezed);
                    //goodsInfoList.ForEach(x => x.CouponPutId = 0);
                    return dic;
                }
                else
                {
                    //u_tuan.Status = Status.Normal;
                    //await TuanRep.ChangeStatus(u_tuan.ID, Status.Normal);
                    await TuanRep.UpdateTuanStock(u_tuan.ID, upStock);
                }
            }

            u_tuan.Name = tuan.Name;
            u_tuan.CategoryId = tuan.CategoryId;
            //u_tuan.Stock = tuan.Stock; //单独更新
            /*不可编辑
            //u_tuan.Type = tuan.Type;
            //u_tuan.BuyLimit = tuan.BuyLimit;
            //u_tuan.CanRefund = tuan.CanRefund;
            //u_tuan.Price = tuan.Price;
            u_tuan.NeedMallCard = tuan.NeedMallCard;
            u_tuan.MallCardTypes = tuan.MallCardTypes;
            **/
            u_tuan.BuyLimit = tuan.BuyLimit;
            u_tuan.MarketPrice = tuan.MarketPrice;
            u_tuan.BeginTime = tuan.BeginTime;
            u_tuan.EndTime = tuan.EndTime;
            u_tuan.BigImage = tuan.BigImage;
            u_tuan.SmallImage = tuan.SmallImage;
            u_tuan.ShowBeginTime = tuan.ShowBeginTime;
            u_tuan.ShowEndTime = tuan.ShowEndTime;
            u_tuan.PreSaled = tuan.PreSaled;
            u_tuan.Weight = tuan.Weight;
            u_tuan.Remarks = tuan.Remarks;
            u_tuan.UpdateID = tuan.UpdateID;
            u_tuan.Updator = tuan.Updator;
            u_tuan.UpdateTime = DateTime.Now;
            u_tuan.BuyerMessageRequired = tuan.BuyerMessageRequired;
            u_tuan.BuyerMessageTip = tuan.BuyerMessageTip;
            u_tuan.BuyerMessageTitle = tuan.BuyerMessageTitle;
            u_tuan.AllowPaPayOnly = tuan.AllowPaPayOnly;
            u_tuan.BuyMinLimit = tuan.BuyMinLimit;
            u_tuan.IsNotShow = tuan.IsNotShow;
            u_tuan.IsHidePresetBuy = tuan.IsHidePresetBuy;
            u_tuan.Version++;
            //追加限购参数
            u_tuan.BuyLimitParams = tuan.BuyLimitParams;
            u_tuan.AllowShare = tuan.AllowShare;
            /*if(u_tuan.IsUseScope.HasValue && u_tuan.IsUseScope.Value && u_tuan.IsOpenScope.HasValue && u_tuan.IsOpenScope.Value)
            {
                var tuanofferEn = await ExecuteTuan(u_tuan);
                if(tuanofferEn != null && tuanofferEn.ID > 0)
                {
                    u_tuan.CouponRuleIdList = tuanofferEn.CouponRuleIdList;
                    u_tuan.ScopeType = tuanofferEn.ScopeType;
                    u_tuan.TuanCoupons = tuanofferEn.TuanCoupons;
                    u_tuan.ShopIDList = tuanofferEn.ShopIDList;
                }
            }*/
          /*  u_tuan.IsOpenScope = tuan.IsOpenScope;
            u_tuan.ScopeType = tuan.ScopeType;
            u_tuan.ShopIDList = tuan.ShopIDList;*/
            //u_tuan.BigPhotoID = tuan.BigPhotoID;
            //u_tuan.SmallPhotoID = tuan.SmallPhotoID;
            await TuanRep.UpdateOneAsync(x => x.ID == u_tuan.ID, u_tuan);

            u_td.Detail = td.Detail;
            u_td.Readme = td.Readme;
            u_td.SharePicture = td.SharePicture;
            u_td.ShareTitle = td.ShareTitle;
            u_td.ShareContent = td.ShareContent;
            //h5分享
            u_td.HShareContent = td.HShareContent;
            u_td.HSharePicture = td.HSharePicture;
            u_td.HShareTitle = td.HShareTitle;

            //u_td.SharePhotoID = td.SharePhotoID;
            await TuanDetailRep.UpdateOneAsync(x => x.ID == u_td.ID, u_td);


            //foreach (var gi in goodsInfoList)
            //{
            //    await GoodsInfoRep.UpdateOneAsync(x => x.ID == gi.ID, gi);
            //}

            await InsertTuanOfferLog(tuanLog, u_tuan, u_td, dic);
            return dic;
        }

        #region 查询团购券数据
        public static async Task<TuanOffer> ExecuteTuan(TuanOffer tuanOffer, List<GoodsInfo> goodsInfoList)
        {
            try
            {                
                if (goodsInfoList != null && goodsInfoList.Count > 0)
                {
                    var ruleIdList = goodsInfoList.Select(o => o.CVRID).ToList();
                    var couponIdGroup = GetCouponRuleIDListGroup(couponIdList: ruleIdList, maxLength: 20);
                    var couponTuple = await ExecuteTuanCouponRule(mallID: tuanOffer.MallId, couponRulesGroup: couponIdGroup);
                    if (couponTuple.Item1.Count < 1)
                    {
                        return tuanOffer;
                    }
                    tuanOffer.CouponRuleIdList = ruleIdList;
                    tuanOffer.ScopeType = couponTuple.Item2.Count > 0 ? 2 : 1;
                    tuanOffer.TuanCoupons = couponTuple.Item1;
                    tuanOffer.ShopIDList = GetDistinctShopIDList(couponTuple.Item2);
                }
            }
            catch
            {

            }
            return tuanOffer;
        }
        private static async Task<Tuple<List<TuanCoupon>, List<long>>> ExecuteTuanCouponRule(long mallID, List<List<long>> couponRulesGroup)
        {
            var tuanCouponList = new List<TuanCoupon>();
            var shopList = new List<long>();
            try
            {
                if (couponRulesGroup == null || couponRulesGroup.Count < 1)
                {
                    return new Tuple<List<TuanCoupon>, List<long>>(tuanCouponList, shopList);
                }
                foreach (var couponIds in couponRulesGroup)
                {
                    var couponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetJoinShopByRulesAsync(new Coupon.API.ContractModel.DTO.V1.Rule.GetJoinShopByRulesRequest()
                    {
                        MallID = mallID,
                        RuleIDList = couponIds
                    });
                    if (couponResult != null && couponResult.Code == Coupon.API.ClientCode.APIClientCode.Success && couponResult.Data != null && couponResult.Data.Count > 0)
                    {
                        foreach (var item in couponResult.Data)
                        {
                            tuanCouponList.Add(new TuanCoupon()
                            {
                                IsMallCoupon = item.Verification == CouponCenter.Enum.VerificationType.ShopVerification ? false : true,
                                CouponRuleID = item.RuleID,
                                ShopIDList = item.Verification == CouponCenter.Enum.VerificationType.ShopVerification ? item.JoinShopList.Select(o => o.ID).ToList() : new List<long>()
                            });
                            if (item.Verification == CouponCenter.Enum.VerificationType.ShopVerification)
                            {
                                shopList.AddRange(item.JoinShopList.Select(o => o.ID).ToList());
                            }
                        }
                    }
                }
            }
            catch
            {

            }
            return new Tuple<List<TuanCoupon>, List<long>>(tuanCouponList, shopList);
        }
        #region 去重
        /// <summary>
        /// 去重
        /// </summary>
        /// <param name="shops"></param>
        /// <returns></returns>
        private static List<long> GetDistinctShopIDList(List<long> shops)
        {
            HashSet<long> uniqueNumbers = new HashSet<long>(shops);
            // 将去重后的结果转回List
            List<long> distinctNumbers = new List<long>(uniqueNumbers);

            return distinctNumbers;
        }
        #endregion
        #endregion

        #region 由于券规则查询一次最多20条记录，所以需要分组计算
        private static List<List<long>> GetCouponRuleIDListGroup(List<long> couponIdList, int maxLength)
        {
            List<List<long>> list = new List<List<long>>();
            if (couponIdList.Count > maxLength)
            {
                var promotionCouponIDList = new List<long>();
                foreach (var couponId in couponIdList)
                {
                    if (promotionCouponIDList.Count == maxLength)
                    {
                        list.Add(promotionCouponIDList);
                        promotionCouponIDList = new List<long>();
                    }
                    promotionCouponIDList.Add(couponId);
                }
                if (promotionCouponIDList.Count > 0)
                {
                    list.Add(promotionCouponIDList);
                }
            }
            else
            {
                list.Add(couponIdList);
            }
            return list;
        }
        #endregion

        /// <summary>
        /// 更改团购状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public static async Task<bool> ChangeStatus(long id, Status status, long uid, string uname)
        {
            TuanOffer u_tuan = await TuanRep.GetAsync(id);
            if (u_tuan == null || u_tuan.Status == Status.Deleted)
            {
                throw new Exception("该团购不存在或已被删除");
            }
            TuanDetail u_td = await TuanDetailRep.GetTuanDetail(id);
            if (u_td == null)
            {
                throw new Exception("该团购不存在或已被删除");
            }

            if (status == Status.Normal)
            {
                List<GoodsInfo> goodsInfoList = await GoodsInfoRep.GetListAsync(x => x.TuanId == u_tuan.ID);
                var notPutInList = goodsInfoList.Where(x => x.CouponPutId == 0).ToList();
                if (notPutInList.Count > 0)
                {
                    throw new Exception("团购券未投放成功，启用失败，请编辑团购");
                }
            }
            TuanOfferLog tuanLog = new TuanOfferLog(u_tuan, u_td);
            u_tuan.Status = status;
            var res = await TuanRep.ChangeStatus(id, status, uid, uname);
            if (res)
            {
                u_tuan.Version++;
                u_tuan.UpdateID = uid;
                u_tuan.Updator = uname;
                await TuanRep.UpdateTuanVersion(id);
                await InsertTuanOfferLog(tuanLog, u_tuan, u_td, null);

                if (status == Status.Deleted)
                {
                    //插入返还券库存任务
                    await TuanBusiness.AddReturnCouponStockTask(id, u_tuan.MallId);
                }

            }
            //如果不是启用操作，则禁用预约提醒消息任务 2017-08-10
            if (status != Status.Normal)
                await MsgRepo.UnabledByTuanId(new List<long> { id });
            return res;
        }

        /// <summary>
        /// 更改团购上架状态
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public static async Task<List<string>> ChangeShelfStatus(List<long> ids, ShelfStatusType status, long uid, string uname,List<long> mallIdList = null)
        {
            List<string> errList = new List<string>();
            if (ids != null && ids.Count > 0)
            {
                var tuanList = await TuanRep.GetByIdList(ids);
                if(tuanList != null && tuanList.Count > 0)
                {
                    var _mallIdList = tuanList.Select(o => o.MallId).Distinct().ToList();
                    if(_mallIdList.Count != 1)
                    {
                        errList.Add($"团购属于多个商场,不能直接{(status == ShelfStatusType.ShelfOn ? "上架" : "下架")}");
                        return errList;
                    }
                    if(mallIdList != null && mallIdList.Count > 0)
                    {
                        if (!mallIdList.Contains(_mallIdList[0]))
                        {
                            errList.Add($"非商场用户,不能{(status == ShelfStatusType.ShelfOn ? "上架" : "下架")}团购操作");
                            return errList;
                        }
                    }
                }
                foreach (var id in ids)
                {
                    TuanOffer u_tuan = await TuanRep.GetAsync(id);
                    if (u_tuan == null || u_tuan.Status == Status.Deleted)
                    {
                        errList.Add(string.Format("团购ID[{0}]不存在或已被删除,{1}失败", id, status == ShelfStatusType.ShelfOn ? "上架" : "下架"));
                        continue;
                        //throw new Exception(string.Format("团购ID[{0}]不存在或已被删除,{1}失败", id, status == ShelfStatusType.ShelfOn ? "上架" : "下架"));
                    }
                    TuanDetail u_td = await TuanDetailRep.GetTuanDetail(id);
                    if (u_td == null)
                    {
                        errList.Add(string.Format("团购ID[{0}]不存在或已被删除,{1}失败", id, status == ShelfStatusType.ShelfOn ? "上架" : "下架"));
                        continue;
                    }
                    if (status == ShelfStatusType.ShelfOn && u_tuan.Status != Status.Normal)
                    {
                        if (u_tuan.Status != Status.Normal)
                        {
                            errList.Add(string.Format("团购ID[{0}]上架失败，请先启用该团购", id));
                            continue;
                            //throw new Exception("上架失败，请先启用该团购");
                        }
                        Category category = await CategoryRep.GetAsync(u_tuan.CategoryId);
                        if (category == null || category.Status != Status.Normal)
                        {
                            errList.Add($"团购ID[{id}]上架失败，分类ID[{category.ID}]不存在");
                            continue;
                        }
                    }

                    if (u_tuan.ShelfStatus != status)
                    {
                        TuanOfferLog tuanLog = new TuanOfferLog(u_tuan, u_td);
                        u_tuan.ShelfStatus = status;
                        var res = await TuanRep.ChangeShelfStatus(id, status, uid, uname);
                        if (res)
                        {
                            u_tuan.Version++;
                            u_tuan.UpdateID = uid;
                            u_tuan.Updator = uname;
                            await TuanRep.UpdateTuanVersion(id);
                            await InsertTuanOfferLog(tuanLog, u_tuan, u_td, null);
                        }
                    }
                }
                //如果不是上架操作，则禁用预约提醒消息任务 2017-08-10
                if (status != ShelfStatusType.ShelfOn)
                    await MsgRepo.UnabledByTuanId(ids);
            }
            return errList;
        }

        /// <summary>
        /// 更改团购库存
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public static async Task<Dictionary<long, string>> UpdateTuanStock(long id, int stock, int initVersion, long uid, string uname)
        {
            Dictionary<long, string> dic = new Dictionary<long, string>();
            if (stock == 0)
            {
                return dic;
            }

            TuanOffer u_tuan = await TuanRep.GetAsync(id);
            if (u_tuan == null || u_tuan.Status == Status.Deleted)
            {
                throw new Exception("该团购不存在或已被删除");
            }
            else if (u_tuan.ShelfStatus == ShelfStatusType.ShelfOn)
            {
                throw new Exception("该团购已上架，不能编辑库存");
            }
            TuanDetail u_td = await TuanDetailRep.GetTuanDetail(id);
            if (u_td == null)
            {
                throw new Exception("该团购不存在或已被删除");
            }
            Category category = await CategoryRep.GetAsync(u_tuan.CategoryId);
            if (category == null || category.Status != Status.Normal)
            {
                throw new Exception("该团购分类不存在");
            }
            if (u_tuan.Version != initVersion)
            {
                throw new Exception("该团购信息已变更，请刷新页面");
            }

            //int upStock = stock - u_tuan.Stock;
            //if (upStock == 0)
            //{
            //    return dic;
            //}
            TuanOfferLog tuanLog = new TuanOfferLog(u_tuan, u_td);
            u_tuan.Stock = u_tuan.Stock + stock;

            //await TuanRep.UpdateTuanStock(id, upStock);

            List<GoodsInfo> goodsInfoList = await GoodsInfoRep.GetListAsync(x => x.TuanId == u_tuan.ID);
            var isPutInGoodsList = goodsInfoList.Where(x => x.CouponPutId != 0).ToList();
            var noPutInGoodsList = goodsInfoList.Where(x => x.CouponPutId == 0).ToList();
            //验证库存
            await ValidCoupons(stock, isPutInGoodsList, dic);

            //需要投放团购券
            if (noPutInGoodsList.Count() > 0)
            {
                await PutInCoupon(u_tuan, noPutInGoodsList, dic);
            }
            //需要更新投放库存
            if (isPutInGoodsList.Count() > 0 && dic.Where(x => x.Value != "").ToDictionary(k => k.Key, v => v.Value).Count == 0)
            {
                await PutInStockUpdate(u_tuan, isPutInGoodsList, dic, stock);
            }

            if (dic.Where(x => x.Value != "").ToDictionary(k => k.Key, v => v.Value).Count > 0)
            {
                //u_tuan.Status = Status.Freezed;
                //u_tuan.UpdateID = uid;
                //u_tuan.Updator = uname;
                //await TuanRep.ChangeStatus(u_tuan.ID, Status.Freezed);
                //goodsInfoList.ForEach(x => x.CouponPutId = 0);
                return dic;
            }
            var res = await TuanRep.UpdateTuanStock(id, stock);
            if (res)
            {
                u_tuan.Version++;
                u_tuan.UpdateID = uid;
                u_tuan.Updator = uname;
                await TuanRep.UpdateTuanVersion(id);
                await InsertTuanOfferLog(tuanLog, u_tuan, u_td, dic);
            }
            return dic;
        }

        /// <summary>
        /// 新增团购变更记录
        /// </summary>
        /// <param name="tuan">原团购</param>
        /// <param name="cTuan">现团购</param>
        /// <returns></returns>
        private static async Task<TuanOfferLog> InsertTuanOfferLog(TuanOfferLog tuanLog, TuanOffer tuan, TuanDetail tuanDetail, Dictionary<long, string> dic)
        {
            //TuanOfferLog tuanLog = new TuanOfferLog();
            //tuanLog.MallId = tuan.MallId;
            //tuanLog.TuanID = tuan.ID;
            //tuanLog.OriginalStock = tuan.Stock;

            //tuanLog.OriginalPrice = tuan.Price;

            //tuanLog.OriginalStatus = tuan.Status;

            //tuanLog.OriginalShelfStatus = tuan.ShelfStatus;
            tuanLog.CurrentName = tuan.Name;
            tuanLog.CurrentCategoryId = tuan.CategoryId;
            tuanLog.CurrentMarketPrice = tuan.MarketPrice;
            tuanLog.CurrentBeginTime = tuan.BeginTime;
            tuanLog.CurrentEndTime = tuan.EndTime;
            tuanLog.CurrentBigImage = tuan.BigImage;
            tuanLog.CurrentSmallImage = tuan.SmallImage;
            tuanLog.CurrentShowBeginTime = tuan.ShowBeginTime;
            tuanLog.CurrentShowEndTime = tuan.ShowEndTime;
            tuanLog.CurrentPreSaled = tuan.PreSaled;
            tuanLog.CurrentWeight = tuan.Weight;
            tuanLog.CurrentRemarks = tuan.Remarks;
            tuanLog.CurrentStock = tuan.Stock;
            tuanLog.CurrentPrice = tuan.Price;
            tuanLog.CurrentStatus = tuan.Status;
            tuanLog.CurrentShelfStatus = tuan.ShelfStatus;
            tuanLog.CreateID = tuan.UpdateID;
            tuanLog.Creator = tuan.Updator;
            tuanLog.CurrentDetail = tuanDetail.Detail;
            tuanLog.CurrentReadme = tuanDetail.Readme;
            tuanLog.CurrentBuyLimit = tuan.BuyLimit;

            tuanLog.Message = dic == null ? "" : string.Join(",", dic);
            tuanLog.Version = tuan.Version;
            await TuanOfferLogRep.InsertAsync(tuanLog);


            return tuanLog;
        }

        /// <summary>
        /// 团购变更记录
        /// </summary>
        /// <param name="tuanID"></param>
        /// <returns></returns>
        public static async Task<List<Dictionary<string, string>>> GetTuanLog(long tuanID)
        {
            List<Dictionary<string, string>> records = new List<Dictionary<string, string>>();
            var tuanOfferLogList = await TuanOfferLogRep.GetList(tuanID);
            foreach (var tol in tuanOfferLogList)
            {
                Dictionary<string, string> dic = new Dictionary<string, string>();
                PropertyInfo[] props = typeof(TuanOfferLog).GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly);
                for (int i = 0; i < props.Length; i += 2)
                {
                    var val = props[i].GetValue(tol);
                    var val1 = props[i + 1].GetValue(tol);
                    if (val == null && val1 == null)
                        continue;
                    bool flag = false;
                    if (tol.Version == 1)
                    {
                        flag = true;
                    }
                    else if (props[i].Name.Equals("OriginalRemarks"))
                    {
                        var remarks = val as List<Remark>;
                        var remarks1 = val1 as List<Remark>;
                        if (remarks.Count > 0 ^ remarks1.Count > 0)
                            flag = true;
                        else if (remarks.Count > 0 && remarks1.Count > 0)
                        {
                            if (remarks.Count != remarks1.Count || !remarks.Exists(x => remarks1.Exists(y => y.Text == x.Text && y.Order == x.Order)))
                                flag = true;
                        }
                    }
                    else if (!val.Equals(val1))
                    {
                        flag = true;
                    }
                    if (flag)
                    {
                        var content = GetPropertyContent(props[i + 1].Name, val, val1);
                        if (content.Length == 0)
                            continue;
                        if (string.IsNullOrEmpty(content[0]))
                            continue;
                        dic.Add(content[0], content[1]);
                    }
                }
                if (dic.Count > 0)
                {
                    dic.Add("Creator", $"{tol.Creator}，{tol.CreateTime.ToString()}");
                    records.Add(dic);
                }

            }
            return records;
        }

        private static string[] GetPropertyContent(string name, object val, object val1)
        {
            #region 获取属性描述
            string[] content = new string[2];
            string desc = "";
            string up = "修改为";
            string text = val1 == null ? "" : val1.ToString();
            switch (name)
            {
                case "CurrentName":
                    desc = "团购名称";
                    break;
                case "CurrentCategoryId":
                    desc = "分类id";
                    break;
                case "CurrentMarketPrice":
                    desc = "市场价";
                    break;
                case "CurrentBeginTime":
                    desc = "有效开始时间";
                    break;
                case "CurrentEndTime":
                    desc = "有效结束时间";
                    break;
                case "CurrentBigImage":
                    desc = "大图";
                    text = text.Replace("/", "+");
                    text = "<a class=\"btn btn-xs\" onclick=\"Edit.showImage('大图','" + text + "',738,410)\">[图片]</a>";
                    break;
                case "CurrentSmallImage":
                    desc = "小图";
                    if (string.IsNullOrEmpty(text))
                        break;
                    text = text.Replace("/", "+");
                    text = "<a class=\"btn btn-xs\" onclick=\"Edit.showImage('小图','" + text + "',360,360)\">[图片]</a>";
                    break;
                case "CurrentShowBeginTime":
                    desc = "展示开始时间";
                    break;
                case "CurrentShowEndTime":
                    desc = "展示结束时间";
                    break;
                case "CurrentPreSaled":
                    desc = "预设购买人数";
                    break;
                case "CurrentWeight":
                    desc = "排序权重";
                    break;
                case "CurrentRemarks":
                    desc = "特殊状态";
                    var remarks1 = val1 as List<Remark>;
                    text = string.Join(",", remarks1.Select(x => $"[文字：{x.Text}，排序：{x.Order}]"));
                    break;
                case "CurrentStock":
                    desc = "库存";
                    break;
                case "CurrentPrice":
                    desc = "团购价";
                    break;
                case "CurrentStatus":
                    desc = "状态";
                    text = (text == Status.Normal.ToString() ? "启用" : text == Status.Freezed.ToString() ? "禁用" : "删除");
                    break;
                case "CurrentShelfStatus":
                    desc = "上下架状态";
                    text = (text == ShelfStatusType.ShelfOn.ToString() ? "上架" : "下架");
                    break;
                case "CurrentDetail":
                    desc = "详情";
                    text = "<a class=\"btn btn-xs\" onclick=\"Edit.showDesc('详情','" + text + "')\">[详情]</a>";
                    break;
                case "CurrentReadme":
                    desc = "购买须知";
                    text = "<a class=\"btn btn-xs\" onclick=\"Edit.showDesc('购买须知','" + text + "')\">[详情]</a>";
                    break;
                case "CurrentBuyLimit":
                    desc = "限购设置";
                    break;
                default:
                    break;
            }
            content[0] = desc;
            content[1] = text;
            return content;
            #endregion
        }


        //public static string GetObjectPropertyValue<T>(T t, string propertyname)
        //{
        //    Type type = typeof(T);

        //    PropertyInfo property = type.GetProperty(propertyname);

        //    if (property == null) return string.Empty;

        //    object o = property.GetValue(t, null);

        //    if (o == null) return string.Empty;

        //    return o.ToString();
        //}

        /// <summary>
        /// 新增团购详情
        /// </summary>
        /// <param name="tuan"></param>
        /// <param name="td"></param>
        /// <returns></returns>
        public static async Task InsertTuanDetail(TuanOffer tuan, TuanDetail td)
        {
            td.ID = tuan.ID;
            await TuanDetailRep.InsertAsync(td);
        }

        /// <summary>
        /// 新增团购商品
        /// </summary>
        /// <param name="tuan"></param>
        /// <param name="goodsInfoList"></param>
        /// <returns></returns>
        public static async Task InsertGoodsInfo(TuanOffer tuan, List<GoodsInfo> goodsInfoList)
        {
            foreach (var gi in goodsInfoList)
            {
                gi.MallId = tuan.MallId;
                gi.TuanId = tuan.ID;
                await GoodsInfoRep.InsertAsync(gi);
            }
        }

        public static async Task<bool> GetIsOpenMembershipOnlyServiceAsync(long mallId)
        {
            return await PmsService.GetIsOpenMembershipOnlyServiceAsync(mallId);
        }

        public static async Task<List<TuanOffer>> GetTuanByMallId(long mallId)
        {
            return await TuanRep.GetListByMallId(mallId);
        }



        #endregion

        #region 卡券

        /// <summary>
        /// 获取团购券
        /// </summary>
        /// <param name="tuan"></param>
        /// <param name="goodsInfoList"></param>
        /// <returns></returns>
        public static async Task ValidCoupons(int stock, List<GoodsInfo> goodsInfoList, Dictionary<long, string> dic)
        {
            if (goodsInfoList == null || goodsInfoList.Count == 0)
            {
                return;
            }

            //2.0升级
            var couponRuleList = new List<GetCouponRuleList_In>();
            goodsInfoList.ForEach(gi =>
            {
                couponRuleList.Add(new GetCouponRuleList_In()
                {
                    CVRID = gi.CVRID,
                    PutInID = gi.CouponPutId,
                });
            });
            var param = new GetCouponRuleListParam()
            {
                GetCouponRuleInList = couponRuleList
            };
            var resDatas = await CouponService.GetCouponRuleList(param);
            if (resDatas != null)
            {
                if (resDatas.Exists(x => x.StoreOverGount < stock))
                    throw new Exception("团购券库存不足，请调整");
            }

            //List<CouponRuleInfoModel> couponRuleList = new List<CouponRuleInfoModel>();
            //goodsInfoList.ForEach(gi =>
            //{
            //    couponRuleList.Add(new CouponRuleInfoModel()
            //    {
            //        ID = gi.CVRID,
            //        PutInID = gi.CouponPutId,
            //    });
            //});

            //var res = await CouponService.GetCouponRuleList(couponRuleList);//await Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetCouponRuleList(couponRuleList);
            //if (res.Code == Code.Success && res.Data != null)
            //{
            //    if (res.Data.Exists(x => x.StoreOverGount < stock))
            //        throw new Exception("团购券库存不足，请调整");
            //}
        }

        private static List<PutInCouponEntity> GetPutInCouponEntityList(TuanOffer tuan, List<GoodsInfo> goodsInfoList, int stock)
        {
            List<PutInCouponEntity> putinCouponList = new List<PutInCouponEntity>();
            //初始化投放信息
            goodsInfoList.ForEach(gi =>
            {
                putinCouponList.Add(new PutInCouponEntity()
                {
                    CardVoucherRuleID = gi.CVRID,
                    PutInChannelID = 4,
                    StoreCount = stock != 0 ? stock : tuan.Stock,
                    ThirdPartyID = tuan.ID.ToString(),
                    ThirdPartyName = tuan.Name,
                    ThirdPartyItemID = gi.ID.ToString(),//商品id
                    Type = (CardVoucherType)gi.CardVoucherTypeID,//卡券类型
                    //EDMaxGet=
                    EPMaxGet = tuan.BuyLimit,
                    ID = gi.CouponPutId,
                    IsEDMaxGetInfinite = true,
                    IsEPMaxGetInfinite = true,
                });
            });
            return putinCouponList;
        }

        /// <summary>
        /// 投放团购券
        /// </summary>
        /// <param name="tuan"></param>
        /// <param name="goodsInfoList"></param>
        /// <returns>投放成功和失败信息</returns>
        public static async Task PutInCoupon(TuanOffer tuan, List<GoodsInfo> goodsInfoList, Dictionary<long, string> dic)
        {
            if (tuan.Stock == 0)
            {
                return;
            }
            if (goodsInfoList == null || goodsInfoList.Count == 0)
            {
                return;
            }
            //2.0升级
            var param = new PutInCouponsParam()
            {
                MallID = tuan.MallId,
                UserID = tuan.UpdateID,
                UserName = tuan.Updator,
                AddPutInCoupon = GetPutInCouponEntityList(tuan, goodsInfoList, 0)
            };
            var res = await CouponService.InitPutInV2(param);
            foreach (var gi in goodsInfoList)
            {
                var key = tuan.ID.ToString() + gi.ID.ToString();
                if (res != null && res.ContainsKey(key))
                {
                    var item = res[key];
                    dic.Add(gi.ID, "");
                    gi.CouponPutId = item.PutInID;//投放id
                }
                else
                {
                    dic.Add(gi.ID, "券异常");
                }
            }

            //List<PutInCoupon> putinCouponList = PutinCoupon(tuan, goodsInfoList, 0);

            ////新增投放InitPutIn的返回Dictionary<long, Response<long>>
            ////1. Dictionary的key = 团购ID + 商品ID
            ////2.code成功的value = 投放ID
            ////3.code失败的value = 商品ID
            //var res = await CouponService.InitPutInV2(putinCouponList);//await Mc.CardVoucher.Service.Client.APIClient.GetInstance.InitPutInV2(putinCouponList);
            ////res返回的内容key=团购ID+商品ID
            //foreach (var gi in goodsInfoList)
            //{
            //    var key = tuan.ID.ToString() + gi.ID.ToString();
            //    if (res.Code == Code.Success && res.Data.ContainsKey(key))
            //    {
            //        var item = res.Data[key];
            //        if (item.Code == Code.Success)
            //        {
            //            dic.Add(gi.ID, "");
            //            long cpId = 0;
            //            long.TryParse(item.Data, out cpId);
            //            gi.CouponPutId = cpId;//投放id
            //        }
            //        else
            //        {
            //            dic.Add(gi.ID, item.Message);
            //        }
            //    }
            //    else
            //    {
            //        dic.Add(gi.ID, "券异常");
            //    }
            //}
            //更新团购券投放id
            foreach (var gi in goodsInfoList)
            {
                await GoodsInfoRep.UpdateOneAsync(x => x.ID == gi.ID, gi);
            }
        }

        /// <summary>
        /// 修改投放库存
        /// </summary>
        /// <param name="tuan"></param>
        /// <param name="goodsInfoList"></param>
        /// <returns>投放成功和失败信息</returns>
        public static async Task PutInStockUpdate(TuanOffer tuan, List<GoodsInfo> goodsInfoList, Dictionary<long, string> dic, int upStock)
        {
            if (upStock == 0)
            {
                return;
            }
            if (goodsInfoList == null || goodsInfoList.Count == 0)
            {
                return;
            }
            //2.0升级
            var param = new PutInCouponsParam()
            {
                MallID = tuan.MallId,
                UserID = tuan.UpdateID,
                UserName = tuan.Updator,
                UpdatePutInCoupon = GetPutInCouponEntityList(tuan, goodsInfoList, upStock)
            };

            var res = await CouponService.OperatingPutInStoreCount(param);
            foreach (var gi in goodsInfoList)
            {
                var key = tuan.ID.ToString() + gi.ID.ToString();
                if (res != null && res.ContainsKey(key))
                {
                    var item = res[key];
                    if (!dic.Keys.Contains(gi.ID))
                        dic.Add(gi.ID, "");
                    //gi.CouponPutId = item.Data;//投放id
                }
                else
                {
                    dic.Add(gi.ID, "券异常");
                    //gi.CouponPutId = 0;
                }
            }

            //List<PutInCoupon> putinCouponList = PutinCoupon(tuan, goodsInfoList, upStock);
            //修改投放
            //var res = await CouponService.OperatingPutInStoreCount(putinCouponList);//await Mc.CardVoucher.Service.Client.APIClient.GetInstance.OperatingPutInStoreCount(putinCouponList);

            //foreach (var gi in goodsInfoList)
            //{
            //    var key = gi.CouponPutId;
            //    if (res.Code == Code.Success && res.Data.ContainsKey(key))
            //    {
            //        var item = res.Data[key];
            //        if (item.Code == Code.Success)
            //        {
            //            if (!dic.Keys.Contains(gi.ID))
            //                dic.Add(gi.ID, "");
            //            //gi.CouponPutId = item.Data;//投放id
            //        }
            //        else
            //        {
            //            dic.Add(gi.ID, item.Message);
            //            //gi.CouponPutId = 0;
            //        }
            //    }
            //    else
            //    {
            //        dic.Add(gi.ID, "券异常");
            //        //gi.CouponPutId = 0;
            //    }
            //}
        }

        /// <summary>
        /// 投放重置
        /// </summary>
        /// <param name="tuan"></param>
        /// <param name="goodsInfoList"></param>
        /// <param name="dic"></param>
        /// <returns></returns>
        private static async Task ResetPutInCoupon(TuanOffer tuan, List<GoodsInfo> goodsInfoList, Dictionary<long, string> dic)
        {
            //若有失败的投放，将已成功的投放重置
            var failResAdd = dic.Where(x => x.Value != "").ToDictionary(k => k.Key, v => v.Value);
            if (failResAdd.Count > 0)
            {
                //2.0升级
                var param = new PutInCouponsParam()
                {
                    MallID = tuan.MallId,
                    UserID = tuan.UpdateID,
                    UserName = tuan.Updator,
                    DeletePutInCoupon = GetPutInCouponEntityList(tuan, goodsInfoList, 0)
                };
                var res = await CouponService.ResettingPutInStock(param);
                if (res.Code != APIClientCode.Success)
                {
                    foreach (var put in goodsInfoList)
                    {
                        dic[put.ID] = res.Message; // "重置投放库存失败";
                    }
                }

                //var putInList = goodsInfoList.Where(x => x.CouponPutId > 0).ToList();

                //foreach (var put in putInList)
                //{
                //    //var resetPut = new ResettingPutInStockParam() { id = put.CouponPutId, MallId = tuan.MallId, userID = tuan.UpdateID, userName = tuan.Updator };
                //    var resetRes = await CouponService.ResettingPutInStock(put.CouponPutId,tuan.MallId,tuan.UpdateID,tuan.Updator);// await Mc.CardVoucher.Service.Client.APIClient.GetInstance.ResettingPutInStock(resetPut);
                //    if (resetRes.Code != Code.Success)
                //    {
                //        dic[put.ID] = resetRes.Message;// "重置投放库存失败";
                //    }
                //}
                //冻结团购
                //await TuanRep.ChangeStatus(tuan.ID, Status.Freezed);
                //goodsInfoList.ForEach(x => x.CouponPutId = 0);
            }
            //else
            //{
            //    //启用团购
            //    await TuanRep.ChangeStatus(tuan.ID, Status.Normal);
            //}
            //更新投放id
            //foreach (var gi in goodsInfoList)
            //{
            //    await GoodsInfoRep.UpdateOneAsync(x => x.ID == gi.ID, gi);
            //}
        }
        #endregion

        #region 会员
        /// <summary>
        /// 查询用户会员信息
        /// </summary>
        /// <returns></returns>
        public static async Task<List<MallCardTypeObj>> GetMemberCardList(long mallID)
        {
            List<MallCardTypeObj> mallCards = new List<MallCardTypeObj>();
            MemberCardConfigRequest request = new MemberCardConfigRequest { MallID = mallID };
            var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(request);
            if (res.Code == 1)
            {
                if (res.Data != null)
                {
                    foreach (var mcc in res.Data)
                    {
                        MallCardTypeObj mallCard = new MallCardTypeObj
                        {
                            Id = mcc.ID,
                            Name = mcc.Title,
                        };
                        mallCards.Add(mallCard);
                    }
                }
            }
            return mallCards;
        }
        #endregion

        #region 全局设置
        /// <summary>
        /// 根据id查询团购分类
        /// </summary>
        /// <returns></returns>
        public static async Task<GlobalConfig> GetGlobalConfig(long mallID)
        {
            GlobalConfig config = await GlobalConfigRep.GetGlobalConfig(mallID);

            return config;
        }

        /// <summary>
        /// 添加修改
        /// </summary>
        /// <returns></returns>
        public static async Task InsertUpdateGlobalConfig(GlobalConfig config)
        {
            var globalConfig = await GlobalConfigRep.GetGlobalConfig(config.MallID);
            if (globalConfig == null)
            {
                await GlobalConfigRep.InsertAsync(config);
            }
            else
            {
                globalConfig.TuanListType = config.TuanListType;
                globalConfig.RefundReadme = config.RefundReadme;
                globalConfig.ShowSoldout = config.ShowSoldout;
                globalConfig.Captch = config.Captch;
                globalConfig.CaptchForFlash = config.CaptchForFlash;

                globalConfig.CaptchForGroup = config.CaptchForGroup;
                globalConfig.CanMixedPay = config.CanMixedPay;
                if (config.CanMixedPay)
                {
                    globalConfig.MinDeductAmount = config.MinDeductAmount;
                    globalConfig.MinDeductScore = config.MinDeductScore;
                }
                globalConfig.ShareContent = config.ShareContent;
                globalConfig.SharePicture = config.SharePicture;
                globalConfig.ShareTitle = config.ShareTitle;
                globalConfig.IsOpenBuyerMsg = config.IsOpenBuyerMsg;
                globalConfig.PushMins = config.PushMins;
                globalConfig.ImageShowType = config.ImageShowType;

                if (config.SharingConfig != null)
                {
                    globalConfig.SharingConfig = new SharingConfig()
                    {
                        EnableShareProfit = config.SharingConfig.EnableShareProfit,
                        AutoShareHours = config.SharingConfig.AutoShareHours,
                        MallCommissionMchId = config.SharingConfig.MallCommissionMchId
                    };
                }
                await GlobalConfigRep.UpdateOneAsync(x => x.ID == config.ID, globalConfig);
            }
        }


        /// <summary>
        /// 新增全局配置默认值
        /// </summary>
        /// <param name="tuan"></param>
        /// <returns></returns>
        public static async Task InsertGlobalConfig(TuanOffer tuan)
        {
            var globalConfig = await GlobalConfigRep.GetGlobalConfig(tuan.MallId);
            if (globalConfig == null)
            {

                GlobalConfig config = new GlobalConfig
                {
                    MallID = tuan.MallId,
                    CanMixedPay = false,

                };
                await GlobalConfigRep.InsertAsync(config);
            }
        }
        #endregion


        /// <summary>
        /// 修改团购排序权重
        /// </summary>
        /// <param name="id"></param>
        /// <param name="weight"></param>
        /// <param name="initVersion"></param>
        /// <param name="uid"></param>
        /// <param name="uname"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateTuanWeight(long id, int weight, int initVersion, long uid, string uname)
        {
            TuanOffer u_tuan = await TuanRep.GetAsync(id);
            if (u_tuan == null || u_tuan.Status == Status.Deleted)
            {
                throw new Exception("该团购不存在或已被删除");
            }

            TuanDetail u_td = await TuanDetailRep.GetTuanDetail(id);
            if (u_td == null)
            {
                throw new Exception("该团购不存在或已被删除");
            }
            Category category = await CategoryRep.GetAsync(u_tuan.CategoryId);
            if (category == null || category.Status != Status.Normal)
            {
                throw new Exception("该团购分类不存在");
            }
            if (u_tuan.Version != initVersion)
            {
                throw new Exception("该团购信息已变更，请刷新页面");
            }

            TuanOfferLog tuanLog = new TuanOfferLog(u_tuan, u_td);
            var res = await TuanRep.UpdateTuanWeight(id, weight);
            if (res)
            {
                u_tuan.Version++;
                u_tuan.UpdateID = uid;
                u_tuan.Updator = uname;
                await TuanRep.UpdateTuanVersion(id);
                await InsertTuanOfferLog(tuanLog, u_tuan, u_td, null);
            }
            return res;
        }

        #region 插入返还券库存任务
        public static async Task<bool> AddReturnCouponStockTask(long tuanId, long mallId)
        {
            return await _taskCenter.CreateTaskAsync(new TaskInfo
            {
                Key = TaskConstant.ReturnCouponStockTaskKey,
                Id = tuanId.ToString(),
                IsNeedGuid = true,
                Context = new System.Collections.Hashtable { { "MallID", mallId } }

            });
        }
        #endregion


        #region 拼团

        /// <summary>
        /// 是否有人已发起拼团或者正在开团
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        public static async Task<bool> IsHasSpellingGroups(long mallID, long tuanId)
        {
            var list = await GroupRep.GetSpellingGroups(mallID, tuanId);
            return list.Count > 0 ? true : false;
        }
        /// <summary>
        /// 是否开通服务市场支付拼团
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static async Task<bool> GetIsOpenPaiedGroupServiceAsync(long mallId)
        {
            return await PmsService.GetIsOpenPaiedGroupServiceAsync(mallId);
        }


        #endregion


        #region 营销活动

        public static async Task<Tuple<List<TuanActivity>, long>> GetActivityList(long mallID, string name, string type, int pageIndex, int pageSize)
        {
            var list = await ActivityRep.GetList(mallID, name, type, pageIndex, pageSize);
            return list;
        }
        /// <summary>
        /// 改变营销活动状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="uid"></param>
        /// <param name="uname"></param>
        /// <returns></returns>
        public static async Task<bool> ChangeActivityStatus(long id, long uid, string uname, long mallId)
        {
            TuanActivity u_tuan = await ActivityRep.GetAsync(id);
            if (u_tuan == null || u_tuan.Status == TuanActivityStatus.Deleted)
            {
                throw new Exception("该营销活动不存在或已被删除");
            }
            if (u_tuan.MallId != mallId)
            {
                throw new Exception(string.Format("该营销活动不属于商场[{0}]，删除失败", mallId));
            }
            u_tuan.Status = TuanActivityStatus.Deleted;
            var res = await ActivityRep.ChangeStatus(id, uname, uid);
            if (res)
            {
                //更改营销活动版本
                await ActivityRep.UpdateActivityVersion(id);
                //删除营销活动的营销规则
                await ActivityRuleRep.DeleteManyRule(id, mallId, uname, uid);
            }
            return res;
        }
        /// <summary>
        /// 获取营销活动
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public static async Task<Tuple<TuanActivity, List<TuanOffer>, List<Category>>> GetActivityByID(long mallID, long id)
        {
            TuanActivity activityInfo = await ActivityRep.GetAsync(id);
            //TuanActivityRule
            var activityRuleList = await ActivityRuleRep.GetListById(mallID, id);
            List<TuanOffer> tuanList = new List<TuanOffer>();
            if (activityRuleList.Count > 0)
            {
                //获取团购Id列表
                var tuanIds = activityRuleList.Select(it => it.TuanId).ToList();
                //获取团购列表
                tuanList = await TuanRep.GetTuanListByIds(tuanIds);
            }
            List<Category> categoryList = await CategoryRep.GetList(mallID);
            Tuple<TuanActivity, List<TuanOffer>, List<Category>> res = new Tuple<TuanActivity, List<TuanOffer>, List<Category>>(activityInfo, tuanList, categoryList);
            return res;
        }
        /// <summary>
        /// 插入营销活动
        /// </summary>
        /// <param name="activity"></param>
        /// <param name="activityRuleList"></param>
        /// <returns></returns>
        public static async Task<Tuple<bool, string>> InsertActivity(TuanActivity activity, List<TuanGoodsStateSubmitModel> activityRuleList)
        {
            var isExistTagName = await ActivityRep.IsExistSameActivityTagName(activity.MallId, activity.TagName);
            if (isExistTagName)
            {
                return new Tuple<bool, string>(false, "标签名称重复");
            }

            var tuanIdlist = activityRuleList.Select(it => it.TuanID).ToList();
            var isExistRule = await ActivityRuleRep.IsExistSameActivityRule(activity.MallId, activity.Type, tuanIdlist);
            if (isExistRule)
            {
                return new Tuple<bool, string>(false, "商品信息已变更，请点击刷新按钮后重试");
            }
            await ActivityRep.InsertAsync(activity);
            if (activity.ID > 0)
            {
                await InsertActivityRule(activity, activityRuleList);
            }

            return new Tuple<bool, string>(true, "保存成功");
        }
        /// <summary>
        /// 插入营销活动规则
        /// </summary>
        /// <param name="activity"></param>
        /// <param name="activityRuleList"></param>
        /// <returns></returns>
        public static async Task InsertActivityRule(TuanActivity activity, List<TuanGoodsStateSubmitModel> activityRuleList)
        {
            TuanActivityRule rule;
            foreach (var ai in activityRuleList)
            {
                if (ai.State == 2)
                {
                    rule = new TuanActivityRule();
                    rule.MallId = activity.MallId;
                    rule.Status = TuanActivityRuleStatus.Normal;
                    rule.ActivityId = activity.ID;
                    rule.ActivityType = activity.Type;
                    rule.CreateTime = DateTime.Now;
                    rule.CreateUserID = activity.UpdateUserID;
                    rule.Creator = activity.Updator;
                    rule.TuanId = ai.TuanID;
                    await ActivityRuleRep.InsertAsync(rule);
                }
            }
        }
        /// <summary>
        /// 编辑营销活动
        /// </summary>
        /// <param name="activity"></param>
        /// <param name="activityRuleList"></param>
        /// <returns></returns>
        public static async Task<Dictionary<long, string>> UpdateActivity(TuanActivity activity, List<TuanGoodsStateSubmitModel> activityRuleList)
        {
            Dictionary<long, string> dic = new Dictionary<long, string>();

            TuanActivity u_activity = await ActivityRep.GetAsync(activity.ID);
            if (u_activity == null || u_activity.Status == TuanActivityStatus.Deleted)
            {
                throw new Exception("该营销活动不存在或已被删除");
            }

            if (activity.MallId != u_activity.MallId)
            {
                throw new Exception(string.Format("该团购属于商场[{0}]，保存失败", u_activity.MallId));
            }

            if (u_activity.Version != activity.Extended.InitVersion)
            {
                throw new Exception("该营销活动信息已变更，请刷新页面");
            }
            var isExistTagName = await ActivityRep.IsExistSameActivityTagName(activity.MallId, activity.TagName, activity.ID);
            if (isExistTagName)
            {
                throw new Exception("标签名称重复");
            }
            //验证团购是否在其他营销活动中存在
            var addTuanIdlist = activityRuleList.Where(p => p.State == 2).Select(it => it.TuanID).ToList();
            if (addTuanIdlist.Count > 0)
            {
                var isExistRule = await ActivityRuleRep.IsExistSameActivityRule(activity.MallId, activity.Type, addTuanIdlist);
                if (isExistRule)
                {
                    throw new Exception("商品信息已变更，请点击刷新按钮后重试");
                }
            }
            //计算参加的活动商品数
            int addCount = addTuanIdlist.Count;
            int deleteCount = activityRuleList.Where(it => it.State == 3).Count();
            int goodsNumber = u_activity.GoodsNumber + addCount - deleteCount;
            u_activity.Name = activity.Name;
            //u_tuan.Stock = tuan.Stock; //单独更新
            /*不可编辑
            //u_activity.Type = activity.Type;
            // u_activity.KindLimit = activity.KindLimit;
            **/
            u_activity.TagName = activity.TagName;

            u_activity.GoodsNumber = goodsNumber;
            u_activity.ExtraChanceDesc = activity.ExtraChanceDesc;
            u_activity.Version++;
            //更改营销活动
            await ActivityRep.UpdateOneAsync(x => x.ID == u_activity.ID, u_activity);
            foreach (var ai in activityRuleList)
            {
                TuanActivityRule rule = new TuanActivityRule();
                //已有，忽略不计
                if (ai.State == 1)
                {
                    continue;
                }
                else if (ai.State == 2)
                {
                    //新增营销规则
                    rule = new TuanActivityRule();
                    rule.MallId = activity.MallId;
                    rule.Status = TuanActivityRuleStatus.Normal;
                    rule.ActivityId = activity.ID;
                    rule.ActivityType = activity.Type;
                    rule.CreateTime = DateTime.Now;
                    rule.CreateUserID = activity.UpdateUserID;
                    rule.Creator = activity.Updator;
                    rule.TuanId = ai.TuanID;
                    await ActivityRuleRep.InsertAsync(rule);
                }
                else if (ai.State == 3)
                {
                    //删除营销规则
                    await ActivityRuleRep.DeleteRule(ai.TuanID, activity.ID, activity.MallId, activity.Updator, activity.UpdateUserID);
                }
            }

            return dic;
        }

        /// <summary>
        /// 获取可供选择的团购
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<Tuple<List<TuanOffer>, long, List<Category>>> GetCanSelectTuanList(long mallID, string type, long id, string name, int pageIndex, int pageSize)
        {

            if (string.IsNullOrEmpty(type))
            {
                return new Tuple<List<TuanOffer>, long, List<Category>>(new List<TuanOffer>(), 0, new List<Category>());
            }
            var tuanIdList = new List<long>();
            var activityRuleList = await ActivityRuleRep.GetListById(mallID, type: type);
            if (activityRuleList.Count > 0)
            {
                //编辑时，可以查看所有未被选择的团购以及自己选择的团购
                if (id > 0)
                {
                    tuanIdList = activityRuleList.Where(p => p.ActivityId != id).Select(it => it.TuanId).ToList();
                }
                else
                {
                    tuanIdList = activityRuleList.Select(it => it.TuanId).ToList();
                }
            }
            var tuple = await TuanRep.GetTuanListByNameAndTids(mallID, name, tuanIdList, pageIndex, pageSize);
            List<Category> categoryList = await CategoryRep.GetList(mallID);

            var tuanList = tuple.Item1;
            TuanGoodsModel tuanGoodsModel;

            foreach (var item in tuanList)
            {
                tuanGoodsModel = new TuanGoodsModel();
                tuanGoodsModel.TuanID = item.ID;
                tuanGoodsModel.TuanName = item.Name;
                tuanGoodsModel.TuanStock = item.Stock;
                tuanGoodsModel.TuanTime = item.BeginTime.ToString("yyyy-MM-dd HH:mm") + "<br />" + item.EndTime.ToString("yyyy-MM-dd HH:mm");
                tuanGoodsModel.ShelfStatusDesc = item.ShelfStatus == ShelfStatusType.ShelfOn ? "已上架" : "已下架";
                tuanGoodsModel.TuanTypeName = item.Type.GetDesc();
                tuanGoodsModel.TuanPrice = item.Type == TuanType.Group ? item.GroupPrice : item.Price;
                tuanGoodsModel.CategoryName = categoryList.FirstOrDefault(x => x.ID == item.CategoryId) != null ? categoryList.FirstOrDefault(x => x.ID == item.CategoryId).Name : "";
                tuanGoodsModel.TuanStatusDesc = item.Status.GetDesc();
                tuanGoodsModel.IsJoined = id > 0 && tuanIdList.Contains(id) == true ? true : false;
            }
            Tuple<List<TuanOffer>, long, List<Category>> res = new Tuple<List<TuanOffer>, long, List<Category>>(tuple.Item1, tuple.Item2, categoryList);
            return res;
        }


        /// <summary>
        /// 判断营销规则是否已经存在
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="type"></param>
        /// <param name="tuanIdList"></param>
        /// <param name="activityId"></param>
        /// <returns></returns>
        public static Task<bool> IsExistSameActivityRule(long mallID, TuanActivityType type, List<long> tuanIdList, long activityId = 0)
        {
            return ActivityRuleRep.IsExistSameActivityRule(mallID, type, tuanIdList, activityId);
        }

        /// <summary>
        /// 根据MallId查询营销活动列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public static async Task<TuanPager<TuanActivityModel>> GetChanceActivityListByMallId(TuanActivityParam param)
        {
            //列表
            var list = await ActivityRep.QueryTuanActivityList(param.MallID, param.Name, param.Type, param.GoodsLimitType, param.PageIndex, param.PageSize);
            //数量
            var totalCount = await ActivityRep.CountTuanActivityList(param.MallID, param.Type, param.GoodsLimitType, param.Name);
            TuanPager<TuanActivityModel> result = new TuanPager<TuanActivityModel>()
            {
                PageIndex = param.PageIndex,
                PageSize = param.PageSize,
                Data = new List<TuanActivityModel>(),
                TotalCount = totalCount
            };
            list?.ForEach(l =>
            {
                result.Data.Add(new TuanActivityModel()
                {
                    ID = l.ID,
                    CreateTime = l.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    TagName = l.TagName,
                    Type = l.Type,
                    TypeDesc = l.Type.GetDescription(),
                    GoodsNumber = l.GoodsNumber,
                    Status = l.Status,
                    StatusDesc = l.Status.GetDesc(),
                    Name = l.Name,
                    MallId = l.MallId
                });
            });
            return result;
        }
        #endregion

        /// <summary>
        /// 获取团购组件团购列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanName"></param>
        /// <param name="categoryId"></param>
        /// <param name="type"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<Tuple<List<TuanOffer>, long, List<Category>>> GetPopTuanList(long mallID, string tuanName, string categoryId, string type, int pageIndex, int pageSize)
        {
            var tuple = await TuanRep.GetPopTuanList(mallID, tuanName, categoryId, type, pageIndex, pageSize);
            List<Category> categoryList = await CategoryRep.GetList(mallID);
            Tuple<List<TuanOffer>, long, List<Category>> res = new Tuple<List<TuanOffer>, long, List<Category>>(tuple.Item1, tuple.Item2, categoryList);
            return res;
        }


        #region 付费会员
        /// <summary>
        /// 查询付费会员等级
        /// </summary>
        /// <returns></returns>
        public static async Task<List<MallCardTypeObj>> GetPaidMembersCardLevelList(long mallID)
        {
            List<MallCardTypeObj> mallCardsLevel = new List<MallCardTypeObj>();
            var request = new MemberPro.ContractModel.Service.V1.MemberPlus.GetConfigByMallIDRequest { MallID = mallID };
            var res = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallIDAsync(request);
            if (res.Code == 1)
            {
                if (res.Data != null)
                {
                    //付费会员名称
                    string paidMembersName = string.IsNullOrEmpty(res.Data.Name) ? "" : "(" + res.Data.Name + ")";
                    foreach (var mcl in res.Data.CardLevelList)
                    {
                        MallCardTypeObj mallCard = new MallCardTypeObj
                        {
                            Id = mcl.ID,
                            Name = mcl.CardLevelName + paidMembersName,
                        };
                        mallCardsLevel.Add(mallCard);
                    }
                }
            }
            return mallCardsLevel;
        }
        #endregion


        #region 刷团购，方图以及推送时间

        /// <summary>
        /// 刷团购方图配置
        /// </summary>
        /// <returns></returns>
        public static async Task<string> SetImageShowType()
        {
            int count = 0;
            try
            {
                var list = await GlobalConfigRep.GetListAsync(l => l.ID > 0);
                foreach (var globalConfig in list)
                {
                    var boolSet = await GlobalConfigRep.UpdateImageShowType(globalConfig.ID, TuanImageShowType.Rectangle);
                    if (boolSet)
                    {
                        count++;
                    }
                }
                return "刷方图查询" + list.Count + "条,成功执行" + count.ToString();
            }
            catch (Exception ex)
            {

                return ex.Message + count.ToString();

            }
        }
        /// <summary>
        /// 刷商场推送时间
        /// </summary>
        /// <returns></returns>
        public static async Task<string> SetMallPushMins()
        {
            int count = 0;
            try
            {
                var list = await GlobalConfigRep.GetListAsync(l => l.ID > 0);
                foreach (var globalConfig in list)
                {
                    var pushMins = await MessageCenterService.GetPushMins(globalConfig.MallID);
                    var boolSet = await GlobalConfigRep.UpdatePushMins(globalConfig.ID, pushMins);
                    if (boolSet)
                    {
                        count++;
                    }
                }
                return "推送时间查询" + list.Count + "条,成功执行" + count.ToString();
            }
            catch (Exception ex)
            {
                return ex.Message + count.ToString();
            }
        }
        #endregion


        #region 刷团购，限购参数


        public static async Task<string> SetLimitParams(int index)
        {
            int count = 0;
            try
            {
                var list = await TuanRep.GetListAsync(l => l.ID > (index - 1) * 10000 && l.ID <= (index * 10000));
                BuyLimitParam limitParam;
                foreach (var tuan in list)
                {

                    limitParam = new BuyLimitParam();
                    limitParam.GeneralBuyLimit = tuan.BuyLimit;
                    var boolSet = await TuanRep.SetLimitParams(tuan.ID, limitParam);
                    if (boolSet)
                    {
                        count++;
                    }
                }
                return "成功" + count.ToString();
            }
            catch (Exception ex)
            {

                return ex.Message + count.ToString();

            }
        }

        #endregion



        #region 刷团购购买须知

        /// <summary>
        /// 根据TuanId更改团购购买须知
        /// </summary>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        public static async Task<string> SetTuanReadMeByTuanId(long tuanId)
        {
            int count = 0;
            try
            {
                var tuanDetail = await TuanDetailRep.GetTuanDetail(tuanId);
                if (tuanDetail != null)
                {
                    tuanDetail.Readme += @"<br/>
特别说明：<br/>
1、在全国所有参与活动的吾悦广场范围内，每人每日限购、换1张优惠券，活动期内限购、换2张，跨广场反复兑换及购买无效。无效订单金额及积分将在活动结束后7个工作日内退还原账户。<br/>
2、优惠券在核销时需使用62开头银联卡进行线下支付。<br/>";
                }
                var boolSet = await TuanDetailRep.ChangeReadMe(tuanDetail);
                if (boolSet)
                {
                    count++;
                }
                return "更改购买须知成功" + count.ToString();
            }
            catch (Exception ex)
            {
                return ex.Message + count.ToString();
            }
        }



        /// <summary>
        /// 根据TuanId更改团购购买须知
        /// </summary>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        public static async Task<string> SetTuanReadMeByTuanIdList()
        {
            int count = 0;
            try
            {
                string tuanIdsStr = @"190478,190736,190416,190532,190426,190475,190585,190635,190850,190466,190809,190654,190682,190836,190845,190918,190691,190555,190610,190827,190259,190267,190345,190381,190977,190694,190534,190823,190393,190406,190559,190515,190502,190435,190563,190961,191009,190679,190522,190655,190389,191201,190792,190357,190044,190398,190772,190561,191034,190186,191230,190483,190911,190542,190721,190354,190437,190859,190628,190584,190337,191239,190943,191248,190708,190742,190746,190807,190525,190714,190353,190710,190987,190450,190547,190755,190797,190737,190417,190719,190738,190931,190683,190940,190700,190377,191078,191286,190895,190782,190695,191302,190741,190768,191284,190630,190576,190684,190560,190699,190703,190586,190690,190397,190255,190533,190385,190712,190798,190177,190360,190208,190653,190322,191315";

                var tuanIdList = tuanIdsStr.Split(new string[] { "," }, StringSplitOptions.None);
                if (tuanIdList != null && tuanIdList.Length > 0)
                {
                    foreach (var tuanIdString in tuanIdList)
                    {
                        var tuanId = Convert.ToInt64(tuanIdString);

                        if (tuanId > 0)
                        {
                            var tuanDetail = await TuanDetailRep.GetTuanDetail(tuanId);
                            if (tuanDetail != null)
                            {
                                tuanDetail.Readme += @"<br/>
特别说明：<br/>
1、在全国所有参与活动的吾悦广场范围内，每人每日限购、换1张优惠券，活动期内限购、换2张，跨广场反复兑换及购买无效。无效订单金额及积分将在活动结束后7个工作日内退还原账户。<br/>
2、优惠券在核销时需使用62开头银联卡进行线下支付。<br/>";
                                var boolSet = await TuanDetailRep.ChangeReadMe(tuanDetail);
                                if (boolSet)
                                {
                                    count++;
                                }
                            }

                        }
                    }
                }
                return "更改购买须知成功" + count.ToString();
            }
            catch (Exception ex)
            {
                return ex.Message + count.ToString();
            }
        }


        #endregion


        /// <summary>
        /// 设置团购分享数据
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>

        public static async Task<string> SetTuanShareData(int index)
        {
            int count = 0;
            try
            {
                var list = await TuanRep.GetListAsync(l => l.ID > (index - 1) * 10000 && l.ID <= (index * 10000));
                foreach (var tuan in list)
                {
                    var boolSet = await TuanRep.UpdateTuanShareData(tuan.ID);
                    if (boolSet)
                    {
                        count++;
                    }
                }
                return "成功" + count.ToString();
            }
            catch (Exception ex)
            {
                return ex.Message + count.ToString();
            }
        }




        #region 刷团购会员卡等级



        /// <summary>
        /// 根据mallId变更团购会员卡等级
        /// </summary>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        public static async Task<string> SetMemberCardMeByMallId(long mallId, string cardName)
        {
            int count = 0;
            int invalidCount = 0;
            try
            {
                var tuanList = await TuanRep.GetTuanListByMallIdNeedMallCardNotDeleted(mallId);
                if (tuanList != null && tuanList.Count > 0)
                {
                    var cardList = await GetMemberCardList(mallId);
                    if (cardList != null && cardList.Count > 0)
                    {
                        var cardInfo = cardList.Where(p => p.Name == cardName).FirstOrDefault();
                        if (cardInfo != null && cardInfo.Id > 0)
                        {
                            foreach (var itemTuan in tuanList)
                            {
                                if (itemTuan.NeedMallCard && itemTuan.MallCardTypes != null && itemTuan.MallCardTypes.Count > 0 && itemTuan.MallCardTypes.Select(p => p.Id).Contains(cardInfo.Id) == false)
                                {
                                    itemTuan.MallCardTypes.Add(new MallCardTypeObj() { Id = cardInfo.Id, Name = cardInfo.Name });
                                    var setResult = await TuanRep.SetMallCardTypes(itemTuan.ID, itemTuan.MallCardTypes);

                                    if (setResult)
                                    {
                                        count++;
                                    }
                                }
                                else
                                {
                                    invalidCount++;
                                }
                            }
                        }
                    }
                }
                return "变更商场:" + mallId + ",团购会员卡等级成功数：" + count.ToString() + "无效的：" + invalidCount.ToString();
            }
            catch (Exception ex)
            {
                return ex.Message + count.ToString();
            }
        }



        /// <summary>
        /// 根据mallId变更团购会员卡等级
        /// </summary>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        public static async Task<string> SetMemberCardMeByMallIdList(string cardName)
        {
            try
            {
                string mallIdsStr = @"12617,12613,12603,12605,12592,12564,12556,12518,12509,12448,12442,12421,12422,12423,12424,12425,12426,12427,12428,12429,12430,12420,12404,12395,12378,12352,12338,12331,12323,12324,12325,12322,12302,12303,12296,12297,12298,12299,12300,12301,12258,10809,12112,12085,12079,12061,12024,11933,11915,11869,11742,11741,11740,11739,11738,11737,11736,11735,11734,11733,11732,11731,11730,11729,11728,11727,11726,11725,11724,11723,11588,11469,11401,11381,11379,11377,11375,11372,11369,11367,11362,11361,11359,11357,11355,11353,11351,11349,11347,11345,11343,11341,11339,11337,11335,11333,11330,11329,11327,11325,11323,11321,11319,11317,11315,11313,11311,11003,11000,10997,10995,10993,10991,10989,10987,10985,10983,10981,10979,10977,10975,10973,10971,10969,10967,10965,10963,10961,10866,10817,10815,10813,10807,10805,10803,10801,10799,10797,10741,10739,10737,10735,10733,10760,10752,10710,10708,10706,10704,10702,10700,10698,10696,10694,10692,10690,10687,10685,10683,10681,10679,10675,10673,10658,10656,10654,10653";
                var mallIdList = mallIdsStr.Split(new string[] { "," }, StringSplitOptions.None);
                if (mallIdList != null && mallIdList.Length > 0)
                {
                    foreach (var mallIdString in mallIdList)
                    {
                        var mallId = Convert.ToInt64(mallIdString);
                        if (mallId > 0)
                        {
                            await SetMemberCardMeByMallId(mallId, cardName);
                        }
                    }
                }
                return "团购会员卡等级成功";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        #endregion



        #region 分账相关



        /// <summary>
        /// 是否开通分账渠道
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static async Task<bool> CheckMallBusinessCirclePayChannelEnabled(long mallId)
        {
            return await PayService.CheckMallBusinessCirclePayChannelEnabled(mallId);
        }

        /// <summary>
        /// 获取商场平台支付渠道账号
        /// </summary>
        /// <returns></returns>
        public static async Task<List<MallPlatformPayAccountModel>> GetMallPlatformChannelPayAccountList(long mallId)
        {
            return await PayService.GetMallPlatformChannelPayAccountList(mallId);
        }

        #endregion


    }
}
