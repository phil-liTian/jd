package com.jd.mallcoo.custom.mp.contract.response.wuyue;

import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @Autor： ygm
 * @date： 2022/1/10
 * @description：
 */
public class QryWYApplicationFormInfoRes extends BaseDto {


    /**
     * 备注
     */
    @ExcelAttribute(order = 28, headerName = "申请备注")
    private String remark;

    /**
     * 商场ID
     */
    @ApiModelProperty(value = "商场ID")
    @ExcelAttribute(order = 1, headerName = "商场ID")
    public Long mallid;

    /**
     * 申请单编号
     */
    @ApiModelProperty("申请单编号")
    @ExcelAttribute(order = 2, headerName = "申请单编号")
    private String formId;

    /**
     * 申请单下单时间
     */
    @ApiModelProperty("申请单下单时间")
    @ExcelAttribute(order = 3, headerName = "申请单下单时间", dateTimeFormatString = DateTimeUtil.DATETIME_FORMAT)
    private LocalDateTime formOrderTime;

    /**
     * 申请单下单时间
     */
    @ApiModelProperty("申请单下单时间字符串")
    private String formOrderTimeStr;

    /**
     * 申请单类型
     */
    @ApiModelProperty("申请单类型")
    private Integer formType;

    /**
     * 申请单类型字符串
     */
    @ApiModelProperty("申请单类型字符串")
    @ExcelAttribute(order = 4, headerName = "申请单类型")
    private String formTypeStr;

    /**
     * 包月时长
     */
    @ApiModelProperty("包月时长")
    private Integer monthlyTime;

    /**
     * 包月时长
     */
    @ApiModelProperty("包月时长")
    @ExcelAttribute(order = 5, headerName = "包月时长")
    private String monthlyTimeStr;

    /**
     * 有效日期
     */
    @ApiModelProperty("有效日期")
    private LocalDateTime effectiveDate;

    /**
     * 失效日期
     */
    @ApiModelProperty("失效日期")
    private LocalDateTime invalidDate;

    /**
     * 有效日期字符串
     */
    @ApiModelProperty("有效日期字符串")
    @ExcelAttribute(order = 6, headerName = "有效日期")
    private String effectiveDateStr;

    /**
     * 车主信息
     */
    @ApiModelProperty("车主信息")
    private QryWYCarOwnerInfoRes carOwnerInfo;

    /**
     * 用户id
     */
    @ApiModelProperty("用户id")
    @ExcelAttribute(order = 7, headerName = "用户id")
    private Long userId;

    /**
     * 车主姓名
     */
    @ApiModelProperty("车主姓名")
    @ExcelAttribute(order = 8, headerName = "车主姓名")
    private String carOwnerName;

    /**
     * 车主手机号
     */
    @ApiModelProperty("车主手机号")
    @ExcelAttribute(order = 9, headerName = "车主手机号")
    private String carOwnerPhone;

    /**
     * 车主类型字符串
     */
    @ApiModelProperty("车主类型字符串")
    @ExcelAttribute(order = 10, headerName = "车主类型")
    private String carOwnerTypeStr;

    /**
     * 车牌号
     */
    @ApiModelProperty("车牌号")
    @ExcelAttribute(order = 11, headerName = "车牌号")
    private String carNum;

    /**
     * 审核状态
     */
    @ApiModelProperty("审核状态")
    private Integer examineStatus;

    /**
     * 审核状态字符串
     */
    @ApiModelProperty("审核状态字符串")
    @ExcelAttribute(order = 12, headerName = "审核状态")
    private String examineStatusStr;

    /**
     * 审核时间
     */
    @ApiModelProperty("审核时间")
    @ExcelAttribute(order = 13, headerName = "审核时间", dateTimeFormatString = DateTimeUtil.DATETIME_FORMAT)
    private LocalDateTime examineTime;

    /**
     * 驳回原因
     */
    @ApiModelProperty("驳回原因")
    @ExcelAttribute(order = 14, headerName = "驳回原因")
    private String rejectReason;

    /**
     * 审核人员
     */
    @ApiModelProperty("审核人员")
    @ExcelAttribute(order = 15, headerName = "审核人员")
    private String examinePerson;

    /**
     * 用户组
     */
    @ApiModelProperty("用户组")
    @ExcelAttribute(order = 16, headerName = "用户组")
    private String userGroup;

    /**
     * 包月规则
     */
    @ApiModelProperty("包月规则")
    @ExcelAttribute(order = 17, headerName = "包月规则")
    private String monthlyRule;

    /**
     * 包月单价
     */
    @ApiModelProperty("包月单价")
    private BigDecimal monthlyPrice;

    /**
     * 包月单价
     */
    @ApiModelProperty("包月单价")
    @ExcelAttribute(order = 18, headerName = "包月单价")
    private String monthlyPriceStr;

    /**
     * 包月总价
     */
    @ApiModelProperty(value = "包月总价")
    private BigDecimal totalMonthlyPrice;

    /**
     * 申请单状态
     */
    @ApiModelProperty("申请单状态")
    private Integer formStatus;

    /**
     * 申请单状态字符串
     */
    @ApiModelProperty("申请单状态字符串")
    @ExcelAttribute(order = 19, headerName = "申请单状态")
    private String formStatusStr;

    /**
     * 支付订单信息集合
     */
    @ApiModelProperty("支付订单信息集合")
    private List<QryWYPayOrderInfoRes> payOrderInfoList;

    /**
     * 支付订单下单时间
     */
    @ApiModelProperty(value = "支付订单下单时间")
    @ExcelAttribute(order = 20, headerName = "支付订单下单时间", dateTimeFormatString = DateTimeUtil.DATETIME_FORMAT)
    private LocalDateTime payOrderTime;

    /**
     * 缴费单号
     */
    @ApiModelProperty(value = "缴费单号")
    @ExcelAttribute(order = 21, headerName = "缴费单号")
    private String payOrderNum;

    /**
     * 支付总金额
     */
    @ApiModelProperty(value = "支付总金额")
    private BigDecimal payTotalAmount;

    /**
     * 支付总金额
     */
    @ApiModelProperty(value = "支付总金额")
    @ExcelAttribute(order = 22, headerName = "支付总金额")
    private String payTotalAmountStr;

    /**
     * 支付状态字符串
     */
    @ApiModelProperty(value = "支付状态字符串")
    @ExcelAttribute(order = 23, headerName = "支付状态")
    private String payStatusStr;

    /**
     * 支付时间
     */
    @ApiModelProperty(value = "支付时间")
    @ExcelAttribute(order = 24, headerName = "支付时间", dateTimeFormatString = DateTimeUtil.DATETIME_FORMAT)
    private LocalDateTime payTime;

    /**
     * 推送状态
     */
    @ApiModelProperty("推送状态")
    private Integer pushStatus;

    /**
     * 推送状态字符串
     */
    @ApiModelProperty("推送状态字符串")
    @ExcelAttribute(order = 25, headerName = "推送状态")
    private String pushStatusStr;

    /**
     * 最后一次操作时间字符串
     */
    @ApiModelProperty("最后一次操作时间字符串")
    @ExcelAttribute(order = 26, headerName = "最后一次操作时间")
    private String updateTimeStr;

    /**
     * 操作人
     */
    @ApiModelProperty("操作人")
    @ExcelAttribute(order = 27, headerName = "操作人")
    private String updateUser;

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    @ApiModelProperty(value = "日志信息")
    private List<WYApplicationFormLogRes> logInfoList;

    public String getMonthlyPriceStr() {
        return monthlyPriceStr;
    }

    public void setMonthlyPriceStr(String monthlyPriceStr) {
        this.monthlyPriceStr = monthlyPriceStr;
    }

    public String getPayTotalAmountStr() {
        return payTotalAmountStr;
    }

    public void setPayTotalAmountStr(String payTotalAmountStr) {
        this.payTotalAmountStr = payTotalAmountStr;
    }

    public String getMonthlyTimeStr() {
        return monthlyTimeStr;
    }

    public void setMonthlyTimeStr(String monthlyTimeStr) {
        this.monthlyTimeStr = monthlyTimeStr;
    }

    public BigDecimal getTotalMonthlyPrice() {
        return totalMonthlyPrice;
    }

    public void setTotalMonthlyPrice(BigDecimal totalMonthlyPrice) {
        this.totalMonthlyPrice = totalMonthlyPrice;
    }

    public List<WYApplicationFormLogRes> getLogInfoList() {
        return logInfoList;
    }

    public void setLogInfoList(List<WYApplicationFormLogRes> logInfoList) {
        this.logInfoList = logInfoList;
    }

    public String getFormOrderTimeStr() {
        return formOrderTimeStr;
    }

    public void setFormOrderTimeStr(String formOrderTimeStr) {
        this.formOrderTimeStr = formOrderTimeStr;
    }

    public String getUpdateUser() {
        return updateUser;
    }

    public void setUpdateUser(String updateUser) {
        this.updateUser = updateUser;
    }

    public String getUpdateTimeStr() {
        return updateTimeStr;
    }

    public void setUpdateTimeStr(String updateTimeStr) {
        this.updateTimeStr = updateTimeStr;
    }

    public Long getMallid() {
        return mallid;
    }

    public void setMallid(Long mallid) {
        this.mallid = mallid;
    }

    public String getFormId() {
        return formId;
    }

    public void setFormId(String formId) {
        this.formId = formId;
    }

    public LocalDateTime getFormOrderTime() {
        return formOrderTime;
    }

    public void setFormOrderTime(LocalDateTime formOrderTime) {
        this.formOrderTime = formOrderTime;
    }

    public Integer getFormType() {
        return formType;
    }

    public void setFormType(Integer formType) {
        this.formType = formType;
    }

    public String getFormTypeStr() {
        return formTypeStr;
    }

    public void setFormTypeStr(String formTypeStr) {
        this.formTypeStr = formTypeStr;
    }

    public Integer getMonthlyTime() {
        return monthlyTime;
    }

    public void setMonthlyTime(Integer monthlyTime) {
        this.monthlyTime = monthlyTime;
    }

    public LocalDateTime getEffectiveDate() {
        return effectiveDate;
    }

    public void setEffectiveDate(LocalDateTime effectiveDate) {
        this.effectiveDate = effectiveDate;
    }

    public LocalDateTime getInvalidDate() {
        return invalidDate;
    }

    public void setInvalidDate(LocalDateTime invalidDate) {
        this.invalidDate = invalidDate;
    }

    public String getEffectiveDateStr() {
        return effectiveDateStr;
    }

    public void setEffectiveDateStr(String effectiveDateStr) {
        this.effectiveDateStr = effectiveDateStr;
    }

    public QryWYCarOwnerInfoRes getCarOwnerInfo() {
        return carOwnerInfo;
    }

    public void setCarOwnerInfo(QryWYCarOwnerInfoRes carOwnerInfo) {
        this.carOwnerInfo = carOwnerInfo;
    }

    public Integer getExamineStatus() {
        return examineStatus;
    }

    public void setExamineStatus(Integer examineStatus) {
        this.examineStatus = examineStatus;
    }

    public String getExamineStatusStr() {
        return examineStatusStr;
    }

    public void setExamineStatusStr(String examineStatusStr) {
        this.examineStatusStr = examineStatusStr;
    }

    public LocalDateTime getExamineTime() {
        return examineTime;
    }

    public void setExamineTime(LocalDateTime examineTime) {
        this.examineTime = examineTime;
    }

    public String getRejectReason() {
        return rejectReason;
    }

    public void setRejectReason(String rejectReason) {
        this.rejectReason = rejectReason;
    }

    public String getExaminePerson() {
        return examinePerson;
    }

    public void setExaminePerson(String examinePerson) {
        this.examinePerson = examinePerson;
    }

    public String getUserGroup() {
        return userGroup;
    }

    public void setUserGroup(String userGroup) {
        this.userGroup = userGroup;
    }

    public String getMonthlyRule() {
        return monthlyRule;
    }

    public void setMonthlyRule(String monthlyRule) {
        this.monthlyRule = monthlyRule;
    }

    public BigDecimal getMonthlyPrice() {
        return monthlyPrice;
    }

    public void setMonthlyPrice(BigDecimal monthlyPrice) {
        this.monthlyPrice = monthlyPrice;
    }

    public Integer getFormStatus() {
        return formStatus;
    }

    public void setFormStatus(Integer formStatus) {
        this.formStatus = formStatus;
    }

    public String getFormStatusStr() {
        return formStatusStr;
    }

    public void setFormStatusStr(String formStatusStr) {
        this.formStatusStr = formStatusStr;
    }

    public List<QryWYPayOrderInfoRes> getPayOrderInfoList() {
        return payOrderInfoList;
    }

    public void setPayOrderInfoList(List<QryWYPayOrderInfoRes> payOrderInfoList) {
        this.payOrderInfoList = payOrderInfoList;
    }

    public Integer getPushStatus() {
        return pushStatus;
    }

    public void setPushStatus(Integer pushStatus) {
        this.pushStatus = pushStatus;
    }

    public String getPushStatusStr() {
        return pushStatusStr;
    }

    public void setPushStatusStr(String pushStatusStr) {
        this.pushStatusStr = pushStatusStr;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getCarOwnerName() {
        return carOwnerName;
    }

    public void setCarOwnerName(String carOwnerName) {
        this.carOwnerName = carOwnerName;
    }

    public String getCarOwnerPhone() {
        return carOwnerPhone;
    }

    public void setCarOwnerPhone(String carOwnerPhone) {
        this.carOwnerPhone = carOwnerPhone;
    }

    public String getCarOwnerTypeStr() {
        return carOwnerTypeStr;
    }

    public void setCarOwnerTypeStr(String carOwnerTypeStr) {
        this.carOwnerTypeStr = carOwnerTypeStr;
    }

    public String getCarNum() {
        return carNum;
    }

    public void setCarNum(String carNum) {
        this.carNum = carNum;
    }

    public LocalDateTime getPayOrderTime() {
        return payOrderTime;
    }

    public void setPayOrderTime(LocalDateTime payOrderTime) {
        this.payOrderTime = payOrderTime;
    }

    public String getPayOrderNum() {
        return payOrderNum;
    }

    public void setPayOrderNum(String payOrderNum) {
        this.payOrderNum = payOrderNum;
    }

    public BigDecimal getPayTotalAmount() {
        return payTotalAmount;
    }

    public void setPayTotalAmount(BigDecimal payTotalAmount) {
        this.payTotalAmount = payTotalAmount;
    }

    public String getPayStatusStr() {
        return payStatusStr;
    }

    public void setPayStatusStr(String payStatusStr) {
        this.payStatusStr = payStatusStr;
    }

    public LocalDateTime getPayTime() {
        return payTime;
    }

    public void setPayTime(LocalDateTime payTime) {
        this.payTime = payTime;
    }
}
