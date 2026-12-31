using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Enum;
using Newtonsoft.Json;
using MongoDB.Driver;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Request.Product;
using ShoppingMall.ThirdParty.Service.Impl.RMIS;
using ShoppingMall.General;
using System.Text.RegularExpressions;
using ShoppingMall.Entity.Other;
using ShoppingMall.General.Kuaidi100.SDK.Request;
using Mallcoo.Lib.Enum;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Response.Product;
using ShoppingMall.Web.Util;

namespace ShoppingMall.CMS.Business
{
    public class ShopProductBusiness
    {
        #region GetInstance

        private static Lazy<ShopProductBusiness> _instance = new Lazy<ShopProductBusiness>(() => new ShopProductBusiness());
        public static ShopProductBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        ProductCategoryMapRepository ProductCategoryMapRep
        {
            get { return RepositoryContainer.Resolve<ProductCategoryMapRepository>(); }
        }


        PhotoRepository PhotoRep
        {
            get { return RepositoryContainer.Resolve<PhotoRepository>(); }
        }

        /// <summary>
        /// 属性
        /// </summary>
        ProductTypePropertyBasicRepository ProductTypePropertyBasicRep
        {
            get { return RepositoryContainer.Resolve<ProductTypePropertyBasicRepository>(); }
        }

        ProductTypePropertyValueBasicRepository ProductTypePropertyValueBasicRep
        {
            get { return RepositoryContainer.Resolve<ProductTypePropertyValueBasicRepository>(); }
        }

        ProductChosenRepository ProductChosenRep
        {
            get { return RepositoryContainer.Resolve<ProductChosenRepository>(); }
        }

        VideoRepository VideoRepo => RepositoryContainer.Resolve<VideoRepository>();

        StorePickUpConfigRepository StorePickUpConfigRep => RepositoryContainer.Resolve<StorePickUpConfigRepository>();

        /// <summary>
        /// 操作日志
        /// </summary>
        private OperationLogRepo OperationLogRepo => RepositoryContainer.Resolve<OperationLogRepo>();

        /// <summary>
        /// 规格券绑定关系仓储
        /// </summary>
        private SpecCouponRepository SpecCouponRep => RepositoryContainer.Resolve<SpecCouponRepository>();

        /// <summary>
        /// 发券任务
        /// </summary>
        private SendCouponTaskRepository SendCouponTaskRep => RepositoryContainer.Resolve<SendCouponTaskRepository>();

        /// <summary>
        /// 商品拓展表
        /// </summary>
        ProductExpandRepository expandRep => RepositoryContainer.Resolve<ProductExpandRepository>();

        /// <summary>
        /// 昂捷商品同步
        /// </summary>
        RMISSyncTaskRepository RMISSyncTaskRep => RepositoryContainer.Resolve<RMISSyncTaskRepository>();

        /// <summary>
        /// 商品相关消息提醒任务
        /// </summary>
        ProductNoticeTaskRepository productNoticeTaskRep => RepositoryContainer.Resolve<ProductNoticeTaskRepository>();

        /// <summary>
        /// 电商 商户表 仓储
        /// </summary>
        private ShopShowConfigRepository shopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        /// <summary>
        /// 商户自提预约时间配置
        /// </summary>
        private ShopPickUpTimeConfigRepository shopPickUpTimeConfigRep => RepositoryContainer.Resolve<ShopPickUpTimeConfigRepository>();


        /// <summary>
        /// 新增/编辑 商品
        /// </summary>
        /// <param name="entity">商品信息Model</param>
        /// <param name="user">操作用户Model</param>
        /// <returns></returns>
        public Result<long> AddUpdate(ProductAddUpdateModel entity, OperatorUser user, bool isMallCoo = false)
        {
            var result = new Result<long>();
            //数据校验
            var checkResult = CheckProduct(entity, isMallCoo);
            if (checkResult.Code != CodeEnum.Success)
            {
                result.SetError(checkResult.Message);
                return result;
            }
            try
            {

                //猫管家的限购还没有做，此处接口做一下兼容，后续可以去掉
                if (entity.Product.HasQtyLimit && entity.Product.QtyLimitType == 0)
                {
                    entity.Product.QtyLimitType = QtyLimitTypeEnum.TotalLimit;
                }
                if (entity.Product.ID > 0)
                {
                    CommonUpdateProductLogic(entity, user, isMallCoo);
                    result.Data = entity.Product.ID;
                }
                else
                {
                    result.Data = CommonAddProductLogic(entity, user);
                }

                return result;
            }
            catch (Exception ex)
            {
                result.SetException(ex);
                return result;
            }
        }


        /// <summary>
        /// 标准新增商品逻辑
        /// 1。商户自建
        /// 2。商户层从公共商品库导入
        /// 3。公共商品库创建
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        private long CommonAddProductLogic(BusinessModel.ProductAddUpdateModel entity, OperatorUser user)
        {
            #region 基础数据获取和数据校验

            ProductCouponType productCouponType = ProductCouponType.MallCoupon;
            if (entity.Product.ProductPrepaidType == ProductPrepaidType.Coupon)
            {
                var shopConfig = ShopShowConfigBusiness.GetInstance.GetShopShowConfigByShopID(entity.Product.MallID, entity.Product.ShopID);
                if (shopConfig == null || shopConfig.Data == null || shopConfig.Data.IsMallShop == false)
                {
                    //商户第一次新增商品的时候，没有shopConfig数据，默认为普通商户即可。
                    productCouponType = ProductCouponType.ShopCoupon;
                }
            }

            //TODO
            if (entity.Product.ProductSource3TP == ProductSource3TP.JDCPT || entity.Product.ProductSource3TP == ProductSource3TP.JD || entity.Product.ProductSource3TP == ProductSource3TP.JDVOP
                 || entity.Product.ProductSource3TP == ProductSource3TP.JDWorldwide)
            {
                throw new Exception("京东江湖商品、京东开普勒商品、京东VOP商品、京东全球购商品 不支持手动加入商品库");
            }

            #endregion

            #region Add

            List<SpecCoupon> specCoupons = new List<SpecCoupon>();
            using (UnitOfWork work = new UnitOfWork())
            {
                try
                {
                    #region 商品

                    Product same = null;

                    #region 商品名称重复性校验
                    if (entity.Product.ProductSource == ProductSource.PublicProduct)
                    {
                        same = work.ProductRep.Get(r => r.Name == entity.Product.Name && r.ProductSource == ProductSource.PublicProduct && r.Status != Mallcoo.Lib.Enum.Status.Deleted);
                    }
                    else
                    {
                        same = work.ProductRep.Get(r => r.MallID == entity.Product.MallID && r.ShopID == entity.Product.ShopID && r.Name == entity.Product.Name && r.ProductSource == ProductSource.SelfCreated && r.Status != Mallcoo.Lib.Enum.Status.Deleted);
                    }

                    if (same != null)
                    {
                        throw new Exception("商品名称重复");
                    }
                    #endregion
                    //昂捷商品添加 商品渠道
                    AddEntityChannel(work, entity);

                    //DBA要求一定要非null
                    if (entity.Product.WarehouseCode == null)
                    {
                        entity.Product.WarehouseCode = "";
                    }
                    entity.Product.Creator = user.Name;
                    entity.Product.CreatorID = user.UID;
                    entity.Product.CreateTime = DateTime.Now;
                    entity.Product.Updator = user.Name;
                    entity.Product.UpdatorID = user.UID;
                    entity.Product.UpdateTime = DateTime.Now;
                    if (entity.Product.ProductPrepaidType == ProductPrepaidType.Coupon && entity.Product.ProductPlatform == ProductPlatformEnum.None)
                    {
                        entity.Product.ProductPlatform = ProductPlatformEnum.McCoupon;
                    }
                    if (entity.Product.ProductPrepaidType == ProductPrepaidType.TakeOut)
                    {
                        entity.Product.DeliverType = DeliverType.StorePickup;
                    }
                    entity.Product = work.ProductRep.Insert(entity.Product);
                    work.Save();

                    #endregion

                    #region 商品规格

                    foreach (var guige in entity.GuiGes)
                    {
                        work.PropertyRep.Insert(new ProductProperty()
                        {
                            Creator = user.Name,
                            CreatorID = user.UID,
                            Updator = user.Name,
                            UpdatorID = user.UID,
                            Name = guige.select,
                            ProductID = entity.Product.ID,
                            ProductTypePropertyID = 0,
                        });
                    }

                    work.Save();
                    var guiges = work.PropertyRep.GetList(r =>
                            r.ProductID == entity.Product.ID && r.Status == Mallcoo.Lib.Enum.Status.Normal)
                        .ToList();
                    foreach (var guige in entity.GuiGes)
                    {
                        var g = guiges.FirstOrDefault(r => r.Name == guige.select);

                        for (int i = 0; i < guige.option.Count; i++)
                        {
                            if (!string.IsNullOrWhiteSpace(guige.option[i].name)) guige.option[i].name = guige.option[i].name.Replace(",", "");
                            if (guige.select == entity.GuiGes[0].select)
                            {
                                var url = "";
                                if (entity.PhotoGuiges.Count > 0)
                                {
                                    url = entity.PhotoGuiges[i];
                                }
                                work.PropertyValueRep.Insert(new ProductPropertyValue()
                                {
                                    Creator = user.Name,
                                    CreatorID = user.UID,
                                    Updator = user.Name,
                                    UpdatorID = user.UID,
                                    Name = guige.option[i].name.TrimStart().TrimEnd(),
                                    ProductPropertyID = g.ID,
                                    ProductPropertyName = g.Name,
                                    ImgUrl = url,
                                    ProductID = entity.Product.ID,
                                    IsSale = true
                                });
                            }
                            else
                            {
                                work.PropertyValueRep.Insert(new ProductPropertyValue()
                                {
                                    Creator = user.Name,
                                    CreatorID = user.UID,
                                    Updator = user.Name,
                                    UpdatorID = user.UID,
                                    Name = guige.option[i].name,
                                    ProductPropertyID = g.ID,
                                    ProductPropertyName = g.Name,
                                    ImgUrl = "",
                                    ProductID = entity.Product.ID,
                                    IsSale = true,
                                });
                            }
                        }
                    }

                    work.Save();

                    #endregion

                    #region 商品规格值

                    var guigeValues = work.PropertyValueRep.GetListByProductID(entity.Product.ID).ToList();

                    //如果规格没有默认规格，则设置第一个为默认规格
                    if (entity.GuiGeDatas.Any(x => x.isDefault) == false)
                    {
                        entity.GuiGeDatas.FirstOrDefault().isDefault = true;
                        entity.GuiGeDatas.FirstOrDefault().isSale = true;
                    }



                    foreach (var item in entity.GuiGeDatas)
                    {
                        item.option1 = item.option1.TrimStart().TrimEnd();

                        var propertyIds = new List<long>();
                        var propertyNames = new List<string>();
                        var propertyValueIds = new List<long>();
                        var propertyValueNames = new List<string>();

                        if (!string.IsNullOrWhiteSpace(item.option1))
                        {
                            item.option1 = item.option1.Replace(",", "");
                            var name = entity.GuiGes[0].select;
                            var id = guiges.FirstOrDefault(r => r.Name == name).ID;
                            propertyIds.Add(id);
                            propertyNames.Add(name);
                            var propertyValueId = guigeValues.FirstOrDefault(r =>
                                r.ProductPropertyID == id && r.Name == item.option1).ID;
                            propertyValueIds.Add(propertyValueId);
                            propertyValueNames.Add(item.option1);
                        }

                        if (!string.IsNullOrWhiteSpace(item.option2))
                        {
                            item.option2 = item.option2.Replace(",", "");
                            var name = entity.GuiGes[1].select;
                            var id = guiges.FirstOrDefault(r => r.Name == name).ID;
                            propertyIds.Add(id);
                            propertyNames.Add(name);
                            var propertyValueId = guigeValues.FirstOrDefault(r =>
                                r.ProductPropertyID == id && r.Name == item.option2).ID;
                            propertyValueIds.Add(propertyValueId);
                            propertyValueNames.Add(item.option2);
                        }

                        if (!string.IsNullOrWhiteSpace(item.option3))
                        {
                            item.option3 = item.option3.Replace(",", "");
                            var name = entity.GuiGes[2].select;
                            var id = guiges.FirstOrDefault(r => r.Name == name).ID;
                            propertyIds.Add(id);
                            propertyNames.Add(name);
                            var propertyValueId = guigeValues.FirstOrDefault(r =>
                                r.ProductPropertyID == id && r.Name == item.option3).ID;
                            propertyValueIds.Add(propertyValueId);
                            propertyValueNames.Add(item.option3);
                        }

                        work.ProductSpec.Insert(new ProductSpec()
                        {
                            Creator = user.Name,
                            CreatorID = user.UID,
                            Updator = user.Name,
                            UpdatorID = user.UID,
                            ProductID = entity.Product.ID,
                            MallID = entity.Product.MallID,
                            ShopID = entity.Product.ShopID,
                            ProductSource3TP = entity.Product.ProductSource3TP,
                            Code = item.code,
                            SaleCount = 0,
                            BasePropertyIds = "",
                            BasePropertyValueIds = "",
                            IsDefault = item.isDefault,
                            IsSale = item.isDefault ? true : item.isSale,//默认规格必须设置为可销售状态
                            PropertyIds = string.Join(",", propertyIds),
                            PropertyNames = string.Join(",", propertyNames),
                            PropertyValueNames = string.Join(",", propertyValueNames),
                            PropertyValueIds = string.Join(",", propertyValueIds),
                            StoreCount = item.stock.Value,
                        });
                    }

                    work.Save();

                    #endregion

                    #region 商品规格价格

                    var productSpecs = work.ProductSpec.GetList(r => r.ProductID == entity.Product.ID && r.Status == Mallcoo.Lib.Enum.Status.Normal, readPreference: EntityFramework.Repository.ReadPreference.Primary).ToList();
                    foreach (var item in entity.GuiGeDatas)
                    {
                        var option = item.GetOption();
                        var productSpec = productSpecs.FirstOrDefault(r => r.PropertyValueNames == option);

                        work.ProductSpecExpenses.Insert(new ProductSpecExpenses()
                        {
                            Creator = user.Name,
                            CreatorID = user.UID,
                            Updator = user.Name,
                            UpdatorID = user.UID,
                            ProductID = entity.Product.ID,
                            MallID = entity.Product.MallID,
                            ExpensesType = Enum.ExpensesType.Cash,
                            MarketPrice = item.marketPrice.HasValue ? item.marketPrice.Value : 0,
                            SumPrice = item.sumPrice.HasValue ? item.sumPrice.Value : 0,
                            Price = item.price.HasValue ? item.price.Value : 0,
                            Points = item.point.HasValue ? item.point.Value : 0,
                            ProductSpecID = productSpec.ID,
                            CostPrice = item.costPrice
                        });

                        #region 电子券数据初始化
                        if (entity.Product.ProductPrepaidType == ProductPrepaidType.Coupon)
                        {
                            foreach (var couponData in item.guigeCouponDatas)
                            {
                                SpecCoupon specCoupon = new SpecCoupon()
                                {
                                    ProductID = productSpec.ProductID,
                                    SpecID = productSpec.ID,
                                    PropertyValueIds = productSpec.PropertyValueIds,
                                    StoreCount = (int)productSpec.StoreCount,
                                    ExpireAutoRefund = item.expireAutoRefund,
                                    AnyRefund = item.anyRefund,
                                    CVRID = couponData.CVRID,
                                    PutInID = 0,
                                    Type = (int)couponData.Type,
                                    TypeName = couponData.TypeName,
                                    ProductCouponType = productCouponType,
                                };
                                specCoupons.Add(specCoupon);
                            }
                        }

                        #endregion
                    }

                    work.Save();

                    #endregion

                    #region 如果是电子券商品，则需要进行库存投放

                    if (entity.Product.ProductPrepaidType == ProductPrepaidType.Coupon)
                    {
                        var addPutinResult = ProductCouponBusiness.GetInstance.AddPutInCoupon(user.UID, user.Name, entity.Product.MallID, entity.Product.ShopID, productCouponType, specCoupons);
                        if (addPutinResult.Code != CodeEnum.Success)
                        {
                            // 投放失败后，需要进行商品信息回滚,：商品、商品属性、商品属性值、商品规格、商品规格价格进行物理删除
                            var rollBackRes = ProductBusiness.GetInstance.RollBackCouponProduct(entity.Product);

                            throw new Exception("券投放失败：" + addPutinResult.Message);
                        }
                        else
                        {
                            SpecCouponRep.InsertBatch(specCoupons);
                        }
                    }


                    #endregion

                    #region 当用户没有填规格时，自动生成一个默认的规格

                    if (entity.GuiGes.Count == 0)
                    {
                        var spec = new ProductSpec()
                        {
                            Creator = user.Name,
                            CreatorID = user.UID,
                            Updator = user.Name,
                            UpdatorID = user.UID,
                            ProductID = entity.Product.ID,
                            MallID = entity.Product.MallID,
                            ShopID = entity.Product.ShopID,
                            Code = entity.Product.Code,
                            SaleCount = 0,
                            BasePropertyIds = "",
                            BasePropertyValueIds = "",
                            IsDefault = true,
                            PropertyIds = "-1",
                            PropertyNames = "",
                            PropertyValueNames = "",
                            PropertyValueIds = "-1",
                            StoreCount = entity.Product.StoreCount,
                        };
                        work.ProductSpec.Insert(spec);
                        work.Save();
                        work.ProductSpecExpenses.Insert(new ProductSpecExpenses()
                        {
                            Creator = user.Name,
                            CreatorID = user.UID,
                            Updator = user.Name,
                            UpdatorID = user.UID,
                            ProductID = entity.Product.ID,
                            ExpensesType = entity.Product.ExpensesType.HasValue
                                ? entity.Product.ExpensesType.Value
                                : Enum.ExpensesType.Cash,
                            MarketPrice = entity.Product.MarketPrice,
                            SumPrice = entity.Product.Price,
                            Points = entity.Product.Bonus.HasValue ? entity.Product.Bonus.Value : 0,
                            Price = entity.Product.Price,
                            CostPrice = entity.Product.Price,
                            ProductSpecID = spec.ID,
                        });
                        work.Save();
                    }

                    #endregion

                    #region 商品描述

                    if (!string.IsNullOrWhiteSpace(entity.Content) || !string.IsNullOrWhiteSpace(entity.ShareTitle))
                    {
                        work.ProductDesc.Insert(new ProductDesc()
                        {
                            Creator = user.Name,
                            CreatorID = user.UID,
                            Updator = user.Name,
                            UpdatorID = user.UID,
                            Desc = entity.Content,
                            ShareTitle = entity.ShareTitle,
                            ProductID = entity.Product.ID,
                        });
                    }

                    work.Save();

                    #endregion
                    if (entity.CategoryIdList?.Count > 0)
                    {
                        foreach (var id in entity.CategoryIdList)
                        {
                            if (id == 0) { continue; }
                            work.ProductCategoryRep.Insert(new ProductCategory(entity.Product.ID, id, user.UID, user.Name));
                        }
                        work.Save();
                    }
                    //保存商品投放渠道
                    SaveProductDeliveryChannel(work, entity.Product, entity.DeliveryChannelType);

                }
                catch (Exception ex)
                {
                    //新增报错则删除
                    if (entity.Product.ID > 0)
                    {
                        entity.Product.Status = Status.Deleted;
                        var specs = work.ProductSpec.GetListByProductID(entity.Product.ID);
                        work.ProductRep.Update(entity.Product);
                        foreach (var spec in specs)
                        {
                            spec.Status = Status.Deleted;
                            spec.UpdateTime = DateTime.Now;
                            spec.Updator = user.Name;
                            spec.UpdatorID = user.UID;
                            work.ProductSpec.Update(spec);
                        }
                        work.Save();
                    }
                    throw new Exception($"商品信息有误，请检查后重试:{ex.Message}");
                }
            }
            #region 商品分组
            if (entity.ProductCategoryMapList?.Count > 0)
            {
                this.ProductCategoryMapRep.Insert(new ProductCategoryMap()
                {
                    ProductID = entity.Product.ID,
                    MallID = entity.Product.MallID,
                    ProductSource = entity.Product.ProductSource,
                    IsDisplayOnList = true,
                    CustomerCategoryIDList = entity.ProductCategoryMapList
                });
            }
            #endregion

            #region 商品图片

            if (entity.Photos.Count > 0)
            {
                for (int i = 0; i < entity.Photos.Count; i++)
                {
                    if (i == 0)
                    {
                        this.PhotoRep.Insert(new Entity.Photo()
                        {
                            IsDefault = true,
                            Rank = i + 1,
                            Type = Enum.PhotoType.ProductPhoto,
                            Url = entity.Photos[i],
                            RID = entity.Product.ID
                        });
                    }
                    else
                    {
                        this.PhotoRep.Insert(new Entity.Photo()
                        {
                            IsDefault = false,
                            Rank = i + 1,
                            Type = Enum.PhotoType.ProductPhoto,
                            Url = entity.Photos[i],
                            RID = entity.Product.ID
                        });
                    }
                }
            }


            if (!string.IsNullOrEmpty(entity.SharePhoto))
            {
                this.PhotoRep.Insert(new Entity.Photo()
                {
                    IsDefault = true,
                    Rank = 1,
                    Type = Enum.PhotoType.ProductSharePhoto,
                    Url = entity.SharePhoto,
                    RID = entity.Product.ID
                });
            }
            #endregion

            #region 商品视频
            if (!string.IsNullOrEmpty(entity.Video))
            {
                VideoRepo.Insert(new Entity.Other.Video()
                {
                    Type = Enum.VideoType.Product,
                    Url = entity.Video,
                    RID = entity.Product.ID
                });
            }
            #endregion

            #endregion

            #region 商品自提配置
            if (entity.PickUpConfig != null)
            {
                entity.PickUpConfig.ProductID = entity.Product.ID;
                entity.PickUpConfig.ProductCode = entity.Product.Code;
                entity.PickUpConfig.CreateTime = DateTime.Now;
                entity.PickUpConfig.Creator = user.Name;
                entity.PickUpConfig.CreatorID = user.UID;
                entity.PickUpConfig.UpdateTime = DateTime.Now;
                entity.PickUpConfig.Updator = user.Name;
                entity.PickUpConfig.UpdatorID = user.UID;
                entity.PickUpConfig.MallID = entity.Product.MallID;
                entity.PickUpConfig.ShopID = entity.Product.ShopID;
                entity.PickUpConfig.Status = Mallcoo.Lib.Enum.Status.Normal;
                ProductPickUpConfigBussiness.GetInstance.Add(entity.PickUpConfig);
            }
            #endregion

            #region 商品拓展表
            var expand = entity.Expand ?? new ProductExpand();
            entity.Expand.MallId = entity.Product.MallID;
            entity.Expand.ShopId = entity.Product.ShopID;
            entity.Expand.ProductId = entity.Product.ID;
            entity.Expand.UpdateTime = DateTime.Now;
            entity.Expand.Updator = user.Name;
            entity.Expand.UpdatorID = user.UID;

            expandRep.Insert(entity.Expand);

            #endregion

            #region 昂捷商品同步任务表
            RMISProductSyncTask(entity.Product.ProductSource3TP, entity.Product.MallID, entity.Product.ID);
            #endregion

            //如果是公共商品新增，则做商品同步
            PCLSyncBusiness.GetInstance.ConductPublicProduct(entity.Product);
            //新增消息提醒任务
            ProductCommonBusiness.GetInstance.AddProductNotice(entity.Product.ID, entity.Product.MallID, entity.Product.ShopID, user.Name, user.UID);

            return entity.Product.ID;
        }

        /// <summary>
        /// 保存商品投放渠道信息
        /// </summary>
        /// <param name="work"></param>
        /// <param name="product"></param>
        /// <param name="deliveryChannelType"></param>
        private void SaveProductDeliveryChannel(UnitOfWork work, Product product, DeliveryChannelType deliveryChannelType)
        {
            if (deliveryChannelType <= 0)
            {
                return;
            }

            var productDeliveryChannel = new ProductDeliveryChannels();
            productDeliveryChannel.MallID = product.MallID;
            productDeliveryChannel.ShopID = product.ShopID;
            productDeliveryChannel.ProductID = product.ID;
            productDeliveryChannel.ChannelType = deliveryChannelType;
            productDeliveryChannel.Creator = product.Creator;
            productDeliveryChannel.CreatorID = product.CreatorID;
            productDeliveryChannel.Updator = product.Updator;
            productDeliveryChannel.UpdatorID = product.UpdatorID;
            work.ProductDeliveryChannels.Insert(productDeliveryChannel);
            work.Save();
        }

        /// <summary>
        /// 校验昂捷商品编码是否正确
        /// </summary>
        /// <param name="entity"></param>
        private Result CheckRMISProduct(ProductAddUpdateModel entity)
        {
            Result result = new Result();
            List<string> codes = entity.GuiGeDatas?.Where(x => !string.IsNullOrEmpty(x.code)).Select(x => x.code).ToList() ?? new List<string>();
            var thirdCodes = entity.Expand.ThirdSkuList?.Select(x => x.SkuCode).ToList() ?? new List<string>();
            if (thirdCodes.Count == 0 && (codes.Count == 0 || codes.Count != entity.GuiGeDatas.Count))
            {
                result.SetError("昂捷商品缺少必要得商品sku编码");
                return result;
            }
            if (thirdCodes.Count == 0)
            {
                //校验昂捷商品编码是否存在
                using (UnitOfWork work = new UnitOfWork())
                {
                    var existCodes = work.ProductSpec.GetList(x => codes.Contains(x.Code) && x.ProductID != entity.Product.ID && x.MallID == entity.Product.MallID && x.ProductSource3TP == ProductSource3TP.RMIS && x.Status == Mallcoo.Lib.Enum.Status.Normal).Select(x => x.Code).ToList();
                    if (existCodes.Count > 0)
                    {
                        result.SetError($"昂捷商品编码已存在，请检查：{string.Join(",", existCodes)}");
                        return result;
                    }
                }
            }
            if (thirdCodes.Count > 0)
            {
                if (entity.GuiGeDatas.Count > 1)
                {
                    result.SetError($"组合商品仅支持配置一个sku");
                    return result;
                }
                codes = thirdCodes;

            }
            if (thirdCodes.Count > 10)
            {
                result.SetError($"最多可关联10个SKU");
                return result;
            }
            GetPrdBaseInfoRequest request = new GetPrdBaseInfoRequest()
            {
                IsNotPage = false,
                CurrentPage = 1,
                PageSize = codes.Count,
                Tag = new ThirdParty.Service.Model.RMIS.Tag
                {
                    GdsCode = string.Join(",", codes),
                    GdsName = "",
                }
            };

            var res = RMIS_ProductService.GetInstance.GetPrdBaseInfo(entity.Product.MallID, request);
            if (!res.IsSuccess)
            {
                result.SetError("获取昂捷商品信息失败");
                return result;
            }
            if ((res.ObjectData?.RowsCount ?? 0) != codes.Distinct().Count())
            {
                List<string> _codes = res?.ObjectData?.ReturnObject?.Select(x => x.c_gcode).ToList() ?? new List<string>();
                var ex_codes = codes.Except(_codes);
                result.SetError($"商品sku编码有误：{string.Join(",", ex_codes)}");
                return result;
            }
            foreach (var item in entity.Expand?.ThirdSkuList ?? new List<ThirdSku>())
            {
                item.SkuCode = item.SkuCode.Trim();
                var data = res.ObjectData?.ReturnObject.FirstOrDefault(x => x.c_gcode == item.SkuCode);
                item.SkuName = data.c_name;
                item.SkuPrice = Convert.ToDecimal(data.c_price);
            }
            return result;
        }

        /// <summary>
        /// 商品添加 商场渠道
        /// </summary>
        /// <param name="work"></param>
        /// <param name="entity"></param>
        private void AddEntityChannel(UnitOfWork work, ProductAddUpdateModel entity)
        {
            if (entity.Product.ProductSource3TP == ProductSource3TP.RMIS)
            {
                var productChannel = work.ProductChannelRep.Get(x => x.MallID == entity.Product.MallID && x.SourceType == ProductSource3TP.RMIS);
                entity.Product.ChannelID = productChannel?.ID ?? 0;
            }
        }

        /// <summary>
        /// 标准更新商品逻辑
        /// 1。商户自建的更新
        /// 2。商户层从公共商品库导入商品的更新
        /// 3。公共商品库商品更新
        /// TODO 商品更新时 没有事务提交导致 在更新时 product与sku 库存更新时间不一致， 当同时有退款的订单还库存时，导致product主表的库存与sku的库存对不上
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="user"></param>
        /// <param name="isMallCoo">是否是猫管家（true：是猫管家，false：不是猫管家（后台））</param>
        private void CommonUpdateProductLogic(BusinessModel.ProductAddUpdateModel entity, OperatorUser user, bool isMallCoo = false)
        {
            #region 电子券商品更新时检查

            //如果是电子券商品，先进行扣库存校验，
            //1. 单张券在所有规格下总的新增(Case a、b、d)投放量 < 券的剩余可投放量StoreOverCount
            //2. 该商品存在正在投放的任务，则不能保存
            //a.新增规格 - 新增券， 进行add投放
            //b.原规格 - 新增券， 进行add投放
            //c.原规格 - 删除券， 进行delete投放
            //d.原规格 - 修改库存，进行update投放

            var specCouponList = new List<SpecCoupon>();
            var productCouponType = ProductCouponType.MallCoupon;
            if (entity.Product.ProductPrepaidType == ProductPrepaidType.Coupon)
            {
                #region 正在投放或投放失败的商品不支持编辑
                var sendingTask = SendCouponTaskRep.GetSendingTaskByPID(entity.Product.ID);

                if (sendingTask != null)
                {
                    throw new Exception("当前商品正在投放券，暂不支持编辑");
                }
                #endregion

                #region 获取待投放券的投放数量总和

                specCouponList = SpecCouponRep.GetList(x => x.ProductID == entity.Product.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal);   //已投放券绑定规格记录
                Dictionary<long, int> couponCheckDic = new Dictionary<long, int>();//用户规格绑定券的库存检查
                using (UnitOfWork work = new UnitOfWork())
                {
                    var propertyValues = work.PropertyValueRep.GetListByProductID(entity.Product.ID);
                    var guiges = work.PropertyRep.GetList(r => r.ProductID == entity.Product.ID).ToList();
                    var productSpecs = work.ProductSpec.GetListByProductID(entity.Product.ID).ToList();

                    foreach (var guiGeData in entity.GuiGeDatas)
                    {
                        var guigeCouponDatas = guiGeData.guigeCouponDatas;//接口传入的券绑定规格信息

                        #region 获取propertyValueIds

                        var propertyValueIds = new List<long>();

                        guiGeData.option1 = guiGeData.option1.TrimStart().TrimEnd();
                        if (!string.IsNullOrWhiteSpace(guiGeData.option1))
                        {
                            guiGeData.option1 = guiGeData.option1.Replace(",", "");
                            propertyValueIds.Add(guiGeData.option1ID);
                        }

                        if (!string.IsNullOrWhiteSpace(guiGeData.option2))
                        {
                            guiGeData.option2 = guiGeData.option2.Replace(",", "");
                            propertyValueIds.Add(guiGeData.option2ID);
                        }

                        if (!string.IsNullOrWhiteSpace(guiGeData.option3))
                        {
                            guiGeData.option3 = guiGeData.option3.Replace(",", "");
                            propertyValueIds.Add(guiGeData.option3ID);
                        }

                        #endregion

                        var item = productSpecs.FirstOrDefault(r => r.PropertyValueIds == string.Join(",", propertyValueIds));

                        if (item == null)
                        {
                            #region 新增规格

                            //新增规格的所需库存聚合
                            foreach (var couponData in guigeCouponDatas)
                            {
                                if (couponCheckDic.ContainsKey(couponData.CVRID))
                                {
                                    couponCheckDic[couponData.CVRID] += guiGeData.stock.Value;
                                }
                                else
                                {
                                    couponCheckDic.Add(couponData.CVRID, guiGeData.stock.Value);
                                }
                            }

                            #endregion
                        }
                        else
                        {
                            #region 编辑规格
                            var exsitSpecCoupons = specCouponList.Where(x => x.ProductID == item.ProductID && x.SpecID == item.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();

                            //1.删除某张券
                            //删除的部分，库存会退还，可以继续用于其它规格的新增
                            //怎么知道删除的券的剩余投放库存？如果调卡券接口会影响本接口性能，如果不查，那么就只能等本次删除操作结束之后，才能继续投放
                            //最终方案： 删除时不校验应退还的库存
                            var inputCVRIDs = guigeCouponDatas.Select(x => x.CVRID).ToList();
                            var deleteCoupons = exsitSpecCoupons.Where(x => inputCVRIDs.Contains(x.CVRID) == false).ToList();
                            var deleteCouponCVRIDs = deleteCoupons.Select(x => x.CVRID).ToList();

                            //2.新增某张券
                            var exsitCVRIds = exsitSpecCoupons.Select(x => x.CVRID).ToList();
                            var newCoupons = guigeCouponDatas.Where(x => exsitCVRIds.Contains(x.CVRID) == false).ToList();
                            if (newCoupons.Any())
                            {
                                //新增的某张券，投放库存直接用规格传入的库存即可
                                foreach (var couponData in newCoupons)
                                {
                                    if (couponCheckDic.ContainsKey(couponData.CVRID))
                                    {
                                        couponCheckDic[couponData.CVRID] += guiGeData.stock.Value;
                                    }
                                    else
                                    {
                                        couponCheckDic.Add(couponData.CVRID, guiGeData.stock.Value);
                                    }
                                }
                            }

                            //3.更新库存
                            if (guiGeData.stock != item.StoreCount)
                            {
                                //当传入的规格库存与数据库中规格的库存不一致时，需要重新投放，取两者库存的差值作为投放修改的库存
                                var updateStoreCount = guiGeData.stock.Value - (int)item.StoreCount;//设置为操作库存

                                //其下所有有效的绑定券（剔除已经删除的券、本次需要删除的券）都需要重新投放
                                var updateCoupons = exsitSpecCoupons.Where(x => deleteCouponCVRIDs.Contains(x.CVRID) == false && x.PutInID > 0).ToList();

                                foreach (var couponData in updateCoupons)
                                {
                                    if (couponCheckDic.ContainsKey(couponData.CVRID))
                                    {
                                        couponCheckDic[couponData.CVRID] += updateStoreCount;
                                    }
                                    else
                                    {
                                        couponCheckDic.Add(couponData.CVRID, updateStoreCount);
                                    }
                                }
                            }

                            #endregion
                        }
                    }
                }

                #endregion

                #region 券剩余库存与需投放库存校验

                var cvrIDs = couponCheckDic.Select(x => x.Key).ToList();
                if (cvrIDs.Count > 0)
                {
                    var GetCVRResult = ProductCouponBusiness.GetInstance.GetCVRByIds(cvrIDs);

                    foreach (var cvr in GetCVRResult.Data.GetCouponRuleOutList)
                    {
                        if (couponCheckDic.ContainsKey(cvr.ID) == false)
                        {
                            continue;
                        }

                        var putinStoreCount = couponCheckDic[cvr.ID];

                        if (cvr.StoreOverGount < putinStoreCount)
                        {
                            throw new Exception(cvr.RuleNo + "库存不足");
                        }
                    }
                }

                #endregion

                #region 待操作的specCouponList的StoreCount全部清零
                foreach (var item in specCouponList)
                {
                    item.StoreCount = 0;//清零用于后面更新的库存变更
                }
                #endregion

                #region 编辑时，新增投放的券需要与已存在的商品券类型保存一致，用于处理商切换商场自营商户后引起的券错乱投放的问题

                //编辑，shopConfig不可能为空，一定有数据
                var shopConfig = ShopShowConfigBusiness.GetInstance.GetShopShowConfigByShopID(entity.Product.MallID, entity.Product.ShopID);

                if (specCouponList.Count > 0)
                {
                    productCouponType = specCouponList.FirstOrDefault().ProductCouponType;
                    if ((productCouponType == ProductCouponType.MallCoupon || productCouponType == ProductCouponType.None) && shopConfig.Data.IsMallShop == false)
                    {
                        throw new Exception("商户已转变为普通商户，不再支持编辑商场券绑定的商品");
                    }
                    if (productCouponType == ProductCouponType.ShopCoupon && shopConfig.Data.IsMallShop)
                    {
                        throw new Exception("商户已转变为商场自营商户，不再支持编辑商家券绑定的商品");
                    }
                }
                else
                {
                    productCouponType = shopConfig.Data.IsMallShop ? ProductCouponType.MallCoupon : ProductCouponType.ShopCoupon;
                }

                #endregion
            }

            #endregion

            #region Update

            Product product = null;
            var updatePutInCouponRes = true;//电子券商品更新投放结果
            var updatePutInCouponMsg = "";//电子券商品更新失败原因

            //记录指定规格是否修改
            Dictionary<long, bool> specExpensesUpdateDic = new Dictionary<long, bool>();
            ProductExpand expand = expandRep.Get(x => x.ProductId == entity.Product.ID) ?? new ProductExpand();
            using (UnitOfWork work = new UnitOfWork())
            {
                if (entity.DeliveryChannelType > 0)
                {
                    var productDeliveryChannels = work.ProductDeliveryChannels.GetList(x => x.ProductID == x.ProductID && x.Status == Status.Normal).ToList();
                    if (productDeliveryChannels.Count == 0)
                    {
                        throw new Exception("参数错误，当前商品暂不可投放其它渠道");
                    }
                }

                #region 商品

                product = work.ProductRep.Get(entity.Product.ID);
                if (product == null)
                {
                    throw new Exception("商品不存在");
                }

                if (product.ProductSource3TP == ProductSource3TP.RMIS && isMallCoo)
                {
                    var thirdCodes = expand.ThirdSkuList?.Select(x => x.SkuCode).ToList() ?? new List<string>();
                    if (thirdCodes.Count > 0 && entity.GuiGeDatas.Count > 1)
                    {
                        throw new Exception("组合商品仅支持配置一个sku");
                    }
                    entity.Expand.ThirdSkuList = expand.ThirdSkuList;
                }

                if (isMallCoo && (product.ProductPrepaidType == ProductPrepaidType.TakeOut || product.ProductPrepaidType == ProductPrepaidType.Virtual
                    || (product.ProductPrepaidType == ProductPrepaidType.Coupon && product.ProductPlatform == ProductPlatformEnum.XGCoupon)))
                {
                    throw new Exception("当前商品不支持猫管家编辑");
                }

                if (product.UpdateTime.ToString("yyyy-mm-dd hh:mm:ss") !=
                    entity.Product.UpdateTime.ToString("yyyy-mm-dd hh:mm:ss"))
                {
                    throw new Exception("商品已经编辑过,请刷新页面再修改");
                }

                if (product.OnSaleStatus == OnSaleStatus.OnSale) { throw new Exception("抱歉，当前商品处于上架状态，如果要编辑，请先将该商品下架"); }

                Product same = null;
                #region 商品名称重复性校验
                if (entity.Product.ProductSource == ProductSource.PublicProduct)
                {
                    same = work.ProductRep.Get(r => r.ID != entity.Product.ID && r.Name == entity.Product.Name && r.ProductSource == ProductSource.PublicProduct && r.Status != Mallcoo.Lib.Enum.Status.Deleted);
                }
                else
                {
                    same = work.ProductRep.Get(r => r.MallID == entity.Product.MallID && r.ShopID == entity.Product.ShopID && r.Name == entity.Product.Name
                    && r.ID != entity.Product.ID && r.ProductSource == ProductSource.SelfCreated && r.Status != Mallcoo.Lib.Enum.Status.Deleted);
                }
                if (same != null)
                {
                    throw new Exception("商品名称重复");
                }
                #endregion

                long saleCount = 0;
                #region 清除默认规格的数据 
                var productSpecs = work.ProductSpec.GetListByProductID(entity.Product.ID).ToList();
                //清除默认规格的数据 
                if (productSpecs.Any(r => r.PropertyIds == "-1"))
                {
                    var productspec = productSpecs.FirstOrDefault(r => r.PropertyIds == "-1");
                    saleCount = productspec.SaleCount;
                    if (entity.GuiGes.Count > 0)
                    {
                        work.ProductSpec.Delete(productspec);
                        work.Save();
                        var ps = work.ProductSpecExpenses.GetList(r => r.ProductID == entity.Product.ID)
                            .ToList();
                        ps.ForEach(r => work.ProductSpecExpenses.Delete(r));
                        work.Save();
                        foreach (var guige in entity.GuiGes)
                        {
                            work.PropertyRep.Insert(new ProductProperty()
                            {
                                Creator = user.Name,
                                CreatorID = user.UID,
                                Updator = user.Name,
                                UpdatorID = user.UID,
                                Name = guige.select,
                                ProductID = entity.Product.ID,
                                ProductTypePropertyID = 0,
                            });
                        }

                        work.Save();
                    }
                }
                #endregion

                product.Updator = user.Name;
                product.UpdatorID = user.UID;
                product.UpdateTime = DateTime.Now;
                product.Bonus = entity.Product.Bonus;
                product.Code = entity.Product.Code;
                product.DeliverTemplateID = entity.Product.DeliverTemplateID;
                product.DeliverType = entity.Product.DeliverType;
                product.HasQtyLimit = entity.Product.HasQtyLimit;
                if (entity.Product.ProductSource3TP != ProductSource3TP.Fulu)
                {
                    product.MarketPrice = entity.Product.MarketPrice;
                }
                product.Name = entity.Product.Name;
                product.OnSaleStatus = Enum.OnSaleStatus.Offline;
                product.Price = entity.Product.Price;
                product.ProductPrepaidType = entity.Product.ProductPrepaidType;
                product.PutawayEndTime = entity.Product.PutawayEndTime;
                product.PutawayStartTime = entity.Product.PutawayStartTime;
                product.QtyLimit = entity.Product.QtyLimit;
                product.QtyLimitType = entity.Product.QtyLimitType;
                product.PeriodLimitType = entity.Product.PeriodLimitType;
                product.Rank = entity.Product.Rank;
                product.Remark1 = entity.Product.Remark1;
                product.Remark2 = entity.Product.Remark2;
                product.StoreCount = entity.Product.StoreCount;
                product.Unit = entity.Product.Unit;
                product.SellingPoints = entity.Product.SellingPoints;
                product.ExpensesType = entity.Product.ExpensesType;
                product.HasCustomClear = entity.Product.HasCustomClear;
                product.IsOpenCLDiscount = entity.Product.IsOpenCLDiscount;
                product.WarehouseCode = entity.Product.WarehouseCode;
                product.ParkingFee = entity.Product.ParkingFee;
                product.IsSBDTime = entity.Product.IsSBDTime;
                if (!isMallCoo)
                {
                    product.ProductPlatform = entity.Product.ProductPlatform;
                }
                product.PlatformLimitType = entity.Product.PlatformLimitType;
                //如果是猫管家 调整 不调整 渠道信息
                if (!isMallCoo)
                {
                    product.ChannelID = entity.Product.ChannelID;
                }
                product.BeforeStartTimeHide = entity.Product.BeforeStartTimeHide;
                product.OverEndTimeHide = entity.Product.OverEndTimeHide;
                work.ProductRep.Update(product);
                work.Save();

                #endregion

                #region 商品规格

                var guiges = work.PropertyRep.GetList(r => r.ProductID == entity.Product.ID).ToList();
                var guigeValues = work.PropertyValueRep.GetListByProductID(entity.Product.ID).ToList();
                var index = 0;
                foreach (var guige in entity.GuiGes)
                {
                    var g = guiges.FirstOrDefault(r => r.ID == guige.selectID || r.Name == guige.select);

                    //支持新玩法，属性名称和属性值名称可编辑
                    if (g.Name != guige.select)
                    {
                        g.Name = guige.select;
                        work.PropertyRep.Update(g);
                    }

                    for (int i = 0; i < guige.option.Count; i++)
                    {
                        var url = "";
                        if (!string.IsNullOrWhiteSpace(guige.option[i].name)) guige.option[i].name = guige.option[i].name.Replace(",", "");
                        if (index == 0 && entity.PhotoGuiges.Count > 0)
                        {
                            url = entity.PhotoGuiges[i];
                        }

                        var item = guigeValues.FirstOrDefault(r =>
                            (r.Name == guige.option[i].name && r.ProductPropertyName == guige.select) ||
                            (r.ID == guige.option[i].id));//&& r.ProductPropertyID == guige.selectID

                        if (item == null && product.ProductSource3TP != ProductSource3TP.JD)
                        {
                            work.PropertyValueRep.Insert(new ProductPropertyValue()
                            {
                                Creator = user.Name,
                                CreatorID = user.UID,
                                Updator = user.Name,
                                UpdatorID = user.UID,
                                Name = guige.option[i].name.TrimStart().TrimEnd(),
                                ProductPropertyID = g.ID,
                                ProductPropertyName = g.Name,
                                ImgUrl = url,
                                ProductID = entity.Product.ID,
                                IsSale = true,
                            });
                        }
                        else
                        {
                            item.Updator = user.Name;
                            item.UpdatorID = user.UID;
                            item.UpdateTime = DateTime.Now;
                            item.ImgUrl = url;
                            if (item.ProductPropertyName != guige.select)
                            {
                                //支持新玩法，属性名称和属性值名称可编辑
                                item.ProductPropertyName = guige.select;
                            }

                            if (item.Name != guige.option[i].name)
                            {
                                //支持新玩法，属性名称和属性值名称可编辑
                                item.Name = guige.option[i].name;
                            }

                            work.PropertyValueRep.Update(item);
                        }
                    }

                    index = index + 1;
                }

                work.Save();

                #endregion

                #region 商品规格数据
                Dictionary<ProductSpec, long> updateSpecStockDic = new Dictionary<ProductSpec, long>();//电子券规格的库存操作
                var propertyValues = work.PropertyValueRep.GetListByProductID(entity.Product.ID).ToList();
                productSpecs = work.ProductSpec.GetListByProductID(entity.Product.ID).ToList();
                //如果规格没有默认规格，则设置第一个为默认规格
                if (entity.GuiGeDatas.Any(x => x.isDefault) == false)
                {
                    entity.GuiGeDatas.FirstOrDefault().isDefault = true;
                    entity.GuiGeDatas.FirstOrDefault().isSale = true;
                }

                foreach (var guiGeData in entity.GuiGeDatas)
                {
                    guiGeData.option1 = guiGeData.option1.TrimStart().TrimEnd();

                    #region 根据属性ID、名称获取规格数据

                    var propertyIds = new List<long>();
                    var propertyNames = new List<string>();
                    var propertyValueIds = new List<long>();
                    var propertyValueNames = new List<string>();
                    if (!string.IsNullOrWhiteSpace(guiGeData.option1))
                    {
                        guiGeData.option1 = guiGeData.option1.Replace(",", "");
                        var name = entity.GuiGes[0].select;
                        var id = guiges.FirstOrDefault(r => r.Name == name).ID;
                        propertyIds.Add(id);
                        propertyNames.Add(name);
                        var propertyValueId = propertyValues.FirstOrDefault(r =>
                            r.ProductPropertyID == id && r.Name == guiGeData.option1).ID;
                        propertyValueIds.Add(propertyValueId);
                        propertyValueNames.Add(guiGeData.option1);
                    }

                    if (!string.IsNullOrWhiteSpace(guiGeData.option2))
                    {
                        guiGeData.option2 = guiGeData.option2.Replace(",", "");
                        var name = entity.GuiGes[1].select;
                        var id = guiges.FirstOrDefault(r => r.Name == name).ID;
                        propertyIds.Add(id);
                        propertyNames.Add(name);
                        var propertyValueId = propertyValues.FirstOrDefault(r =>
                            r.ProductPropertyID == id && r.Name == guiGeData.option2).ID;
                        propertyValueIds.Add(propertyValueId);
                        propertyValueNames.Add(guiGeData.option2);
                    }

                    if (!string.IsNullOrWhiteSpace(guiGeData.option3))
                    {
                        guiGeData.option3 = guiGeData.option3.Replace(",", "");
                        var name = entity.GuiGes[2].select;
                        var id = guiges.FirstOrDefault(r => r.Name == name).ID;
                        propertyIds.Add(id);
                        propertyNames.Add(name);
                        var propertyValueId = propertyValues.FirstOrDefault(r =>
                            r.ProductPropertyID == id && r.Name == guiGeData.option3).ID;
                        propertyValueIds.Add(propertyValueId);
                        propertyValueNames.Add(guiGeData.option3);
                    }

                    #endregion

                    var item = productSpecs.FirstOrDefault(r =>
                        r.PropertyIds == string.Join(",", propertyIds) &&
                        //支持新玩法，属性名称和属性值名称可编辑
                        //r.PropertyNames == string.Join(",", propertyNames) &&
                        //r.PropertyValueNames == string.Join(",", propertyValueNames) &&
                        r.PropertyValueIds == string.Join(",", propertyValueIds));

                    if (item == null)
                    {
                        //京东导入的商品不支持通过编辑来新增规格
                        if (product.ProductSource3TP != ProductSource3TP.JD)
                        {
                            work.ProductSpec.Insert(new ProductSpec()
                            {
                                Creator = user.Name,
                                CreatorID = user.UID,
                                Updator = user.Name,
                                UpdatorID = user.UID,
                                ProductID = entity.Product.ID,
                                MallID = entity.Product.MallID,
                                ShopID = entity.Product.ShopID,
                                Code = guiGeData.code,
                                SaleCount = saleCount,
                                BasePropertyIds = "",
                                BasePropertyValueIds = "",
                                IsDefault = guiGeData.isDefault,
                                IsSale = guiGeData.isDefault ? true : guiGeData.isSale,
                                PropertyIds = string.Join(",", propertyIds),
                                PropertyNames = string.Join(",", propertyNames),
                                PropertyValueNames = string.Join(",", propertyValueNames),
                                PropertyValueIds = string.Join(",", propertyValueIds),
                                StoreCount = guiGeData.stock.Value,
                                ProductSource3TP = product.ProductSource3TP
                            });
                        }
                    }
                    else
                    {
                        //更新投放之所有放在这里，是因为商品规格库存会在此处之后被更新掉， 无法根据库存差值判断是否应该重新投放
                        if (entity.Product.ProductPrepaidType == ProductPrepaidType.Coupon)
                        {
                            #region 更新、删除，新增投放

                            //已存在规格
                            var exsitSpecCoupons = specCouponList.Where(x => x.ProductID == item.ProductID && x.SpecID == item.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();

                            //1.删除某张券
                            var inputCVRIDs = guiGeData.guigeCouponDatas.Select(x => x.CVRID).ToList();
                            var deleteCoupons = exsitSpecCoupons.Where(x => inputCVRIDs.Contains(x.CVRID) == false).ToList();
                            var deleteCouponCVRIDs = deleteCoupons.Select(x => x.CVRID).ToList();
                            if (deleteCoupons.Any())
                            {
                                //删除的部分，库存会退还，可以继续用于其它规格的新增
                                foreach (var coupon in deleteCoupons)
                                {
                                    coupon.Status = Mallcoo.Lib.Enum.Status.Deleted;
                                }
                            }

                            //3.更新库存
                            if (guiGeData.stock != item.StoreCount)
                            {
                                //当传入的规格库存与数据库中规格的库存不一致时，需要重新投放，取两者库存的差值作为投放修改的库存
                                var updateStoreCount = guiGeData.stock.Value - (int)item.StoreCount;//设置为操作库存

                                //其下所有有效的绑定券（剔除已经删除的券、本次需要删除的券）都需要重新投放
                                var updateCoupons = exsitSpecCoupons.Where(x => deleteCouponCVRIDs.Contains(x.CVRID) == false && x.PutInID > 0).ToList();

                                foreach (var coupon in updateCoupons)
                                {
                                    coupon.StoreCount = updateStoreCount;
                                }
                            }

                            //2.新增某张券
                            var exsitCVRIds = exsitSpecCoupons.Select(x => x.CVRID).ToList();
                            var newCoupons = guiGeData.guigeCouponDatas.Where(x => exsitCVRIds.Contains(x.CVRID) == false).ToList();
                            if (newCoupons.Any())
                            {
                                //新增的某张券，投放库存直接用规格传入的库存即可
                                foreach (var coupon in newCoupons)
                                {
                                    SpecCoupon specCoupon = new SpecCoupon()
                                    {
                                        ProductID = entity.Product.ID,
                                        SpecID = item.ID,
                                        PropertyValueIds = item.PropertyValueIds,
                                        StoreCount = (int)guiGeData.stock,//应投放库存
                                        ExpireAutoRefund = guiGeData.expireAutoRefund,//过期退
                                        AnyRefund = guiGeData.anyRefund,//任意退
                                        CVRID = coupon.CVRID,
                                        PutInID = 0,
                                        Type = (int)coupon.Type,
                                        TypeName = coupon.TypeName,
                                        ProductCouponType = productCouponType,
                                    };
                                    specCouponList.Add(specCoupon);
                                }
                            }
                            #endregion

                            #region 更新过期自动退、任意退
                            foreach (var sepcCoupon in exsitSpecCoupons)
                            {
                                sepcCoupon.ExpireAutoRefund = guiGeData.expireAutoRefund;
                                sepcCoupon.AnyRefund = guiGeData.anyRefund;
                            }

                            #endregion
                        }

                        #region 更新规格的库存的，是否销售等信息

                        item.Updator = user.Name;
                        item.UpdatorID = user.UID;
                        item.UpdateTime = DateTime.Now;
                        item.Code = guiGeData.code;
                        item.IsDefault = guiGeData.isDefault;
                        item.IsSale = guiGeData.isDefault ? true : guiGeData.isSale;

                        //支持新玩法，属性名称和属性值名称可编辑
                        if (item.PropertyNames != string.Join(",", propertyNames))
                        {
                            item.PropertyNames = string.Join(",", propertyNames);
                        }
                        //支持新玩法，属性名称和属性值名称可编辑
                        if (item.PropertyValueNames != string.Join(",", propertyValueNames))
                        {
                            item.PropertyValueNames = string.Join(",", propertyValueNames);
                        }
                        //库存操作
                        if (product.ProductPrepaidType == ProductPrepaidType.Coupon && guiGeData.stock != item.StoreCount)
                        {
                            //电子券商品库存的更新放在电子券投放结束后再更新，避免投放失败后不必要的回滚
                            updateSpecStockDic.Add(item, guiGeData.stock.Value);
                        }
                        else
                        {
                            item.StoreCount = guiGeData.stock.Value;//普通商品的库存则直接修改掉
                        }

                        work.ProductSpec.Update(item);

                        #endregion
                    }
                }

                work.Save();

                #endregion

                #region 商品规格价格

                productSpecs = work.ProductSpec.GetListByProductID(entity.Product.ID).ToList();
                //公共商品进来，则获取公共商品自己的价格体系，商场商品进来，则获取商场商品自己的价格体系
                var productSpecExpenses = work.ProductSpecExpenses.GetListBySpecIDs(entity.Product.MallID, entity.Product.ID, productSpecs.Select(x => x.ID)).ToList();

                if (entity.GuiGeDatas.Count > 0)
                {
                    foreach (var guiGeDatas in entity.GuiGeDatas)
                    {
                        var option = guiGeDatas.GetOption();
                        var optionIds = guiGeDatas.GetOptionIds();
                        var productSpec = productSpecs.FirstOrDefault(r => r.PropertyValueIds == optionIds);
                        if (productSpec == null)
                        {
                            productSpec = productSpecs.FirstOrDefault(r => r.PropertyValueNames == option);
                        }

                        var item = productSpecExpenses.FirstOrDefault(
                            r => r.ProductSpecID == (productSpec != null ? productSpec.ID : 0));
                        if (item != null)
                        {
                            #region 看对应规格的价格是否已变更
                            if ((guiGeDatas.marketPrice.HasValue && item.MarketPrice != guiGeDatas.marketPrice)
                                || item.SumPrice != guiGeDatas.sumPrice || item.Price != guiGeDatas.price)
                            {
                                specExpensesUpdateDic.Add(item.ID, true);
                            }
                            else
                            {
                                specExpensesUpdateDic.Add(item.ID, false);
                            }
                            #endregion

                            #region 更新规格价格表信息

                            item.Updator = user.Name;
                            item.UpdateTime = DateTime.Now;
                            item.UpdatorID = user.UID;
                            item.Status = Mallcoo.Lib.Enum.Status.Normal;
                            item.ExpensesType = product.ExpensesType.HasValue
                                ? product.ExpensesType.Value
                                : Enum.ExpensesType.Cash;
                            if (entity.Product.ProductSource3TP != ProductSource3TP.Fulu)
                            {
                                item.MarketPrice = guiGeDatas.marketPrice.HasValue
                                ? guiGeDatas.marketPrice.Value
                                : 0;
                            }
                            //昂捷商品不可以修改价格(组合商品除外)
                            if (product.ProductSource3TP != ProductSource3TP.RMIS || (entity?.Expand?.ThirdSkuList ?? new List<ThirdSku>()).Count > 0)
                            {
                                item.SumPrice = guiGeDatas.sumPrice.HasValue ? guiGeDatas.sumPrice.Value : 0;
                                item.Price = guiGeDatas.price.HasValue ? guiGeDatas.price.Value : 0;
                                item.Points = guiGeDatas.point.HasValue ? guiGeDatas.point.Value : 0;
                                //如果是猫管家 操作 不更新成本价格
                                if (!isMallCoo)
                                {
                                    item.CostPrice = guiGeDatas.costPrice;
                                }
                            }


                            work.ProductSpecExpenses.Update(item);

                            #endregion

                        }
                        else
                        {
                            if (product.ProductSource3TP != ProductSource3TP.JD)
                            {
                                work.ProductSpecExpenses.Insert(new ProductSpecExpenses()
                                {
                                    UpdateTime = DateTime.Now,
                                    Creator = user.Name,
                                    CreatorID = user.UID,
                                    Updator = user.Name,
                                    UpdatorID = user.UID,
                                    ProductID = entity.Product.ID,
                                    MallID = entity.Product.MallID,
                                    ExpensesType = product.ExpensesType.HasValue
                                        ? product.ExpensesType.Value
                                        : Enum.ExpensesType.Cash,
                                    MarketPrice = guiGeDatas.marketPrice.HasValue
                                        ? guiGeDatas.marketPrice.Value
                                        : 0,
                                    SumPrice = guiGeDatas.sumPrice.HasValue ? guiGeDatas.sumPrice.Value : 0,
                                    Points = guiGeDatas.point.HasValue ? guiGeDatas.point.Value : 0,
                                    Price = guiGeDatas.price.HasValue ? guiGeDatas.price.Value : 0,
                                    ProductSpecID = productSpec.ID,
                                    CostPrice = guiGeDatas.costPrice
                                });

                                if (entity.Product.ProductPrepaidType == ProductPrepaidType.Coupon)
                                {
                                    #region 新增投放Add

                                    foreach (var couponData in guiGeDatas.guigeCouponDatas)
                                    {
                                        SpecCoupon specCoupon = new SpecCoupon()
                                        {
                                            ProductID = entity.Product.ID,
                                            SpecID = productSpec.ID,
                                            PropertyValueIds = productSpec.PropertyValueIds,
                                            StoreCount = (int)guiGeDatas.stock,//应投放库存
                                            ExpireAutoRefund = guiGeDatas.expireAutoRefund,//过期退
                                            AnyRefund = guiGeDatas.anyRefund,//任意退
                                            CVRID = couponData.CVRID,
                                            PutInID = 0,
                                            Type = (int)couponData.Type,
                                            TypeName = couponData.TypeName,
                                            ProductCouponType = productCouponType,
                                        };
                                        specCouponList.Add(specCoupon);
                                    }

                                    #endregion
                                }

                            }
                        }
                    }
                }
                else
                {
                    if (productSpecExpenses.Count == 1)
                    {
                        var item = productSpecExpenses.FirstOrDefault();
                        item.UpdateTime = DateTime.Now;
                        item.Updator = user.Name;
                        item.UpdatorID = user.UID;
                        item.Status = Mallcoo.Lib.Enum.Status.Normal;
                        item.ExpensesType = product.ExpensesType.HasValue
                            ? product.ExpensesType.Value
                            : Enum.ExpensesType.Cash;
                        item.MarketPrice = entity.Product.MarketPrice;
                        item.SumPrice = entity.Product.Price;
                        item.Price = entity.Product.Price;
                        item.Points = entity.Product.Bonus.HasValue ? entity.Product.Bonus.Value : 0;
                        work.ProductSpecExpenses.Update(item);
                    }
                }

                work.Save();

                #endregion

                #region 商品规格值数据删除
                //TODO：临时调整，猫管家删除有问题，所以临时调整为后台支持删除，猫管家暂不支持删除
                if (!isMallCoo)
                {
                    DelGuigeDatas(work, entity, productSpecs, propertyValues, user);
                }
                #endregion

                #region 电子券修改投放操作，失败后不回滚，但是上架接口需要做商品券规格信息完整性检查
                if (product.ProductPrepaidType == ProductPrepaidType.Coupon)
                {
                    var updatePutInRes = ProductCouponBusiness.GetInstance.UpdatePutInCoupon(user.UID, user.Name, product.MallID, product.ShopID, productCouponType, specCouponList);

                    if (updatePutInRes.Code != CodeEnum.Success)
                    {
                        //更新失败后，商品、属性、规格的信息不回滚，但是上架时需要检查电子券商品的投放信息是否完成
                        //更新规格的库存只会投放成功后生效，所以这里不需要还原库存值
                        updatePutInCouponRes = false;
                        updatePutInCouponMsg = "券投放失败：" + updatePutInRes.Message;
                    }
                    else
                    {
                        //延迟更新规格的库存
                        foreach (var specStock in updateSpecStockDic)
                        {
                            var productSpec = specStock.Key;
                            productSpec.StoreCount = specStock.Value;
                            work.ProductSpec.Update(specStock.Key);
                        }

                        //更新specCouponList
                        foreach (var specCoupon in specCouponList)
                        {
                            if (specCoupon.ID > 0)
                            {
                                SpecCouponRep.UpdateOne(x => x.ID == specCoupon.ID, u => u
                                    .Set(x => x.PutInID, specCoupon.PutInID)
                                    .Set(x => x.StoreCount, specCoupon.StoreCount)
                                    .Set(x => x.Status, specCoupon.Status)
                                    .Set(x => x.ExpireAutoRefund, specCoupon.ExpireAutoRefund)
                                    .Set(x => x.AnyRefund, specCoupon.AnyRefund)
                                    );
                            }
                            else
                            {
                                SpecCouponRep.Insert(specCoupon);
                            }
                        }
                    }
                }

                work.Save();
                #endregion

                #region 商品描述

                var productDesc = work.ProductDesc.Get(r => r.ProductID == entity.Product.ID);
                if (productDesc != null)
                {
                    if (productDesc.ShareTitle != entity.ShareTitle || productDesc.Desc != entity.Content)
                    {
                        productDesc.Updator = user.Name;
                        productDesc.UpdatorID = user.UID;
                        productDesc.UpdateTime = DateTime.Now;
                        productDesc.Desc = entity.Content;
                        productDesc.ShareTitle = entity.ShareTitle;
                        productDesc.Status = Mallcoo.Lib.Enum.Status.Normal;
                        work.ProductDesc.Update(productDesc);
                    }
                    else
                    {
                        if (productDesc.Status != Mallcoo.Lib.Enum.Status.Normal)
                        {
                            productDesc.Updator = user.Name;
                            productDesc.UpdatorID = user.UID;
                            productDesc.UpdateTime = DateTime.Now;
                            productDesc.Status = Mallcoo.Lib.Enum.Status.Normal;
                            work.ProductDesc.Update(productDesc);
                        }
                    }
                }
                else
                {
                    work.ProductDesc.Insert(new ProductDesc()
                    {
                        Creator = user.Name,
                        CreatorID = user.UID,
                        Updator = user.Name,
                        UpdatorID = user.UID,
                        Desc = entity.Content,
                        ProductID = entity.Product.ID,
                        ShareTitle = entity.ShareTitle
                    });
                }

                work.Save();

                #endregion

                if (entity.CategoryIdList?.Count > 0)
                {
                    var productCategoryList = work.ProductCategoryRep.GetList(x => x.ProductID == entity.Product.ID && !x.IsDeleted).ToList();
                    foreach (var id in entity.CategoryIdList)
                    {
                        if (id == 0) { continue; }
                        if (productCategoryList.Exists(x => x.CategoryID == id))
                        {
                            continue;
                        }
                        work.ProductCategoryRep.Insert(new ProductCategory(entity.Product.ID, id, user.UID, user.Name));
                    }
                    var delCategoryList = productCategoryList.Where(x => !entity.CategoryIdList.Contains(x.CategoryID)).ToList();
                    foreach (var delCategory in delCategoryList)
                    {
                        delCategory.IsDeleted = true;
                        delCategory.UpdateTime = DateTime.Now;
                        work.ProductCategoryRep.Update(delCategory);
                    }
                    work.Save();
                }
            }

            #region 商品分组
            var map = this.ProductCategoryMapRep.Get(r => r.ProductID == entity.Product.ID && r.MallID == entity.Product.MallID);
            if (map != null)
            {
                this.ProductCategoryMapRep.UpdateOne(r => r.ID == map.ID,
                    u => u.Set(x => x.CustomerCategoryIDList, entity.ProductCategoryMapList));
            }
            else if (entity.ProductCategoryMapList != null && entity.ProductCategoryMapList.Count > 0)
            {
                this.ProductCategoryMapRep.Insert(new ProductCategoryMap()
                {
                    ProductID = entity.Product.ID,
                    MallID = entity.Product.MallID,
                    ProductSource = entity.Product.ProductSource,
                    IsDisplayOnList = true,
                    CustomerCategoryIDList = entity.ProductCategoryMapList
                });
            }

            #endregion

            #region 商品图片

            string defaultPhotoUrl = string.Empty;
            this.PhotoRep.DeleteMany(r =>
                r.Type == Enum.PhotoType.ProductPhoto && r.RID == entity.Product.ID);
            if (entity.Photos.Count > 0)
            {
                for (int i = 0; i < entity.Photos.Count; i++)
                {
                    if (i == 0)
                    {
                        this.PhotoRep.Insert(new Entity.Photo()
                        {
                            IsDefault = true,
                            Rank = i + 1,
                            Type = Enum.PhotoType.ProductPhoto,
                            Url = entity.Photos[i],
                            RID = entity.Product.ID
                        });
                        defaultPhotoUrl = entity.Photos[i];
                    }
                    else
                    {
                        this.PhotoRep.Insert(new Entity.Photo()
                        {
                            IsDefault = false,
                            Rank = i + 1,
                            Type = Enum.PhotoType.ProductPhoto,
                            Url = entity.Photos[i],
                            RID = entity.Product.ID
                        });
                    }
                }
            }

            this.PhotoRep.DeleteMany(r =>
             r.Type == Enum.PhotoType.ProductSharePhoto && r.RID == entity.Product.ID);
            if (!string.IsNullOrEmpty(entity.SharePhoto))
            {
                this.PhotoRep.Insert(new Entity.Photo()
                {
                    IsDefault = true,
                    Rank = 1,
                    Type = Enum.PhotoType.ProductSharePhoto,
                    Url = entity.SharePhoto,
                    RID = entity.Product.ID
                });
            }
            #endregion


            #region 商品自提配置
            var info = ProductPickUpConfigBussiness.GetInstance.Get(entity.Product.ID);
            if (entity.PickUpConfig != null && entity.PickUpConfig.TimeType == PickUpTimeType.FixedInterval)
            {
                entity.PickUpConfig.Time = 0;
            }
            if (info != null)
            {
                if (entity.PickUpConfig != null)
                {
                    info.UpdateTime = DateTime.Now;
                    info.Updator = user.Name;
                    info.UpdatorID = user.UID;
                    info.OverDueType = entity.PickUpConfig.OverDueType;
                    info.StorePickUpConfigID = entity.PickUpConfig.StorePickUpConfigID;
                    info.Time = entity.PickUpConfig.Time;
                    info.TimeType = entity.PickUpConfig.TimeType;
                    info.BeginTime = entity.PickUpConfig.BeginTime;
                    info.EndTime = entity.PickUpConfig.EndTime;
                    info.PickUpConfigIDList = entity.PickUpConfig.PickUpConfigIDList;
                    ProductPickUpConfigBussiness.GetInstance.update(info);
                }
                else
                {
                    info.Status = Mallcoo.Lib.Enum.Status.Deleted;
                    ProductPickUpConfigBussiness.GetInstance.update(info);
                }
            }
            else
            {
                if (entity.PickUpConfig != null)
                {
                    entity.PickUpConfig.ProductID = entity.Product.ID;
                    entity.PickUpConfig.ProductCode = entity.Product.Code;
                    entity.PickUpConfig.CreateTime = DateTime.Now;
                    entity.PickUpConfig.Creator = user.Name;
                    entity.PickUpConfig.CreatorID = user.UID;
                    entity.PickUpConfig.UpdateTime = DateTime.Now;
                    entity.PickUpConfig.Updator = user.Name;
                    entity.PickUpConfig.UpdatorID = user.UID;
                    entity.PickUpConfig.MallID = entity.Product.MallID;
                    entity.PickUpConfig.ShopID = entity.Product.ShopID;
                    entity.PickUpConfig.Status = Mallcoo.Lib.Enum.Status.Normal;
                    ProductPickUpConfigBussiness.GetInstance.Add(entity.PickUpConfig);
                }

            }

            #endregion
            #region 商品视频

            VideoRepo.DeleteOne(r => r.Type == VideoType.Product && r.RID == entity.Product.ID);
            if (!string.IsNullOrEmpty(entity.Video))
            {
                VideoRepo.Insert(new Entity.Other.Video()
                {
                    Type = Enum.VideoType.Product,
                    Url = entity.Video,
                    RID = entity.Product.ID
                });
            }
            #endregion

            #region 昂捷商品同步任务表
            RMISProductSyncTask(entity.Product.ProductSource3TP, entity.Product.MallID, entity.Product.ID);
            #endregion

            //同步更新其对应的需要更新的精选商品信息（商户自建商品）
            ProductChosenRep.UpdateByProduct(entity.Product.MallID, product, defaultPhotoUrl);

            //公共商品做数据同步
            if (product.ProductSource == ProductSource.PublicProduct)
            {
                PCLSyncBusiness.GetInstance.ConductPublicProduct(product, null, specExpensesUpdateDic);
            }

            #region 商品拓展表
            if (expand.ID == 0)
            {
                entity.Expand.MallId = product.MallID;
                entity.Expand.ShopId = product.ShopID;
                entity.Expand.ProductId = product.ID;
                entity.Expand.CreateTime = DateTime.Now;
                entity.Expand.Creator = user.Name;
                entity.Expand.CreatorID = user.UID;
                entity.Expand.UpdateTime = DateTime.Now;
                entity.Expand.Updator = user.Name;
                entity.Expand.UpdatorID = user.UID;
                expandRep.Insert(entity.Expand);
            }
            else
            {
                expandRep.UpdateById(product.ID, entity.Expand.OpenedPreSaleCount, entity.Expand.PreSaleCount, entity.Expand.StartNum, entity.Expand.IsFullScreen, entity.Expand.ThirdSkuList, entity.Expand.OpenServiceLabel, entity.Expand.ServiceLabelIdList, user.Name, user.UID, isMallCoo);
            }
            #endregion


            //加入操作日志
            OperationLogRepo.AddLog(entity.Product.MallID, user.UID, user.Name, "ProductUpdate", 2, null, entity);

            #endregion


            //券投放失败时提示
            if (product.ProductPrepaidType == ProductPrepaidType.Coupon && updatePutInCouponRes == false)
            {
                throw new Exception(updatePutInCouponMsg);
            }
        }

        /// <summary>
        /// 商品规格值数据删除
        /// </summary>
        /// <param name="work"></param>
        /// <param name="entity"></param>
        /// <param name="productSpecs"></param>
        /// <param name="guigeValueList"></param>
        /// <param name="user"></param>
        private void DelGuigeDatas(UnitOfWork work, ProductAddUpdateModel entity, List<ProductSpec> productSpecs
            , List<ProductPropertyValue> guigeValueList, OperatorUser user)
        {
            bool isDel = false;
            foreach (ProductPropertyValue ppValue in guigeValueList)
            {
                GuiGe guige = entity.GuiGes.FirstOrDefault(x => x.selectID == ppValue.ProductPropertyID && x.option.Exists(m => m.id == ppValue.ID || m.name == ppValue.Name));
                if (guige != null)
                {
                    //有值说明没做删除
                    continue;
                }

                List<ProductSpec> specList = productSpecs.Where(x => x.PropertyValueIds == ppValue.ID.ToString() || x.PropertyValueIds.Contains("," + ppValue.ID) || x.PropertyValueIds.Contains(ppValue.ID + ",")).ToList();
                if (specList == null || specList.Count == 0)
                {
                    //正常应该都能对上，对不上可能是数据有问题导致
                    continue;
                }

                foreach (ProductSpec spec in specList)
                {
                    //商品上的库存减少
                    work.ProductRep.MinusStoreCountForDelSpec(entity.Product.ID, spec.StoreCount, user.UID, user.Name);

                    //删除对应规格值
                    work.PropertyValueRep.DelForId(ppValue.ID, entity.Product.ID, user.UID, user.Name);

                    //删除商品规格
                    work.ProductSpec.DelForId(spec.ID, entity.Product.ID, user.UID, user.Name);
                    //删除商品规格值（包含公共库商品规格其它商场的所有价格）
                    work.ProductSpecExpenses.DelForSpecId(spec.ID, entity.Product.ID, user.UID, user.Name);
                }

                isDel = true;
            }

            if (isDel)
            {
                work.Save();
            }
        }


        /// <summary>
        /// 昂捷商品同步
        /// </summary>
        /// <param name="productSource3TP"></param>
        /// <param name="mallID"></param>
        /// <param name="productID"></param>
        private void RMISProductSyncTask(ProductSource3TP productSource3TP, long mallID, long productID)
        {
            if (productSource3TP != ProductSource3TP.RMIS)
            {
                return;
            }

            RMISSyncTaskRep.Insert(new RMISSyncTask()
            {
                MallID = mallID,
                ProductID = productID
            });
        }


        /// <summary>
        /// 获取商品信息
        /// </summary>
        /// <param name="id">商品ID</param>
        /// <returns></returns>
        public Result<ProductOneDomain> GetProductOneDomain(long id)
        {
            var result = new Result<ProductOneDomain>() { Data = new ProductOneDomain() };
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    var product = work.ProductRep.Get(id);
                    if (product == null)
                    {
                        throw new Exception("商品不存在");
                    }
                    result.Data.Product = product;
                    result.Data.ProductDesc = work.ProductDesc.Get(r => r.ProductID == id && r.Status == Mallcoo.Lib.Enum.Status.Normal);
                    result.Data.ProductPropertys = work.PropertyRep.GetList(r => r.ProductID == id && r.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();
                    result.Data.ProductPropertyValues = work.PropertyValueRep.GetList(r => r.ProductID == id && r.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();
                    result.Data.ProductSpecs = work.ProductSpec.GetList(r => r.ProductID == id && r.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();
                    result.Data.ProductSpecExpensess = work.ProductSpecExpenses.GetList(r => r.ProductID == id && r.MallID == result.Data.Product.MallID && r.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();
                    result.Data.CategoryIdList = work.ProductCategoryRep.GetList(x => x.ProductID == id && !x.IsDeleted).Select(x => x.CategoryID).ToList();
                    result.Data.ProductDeliveryChannels = work.ProductDeliveryChannels.Get(x => x.ProductID == product.ID && !x.IsDeleted && x.Status == Status.Normal) ?? new ProductDeliveryChannels();
                }
                var map = this.ProductCategoryMapRep.Get(r => r.ProductID == id && r.MallID == result.Data.Product.MallID);
                if (map != null && map.CustomerCategoryIDList != null & map.CustomerCategoryIDList.Count > 0)
                {
                    result.Data.CustomerCategoryIDList = map.CustomerCategoryIDList;
                }
                var photos = this.PhotoRep.GetList(r => r.RID == id && r.Status == Mallcoo.Lib.Enum.Status.Normal).OrderBy(r => r.Rank);
                result.Data.Photos = photos.Where(r => r.Type == Enum.PhotoType.ProductPhoto).ToList();
                result.Data.SharePhoto = photos.FirstOrDefault(r => r.Type == PhotoType.ProductSharePhoto)?.Url ?? "";
                result.Data.Video = this.VideoRepo.Get(r => r.Type == Enum.VideoType.Product && r.RID == id)?.Url ?? "";
                var pickUpConfig = ProductPickUpConfigBussiness.GetInstance.Get(result.Data.Product.ID) ?? new ProductPickUpConfig();

                result.Data.PickUpConfig = JsonConvert.DeserializeObject<ProductPickUpConfigVm>(JsonConvert.SerializeObject(pickUpConfig));
                var StorePickUpConfigList = StorePickUpConfigBusiness.GetInstance.GetList(result.Data.Product.MallID, result.Data.Product.ShopID);
                if (result.Data.PickUpConfig.StorePickUpConfigID != 0)
                {
                    var storePickUpConfig = StorePickUpConfigList.FirstOrDefault(o => o.ID == result.Data.PickUpConfig.StorePickUpConfigID) ?? new StorePickUpConfigResponse();
                    result.Data.PickUpConfig.PickUpAddress = storePickUpConfig.PText + storePickUpConfig.CText + storePickUpConfig.AText + storePickUpConfig.Address;
                    if (!string.IsNullOrEmpty(result.Data.PickUpConfig.PickUpAddress))
                    {
                        result.Data.PickUpConfig.IsLimitPickUp = true;
                    }
                }
                #region 获取电子券所绑定的券信息

                if (result.Data.Product.ProductPrepaidType == ProductPrepaidType.Coupon)
                {
                    var specCouponList = SpecCouponRep.GetList(x => x.ProductID == id && x.Status == Mallcoo.Lib.Enum.Status.Normal);

                    var cvrIds = specCouponList.Select(x => x.CVRID).Distinct().ToList();
                    var GetCVRResult = ProductCouponBusiness.GetInstance.GetCVRByIds(cvrIds);

                    var specCouponDTO = Web.Util.ModelConverter.ConvertObject<List<SpecCoupon>, List<SpecCouponModel>>(specCouponList);

                    foreach (var specCoupon in specCouponDTO)
                    {
                        var couponInfo = GetCVRResult.Data.GetCouponRuleOutList.FirstOrDefault(x => x.ID == specCoupon.CVRID);
                        if (couponInfo == null)
                        {
                            continue;
                        }
                        specCoupon.RuleNo = couponInfo.RuleNo;
                        specCoupon.Name = couponInfo.Name;
                        specCoupon.StoreOverCount = couponInfo.StoreOverGount;
                        specCoupon.IsSupportPassword = couponInfo.IsPwdForVerify;
                        specCoupon.IsThirdVCode = couponInfo.IsThirdVCode;
                        specCoupon.YXQ = couponInfo.ValidityDateDesc;

                        switch (couponInfo.Verification)
                        {
                            case Mc.CouponCenter.Enum.VerificationType.None:
                                specCoupon.Provide = "无";
                                break;
                            case Mc.CouponCenter.Enum.VerificationType.NotVerification:
                                specCoupon.Provide = "无需核销";
                                break;
                            case Mc.CouponCenter.Enum.VerificationType.MallVerification:
                                specCoupon.Provide = "商场";
                                break;
                            case Mc.CouponCenter.Enum.VerificationType.ShopVerification:
                                specCoupon.Provide = "商家";
                                break;
                            default:
                                break;
                        }
                    }

                    result.Data.SpecCoupons = specCouponDTO;
                }

                #endregion

                #region 商品拓展字段
                result.Data.Expand = expandRep.Get(x => x.ProductId == id) ?? new ProductExpand();
                result.Data.Expand.ThirdSkuList = result.Data.Expand.ThirdSkuList ?? new List<ThirdSku>();
                #endregion
                return result;
            }
            catch (Exception ex)
            {
                result.SetException(ex);
                return result;
            }
        }



        /// <summary>
        /// 商品保存数据检查
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Result CheckProduct(ProductAddUpdateModel entity, bool isMallCoo = false)
        {
            var result = new Result();
            if (entity.Product == null)
            {
                result.SetError("参数有误");
                return result;
            }
            if (string.IsNullOrWhiteSpace(entity.Product.Name))
            {
                result.SetError("商品名称不能为空");
                return result;
            }
            if (IncludeSpecChar(entity.Product.Name))
            {
                result.SetError("商品名称中包含特殊字符，请检查");
                return result;
            }
            if (entity.Photos == null || entity.Photos.Count == 0)
            {
                result.SetError("请上传商品图片信息");
                return result;
            }
            if (entity.GuiGes == null || entity.GuiGes.Count == 0)
            {
                result.SetError("商品规格不能为空");
                return result;
            }
            if (entity.GuiGeDatas == null || entity.GuiGeDatas.Count == 0)
            {
                result.SetError("商品sku价格信息不能为空");
                return result;
            }
            foreach (var item in entity.GuiGes)
            {
                if (string.IsNullOrWhiteSpace(item.select))
                {
                    result.SetError("商品规格不能为空");
                    return result;
                }
                if (IncludeSpecChar(item.select))
                {
                    result.SetError("商品规格中包含特殊字符，请检查");
                    return result;
                }
                if (item.option == null || item.option.Count == 0)
                {
                    result.SetError("商品规格值不能为空");
                    return result;
                }
                foreach (var option in item.option)
                {
                    if (string.IsNullOrWhiteSpace(option.name))
                    {
                        result.SetError("商品规格值不能为空");
                        return result;
                    }
                    if (IncludeSpecChar(option.name))
                    {
                        result.SetError("商品规格值中包含特殊字符，请检查");
                        return result;
                    }
                    option.name = option.name.Trim();
                }
                item.select = item.select.Trim();
            }
            foreach (var item in entity.GuiGeDatas)
            {
                if (string.IsNullOrWhiteSpace(item.option1))
                {
                    result.SetError("规格值参数错误");
                    return result;
                }
                item.option1 = item.option1.Trim();
                var property1 = entity.GuiGes[0].option.Where(x => x.name == item.option1);
                if (property1 == null)
                {
                    result.SetError("参数有误，请刷新后重试");
                    return result;
                }
                if (entity.GuiGes.Count > 1)
                {
                    if (string.IsNullOrWhiteSpace(item.option2))
                    {
                        result.SetError("规格值参数错误");
                        return result;
                    }
                    item.option2 = item.option2.Trim();
                    var property2 = entity.GuiGes[0].option.Where(x => x.name == item.option2);
                    if (property2 == null)
                    {
                        result.SetError("参数有误，请刷新后重试");
                        return result;
                    }
                }
            }


            if (entity.GuiGes.Count != entity.GuiGes.Select(x => x.select).Distinct().Count())
            {
                result.SetError("商品规格不能重复");
                return result;
            }

            entity.Product.Name = entity.Product.Name.Trim();

            if (entity.Product.DeliverType == DeliverType.StorePickup || entity.Product.DeliverType == (DeliverType.StorePickup | DeliverType.Logistics))
            {
                if (entity.PickUpConfig == null)
                {
                    result.SetError("请填写自提信息");
                    return result;
                }
                else if (entity.PickUpConfig.Time <= 0 && entity.PickUpConfig.TimeType != PickUpTimeType.FixedInterval)
                {
                    result.SetError("请填写自提过期时间");
                    return result;
                }
                else if (entity.PickUpConfig.StorePickUpConfigID <= 0 && entity.PickUpConfig.TimeType != PickUpTimeType.PreBookDay && entity.PickUpConfig.TimeType != PickUpTimeType.PreBookHour)
                {
                    result.SetError("请选择商品的自提点");
                    return result;
                }
                else if (entity.PickUpConfig.StorePickUpConfigID <= 0)
                {
                    result.SetError("请选择商品的自提点");
                    return result;
                }
                else if (entity.PickUpConfig.TimeType == PickUpTimeType.Hour && entity.PickUpConfig.Time > 24)
                {
                    result.SetError("自提有效期,只能输入1-24小时");
                    return result;
                }
                else if (entity.PickUpConfig.TimeType == PickUpTimeType.Day && entity.PickUpConfig.Time > 180)
                {
                    result.SetError("自提有效期,只能输入1-180天");
                    return result;
                }
                if (entity.PickUpConfig.TimeType == PickUpTimeType.FixedInterval && (!entity.PickUpConfig.BeginTime.HasValue || !entity.PickUpConfig.EndTime.HasValue))
                {
                    result.SetError("自提固定时段未填写完整");
                    return result;
                }
                if (entity.PickUpConfig.TimeType == PickUpTimeType.FixedInterval && entity.PickUpConfig.BeginTime.Value > entity.PickUpConfig.EndTime.Value)
                {
                    result.SetError("提货开始时间不能大于结束时间");
                    return result;
                }
                if (entity.PickUpConfig.TimeType == PickUpTimeType.FixedInterval && (entity.PickUpConfig.EndTime.Value - entity.PickUpConfig.BeginTime.Value).TotalHours <= 1)
                {
                    result.SetError("提货开始时间和结束时间之间需大于1小时");
                    return result;

                }
                if (entity.PickUpConfig.TimeType == PickUpTimeType.FixedInterval && entity.PickUpConfig.EndTime <= DateTime.Now)
                {
                    result.SetError("提货结束时间不能小于当前时间");
                    return result;
                }
                if ((entity.PickUpConfig.TimeType == PickUpTimeType.PreBookDay || entity.PickUpConfig.TimeType == PickUpTimeType.PreBookHour) && (entity.PickUpConfig.PickUpConfigIDList == null || entity.PickUpConfig.PickUpConfigIDList.Count == 0))
                {
                    result.SetError("请选择自提点");
                    return result;
                }

                //判断商户是否配置提货时间配置
                if (entity.PickUpConfig.TimeType == PickUpTimeType.PreBookDay || entity.PickUpConfig.TimeType == PickUpTimeType.PreBookHour)
                {
                    var config = shopPickUpTimeConfigRep.GetOne(entity.Product.MallID, entity.Product.ShopID);
                    if (config == null)
                    {
                        result.SetError("请配置提货时间");
                        return result;
                    }
                }
            }
            else if (entity.Product.DeliverType != DeliverType.Coupon)
            {
                entity.PickUpConfig = null;
            }

            // 校验商户是否入驻
            if (entity.Product.MallID == 0 && entity.Product.ShopID == BusinessConfig.VirtulShopID)
            {
                return result;
            }
            var checkResult = MallShopBusiness.GetInstance.CheckShopSettleIn(entity.Product.MallID, entity.Product.ShopID);
            if (!checkResult.Data)
            {
                result.SetError("抱歉，本店铺暂未完成商场电商入驻流程，请联系商场管理员");
            }
            if (!isMallCoo && entity.Expand != null && entity.Expand.StartNum > 0)
            {
                var productStore = entity.GuiGeDatas?.Sum(x => x.stock ?? 0);
                if (entity.Expand.StartNum > productStore)
                {
                    result.SetError("起购数量不能超过总库存数");
                }
                else if (entity.Product.HasQtyLimit && entity.Expand.StartNum > entity.Product.QtyLimit)
                {
                    result.SetError("起购数量不能大于当前商品的限购总数或周期限购数");
                }

            }

            #region 若是昂捷商品新增时需要校验商品code 是否正确

            if (entity.Product.ProductSource3TP == ProductSource3TP.RMIS)
            {
                var rmisRes = CheckRMISProduct(entity);
                if (rmisRes.Code != CodeEnum.Success)
                {
                    result.SetError(rmisRes.Message);
                    return result;
                }
            }
            else
            {
                entity.Expand.ThirdSkuList = new List<ThirdSku>();
            }
            if (entity.Product.ProductPrepaidType == ProductPrepaidType.Virtual && entity.Product.ProductPlatform == ProductPlatformEnum.AllinPay)
            {
                entity.Product.ProductSource3TP = ProductSource3TP.AllinPay;
            }
            if (entity.Product.ProductPrepaidType == ProductPrepaidType.Virtual && entity.Product.ProductPlatform == ProductPlatformEnum.AllinPay && (entity.Product.ProductPlatform == ProductPlatformEnum.None || entity.Product.PlatformLimitType == 0))
            {
                result.SetError("虚拟商品相关信息错误");
                return result;
            }
            #endregion

            if (entity.Expand.OpenServiceLabel && entity.Expand.ServiceLabelIdList.Count == 0)
            {
                result.SetError("请选择商品服务标签");
                return result;
            }

            if (entity.Product.ProductPrepaidType == ProductPrepaidType.TakeOut)
            {
                if (entity.CategoryIdList == null || entity.CategoryIdList.Where(x => x > 0).Count() == 0)
                {
                    result.SetError("请选择商品分分类");
                }
            }
            if (entity.Product.ProductPrepaidType == ProductPrepaidType.Virtual)
            {
                entity.Product.DeliverType = DeliverType.Virtual;
            }

            if (entity.DeliveryChannelType == DeliveryChannelType.TiktokApplet)
            {
                if (entity.GuiGeDatas.Count > 1)
                {
                    result.SetError("抖音商品仅支持添加单个sku");
                    return result;
                }
                foreach (var item in entity.GuiGeDatas)
                {
                    if (item.guigeCouponDatas.Count > 1)
                    {
                        result.SetError("抖音商品仅添加单张券");
                        return result;
                    }
                }
                if (!entity.Product.PutawayStartTime.HasValue || !entity.Product.PutawayEndTime.HasValue)
                {

                    result.SetError("抖音商品必须配置自动开售时间");
                    return result;
                }
                if (entity.GuiGeDatas.Exists(x => !x.marketPrice.HasValue) || entity.GuiGeDatas.Exists(x => x.marketPrice == 0))
                {
                    result.SetError("抖音商品必须设置划线价");
                    return result;
                }
                //if (entity.GuiGeDatas.Exists(x => x.sumPrice < 9))
                //{
                //    result.SetError("抖音商品实付价设置最低不能小于9元");
                //    return result;
                //}
                if (entity.GuiGeDatas.Exists(x => x.marketPrice <= x.sumPrice))
                {

                    result.SetError("抖音商品划线价必须大于销售价");
                    return result;
                }
                //当前仅只能配置一张券
                var guigeCouponData = entity.GuiGeDatas.FirstOrDefault().guigeCouponDatas.FirstOrDefault();

                var couponRes = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetRuleListByIDs(new Mc.Coupon.API.ContractModel.DTO.V1.Rule.GetRuleDetailByIDParam
                {
                    RuleID = guigeCouponData.CVRID
                });
                if (couponRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    result.SetError("获取券模板信息失败：" + couponRes.Message);
                    return result;
                }
                var coupon = couponRes.Data;
                if (coupon.IndateType != Mc.CouponCenter.Enum.IndateType.RelativeDays && coupon.IndateType != Mc.CouponCenter.Enum.IndateType.Fixed)
                {
                    result.SetError("抖音商品券有效期仅支持固定时间与指定天数");
                    return result;
                }

                if (coupon.IndateType == Mc.CouponCenter.Enum.IndateType.Fixed)
                {
                    if (!IsValidCouponTime(coupon.FixedDateBegin) || !IsValidCouponTime(coupon.FixedDateEnd))
                    {
                        result.SetError("抖音商品券有效期仅支持固定时间必须00:00:00或23:59:59");
                        return result;
                    }
                }
                if (coupon.IndateType == Mc.CouponCenter.Enum.IndateType.RelativeDays)
                {
                    if (!coupon.DelayEffectiveTime.Equals(new TimeSpan(0, 0, 0)) || !coupon.EffectiveTime.Equals(new TimeSpan(23, 59, 59)))
                    {
                        result.SetError("抖音商品券有效期仅支持相对时间必须00:00:00开始，23:59:59结束");
                        return result;
                    }
                }
                if (coupon.IndateType == Mc.CouponCenter.Enum.IndateType.RelativeDays && coupon.DelayEffectiveDays != 0)
                {
                    result.SetError("抖音商品券有效期仅支持当天生效");
                    return result;
                }
            }

            return result;
        }

        private bool IsValidCouponTime(DateTime time)
        {
            TimeSpan timeSpan = new TimeSpan(time.Hour, time.Minute, time.Second);
            return timeSpan.Equals(new TimeSpan(0, 0, 0)) || timeSpan.Equals(new TimeSpan(23, 59, 59));
        }


        /// <summary>
        /// 特殊字符
        /// </summary>
        private readonly string specChar = "[`~!@#$^%&*()=|{}':;',\\[\\].<>/?~！@#￥……&*（）—|{}【】；‘’，。/*-+]+";

        /// <summary>
        /// 校验是否包含特殊字符
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public bool IncludeSpecChar(string str)
        {
            return false;
            //if (string.IsNullOrWhiteSpace(str))
            //{
            //    return false;
            //}

            //string newStr = Regex.Replace(str, specChar, "", RegexOptions.IgnoreCase);
            //return newStr != str;
        }

        /// <summary>
        /// 获取昂捷商品信息
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        public Result<GetRIMSProductInfoModel> GetRIMSProductInfo(GetRIMSProductInfoRequest req)
        {
            var result = new Result<GetRIMSProductInfoModel>();
            GetPrdBaseInfoRequest request = new GetPrdBaseInfoRequest()
            {
                IsNotPage = false,
                CurrentPage = 1,
                PageSize = 1,
                Tag = new ThirdParty.Service.Model.RMIS.Tag
                {
                    GdsCode = req.Code,
                    GdsName = "",
                }
            };
            var res = RMIS_ProductService.GetInstance.GetPrdBaseInfo(req.MallID, request);
            if (!res.IsSuccess)
            {
                result.SetError("获取昂捷商品信息失败");
                return result;
            }
            if ((res.ObjectData?.RowsCount ?? 0) != 1)
            {
                result.SetError($"商品sku编码有误");
                return result;
            }
            result.Data = ModelConverter.ConvertObject<GetPrdBaseInfo_Model, GetRIMSProductInfoModel>(res.ObjectData.ReturnObject.FirstOrDefault());
            return result;
        }
    }
}
