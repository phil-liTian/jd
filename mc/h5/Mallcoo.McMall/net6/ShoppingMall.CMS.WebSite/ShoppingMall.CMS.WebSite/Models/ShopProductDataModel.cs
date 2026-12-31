using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Tiktok;

namespace ShoppingMall.CMS.WebSite.Models
{
    public class ShopProductDataModel
    {
        public long ID { get; set; }

        public List<long> CustomerCategoryID { get; set; }

        public List<ExpensesType> ExpensesTypeID { get; set; }

        public ExpensesType GetExpensesType()
        {
            var d = this.ExpensesTypeID[0];
            for (int i = 1; i < this.ExpensesTypeID.Count; i++)
            {
                d = d | this.ExpensesTypeID[i];
            }
            return d;
        }

        public decimal Bonus { get; set; }

        public string GuiGes { get; set; }

        public List<GuiGe> GetGuiGes()
        {
            if (!string.IsNullOrWhiteSpace(this.GuiGes))
            {
                var settings = new JsonSerializerSettings()
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                };

                return JsonConvert.DeserializeObject<List<GuiGe>>(this.GuiGes, settings);
            }
            else
            {
                return new List<GuiGe>();
            }
        }

        public string GuiGeDatas { get; set; }


        public List<GuiGeData> GetGuiGeDatas()
        {
            if (!string.IsNullOrWhiteSpace(this.GuiGeDatas))
            {
                var settings = new JsonSerializerSettings()
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                };

                var list = JsonConvert.DeserializeObject<List<GuiGeData>>(this.GuiGeDatas, settings);

                #region 商品计费方式处理（废弃）
                //ExpensesType? price = null;
                //ExpensesType? point = null;
                //ExpensesType? priceAndPoint = null;
                //foreach (var item in list)
                //{
                //    if ((item.price.HasValue && item.price > 0) && (item.point.HasValue && item.point > 0))
                //    {
                //        priceAndPoint = ExpensesType.CashAndPoints;
                //        break;
                //    }
                //    if (item.price.HasValue && item.price > 0)
                //    {
                //        price = ExpensesType.Cash;
                //    }
                //    if (item.point.HasValue && item.point > 0)
                //    {
                //        point = ExpensesType.Points;
                //    }
                //}
                //this.ExpensesTypeID = new List<ExpensesType>();
                //if (priceAndPoint.HasValue)
                //{
                //    this.ExpensesTypeID.Add(priceAndPoint.Value);
                //}
                //else
                //{
                //    if (price.HasValue)
                //    {
                //        this.ExpensesTypeID.Add(price.Value);
                //    }
                //    if (point.HasValue)
                //    {
                //        this.ExpensesTypeID.Add(point.Value);
                //    }
                //}
                #endregion

                #region 商品计费方式处理
                //全部都当成是 xx元+xx积分 的混合计费方式
                this.ExpensesTypeID.Add(ExpensesType.CashAndPoints);
                #endregion

                return list;
            }
            throw new Exception("请填写商品规格详细数据");
        }


        public string Code { get; set; }

        public string Name { get; set; }

        public decimal Price { get; set; }

        public decimal MarketPrice { get; set; }

        public string Unit { get; set; }

        /// <summary>
        /// 商品卖点
        /// </summary>
        public string SellingPoints { get; set; }

        public bool HasQtyLimit { get; set; }

        public int QtyLimit { get; set; }
        /// <summary>
        /// 周期性限购类型
        /// </summary>
        public PeriodLimitTypeEnum PeriodLimitType { get; set; }

        /// <summary>
        /// 限购类型
        /// </summary>
        public QtyLimitTypeEnum QtyLimitType { get; set; }
        /// <summary>
        /// 是否需要填写清关信息
        /// </summary>
        public bool HasCustomClear { get; set; }

        /// <summary>
        /// 是否开启会员等级折扣（默认false：不开启）
        /// </summary>
        public bool IsOpenCLDiscount { get; set; }

        /// <summary>
        /// 商品仓库编码
        /// </summary>
        public string WarehouseCode { get; set; }

        /// <summary>
        /// 是否支持用户预约配送时间（默认false：不开启）
        /// SBD:Support Booking Delivery
        /// </summary>
        public bool IsSBDTime { get; set; }

        public long StoreCount { get; set; }

        public List<DeliverType> DeliverType { get; set; }

        public DeliverType GetDeliverType()
        {
            var d = this.DeliverType[0];
            for (int i = 1; i < this.DeliverType.Count; i++)
            {
                d = d | this.DeliverType[i];
            }
            return d;
        }

        public List<string> Photo1 { get; set; }

        /// <summary>
        /// 视频地址
        /// </summary>
        public string Video { get; set; }

        /// <summary>
        /// 分享封面图
        /// </summary>
        public string SharePhoto { get; set; }

        /// <summary>
        /// 分享标题
        /// </summary>
        public string ShareTitle { get; set; }

        /// <summary>
        /// 关闭分享
        /// </summary>
        public bool CloseShare { get; set; }

        /// <summary>
        /// 仅直播间展示
        /// </summary>
        public bool OnlyLiveBroadcast { get; set; }

        public long DeliverTemplateID { get; set; }

        public int Rank { get; set; }

        public string Remark1 { get; set; }

        public string Remark2 { get; set; }

        public DateTime? PutawayStartTime { get; set; }
        /// <summary>
        /// 销售时间开始前是否隐藏C端展示
        /// </summary>
        public bool BeforeStartTimeHide { get; set; }

        public DateTime? PutawayEndTime { get; set; }

        /// <summary>
        /// 销售时间结束后是否隐藏C端展示
        /// </summary>
        public bool OverEndTimeHide { get; set; }

        public string Content { get; set; }

        public long ShopID { get; set; }

        public long MallID { get; set; }
        public long GroupID { get; set; }

        public ProductPrepaidType ProductPrepaidType { get; set; }

        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 是否从积分商城导入，0：不导入(默认)，1：导入
        /// </summary>
        public int IsImport { get; set; }

        public long ChannelID { get; set; }

        /// <summary>
        /// 1 商户自建商品，2，从PCL导入到商户的商品，3.公共商品库商品
        /// </summary>
        public ProductSource ProductSource { get; set; }

        /// <summary>
        /// 用于标记商品是猫酷商品，还是第三方商品
        /// </summary>
        public ProductSource3TP ProductSource3TP { get; set; }


        #region 自提地址配置

        /// <summary>
        /// 关联商户自提点配置表ID
        /// </summary>
        public long StorePickUpConfigID { get; set; }

        /// <summary>
        /// 关联商户自提点配置表ID 仅预约情况下有值
        /// </summary>
        public List<long> PickUpConfigIDList { get; set; }

        /// <summary>
        /// 天数或者小时 
        /// </summary>
        public int Time { get; set; }

        /// <summary>
        /// 逾期时间类型 (小时或天)
        /// </summary>
        public PickUpTimeType TimeType { get; set; }

        /// <summary>
        /// 逾期处理类型 (自动退款或完成交易)
        /// </summary>
        public PickUpOverDueType OverDueType { get; set; }

        /// <summary>
        /// 固定时段 开始时间
        /// </summary>
        public DateTime? BeginTime { get; set; }

        /// <summary>
        /// 固定时段 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
        #endregion

        /// <summary>
        /// 是否开启预设商品销量
        /// </summary>
        public bool OpenedPreSaleCount { get; set; }

        /// <summary>
        /// 预设商品销量
        /// </summary>
        public long PreSaleCount { get; set; }

        /// <summary>
        /// 起售数量
        /// </summary>
        public int StartNum { get; set; }

        /// <summary>
        /// 商品描述是否全屏
        /// </summary>
        public bool IsFullScreen { get; set; }

        /// <summary>
        /// 打包费
        /// </summary>
        public decimal ParkingFee { get; set; }

        /// <summary>
        /// 新商品分类（餐饮分类）
        /// </summary>
        public List<long> CategoryIdList { get; set; }

        /// <summary>
        /// 关联第三方sku
        /// </summary>
        public List<ThirdSku> ThirdSkuList { get; set; }


        /// <summary>
        /// 商品所属平台
        /// </summary>
        public ProductPlatformEnum ProductPlatform { get; set; }

        /// <summary>
        /// 平台限制 如 ProductPlatform 为1  则表示 1 限制下单人手机号  2 不限制
        /// </summary>
        public PlatformLimitTypeEnum PlatformLimitType { get; set; }

        /// <summary>
        /// 是否开启商品服务标签
        /// </summary>
        public bool OpenServiceLabel { get; set; }

        /// <summary>
        /// 关联商品服务标签ID集合
        /// </summary>
        public List<long> ServiceLabelIds { get; set; }

        /// <summary>
        /// 渠道类型
        /// </summary>
        public DeliveryChannelType DeliveryChannelType { get; set; }

        /// <summary>
        /// 抖音商品类型 1 团购套餐  11 代金券 ，历史数据为0 则默认 1 
        /// </summary>
        public TiktokProductTypeEnum TiktokProductType { get; set; }

        /// <summary>
        /// 抖音订单结算方式 默认总部结算
        /// </summary>
        public TiktokSettleTypeEnum TiktokSettleType { get; set; }

        /// <summary>
        /// 橙券商品充值账号类型
        /// </summary>
        public List<RechargeAccountType> RechargeAccountTypeList { get; set; }


        #region 抖音码

        /// <summary>
        /// 抖音码 可核销商户
        /// </summary>
        public List<long> TiktokShopIdList { get; set; }

        /// <summary>
        /// 抖音码时效类型 1 固定时段 2 发券后有效期
        /// </summary>
        public int TiktokCodeTimeType { get; set; }

        /// <summary>
        /// 固定时段 起始时间 xxxx-xx-xx 00:00:00
        /// </summary>
        public DateTime? TiktokCodeSTime { get; set; }

        /// <summary>
        /// 固定时段 结束时间  xxxx-xx-xx 23:59:59
        /// </summary>
        public DateTime? TiktokCodeETime { get; set; }

        /// <summary>
        /// 发券后有效期 天数，到23:59:59
        /// </summary>
        public int TiktokCodeValidDay { get; set; }
        #endregion

        public ShopProductDataModel()
        {
            this.CustomerCategoryID = new List<long>();
            this.DeliverType = new List<DeliverType>();
            this.Photo1 = new List<string>();
            this.ExpensesTypeID = new List<ExpensesType>();
            this.CategoryIdList = new List<long>();

            this.ThirdSkuList = new List<ThirdSku>();
        }

        public ProductAddUpdateModel ToEntity()
        {
            #region 基础参数校验
            if (this.CustomerCategoryID.Count == 0 && this.ProductPrepaidType != ProductPrepaidType.TakeOut)
            {
                throw new Exception("请选择商品分类【商品分类】");
            }
            if (this.CategoryIdList.Count == 0 && this.ProductPrepaidType == ProductPrepaidType.TakeOut)
            {
                throw new Exception("请选择商品分类【商品分类】");
            }
            if (this.ProductSource == ProductSource.PublicProduct && this.ChannelID <= 0)
            {
                throw new Exception("请选择渠道【选择渠道】");
            }
            if (string.IsNullOrWhiteSpace(this.Code))
            {
                throw new Exception("请填写商品属性【商品编码】");
            }
            if (string.IsNullOrWhiteSpace(this.Name))
            {
                throw new Exception("请填写商品属性【名称】");
            }
            if (string.IsNullOrWhiteSpace(this.Unit))
            {
                throw new Exception("请填写商品属性【单位】");
            }
            //在后面从默认sku的市场价赋值，所以此处无需再作此判断
            //if(this.MarketPrice <= 0)
            //{
            //    throw new Exception("商品 市场价 必须大于0");
            //}
            if (!string.IsNullOrEmpty(this.ShareTitle) && this.ShareTitle.Length >= 30)
            {
                throw new Exception("分享标题须在30字以内");
            }
            #endregion

            #region 获取配置的商品金额与积分的转换比例
            var mallConfigGetUrl = string.Format(CMSAPIUrlConfig.MallConfig_Get, MallID);
            var mallConfigResult = CMSAPIClient._client.Get<Result<Entity.MallConfig>>(mallConfigGetUrl);
            if (mallConfigResult.Data == null)
            {
                mallConfigResult.Data = new Entity.MallConfig();
            }
            #endregion

            #region 规格表填写 验证
            var guiges = GetGuiGes();
            List<GuiGeData> guigedatas = GetGuiGeDatas();
            if (guiges == null || guiges.Count == 0 || guigedatas == null || guigedatas.Count == 0)
            {
                throw new Exception("请设置商品规格");
            }

            foreach (var guigedata in guigedatas)
            {
                #region 规格重复名称验证
                int guigeCount = guigedatas.Count(x => x.option1 == guigedata.option1 && x.option2 == guigedata.option2 && x.option3 == guigedata.option3);
                if (guigeCount > 1)
                {
                    throw new Exception("【" + guigedata.GetOption() + "】这种规格重复，请检查后重新设置规格");
                }
                #endregion

                if (ProductSource3TP != ProductSource3TP.JD && guigedata.stock.HasValue == false)
                {
                    throw new Exception("【" + guigedata.GetOption() + "】这种规格的库存是必填项");
                }
                if (ProductSource3TP != ProductSource3TP.JD && guigedata.stock < 0)
                {
                    throw new Exception("【" + guigedata.GetOption() + "】这种规格的库存必须大于等于0");
                }

                if (ID <= 0 && ProductPrepaidType == ProductPrepaidType.Coupon && guigedata.stock <= 0)
                {
                    //电子券商品新增时，规格库存必须大于0；编辑时不作限制
                    throw new Exception("【" + guigedata.GetOption() + "】这种规格的库存必须大于0");
                }

                //if (!guigedata.marketPrice.HasValue)
                //{
                //    throw new Exception("【" + guigedata.GetOption() + "】这种规格的划线价是必填项");
                //}
                //if (!guigedata.costPrice.HasValue)
                //{
                //    throw new Exception("【" + guigedata.GetOption() + "】这种规格的成本价是必填项");
                //}
                if (ProductSource3TP != ProductSource3TP.JD && !guigedata.sumPrice.HasValue)
                {
                    throw new Exception("【" + guigedata.GetOption() + "】这种规格的销售价是必填项");
                }
                //if (guigedata.marketPrice <= 0)
                //{
                //    throw new Exception("【" + guigedata.GetOption() + "】这种规格的划线价必须大于0");
                //}
                //if (guigedata.costPrice <= 0)
                //{
                //    throw new Exception("【" + guigedata.GetOption() + "】这种规格的成本价必须大于0");
                //}
                if (ProductSource3TP != ProductSource3TP.JD && guigedata.sumPrice <= 0)
                {
                    throw new Exception("【" + guigedata.GetOption() + "】这种规格的销售价必须大于0");
                }
                if (ProductSource3TP != ProductSource3TP.JD && (!guigedata.price.HasValue || guigedata.price <= 0) && (!guigedata.point.HasValue || guigedata.point <= 0))
                {
                    throw new Exception("【" + guigedata.GetOption() + "】这种规格的需支付金额和积分必须至少填写一个（且必须大于0）");
                }
                #region 防止页面上没填写价格或积分时，此处为null会有问题
                if (!guigedata.price.HasValue)
                {
                    guigedata.price = 0;
                }
                if (!guigedata.point.HasValue)
                {
                    guigedata.point = 0;
                }
                #endregion

                #region 不同计费方式下填写的验证（废弃：默认都是混合支付，价格和积分其中一个有值就行）
                //if (this.ExpensesTypeID.Contains(ExpensesType.Cash) || this.ExpensesTypeID.Contains(ExpensesType.CashAndPoints))
                //{
                //    if (!guigedata.price.HasValue)
                //    {
                //        throw new Exception("【" + guigedata.GetOption() + "】这种规格的价格是必填项");
                //    }
                //    if (guigedata.price <= 0)
                //    {
                //        throw new Exception("【" + guigedata.GetOption() + "】这种规格的价格必须大于0");
                //    }
                //}
                //if (this.ExpensesTypeID.Contains(ExpensesType.Points) || this.ExpensesTypeID.Contains(ExpensesType.CashAndPoints))
                //{
                //    if (!guigedata.point.HasValue)
                //    {
                //        throw new Exception("【" + guigedata.GetOption() + "】这种规格的积分是必填项");
                //    }
                //    if (guigedata.point <= 0)
                //    {
                //        throw new Exception("【" + guigedata.GetOption() + "】这种规格的积分必须大于0");
                //    }
                //}
                #endregion

                #region 规格的积分值转换必须要符合后台配置的比例

                if (ProductSource3TP != ProductSource3TP.JD)
                {
                    Tuple<bool, string> checkResult = ShoppingMall.Web.Util.ProductHelper.CheckPoint(mallConfigResult.Data.ProductMoney, mallConfigResult.Data.ProductBonus, guigedata.sumPrice.Value, guigedata.price.Value, guigedata.GetOption(), guigedata.point.Value);
                    if (!checkResult.Item1) { throw new Exception(checkResult.Item2); }
                }
                #endregion

                #region 电子券验证
                if (this.ProductPrepaidType == ProductPrepaidType.Coupon && this.ProductPlatform != ProductPlatformEnum.TiktokCode)
                {
                    if (guigedata.guigeCouponDatas == null || guigedata.guigeCouponDatas.Count <= 0)
                    {
                        throw new Exception("【" + guigedata.GetOption() + "】:请选择绑定至少一张电子券");
                    }

                    if (guigedata.guigeCouponDatas.Count > 10)
                    {
                        throw new Exception("【" + guigedata.GetOption() + "】:最多添加十张电子券");
                    }

                    var checkDup = guigedata.guigeCouponDatas.GroupBy(x => x.CVRID).ToDictionary(x => x.Key);

                    var dupCouponData = checkDup.Where(x => x.Value.Count() > 1).ToList();
                    if (dupCouponData != null && dupCouponData.Count > 0)
                    {
                        throw new Exception("【" + guigedata.GetOption() + "】:添加了重复的电子券");
                    }

                    //库存校验交由后台api和页面js，此处不作校验

                }

                #endregion

                #region 属性值中不能有逗号
                if (!string.IsNullOrWhiteSpace(guigedata.option1))
                {
                    guigedata.option1 = guigedata.option1.Replace(",", "");
                }
                if (!string.IsNullOrWhiteSpace(guigedata.option2))
                {
                    guigedata.option2 = guigedata.option2.Replace(",", "");
                }
                if (!string.IsNullOrWhiteSpace(guigedata.option3))
                {
                    guigedata.option3 = guigedata.option3.Replace(",", "");
                }
                #endregion

            }
            #endregion

            //商品 Number类型的最大值验证
            MaxNumberCheck(guigedatas);

            #region 商品图片处理
            var photos = this.Photo1.Where(r => !string.IsNullOrWhiteSpace(r)).ToList();
            if (photos.Count == 0)
            {
                throw new Exception("图片与介绍【商品图片】至少有一张图片");
            }
            if (string.IsNullOrWhiteSpace(this.Content))
            {
                throw new Exception("请填写图片与介绍【商品简介】");
            }
            else
            {
                if (this.Content.Contains("<img src=\"data:image/png;base64"))
                {
                    throw new Exception("图片与介绍【商品简介】不能包含粘贴的图片");
                }
            }
            #endregion

            #region 配送方式验证
            if (this.ProductPrepaidType == ProductPrepaidType.Common && this.DeliverType.Count == 0)
            {
                throw new Exception("请填写物流服务【运送方式】");
            }

            if (this.DeliverType.Contains(ShoppingMall.Enum.DeliverType.Logistics) && this.DeliverTemplateID <= 0)
            {
                throw new Exception("请选择对应的物流模板");
            }
            #endregion

            #region 京东物流 支持用户预约配送时间开关验证
            if (this.IsSBDTime)
            {
                var data = new Dictionary<string, string> { { "ID", this.DeliverTemplateID.ToString() }, { "MallID", MallID.ToString() } };
                var result2 = CMSAPIClient._client.Get<Result<DeliverTemplate>>(CMSAPIUrlConfig.DeliverTemplate_Get, data);
                if (result2.Code != CodeEnum.Success || result2.Data == null)
                {
                    throw new Exception("支持用户预约配送时间 校验异常，请刷新后重试或联系系统管理员");
                }
                if (result2.Data.TransportFormTypeList == null || !result2.Data.TransportFormTypeList.Contains(TransportFormType.JDSend))
                {
                    throw new Exception("抱歉，当前运费模板不支持开启用户预约配送时间");
                }
            }
            #endregion

            #region 上下线时间设置
            if (this.PutawayEndTime.HasValue && this.PutawayStartTime.HasValue)
            {
                if (this.PutawayEndTime.Value <= this.PutawayStartTime.Value)
                {
                    throw new Exception("上下线设置【自动下线时间】必须大于自动上线时间");
                }
            }
            #endregion

            #region 拼接实体
            var entity = new ProductAddUpdateModel()
            {
                ProductCategoryMapList = CustomerCategoryID,
                Product = new Entity.Product()
                {
                    ID = this.ID,
                    Code = this.Code,
                    Name = this.Name,
                    //MarketPrice = this.MarketPrice,//使用默认sku的市场价
                    //Price = this.Price,
                    //Bonus = this.Bonus,
                    Unit = this.Unit.Trim(),
                    SellingPoints = string.IsNullOrWhiteSpace(this.SellingPoints) ? string.Empty : this.SellingPoints.Trim(),
                    HasQtyLimit = this.HasQtyLimit,
                    StoreCount = this.StoreCount,
                    Rank = this.Rank,
                    Remark1 = this.Remark1,
                    Remark2 = this.Remark2,
                    PutawayEndTime = this.PutawayEndTime,
                    PutawayStartTime = this.PutawayStartTime,
                    ShopID = this.ShopID,
                    MallID = this.MallID,
                    GroupID = this.GroupID,
                    ProductPrepaidType = this.ProductPrepaidType,
                    BrandID = 0,
                    ProductTypeID = 0,
                    UpdateTime = this.UpdateTime,
                    ExpensesType = GetExpensesType(),
                    HasCustomClear = this.HasCustomClear,
                    IsOpenCLDiscount = this.IsOpenCLDiscount,
                    WarehouseCode = this.WarehouseCode,
                    IsSBDTime = this.IsSBDTime,
                    ChannelID = this.ChannelID,
                    ProductSource = this.ProductSource,
                    ProductSource3TP = this.ProductSource3TP,
                    QtyLimitType = this.QtyLimitType,
                    PeriodLimitType = this.PeriodLimitType,
                    OverEndTimeHide = this.OverEndTimeHide,
                    BeforeStartTimeHide = this.BeforeStartTimeHide,
                    ParkingFee = this.ParkingFee,
                    ProductPlatform = this.ProductPlatform,
                    PlatformLimitType = this.PlatformLimitType,
                },
                Content = this.Content,
                Photos = this.Photo1,
                GuiGes = this.GetGuiGes(),
                GuiGeDatas = this.GetGuiGeDatas(),
                Video = this.Video,
                CategoryIdList = this.CategoryIdList,
            };
            if (entity.Product.ProductPrepaidType != ProductPrepaidType.TakeOut)
            {
                entity.Product.DeliverType = this.ProductPrepaidType == ProductPrepaidType.Coupon || this.ProductPrepaidType == ProductPrepaidType.Virtual ? Enum.DeliverType.Coupon : GetDeliverType();
            }
            else
            {
                entity.Product.DeliverType = 0;
            }


            #region 将默认sku价格赋值到商品的实卖价
            if (entity.GuiGeDatas != null && entity.GuiGeDatas.Count > 0)
            {
                var defaultGuige = entity.GuiGeDatas.FirstOrDefault(x => x.isDefault);
                if (defaultGuige == null)
                {
                    defaultGuige = entity.GuiGeDatas[0];
                    defaultGuige.isDefault = true;
                }
                entity.Product.MarketPrice = defaultGuige.marketPrice ?? 0;
                entity.Product.Price = defaultGuige.price ?? 0;
                entity.Product.Bonus = defaultGuige.point ?? 0;
            }
            #endregion

            #region 限购处理
            if (entity.Product.HasQtyLimit)
            {
                if (this.QtyLimit <= 0)
                {
                    entity.Product.QtyLimit = 20;
                }
                else
                {
                    entity.Product.QtyLimit = this.QtyLimit;
                }
            }
            #endregion

            if (this.DeliverType.Contains(ShoppingMall.Enum.DeliverType.Logistics))
            {
                entity.Product.DeliverTemplateID = this.DeliverTemplateID;
            }
            else
            {
                entity.Product.DeliverTemplateID = 0;
            }
            entity.Photos.RemoveAll(r => r == "" || r == null);
            foreach (var guige in this.GetGuiGes())
            {
                foreach (var guigeItem in guige.option)
                {
                    if (!string.IsNullOrWhiteSpace(guigeItem.img))
                    {
                        entity.PhotoGuiges.Add(guigeItem.img);
                    }
                }
            }
            #endregion

            //商品规格 图片验证
            if (entity.PhotoGuiges.Count > 0 && entity.PhotoGuiges.Count != GetGuiGes()[0].option.Count)
            {
                var name = GetGuiGes()[0].select;
                throw new Exception("【" + name + "】规格图片没有全部上传");
            }

            #region 商品自提配置
            if (this.ProductPrepaidType == ProductPrepaidType.Coupon && this.StorePickUpConfigID == 0)
            {
                throw new Exception("请选择券兑换地点");
            }
            //如果选择了自提方式 必须要配置自提点
            if (this.DeliverType.Contains(ShoppingMall.Enum.DeliverType.StorePickup) && this.ProductPrepaidType != ProductPrepaidType.TakeOut)
            {
                if (this.StorePickUpConfigID == 0 && this.TimeType != PickUpTimeType.PreBookDay && this.TimeType != PickUpTimeType.PreBookHour)
                {
                    throw new Exception("请选择自提地点");
                }
                //if (this.TimeType == PickUpTimeType.FixedInterval && (!this.BeginTime.HasValue || !this.EndTime.HasValue))
                //{
                //    throw new Exception("请选择提货时间");
                //}
                //if ((this.TimeType == PickUpTimeType.Hour || this.TimeType == PickUpTimeType.Day) && this.Time == 0)
                //{
                //    throw new Exception("请输入自提有效期");
                //}

                //if (this.TimeType == PickUpTimeType.Hour && this.Time > 24)
                //{
                //    throw new Exception("自提有效期,只能输入1-24小时");
                //}
                //if (this.TimeType == PickUpTimeType.Day && this.Time > 180)
                //{
                //    throw new Exception("自提有效期,只能输入1-180天");
                //}
                //if (this.TimeType == PickUpTimeType.FixedInterval && this.BeginTime.Value > this.EndTime.Value)
                //{
                //    throw new Exception("提货开始时间不能大于结束时间");
                //}
                //if (this.TimeType == PickUpTimeType.FixedInterval && (this.EndTime.Value - this.BeginTime.Value).TotalHours <= 1)
                //{
                //    throw new Exception("提货开始时间和结束时间之间需大于1小时");
                //}
                //if (this.TimeType == PickUpTimeType.FixedInterval && this.EndTime <= DateTime.Now)
                //{
                //    throw new Exception("提货结束时间不能小于当前时间");
                //}
                if ((this.TimeType == PickUpTimeType.PreBookDay || this.TimeType == PickUpTimeType.PreBookHour) && (this.PickUpConfigIDList == null || this.PickUpConfigIDList.Count == 0))
                {
                    throw new Exception("请选择自提点");
                }
            }

            entity.PickUpConfig = new ProductPickUpConfig();
            entity.PickUpConfig.MallID = this.MallID;
            entity.PickUpConfig.OverDueType = this.OverDueType;
            entity.PickUpConfig.Time = this.Time;
            entity.PickUpConfig.TimeType = this.TimeType;
            entity.PickUpConfig.StorePickUpConfigID = this.StorePickUpConfigID;
            entity.PickUpConfig.ShopID = this.ShopID;
            entity.PickUpConfig.BeginTime = this.BeginTime;
            entity.PickUpConfig.EndTime = this.EndTime;
            entity.PickUpConfig.PickUpConfigIDList = this.PickUpConfigIDList;

            if (this.ProductPrepaidType == ProductPrepaidType.Coupon)
            {
                entity.PickUpConfig.OverDueType = PickUpOverDueType.None;
                entity.PickUpConfig.TimeType = PickUpTimeType.None;
            }
            #endregion



            //分享配置
            entity.SharePhoto = this.SharePhoto;
            entity.ShareTitle = this.ShareTitle;

            entity.Expand.OpenedPreSaleCount = this.OpenedPreSaleCount;
            entity.Expand.PreSaleCount = this.PreSaleCount;
            entity.Expand.StartNum = this.StartNum;
            entity.Expand.IsFullScreen = this.IsFullScreen;
            entity.Expand.ThirdSkuList = this.ThirdSkuList;
            entity.Expand.OpenServiceLabel = this.OpenServiceLabel;
            entity.Expand.ServiceLabelIdList = this.ServiceLabelIds ?? new List<long>();
            entity.Expand.CloseShare = this.CloseShare;
            entity.Expand.OnlyLiveBroadcast = this.OnlyLiveBroadcast;
            entity.Expand.TiktokProductType = this.TiktokProductType;
            entity.Expand.TiktokSettleType = this.TiktokSettleType;
            entity.Expand.RechargeAccountTypeList = this.RechargeAccountTypeList;
            entity.Expand.TiktokShopIdList = this.TiktokShopIdList;
            entity.Expand.TiktokCodeTimeType = this.TiktokCodeTimeType;
            entity.Expand.TiktokCodeValidDay = this.TiktokCodeValidDay;
            entity.Expand.TiktokCodeSTime = this.TiktokCodeSTime;
            entity.Expand.TiktokCodeETime = this.TiktokCodeETime;
            if (entity.Expand.OpenServiceLabel && entity.Expand.ServiceLabelIdList.Count == 0)
            {
                throw new Exception("请选择商品服务标签");
            }
            #region 预设销量校验

            if (entity.Expand != null && entity.Expand.OpenedPreSaleCount && entity.Expand.PreSaleCount < 1)
            {
                throw new Exception("商品预设销量必须大于0");
            }
            #endregion
            entity.DeliveryChannelType = this.DeliveryChannelType;
            return entity;
        }

        /// <summary>
        /// 商品 Number类型的最大值验证
        /// </summary>
        /// <param name="guigedatas">商品规格集合</param>
        private void MaxNumberCheck(List<GuiGeData> guigedatas)
        {
            int max = 9999999;
            if (this.Price > max)
            {
                throw new Exception(string.Format("商品单价不能大于{0}", max));
            }
            if (this.MarketPrice > max)
            {
                throw new Exception(string.Format("商品市场价不能大于{0}", max));
            }

            foreach (var guigeData in guigedatas)
            {
                if (guigeData.marketPrice.HasValue && guigeData.marketPrice.Value > max)
                {
                    throw new Exception(string.Format("【{0}】这种规格的划线价不能大于{1}", guigeData.GetOption(), max));
                }
                //if (guigeData.costPrice > max)
                //{
                //    throw new Exception(string.Format("【{0}】这种规格的成本价不能大于{1}", guigeData.GetOption(), max));
                //}
                if (guigeData.sumPrice.HasValue && guigeData.sumPrice > max)
                {
                    throw new Exception(string.Format("【{0}】这种规格的销售价不能大于{1}", guigeData.GetOption(), max));
                }
                if (guigeData.price.HasValue && guigeData.price > max)
                {
                    throw new Exception(string.Format("【{0}】这种规格的需支付价格不能大于{1}", guigeData.GetOption(), max));
                }
                if (guigeData.point.HasValue && guigeData.point > max)
                {
                    throw new Exception(string.Format("【{0}】这种规格的抵扣积分不能大于{1}", guigeData.GetOption(), max));
                }
                if (guigeData.stock.HasValue && guigeData.stock > max)
                {
                    throw new Exception(string.Format("【{0}】这种规格的库存不能大于{1}", guigeData.GetOption(), max));
                }
            }

            if (this.HasQtyLimit && this.QtyLimit > max)
            {
                throw new Exception(string.Format("商品限购数量不能大于{0}", max));
            }

            if (this.Rank > max)
            {
                throw new Exception(string.Format("商品排序值不能大于{0}", max));
            }
        }
    }
}