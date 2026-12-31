using Mc.Mall.Service.ContractModel;
using ShoppingMall.Repository;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.CMS.Repository.MongoDB.JDHK;
using ShoppingMall.Entity;
using ShoppingMall.Entity.JDHK;
using ShoppingMall.Enum;
using ShoppingMall.General;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 公共商品数据同步
    /// </summary>
    public class PCLSyncBusiness
    {
        #region GetInstance
        private static Lazy<PCLSyncBusiness> _lazy = new Lazy<PCLSyncBusiness>(() => { return new PCLSyncBusiness(); });
        public static PCLSyncBusiness GetInstance
        {
            get { return _lazy.Value; }
        }
        private PCLSyncBusiness() { }
        #endregion

        #region Repository Init
        /// <summary>
        /// 商场基础配置 仓储
        /// </summary>
        MallConfigRepository MallConfigRep
        {
            get { return RepositoryContainer.Resolve<MallConfigRepository>(); }
        }
        /// <summary>
        /// 商品分组 仓储
        /// </summary>
        CustomerCategoryRepository CustomerCategoryRep
        {
            get { return RepositoryContainer.Resolve<CustomerCategoryRepository>(); }
        }
        /// <summary>
        /// 商品精选分组 仓储
        /// </summary>
        CustomerCategoryChosenRepository CustomerCategoryChosenRep
        {
            get { return RepositoryContainer.Resolve<CustomerCategoryChosenRepository>(); }
        }

        /// <summary>
        /// 商品分组与商品对应关系 仓储
        /// </summary>
        ProductCategoryMapRepository ProductCategoryMapRep
        {
            get { return RepositoryContainer.Resolve<ProductCategoryMapRepository>(); }
        }

        /// <summary>
        /// 精选商品的分类 仓储
        /// </summary>
        ProductChosenCategoryRepository ProductChosenCategoryRep
        {
            get { return RepositoryContainer.Resolve<ProductChosenCategoryRepository>(); }
        }
        /// <summary>
        /// 精选商品 仓储
        /// </summary>
        ProductChosenRepository ProductChosenRep
        {
            get { return RepositoryContainer.Resolve<ProductChosenRepository>(); }
        }

        /// <summary>
        /// 图片 仓储
        /// </summary>
        PhotoRepository PhotoRep
        {
            get { return RepositoryContainer.Resolve<PhotoRepository>(); }
        }

        /// <summary>
        /// 商品同步配置仓储
        /// </summary>
        private General.GeneralRepository.ProductSyncConfigRepository productSyncConfigRep => RepositoryContainer.Resolve<General.GeneralRepository.ProductSyncConfigRepository>();

        private JDPOPHKImportRecordRepository jDPOPHKImportRecordRep => RepositoryContainer.Resolve<JDPOPHKImportRecordRepository>();

        private PlatformBrokerageConfigRepository platformBrokerageConfigRep => RepositoryContainer.Resolve<PlatformBrokerageConfigRepository>();
        #endregion

        #region 创建人信息
        private const long CREATEID = 1;
        private const string CREATOR = "自动创建";
        private const long UPDATEID = CREATEID;
        private const string UPDATOR = CREATOR;
        #endregion

        #region 公共商品数据 手动同步
        /// <summary>
        /// 公共商品数据 手动同步
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Result PCLSync(long mallID)
        {
            Result result = new Result();

            #region 参数和基础数据校验
            //if (mallID <= 0)
            //{
            //    result.Code = CodeEnum.ParamError;
            //    result.Message = "参数异常（mallID必须要大于0）";
            //    return result;
            //}

            MallConfig mConfig = MallConfigRep.GetByMallID(mallID);
            //mallID != -99表示刷新所有商场数据
            if ((mConfig == null || mConfig.ID <= 0) && mallID != -99)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = string.Format("未获取到对应的商场基础配置（MallID：{0}）", mallID);
                return result;
            }
            #endregion


            #region 同步 公共商品库 相关信息
            List<Product> productList = null;
            using (UnitOfWork context = new UnitOfWork())
            {
                productList = context.ProductRep.GetList(x => x.ProductSource == Enum.ProductSource.PublicProduct).ToList();
            }
            if (productList == null || productList.Count == 0) { return result; }

            foreach (var product in productList)
            {
                ConductPublicProduct(product, mConfig);
            }
            #endregion

            return result;
        }
        #endregion

        #region 公共商品 新增/编辑 与各个商场之间的数据同步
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
                mallConfigList = MallConfigRep.GetAllPointMallUsePCL();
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
        #endregion

        #region 公共库 商品 新增/编辑 与各个商场之间的数据同步
        /// <summary>
        /// 公共商品 新增/编辑 与各个商场之间的数据同步
        /// </summary>
        /// <param name="product">公共商品实体</param>
        /// <param name="mConfig">指定处理某个商场的公共商品库数据</param>
        /// <param name="specExpensesUpdateDic">此公共商品的每个规格是否修改（key：规格ID，value：是否修改（true：已修改））</param>
        public void ConductPublicProduct(Product product, MallConfig mConfig = null, Dictionary<long, bool> specExpensesUpdateDic = null)
        {

            //仅限公共商品做同步
            if (product.ProductSource != Enum.ProductSource.PublicProduct || product.GroupID > 0) { return; }

            //直接调公共方法
            SkuSyncBusiness.GetInstance.ConductPublicProduct(product, mConfig, specExpensesUpdateDic);

            ////获取所有使用积分商城的商场信息
            //List<MallConfig> mallConfigList = GetUsePCLMallConfig(mConfig);

            ////获取商品对应的默认图片
            //Photo defaultPhoto = PhotoRep.GetPhotoList(new List<long>(1) { product.ID }, true, Enum.PhotoType.ProductPhoto)[0];

            //using (UnitOfWork context = new UnitOfWork())
            //{
            //    #region 循环 处理 每个商场中跟 此公共商品 相关的数据
            //    foreach (var mallConfig in mallConfigList)
            //    {
            //        //商场对应的价格体系处理
            //        ProductSpecExpenses defaultSpecExpenses = ConductProductSpecExpenses(mallConfig, product, specExpensesUpdateDic, context);

            //        //商场的 该公共商品 与自己的商品分类的对应关系梳理
            //        ConductProductCategoryMap(product.ID, mallConfig);

            //        //精选商品信息同步
            //        ConductProductChosen(mallConfig.MallID, product, defaultPhoto, defaultSpecExpenses);
            //    }
            //    #endregion
            //}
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
        /// <param name="context">mysql上下文</param>
        /// <returns>默认规格的价格</returns>
        //private ProductSpecExpenses ConductProductSpecExpenses(MallConfig mallConfig, Product product
        //    , Dictionary<long, bool> specExpensesUpdateDic, UnitOfWork context)
        //{
        //    #region 获取商城配置的批量改价比例

        //    Entity.Record.PriceScaleRecord PriceScaleRecord = RecordBusiness.GetInstance.GetPriceScaleByMallID(mallConfig.MallID, product.ChannelID).Data;

        //    #endregion

        //    #region 获取公共商品层对应的所有 ProductSpec 和 其下所有的 ProductSpecExpenses
        //    List<ProductSpec> rawSpecList = context.ProductSpec.GetListByProductID(product.ID).ToList();
        //    if (rawSpecList == null || rawSpecList.Count == 0) { return null; }

        //    IEnumerable<long> rawSpecIDs = rawSpecList.Select(x => x.ID);
        //    List<ProductSpecExpenses> rawSpecExpensesList = context.ProductSpecExpenses.GetListBySpecIDs(0, product.ID, rawSpecIDs).ToList();
        //    if (rawSpecExpensesList == null || rawSpecExpensesList.Count == 0) { return null; }
        //    #endregion

        //    #region 获取商场自己对该公共商品配置的价格体系
        //    List<ProductSpecExpenses> mallSpecExpensesList = context.ProductSpecExpenses.GetListBySpecIDs(mallConfig.MallID, product.ID, rawSpecIDs).ToList();
        //    mallSpecExpensesList = (mallSpecExpensesList == null || mallSpecExpensesList.Count == 0) ? new List<ProductSpecExpenses>() : mallSpecExpensesList;
        //    #endregion

        //    #region 比对商场对该公共商品规格配置的区别，来分别做 “新增/修改/删除” 操作
        //    /**
        //     * 1. 以公共商品的规格价格为基准，用每个商场的规格价格来做比较，以此处理 “新增”和“修改”
        //     *      a. “新增”：公共商品有，商场中没有
        //     *      b. “修改”：公共商品中的“划线价”、“总价”、“需支付”相对于自己原有的值变更时，则将所有商场中与此对应的价格全部重新变更
        //     * 2. 以每个商场的规格价格为基准，用公共商品的规格价格来做比较，以此来处理“删除”
        //     *      c. “删除”：商场自己有，但公共商品中没有，则表示公共商品中将该规格给删除了
        //     */

        //    foreach (var rawSpecExpenses in rawSpecExpensesList)
        //    {
        //        ProductSpecExpenses mallSpecExpenses = mallSpecExpensesList.FirstOrDefault(x => x.TemplateSpecExpensesID == rawSpecExpenses.ID);
        //        if (mallSpecExpenses == null)  //公共商品新增了规格，对应商场中没有该规格的价格体系，得新增进去
        //        {
        //            ProductSpecExpenses mallSpecExpensesInsert = InsertProductSpecExpenses(mallConfig, rawSpecExpenses, context, PriceScaleRecord);
        //            mallSpecExpensesList.Add(mallSpecExpensesInsert);
        //        }
        //        else if (specExpensesUpdateDic != null && specExpensesUpdateDic.ContainsKey(rawSpecExpenses.ID) && specExpensesUpdateDic[rawSpecExpenses.ID])    //否则看是否为修改
        //        {
        //            UpdateProductSpecExpenses(mallConfig, rawSpecExpenses, mallSpecExpenses, context, PriceScaleRecord);
        //        }
        //    }

        //    //注：目前规格不支持删除
        //    //foreach (var mallSpecExpenses in mallSpecExpensesList)
        //    //{
        //    //    ProductSpecExpenses rawSpecExpenses = rawSpecExpensesList.FirstOrDefault(x => x.ID == mallSpecExpenses.TemplateSpecExpensesID);
        //    //    if (rawSpecExpenses == null)     //公共商品中将该规格及价格删除了，所以商场中对应该规格的价格也要删除掉
        //    //    {
        //    //        DeleteProductSpecExpenses(mallSpecExpenses, context);
        //    //    }
        //    //}
        //    #endregion

        //    #region 获取规格的价格并返回
        //    ProductSpec defaultSpec = rawSpecList.FirstOrDefault(x => x.IsDefault);
        //    if (defaultSpec == null) { defaultSpec = rawSpecList.FirstOrDefault(); }
        //    ProductSpecExpenses defaultSpecExpenses = rawSpecExpensesList.FirstOrDefault(x => x.ProductSpecID == defaultSpec.ID);
        //    return mallSpecExpensesList.FirstOrDefault(x => x.TemplateSpecExpensesID == defaultSpecExpenses.ID);
        //    #endregion
        //}

        ///// <summary>
        ///// 新增商场的规格价格
        ///// </summary>
        ///// <param name="mallConfig">商场基础配置</param>
        ///// <param name="rawSpecExpenses">公共商品的规格价格</param>
        ///// <param name="context">mysql上下文</param>
        //private ProductSpecExpenses InsertProductSpecExpenses(MallConfig mallConfig, ProductSpecExpenses rawSpecExpenses, UnitOfWork context, Entity.Record.PriceScaleRecord priceScaleRecord)
        //{
        //    //新增规格下的价格配置
        //    ProductSpecExpenses mallSpecExpenses = Web.Util.ModelConverter.ConvertObject<ProductSpecExpenses, ProductSpecExpenses>(rawSpecExpenses);
        //    mallSpecExpenses.ID = 0;
        //    mallSpecExpenses.MallID = mallConfig.MallID;
        //    mallSpecExpenses.TemplateSpecExpensesID = rawSpecExpenses.ID;

        //    //mallSpecExpenses.Points = ProductHelper.GetPointByPrice(mallConfig.ProductMoney, mallConfig.ProductBonus, mallSpecExpenses.SumPrice, mallSpecExpenses.Price);
        //    //根据商场的批量改价比例计算商品的Price+Points
        //    Tuple<decimal, decimal> getPointTup = ProductHelper.GetPointByScale(mallConfig.ProductMoney, mallConfig.ProductBonus, mallSpecExpenses.SumPrice, priceScaleRecord.Scale);
        //    mallSpecExpenses.Price = getPointTup.Item1;
        //    mallSpecExpenses.Points = getPointTup.Item2;

        //    context.ProductSpecExpenses.Insert(mallSpecExpenses);

        //    context.ProductSpecExpenses.Save();

        //    return mallSpecExpenses;
        //}

        ///// <summary>
        ///// 修改商场中对应的规格价格（因为公共商品修改了规格）
        ///// </summary>
        ///// <param name="mallConfig">商场基础配置</param>
        ///// <param name="rawSpecExpenses">公共商品对应的该规格价格</param>
        ///// <param name="mallSpecExpenses">商场对应的该规格价格</param>
        ///// <param name="context">mysql上下文</param>
        //private void UpdateProductSpecExpenses(MallConfig mallConfig, ProductSpecExpenses rawSpecExpenses, ProductSpecExpenses mallSpecExpenses, UnitOfWork context, Entity.Record.PriceScaleRecord priceScaleRecord)
        //{
        //    //修改规格对应的价格
        //    mallSpecExpenses.UpdateTime = rawSpecExpenses.UpdateTime;
        //    mallSpecExpenses.Updator = rawSpecExpenses.Updator;
        //    mallSpecExpenses.UpdatorID = rawSpecExpenses.UpdatorID;
        //    mallSpecExpenses.SumPrice = rawSpecExpenses.SumPrice;
        //    mallSpecExpenses.Status = rawSpecExpenses.Status;
        //    mallSpecExpenses.MarketPrice = rawSpecExpenses.MarketPrice;
        //    mallSpecExpenses.CostPrice = rawSpecExpenses.CostPrice;
        //    //mallSpecExpenses.Price = rawSpecExpenses.Price;
        //    //mallSpecExpenses.Points = ProductHelper.GetPointByPrice(mallConfig.ProductMoney, mallConfig.ProductBonus, mallSpecExpenses.SumPrice, mallSpecExpenses.Price);

        //    //重新按照商场配置的转换比率（批量改价+金额积分换算比例）来计算 需扣除积分
        //    Tuple<decimal, decimal> getPointTup = ProductHelper.GetPointByScale(mallConfig.ProductMoney, mallConfig.ProductBonus, mallSpecExpenses.SumPrice, priceScaleRecord.Scale);
        //    mallSpecExpenses.Price = getPointTup.Item1;
        //    mallSpecExpenses.Points = getPointTup.Item2;

        //    context.ProductSpecExpenses.Update(mallSpecExpenses);

        //    context.ProductSpecExpenses.Save();
        //}

        ///// <summary>
        ///// 删除商场中多出公共商品的规格价格（因为公共商品删除了规格）
        ///// </summary>
        ///// <param name="mallSpecExpenses">商场自己的规格价格</param>
        ///// <param name="context">mysql上下文</param>
        //private void DeleteProductSpecExpenses(ProductSpecExpenses mallSpecExpenses, UnitOfWork context)
        //{
        //    context.ProductSpecExpenses.Delete(mallSpecExpenses.ID);
        //    context.ProductSpecExpenses.Save();
        //}

        #endregion

        #region 精选商品 处理
        /// <summary>
        /// 精选商品 处理
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="product">商品实体</param>
        /// <param name="defaultPhoto">商品默认图片</param>
        /// <param name="defaultSpecExpenses">默认规格的价格</param>
        private void ConductProductChosen(long mallID, Product product, Photo defaultPhoto, ProductSpecExpenses defaultSpecExpenses)
        {
            //UpdateByProduct(mallID, product, defaultPhoto.Url);

            ProductChosenRep.UpdateByProductInfo(mallID, product.ID, product.Code, product.Name, defaultSpecExpenses.Points, defaultSpecExpenses.MarketPrice, defaultSpecExpenses.Price);
        }

        #endregion

        #endregion

        #region 公共库 商品分类 新增 与各个商场之间的数据同步
        //注：编辑 不需要做同步
        /// <summary>
        /// 公共库 商品分类 新增/编辑 与各个商场之间的数据同步
        /// </summary>
        /// <param name="category">公共库 商品分类</param>
        /// <param name="mConfig">商场基础配置（传入则同步指定商场，不传则同步所有商场）</param>
        public void ConductCustomerCategory(CustomerCategory category, MallConfig mConfig = null)
        {
            if (category == null || category.ID <= 0) { return; }

            //获取所有使用积分商城的商场信息
            List<MallConfig> mallConfigList = GetUsePCLMallConfig(mConfig);

            #region 循环 处理 每个商场中跟 此分类 相关的数据
            foreach (var mallConfig in mallConfigList)
            {
                AddOrUpdateCustomerCategory(category, mallConfig.MallID);
            }
            #endregion
        }

        /// <summary>
        /// 新增 或 修改 本商场中对应的 公共库 商品分类
        /// </summary>
        /// <param name="mConfig">商场基础配置</param>
        /// <param name="category">公共库商品分类</param>
        private void AddOrUpdateCustomerCategory(CustomerCategory category, long mallID)
        {
            var selfCategory = CustomerCategoryRep.GetByLinkID(mallID, category.ID);
            //没有对应，则新增
            if (selfCategory == null)
            {
                selfCategory = ModelConverter.ConvertObject<CustomerCategory, CustomerCategory>(category);
                selfCategory.ID = 0;
                selfCategory.ProductSource = Enum.ProductSource.SelfCreated;
                selfCategory.LinkedID = category.ID;
                selfCategory.MallID = mallID;
                //如果新增的是二级分类，则需要去找到其对应的本商场的一级分类
                if (!selfCategory.IsParent)
                {
                    var selfOneCategory = CustomerCategoryRep.GetByLinkID(mallID, category.ParentID);
                    selfCategory.ParentID = selfOneCategory.ID;
                }
                //selfCategory.SysfunctionResID = category.SysfunctionResID;

                #region 重新生成SysfunctionResID
                if (category.SysfunctionResID > 0)
                {
                    var resData = GetSysfunctionRes(new List<long>() { category.SysfunctionResID }).FirstOrDefault();
                    resData.ID = 0;
                    resData.MallID = mallID;

                    var resIDs = UploadSysfunctionRes(new List<SysfunctionResModel>() { resData });

                    if (resIDs.Count > 0)
                    {
                        selfCategory.SysfunctionResID = resIDs[0];
                    }

                }
                #endregion

                CustomerCategoryRep.Insert(selfCategory);
            }
            else //有对应，则修改
            {
                selfCategory.Description = category.Description;
                selfCategory.IsSupportJumpOtherUrl = category.IsSupportJumpOtherUrl;
                selfCategory.Name = category.Name;
                selfCategory.Picture = category.Picture;
                selfCategory.Rank = category.Rank;
                selfCategory.Status = category.Status;

                #region 重新更新SysfunctionRes
                if (category.SysfunctionResID > 0)
                {
                    var resData = GetSysfunctionRes(new List<long>() { category.SysfunctionResID }).FirstOrDefault();

                    resData.ID = (selfCategory.SysfunctionResID != 0 && selfCategory.SysfunctionResID == category.SysfunctionResID) ? 0 : selfCategory.SysfunctionResID;
                    resData.MallID = mallID;

                    var resIDs = UploadSysfunctionRes(new List<SysfunctionResModel>() { resData });

                    if (resIDs.Count > 0)
                    {
                        selfCategory.SysfunctionResID = resIDs[0];
                    }

                }
                #endregion

                CustomerCategoryRep.UpdateOne(x => x.ID == selfCategory.ID, selfCategory);
            }
        }
        #endregion

        #region 公共库 公共商品 新增/编辑 商品与商品分类对应关系时 与各个商场之间的数据同步
        /// <summary>
        /// 公共库 公共商品 新增/编辑 商品与商品分类对应关系时 与各个商场之间的数据同步
        /// </summary>
        /// <param name="pcMap">公共层 公共商品与商品分类对应关系</param>
        /// <param name="mConfig">指定要处理的商场基本配置（传入则同步指定商场，不传则同步所有商场）</param>
        public void ConductProductCategoryMap(long productID, MallConfig mConfig = null)
        {
            //获取公共商品对应的商品分类关系
            ProductCategoryMap pclProductCategoryMap = ProductCategoryMapRep.GetByProductID(0, productID);
            if (pclProductCategoryMap == null || pclProductCategoryMap.CustomerCategoryIDList == null || pclProductCategoryMap.CustomerCategoryIDList.Count == 0) { return; }

            //获取所有使用积分商城的商场信息
            List<MallConfig> mallConfigList = GetUsePCLMallConfig(mConfig);

            foreach (var mallConfig in mallConfigList)
            {
                AddOrUpdatePCMap(pclProductCategoryMap, mallConfig.MallID);
            }
        }

        private void AddOrUpdatePCMap(ProductCategoryMap pcMap, long mallID)
        {
            //获取此商场中对应的 二级分类
            List<CustomerCategory> mallCategoryList = CustomerCategoryRep.GetListByLinkIDs(mallID, pcMap.CustomerCategoryIDList);
            if (mallCategoryList == null || mallCategoryList.Count == 0) { return; }

            ProductCategoryMap selfPCMap = ProductCategoryMapRep.GetByProductID(mallID, pcMap.ProductID);

            if (selfPCMap == null || selfPCMap.ID <= 0)
            {
                selfPCMap = new ProductCategoryMap()
                {
                    CreateTIme = DateTime.Now,
                    MallID = mallID,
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
        #endregion

        #region 公共库 精选分类 新增/删除 时 与各个商场之间的数据同步
        /// <summary>
        /// 公共库 精选分类 新增 时 与各个商场之间的数据同步
        /// </summary>
        /// <param name="chosenCategory">公共库 精选分类</param>
        /// <param name="mConfig">指定的商场基础配置实体（传入则同步指定商场，不传则同步所有商场）</param>
        /// <param name="isAddOrUpdate">True表示新增，False表示更新</param>
        public void ConductChoseCategory(CustomerCategory chosenCategory, MallConfig mConfig = null, bool isAddOrUpdate = true)
        {
            if (chosenCategory.ProductSource != Enum.ProductSource.PublicProduct) { return; }

            //获取所有使用积分商城的商场信息
            List<MallConfig> mallConfigList = GetUsePCLMallConfig(mConfig);

            #region 循环 处理 每个商场中跟 此分类 相关的数据
            foreach (var mallConfig in mallConfigList)
            {
                AddChoseCategory(chosenCategory, mallConfig.MallID, isAddOrUpdate);
            }
            #endregion
        }

        private void AddChoseCategory(CustomerCategory chosenCategory, long mallID, bool isAddOrUpdate = true)
        {
            //给选中的 商品分类 打上 精选 标记
            CustomerCategoryRep.ChosenSelfByLinkedID(mallID, chosenCategory.ID, chosenCategory.IsChosen, isAddOrUpdate);
        }
        #endregion

        #region 公共库 精选商品聚合分类 新增 时 与各个商场之间的数据同步

        /// <summary>
        /// 公共库 精选商品分类 新增 时 与各个商场之间的数据同步
        /// </summary>
        /// <param name="pcCategory">公共库 精选商品分类实体</param>
        /// <param name="mConfig">指定的商场基础配置实体（传入则同步指定商场，不传则同步所有商场）</param>
        public void ConductProductChosenCategory(ProductChosenCategory pcCategory, MallConfig mConfig = null, bool isUpdateDisplayOnIndex = false)
        {
            if (pcCategory == null || pcCategory.ID <= 0) { return; }
            if (pcCategory.ProductSource != Enum.ProductSource.PublicProduct) { return; }

            //获取所有使用积分商城的商场信息
            List<MallConfig> mallConfigList = GetUsePCLMallConfig(mConfig);

            foreach (var mallConfig in mallConfigList)
            {
                AddUpdateProductChosenCategory(pcCategory, mallConfig.MallID, isUpdateDisplayOnIndex);
            }
        }

        private void AddUpdateProductChosenCategory(ProductChosenCategory pcCategory, long mallID, bool isUpdateDisplayOnIndex = false)
        {

            ProductChosenCategory selfPCC = ProductChosenCategoryRep.GetSelfByLinkedID(mallID, pcCategory.ID);

            if (selfPCC != null && selfPCC.ID > 0)
            {
                #region 更新

                selfPCC.Name = pcCategory.Name;
                selfPCC.DisplayType = pcCategory.DisplayType;
                selfPCC.Photo = pcCategory.Photo;
                selfPCC.IsSmallest = pcCategory.IsSmallest;

                if (isUpdateDisplayOnIndex)
                {
                    selfPCC.IsDisplayOnIndex = pcCategory.IsDisplayOnIndex;
                }

                selfPCC.DisplayOnIndexCount = pcCategory.DisplayOnIndexCount;
                selfPCC.Photo_Decorate = pcCategory.Photo_Decorate;
                selfPCC.Status = pcCategory.Status;
                selfPCC.UpdateTime = pcCategory.UpdateTime;
                selfPCC.Updator = pcCategory.Updator;
                selfPCC.UpdatorID = pcCategory.UpdatorID;

                ProductChosenCategoryRep.UpdateOne(x => x.ID == selfPCC.ID, selfPCC);

                #endregion
            }
            else
            {
                #region 新增

                selfPCC = ModelConverter.ConvertObject<ProductChosenCategory, ProductChosenCategory>(pcCategory);
                selfPCC.ID = 0;
                selfPCC.MallID = mallID;
                selfPCC.LinkedID = pcCategory.ID;
                selfPCC.ProductSource = Enum.ProductSource.SelfCreated;
                selfPCC.CreateTime = DateTime.Now;
                selfPCC.Creator = CREATOR;
                selfPCC.CreatorID = CREATEID;
                selfPCC.UpdateTime = selfPCC.CreateTime;
                selfPCC.Updator = selfPCC.Creator;
                selfPCC.UpdatorID = selfPCC.CreatorID;

                //重写rank值，默认排序在最后
                var rank = 1;

                var list = ProductChosenCategoryRep.GetList(r => r.MallID == mallID && r.ParentID == 0).ToList();

                if (list.Count > 0)
                {
                    rank = list.Max(r => r.Rank) + 1;
                }
                selfPCC.Rank = rank;

                ProductChosenCategoryRep.Insert(selfPCC);

                #endregion
            }
        }
        #endregion

        #region 公共库 精选商品 新增 时 与各个商场之间的数据同步
        /// <summary>
        /// 公共库 精选商品 新增 时 与各个商场之间的数据同步
        /// </summary>
        /// <param name="pclProductChosenList">公共层 精选商品集合</param>
        /// <param name="mConfig">商场基础配置实体</param>
        public void ConductProductChosen(List<ProductChosen> pclProductChosenList, MallConfig mConfig = null)
        {
            if (pclProductChosenList == null || pclProductChosenList.Count == 0) { return; }
            if (pclProductChosenList.FirstOrDefault(x => x.ProductSource != Enum.ProductSource.PublicProduct) != null) { return; }

            //long pclProductChosenCategoryID = pclProductChosenList.First().CategoryID;

            List<long> pclProductChosenIDs = pclProductChosenList.Select(x => x.CategoryID).Distinct().ToList();

            //获取所有使用积分商城的商场信息
            List<MallConfig> mallConfigList = GetUsePCLMallConfig(mConfig);

            foreach (var mallConfig in mallConfigList)
            {
                foreach (var pclProductChosenCategoryID in pclProductChosenIDs)
                {
                    var targetProductChosenList = pclProductChosenList.Where(x => x.CategoryID == pclProductChosenCategoryID).ToList();
                    AddUpdateProductChosen(targetProductChosenList, pclProductChosenCategoryID, mallConfig.MallID);
                }
            }
        }

        private void AddUpdateProductChosen(List<ProductChosen> pclProductChosenList, long pclProductChosenCategoryID, long mallID)
        {
            //精选商品对应的商品ID集合
            IEnumerable<long> productIDs = pclProductChosenList.Select(x => x.ItemID).Distinct().ToList();
            //精选商品主键ID集合
            IEnumerable<long> productChosenIDs = pclProductChosenList.Select(x => x.ID);

            //获取选择的精选商品对应的聚合分类实体
            ProductChosenCategory selfProductChosenCategory = ProductChosenCategoryRep.GetSelfByLinkedID(mallID, pclProductChosenCategoryID);
            if (selfProductChosenCategory == null || selfProductChosenCategory.ID <= 0) { return; }

            //获取选择的精选商品集合在本商场中对应的价格体系集合
            List<ProductSpecExpenses> defaultSpecExpensesList = GetSelfDefaultListByPubs(productIDs, mallID);
            //if (defaultSpecExpensesList == null || defaultSpecExpensesList.Count == 0) { return; }

            //防止重复新增
            List<ProductChosen> selfProductChosenList = ProductChosenRep.GetSelfListByLinkedIDs(mallID, productChosenIDs);
            if (selfProductChosenList == null) { selfProductChosenList = new List<ProductChosen>(); }

            //需要新增到商场中的精选商品信息集合
            List<ProductChosen> needInsertList = new List<ProductChosen>();

            foreach (var pclProductChosen in pclProductChosenList)
            {
                ProductChosen needInsert = selfProductChosenList.FirstOrDefault(x => x.LinkedID == pclProductChosen.ID);
                //如果商场不存在对应的精选商品，则新增一条
                if (needInsert == null)
                {
                    #region 获取其对应的默认规格的价格体系
                    ProductSpecExpenses defaultSpecExpenses = defaultSpecExpensesList != null ? defaultSpecExpensesList.FirstOrDefault(x => x.ProductID == pclProductChosen.ItemID) : null;
                    if (defaultSpecExpenses == null)
                    {
                        defaultSpecExpenses = new ProductSpecExpenses()
                        {
                            Price = pclProductChosen.Price,
                            MarketPrice = pclProductChosen.MarketPrice,
                            Points = pclProductChosen.Point,
                            SumPrice = pclProductChosen.MarketPrice
                        };
                    }
                    #endregion

                    #region 创建商场自己的精选商品实体
                    needInsert = new ProductChosen()
                    {
                        CategoryID = selfProductChosenCategory.ID,
                        IsDisplayOnIndex = pclProductChosen.IsDisplayOnIndex,
                        ItemID = pclProductChosen.ItemID,
                        LinkedID = pclProductChosen.ID,
                        MallID = mallID,
                        MarketPrice = defaultSpecExpenses.MarketPrice,
                        Point = defaultSpecExpenses.Points,
                        Price = defaultSpecExpenses.Price,
                        Code = pclProductChosen.Code,
                        ContentType = pclProductChosen.ContentType,
                        Type = pclProductChosen.Type,
                        CreateTime = DateTime.Now,
                        Creator = CREATOR,
                        CreatorID = CREATEID,
                        EName = pclProductChosen.EName,
                        Name = pclProductChosen.Name,
                        Photo = pclProductChosen.Photo,
                        ProductSource = Enum.ProductSource.SelfCreated,
                        Rank = pclProductChosen.Rank,
                        Status = Mc.Mall.Enum.Status.Normal,
                        Title = pclProductChosen.Title,
                        UpdateTime = DateTime.Now,
                        Updator = CREATOR,
                        UpdatorID = CREATEID
                    };

                    #region  如果仅是用于展示的系统组件链接，则需要给每个商场都生成一个对应的系统组件ID
                    if (pclProductChosen.Type == Enum.ItemType.AdShow && pclProductChosen.SysfunctionResID > 0)
                    {
                        var sysfunctionRes = GetSysfunctionRes(new List<long>() { pclProductChosen.SysfunctionResID }).FirstOrDefault();

                        sysfunctionRes.ID = 0;
                        sysfunctionRes.MallID = mallID;

                        var returnResIDs = UploadSysfunctionRes(new List<SysfunctionResModel>() { sysfunctionRes });

                        needInsert.SysfunctionResID = returnResIDs.Count > 0 ? returnResIDs[0] : 0;
                    }
                    #endregion

                    needInsertList.Add(needInsert);
                    #endregion
                }
                else//如果商场存在对应的精选商品，则更新它
                {
                    needInsert.Title = pclProductChosen.Title;
                    needInsert.IsDisplayOnIndex = pclProductChosen.IsDisplayOnIndex;
                    needInsert.Photo = pclProductChosen.Photo;
                    needInsert.EName = pclProductChosen.EName;
                    needInsert.Name = pclProductChosen.Name;
                    needInsert.Rank = pclProductChosen.Rank;
                    needInsert.Status = pclProductChosen.Status;

                    #region 同步更新各商场的SysfunctionRes内容
                    if (pclProductChosen.Type == Enum.ItemType.AdShow && pclProductChosen.SysfunctionResID > 0)
                    {
                        var sysfunctionRes = GetSysfunctionRes(new List<long>() { pclProductChosen.SysfunctionResID }).FirstOrDefault();

                        sysfunctionRes.ID = (needInsert.SysfunctionResID != 0 && needInsert.SysfunctionResID == pclProductChosen.SysfunctionResID) ? 0 : needInsert.SysfunctionResID;
                        sysfunctionRes.MallID = mallID;

                        var returnResIDs = UploadSysfunctionRes(new List<SysfunctionResModel>() { sysfunctionRes });

                        needInsert.SysfunctionResID = returnResIDs.Count > 0 ? returnResIDs[0] : 0;
                    }

                    #endregion

                    ProductChosenRep.UpdateOne(x => x.ID == needInsert.ID, needInsert);
                }
            }
            if (needInsertList.Count > 0)
            {
                ProductChosenRep.InsertBatch(needInsertList);
            }
        }

        #region 上传/获取 跳转链接内容
        /// <summary>
        /// 上传 跳转链接内容
        /// </summary>
        /// <param name="sysfunctionRes">配置的跳转链接内容</param>
        /// <returns>跳转链接内容对应主键</returns>
        public List<long> UploadSysfunctionRes(List<Mc.Mall.Service.ContractModel.SysfunctionResModel> sysfunctionResList)
        {
            if (sysfunctionResList.Count <= 0) { return new List<long>(); }
            var updateSysRequest = new Mc.Mall.Service.ContractModel.UpdateSysfunctionResRequest() { UpdateList = sysfunctionResList };
            var updateSysResponse = Mc.Mall.Client.APIClient.GetInstance.UpdateSysfunctionRes(updateSysRequest);
            if (updateSysResponse.Code != (int)CodeEnum.Success)
            {
                throw new Exception(string.Format("上传 跳转链接 内容失败，{0}", updateSysResponse.Message));
            }
            return updateSysResponse.Data;
        }

        /// <summary>
        /// 获取 跳转链接内容
        /// </summary>
        /// <param name="resIDs"></param>
        /// <returns></returns>
        public List<SysfunctionResModel> GetSysfunctionRes(List<long> resIDs)
        {
            var response = new List<SysfunctionResModel>();
            if (resIDs.Count < 1)
            {
                return response;
            }

            var getSysResponse = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionResList(new Mc.Mall.Service.ContractModel.GetSysfunctionResListRequest()
            {
                ResIDList = resIDs
            });
            if (getSysResponse.Code == (int)CodeEnum.Success && getSysResponse.Data != null && getSysResponse.Data.Count == 1)
            {
                response = getSysResponse.Data;
            }
            return response;
        }
        #endregion

        #region 获取 公共商品库 配置的精选商品对应的 本商场的默认价格体系
        /// <summary>
        /// 获取 公共商品库 配置的精选商品对应的 本商场的默认价格体系
        /// </summary>
        /// <param name="productIDs">商品ID集合</param>
        /// <param name="mallID">商场ID</param>
        /// <returns>本商场指定商品集合对应的默认规格集合</returns>
        private List<ProductSpecExpenses> GetSelfDefaultListByPubs(IEnumerable<long> productIDs, long mallID)
        {
            using (UnitOfWork context = new UnitOfWork())
            {
                //获取其对应的默认规格集合（公共商品）
                List<ProductSpec> specList = context.ProductSpec.GetList(x => x.MallID == 0 && productIDs.Contains(x.ProductID) && x.Status == Mc.Mall.Enum.Status.Normal).ToList();
                if (specList == null || specList.Count == 0) { return null; }

                #region 默认规格处理（兼容无默认规格的商品）
                List<long> defaultSpecIDs = new List<long>(specList.Count);
                foreach (var productID in productIDs)
                {
                    List<ProductSpec> oneProductSpecList = specList.Where(x => x.ProductID == productID).ToList();
                    ProductSpec defaultSpec = oneProductSpecList.FirstOrDefault(x => x.IsDefault);
                    if (defaultSpec == null)
                    {
                        defaultSpec = oneProductSpecList.FirstOrDefault();
                    }
                    if (defaultSpec != null)
                    {
                        defaultSpecIDs.Add(defaultSpec.ID);
                    }
                }
                #endregion

                //获取默认规格集合 对应的本商场的价格体系配置
                List<ProductSpecExpenses> specExpenseList = context.ProductSpecExpenses.GetList(x => x.MallID == mallID && productIDs.Contains(x.ProductID) && defaultSpecIDs.Contains(x.ProductSpecID) && x.Status == Mc.Mall.Enum.Status.Normal).ToList();

                return specExpenseList;
            }
        }
        #endregion

        #endregion

        #region 新商场 公共库 数据同步
        /// <summary>
        /// 新商场 公共库 数据同步
        /// </summary>
        /// <param name="mallID"></param>
        public string ConductMall(MallConfig mallConfig, ProductSource3TP? source3TP = null)
        {
            if (!mallConfig.IsUsePCL)
            {
                return "该商场不使用公共库，无需同步";
            }

            string syncMessage = "1. 开始同步公共商品库数据";
            try
            {
                #region 获取所有公共商品信息
                syncMessage += "2. 获取所有公共商品信息";
                List<ProductSource3TP> productSource3TPList = productSyncConfigRep.Get3TPsByMallID(mallConfig.MallID);
                if (source3TP.HasValue)
                {
                    productSource3TPList = productSource3TPList.Where(x => x == source3TP.Value).ToList();
                }
                List<Product> productList = null;
                using (UnitOfWork context = new UnitOfWork())
                {
                    productList = context.ProductRep.GetList(x => x.ProductSource == Enum.ProductSource.PublicProduct && productSource3TPList.Contains(x.ProductSource3TP) && x.Status != Mc.Mall.Enum.Status.Deleted).ToList();
                }
                IEnumerable<long> productIDs = productList.Select(x => x.ID);
                #endregion

                #region  商场对应的价格体系同步
                syncMessage += "3. 商场对应的价格体系同步";
                using (ShoppingMall.Repository.EFContext context = new ShoppingMall.Repository.EFContext())
                {
                    foreach (var product in productList)
                    {
                        //ProductSpecExpenses defaultSpecExpenses = ConductProductSpecExpenses(mallConfig, product, null, context);
                        ProductSpecExpenses defaultSpecExpenses = SkuSyncBusiness.GetInstance.ConductProductSpecExpenses(mallConfig, product, null, context);
                    }
                }

                #endregion

                #region 获取 商品分类（里面包括精选商品）

                syncMessage += "4. 获取公共商品商品分类";
                List<CustomerCategory> categoryList = CustomerCategoryRep.GetPublic();
                categoryList = categoryList.OrderByDescending(x => x.IsParent).ToList();  //新增时先增加父级 商品分类

                ////获取 公共商品 与商品分类 对应关系
                //List<ProductCategoryMap> pcMapList = ProductCategoryMapRep.GetListByProductIDs(mallID, productIDs);

                #endregion

                #region 获取公共商品 聚合分类 以及 其下的 精选商品

                syncMessage += "5. 获取公共商品聚合分类以及其下的精选商品";
                //聚合分类
                List<ProductChosenCategory> pcCategoryList = ProductChosenCategoryRep.GetByPublic();
                //所有聚合分类下的精选商品
                List<ProductChosen> chosenProductList = ProductChosenRep.GetPublic();
                #endregion

                #region 做数据同步

                #region 商品分类同步
                syncMessage += "6. 做数据同步 - 商品分类同步";
                foreach (var category in categoryList)
                {
                    ConductCustomerCategory(category, mallConfig);
                }
                #endregion

                #region 公共商品 与商品分类 对应关系 同步
                syncMessage += "7. 做数据同步 - 公共商品与商品分类对应关系同步";
                foreach (var product in productList)
                {
                    ConductProductCategoryMap(product.ID, mallConfig);
                }
                #endregion

                #region 聚合分类 及 其下的 精选商品 同步
                syncMessage += "8. 做数据同步 - 聚合分类及其下的精选商品同步";
                //聚合分类
                foreach (var pcCategory in pcCategoryList)
                {
                    ConductProductChosenCategory(pcCategory, mallConfig);
                }
                //精选商品
                ConductProductChosen(chosenProductList, mallConfig);
                #endregion

                #endregion

                return syncMessage;
            }
            catch (Exception ex)
            {
                syncMessage = ex.ToString();
                return syncMessage;
            }
        }
        #endregion

        #region 清除指定商场的公共库同步的数据
        /// <summary>
        /// 清除指定商场的公共库同步的数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="flush">是否要做特殊刷数据处理</param>
        /// <returns></returns>
        public Result PCLClear(long mallID)
        {
            Result result = new Result();

            if (mallID <= 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "请输入正确的MallID";
                return result;
            }

            List<string> msgList = new List<string>();

            #region 1. 清除公共库同步的商品价格体系
            using (UnitOfWork context = new UnitOfWork())
            {
                context.ProductSpecExpenses.DeletePCLForMallID(mallID);
                context.ProductSpecExpenses.Save();
                msgList.Add("清除公共库同步的商品价格体系 完成");
            }
            #endregion

            #region 2. 清除商品分类数据
            CustomerCategoryRep.DeleteMany(x => x.MallID == mallID && x.LinkedID > 0);
            msgList.Add("清除商品分类数据 完成");
            #endregion

            #region 3. 清除公共商品与商品分类对应关系数据
            ProductCategoryMapRep.DeleteMany(x => x.MallID == mallID && x.LinkedID > 0);
            msgList.Add("清除公共商品与商品分类对应关系数据 完成");
            #endregion

            #region 4. 清除精选商品的分类数据
            ProductChosenCategoryRep.DeleteMany(x => x.MallID == mallID && x.LinkedID > 0);
            msgList.Add("清除精选商品的分类数据 完成");
            #endregion

            #region 5. 清除精选商品数据
            ProductChosenRep.DeleteMany(x => x.MallID == mallID && x.LinkedID > 0);
            msgList.Add("清除精选商品的分类数据 完成");
            #endregion

            #region 6. 处理商场基础设置数据
            //清除数据商场禁止使用公共库
            var mallConfigOneFilter = MallConfigRepository.Filter.Where(x => x.MallID == mallID);
            var mallConfigOneUpdate = MallConfigRepository.Update.Set(x => x.IsUsePCL, false);
            MallConfigRep.UpdateOne(mallConfigOneFilter, mallConfigOneUpdate);
            SkuSyncBusiness.GetInstance.ClearSyncConfigByMall(mallID);
            msgList.Add("清除数据商场禁止使用公共库 完成");
            #endregion

            result.Message = string.Join("；", msgList);
            return result;
        }
        #endregion

        #region 新增渠道时，同步批量改价记录
        /// <summary>
        /// 同步批量改价记录
        /// </summary>
        /// <param name="productChannel"></param>
        public void ConductChannelPriceScale(ProductChannel productChannel)
        {
            //获取设置过‘全部’批量改价类型的记录
            var scaleRecordList = RecordBusiness.GetInstance.GetPriceScalesForSync();
            var mallScaleRecordGroup = scaleRecordList.Where(x => x.ScaleType == Enum.ScaleType.Point).OrderByDescending(x => x.ID).GroupBy(x => x.MallID);
            var mallScaleRecordList = mallScaleRecordGroup.Select(x => x.FirstOrDefault()).ToList();
            List<Entity.Record.PriceScaleRecord> priceScaleRecords = new List<Entity.Record.PriceScaleRecord>();
            foreach (var scaleRecord in mallScaleRecordList)
            {
                priceScaleRecords.Add(new Entity.Record.PriceScaleRecord()
                {
                    MallID = scaleRecord.MallID,
                    ChannelID = productChannel.ID,
                    Scale = scaleRecord.Scale,
                    CreateTime = DateTime.Now,
                    ScaleType = Enum.ScaleType.Point,
                    Creator = CREATOR,
                    CreatorID = CREATEID,
                    UpdateTime = DateTime.Now,
                    Updator = CREATOR,
                    UpdatorID = CREATEID,
                });
                var priceScaleRecord = scaleRecordList.OrderByDescending(x => x.ID).FirstOrDefault(x => x.ScaleType == Enum.ScaleType.SumPrice);
                if (priceScaleRecord != null)
                {
                    priceScaleRecords.Add(new Entity.Record.PriceScaleRecord()
                    {
                        MallID = scaleRecord.MallID,
                        ChannelID = productChannel.ID,
                        Scale = priceScaleRecord.Scale,
                        CreateTime = DateTime.Now,
                        ScaleType = Enum.ScaleType.SumPrice,
                        Creator = CREATOR,
                        CreatorID = CREATEID,
                        UpdateTime = DateTime.Now,
                        Updator = CREATOR,
                        UpdatorID = CREATEID,
                    });
                }
            }

            RecordBusiness.GetInstance.InsertBatch(priceScaleRecords);
        }
        #endregion

        #region 海库 JDPOP店商品导入

        /// <summary>
        /// 获取导入记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PageResult<List<JDPOPHKImportRecord>> GetImportList(GetJDPOPHKRecordRequest request)
        {
            var tup = jDPOPHKImportRecordRep.GetList(request.SkuID, request.ImportStatus, request.PageIndex, request.PageSize);
            var data = new PageResult<List<JDPOPHKImportRecord>>();
            data.Count = (int)tup.Item1;
            data.Data = tup.Item2;
            return data;
        }

        /// <summary>
        /// 京东POP店商品导入
        /// </summary>
        /// <param name="inputStream"></param>
        /// <param name="categoryIds"></param>
        /// <param name="isXlsx"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public Result ImportJDPOPProduct(Stream inputStream, string categoryIds, bool isXlsx, Mc.MPUserIdentity.ContractModel.CMSUserSModel currentCMSUser)
        {
            List<long> categoryIdList = categoryIds.Split(',').Select(x => Convert.ToInt64(x)).ToList();

            var res = GetExcelData(inputStream, categoryIdList, isXlsx, currentCMSUser);
            if (res.Code != CodeEnum.Success)
            {
                return Result.Error(res.Code, res.Message);
            }
            List<JDPOPHKImportRecord> skuList = res.Data;
            if (skuList.Count == 0)
            {
                return Result.Error(CodeEnum.ParamError, "未获取到excel数据，请检查");
            }
            jDPOPHKImportRecordRep.InsertBatch(skuList);
            return Result.Success("导入中，请稍查看导入结果");
        }

        /// <summary>
        /// 获取excel内容
        /// </summary>
        /// <param name="fs"></param>
        /// <param name="isXlsx"></param>
        /// <returns></returns>
        private Result<List<JDPOPHKImportRecord>> GetExcelData(Stream fs, List<long> categoryIdList, bool isXlsx, Mc.MPUserIdentity.ContractModel.CMSUserSModel currentCMSUser)
        {
            IWorkbook workbook;
            if (isXlsx) { workbook = new XSSFWorkbook(fs); }
            else { workbook = new HSSFWorkbook(fs); }
            ISheet sheet = workbook.GetSheetAt(0);
            var list = new List<JDPOPHKImportRecord>();
            ProductChannel channel = null;
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    channel = work.ProductChannelRep.Get(x => x.SourceType == ProductSource3TP.JDInternational);
                }
                if (channel == null)
                {
                    return Result<List<JDPOPHKImportRecord>>.Error(CodeEnum.Error, "请先配置相关渠道信息");
                }
                //数据
                for (int i = sheet.FirstRowNum + 1; i <= sheet.LastRowNum; i++)
                {
                    var skuId = sheet.GetRow(i).GetCell(0) == null ? "" : sheet.GetRow(i).GetCell(0).ToString();
                    var warehouseCode = sheet.GetRow(i).GetCell(1) == null ? "" : sheet.GetRow(i).GetCell(1).ToString();
                    if (string.IsNullOrWhiteSpace(skuId) || string.IsNullOrWhiteSpace(warehouseCode))
                    {
                        return Result<List<JDPOPHKImportRecord>>.Error(CodeEnum.ParamError, $"第{i}行数据不完成，请检查后上传");
                    }
                    list.Add(new JDPOPHKImportRecord(skuId.Trim(), warehouseCode, categoryIdList, channel.ID, channel.DeliverTemplateID, currentCMSUser.ID, currentCMSUser.NickName));
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Result<List<JDPOPHKImportRecord>>.Success(list);
        }
        #endregion

        #region 集团层

        /// <summary>
        /// 公共库 商品分类 新增/编辑 与各个商场之间的数据同步
        /// </summary>
        /// <param name="category">公共库 商品分类</param>
        /// <param name="mConfig">商场基础配置（传入则同步指定商场，不传则同步所有商场）</param>
        public void ConductCustomerCategoryForGroup(CustomerCategory category, MallConfig mConfig = null)
        {
            if (category == null || category.ID <= 0) { return; }

            //获取所有使用积分商城的商场信息
            List<MallConfig> mallConfigList = SkuSyncBusiness.GetInstance.GetUseGroupMallConfig(mConfig);

            #region 循环 处理 每个商场中跟 此分类 相关的数据
            foreach (var mallConfig in mallConfigList)
            {
                AddOrUpdateCustomerCategoryForGroup(category, mallConfig.MallID);
            }
            #endregion
        }


        /// <summary>
        /// 新增 或 修改 本商场中对应的 公共库 商品分类
        /// </summary>
        /// <param name="mConfig">商场基础配置</param>
        /// <param name="category">公共库商品分类</param>
        private void AddOrUpdateCustomerCategoryForGroup(CustomerCategory category, long mallID)
        {
            var selfCategory = CustomerCategoryRep.GetByLinkID(mallID, category.ID);
            //没有对应，则新增
            if (selfCategory == null)
            {
                selfCategory = ModelConverter.ConvertObject<CustomerCategory, CustomerCategory>(category);
                selfCategory.ID = 0;
                selfCategory.ProductSource = Enum.ProductSource.SelfCreated;
                selfCategory.LinkedID = category.ID;
                selfCategory.MallID = mallID;
                selfCategory.GroupID = category.GroupID;
                //如果新增的是二级分类，则需要去找到其对应的本商场的一级分类
                if (!selfCategory.IsParent)
                {
                    var selfOneCategory = CustomerCategoryRep.GetByLinkID(mallID, category.ParentID);
                    selfCategory.ParentID = selfOneCategory.ID;
                }
                //selfCategory.SysfunctionResID = category.SysfunctionResID;

                #region 重新生成SysfunctionResID
                if (category.SysfunctionResID > 0)
                {
                    var resData = GetSysfunctionRes(new List<long>() { category.SysfunctionResID }).FirstOrDefault();
                    resData.ID = 0;
                    resData.MallID = mallID;

                    var resIDs = UploadSysfunctionRes(new List<SysfunctionResModel>() { resData });

                    if (resIDs.Count > 0)
                    {
                        selfCategory.SysfunctionResID = resIDs[0];
                    }

                }
                #endregion

                CustomerCategoryRep.Insert(selfCategory);
            }
            else //有对应，则修改
            {
                selfCategory.Description = category.Description;
                selfCategory.IsSupportJumpOtherUrl = category.IsSupportJumpOtherUrl;
                selfCategory.Name = category.Name;
                selfCategory.Picture = category.Picture;
                selfCategory.Rank = category.Rank;
                selfCategory.Status = category.Status;

                #region 重新更新SysfunctionRes
                if (category.SysfunctionResID > 0)
                {
                    var resData = GetSysfunctionRes(new List<long>() { category.SysfunctionResID }).FirstOrDefault();

                    resData.ID = (selfCategory.SysfunctionResID != 0 && selfCategory.SysfunctionResID == category.SysfunctionResID) ? 0 : selfCategory.SysfunctionResID;
                    resData.MallID = mallID;

                    var resIDs = UploadSysfunctionRes(new List<SysfunctionResModel>() { resData });

                    if (resIDs.Count > 0)
                    {
                        selfCategory.SysfunctionResID = resIDs[0];
                    }

                }
                #endregion

                CustomerCategoryRep.UpdateOne(x => x.ID == selfCategory.ID, selfCategory);
            }
        }

        public string ConductMallForGroup(MallConfig mallConfig, long channelId, long userId, string userName)
        {
            if (mallConfig == null || !mallConfig.IsUseGroup || mallConfig.GroupID == 0)
            {
                return "该商场不使用集团公共库，无需同步";
            }

            string syncMessage = "1. 开始同步集团公共商品库数据";
            List<long> channelIdList = new List<long>();
            if (channelId > 0)
            {
                channelIdList.Add(channelId);
            }
            else
            {
                var platformBrokerageConfigList = platformBrokerageConfigRep.GetListByMallID(mallConfig.GroupID, mallConfig.MallID);
                channelIdList = platformBrokerageConfigList.Select(x => x.ProductChannelID).ToList();
            }
            try
            {
                #region 获取所有公共商品信息
                syncMessage += "2. 获取所集团有公共商品信息";

                List<Product> productList = new List<Product>();
                if (channelIdList.Count > 0)
                {
                    using (UnitOfWork context = new UnitOfWork())
                    {
                        productList = context.ProductRep.GetList(x => x.GroupID == mallConfig.GroupID && x.MallID != mallConfig.MallID && channelIdList.Contains(x.ChannelID) && x.Status != Mc.Mall.Enum.Status.Deleted).ToList();
                    }
                }
                #endregion

                #region 获取 商品分类（里面包括精选商品）
                syncMessage += "3. 获取公共商品商品分类";
                List<CustomerCategory> categoryList = CustomerCategoryRep.GetGroupPublic(mallConfig.GroupID);
                categoryList = categoryList.OrderByDescending(x => x.IsParent).ToList();  //新增时先增加父级 商品分类

                #endregion


                #region 商品分类同步
                syncMessage += "4. 做数据同步 - 商品分类同步";
                foreach (var category in categoryList)
                {
                    ConductCustomerCategoryForGroup(category, mallConfig);
                }
                #endregion
                #region 公共商品 与商品分类 对应关系 同步
                syncMessage += "5. 做数据同步 - 公共商品与商品分类对应关系同步";
                foreach (var product in productList)
                {

                    SkuSyncBusiness.GetInstance.ConductGroupProduct(product, mallConfig, userId, userName);
                }
                #endregion

                return syncMessage;
            }
            catch (Exception ex)
            {
                syncMessage = ex.ToString();
                return syncMessage;
            }
        }

 





        #endregion
    }
}
