package com.jd.mallcoo.custom.pojo.mongo.custom.taikoo;

import com.jd.mallcoo.custom.common.enums.tgl.ExchangePayType;
import com.jd.mallcoo.custom.common.enums.tgl.TglExchangeStatusEnum;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/1/6 16:08
 * @Desc TODO
 */
public abstract class PointExchangeCouponAbstractOrder  extends BaseIDEntity {
    /**
     * 订单编号
     */
    private String orderNo;

    /**
     * 业务单号
     */
    private String businessId;

    /**
     * 积分兑券规则ID
     */
    private Long settingId;

    /**
     * 积分兑券规则编号
     */
    private String settingNo;

    /**
     * 积分兑券规则名称
     */
    private String settingName;

    /**
     * 一级分类id
     */
    private Long categoryId;

    /**
     * 一级分类名称
     */
    private String categoryName;

    /**
     * 二级分类id
     */
    private Long subCategoryId;

    /**
     * 二级分类名称
     */
    private String subCategoryName;

    /**
     * 集团用户ID
     */
    private long userId;

    /**
     * 项目用户ID
     */
    private long projectUserId;

    /**
     * 项目会员卡号
     */
    private String projectCardNo;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 所属Code
     */
    private long relatedMallId;

    /**
     * 所属Code
     */
    private String relatedCode;

    /**
     * 关联名称
     */
    private String relatedName;

    /**
     * 兑换数量
     */
    private int exchangeCount;

    /**
     * 兑换(退单)时间
     */
    private LocalDateTime exchangeTime;

    /**
     * 支付方式
     */
    private ExchangePayType payType= ExchangePayType.POINT_EXCHANGE;

    /**
     * 支付(退单)积分
     */
    private int bonus;

    /**
     * 兑换状态
     */
    private TglExchangeStatusEnum exchangeStatus = TglExchangeStatusEnum.FAILED;

    /**
     * 兑换券
     */
    private List<PointExchangeCouponOrder.SendCouponInfo> coupons;

    /**
     * 说明
     */
    private String remark;


    /**
     * 卡级别
     */
    private TglCardLevelEntity cardType;

    /**
     * 收货地址
     */
    private String postageAddress;

    /**
     * 使用券类型 0：猫酷券 1:第三方券
     */
    private int useCouponType = 0;

    /**
     * 分组编码
     */
    private String groupCode;

    public static  class SendCouponInfo{
        /**
         * 券编号
         */
        private String ruleNo;

        /**
         * 券名称
         */
        private String couponName;

        /**
         *  券ID
         */
        private long ruleID;

        /**
         * 单次发放券数量
         */
        private Integer sendCount;

        /**
         * 券码
         */
        private List<String> vCodes;

        public String getRuleNo() {
            return ruleNo;
        }

        public void setRuleNo(String ruleNo) {
            this.ruleNo = ruleNo;
        }

        public String getCouponName() {
            return couponName;
        }

        public void setCouponName(String couponName) {
            this.couponName = couponName;
        }

        public long getRuleID() {
            return ruleID;
        }

        public void setRuleID(long ruleID) {
            this.ruleID = ruleID;
        }

        public Integer getSendCount() {
            return sendCount;
        }

        public void setSendCount(Integer sendCount) {
            this.sendCount = sendCount;
        }

        public List<String> getvCodes() {
            return vCodes;
        }

        public void setvCodes(List<String> vCodes) {
            this.vCodes = vCodes;
        }
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public Long getSettingId() {
        return settingId;
    }

    public void setSettingId(Long settingId) {
        this.settingId = settingId;
    }

    public String getSettingName() {
        return settingName;
    }

    public void setSettingName(String settingName) {
        this.settingName = settingName;
    }


    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public Long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(Long categoryId) {
        this.categoryId = categoryId;
    }

    public Long getSubCategoryId() {
        return subCategoryId;
    }

    public void setSubCategoryId(Long subCategoryId) {
        this.subCategoryId = subCategoryId;
    }

    public String getSubCategoryName() {
        return subCategoryName;
    }

    public void setSubCategoryName(String subCategoryName) {
        this.subCategoryName = subCategoryName;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }


    public String getRelatedCode() {
        return relatedCode;
    }

    public void setRelatedCode(String relatedCode) {
        this.relatedCode = relatedCode;
    }

    public String getRelatedName() {
        return relatedName;
    }

    public void setRelatedName(String relatedName) {
        this.relatedName = relatedName;
    }

    public int getExchangeCount() {
        return exchangeCount;
    }

    public void setExchangeCount(int exchangeCount) {
        this.exchangeCount = exchangeCount;
    }

    public LocalDateTime getExchangeTime() {
        return exchangeTime;
    }

    public void setExchangeTime(LocalDateTime exchangeTime) {
        this.exchangeTime = exchangeTime;
    }

    public ExchangePayType getPayType() {
        return payType;
    }

    public void setPayType(ExchangePayType payType) {
        this.payType = payType;
    }

    public int getBonus() {
        return bonus;
    }

    public void setBonus(int bonus) {
        this.bonus = bonus;
    }

    public TglExchangeStatusEnum getExchangeStatus() {
        return exchangeStatus;
    }

    public void setExchangeStatus(TglExchangeStatusEnum exchangeStatus) {
        this.exchangeStatus = exchangeStatus;
    }

    public List<PointExchangeCouponOrder.SendCouponInfo> getCoupons() {
        return coupons;
    }

    public void setCoupons(List<PointExchangeCouponOrder.SendCouponInfo> coupons) {
        this.coupons = coupons;
    }

    public String getSettingNo() {
        return settingNo;
    }

    public void setSettingNo(String settingNo) {
        this.settingNo = settingNo;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public String getBusinessId() {
        return businessId;
    }

    public void setBusinessId(String businessId) {
        this.businessId = businessId;
    }

    public TglCardLevelEntity getCardType() {
        return cardType;
    }

    public void setCardType(TglCardLevelEntity cardType) {
        this.cardType = cardType;
    }

    public String getPostageAddress() {
        return postageAddress;
    }

    public void setPostageAddress(String postageAddress) {
        this.postageAddress = postageAddress;
    }

    public int getUseCouponType() {
        return useCouponType;
    }

    public void setUseCouponType(int useCouponType) {
        this.useCouponType = useCouponType;
    }

    public String getGroupCode() {
        return groupCode;
    }

    public void setGroupCode(String groupCode) {
        this.groupCode = groupCode;
    }

    public long getProjectUserId() {
        return projectUserId;
    }

    public void setProjectUserId(long projectUserId) {
        this.projectUserId = projectUserId;
    }

    public String getProjectCardNo() {
        return projectCardNo;
    }

    public void setProjectCardNo(String projectCardNo) {
        this.projectCardNo = projectCardNo;
    }

    public long getRelatedMallId() {
        return relatedMallId;
    }

    public void setRelatedMallId(long relatedMallId) {
        this.relatedMallId = relatedMallId;
    }
}
