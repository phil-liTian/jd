package com.jd.mallcoo.custom.mp.contract.response.dfxtd;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.custom.common.enums.CodeEnum;
import com.jd.mallcoo.custom.common.enums.CommonEnum;
import com.jd.mallcoo.custom.common.enums.dfxtd.MemberUPStatusEnum;
import com.jd.mallcoo.custom.common.enums.dfxtd.RecordTypeEnum;
import com.jd.mallcoo.custom.common.enums.dfxtd.RewardStatusEnum;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

public class GetInviteRecordResponse  extends BaseDto {

    @ApiModelProperty("记录编号")
    @ExcelProperty(value = "记录编号")
    private String recordNo;

    /**
     * 对应邀新活动ID DFXTDInviteActivity._id
     */
    @ApiModelProperty("活动ID")
    @ExcelProperty(value = "活动ID")
    private long activityID;
    @ApiModelProperty("活动No")
    @ExcelProperty(value = "活动No")
    private String activityNo;
    @ApiModelProperty("活动标题")
    @ExcelProperty(value = "活动标题")
    private String activityTitle;


    /**
     * 用户信息
     */
    @ApiModelProperty("用户ID")
    @ExcelProperty(value = "用户ID")
    private long userID;
    @ApiModelProperty("用户信息")
    @ExcelProperty(value = "手机号")
    private String mobile;

    //region 当前会员等级
    @ApiModelProperty("CardTypeID")
    @ExcelIgnore
    private Integer cardTypeID;
    @ApiModelProperty("CardLevel")
    @ExcelIgnore
    private int cardLevel;
    @ApiModelProperty("CardTitle")
    @ExcelProperty(value = "当前用户卡级")
    private String cardTitle;
    //endregion

    //region 升级后会员等级
    @ApiModelProperty("CardTypeIdUP")
    @ExcelIgnore
    private Integer cardTypeIdUP;
    @ApiModelProperty("CardLevelUP")
    @ExcelIgnore
    private Integer cardLevelUP;
    @ApiModelProperty("CardTitleUP")
    @ExcelProperty(value = "目标卡级")
    private String cardTitleUP;
    //endregion

    /**
     * 记录类型： 1/升级  2/保级
     */
    @ApiModelProperty("记录类型")
    @ExcelIgnore
    private Integer type;
    @ExcelProperty(value = "记录类型")
    private String typeStr;

    /**
     * MemberUPStatusEnum 枚举
     * 0 无意义
     * 1 执行成功
     * 2 升级失败
     * 3 保级失败
     * 4 失败
     */
    @ApiModelProperty("记录结果")
    @ExcelIgnore
    private Integer upStatus;
    @ExcelProperty(value = "状态")
    private String upStatusStr;

    //region 奖励信息
    /**
     * 奖励 状态 RewardStatusEnum
     *     None(0, "无奖励"),
     *
     *     Success(1, "奖励发放成功"),
     *
     *     Waiting(2, "待发放"),
     *
     *     Sending(3, "发放中"),
     *
     *     PartialSuccess(4, "部分发放成功"),
     *
     *     Fail(5, "发放失败"),
     */
    @ApiModelProperty(value = "奖励 状态")
    @ExcelIgnore
    private Integer rewardStatus;
    @ExcelProperty(value = "奖励状态")
    private String rewardStatusStr;
    //endregion



    public String getTypeStr() {
        return typeStr;
    }

    public void setTypeStr(String typeStr) {
        this.typeStr = typeStr;
    }

    public String getUpStatusStr() {
        return upStatusStr;
    }

    public void setUpStatusStr(String upStatusStr) {
        this.upStatusStr = upStatusStr;
    }

    public String getRewardStatusStr() {
        return rewardStatusStr;
    }

    public void setRewardStatusStr(String rewardStatusStr) {
        this.rewardStatusStr = rewardStatusStr;
    }

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public long getActivityID() {
        return activityID;
    }

    public void setActivityID(long activityID) {
        this.activityID = activityID;
    }

    public String getActivityNo() {
        return activityNo;
    }

    public void setActivityNo(String activityNo) {
        this.activityNo = activityNo;
    }

    public String getActivityTitle() {
        return activityTitle;
    }

    public void setActivityTitle(String activityTitle) {
        this.activityTitle = activityTitle;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Integer cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public int getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(int cardLevel) {
        this.cardLevel = cardLevel;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Integer getCardTypeIdUP() {
        return cardTypeIdUP;
    }

    public void setCardTypeIdUP(Integer cardTypeIdUP) {
        this.cardTypeIdUP = cardTypeIdUP;
    }

    public Integer getCardLevelUP() {
        return cardLevelUP;
    }

    public void setCardLevelUP(Integer cardLevelUP) {
        this.cardLevelUP = cardLevelUP;
    }

    public String getCardTitleUP() {
        return cardTitleUP;
    }

    public void setCardTitleUP(String cardTitleUP) {
        this.cardTitleUP = cardTitleUP;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
        if(type != null){
            this.typeStr = CommonEnum.getEnum(this.type, RecordTypeEnum.class).getDesc();
        }
    }

    public Integer getUpStatus() {
        return upStatus;
    }

    public void setUpStatus(Integer upStatus) {
        this.upStatus = upStatus;
        if(upStatus != null){
            this.upStatusStr = CommonEnum.getEnum(this.upStatus, MemberUPStatusEnum.class).getDesc();
        }
    }

    public Integer getRewardStatus() {
        return rewardStatus;
    }

    public void setRewardStatus(Integer rewardStatus) {
        this.rewardStatus = rewardStatus;
        if(rewardStatus != null){
            this.rewardStatusStr = CommonEnum.getEnum(this.rewardStatus, RewardStatusEnum.class).getDesc();
        }
    }
}
