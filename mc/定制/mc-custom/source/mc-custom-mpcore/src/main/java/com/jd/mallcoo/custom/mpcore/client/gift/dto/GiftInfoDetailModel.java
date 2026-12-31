package com.jd.mallcoo.custom.mpcore.client.gift.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.List;

public class GiftInfoDetailModel {

    /**
     * 礼品说明
     */
    @JsonProperty("ct")
    public String Content;

    /**
     * 兑换须知
     */
    @JsonProperty("desc")
    public String Desc;

    /**
     * 单次最大兑换个数
     */
    @JsonProperty("sec")
    public int SingleExchangeCount;

    /**
     * 参与商场会员卡类型
     */
    @JsonProperty("mtl")
    public List<MallCardTypeModel> MallCardTypeList;

    /**
     * 付费会员卡级别列表
     */
    @JsonProperty("vmtl")
    public List<MallCardTypeModel> VipMallCardTypeList;

    /**
     * 电子券领取开始时间
     */
    @JsonProperty("etes")
    public LocalDateTime ETicketExchangeStartTime;

    /**
     * 电子券领取结束时间
     */
    @JsonProperty("etee")
    public LocalDateTime ETicketExchangeEndTime;

    /**
     * 兑换状态
     * -1:已过期
     * 1:正常
     * 2：已兑换
     * 3：已领取
     */

    @JsonProperty("es")
    public Integer ExchangeStatus;

    /**
     * 使用货币
     */
    @JsonProperty("cn")
    public String CoinName;
    /**
     * 券状态
     *1：可兑换
     * 2：暂未开始
     * 3：已售罄
     * 4：次数不足
     * 5：未通知
     * 6：已结束
     */
    @JsonProperty("gds")
    public Integer GiftDetailStatus;

    /**
     * 高级限购类别(每日，每周，每天)
     */
    @JsonProperty("artn")
    public String AdvancedRestrictionTypeName;

    /**
     * 是否到货提醒
     */
    @JsonProperty("ian")
    public Boolean IsArrivalNotice;

    //region 2018-04-20 新增
    /**
     * 口碑券
     */
    public List<KouBeiVoucher> KouBeiVouchers;
    //endregion

    //region 2018年7月12日 新增
    /**
     * 是否显示领取地点
     */
    @JsonProperty("istp")
    public Boolean IsShowTakePlace;

    /**
     * 领取地点
     */
    @JsonProperty("tp")
    public String TakePlace;
    /**
     * 图片
     */
    @JsonProperty("tn")
    public String tn;
    /**
     * 图片
     */
    @JsonProperty("p")
    public String p;

    @JsonProperty("iht")
    public Boolean iht;
    /**
     * 权重
     */
    public  Long OrderRank;
    /**
     * 礼品分类id
     */
    public  Long GiftCategoryID;
    /**
     * 用户提交订单时确认地址
     */
    public Boolean IsNeedConfirmTakePlace;
    //endregion

    //region 礼品快递方式
    /**
     * 礼品快递方式
     */
    public int ExpressType;
    //endregion

    //region 2018-11-06 新增
    /**
     * crm礼品补发券 1：不发  0：默认(发券)
     */
    public int CRMGiftNoCoupon;

    /**
     * 分享内容
     */
    public ShareContentModel ShareContent;
    //endregion

    //region 付费会员 2018年12月10日
    /**
     * 是否需要付费会员
     */
    public Boolean IsNeedVIPCard;

    /**
     * 用户付费会员名称
     */
    public String VipCardName;

    /**
     * 展示付费会员价
     */
    public Boolean ShowVipTips;

    /**
     * 用户是否是付费会员
     */
    public Boolean UserIsVipCard;
    //endregion

    //region 2019年3月20 新增券相关参数 update 2019年9月27日
    /**
     * 券内容描述
     */
    @JsonProperty("cpd")
    public String CouponDesc;
    /**
     * 券使用时段
     */
    @JsonProperty("cppt")
    public String CouponPartTime;
    /// <summary>
    ///
    /// </summary>
    @JsonProperty("cpud")
    public String CouponUseDesc;
    /**
     * 卡券投放ID
     */
    public String CardVoucherRealID;


    /**
     * 投放的券
     */
    public List<GiftCouponModel> CouponList;
    //endregion

    //region 2018年5月30日 新增
    /**
     * 图片列表
     */
    public List<String> Photos;
    /**
     * 头图是否轮播
     */
    public Boolean IsWheelPlanting;
    /**
     * 轮播频率
     */
    public int WheelPlantingRate;
    //endregion
    /**
     * 单次发放券数量
     */
    public int SingleCouponCount;

    //region 新用户是否可以购买
    /**
     * 新用户是否可以购买
     */
    public Boolean NewPeopleCanBuy;
    //endregion

    //region 2020-10-13 详情接口返回备注

    /**
     * 备注
     */
    public String Remark;

    //endregion

    /**
     * 服务器当前时间
     * @return
     */
    public LocalDateTime CurrentTime() {
        return LocalDateTime.now();
    }

    public static class MallCardTypeModel
    {
        /**
         * 卡样类别
         */
        public Long ID;

        /**
         * 卡样类别
         */
        public String Name;

        /**
         * 是否付费会员
         */
        public Boolean IsVipCard ;
    }
    public static class KouBeiVoucher
    {
        /**
         * 猫酷营销活动主键ID
         */
        public Long ActivityID ;
        /**
         * 券副标题
         */
        public String SubTitle ;
        /**
         * 券名称（标题）
         */
        public String Title ;
        /**
         * 券有效期描述
         */
        public String ValidateTimeDesc;

        /**
         * 猫酷券ID
         */
        public Long VoucherID ;

        /**
         * 券类型 1:兑换券 2：代金券 3：减至券  4：折扣券 5：红包
         */
        public Integer VoucherType;
    }

    public static class ShareContentModel
    {
        /**
         * 转发图片
         */
        public String Photo ;

        /**
         * 转发标题
         */
        public String Title ;

        /**
         * 转发内容
         */
        public String Content ;
    }
    
    public static class GiftCouponModel extends GiftCouponShortModel
    {
        /**
         * 投放券类型
         */
        @JsonProperty("cpt")
        public String CouponType ;

        /**
         * 投放券名称
         */
        @JsonProperty("cpn")
        public String CouponName ;

        /**
         * 券有效期
         */
        @JsonProperty("cxd")
        public String CouponExpDate ;

        /**
         * 券内容描述
         */
        @JsonProperty("cpd")
        public String CouponDesc ;
        /**
         * 券使用时段
         */
        @JsonProperty("cppt")
        public String CouponPartTime ;
        /// <summary>
        ///
        /// </summary>
        @JsonProperty("cpud")
        public String CouponUseDesc ;
    }

    public static class GiftCouponShortModel
    {
        /**
         * 卡券投放ID
         */
        public String CardVoucherRealID ;

        /**
         * 数量
         */
        public Integer Count ;
    }

}
