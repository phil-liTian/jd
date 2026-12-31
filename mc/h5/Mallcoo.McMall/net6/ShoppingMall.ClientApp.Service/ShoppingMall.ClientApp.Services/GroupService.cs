using Mall.Entity;
using Mc.Mall.Enum;
using Newtonsoft.Json.Linq;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Common;
using ShoppingMall.ClientApp.ServiceModel.Group;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Enum.PutInProduct;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingMall.ClientApp.Service
{
    /// <summary>
    /// 拼团服务
    /// </summary>
    public class GroupService
    {


        #region 拼团首页，拼团活动列表，拼团活动商品列表

        /// <summary>
        ///  拼团活动首页展示
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="getSize">获取的最大数量</param>
        /// <returns></returns>
        public ResponseModel<GroupIndexResponse> Index(long mid, int maxSize = 6)
        {
            var res = new ResponseModel<GroupIndexResponse>() { Data = new GroupIndexResponse() };

            var gSetting = GroupBusiness.GetInstance.GroupSetting(mid);

            if (gSetting != null && gSetting.IsDisplayIndex == true)
            {
                var data = GroupBusiness.GetInstance.Index(mid, maxSize);

                res.Data.IsDisplayIndex = gSetting.IsDisplayIndex;
                res.Data.Title = gSetting.Title;
                res.Data.SubTitle = gSetting.SubTitle;
                res.Data.GroupItems = data;
            }

            return res;
        }

        /// <summary>
        /// 拼团活动列表
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="perSize">每个活动最多获取的内容数量</param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public ResponseModel<GroupActivityListResponse> GetList(long mid, int perSize = 6, int pi = 1, int ps = 10)
        {
            var res = new ResponseModel<GroupActivityListResponse>() { Data = new GroupActivityListResponse() };

            var data = GroupBusiness.GetInstance.GetList(mid, perSize, pi, ps);

            res.Data.GAList = data;

            return res;
        }

        /// <summary>
        /// 拼团活动商品列表
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="id"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public ResponseModel<GroupActivityResponse> GetGAByID(long mid, long id, int pi = 1, int ps = 10)
        {
            var res = new ResponseModel<GroupActivityResponse>() { Data = new GroupActivityResponse() };

            var data = GroupBusiness.GetInstance.GetGAByID(mid, id, pi, ps);

            res.Data.GA = data;

            return res;
        }

        #endregion

        #region 商品详情页相关拼团接口

        /// <summary>
        /// 拼团订单信息汇总(包含普通拼团)，用于汇总商品SKU当前拼单中的拼团订单
        /// 一般用于商品详情页面
        /// 1.通过商品ID和规格ID获取到当前生效的拼团活动
        /// 2.根据拼团活动ID获取到当前的拼团阶梯
        /// 3.根据拼团阶梯ID 汇总当前成团的数量、正参与总人数、拟阶梯参与人数
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="pid"></param>
        /// <param name="propertyValueIds"></param>
        /// <returns></returns>
        public ResponseModel<GroupOrderSummaryResponse> GroupOrderSummary(long mid, long pid, string propertyValueIds)
        {
            ResponseModel<GroupOrderSummaryResponse> res = new ResponseModel<GroupOrderSummaryResponse>()
            {
                Data = new GroupOrderSummaryResponse()
            };

            #region 基础数据获取校验

            //获取当前生效中且有效的拼团内容
            var gItems = GroupBusiness.GetInstance.GetGItemsByPIDAndPVIDs(pid, propertyValueIds);
            if (gItems == null || gItems.Count <= 0)
            {
                return res;
            }
            var gaIDs = gItems.Select(x => x.GAID).Distinct().ToList();
            var gActivities = GroupBusiness.GetInstance.GetActiveGAByIds(gaIDs);//未上线、不公开的拼团活动，不做计算
            if (gActivities == null || gActivities.Count <= 0)
            {
                return res;
            }

            #endregion

            //根据生效时间排序活动，默认取时间最近的一个拼团活动
            var gActivity = gActivities.OrderBy(x => x.STime).FirstOrDefault();

            var gLadders = GroupBusiness.GetInstance.GetGLadderByGAID(gActivity.ID);
            var gLadderIds = gLadders.Select(x => x.ID).ToList();
            var gOrderMore = GroupBusiness.GetInstance.GetGOrderMore(pid, gLadderIds, -1);
            var gOrdersDic = gOrderMore.Item2.GroupBy(x => x.GLadderID).ToDictionary(x => x.Key);

            List<GroupLadderSModel> groupLadderList = new List<GroupLadderSModel>();
            foreach (var gLadder in gLadders)
            {
                GroupLadderSModel gLadderSModel = new GroupLadderSModel()
                {
                    GLadderID = gLadder.ID,
                    Size = gLadder.Size,

                };

                if (gOrdersDic.ContainsKey(gLadder.ID))
                {
                    var gOrdersItems = gOrdersDic[gLadder.ID];
                    gLadderSModel.GroupCount = gOrdersItems.Count();
                    gLadderSModel.JoinCount = gOrdersItems.Sum(x => x.Size) - gOrdersItems.Sum(x => x.RemainCount);
                }

                groupLadderList.Add(gLadderSModel);
            }

            var totalJoined = groupLadderList.Sum(x => x.JoinCount);

            res.Data.TotalJoined = totalJoined;
            res.Data.GAID = gActivity.ID;
            res.Data.GroupLadderList = groupLadderList;

            return res;
        }

        /// <summary>
        ///  拼团订单列表 - 按阶梯获取
        ///  通过拼团活动ID + 拼团阶梯ID + 商品ID  获取所有的拼团订单
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="pid"></param>
        /// <param name="gaID"></param>
        /// <param name="gaLadderID"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public ResponseModel<GroupOrderListByLadderResponse> GroupOrderListByLadder(long mid, long pid, long gaID, long gaLadderID, long uid = 0, int pi = 1, int ps = 10)
        {
            ResponseModel<GroupOrderListByLadderResponse> res = new ResponseModel<GroupOrderListByLadderResponse>()
            {
                Data = new GroupOrderListByLadderResponse()
            };

            #region 基础数据校验

            if (mid <= 0 || pid <= 0 || gaID <= 0 || gaLadderID <= 0)
            {
                res.Code = CodeEnum.ParameterError;
                res.Message = "请传入有效入参";
                return res;
            }

            #endregion

            var gA = GroupBusiness.GetInstance.GetGAByID(gaID);
            if (gA.IsPublic == false)
            {
                return res;//活动未开启凑团时，拼团订单不在商品详情页展示
            }

            //1.分页获取该阶梯下所有拼团订单，仅获取拼单中的拼团订单
            var getGOrderMoreRes = GroupBusiness.GetInstance.GetGOrderMore(pid, new List<long>() { gaLadderID }, pi, ps);

            //2. 获取拼团订单下所有 【未支付】和【参与成功】的参与信息
            var gOrderNos = getGOrderMoreRes.Item2.Select(x => x.GroupOrderNo).ToList();
            var gJoins = GroupBusiness.GetInstance.GetGJoinByGOrderNos(gOrderNos);
            var gJoinDic = gJoins.GroupBy(x => x.GroupOrderNo).ToDictionary(x => x.Key);

            #region 拼接结果集

            var gOrdersModel = getGOrderMoreRes.Item2.Select(x => ModelConverter.ConvertObject<GroupOrder, GroupOrderSModel>(x)).ToList();

            List<GroupOrderSModel> upPaiedList = new List<GroupOrderSModel>();//待支付
            List<GroupOrderSModel> inviteList = new List<GroupOrderSModel>();//可以邀请的
            List<GroupOrderSModel> leftList = new List<GroupOrderSModel>();//剩余的
            foreach (var gOrderItem in gOrdersModel)
            {
                if (gJoinDic.ContainsKey(gOrderItem.GroupOrderNo) == false)
                {
                    continue;
                }

                var _gJoins = gJoinDic[gOrderItem.GroupOrderNo].ToList();
                var _gJoinSModel = ModelConverter.ConvertObject<List<GroupJoin>, List<GroupJoinSModel>>(_gJoins);

                #region 当前登陆用户参团的状态

                if (uid > 0)
                {
                    var _currentUserJoin = _gJoins.FirstOrDefault(x => x.UID == uid);

                    if (_currentUserJoin != null)
                    {
                        gOrderItem.CurrentJoinType = _currentUserJoin.JoinType;
                        gOrderItem.CurrentJoinStatus = _currentUserJoin.JoinStatus;
                        gOrderItem.OrderTradeID = _currentUserJoin.OrderTradeID;
                    }
                }

                #endregion

                gOrderItem.JoinList = _gJoinSModel;

                #region 用于排序

                if (gOrderItem.CurrentJoinStatus == JoinStatus.UnPay)
                {
                    upPaiedList.Add(gOrderItem);
                }
                else if (gOrderItem.CurrentJoinStatus == JoinStatus.Success && gOrderItem.GroupOrderStatus == GroupOrderStatus.OnGrouping)
                {
                    inviteList.Add(gOrderItem);
                }
                else
                {
                    leftList.Add(gOrderItem);
                }

                #endregion
            }

            #endregion

            #region 重新排序，存在未支付的参与信息排前面
            List<GroupOrderSModel> data = new List<GroupOrderSModel>();

            data.AddRange(upPaiedList);
            data.AddRange(inviteList);
            data.AddRange(leftList);
            #endregion

            res.Data.GAID = gaID;
            res.Data.GALadderID = gaLadderID;
            res.Data.TotalCount = getGOrderMoreRes.Item1;
            res.Data.GroupOrders = data;

            return res;
        }

        /// <summary>
        /// 拼团订单明细
        /// 通过拼团订单No， 获取当前拼团订单明细
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="groupOrderID"></param>
        /// <returns></returns>
        public ResponseModel<GroupOrderDetailResponse> GroupOrderDetail(string groupOrderNo = "", long gOrderID = 0, long? uid = 0)
        {
            ResponseModel<GroupOrderDetailResponse> res = new ResponseModel<GroupOrderDetailResponse>()
            {
                Data = new GroupOrderDetailResponse()
            };

            GroupOrderSModel groupOrderSModel = GroupBusiness.GetInstance.GetGroupOrderSModel(groupOrderNo, gOrderID, true, true, uid); ;

            res.Data.groupOrderDetail = groupOrderSModel;
            return res;
        }

        /// <summary>
        /// 用于参团、开团时的阶梯和规格选择
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="pID"></param>
        /// <param name="gaID"></param>
        /// <param name="gorderID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel<GroupJoinStylesResponse> GroupJoinStyles(long mid, long pID, long gaID = 0,
            long gorderID = 0, long uid = 0)
        {
            ResponseModel<GroupJoinStylesResponse> response = new ResponseModel<GroupJoinStylesResponse>();

            #region 基础数据获取和校验

            if (pID <= 0)
            {
                response.Code = CodeEnum.Error;
                response.Message = "数据异常，请联系管理员";
                return response;
            }

            long specifiedGLadderID = 0;//指定的拼团阶梯ID，默认为0,当且仅当拼团订单ID>0时有值
            long specifiedGAID = 0;//指定的拼团活动ID，默认为0,当且仅当拼团订单ID>0时有值
            bool isLeader = true;//是否为团长，是否为开团
            if (gorderID > 0)
            {
                isLeader = false;
                var gOrder = GroupBusiness.GetInstance.GetGOrderByID(gorderID);

                specifiedGLadderID = gOrder.GLadderID;
                specifiedGAID = gOrder.GAID;
            }

            //拼团内容列表
            var gItemList = GroupBusiness.GetInstance.GetGItemsByPID(pID, specifiedGAID);

            //获取拼团活动列表
            var gaIDs = gItemList.Select(x => x.GAID).Distinct().ToList();
            var gaList = GroupBusiness.GetInstance.GetGAByIds(gaIDs);
            gaList = gaList.Where(x => x.Status == Status.Normal && x.IsOnLine && x.STime < DateTime.Now && x.ETime > DateTime.Now).ToList();
            gaIDs = gaList.Select(x => x.ID).Distinct().ToList();
            gItemList = gItemList.Where(x => gaIDs.Contains(x.GAID)).ToList();//根据有效的拼图活动过滤出有效的拼团内容

            if (gItemList.Count <= 0)
            {
                response.Code = CodeEnum.Error;
                response.Message = "当前无有效拼团活动";
                return response;
            }

            //新会员专享限制校验
            Result result = GroupBusiness.GetInstance.CheckActivityLimit(mid, uid, gaList, gorderID);
            if (result.Code != CodeEnum.Success)
            {
                response.Code = result.Code;
                response.Message = result.Message;
                return response;
            }

            //拼团阶梯列表
            var gLadderList = new List<GroupLadder>();
            if (gorderID > 0 && specifiedGAID > 0 && specifiedGLadderID > 0)
            {
                gLadderList = GroupBusiness.GetInstance.GetGLadderByGAID(specifiedGAID, specifiedGLadderID);
            }
            else
            {
                gLadderList = GroupBusiness.GetInstance.GetGLadderByGAID(gaIDs);
            }


            //拼团阶梯内容
            var gLadderIds = gLadderList.Select(x => x.ID).ToList();
            var gItemIds = gItemList.Select(x => x.ID).ToList();
            var gLadderItemList = GroupBusiness.GetInstance.GetGLadderItemsByGIDPID(gLadderIds, gItemIds);

            

            //拼团活动剩余总库存数量
            var tuple = GroupBusiness.GetInstance.GetRemainStoreCountExt(mid, pID, gaList);
            var remainTotalCount = tuple.Item1;
            List<PutInProduct> putInProducts = tuple.Item2.ToList();
            //商品信息
            ProductBModel productBModel = ProductBusiness.GetInstance.GetProduct(mid, pID, uid, putInProducts);

            //规格信息
            List<SkuBModel> skuBModelList = ProductBusiness.GetInstance.GetSkuList(mid, pID, productBModel.HasQtyLimit, productBModel.QtyLimit);

            // 获取拼团价格以及限购数量 
            GetGroupStore(mid, skuBModelList, gItemList, productBModel.QtyLimit,productBModel.StartNum);
            #endregion

            #region 拼团及价格信息

            var gItemDic = gItemList.GroupBy(x => x.PropertyValueIds).ToDictionary(x => x.Key);//根据商品的规格ID排序

            List<GroupJoinStyle> gJoinStyleList = new List<GroupJoinStyle>();
            List<long> propertyIds = new List<long>();
            foreach (var gItems in gItemDic)
            {
                propertyIds.AddRange(gItems.Key.Split(',').Select(x => Convert.ToInt64(x)).ToList());

                var _gitem = gItems.Value.OrderByDescending(x => x.Rank).FirstOrDefault();//默认取排序值最高的一个配团内容

                var sku = skuBModelList.FirstOrDefault(x => x.PropertyValueIds == _gitem.PropertyValueIds);

                #region 计算限购
                //remainTotalCount 表示在假设拼团全部成团的情况下，剩余还可以购买的数据;
                var qtyLimit = remainTotalCount[_gitem.GAID] > sku.QtyLimit ? sku.QtyLimit : remainTotalCount[_gitem.GAID];
                if (isLeader == false)
                {
                    qtyLimit = remainTotalCount[_gitem.GAID] + 1 > sku.QtyLimit ? sku.QtyLimit : remainTotalCount[_gitem.GAID] + 1;
                }
                #endregion

                GroupJoinStyle groupJoinStyle = new GroupJoinStyle()
                {
                    GAID = _gitem.GAID,
                    ProductID = _gitem.ItemID,
                    PropertyValueIds = _gitem.PropertyValueIds,
                    StoreCount = sku.StoreCount,
                    QtyLimit = qtyLimit,
                    IsDefault = false//默认第一个
                };

                #region 获取规格的拼团价格信息
                var ga = gaList.FirstOrDefault(x => x.ID == _gitem.GAID);
                var gLadders = gLadderList.Where(x => x.GAID == _gitem.GAID).ToList();
                GLItemType gItemType = ga.IsParentDisCount && isLeader ? GLItemType.LearderPrice : GLItemType.GroupPrice;
                var gLadderItems = gLadderItemList.Where(x => x.GItemID == _gitem.ID && x.GLItemType == gItemType);

                List<GroupJoinPrice> groupJoinPriceList = new List<GroupJoinPrice>();
                foreach (var gLadder in gLadders)
                {
                    var gLadderItem = gLadderItems.FirstOrDefault(x => x.GLadderID == gLadder.ID);

                    GroupJoinPrice GroupJoinPrice = new GroupJoinPrice()
                    {
                        GLadderID = gLadder.ID,
                        Size = gLadder.Size,
                        Price = gLadderItem.Price,
                        Point = gLadderItem.Points,
                        GLItemType = gItemType
                    };

                    groupJoinPriceList.Add(GroupJoinPrice);
                }

                groupJoinStyle.GroupJoinPrices = groupJoinPriceList;

                #endregion


                gJoinStyleList.Add(groupJoinStyle);

            }

            #region 设置默认值

            if (gaID > 0 && gJoinStyleList != null && gJoinStyleList.Count > 0)
            {
                var specified = gJoinStyleList.FirstOrDefault(x => x.GAID == gaID);
                if (specified != null)
                {
                    specified.IsDefault = true;
                }
            }

            var exsitDefault = gJoinStyleList.Exists(x => x.IsDefault);
            if (exsitDefault == false && gJoinStyleList != null && gJoinStyleList.Count > 0)
            {
                gJoinStyleList.FirstOrDefault().IsDefault = true;
            }

            #endregion

            #endregion

            #region 商品属性，仅返回有拼团信息的属性

            List<PropertyValueBModel> properyList = ProductBusiness.GetInstance.GetPropertyAndValueList(pID, propertyIds.Distinct().ToList());
            var propertyValueList = properyList.Select(x => ModelConverter.ConvertObject<PropertyValueBModel, PropertyValueSModel>(x)).ToList();

            #endregion
         

            GroupJoinStylesResponse resData = new GroupJoinStylesResponse()
            {
                ProductID = pID,
                GroupJoinStyleList = gJoinStyleList,
                PropertyValueList = propertyValueList
            };
            response.Data = resData;
            return response;
        }

        /// <summary>
        /// 获取拼团库存以及限购数量
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="skuBModelList"></param>
        /// <param name="gItemList"></param>
        /// <param name="qtyLimit"></param>
        /// <param name="startNum"></param>
        private void GetGroupStore(long mid, List<SkuBModel> skuBModelList, List<GroupItems> gItemList, int qtyLimit,int startNum)
        {
            if(gItemList==null || gItemList.Count == 0)
            {
                return;
            }
            var gIDs = gItemList.Select(x => x.GAID).Distinct().ToList();
            var skuIds = gItemList.Select(x => x.PropertyValueIds).ToList();

            var productIDs = gItemList.Where(x => x.ItemType == GroupItemType.Goods).Select(t => t.ItemID);
            var putInIds = gItemList.Where(o => o.PutInId != 0).Select(o => o.PutInId).ToList();
            var putInProducts = PutInProductBusiness.GetInstance.GetPutInProducts(mid, putInIds, PutTypeEnum.Group);
            foreach (var item in skuBModelList)
            {
               var gItem= gItemList.FirstOrDefault(x => x.PropertyValueIds == item.PropertyValueIds);
                if (gItem == null) { continue; }
                var putIn = putInProducts.FirstOrDefault(x => x.ID == gItem.PutInId);
                if (putIn == null) { continue; }
                item.StoreCount = putIn.StoreOverCount;
                if (startNum > 1 && item.StoreCount<startNum) {
                    item.StoreCount = 0;
                }
                item.QtyLimit = qtyLimit < putIn.StoreOverCount ? qtyLimit : putIn.StoreOverCount;
            }
        }


        #endregion

        #region 拼团确认接口

        /// <summary>
        /// 拼团参团、建团确认页面
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <param name="productId"></param>
        /// <param name="propertyValueIds"></param>
        /// <param name="quantity"></param>
        /// <param name="gaID"></param>
        /// <param name="gOrderID"></param>
        /// <param name="addrId"></param>
        /// <param name="backupfield1"></param>
        /// <param name="backupfield2"></param>
        /// <returns></returns>
        public ResponseModel<OrderConfirmResponse> GroupOrderConfirm(long uid, long mallId, long productId
            , string propertyValueIds, int quantity, long gaID, long gLadderID, long gOrderID, long? addrId = null, string backupfield1 = null, string backupfield2 = null
            , string distributerNo = null, long daid = 0)
        {
            ///data ：商品信息集合
            ///data2：用户收货地址
            ///data3：商品与运费模板集合键值对
            ///data4：是否为自提商品
            ResponseModel<OrderConfirmResponse> response = new ResponseModel<OrderConfirmResponse>();
            if (gaID <= 0 || gLadderID <= 0)
            {
                response.Code = CodeEnum.ParameterError;
                response.Message = "请正确选择拼团活动和拼团阶梯";
                return response;
            }
            var result = OrderBusiness.GetInstance.GetProduceListForOrderConfirm(uid, mallId, "", productId, propertyValueIds, quantity, addrId, backupfield1, backupfield2, distributerNo, daid);
            if (result.Code != CodeEnum.Success)
            {
                response.Code = result.Code;
                response.Message = result.Message;
                return response;
            }
            OrderConfirmResponse orderConfirmModel = new OrderConfirmResponse();
            orderConfirmModel.OrderPromotionSModelList = new List<PromotionItemModel>();
            orderConfirmModel.OrderConfirmProductList = result.Data.Select(x => BusinessModelHelper.ConvertToOrderConfirmProductSModel(x)).ToList();

            #region 获取该商品对应的渠道名称,商户名称
            //获取该商品对应的商户数据
            List<long> shopids = orderConfirmModel.OrderConfirmProductList.Select(x => x.ShopID).ToList();
            List<Shop> shopList = ShopBusiness.GetInstance.GetListByIds(shopids, mallId);
            //获取该商品对应的渠道数据
            List<long> channelids = orderConfirmModel.OrderConfirmProductList.Select(x => x.ChannelID).ToList();
            List<ProductChannel> channelList = new List<ProductChannel>();
            using (UnitOfWork work = new UnitOfWork())
            {
                channelList = work.ProductChannelRep.GetListByIds(channelids);
            }

            foreach (var p in orderConfirmModel.OrderConfirmProductList)
            {
                Shop shop_B = shopList.FirstOrDefault(x => x.ID == p.ShopID);
                p.ShopName = shop_B?.Name;

                List<ProductChannel> channelList_B = channelList.Where(x => x.ID == p.ChannelID).ToList();
                if (channelList_B != null && channelList_B.Count > 0)
                {
                    p.ChannelName = channelList_B[0].Name;
                }

            }

            #endregion

            orderConfirmModel.UserAddressModel = ModelConverter.ConvertObject<UserAddress, OrderConfirmUserAddressSModel>(result.Data2);
            orderConfirmModel.OrderConfirmDeliverList = BusinessModelHelper.ConvertToListWithOrderConfirmDeliverAllSModel(result.Data3);
            orderConfirmModel.OrderConfirmJudgeSModel = ModelConverter.ConvertObject<OrderConfirmJudgeBModel, OrderConfirmJudgeSModel>(result.Data4);
            orderConfirmModel.Source = 2; //订单来源,不支持购物车过来

            #region 补充最新拼团价价信息
            var groupPriceInfo = GroupBusiness.GetInstance.GetGroupPriceInfo(productId, propertyValueIds, gaID, gLadderID, gOrderID, null, uid);
            if (groupPriceInfo.Code != CodeEnum.Success)
            {
                response.Code = groupPriceInfo.Code;
                response.Message = groupPriceInfo.Message;
                return response;
            }
            if (groupPriceInfo.Data != null)
            {
                var targetModel = orderConfirmModel.OrderConfirmProductList.FirstOrDefault();
                //拼团时时，无划线价格
                targetModel.ProductSpecPrice = groupPriceInfo.Data.Price;
                targetModel.ProductSpecBonus = groupPriceInfo.Data.Points;

                // 设置拼团价,拼团时，划线价不变
                targetModel.ProductSpecPrice2 = groupPriceInfo.Data.Price;
                targetModel.ProductSpecBonus2 = groupPriceInfo.Data.Points;
            }
            #endregion

            #region 最后计算物流价格（要包含秒杀等优惠）
            Result<Dictionary<string, List<OrderConfirmDeliverBModel>>> CalculateFreightRes = OrderBusiness.GetInstance.CalculateFreightForPromition(result, orderConfirmModel);
            orderConfirmModel.OrderConfirmDeliverList = BusinessModelHelper.ConvertToListWithOrderConfirmDeliverAllSModel(CalculateFreightRes.Data);
            #endregion

            #region 商场基配置(友情提示文案)
            var config = MallConfigBusiness.GetInstance.GetByMallID(mallId) ?? new ShoppingMall.Entity.MallConfig();
            orderConfirmModel.ReminderText = config.ReminderText;
            #endregion
            OrderService.GetInstance.HandleVirtualInfo(orderConfirmModel, result.Data, uid, mallId);
            response.Code = result.Code;
            response.Message = result.Message;
            response.Data = orderConfirmModel;
            return response;
        }

        /// <summary>
        /// 拼团订单提交
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <param name="completePay_Url"></param>
        /// <param name="pay_ExpireMintues"></param>
        /// <returns></returns>
        public ResponseModel<OrderSubmitInfoSModel> GroupOrderSubmit(OrderSubmitRequest request, long uid, long mallId, string completePay_Url, int pay_ExpireMintues)
        {
            ResponseModel<OrderSubmitInfoSModel> response = new ResponseModel<OrderSubmitInfoSModel>();
            List<OrderProductSModel> productModelList = new List<OrderProductSModel>();

            #region 商品信息处理
            try
            {
                JArray jArray = JArray.Parse(request.itemsStr);
                foreach (var jToken in jArray)
                {
                    productModelList.Add(ModelUtil.GetOrderProductSModel(jToken));
                }

                if (productModelList.Count != 1)
                {
                    response.Code = CodeEnum.ParameterError;
                    response.Message = "参数异常";//拼团仅支持一个商品
                    return response;
                }
            }
            catch
            {
                response.Code = CodeEnum.Error;
                response.Message = "选购商品信息错误";
                return response;
            }
            #endregion

            #region 传输数据GUID验证

            if (string.IsNullOrWhiteSpace(request.guid))
            {
                response.Code = CodeEnum.Error;
                response.Message = "传输数据错误";
                return response;
            }

            #endregion

            #region 商品配置的会员权限检查 
            OrderProductSModel productModel = productModelList.FirstOrDefault();

            ResponseModel<bool> checkVipRightsResponse = OrderBusiness.GetInstance.CheckVipRights(uid, productModel.ProductID, mallId);
            if (checkVipRightsResponse.Code != CodeEnum.Success)
            {
                response.Code = checkVipRightsResponse.Code;
                response.Message = checkVipRightsResponse.Message;
                return response;
            }
            #endregion

            #region 初始化拼团订单数据,锁定剩余可参与人数库存

            var user = UserBusiness.GetInstance.GetByUID(uid, mallId);

            var joinOrderRes = GroupBusiness.GetInstance.JoinGroup(mallId, productModel.ProductID, productModel.ProductName, productModel.Quantity, productModel.GAID, productModel.GLadderID, productModel.GOrderID, uid, user.NickName, user.Mobile, user.Avatar);

            if (joinOrderRes.Code != CodeEnum.Success || joinOrderRes.Data == null)
            {
                response.Code = joinOrderRes.Code;
                response.Message = joinOrderRes.Message;
                return response;
            }
            var groupOrderNo = joinOrderRes.Data.Item1.GroupOrderNo;
            //标记为开团还是参团
            var joinType = productModel.GOrderID > 0 ? JoinType.Member : JoinType.Owner;

            #endregion

            #region 订单传入实体赋值
            OrderSubmitSModel requestModel = new OrderSubmitSModel()
            {
                UserID = uid,
                UserName = user.NickName,
                Mobile = user.Mobile,
                OrderType = OrderType.Group,//标记为拼团订单
                MallID = mallId,
                AddrId = request.addrId,
                Guid = request.guid,
                IdentityName = request.identityName,
                IdentityNo = request.identityNo,
                ProductModelList = productModelList,
                CompletePay_Url = completePay_Url,
                Pay_ExpireMintues = pay_ExpireMintues,
                DataSource = request.dataSource,
                RechargeMobile = request.RechargeMobile,
                UseBonus=request.UseBonus
            };
            #endregion

            #region 拼团订单提交，失败时需要回滚拼团订单数据

            var submitResult = OrderBusiness.GetInstance.OrderSubmit(requestModel);

            if (submitResult.Code != CodeEnum.Success)
            {
                #region 订单提交失败,老团：需要回滚剩余可参团人数;新团：需要关闭

                GroupBusiness.GetInstance.ResetGroupOrder(groupOrderNo, GroupOrderStatus.SystemClose);

                #endregion
            }
            else
            {
                var order = submitResult.Data.Order;

                #region 添加一条拼团参与数据,纯积分支付时，参与状态直接为成功；带金额支付时，需要由支付回调修改状态为成功

                GroupJoin groupJoin = new GroupJoin()
                {
                    GroupOrderNo = groupOrderNo,
                    OrderTradeID = order.OrderTradeID,
                    OrderNo = order.OrderNo,
                    GAID = productModel.GAID,
                    UID = uid,
                    UName = user.NickName,
                    Avator = user.Avatar,
                    JoinType = joinType,
                    JoinStatus = submitResult.Data.OrderTrade.TotalAmount <= 0 ? JoinStatus.Success : JoinStatus.UnPay,
                    Quantity = productModel.Quantity,
                    PropertyValueIds = productModel.PropertyValueIds,
                    LimitType = joinOrderRes.Data.Item2.LimitType
                };

                GroupBusiness.GetInstance.AddOneGroupJoin(groupJoin);

                #endregion

                #region 开团(参团不修改)时， 纯积分支付需要修改拼团订单状态为未开团 => 拼团中：带金额支付，走支付回调中修改
                //老团的订单状态交由后台任务处理
                var isOnlyBonusCreate = false;
                if (productModel.GOrderID <= 0 && submitResult.Data.OrderTrade.TotalAmount <= 0)
                {
                    isOnlyBonusCreate = true; //是团长建团，且纯积分支付
                }

                GroupBusiness.GetInstance.UpdateGroupOrder(groupOrderNo, order.ShopID, isOnlyBonusCreate);
                #endregion
            }

            #endregion

            response.Code = submitResult.Code;
            response.Message = submitResult.Message;
            response.Data = BusinessModelHelper.ConvertToOrderSubmitInfoSModel(submitResult.Data.OrderTrade);
            return response;
        }
        #endregion
    }
}
