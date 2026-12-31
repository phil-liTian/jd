using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.Ajax.Utilities;

namespace ShoppingMall.CMS.WebSite.Models
{
    public class PCLProductDataModel
    {
        public long ID { get; set; }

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
                return JsonConvert.DeserializeObject<List<GuiGe>>(this.GuiGes);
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
                var list = JsonConvert.DeserializeObject<List<GuiGeData>>(this.GuiGeDatas);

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

        public long ChannelId { get; set; }

        public ProductSource ProductSource { get; set; }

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
        /// 是否需要填写清关信息
        /// </summary>
        public bool HasCustomClear { get; set; }

        public long StoreCount { get; set; }

        public List<string> Photo1 { get; set; }

        public DateTime? PutawayStartTime { get; set; }

        public DateTime? PutawayEndTime { get; set; }

        public string Content { get; set; }

        public ProductPrepaidType ProductPrepaidType { get; set; }

        public DateTime UpdateTime { get; set; }

        public PCLProductDataModel()
        {
            this.Photo1 = new List<string>();
            this.ExpensesTypeID = new List<ExpensesType>();
        }

        public ProductAddUpdateModel ToEntity()
        {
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

            #region 获取配置的商品金额与积分的转换比例
            var mallConfigGetUrl = string.Format(CMSAPIUrlConfig.MallConfig_Get, 0);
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
                if (guigedata.stock.HasValue == false)
                {
                    throw new Exception("【" + guigedata.GetOption() + "】这种规格的库存是必填项");
                }
                if (guigedata.stock < 0)
                {
                    throw new Exception("【" + guigedata.GetOption() + "】这种规格的库存必须大于等于0");
                }
                //if (!guigedata.marketPrice.HasValue)
                //{
                //    throw new Exception("【" + guigedata.GetOption() + "】这种规格的划线价是必填项");
                //}
                if (!guigedata.sumPrice.HasValue)
                {
                    throw new Exception("【" + guigedata.GetOption() + "】这种规格的总价是必填项");
                }
                //if (guigedata.marketPrice <= 0)
                //{
                //    throw new Exception("【" + guigedata.GetOption() + "】这种规格的划线价必须大于0");
                //}
                if (guigedata.sumPrice <= 0)
                {
                    throw new Exception("【" + guigedata.GetOption() + "】这种规格的总价必须大于0");
                }
                if ((!guigedata.price.HasValue || guigedata.price <= 0) && (!guigedata.point.HasValue || guigedata.point <= 0))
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
                //需支付的金额 必须要小于 总价
                if (guigedata.price > guigedata.sumPrice)
                {
                    throw new Exception("【" + guigedata.GetOption() + "】这种规格的需支付金额不能大于总价");
                }
                //计算公式：（总价 - 需支付） / 每xx元 * 换算的xx积分，结果向上取整
                var point = (guigedata.sumPrice - guigedata.price) / mallConfigResult.Data.ProductMoney * mallConfigResult.Data.ProductBonus;
                point = Math.Ceiling(point.Value);
                if (guigedata.point != point)
                {
                    throw new Exception("【" + guigedata.GetOption() + "】这种规格的积分没有按照比例计算");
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

            //上下线时间设置
            if (this.PutawayEndTime.HasValue && this.PutawayStartTime.HasValue)
            {
                if (this.PutawayEndTime.Value <= this.PutawayStartTime.Value)
                {
                    throw new Exception("上下线设置【自动下线时间】必须大于自动上线时间");
                }
            }

            #region 拼接实体
            var entity = new ProductAddUpdateModel()
            {
                Product = new Entity.Product()
                {
                    ID = this.ID,
                    Code = this.Code,
                    Name = this.Name,
                    ChannelID = this.ChannelId,
                    ProductSource = this.ProductSource,
                    //MarketPrice = this.MarketPrice,//使用默认sku的市场价
                    Price = this.Price,
                    Unit = this.Unit.Trim(),
                    SellingPoints = this.SellingPoints.Trim(),
                    HasQtyLimit = this.HasQtyLimit,
                    StoreCount = this.StoreCount,
                    PutawayEndTime = this.PutawayEndTime,
                    PutawayStartTime = this.PutawayStartTime,
                    ProductPrepaidType = this.ProductPrepaidType,
                    BrandID = 0,
                    ProductTypeID = 0,
                    UpdateTime = this.UpdateTime,
                    Bonus = this.Bonus,
                    ExpensesType = GetExpensesType(),
                    HasCustomClear = this.HasCustomClear,
                },
                Content = this.Content,
                Photos = this.Photo1,
                GuiGes = this.GetGuiGes(),
                GuiGeDatas = this.GetGuiGeDatas()
            };

            #region 将默认sku价格赋值到商品的实卖价
            if (guigedatas != null && guigedatas.Count > 0)
            {
                var defaultGuige = guigedatas.FirstOrDefault(x => x.isDefault);
                if (defaultGuige == null)
                {
                    defaultGuige = guigedatas[0];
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
                if (guigeData.sumPrice > max)
                {
                    throw new Exception(string.Format("【{0}】这种规格的总价不能大于{1}", guigeData.GetOption(), max));
                }
                if (guigeData.price > max)
                {
                    throw new Exception(string.Format("【{0}】这种规格的需支付价格不能大于{1}", guigeData.GetOption(), max));
                }
                if (guigeData.point > max)
                {
                    throw new Exception(string.Format("【{0}】这种规格的抵扣积分不能大于{1}", guigeData.GetOption(), max));
                }
                if (guigeData.stock > max)
                {
                    throw new Exception(string.Format("【{0}】这种规格的库存不能大于{1}", guigeData.GetOption(), max));
                }
            }

            if (this.HasQtyLimit && this.QtyLimit > max)
            {
                throw new Exception(string.Format("商品限购数量不能大于{0}", max));
            }

        }
    }
}