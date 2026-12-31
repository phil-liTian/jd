package com.jd.mallcoo.custom.core.client.gift.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;
import java.util.List;

public class GiftInfoListResponse extends ResponseModel<List<GiftInfoListResponse.GiftInfoModel>> {
    @JsonProperty("c")
    public Long Count;

    public static class GiftInfoModel {

        /// <summary>
        /// 自增ID
        /// </summary>
        @JsonProperty("id")
        public Long ID;

        /// <summary>
        /// 礼品名称
        /// </summary>
        @JsonProperty("n")
        public String Name;


        /// <summary>
        /// 礼品图片
        /// </summary>
        @JsonProperty("p")
        public String Photo;

        /// <summary>
        /// 所需积分
        /// </summary>
        @JsonProperty("b")
        public double Bonus;

        /// <summary>
        /// 当前 库存数量
        /// </summary>
        @JsonProperty("sc")
        public int StockCount;

        /// <summary>
        /// 已兑换数
        /// </summary>
        @JsonProperty("ec")
        public int ExchangedCount;

        /// <summary>
        /// 已领取数
        /// </summary>
        @JsonProperty("rc")
        public int ReceivedCount;

        /// <summary>
        /// 限购数量
        /// </summary>
        @JsonProperty("mcc")
        public int MaxChangeCount;

        /// <summary>
        /// 是否有缩略图
        /// </summary>
        @JsonProperty("iht")
        public Boolean IsHaveThumbnail;

        /// <summary>
        /// 缩略图
        /// </summary>
        @JsonProperty("tn")
        public String Thumbnail;


        //region 开放平台新增

        /// <summary>
        /// 排序权重
        /// </summary>
        public int OrderRank;

        /// <summary>
        /// 所属分类
        /// </summary>
        public Long GiftCategoryID;

        /**
         * 货币分类
         * 1:积分
         */
        public Integer CurrencyType;

        /// <summary>
        /// 货币值
        /// </summary>
        public double currencyValue;

        /// <summary>
        /// 上线时间
        /// </summary>
        public LocalDateTime OnlineTime;

        /// <summary>
        /// 下线时间
        /// </summary>
        public LocalDateTime OfflineTime;

        /// <summary>
        /// 是否仅限会员购买
        /// </summary>
        public Boolean IsNeedCard;

        /// <summary>
        /// 客服台价格
        /// </summary>
        public double MPPrice;

        /// <summary>
        /// 兑换并核销
        /// </summary>
        public Boolean IsMPGiftUseNow;

        /// <summary>
        /// 是否启用高级限购设置
        /// </summary>
        public Boolean IsAdvancedRestriction;

        /// <summary>
        ///
        /// </summary>
        /**
         * 高级限购设置
         * 1:每日循环
         * 2:每周循环
         * 3:每月循环
         */
        public Integer AdvancedRestriction;

        /// <summary>
        ///参与商场会员卡类型
        /// </summary>
        public List<MallCardTypeModel> MallCardTypeList;
        //endregion

        /// <summary>
        /// 市场价
        /// </summary>
        public Double MarketPrice;

        /// <summary>
        /// 支付方式
        /// </summary>
        public Integer PayType;

        /// <summary>
        /// 支付金额
        /// </summary>
        public Double PayMoney;

        /// <summary>
        ///  券类型 1:口碑券
        /// </summary>
        public Integer CouponType;

        /// <summary>
        /// 是否显示已售出库存
        /// </summary>
        public Boolean IsNotShowSellStock;

        /// <summary>
        /// 兑换开始时间
        /// </summary>
        public LocalDateTime ExchangeStartTime;

        /// <summary>
        /// 兑换结束时间
        /// </summary>
        public LocalDateTime ExchangeEndTime;

        //region 2019年9月24日 新增会员优惠价
        /// <summary>
        /// 是否开启会员优惠价
        /// </summary>
        public Boolean IsOpenDiscount;


        /// <summary>
        /// 支付金额
        /// </summary>
        public Double DiscountPayMoney;


        //endregion

        //region 2020年12月3日 新增即将开始  禅道：7633
        /// <summary>
        /// 服务器当前时间
        /// </summary>
        public LocalDateTime CurrentTime() {
            return LocalDateTime.now();
        }

        //endregion
        //region 2020年12月3日 新增备注  禅道：7635
        /// <summary>
        /// 备注
        /// </summary>
        public String Remark;
        //endregion


        public static class MallCardTypeModel {
            /// <summary>
            ///卡样类别
            /// </summary>
            public long ID;

            /// <summary>
            ///卡样类别
            /// </summary>
            public String Name;

            /// <summary>
            /// 是否付费会员
            /// </summary>
            public Boolean IsVipCard;
        }
    }
}
