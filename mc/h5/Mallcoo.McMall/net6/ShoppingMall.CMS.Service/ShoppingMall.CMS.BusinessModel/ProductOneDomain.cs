using ShoppingMall.CMS.BusinessModel.Label;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ShoppingMall.CMS.BusinessModel
{
    public class ProductOneDomain
    {
        public Product Product { get; set; }

        public ProductDesc ProductDesc { get; set; }

        public List<ProductProperty> ProductPropertys { get; set; }

        public List<ProductPropertyValue> ProductPropertyValues { get; set; }

        public List<ProductSpec> ProductSpecs { get; set; }

        public List<ProductSpecExpenses> ProductSpecExpensess { get; set; }

        public List<long> CustomerCategoryIDList { get; set; }

        public List<Photo> Photos { get; set; }

        public string Video { get; set; }

        /// <summary>
        /// 分享配置图片
        /// </summary>
        public string SharePhoto { get; set; }

        public ProductPickUpConfigVm PickUpConfig { get; set; }

        public List<SpecCouponModel> SpecCoupons { get; set; }

        /// <summary>
        /// 商铺自提点配置
        /// </summary>
        public List<StorePickUpConfigResponse> StorePickUpConfigList { get; set; }

        public string ToJsonGuiGe()
        {
            var list = new List<dynamic>();
            for (int i = 0; i < this.ProductPropertys.Count; i++)
            {
                var productPropertyValues = this.ProductPropertyValues.Where(r => r.ProductPropertyID == this.ProductPropertys[i].ID).ToList();
                if (i == 0)
                {
                    var list1 = new List<dynamic>();
                    for (int j = 0; j < productPropertyValues.Count; j++)
                    {
                        list1.Add(new
                        {
                            id = productPropertyValues[j].ID,
                            name = productPropertyValues[j].Name,
                            img = productPropertyValues[j].ImgUrl
                        });
                    }
                    list.Add(new
                    {
                        selectID = this.ProductPropertys[i].ID,
                        select = this.ProductPropertys[i].Name,
                        option = list1,
                    });
                }
                else
                {

                    list.Add(new
                    {
                        selectID = this.ProductPropertys[i].ID,
                        select = this.ProductPropertys[i].Name,
                        option = this.ProductPropertyValues.Where(r => r.ProductPropertyID == this.ProductPropertys[i].ID).Select(r => new { id = r.ID, name = r.Name }).ToList(),
                    });
                }
            }
            return Newtonsoft.Json.JsonConvert.SerializeObject(list);
        }


        public string ToJsonGuiGeData()
        {
            var list = new List<dynamic>();
            foreach (var productSpec in ProductSpecs)
            {
                var option1 = "";
                long option1ID = 0;
                var option2 = "";
                long option2ID = 0;
                var option3 = "";
                long option3ID = 0;
                var item = ProductSpecExpensess.FirstOrDefault(r => r.ProductSpecID == productSpec.ID);

                var marketPrice = 0m;
                var sumPrice = 0m;
                var price = 0m;
                var point = 0m;
                decimal? costPrice = null;
                var isDefault = false;
                var isSale = false;
                if (item != null)
                {
                    costPrice = item.CostPrice;
                    marketPrice = item.MarketPrice;
                    sumPrice = item.SumPrice;
                    price = item.Price;
                    point = item.Points;
                    isDefault = productSpec.IsDefault;
                    isSale = productSpec.IsSale;
                }
                var valueNames = productSpec.PropertyValueNames.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries).ToList();
                var valueIds = productSpec.PropertyValueIds.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries).ToList();
                for (int i = 0; i < valueNames.Count; i++)
                {
                    if (i == 0)
                    {
                        option1 = valueNames[i];
                        option1ID = Convert.ToInt64(valueIds[i]);
                    }
                    if (i == 1)
                    {
                        option2 = valueNames[i];
                        option2ID = Convert.ToInt64(valueIds[i]);
                    }
                    if (i == 2)
                    {
                        option3 = valueNames[i];
                        option3ID = Convert.ToInt64(valueIds[i]);
                    }
                }

                #region 券信息
                var listCoupon = new List<dynamic>();
                var ExpireAutoRefund = false;
                var AnyRefund = false;
                if (Product.ProductPrepaidType == Enum.ProductPrepaidType.Coupon)
                {
                    var specCoupon = SpecCoupons.Where(x => x.SpecID == productSpec.ID).ToList();

                    if (specCoupon != null && specCoupon.Count > 0)
                    {
                        ExpireAutoRefund = specCoupon.FirstOrDefault().ExpireAutoRefund;
                        AnyRefund = specCoupon.FirstOrDefault().AnyRefund;
                        foreach (var couponData in specCoupon)
                        {
                            listCoupon.Add(new
                            {
                                CVRID = couponData.CVRID,
                                Type = couponData.Type,
                                TypeName = couponData.TypeName,
                                RuleNo = couponData.RuleNo,
                                Name = couponData.Name,
                                StoreOverCount = couponData.StoreOverCount,
                                Provide = couponData.Provide,
                                IsSupportPassword = couponData.IsSupportPassword,
                                IsThirdVCode = couponData.IsThirdVCode,
                                YXQ = couponData.YXQ,
                            });
                        }

                    }
                }
                #endregion

                list.Add(new
                {
                    code = HttpUtility.HtmlEncode(productSpec.Code),
                    option1 = HttpUtility.HtmlEncode(option1),
                    option1ID = option1ID,
                    option2 = HttpUtility.HtmlEncode(option2),
                    option2ID = option2ID,
                    option3 = HttpUtility.HtmlEncode(option3),
                    option3ID = option3ID,
                    costPrice = costPrice,
                    marketPrice = marketPrice,
                    sumPrice = sumPrice,
                    price = price,
                    stock = productSpec.StoreCount,
                    point = point,
                    isDefault = isDefault,
                    isSale = isSale,
                    expireAutoRefund = ExpireAutoRefund,
                    anyRefund = AnyRefund,
                    guigeCouponDatas = listCoupon

                });

            }
            return Newtonsoft.Json.JsonConvert.SerializeObject(list);
        }

        public ProductExpand Expand { get; set; }

        /// <summary>
        /// 新商品分类（餐饮分类）
        /// </summary>
        public List<long> CategoryIdList { get; set; }

        /// <summary>
        /// 投放渠道
        /// </summary>
        public ProductDeliveryChannels ProductDeliveryChannels { get; set; }

        public ProductOneDomain()
        {
            this.Photos = new List<Photo>();
            this.ProductPropertys = new List<ProductProperty>();
            this.ProductPropertyValues = new List<ProductPropertyValue>();
            this.ProductSpecs = new List<ProductSpec>();
            this.ProductSpecExpensess = new List<ProductSpecExpenses>();
            this.CustomerCategoryIDList = new List<long>();
            this.Expand = new ProductExpand();
            this.CategoryIdList = new List<long>();
            this.StorePickUpConfigList = new List<StorePickUpConfigResponse>();
        }
    }

    public class SpecCouponModel
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 规格ID
        /// </summary>
        public long SpecID { get; set; }

        /// <summary>
        /// 操作库存，仅记录最近一次的操作库存
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 过期自动退
        /// </summary>
        public bool ExpireAutoRefund { get; set; }

        /// <summary>
        /// 随意退
        /// </summary>
        public bool AnyRefund { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PutInID { get; set; }

        /// <summary>
        ///  券类型
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 类型名称
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Mc.Mall.Enum.Status Status { get; set; }

        /// <summary>
        /// 商品电子券类型，用户标识是商家券商品，还是商场券商品
        /// </summary>
        public ProductCouponType ProductCouponType { get; set; }

        #region 部分券的冗余信息

        /// <summary>
        /// 券编号
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 券剩余库存
        /// </summary>
        public int StoreOverCount { get; set; }

        /// <summary>
        ///  发放方
        /// </summary>
        public string Provide { get; set; }

        /// <summary>
        /// 是否支持口令核销
        /// </summary>
        public bool IsSupportPassword { get; set; }

        /// <summary>
        /// 是否未第三方券
        /// </summary>
        public bool IsThirdVCode { get; set; }

        /// <summary>
        /// 券有效期描述
        /// </summary>
        public string YXQ { get; set; }


        #endregion

        public SpecCouponModel()
        {
            Status = Mc.Mall.Enum.Status.Normal;
        }
    }

}
