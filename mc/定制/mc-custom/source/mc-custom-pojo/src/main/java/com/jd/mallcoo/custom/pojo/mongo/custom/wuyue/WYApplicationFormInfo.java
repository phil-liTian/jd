package com.jd.mallcoo.custom.pojo.mongo.custom.wuyue;

import com.jd.mallcoo.custom.common.enums.WuYueEnum;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 吾悦月租车申请单信息
 * @Autor： ygm
 * @date： 2022/1/10
 * @description：吾悦月租车申请单信息
 */
@Document(collection = "WYApplicationFormInfo")
public class WYApplicationFormInfo extends BaseMallIdEntity {

    /**
     * 备注
     */
    @Field(value = "Remark")
    private String remark;

    /**
     * 用户id
     */
    @Field(value = "UserId")
    private Long userId;
    /**
     * 申请单编号
     */
    @Field(value = "FormId")
    private String formId;

    /**
     * 申请单下单时间
     */
    @Field(value = "FormOrderTime")
    private LocalDateTime formOrderTime;

    /**
     * 申请单类型
     */
    @Field(value = "FormType")
    private Integer formType;

    /**
     * 生效方式:WYCarBindStatusEnum
     */
    @Field(value = "EffectiveMode")
    private Integer effectiveMode;
    /**
     * 车场id
     */
    @Field(value = "ParkInfo")
    private  WYParkInfo parkInfo;

    /**
     * 包月时长
     */
    @Field(value = "MonthlyTime")
    private Integer monthlyTime;

    /**
     * 生效日期
     */
    @Field(value = "EffectiveDate")
    private LocalDateTime effectiveDate;

    /**
     * 失效日期
     */
    @Field(value = "InvalidDate")
    private LocalDateTime invalidDate;

    /**
     * 车主信息
     */
    @Field(value = "CarOwnerInfo")
    private WYCarOwnerInfo carOwnerInfo;

    /**
     * 审核状态
     */
    @Field(value = "ExamineStatus")
    private Integer examineStatus;

    /**
     * 审核时间
     */
    @Field(value = "ExamineTime")
    private LocalDateTime examineTime;

    /**
     * 驳回原因
     */
    @Field(value = "RejectReason")
    private String rejectReason;

    /**
     * 审核人员
     */
    @Field(value = "ExaminePerson")
    private String examinePerson;

    /**
     * 用户组ID
     */
    @Field(value = "UserGroupId")
    private Long userGroupId;

    /**
     * 用户组
     */
    @Field(value = "UserGroup")
    private String userGroup;

    /**
     * 包月规则ID
     */
    @Field(value = "MonthlyRuleId")
    private Long monthlyRuleId;

    /**
     * 包月规则
     */
    @Field(value = "MonthlyRule")
    private String monthlyRule;

    /**
     * 包月单价
     */
    @Field(value = "MonthlyPrice")
    private BigDecimal monthlyPrice;

    /**
     * 包月总价
     */
    @Field(value = "TotalMonthlyPrice")
    private BigDecimal totalMonthlyPrice;

    /**
     * 申请单状态
     */
    @Field(value = "FormStatus")
    private Integer formStatus;

    /**
     * 支付订单信息
     */
    @Field(value = "PayOrderInfoList")
    private List<WYPayOrderInfo> payOrderInfoList;

    /**
     * 推送状态
     */
    @Field(value = "PushStatus")
    private Integer pushStatus;
    /**
     * 日志
     */
    @Field(value = "LogInfoList")
    private List<WYApplicationFormLogInfo> logInfoList;


    private Boolean hasParkInfo;

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public Boolean getHasParkInfo() {
        return hasParkInfo;
    }

    public void setHasParkInfo(Boolean hasParkInfo) {
        this.hasParkInfo = hasParkInfo;
    }

    public Long getUserGroupId() {
        return userGroupId;
    }

    public void setUserGroupId(Long userGroupId) {
        this.userGroupId = userGroupId;
    }

    public Long getMonthlyRuleId() {
        return monthlyRuleId;
    }

    public void setMonthlyRuleId(Long monthlyRuleId) {
        this.monthlyRuleId = monthlyRuleId;
    }

    public BigDecimal getTotalMonthlyPrice() {
        return totalMonthlyPrice;
    }

    public void setTotalMonthlyPrice(BigDecimal totalMonthlyPrice) {
        this.totalMonthlyPrice = totalMonthlyPrice;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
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

    public Integer getEffectiveMode() {
        return effectiveMode;
    }

    public void setEffectiveMode(Integer effectiveMode) {
        this.effectiveMode = effectiveMode;
    }

    public WYParkInfo getParkInfo() {
        return parkInfo;
    }

    public void setParkInfo(WYParkInfo parkInfo) {
        this.parkInfo = parkInfo;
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

    public WYCarOwnerInfo getCarOwnerInfo() {
        return carOwnerInfo;
    }

    public void setCarOwnerInfo(WYCarOwnerInfo carOwnerInfo) {
        this.carOwnerInfo = carOwnerInfo;
    }

    public Integer getExamineStatus() {
        return examineStatus;
    }

    public void setExamineStatus(Integer examineStatus) {
        this.examineStatus = examineStatus;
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

    public List<WYPayOrderInfo> getPayOrderInfoList() {
        return payOrderInfoList;
    }

    public void setPayOrderInfoList(List<WYPayOrderInfo> payOrderInfoList) {
        this.payOrderInfoList = payOrderInfoList;
    }

    public Integer getPushStatus() {
        return pushStatus;
    }

    public void setPushStatus(Integer pushStatus) {
        this.pushStatus = pushStatus;
    }

    public List<WYApplicationFormLogInfo> getLogInfoList() {
        if(logInfoList==null){
            return  new ArrayList<>();
        }
        return logInfoList;
    }

    public void setLogInfoList(List<WYApplicationFormLogInfo> logInfoList) {
        this.logInfoList = logInfoList;
    }


    public  void initCurr(long mallid) {
        setMallid(mallid);
        setId(0);
        setFormId(null);
        setFormOrderTime(null);
        setMonthlyTime(null);
//        setEffectiveDate(null);
//        setInvalidDate(null);
        setExamineStatus(null);
        setExamineTime(null);
        setRejectReason(null);
        setExaminePerson(null);
        setUserGroup(null);
        setMonthlyRule(null);
        setMonthlyPrice(null);
        setTotalMonthlyPrice(null);
        setFormStatus(WuYueEnum.WYFormStatusEnum.STORAGE.getType());
        setExamineStatus(WuYueEnum.WYExamineStatusEnum.STORAGE.getType());
        setPayOrderInfoList(null);
        setPushStatus(null);
        setLogInfoList(new ArrayList<>());
        setCreatorId(0);
        setCreator(null);
        setUpdatorId(0);
        setUpdator(null);
    }
}
