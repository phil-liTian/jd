package com.jd.mallcoo.custom.mp.contract.dto.xtd.greenintegral;

import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonIgnore;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.common.enums.CommonEnum;
import com.jd.mallcoo.custom.common.enums.xtd.IntegralChangeStatusEnum;
import com.jd.mallcoo.custom.common.enums.xtd.IntegralChangeTypeEnum;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

public class GreenIntegralChangeRecordDto  {
    /**
     * ID
     */
    @ApiModelProperty(value = "ID", name = "ID")
    @JsonProperty("ID")
    private Long id;
    /**
     * 商场名称
     */
    @JsonProperty(value = "MallName")
    private String mallName;
    /**
     * 集团ID
     */
    @JsonProperty(value = "GroupId")
    private Long groupId;
    /**
     * 用户ID
     */
    @JsonProperty(value = "UserId")
    private long userId;
    /**
     * 会员卡号
     */
    @JsonProperty(value = "CardNo")
    @ExcelProperty(value = "会员卡号",order =0 )
    private String cardNo;
    /**
     * 手机号
     */
    @JsonProperty(value = "Mobile")
    @ExcelProperty(value = "手机号",order = 2)
    private String mobile;
    /**
     * 积分类型
     * 1：消费绿心，
     * 2：iTiandi积分兑换，
     * 3:公益捐赠
     *
     */
    @JsonProperty(value = "Type")
    private Integer type;

    /**
     * 积分类型
     */
    @JsonIgnore
    @ExcelProperty(value = "积绿心类型",order = 4)
    private String typeName;

    public String getTypeName() {
        return typeName;
    }

    /**
     * 积分
     */
    @JsonProperty(value = "Integral")
    @ExcelProperty(value = "增减绿心",order = 5)
    private long integral;
    /**
     * 备注
     */
    @JsonProperty(value = "Remarks")
    private String remarks;
    /**
     * 状态
     * -2:绿心已回滚
     * -1：失败
     * 0:正在处理
     * 1：正常积绿心
     */

    @JsonProperty(value = "Status")
    private Integer status;


    @JsonIgnore
    @ExcelProperty(value = "状态",order = 8)
    private String statusName;

    /**
     * 创建时间
     */
    @ApiModelProperty(value = "创建时间", name = "CreateTime")
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    @ExcelProperty(value = "创建时间",order = 6)
    private String createTimeStr;

    /**
     * 更新时间
     */
    @ApiModelProperty(value = "更新时间", name ="UpdateTime" )
    @JsonProperty("UpdateTime")
    private LocalDateTime updateTime;

    @ExcelProperty(value = "积绿心时间",order = 3)
    private String updateTimeStr;

    public String getCreateTimeStr() {
        return createTimeStr;
    }

    public String getUpdateTimeStr() {
        return updateTimeStr;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
        if(this.createTime!=null){
            this.createTimeStr = (this.createTime).format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        }
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
        if(this.updateTime!=null){
            this.updateTimeStr = (this.updateTime).format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        }
    }

    public String getStatusName() {
        return statusName;
    }
    /**
     * 原因
     */
    @JsonProperty(value = "Reason")
    @ExcelProperty(value = "备注",order = 7)
    private String reason;
    /**
     * 外部ID
     */
    @JsonProperty(value = "RefId")
    @ExcelProperty(value = "外部编号",order = 1)
    private String refId;
    /**
     * 回滚原因
     */
    @JsonProperty(value = "RollBackRemarks")
    private String rollBackRemarks;

    public String getRollBackRemarks() {
        return rollBackRemarks;
    }

    public void setRollBackRemarks(String rollBackRemarks) {
        this.rollBackRemarks = rollBackRemarks;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
        this.typeName="";
        if(this.type!=null){
            var integralChangeTypeEnum= CommonEnum.getEnumNoThrow(type, IntegralChangeTypeEnum.class);
            if(integralChangeTypeEnum!=null){
                this.typeName=integralChangeTypeEnum.getDesc();
            }
        }
    }

    public long getIntegral() {
        return integral;
    }

    public void setIntegral(long integral) {
        this.integral = integral;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
        this.statusName="";
        if( this.status !=null){
            var integralChangeStatusEnum= CommonEnum.getEnumNoThrow(status, IntegralChangeStatusEnum.class);
            if(integralChangeStatusEnum!=null){
                this.statusName=integralChangeStatusEnum.getDesc();
            }
        }
    }

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }
}
