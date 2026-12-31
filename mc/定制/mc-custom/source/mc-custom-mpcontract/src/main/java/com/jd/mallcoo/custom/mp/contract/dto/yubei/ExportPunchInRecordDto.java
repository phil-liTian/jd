package com.jd.mallcoo.custom.mp.contract.dto.yubei;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.mp.contract.base.OperateLogDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-06-28
 */
public class ExportPunchInRecordDto {
    /**
     * 活动ID
     */
    @ExcelAttribute(order =0,headerName = "活动ID")
    @ApiModelProperty("ActivityId")
    private long activityId;
    /**
     * 活动名称
     */
    @ExcelAttribute(order =1,headerName = "活动名称")
    @ApiModelProperty("ActivityName")
    private String activityName;
    /**
     * 会员卡号
     */
    @ExcelAttribute(order =3,headerName = "会员卡号")
    @ApiModelProperty("CardNo")
    private String cardNo;
    /**
     * 手机号
     */
    @ExcelAttribute(order =4,headerName = "手机号")
    @ApiModelProperty("Mobile")
    private String mobile;
    /**
     * 用户名
     */
    @ExcelAttribute(order =2,headerName = "用户名")
    @ApiModelProperty("UserName")
    private String userName;
    /**
     * 创建时间
     */
    @ExcelAttribute(order =5,headerName = "签到时间",dateTimeFormatString="yyyy-MM-dd HH:mm:ss")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "创建时间", required = true)
    private LocalDateTime createTime;
    /**
     * 状态
     *-1：审核驳回
     * 0：待审核
     * 1：审核通过
     */
    @ApiModelProperty("Status")
    private int status;
    /**
     * 状态
     */
    @ExcelAttribute(order =8,headerName = "签到状态")
    private String statusStr;
    /**
     * 审核信息
     */
    @ApiModelProperty("AuditInfo")
    private OperateLogDto auditInfo;

    /**
     * 打卡宣言
     */
    @ExcelAttribute(order =6,headerName = "打卡宣言")
    @ApiModelProperty("Declaration")
    private String declaration;
    /**
     * 打卡图片
     */
    @ExcelAttribute(order =7,headerName = "打卡图片")
    @ApiModelProperty("Picture")
    private String picture;
    /**
     * 发送积分状态
     * null:待处理
     * -1:失败
     * 1:成功
     * 0:没有设置该奖励
     */
    @ApiModelProperty(value = "RewardBonusStatus")
    private Integer rewardBonusStatus;
    /**
     * 发送积分状态
     */
    @ExcelAttribute(order =9,headerName = "发送积分状态")
    private String rewardBonusStatusStr;

    public String getRewardBonusStatusStr() {
       return this.rewardBonusStatusStr;
    }

    /**
     * 发送券状态
     * null:待处理
     * -1:失败
     * 1:成功
     * 0:没有设置该奖励
     */
    @ApiModelProperty(value = "RewardCouponStatus")
    private Integer rewardCouponStatus;

    @ExcelAttribute(order =10,headerName = "发送券状态")
    private String rewardCouponStatusStr;

    public String getRewardCouponStatusStr() {
      return this.rewardCouponStatusStr;
    }

    /**
     * 备注
     */
    @ExcelAttribute(order =8,headerName = "备注")
    @ApiModelProperty(value = "备注",name = "remarks")
    private  String remarks;

    public String getRemarks() {
        return this.remarks;
    }

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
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

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
        if(this.status==0){
            this.statusStr=  "待审核";
        }else if(this.status==-1){
            this.statusStr=  "已驳回";
        }else if(this.status==1){
            this.statusStr=  "审核通过";
        }else{
            this.statusStr=  "--";
        }
        if(this.status==-1&&this.auditInfo!=null){
            this.remarks=  this.auditInfo.getRemarks();
        }else{
            this.remarks=  "--";
        }
    }

    public OperateLogDto getAuditInfo() {
        return auditInfo;
    }

    public void setAuditInfo(OperateLogDto auditInfo) {
        this.auditInfo = auditInfo;
        if(this.status==-1&&this.auditInfo!=null){
            this.remarks=  this.auditInfo.getRemarks();
        }else{
            this.remarks=  "--";
        }
    }

    public String getDeclaration() {
        return declaration;
    }

    public void setDeclaration(String declaration) {
        this.declaration = declaration;
    }

    public String getPicture() {
        return picture;
    }

    public void setPicture(String picture) {
        this.picture = picture;
    }

    public Integer getRewardBonusStatus() {
        return rewardBonusStatus;
    }

    public void setRewardBonusStatus(Integer rewardBonusStatus) {
        this.rewardBonusStatus = rewardBonusStatus;
        if(this.rewardBonusStatus ==null){
            this.rewardBonusStatusStr= "--";
        }else
            if(this.rewardBonusStatus==-1){
            this.rewardBonusStatusStr= "失败";
        }else if(this.rewardBonusStatus==1){
            this.rewardBonusStatusStr= "成功";
        }else{
            this.rewardBonusStatusStr= "--";
        }
    }

    public Integer getRewardCouponStatus() {
        return rewardCouponStatus;
    }

    public void setRewardCouponStatus(Integer rewardCouponStatus) {
        this.rewardCouponStatus = rewardCouponStatus;
        if(this.rewardCouponStatus ==null){
            this.rewardCouponStatusStr= "--";
        }else
        if(this.rewardCouponStatus==-1){
            this.rewardCouponStatusStr= "失败";
        }else if(this.rewardCouponStatus==1){
            this.rewardCouponStatusStr= "成功";
        }else{
            this.rewardCouponStatusStr= "--";
        }
    }

    public String getStatusStr() {
       return  this.statusStr;
    }
}
