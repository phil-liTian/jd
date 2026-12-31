package com.jd.mallcoo.custom.contract.response.henglong;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.util.List;

/**
 * 恒隆分页查询优惠券列表 —— C# GetCoupons 原始返回结构（反序列化用）。
 * <p>本类镜像 C# 返回的原始 PascalCase 字段，仅用于 {@code trdRes.getFormatData(GetCouponsDto.class)} 反序列化，
 * 不直接返回给前端。返回前端的目标结构见 {@link GetCouponsResponse}。</p>
 * <p>C# 返回 PascalCase JSON，Java 侧 Jackson 默认小驼峰且大小写敏感，故需 @JsonProperty 映射。</p>
 *
 * @author liupeng
 */
public class GetCouponsDto extends CouponResponse {

    @ApiModelProperty(value = "记录总数")
    @JsonProperty("RecordCount")
    private Long recordCount;

    @ApiModelProperty(value = "优惠券列表")
    @JsonProperty("Coupons")
    private List<CouponItem> coupons;

    public Long getRecordCount() {
        return recordCount;
    }

    public void setRecordCount(Long recordCount) {
        this.recordCount = recordCount;
    }

    public List<CouponItem> getCoupons() {
        return coupons;
    }

    public void setCoupons(List<CouponItem> coupons) {
        this.coupons = coupons;
    }

    /**
     * 优惠券列表元素，镜像 C# GetCoupons 返回的券明细原始字段。
     */
    public static class CouponItem {

        @ApiModelProperty(value = "会员券记录ID")
        @JsonProperty("CouponId")
        private String couponId;

        @ApiModelProperty(value = "券码")
        @JsonProperty("CouponCode")
        private String couponCode;

        @ApiModelProperty(value = "会员卡号")
        @JsonProperty("MemberCode")
        private String memberCode;

        @ApiModelProperty(value = "核销扫码二维码内容（加密券码，可直接生成二维码）")
        @JsonProperty("CouponQrCodeContent")
        private String couponQrCodeContent;

        @ApiModelProperty(value = "优惠券名称（券模板名称）")
        @JsonProperty("CouponModelName")
        private String couponModelName;

        @ApiModelProperty(value = "券模板类型：1-代金券 2-折扣券 3-礼品兑换券 4-停车券 5-第三方礼品券")
        @JsonProperty("CouponModelType")
        private Integer couponModelType;

        @ApiModelProperty(value = "停车券优惠类型：1=减免时长，2=减免金额；不是停车券返回null")
        @JsonProperty("ParkingFeeType")
        private Integer parkingFeeType;

        @ApiModelProperty(value = "停车券优惠值：减免时长或减免金额具体的值，不是停车券返回null")
        @JsonProperty("ParkingFeeValue")
        private BigDecimal parkingFeeValue;

        @ApiModelProperty(value = "优惠内容（优惠面值/折扣描述）")
        @JsonProperty("DiscountValueDesc")
        private String discountValueDesc;

        @ApiModelProperty(value = "优惠说明")
        @JsonProperty("CouponDiscountDetails")
        private String couponDiscountDetails;

        @ApiModelProperty(value = "使用须知")
        @JsonProperty("CouponUsageInstructions")
        private String couponUsageInstructions;

        @ApiModelProperty(value = "有效开始时间，格式：yyyy-MM-dd HH:mm:ss")
        @JsonProperty("EffectBeginTime")
        private String effectBeginTime;

        @ApiModelProperty(value = "有效结束时间，格式：yyyy-MM-dd HH:mm:ss")
        @JsonProperty("EffectEndTime")
        private String effectEndTime;

        @ApiModelProperty(value = "使用金额门槛类型：0-无门槛 1-消费每满X元可用1张 2-消费满X元后可用X张")
        @JsonProperty("UseConditionsType")
        private Integer useConditionsType;

        @ApiModelProperty(value = "使用金额门槛")
        @JsonProperty("UseConditionsAmount")
        private BigDecimal useConditionsAmount;

        @ApiModelProperty(value = "状态：0-已领取未使用 1-已使用 2-已失效 3-已取消 4-无效 5-已退回")
        @JsonProperty("Status")
        private Integer status;

        @ApiModelProperty(value = "券图片Url（优惠券缩略图地址）")
        @JsonProperty("CouponThumbnailUrl")
        private String couponThumbnailUrl;

        @ApiModelProperty(value = "可用时段（文字描述）")
        @JsonProperty("TimeDesc")
        private String timeDesc;

        public String getCouponId() {
            return couponId;
        }

        public void setCouponId(String couponId) {
            this.couponId = couponId;
        }

        public String getCouponCode() {
            return couponCode;
        }

        public void setCouponCode(String couponCode) {
            this.couponCode = couponCode;
        }

        public String getMemberCode() {
            return memberCode;
        }

        public void setMemberCode(String memberCode) {
            this.memberCode = memberCode;
        }

        public String getCouponQrCodeContent() {
            return couponQrCodeContent;
        }

        public void setCouponQrCodeContent(String couponQrCodeContent) {
            this.couponQrCodeContent = couponQrCodeContent;
        }

        public String getCouponModelName() {
            return couponModelName;
        }

        public void setCouponModelName(String couponModelName) {
            this.couponModelName = couponModelName;
        }

        public Integer getCouponModelType() {
            return couponModelType;
        }

        public void setCouponModelType(Integer couponModelType) {
            this.couponModelType = couponModelType;
        }

        public Integer getParkingFeeType() {
            return parkingFeeType;
        }

        public void setParkingFeeType(Integer parkingFeeType) {
            this.parkingFeeType = parkingFeeType;
        }

        public BigDecimal getParkingFeeValue() {
            return parkingFeeValue;
        }

        public void setParkingFeeValue(BigDecimal parkingFeeValue) {
            this.parkingFeeValue = parkingFeeValue;
        }

        public String getDiscountValueDesc() {
            return discountValueDesc;
        }

        public void setDiscountValueDesc(String discountValueDesc) {
            this.discountValueDesc = discountValueDesc;
        }

        public String getCouponDiscountDetails() {
            return couponDiscountDetails;
        }

        public void setCouponDiscountDetails(String couponDiscountDetails) {
            this.couponDiscountDetails = couponDiscountDetails;
        }

        public String getCouponUsageInstructions() {
            return couponUsageInstructions;
        }

        public void setCouponUsageInstructions(String couponUsageInstructions) {
            this.couponUsageInstructions = couponUsageInstructions;
        }

        public String getEffectBeginTime() {
            return effectBeginTime;
        }

        public void setEffectBeginTime(String effectBeginTime) {
            this.effectBeginTime = effectBeginTime;
        }

        public String getEffectEndTime() {
            return effectEndTime;
        }

        public void setEffectEndTime(String effectEndTime) {
            this.effectEndTime = effectEndTime;
        }

        public Integer getUseConditionsType() {
            return useConditionsType;
        }

        public void setUseConditionsType(Integer useConditionsType) {
            this.useConditionsType = useConditionsType;
        }

        public BigDecimal getUseConditionsAmount() {
            return useConditionsAmount;
        }

        public void setUseConditionsAmount(BigDecimal useConditionsAmount) {
            this.useConditionsAmount = useConditionsAmount;
        }

        public Integer getStatus() {
            return status;
        }

        public void setStatus(Integer status) {
            this.status = status;
        }

        public String getCouponThumbnailUrl() {
            return couponThumbnailUrl;
        }

        public void setCouponThumbnailUrl(String couponThumbnailUrl) {
            this.couponThumbnailUrl = couponThumbnailUrl;
        }

        public String getTimeDesc() {
            return timeDesc;
        }

        public void setTimeDesc(String timeDesc) {
            this.timeDesc = timeDesc;
        }
    }
}
