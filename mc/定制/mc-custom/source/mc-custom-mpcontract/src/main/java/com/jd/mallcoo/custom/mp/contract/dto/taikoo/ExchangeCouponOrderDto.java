package com.jd.mallcoo.custom.mp.contract.dto.taikoo;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.common.enums.tgl.ExchangePayType;
import com.jd.mallcoo.custom.common.enums.tgl.TglExchangeStatusEnum;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdDto;
import com.jd.mallcoo.custom.mp.contract.desensitizeds.GenericEnumConverter;
import com.jd.mallcoo.custom.mp.contract.desensitizeds.LocalDateTimeConverter;
import com.jd.mallcoo.custom.mp.contract.response.huiju.CouponInformationModel;
import com.jd.mallcoo.custom.mp.contract.response.taikoo.TglCardLevelDto;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.util.CollectionUtils;

import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.util.Collection;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @Author penghaiqing3
 * @Date 2025/1/6 15:56
 * @Desc 积分兑券订单
 */
public class ExchangeCouponOrderDto  {

    /**
     * ID
     */
    @NotNull
    @ApiModelProperty(value = "ID", required = true)
    @ExcelIgnore
    private Long id;

    /**
     * mallid
     */
    @JsonProperty("MallID")
    @ExcelIgnore
    private Long mallID ;


    /**
     * 记录创建时间
     */
    @JsonProperty("CreateTime")
    @ExcelIgnore
    private LocalDateTime createTime;

    /**
     * 记录更新时间
     */
    @JsonProperty("UpdateTime")
    @ExcelIgnore
    private LocalDateTime updateTime;

    /**
     * 订单编号
     */
    @ExcelProperty(value = "订单编号",order =0 )
    private String orderNo;

    /**
     * 退单订单编号
     */
    @ExcelProperty(value = "退单编号",order =1 )
    private String refundOrderNo;

    /**
     * 积分兑券规则编号
     */
    @ExcelProperty(value = "权益配置编号",order =2 )
    private String settingNo;

    /**
     * 积分兑券规则名称
     */
    @ExcelProperty(value = "权益配置名称",order =3 )
    private String settingName;

    /**
     * 一级分类名称
     */
    @ExcelProperty(value = "一级分类",order =4 )
    private String categoryName;

    /**
     * 二级分类名称
     */
    @ExcelProperty(value = "二级分类",order =5 )
    private String subCategoryName;

    /**
     * 集团用户ID
     */
    @ExcelIgnore
    private long userId;

    /**
     * 项目用户ID
     */
    @ExcelIgnore
    private long projectUserId;


    /**
     * 所属Code
     */
    @ExcelIgnore
    private long relatedMallId;

    @ExcelProperty(value = "券信息",order =6 )
    private String couponInfo;

    /**
     * 手机号
     */
    @ExcelProperty(value = "手机号",order =7 )
    private String mobile;

    /**
     * 项目会员卡号
     */
    @ExcelProperty(value = "项目会员卡号",order =7 )
    private String projectCardNo;

    /**
     * 所属Code
     */
    @ExcelProperty(value = "所属项目编码",order =8 )
    private String relatedCode;

    /**
     * 关联名称
     */
    @ExcelProperty(value = "所属项目名称",order =8 )
    private String relatedName;

    /**
     * 兑换数量
     */
    @ExcelProperty(value = "兑换数量",order =9 )
    private int exchangeCount;

    /**
     * 兑换数量
     */
    @ExcelProperty(value = "退还数量",order =9 )
    private int refundCount;

    /**
     * 兑换时间
     */
    @ExcelProperty(value = "兑换时间",order =10,converter = LocalDateTimeConverter.class)
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime exchangeTime;

    /**
     * 退单时间
     */
    @ExcelProperty(value = "退单时间",order =10 ,converter = LocalDateTimeConverter.class)
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime refundTime;

    /**
     * 支付方式
     */
    @ExcelIgnore
    private ExchangePayType payType;

    /**
     * 支付方式
     */
    @ExcelProperty(value = "兑换方式",order =11 )
    private String payTypeName;

    /**
     * 支付(退单)积分
     */
    @ExcelProperty(value = "支付积分",order =12 )
    private int bonus;

    /**
     * 支付(退单)积分
     */
    @ExcelProperty(value = "退还积分",order =12 )
    private int refundBonus;

    /**
     * 兑换状态
     */
    @ExcelIgnore
    private TglExchangeStatusEnum exchangeStatus;

    /**
     * 兑换状态
     */
    @ExcelProperty(value = "兑换状态",order =13 )
    private String exchangeStatusName;

    /**
     * 说明
     */
    @ExcelProperty(value = "说明",order =14 )
    private String remark;

    /**
     * 兑换券
     */
    @ExcelIgnore
    private List<CouponInformationModel> coupons;

    /**
     * 卡级别
     */
    @ExcelProperty(value = "卡级",order =8 )
    private String cardTypeName;

    /**
     * 卡级别
     */
    @ExcelIgnore
    private TglCardLevelDto cardType;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getSettingNo() {
        return settingNo;
    }

    public void setSettingNo(String settingNo) {
        this.settingNo = settingNo;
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

    public String getPayTypeName() {
        return this.payType.getDesc();
    }

    public void setPayTypeName(String payTypeName) {
        this.payTypeName = this.payType.getDesc();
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

    public String getExchangeStatusName() {
        return this.exchangeStatus.getDesc();
    }

    public void setExchangeStatusName(String exchangeStatusName) {
        this.exchangeStatusName = this.exchangeStatus.getDesc();
    }

    public List<CouponInformationModel> getCoupons() {
        return coupons;
    }

    public void setCoupons(List<CouponInformationModel> coupons) {
        this.coupons = coupons;
    }

    public String getRefundOrderNo() {
        return refundOrderNo;
    }

    public void setRefundOrderNo(String refundOrderNo) {
        this.refundOrderNo = refundOrderNo;
    }

    public String getCouponInfo() {
        return CollectionUtils.isEmpty(this.coupons)?"":this.coupons.stream().map(e->e.getCouponName()+"("+e.getRuleNo()+")").collect(Collectors.joining(";"));
    }

    public void setCouponInfo(String couponInfo) {
        this.couponInfo = couponInfo;
    }

    public int getRefundCount() {
        return this.exchangeCount;
    }

    public void setRefundCount(int refundCount) {
        this.refundCount = this.exchangeCount;
    }

    public LocalDateTime getRefundTime() {
        return this.exchangeTime;
    }

    public void setRefundTime(LocalDateTime refundTime) {
        this.refundTime = this.exchangeTime;
    }

    public int getRefundBonus() {
        return this.bonus;
    }

    public void setRefundBonus(int refundBonus) {
        this.refundBonus = this.bonus;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public String getCardTypeName() {
        if(cardType!=null)
            return cardType.getCardTypeName();
        return cardTypeName;
    }

    public void setCardTypeName(String cardTypeName) {
        this.cardTypeName = cardTypeName;
    }

    public TglCardLevelDto getCardType() {
        return cardType;
    }

    public void setCardType(TglCardLevelDto cardType) {
        this.cardType = cardType;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public long getProjectUserId() {
        return projectUserId;
    }

    public void setProjectUserId(long projectUserId) {
        this.projectUserId = projectUserId;
    }

    public long getRelatedMallId() {
        return relatedMallId;
    }

    public void setRelatedMallId(long relatedMallId) {
        this.relatedMallId = relatedMallId;
    }

    public String getProjectCardNo() {
        return projectCardNo;
    }

    public void setProjectCardNo(String projectCardNo) {
        this.projectCardNo = projectCardNo;
    }
}
