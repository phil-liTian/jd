using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Entity.Task;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Service.Repository.Mongo.Task;

namespace ShoppingMallService.Business.Other
{
    /// <summary>
    /// 抽佣Business
    /// </summary>
    public class BrokerageShareBusiness
    {

        #region GetInstance
        private static Lazy<BrokerageShareBusiness> lazy = new Lazy<BrokerageShareBusiness>(() => { return new BrokerageShareBusiness(); });
        private BrokerageShareBusiness() { }
        public static BrokerageShareBusiness GetInstance => lazy.Value;
        #endregion

        #region Init
        /// <summary>
        /// 佣金分账任务表 仓储实例
        /// </summary>
        private BrokerageShareTaskRepository brokerageShareTaskRep => RepositoryContainer.Resolve<BrokerageShareTaskRepository>();

        /// <summary>
        /// 平台佣金配置表 仓储
        /// </summary>
        private PlatformBrokerageConfigRepository platformBrokerageConfigRep => RepositoryContainer.Resolve<PlatformBrokerageConfigRepository>();

        /// <summary>
        /// 商场配置表 仓储
        /// </summary>
        private MallConfigRepository mallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();

        /// <summary>
        /// 电商 商户配置表 仓储
        /// </summary>
        private ShopShowConfigRepository shopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        /// <summary>
        /// 订单明细扩展表 仓储实例
        /// </summary>
        private OrderDetailExpandRepository orderDetailExpandRep => RepositoryContainer.Resolve<OrderDetailExpandRepository>();
        #endregion


        #region 添加分账任务
        /// <summary>
        /// 添加标准分账任务
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="orderID">订单ID</param>
        /// <param name="productChannelID">商品渠道ID</param>
        /// <param name="orderDetailList"></param>
        public void AddShareTask(long mallID, long shopID, long orderID, long productChannelID, List<OrderDetail> orderDetailList)
        {
            //商场配置
            MallConfig mallConfig = mallConfigRep.GetByMallID(mallID);
            if (mallConfig == null || !mallConfig.IsOpenRebate)
            {
                return;
            }

            List<ShareTeam> shareTeamList = new List<ShareTeam>(2);

            #region 平台分账
            HandlePlatformShareTeam(mallID, shopID, productChannelID, 1, mallConfig, shareTeamList);
            #endregion

            #region 商场分账
            if (mallConfig.SupportMallBrokerage)
            {
                ShopShowConfig shopConfig = shopShowConfigRep.GetShopConfigByShopID(mallID, shopID);
                if (shopConfig.MallBrokerageScale > 0)
                {
                    shareTeamList.Add(GetShareTeamEntity(2, mallConfig.MallBrokerageAccount, shopConfig.MallBrokerageScale));
                }
            }
            #endregion

            //集团渠道抽佣
            HandleGroupPlatformShareTeam(productChannelID, 2, mallConfig, shareTeamList);
        

            #region 如果需要进行分账，则保存对应分账任务
            BrokerageShareTask task = SaveShareTask(mallID, shopID, orderID, shareTeamList);
            #endregion

            //保存分账对应订单明细扩展信息
            SaveDetailExpand(task, orderDetailList);
        }

        /// <summary>
        /// 集团渠道抽佣
        /// </summary>
        /// <param name="productChannelID"></param>
        /// <param name="shareType"></param>
        /// <param name="mallConfig"></param>
        /// <param name="shareTeamList"></param>
        private void HandleGroupPlatformShareTeam(long productChannelID, int shareType, MallConfig mallConfig, List<ShareTeam> shareTeamList)
        {
            PlatformBrokerageConfig platformConfig = platformBrokerageConfigRep.GetByChannel(mallConfig.GroupID, mallConfig.MallID, productChannelID);
            if (platformConfig == null || platformConfig.BrokerageScale <= 0 )
            {
                return;
            }
            shareTeamList.Add(GetShareTeamEntity(shareType, mallConfig.MallBrokerageMerchant, platformConfig.BrokerageScale));
        }

        /// <summary>
        /// 添加VOP分账任务
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="orderID">订单ID</param>
        /// <param name="productChannelID">商品渠道ID</param>
        /// <param name="orderDetailList"></param>
        public void AddVopShareTask(long mallID, long shopID, long orderID, long productChannelID, List<OrderDetail> orderDetailList)
        {
            //商场配置
            MallConfig mallConfig = mallConfigRep.GetByMallID(mallID);
            if (mallConfig == null || !mallConfig.IsOpenRebate)
            {
                return;
            }

            List<ShareTeam> shareTeamList = new List<ShareTeam>(2);

            #region 平台分账（VOP没有Shop）
            PlatformBrokerageConfig platformConfig = platformBrokerageConfigRep.GetByShopAndChannel(mallID, 0, productChannelID);
            if (platformConfig == null || platformConfig.BrokerageScale <= 0)
            {
                return;
            }
            shareTeamList.Add(GetShareTeamEntity(3, mallConfig.MallBrokerageAccount, platformConfig.BrokerageScale));
            #endregion

            #region 如果需要进行分账，则保存对应分账任务
            BrokerageShareTask task = SaveShareTask(mallID, shopID, orderID, shareTeamList);
            #endregion

            //保存分账对应订单明细扩展信息
            SaveDetailExpand(task, orderDetailList);
        }

        /// <summary>
        /// 获取分销方实体
        /// </summary>
        /// <param name="shareType"></param>
        /// <param name="shareAccount"></param>
        /// <param name="shareRate"></param>
        /// <returns></returns>
        private static ShareTeam GetShareTeamEntity(int shareType, string shareAccount, double shareRate)
        {
            return new ShareTeam()
            {
                TeamStatus = 1,
                ShareType = shareType,
                ShareAccount = shareAccount,
                ShareRate = shareRate
            };
        }

        /// <summary>
        /// 保存分账任务
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="orderID"></param>
        /// <param name="shareTeamList"></param>
        private BrokerageShareTask SaveShareTask(long mallID, long shopID, long orderID, List<ShareTeam> shareTeamList)
        {
            if (shareTeamList == null || shareTeamList.Count == 0)
            {
                return null;
            }

            //保存分账任务
            BrokerageShareTask task = new BrokerageShareTask()
            {
                MallID = mallID,
                ShopID = shopID,
                OrderID = orderID,
                ShareStatus = 1,
                ShareTeamList = shareTeamList,
                Desc = "支付完成",
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now
            };

            //任务表有OrderID字段的唯一索引，用来防重
            brokerageShareTaskRep.Add(task);
            return task;
        }

        /// <summary>
        /// 保存其对应的订单明细扩展信息
        /// </summary>
        /// <param name="task"></param>
        /// <param name="orderDetailList"></param>
        private void SaveDetailExpand(BrokerageShareTask task, List<OrderDetail> orderDetailList)
        {
            if (task == null || orderDetailList.Count == 0)
            {
                return;
            }

            //获取明细对应的扩展信息，没有则新增，有则修改
            List<OrderDetailExpand> detailExpandList = orderDetailExpandRep.GetListByODIds(orderDetailList.Select(x => x.ID));

            foreach (OrderDetail orderDetail in orderDetailList)
            {
                OrderDetailExpand detailExpand = detailExpandList.FirstOrDefault(x => x.OrderDetailID == orderDetail.ID);
                if (detailExpand == null)
                {
                    detailExpand = new OrderDetailExpand()
                    {
                        MallID = orderDetail.MallID,
                        OrderID = orderDetail.OrderID,
                        OrderDetailID = orderDetail.ID,
                        IsBrokerageShare = true
                    };
                    detailExpand.CreateTime = detailExpand.UpdateTime = DateTime.Now;

                    //处理分账相关信息
                    HandleShare(task, detailExpand);
                    orderDetailExpandRep.Add(detailExpand);
                }
                else
                {
                    //处理分账相关信息
                    HandleShare(task, detailExpand);
                    orderDetailExpandRep.UpdateBrokerageScale(detailExpand.ID, detailExpand.IsBrokerageShare, detailExpand.MBScale, detailExpand.PBScale);
                }
            }
        }

        /// <summary>
        /// 处理分账相关信息
        /// </summary>
        /// <param name="task"></param>
        /// <param name="detailExpand"></param>
        private static void HandleShare(BrokerageShareTask task, OrderDetailExpand detailExpand)
        {
            if (task.ShareTeamList == null || task.ShareTeamList.Count == 0)
            {
                return;
            }
            //商场抽佣
            ShareTeam shareTeamMall = task.ShareTeamList.FirstOrDefault(x => x.ShareType == 2);
            if (shareTeamMall != null)
            {
                detailExpand.MBScale = shareTeamMall.ShareRate;
            }

            //平台抽佣
            List<int> shareType = new List<int>() { 1, 3 };
            ShareTeam shareTeamPlatform = task.ShareTeamList.FirstOrDefault(x => shareType.Contains(x.ShareType));
            if (shareTeamPlatform != null)
            {
                detailExpand.PBScale = shareTeamPlatform.ShareRate;
            }
        }

        /// <summary>
        /// 处理平台分账
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="productChannelID"></param>
        /// <param name="shareType"></param>
        /// <param name="mallConfig"></param>
        /// <param name="shareTeamList"></param>
        private void HandlePlatformShareTeam(long mallID, long shopID, long productChannelID, int shareType, MallConfig mallConfig, List<ShareTeam> shareTeamList)
        {
            PlatformBrokerageConfig platformConfig = platformBrokerageConfigRep.GetByShopAndChannel(mallID, shopID, productChannelID);
            if (platformConfig == null || platformConfig.BrokerageScale <= 0 || platformConfig.GroupID > 0)
            {
                return;
            }

            string platformAccount = mallConfig.PlatformAccount.HasValue ? mallConfig.PlatformAccount.ToString() : "";
            shareTeamList.Add(GetShareTeamEntity(shareType, platformAccount, platformConfig.BrokerageScale));
        }

        #endregion
    }
}
