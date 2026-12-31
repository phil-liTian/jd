using MallCoo.Framework.MongoDB;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Record;
using ShoppingMall.Enum;
using ShoppingMall.Enum.other;
using ShoppingMall.General.GeneralRepository;
using ShoppingMall.General.GeneralService;
using ShoppingMall.General.ProductSync.Model;
using ShoppingMall.Repository;
using ShoppingMall.Repository.Mongo;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingMall.General
{
    /// <summary>
    /// JD商品同步到各个商场
    /// </summary>
    public class SkuSyncBusiness
    {
        //private ShoppingMall.Repository.EFContext context;

        #region GetInstance
        private static Lazy<SkuSyncBusiness> _lazy = new Lazy<SkuSyncBusiness>(() => { return new SkuSyncBusiness(); });
        public static SkuSyncBusiness GetInstance
        {
            get { return _lazy.Value; }
        }
        private SkuSyncBusiness()
        {
            //this.context = new ShoppingMall.Repository.EFContext();
        }
        #endregion

        #region Repository Init

        MallConfigGeneralRepository MallConfigRep
        {
            get { return RepositoryContainer.Resolve<MallConfigGeneralRepository>(); }
        }

        /// <summary>
        /// 商品同步配置
        /// </summary>
        ProductSyncConfigRepository productSyncConfigRep => RepositoryContainer.Resolve<ProductSyncConfigRepository>();

        /// <summary>
        /// 商品分组 仓储
        /// </summary>
        CustomerCategoryGeneralRepository CustomerCategoryRep
        {
            get { return RepositoryContainer.Resolve<CustomerCategoryGeneralRepository>(); }
        }

        ProductCategoryMapGeneralRepository ProductCategoryMapRep
        {
            get { return RepositoryContainer.Resolve<ProductCategoryMapGeneralRepository>(); }
        }

        /// <summary>
        /// 精选商品 仓储
        /// </summary>
        public class ProductChosenRepository : ShoppingMallBaseRepository_Mongo<ProductChosen, long> { }
        ProductChosenRepository ProductChosenRep
        {
            get { return RepositoryContainer.Resolve<ProductChosenRepository>(); }
        }

        /// <summary>
        /// 图片 仓储
        /// </summary>
        public class PriceScaleRecordRepository : ShoppingMallBaseRepository_Mongo<PriceScaleRecord, string> { }
        PriceScaleRecordRepository PriceScaleRecordRep
        {
            get { return RepositoryContainer.Resolve<PriceScaleRecordRepository>(); }
        }

        private PlatformBrokerageGeneralRepository platformBrokerageGeneralRep => RepositoryContainer.Resolve<PlatformBrokerageGeneralRepository>();

        #endregion

        #region 公共库 商品 新增/编辑 与各个商场之间的数据同步

        /// <summary>
        /// 获取 所有使用积分商城的商场信息
        /// </summary>
        /// <param name="mConfig">指定的某个商场</param>
        /// <returns></returns>
        private List<MallConfig> GetUsePCLMallConfig(MallConfig mConfig = null)
        {
            List<MallConfig> mallConfigList = null;
            if (mConfig == null)
            {
                mallConfigList = MallConfigRep.GetList(x => x.IsPointMall && x.IsUsePCL);
            }
            else
            {
                if (mConfig.IsUsePCL)
                {
                    mallConfigList = new List<MallConfig>() { mConfig };
                }
            }

            return mallConfigList;
        }


        /// <summary>
        /// 需要指定商场同步的第三方渠道类别集合
        /// </summary>
        public List<ProductSource3TP> AppointMall3TPList => new List<ProductSource3TP>() { ProductSource3TP.XKCUN, ProductSource3TP.JDVOP, ProductSource3TP.JDInternational, ProductSource3TP.JDWorldwide };

        /// <summary>
        /// 公共商品 新增/编辑 与各个商场之间的数据同步
        /// </summary>
        /// <param name="product">公共商品实体</param>
        /// <param name="mConfig">指定处理某个商场的公共商品库数据</param>
        /// <param name="specExpensesUpdateDic">此公共商品的每个规格是否修改（key：规格ID，value：是否修改（true：已修改））</param>
        public void ConductPublicProduct(Product product, MallConfig mConfig = null, Dictionary<long, bool> specExpensesUpdateDic = null)
        {
            //仅限公共商品做同步
            if (product.ProductSource != Enum.ProductSource.PublicProduct) { return; }

            //List<MallConfig> mallConfigList = new List<MallConfig>();
            //if (!AppointMall3TPList.Contains(product.ProductSource3TP))
            //{
            //    //获取所有使用积分商城的商场信息
            //    mallConfigList = GetUsePCLMallConfig(mConfig);
            //}
            //else
            //{
            //    mallConfigList = GetUsePCLMallConfig(product.ProductSource3TP);
            //}
            //将所有商场的可用
            List<MallConfig> mallConfigList = GetUsePCLMallConfig(product.ProductSource3TP);


            using (Repository.EFContext efContext = new Repository.EFContext())
            {
                #region 循环 处理 每个商场中跟 此公共商品 相关的数据
                foreach (var mallConfig in mallConfigList)
                {
                    //商场对应的价格体系处理
                    ProductSpecExpenses defaultSpecExpenses = ConductProductSpecExpenses(mallConfig, product, specExpensesUpdateDic, efContext);

                    //商场的 该公共商品 与自己的商品分类的对应关系梳理
                    ConductProductCategoryMap(product.ID, mallConfig);

                    //精选商品信息同步
                    ConductProductChosen(mallConfig.MallID, product, defaultSpecExpenses);
                }

                #endregion
            }
        }

        /// <summary>
        /// 获取需要同步的商场
        /// </summary>
        /// <param name="productSource3TP"></param>
        /// <returns></returns>
        public List<MallConfig> GetUsePCLMallConfig(ProductSource3TP productSource3TP)
        {
            List<long> mallIds = productSyncConfigRep.GetMallIDsBy3TP(productSource3TP);

            return MallConfigRep.GetList(x => x.IsPointMall && x.IsUsePCL && mallIds.Contains(x.MallID));
        }

        #region 商品规格价格处理

        /// <summary>
        /// 商场对应该公共商品的规格价格处理
        /// </summary>
        /// <param name="mallConfig">商场基础配置</param>
        /// <param name="product">商品实体</param>
        /// <param name="rawSpecList">公共商品拥有的所有规格集合</param>
        /// <param name="rawSpecExpensesList">公共商品规格价格描述</param>
        /// <param name="specExpensesUpdateDic">每个规格价格是否修改的描述（由保存公共商品规格成功后提供）</param>
        /// <param name="efContext">mysql上下文</param>
        /// <returns>默认规格的价格</returns>
        public ProductSpecExpenses ConductProductSpecExpenses(MallConfig mallConfig, Product product, Dictionary<long, bool> specExpensesUpdateDic, EFContext efContext)
        {
            #region 获取商城配置的批量改价比例

            var PriceScaleRecords = PriceScaleRecordRep.GetList(filterExp: x => x.MallID == mallConfig.MallID && x.ChannelID == product.ChannelID, sortExp: x => x.ID, sortType: SortType.Descending);
            var PriceScaleRecord = PriceScaleRecords.Where(x => x.ScaleType == ScaleType.Point).OrderByDescending(x => x.CreateTime).FirstOrDefault();
            //享库存商品不做上浮调整
            if (PriceScaleRecord == null)
            {
                PriceScaleRecord = new PriceScaleRecord() { MallID = mallConfig.MallID, ChannelID = product.ChannelID, Scale = 0 };
            }
            var sumPriceScaleRecord = PriceScaleRecords.Where(x => x.ScaleType == ScaleType.SumPrice).OrderByDescending(x => x.CreateTime).FirstOrDefault() ?? new PriceScaleRecord
            {
                MallID = mallConfig.MallID,
                ChannelID = product.ChannelID,
                Scale = 0
            };
            if (product.ProductSource3TP == ProductSource3TP.XKCUN)
            {
                sumPriceScaleRecord = new PriceScaleRecord
                {
                    MallID = mallConfig.MallID,
                    ChannelID = product.ChannelID,
                    Scale = 0
                };
            }
            #endregion

            #region 获取公共商品层对应的所有 ProductSpec 和 其下所有的 ProductSpecExpenses
            List<ProductSpec> rawSpecList = efContext.ProductSpecDB.Where(x => x.ProductID == product.ID).ToList();
            if (rawSpecList == null || rawSpecList.Count == 0) { return null; }

            IEnumerable<long> rawSpecIDs = rawSpecList.Select(x => x.ID);
            List<ProductSpecExpenses> rawSpecExpensesList = efContext.ProductSpecExpensesDB.Where(x => x.MallID == 0 && x.ProductID == product.ID && rawSpecIDs.Contains(x.ProductSpecID)).ToList();
            if (rawSpecExpensesList == null || rawSpecExpensesList.Count == 0) { return null; }
            #endregion

            #region 获取商场自己对该公共商品配置的价格体系
            List<ProductSpecExpenses> mallSpecExpensesList = efContext.ProductSpecExpensesDB.Where(x => x.MallID == mallConfig.MallID && x.ProductID == product.ID && rawSpecIDs.Contains(x.ProductSpecID)).ToList();
            mallSpecExpensesList = (mallSpecExpensesList == null || mallSpecExpensesList.Count == 0) ? new List<ProductSpecExpenses>() : mallSpecExpensesList;
            #endregion

            #region 比对商场对该公共商品规格配置的区别，来分别做 “新增/修改/删除” 操作
            /**
             * 1. 以公共商品的规格价格为基准，用每个商场的规格价格来做比较，以此处理 “新增”和“修改”
             *      a. “新增”：公共商品有，商场中没有
             *      b. “修改”：公共商品中的“原价”、“总价”、“需支付”相对于自己原有的值变更时，则将所有商场中与此对应的价格全部重新变更
             * 2. 以每个商场的规格价格为基准，用公共商品的规格价格来做比较，以此来处理“删除”
             *      c. “删除”：商场自己有，但公共商品中没有，则表示公共商品中将该规格给删除了
             */

            foreach (var rawSpecExpenses in rawSpecExpensesList)
            {
                ProductSpecExpenses mallSpecExpenses = mallSpecExpensesList.FirstOrDefault(x => x.TemplateSpecExpensesID == rawSpecExpenses.ID);
                if (mallSpecExpenses == null)  //公共商品新增了规格，对应商场中没有该规格的价格体系，得新增进去
                {
                    ProductSpecExpenses mallSpecExpensesInsert = InsertProductSpecExpenses(mallConfig, rawSpecExpenses, PriceScaleRecord, sumPriceScaleRecord, efContext, product);
                    mallSpecExpensesList.Add(mallSpecExpensesInsert);
                }

                //否则看是否为修改  -仅当specExpensesUpdateDic不为空，且值为true时
                else if (specExpensesUpdateDic != null && specExpensesUpdateDic.ContainsKey(rawSpecExpenses.ID) && specExpensesUpdateDic[rawSpecExpenses.ID])
                {
                    UpdateProductSpecExpenses(mallConfig, rawSpecExpenses, mallSpecExpenses, PriceScaleRecord, sumPriceScaleRecord, efContext, product);
                    var content = Newtonsoft.Json.JsonConvert.SerializeObject(new ProductBaseMsgModel(mallSpecExpenses.ProductSpecID, (int)product.ProductPlatform));
                    MsgPoolService.GetInstance.AddProductMsg(SubMessageType.PRICE_CHANGE, mallSpecExpenses.ProductSpecID.ToString(), content, product.ProductSource3TP);
                }

            }
            #endregion



            #region 获取规格的价格并返回
            ProductSpec defaultSpec = rawSpecList.FirstOrDefault(x => x.IsDefault);
            if (defaultSpec == null) { defaultSpec = rawSpecList.FirstOrDefault(); }
            ProductSpecExpenses defaultSpecExpenses = rawSpecExpensesList.FirstOrDefault(x => x.ProductSpecID == defaultSpec.ID);
            return mallSpecExpensesList.FirstOrDefault(x => x.TemplateSpecExpensesID == defaultSpecExpenses.ID);
            #endregion
        }

        /// <summary>
        /// 新增商场的规格价格
        /// </summary>
        /// <param name="mallConfig">商场基础配置</param>
        /// <param name="rawSpecExpenses">公共商品的规格价格</param>
        /// <param name="context">mysql上下文</param>
        private ProductSpecExpenses InsertProductSpecExpenses(MallConfig mallConfig, ProductSpecExpenses rawSpecExpenses, Entity.Record.PriceScaleRecord priceScaleRecord, PriceScaleRecord sumPriceScaleRecord, EFContext efContext, Product product)
        {
            //新增规格下的价格配置
            ProductSpecExpenses mallSpecExpenses = Web.Util.ModelConverter.ConvertObject<ProductSpecExpenses, ProductSpecExpenses>(rawSpecExpenses);
            mallSpecExpenses.ID = 0;
            mallSpecExpenses.MallID = mallConfig.MallID;
            mallSpecExpenses.TemplateSpecExpensesID = rawSpecExpenses.ID;

            //市场价(划线价) 按照比例上浮
            //橙券直充商品不可修改划线价
            if (product.ProductSource3TP == ProductSource3TP.ChengQuan && product.ProductPlatform == ProductPlatformEnum.ChengQuan_Tel)
            {
                mallSpecExpenses.MarketPrice = rawSpecExpenses.MarketPrice;
            }
            else
            {
                mallSpecExpenses.MarketPrice = rawSpecExpenses.MarketPrice + Math.Floor(Convert.ToDecimal(sumPriceScaleRecord.Scale) * rawSpecExpenses.MarketPrice) / 100;
            }
            //公共库商品的销售价 为商场层的成本价
            mallSpecExpenses.CostPrice = rawSpecExpenses.SumPrice;
            //需要重新计算一下销售价(最低0.01)
            decimal changePrice = rawSpecExpenses.SumPrice + Math.Floor(Convert.ToDecimal(sumPriceScaleRecord.Scale) * rawSpecExpenses.SumPrice) / 100;
            mallSpecExpenses.SumPrice = changePrice < (decimal)0.01 ? (decimal)0.01 : changePrice;

            //根据商场的批量改价比例计算商品的Price+Points
            Tuple<decimal, decimal> getPointTup = ProductHelper.GetPointByScale(mallConfig.ProductMoney, mallConfig.ProductBonus, mallSpecExpenses.SumPrice, priceScaleRecord.Scale);
            mallSpecExpenses.Price = getPointTup.Item1;
            mallSpecExpenses.Points = getPointTup.Item2;

            efContext.ProductSpecExpensesDB.Add(mallSpecExpenses);

            efContext.SaveChanges();

            return mallSpecExpenses;
        }

        /// <summary>
        /// 修改商场中对应的规格价格（因为公共商品修改了规格）
        /// </summary>
        /// <param name="mallConfig">商场基础配置</param>
        /// <param name="rawSpecExpenses">公共商品对应的该规格价格</param>
        /// <param name="mallSpecExpenses">商场对应的该规格价格</param>
        /// <param name="context">mysql上下文</param>
        private void UpdateProductSpecExpenses(MallConfig mallConfig, ProductSpecExpenses rawSpecExpenses, ProductSpecExpenses mallSpecExpenses, Entity.Record.PriceScaleRecord priceScaleRecord, PriceScaleRecord sumPriceScaleRecord, EFContext efContext, Product product)
        {
            //修改规格对应的价格
            mallSpecExpenses.UpdateTime = rawSpecExpenses.UpdateTime;
            mallSpecExpenses.Updator = rawSpecExpenses.Updator;
            mallSpecExpenses.UpdatorID = rawSpecExpenses.UpdatorID;
            mallSpecExpenses.Status = rawSpecExpenses.Status;

            //市场价(划线价) 按照比例上浮
            if (product.ProductSource3TP == ProductSource3TP.ChengQuan && product.ProductPlatform == ProductPlatformEnum.ChengQuan_Tel)
            {
                mallSpecExpenses.MarketPrice = rawSpecExpenses.MarketPrice;
            }
            else
            {
                mallSpecExpenses.MarketPrice = rawSpecExpenses.MarketPrice + Math.Floor(Convert.ToDecimal(sumPriceScaleRecord.Scale) * rawSpecExpenses.MarketPrice) / 100;
            }

            decimal changePrice = rawSpecExpenses.SumPrice + Math.Floor(Convert.ToDecimal(sumPriceScaleRecord.Scale) * rawSpecExpenses.SumPrice) / 100;
            mallSpecExpenses.SumPrice = changePrice < (decimal)0.01 ? (decimal)0.01 : changePrice;

            //公共库商品的销售价 为商场层的成本价
            mallSpecExpenses.CostPrice = rawSpecExpenses.SumPrice;

            //重新按照商场配置的转换比率（批量改价+金额积分换算比例）来计算 需扣除积分
            Tuple<decimal, decimal> getPointTup = ProductHelper.GetPointByScale(mallConfig.ProductMoney, mallConfig.ProductBonus, mallSpecExpenses.SumPrice, priceScaleRecord.Scale);
            mallSpecExpenses.Price = getPointTup.Item1;
            mallSpecExpenses.Points = getPointTup.Item2;

            efContext.Update(mallSpecExpenses);
            efContext.SaveChanges();
        }
        #endregion

        #region 精选商品 处理
        /// <summary>
        /// 精选商品 处理
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="product">商品实体</param>
        /// <param name="defaultPhoto">商品默认图片</param>
        /// <param name="defaultSpecExpenses">默认规格的价格</param>
        private void ConductProductChosen(long mallID, Product product, ProductSpecExpenses defaultSpecExpenses)
        {
            decimal bonusDecimal = defaultSpecExpenses.Points;

            //更新“商品编码”、“商品名称”、“市场价”、“价格”、“积分”、“标题”、“图片” 信息
            var updateBase = ProductChosenRepository.Update.Set(x => x.Code, product.Code).Set(x => x.Name, product.Name).Set(x => x.MarketPrice, defaultSpecExpenses.MarketPrice)
                .Set(u => u.Price, defaultSpecExpenses.Price).Set(u => u.Point, bonusDecimal).Set(u => u.Title, product.Name);

            ProductChosenRep.UpdateMany(x => x.MallID == mallID && x.ItemID == product.ID, updateBase);
        }

        #endregion

        #region 商品分类Mapping

        /// <summary>
        /// 公共库 公共商品 新增/编辑 商品与商品分类对应关系时 与各个商场之间的数据同步
        /// </summary>
        /// <param name="pcMap">公共层 公共商品与商品分类对应关系</param>
        /// <param name="mConfig">指定要处理的商场基本配置（传入则同步指定商场，不传则同步所有商场）</param>
        public void ConductProductCategoryMap(long productID, MallConfig mConfig = null)
        {
            //获取公共商品对应的商品分类关系
            ProductCategoryMap pclProductCategoryMap = GetPCMapByProductID(0, productID);
            if (pclProductCategoryMap == null || pclProductCategoryMap.CustomerCategoryIDList == null || pclProductCategoryMap.CustomerCategoryIDList.Count == 0) { return; }

            //获取所有使用积分商城的商场信息
            List<MallConfig> mallConfigList = GetUsePCLMallConfig(mConfig);

            foreach (var mallConfig in mallConfigList)
            {
                AddOrUpdatePCMap(pclProductCategoryMap, mallConfig);
            }
        }

        private ProductCategoryMap GetPCMapByProductID(long mallID, long productID)
        {
            ProductSource productSource = mallID > 0 ? ProductSource.SelfCreated : ProductSource.PublicProduct;
            List<ProductCategoryMap> pcMapList = ProductCategoryMapRep.GetList(x => x.MallID == mallID && x.ProductID == productID && x.ProductSource == productSource, readPreference: ReadPreference.PrimaryPreferred);

            if (pcMapList != null && pcMapList.Count > 0)
            {
                return pcMapList[0];
            }
            return null;
        }

        private void AddOrUpdatePCMap(ProductCategoryMap pcMap, MallConfig mallConfig)
        {
            //获取此商场中对应的 二级分类
            List<CustomerCategory> mallCategoryList = CustomerCategoryRep.GetList(x => pcMap.CustomerCategoryIDList.Contains(x.LinkedID) && x.MallID == mallConfig.MallID && x.ProductSource == Enum.ProductSource.SelfCreated, readPreference: ReadPreference.PrimaryPreferred);
            if (mallCategoryList == null || mallCategoryList.Count == 0) { return; }

            ProductCategoryMap selfPCMap = GetPCMapByProductID(mallConfig.MallID, pcMap.ProductID);

            if (selfPCMap == null || selfPCMap.ID <= 0)
            {
                selfPCMap = new ProductCategoryMap()
                {
                    CreateTIme = DateTime.Now,
                    MallID = mallConfig.MallID,
                    ProductID = pcMap.ProductID,
                    ProductSource = Enum.ProductSource.SelfCreated,
                    IsDisplayOnList = !mallConfig.HidePCL,
                    LinkedID = pcMap.ID,
                    CustomerCategoryIDList = mallCategoryList.Select(x => x.ID).ToList()
                };
                ProductCategoryMapRep.Insert(selfPCMap);
            }
            else
            {
                selfPCMap.CustomerCategoryIDList = mallCategoryList.Select(x => x.ID).ToList();
                ProductCategoryMapRep.UpdateOne(x => x.ID == selfPCMap.ID, selfPCMap);
            }
        }

        #endregion

        #endregion


        #region 商场同步第三方渠道配置 操作
        /// <summary>
        /// 给指定商场增加常规
        /// </summary>
        /// <param name="mallID">商场ID</param>
        public void AddAppointSyncConifgByMall(long mallID)
        {
            //不添加默认渠道，由研发手动配置
            return;

            //已经有配置的则不用处理
            List<ProductSource3TP> ps3tpList = productSyncConfigRep.Get3TPsByMallID(mallID);
            if (ps3tpList.Count > 0)
            {
                return;
            }

            List<ProductSource3TP> normal3tpList = GetNormal3tpList();
            productSyncConfigRep.AddBatchForMall(mallID, normal3tpList);
        }

        /// <summary>
        /// 获取商场使用的所有常规第三方渠道枚举集合
        /// </summary>
        /// <returns></returns>
        private List<ProductSource3TP> GetNormal3tpList()
        {
            List<ProductSource3TP> normal3tpList = new List<ProductSource3TP>();
            foreach (var ps3tpValue in System.Enum.GetValues(typeof(ProductSource3TP)))
            {
                ProductSource3TP ps3tp = (ProductSource3TP)ps3tpValue;
                //原始在公共层新增的商品都是None，也需要同步
                //if (ps3tp == ProductSource3TP.None) { continue; }

                //昂捷商品其实是商场层，只不过在此处加了一个渠道类别，防止引起歧义，所以昂捷类型也不做常规同步
                if (ps3tp == ProductSource3TP.RMIS) { continue; }

                if (AppointMall3TPList.Contains(ps3tp)) { continue; }

                normal3tpList.Add(ps3tp);
            }

            return normal3tpList;
        }

        /// <summary>
        /// 清理指定商场的第三方渠道同步配置
        /// </summary>
        /// <param name="mallID">商场ID</param>
        public void ClearSyncConfigByMall(long mallID)
        {
            productSyncConfigRep.DeleteForMall(mallID);
        }
        #endregion

        /// <summary>
        /// 同步更新商场层商品价格
        /// </summary>
        /// <param name="product"></param>
        /// <param name="specExpensesUpdateDic">此公共商品的每个规格是否修改（key：规格ID，value：是否修改（true：已修改））</param>
        public void PclProductPriceSync(Product product, List<MallConfig> mallConfigList, Dictionary<long, bool> specExpensesUpdateDic = null)
        {

            using (Repository.EFContext efContext = new Repository.EFContext())
            {
                //循环 处理 每个商场中跟 此公共商品 相关的数据 
                foreach (var mallConfig in mallConfigList)
                {
                    //商场对应的价格体系处理
                    ProductSpecExpenses defaultSpecExpenses = ConductProductSpecExpenses(mallConfig, product, specExpensesUpdateDic, efContext);

                }
            }
        }


        #region 集团层公共商品同步到项目



        /// <summary>
        /// 获取 所有使用积分商城的商场信息
        /// </summary>
        /// <param name="mConfig">指定的某个商场</param>
        /// <returns></returns>
        public List<MallConfig> GetUseGroupMallConfig(MallConfig mConfig = null)
        {
            List<MallConfig> mallConfigList = null;
            if (mConfig == null)
            {
                mallConfigList = MallConfigRep.GetAllPointMallUseGroup();
            }
            else
            {
                if (mConfig.IsUseGroup)
                {
                    mallConfigList = new List<MallConfig>() { mConfig };
                }
            }

            return mallConfigList;
        }


        /// <summary>
        /// 公共库 公共商品 新增/编辑 商品与商品分类对应关系时 与各个商场之间的数据同步
        /// </summary>
        /// <param name="pcMap">公共层 公共商品与商品分类对应关系</param>
        /// <param name="mConfig">指定要处理的商场基本配置（传入则同步指定商场，不传则同步所有商场）</param>
        public void ConductProductCategoryMapForGroup(long productID, MallConfig mConfig)
        {
            //获取公共商品对应的商品分类关系
            ProductCategoryMap pclProductCategoryMap = ProductCategoryMapRep.GetByProductIDForGroup(0, productID);
            if (pclProductCategoryMap == null || pclProductCategoryMap.CustomerCategoryIDList == null || pclProductCategoryMap.CustomerCategoryIDList.Count == 0) { return; }

            //获取所有使用积分商城的商场信息
            List<MallConfig> mallConfigList = new List<MallConfig> { mConfig };

            foreach (var mallConfig in mallConfigList)
            {
                AddOrUpdatePCMapForGroup(pclProductCategoryMap, mallConfig);
            }
        }

        /// <summary>
        /// 添加商品分组信息
        /// </summary>
        /// <param name="pcMap"></param>
        /// <param name="mallConfig"></param>

        private void AddOrUpdatePCMapForGroup(ProductCategoryMap pcMap, MallConfig mallConfig)
        {
            //获取此商场中对应的 二级分类
            List<CustomerCategory> mallCategoryList = CustomerCategoryRep.GetListByLinkIDs(mallConfig.MallID, pcMap.CustomerCategoryIDList, ProductSource.SelfCreated);
            if (mallCategoryList == null || mallCategoryList.Count == 0) { return; }

            ProductCategoryMap selfPCMap = ProductCategoryMapRep.GetByProductID(mallConfig.MallID, pcMap.ProductID);

            if (selfPCMap == null || selfPCMap.ID <= 0)
            {
                selfPCMap = new ProductCategoryMap()
                {
                    CreateTIme = DateTime.Now,
                    MallID = mallConfig.MallID,
                    GroupID = mallConfig.GroupID,
                    ProductID = pcMap.ProductID,
                    ProductSource = Enum.ProductSource.SelfCreated,
                    IsDisplayOnList = true,
                    LinkedID = pcMap.ID,
                    CustomerCategoryIDList = mallCategoryList.Select(x => x.ID).ToList()
                };
                ProductCategoryMapRep.Insert(selfPCMap);
            }
            else
            {
                selfPCMap.CustomerCategoryIDList = mallCategoryList.Select(x => x.ID).ToList();
                ProductCategoryMapRep.UpdateOne(x => x.ID == selfPCMap.ID, selfPCMap);
            }
        }

        /// <summary>
        /// 公共商品 新增/编辑 与各个商场之间的数据同步
        /// </summary>
        /// <param name="product">公共商品实体</param>
        /// <param name="mConfig">指定处理某个商场的公共商品库数据</param>
        public void ConductGroupProduct(Product product, MallConfig mConfig = null, long userId = 0, string userName = "")
        {
            //仅限公共商品做同步
            if (product.GroupID <= 0) { return; }

            List<MallConfig> mallConfigList = GetUseGroupMallConfig(mConfig);
            using (Repository.EFContext efContext = new Repository.EFContext())
            {
                List<ProductSpecExpenses> rawSpecExpensesList = efContext.ProductSpecExpensesDB.Where(x => x.MallID == product.MallID && x.ProductID == product.ID).ToList();
                UpdateMallSpecExpenses(efContext, userId, userName, rawSpecExpensesList);
                //项目导入的商品，需要将价格体系同步到集团公共库
                if (product.MallID > 0)
                {
                    ConductProductSpecExpensesForGroup(new MallConfig(), product, efContext, userId, userName, rawSpecExpensesList);
                }

                #region 循环 处理 每个商场中跟 此公共商品 相关的数据
                foreach (var mallConfig in mallConfigList)
                {
                    //自己的商场不同步
                    if (mallConfig.MallID == product.MallID)
                    {
                        continue;
                    }
                    var isSync = platformBrokerageGeneralRep.IsMallSyncByChannelID(mallConfig.GroupID, mallConfig.MallID, product.ChannelID);
                    if (!isSync)
                    {
                        continue;
                    }
                    //商场对应的价格体系处理
                    ConductProductSpecExpensesForGroup(mallConfig, product, efContext, userId, userName, rawSpecExpensesList);

                    //商场的 该公共商品 与自己的商品分类的对应关系梳理
                    ConductProductCategoryMapForGroup(product.ID, mallConfig);

                }

                #endregion
            }
        }


        /// <summary>
        /// 集团商品同步价格
        /// </summary>
        /// <param name="mallConfig"></param>
        /// <param name="product"></param>
        /// <param name="specExpensesUpdateDic"></param>
        /// <param name="efContext"></param>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        public void ConductProductSpecExpensesForGroup(MallConfig mallConfig, Product product, EFContext efContext, long userId, string userName, List<ProductSpecExpenses> rawSpecExpensesList)
        {
            #region 获取对应的所有 ProductSpec 和 其下所有的 ProductSpecExpenses
            //List<ProductSpec> rawSpecList = efContext.ProductSpecDB.Where(x => x.ProductID == product.ID).ToList();
            //if (rawSpecList == null || rawSpecList.Count == 0) { return; }

            List<long> rawSpecIDs = rawSpecExpensesList.Select(x => x.ProductSpecID).ToList();
            if (rawSpecExpensesList == null || rawSpecExpensesList.Count == 0) { return; }
            #endregion

            //如是自己商场的商品，則同步到集团公共库
            #region 获取商场自己对该公共商品配置的价格体系
            List<ProductSpecExpenses> mallSpecExpensesList = efContext.ProductSpecExpensesDB.Where(x => x.MallID == mallConfig.MallID && x.ProductID == product.ID && rawSpecIDs.Contains(x.ProductSpecID)).ToList();
            mallSpecExpensesList = (mallSpecExpensesList == null || mallSpecExpensesList.Count == 0) ? new List<ProductSpecExpenses>() : mallSpecExpensesList;
            #endregion

            foreach (var rawSpecExpenses in rawSpecExpensesList)
            {
                //UpdateMallSpecExpenses(rawSpecExpenses, efContext, userId, userName);
                ProductSpecExpenses mallSpecExpenses = mallSpecExpensesList.FirstOrDefault(x => x.TemplateSpecExpensesID == rawSpecExpenses.ID);

                if (mallSpecExpenses != null)
                {
                    continue;
                }
                ///新增
                ProductSpecExpenses mallSpecExpensesInsert = InsertProductSpecExpensesForGroup(mallConfig, rawSpecExpenses, efContext, userId, userName);
                mallSpecExpensesList.Add(mallSpecExpensesInsert);

            }
        }

        public void UpdateMallSpecExpenses(EFContext efContext, long userId, string userName, List<ProductSpecExpenses> rawSpecExpensesList)
        {
            foreach (var rawSpecExpenses in rawSpecExpensesList)
            {
                UpdateMallSpecExpenses(rawSpecExpenses, efContext, userId, userName);

            }
        }


        /// <summary>
        /// 更新已存在的数据
        /// </summary>
        /// <param name="rawSpecExpenses"></param>
        /// <param name="efContext"></param>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        private void UpdateMallSpecExpenses(ProductSpecExpenses rawSpecExpenses, EFContext efContext, long userId, string userName)
        {
            string sql = $" update `product_spec_expenses` set `MarketPrice` = @MarketPrice,`SumPrice` = @SumPrice,`Price` = @Price,`Points` = 0,UpdatorID=@UpdatorID,Updator=@Updator,UpdateTime=@UpdateTime where TemplateSpecExpensesID=@ProductSpecID and ProductID = @ProductID and Status!=-1;";
            var parms = new MySqlParameter[] {
                new MySqlParameter("@MarketPrice",rawSpecExpenses.MarketPrice),
                new MySqlParameter("@SumPrice",rawSpecExpenses.SumPrice),
                new MySqlParameter("@Price",rawSpecExpenses.SumPrice),
                new MySqlParameter("@UpdatorID",userId),
                new MySqlParameter("@Updator",userName),
                new MySqlParameter("@UpdateTime",DateTime.Now),
                new MySqlParameter("@ProductSpecID",rawSpecExpenses.ID),
                new MySqlParameter("@ProductID",rawSpecExpenses.ProductID),
            };
            efContext.Database.ExecuteSqlCommand(sql, parms);
        }

        /// <summary>
        /// 新增商场的规格价格
        /// </summary>
        /// <param name="mallConfig">商场基础配置</param>
        /// <param name="rawSpecExpenses">公共商品的规格价格</param>
        /// <param name="context">mysql上下文</param>
        private ProductSpecExpenses InsertProductSpecExpensesForGroup(MallConfig mallConfig, ProductSpecExpenses rawSpecExpenses, EFContext efContext, long userId, string userName)
        {
            //新增规格下的价格配置
            ProductSpecExpenses mallSpecExpenses = Web.Util.ModelConverter.ConvertObject<ProductSpecExpenses, ProductSpecExpenses>(rawSpecExpenses);
            mallSpecExpenses.ID = 0;
            mallSpecExpenses.MallID = mallConfig.MallID;
            mallSpecExpenses.TemplateSpecExpensesID = rawSpecExpenses.ID;
            mallSpecExpenses.CreateTime = mallSpecExpenses.UpdateTime = DateTime.Now;
            mallSpecExpenses.Creator = mallSpecExpenses.Updator = userName;
            mallSpecExpenses.CreatorID = mallSpecExpenses.UpdatorID = userId;

            //集团公共库 商品价格不变 成本加不同步、积分不同步
            mallSpecExpenses.MarketPrice = rawSpecExpenses.MarketPrice;
            mallSpecExpenses.CostPrice = 0;
            mallSpecExpenses.SumPrice = rawSpecExpenses.SumPrice;

            mallSpecExpenses.Price = rawSpecExpenses.SumPrice;
            mallSpecExpenses.Points = 0;

            efContext.ProductSpecExpensesDB.Add(mallSpecExpenses);

            efContext.SaveChanges();

            return mallSpecExpenses;
        }

        /// <summary>
        /// 删除商场同步集团分类
        /// </summary>
        /// <param name="groupID"></param>
        /// <param name="mallID"></param>
        /// <param name="iD"></param>
        /// <param name="nickName"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void DeleteGroupCategory(long groupID, long mallID, long userId, string userName)
        {

            CustomerCategoryRep.UpdateMany(x => x.GroupID == groupID && x.MallID == mallID && x.Status != Status.Deleted,
                x => x.Set(x => x.Status, Status.Deleted));
        }

        ///// <summary>
        ///// 修改商场中对应的规格价格（因为公共商品修改了规格）
        ///// </summary>
        ///// <param name="mallConfig">商场基础配置</param>
        ///// <param name="rawSpecExpenses">公共商品对应的该规格价格</param>
        ///// <param name="mallSpecExpenses">商场对应的该规格价格</param>
        ///// <param name="context">mysql上下文</param>
        //private void UpdateProductSpecExpensesForGroup(MallConfig mallConfig, ProductSpecExpenses rawSpecExpenses, ProductSpecExpenses mallSpecExpenses, EFContext efContext)
        //{
        //    mallSpecExpenses.UpdateTime = rawSpecExpenses.UpdateTime;
        //    mallSpecExpenses.Updator = rawSpecExpenses.Updator;
        //    mallSpecExpenses.UpdatorID = rawSpecExpenses.UpdatorID;
        //    mallSpecExpenses.Status = rawSpecExpenses.Status;

        //    //集团公共库 商品价格不变 成本加不同步、积分不同步
        //    mallSpecExpenses.MarketPrice = rawSpecExpenses.MarketPrice;
        //    mallSpecExpenses.SumPrice = rawSpecExpenses.SumPrice;
        //    mallSpecExpenses.CostPrice = 0;
        //    mallSpecExpenses.Price = rawSpecExpenses.SumPrice;
        //    mallSpecExpenses.Points = 0;

        //    efContext.Update(mallSpecExpenses);
        //    efContext.SaveChanges();
        //}

        #endregion
    }
}
