using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using Mc.MemberPro.MP.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RefreshData.Flush
{
    public class SkuFlush
    {
        #region 初始化
        private readonly MemberPlusConfigRepo memberPlusConfigRepo;
        private readonly PriceSpecRepo priceSpecRepo;

        private readonly CardLevelRepo cardLevelRepo;
        private readonly RedeemCodeRepo redeemCodeRepo;
        private readonly RedeemCodeDetailRepo redeemCodeDetailRepo;
        private readonly SaleCountLimitsRecordRepo saleCountLimitsRecordRepo;
        private readonly OrderRepo orderRepo;
        private readonly MemberPlusRepo memberPlusRepo;
        private readonly MemberPlusPrivilegeRepo memberPlusPrivilegeRepo;


        public static Log log;

        public SkuFlush(MemberPlusConfigRepo memberPlusConfigRepo, PriceSpecRepo priceSpecRepo, CardLevelRepo cardLevelRepo
            , RedeemCodeRepo redeemCodeRepo, RedeemCodeDetailRepo redeemCodeDetailRepo, SaleCountLimitsRecordRepo saleCountLimitsRecordRepo
            , OrderRepo orderRepo, MemberPlusRepo memberPlusRepo, MemberPlusPrivilegeRepo memberPlusPrivilegeRepo)
        {
            this.memberPlusConfigRepo = memberPlusConfigRepo;
            this.priceSpecRepo = priceSpecRepo;
            this.cardLevelRepo = cardLevelRepo;
            this.redeemCodeRepo = redeemCodeRepo;
            this.redeemCodeDetailRepo = redeemCodeDetailRepo;
            this.saleCountLimitsRecordRepo = saleCountLimitsRecordRepo;
            this.orderRepo = orderRepo;
            this.memberPlusRepo = memberPlusRepo;
            this.memberPlusPrivilegeRepo = memberPlusPrivilegeRepo;
        }
        #endregion


        public void Start()
        {
            try
            {
                if (Init())
                {
                    DateTime beforDT = System.DateTime.Now;

                    var mallConfigs = memberPlusConfigRepo.GetListAsync(A => A.PriceSpecList != null && A.PriceSpecList.Count > 0 && A.MallID > 0).Result;

                    foreach (var mallConfig in mallConfigs)
                    {
                        //if (mallConfig.MallID != 10211)
                        //    continue;
                        log.log(">>>>>>>>>>当前商场：" + mallConfig.Title + "(" + mallConfig.MallID + ")");

                        // 1. 为该商场新增默认卡级，名称与商场配置名称一样，其它数据为默认值，返回CardLevelID
                        long CardLevelID = AddDefaultCardLevel(mallConfig).Result;

                        foreach (var priceSpec in mallConfig.PriceSpecList)
                        {
                            //2. 价格数据插入到PriceSpec表中，记录MallID,CardLevelID, OldID（原PreceSpecID），返回最新NewID
                            long newPriceSpecID = MigratePriceSpec(priceSpec, CardLevelID, mallConfig.MallID).Result;

                            #region 3. 刷新数据，MemberPlus, Order, RedeemCode, RedeemCodeDetail, SaleCountLimisRecord, MemberPlusPrivilege

                            UpdateMemberPlusData(mallConfig.MallID, CardLevelID);

                            UpdateOrderData(mallConfig.MallID, priceSpec.ID, newPriceSpecID, CardLevelID);

                            UpdateRedeemCodeData(mallConfig.MallID, priceSpec.ID, newPriceSpecID);

                            UpdateRedeemCodeDetailData(mallConfig.MallID, priceSpec.ID, newPriceSpecID);

                            UpdateSaleCountLimitsRecordData(mallConfig.MallID, priceSpec.ID, newPriceSpecID);

                            UpdateMemberPlusPrivilegeData(mallConfig.MallID, CardLevelID);

                            #endregion
                        }

                        //4. 删除商场配置表价格规格数据
                        DeleteOldPriceSpec(mallConfig.MallID);

                        log.log("===============结束===============");
                    }

                    DateTime afterDT = System.DateTime.Now;
                    TimeSpan ts = afterDT.Subtract(beforDT);
                    log.log("数据已经全部刷新,耗时：" + ts.TotalMilliseconds.ToString() + "ms");
                }
            }
            catch (Exception ex)
            {
                log.log(ex.ToString());
            }
            finally
            {
                Console.ReadLine();
            }
            Console.ReadLine();
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <returns></returns>
        public bool Init()
        {

            log = new Log(AppDomain.CurrentDomain.BaseDirectory + @"/log/Log.txt");

            Console.WriteLine("执行前，请:");
            Console.WriteLine("1.先备份数据库 ");
            Console.WriteLine("2.手动将MemberPlusConfig中PriceSpecList表中的ID改成_id, 值不变!");
            Console.WriteLine("确认完成后，输入“Y”后继续...");
            string typic = Console.ReadLine();

            if (typic.Trim().ToLower() == "y")
            {

                //string connectionString = ConfigurationManager.ConnectionStrings[nameof(DBConfigHelp.MongoDB_MP_MemberPro)].ConnectionString;
                //Console.WriteLine("连接数据库：" + connectionString + ",请确认！输入“Y”后继续...");
                //typic = Console.ReadLine();
                //if (typic.Trim().ToLower() == "y")
                //{
                //    log.log("开始刷新数据");
                //}
                return true;
            }

            return false;
        }

        #region Methods Business

        /// <summary>
        ///   为该商场新增默认卡级，名称与商场配置名称一样，其它数据为默认值，返回CardLevelID
        /// </summary>
        /// <param name="mConf"></param>
        /// <returns></returns>
        public async Task<long> AddDefaultCardLevel(MemberPlusConfig mConf)
        {
            CardLevel cardlevel = new CardLevel()
            {
                CardLevelName = mConf.Title,
                MallID = mConf.MallID,
                IsExchangeCompensate = false,

                Status = 1,
                Del = false,
                CreateTime = DateTime.Now,
                CreatorID = mConf.CreatorID,
                Creator = mConf.Creator,
                UpdateTime = DateTime.Now,
                UpdatorID = mConf.UpdatorID,
                Updator = mConf.Updator,
            };

            await cardLevelRepo.InsertAsync(cardlevel);

            log.log("新增默认卡级" + cardlevel.ID + "数据成功！");
            return cardlevel.ID;
        }

        /// <summary>
        /// 迁移价格规格
        /// </summary>
        /// <param name="oldPriceSpec"></param>
        /// <param name="cardLevelID"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<long> MigratePriceSpec(PriceSpec oldPriceSpec, long cardLevelID, long mallID)
        {
            PriceSpec priceSpec = new PriceSpec()
            {
                OriginalPrice = oldPriceSpec.OriginalPrice,
                ReferencePrice = oldPriceSpec.ReferencePrice,
                CashPrice = oldPriceSpec.CashPrice,
                BonusPrice = oldPriceSpec.BonusPrice,
                ValidDate = oldPriceSpec.ValidDate,
                PriceSpecName = oldPriceSpec.PriceSpecName,
                IsSaleOnClient = oldPriceSpec.IsSaleOnClient,
                Active_StartTime = oldPriceSpec.Active_StartTime,
                Active_EndTime = oldPriceSpec.Active_EndTime,
                Event_StartTime = oldPriceSpec.Event_StartTime,
                Event_EndTime = oldPriceSpec.Event_EndTime,
                SaleCountLimit = oldPriceSpec.SaleCountLimit,
                SaleScopeLimits = oldPriceSpec.SaleScopeLimits,
                Rank = oldPriceSpec.Rank,

                Status = oldPriceSpec.Status,
                Del = oldPriceSpec.Del,
                CreateTime = oldPriceSpec.UpdateTime,
                CreatorID = oldPriceSpec.UpdatorID,
                Creator = oldPriceSpec.Updator,
                UpdateTime = oldPriceSpec.UpdateTime,
                UpdatorID = oldPriceSpec.UpdatorID,
                Updator = oldPriceSpec.Updator,

                MallID = mallID,
                CardLevelID = cardLevelID
            };

            await priceSpecRepo.InsertAsync(priceSpec);

            log.log("迁移价格规格" + priceSpec.ID + "数据成功！");
            return priceSpec.ID;
        }

        /// <summary>
        /// 刷新MemberPlus数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="oldPriceSpecID"></param>
        /// <param name="newPriceSpecID"></param>
        public void UpdateMemberPlusData(long mallID, long newCardLevelID)
        {
            log.log("开始刷新MemberPlus数据！");

            var List = memberPlusRepo.GetListAsync(x => x.MallID == mallID).Result;

            foreach (var item in List)
            {
                memberPlusRepo.FindOneAndUpdateAsync((x => x.ID == item.ID),
                    u => u.Set(x => x.CardLevelID, newCardLevelID));

                log.log("刷新:" + item.ID + "数据成功！CardLevelID From:" + item.CardLevelID + " To " + newCardLevelID);
            }

            log.log("刷新MemberPlus数据成功！");
        }

        /// <summary>
        /// 刷新Order数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="oldPriceSpecID"></param>
        /// <param name="newPriceSpecID"></param>
        public void UpdateOrderData(long mallID, long oldPriceSpecID, long newPriceSpecID, long newCardLevelID)
        {
            log.log("开始刷新Order数据！");

            var List = orderRepo.GetListAsync(x => x.MallID == mallID && x.SkuID == oldPriceSpecID).Result;

            foreach (var item in List)
            {
                orderRepo.FindOneAndUpdateAsync((x => x.ID == item.ID),
                    u => u.Set(x => x.SkuID, newPriceSpecID).Set(x => x.CardLevelID, newCardLevelID));

                log.log("刷新:" + item.ID + "数据成功！SkuID From:" + item.SkuID + " To " + newPriceSpecID);
            }

            log.log("刷新Order数据成功！");
        }

        /// <summary>
        /// 刷新RedeemCode数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="oldPriceSpecID"></param>
        /// <param name="newPriceSpecID"></param>
        public void UpdateRedeemCodeData(long mallID, long oldPriceSpecID, long newPriceSpecID)
        {
            log.log("开始刷新RedeemCode数据！");

            var List = redeemCodeRepo.GetListAsync(x => x.MallID == mallID && x.SkuID == oldPriceSpecID).Result;

            foreach (var item in List)
            {
                redeemCodeRepo.FindOneAndUpdateAsync((x => x.ID == item.ID),
                    u => u.Set(x => x.SkuID, newPriceSpecID));

                log.log("刷新:" + item.ID + "数据成功！SkuID From:" + item.SkuID + " To " + newPriceSpecID);
            }

            log.log("刷新RedeemCode数据成功！");
        }

        /// <summary>
        /// 刷新RedeemCodeDetail数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="oldPriceSpecID"></param>
        /// <param name="newPriceSpecID"></param>
        public void UpdateRedeemCodeDetailData(long mallID, long oldPriceSpecID, long newPriceSpecID)
        {
            log.log("开始刷新RedeemCodeDetail数据！");

            var List = redeemCodeDetailRepo.GetListAsync(x => x.MallID == mallID && x.SkuID == oldPriceSpecID).Result;

            foreach (var item in List)
            {
                redeemCodeDetailRepo.FindOneAndUpdateAsync((x => x.ID == item.ID),
                    u => u.Set(x => x.SkuID, newPriceSpecID));

                log.log("刷新:" + item.ID + "数据成功！SkuID From:" + item.SkuID + " To " + newPriceSpecID);
            }

            log.log("刷新RedeemCodeDetail数据成功！");
        }

        /// <summary>
        /// 刷新MemberPlusPrivilege数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="newCardLevelID"></param>
        public void UpdateMemberPlusPrivilegeData(long mallID, long newCardLevelID)
        {
            log.log("开始刷新MemberPlusPrivilege数据！");

            var List = memberPlusPrivilegeRepo.GetListAsync(x => x.MallID == mallID).Result;

            foreach (var item in List)
            {
                memberPlusPrivilegeRepo.FindOneAndUpdateAsync((x => x.ID == item.ID),
                    u => u.Set(x => x.SupportCardList, String.Join(",", newCardLevelID)));

                log.log("刷新:" + item.ID + "数据成功！SupportCardList From null To " + newCardLevelID);
            }

            log.log("刷新MemberPlusPrivilege数据成功！");
        }

        /// <summary>
        /// 刷新SaleCountLimitsRecord数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="oldPriceSpecID"></param>
        /// <param name="newPriceSpecID"></param>
        public void UpdateSaleCountLimitsRecordData(long mallID, long oldPriceSpecID, long newPriceSpecID)
        {

            log.log("开始刷新SaleCountLimitsRecord数据！");

            var List = saleCountLimitsRecordRepo.GetListAsync(x => x.MallID == mallID && x.SpecID == oldPriceSpecID).Result;

            foreach (var item in List)
            {
                saleCountLimitsRecordRepo.FindOneAndUpdateAsync((x => x.ID == item.ID),
                    u => u.Set(x => x.SpecID, newPriceSpecID));

                log.log("刷新:" + item.ID + "数据成功！SpecID From:" + item.SpecID + " To " + newPriceSpecID);
            }

            log.log("刷新SaleCountLimitsRecord数据成功！");
        }

        /// <summary>
        /// 删除商场配置表价格规格数据
        /// </summary>
        /// <param name="mallID"></param>
        public void DeleteOldPriceSpec(long mallID)
        {
            memberPlusConfigRepo.FindOneAndUpdateAsync((x => x.MallID == mallID),
                u => u.Set(x => x.PriceSpecList, null));

            log.log("删除商场配置表价格规格数据成功！");
        }

        #endregion
    }
}
