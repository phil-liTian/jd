package com.jd.mallcoo.custom.mp.contract.dto.xjzx;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.common.enums.xjzx.XJZXUpgradeStatusEnum;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;

import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

/**
 * 新嘉中心 - 扫码升级参与记录DTO
 * <p>
 * 列表查询接口返回 与 Excel 导出 共用此 DTO：
 * - JSON 字段使用 LocalDateTime + @JsonFormat
 * - Excel 字段：原 LocalDateTime / boolean 字段标记 @ExcelIgnore，
 *   通过镜像 String 字段（xxxStr） + setter 内自动格式化 来写入 Excel。
 */
public class XJZXQRUpgradeRecordDto {

    @ApiModelProperty("ID")
    @ExcelIgnore
    @JsonProperty("ID")
    private long id;

    @ApiModelProperty("商场ID")
    @ExcelIgnore
    @JsonProperty("MallID")
    private long mallID;

    @ApiModelProperty("活动配置ID")
    @ExcelProperty("活动配置ID")
    @JsonProperty("ConfigID")
    private long configID;

    @ApiModelProperty("活动配置名称")
    @ExcelProperty("活动配置名称")
    @JsonProperty("ConfigName")
    private String configName;

    @ApiModelProperty("二维码")
    @ExcelProperty("二维码")
    @JsonProperty("VCode")
    private String vCode;

    /**
     * 是否已使用 - JSON 输出
     */
    @ApiModelProperty("是否已使用")
    @ExcelIgnore
    @JsonProperty("IsUse")
    private boolean isUse;

    /**
     * 是否已使用 - Excel 输出
     */
    @ExcelProperty("是否已使用")
    private String isUseStr;

    @ApiModelProperty("用户ID")
    @ExcelProperty("用户ID")
    @JsonProperty("UserId")
    private long userId;

    @ApiModelProperty("手机号")
    @ExcelProperty("手机号")
    @JsonProperty("Mobile")
    private String mobile;

    @ApiModelProperty("会员卡号")
    @ExcelProperty("会员卡号")
    @JsonProperty("CardNo")
    private String cardNo;

    /**
     * 领取时间
     */
    @ApiModelProperty("领取时间")
    @ExcelIgnore
    @JsonProperty("RewardTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime rewardTime;
    @ExcelProperty("领取时间")
    private String rewardTimeStr;

    @ApiModelProperty("升级前等级名称")
    @ExcelProperty("升级前等级名称")
    @JsonProperty("CardTypeNameBefore")
    private String cardTypeNameBefore;

    @ApiModelProperty("升级前等级ID")
    @ExcelProperty("升级前等级ID")
    @JsonProperty("CardTypeIdBefore")
    private Integer cardTypeIdBefore;

    @ApiModelProperty("升级后等级名称")
    @ExcelProperty("升级后等级名称")
    @JsonProperty("CardTypeNameAfter")
    private String cardTypeNameAfter;

    @ApiModelProperty("升级后等级ID")
    @ExcelProperty("升级后等级ID")
    @JsonProperty("CardTypeIdAfter")
    private Long cardTypeIdAfter;

    @ApiModelProperty("升级前用户卡等级Level")
    @ExcelProperty("升级前卡等级Level")
    @JsonProperty("CardLevelBefore")
    private Integer cardLevelBefore;

    @ApiModelProperty("目标卡等级Level")
    @ExcelProperty("目标卡等级Level")
    @JsonProperty("TargetCardLevel")
    private Integer targetCardLevel;

    /**
     * 升级状态：1=待升级，2=已升级，3=无需升级，4=升级失败 - JSON 输出
     */
    @ApiModelProperty("升级状态:1=待升级,2=已升级,3=无需升级,4=升级失败")
    @ExcelIgnore
    @JsonProperty("UpgradeStatus")
    private Integer upgradeStatus;

    /**
     * 升级状态文案 - Excel 输出
     */
    @ExcelProperty("升级状态")
    private String upgradeStatusStr;

    /**
     * 是否新开卡 - JSON 输出
     */
    @ApiModelProperty("是否新开卡")
    @ExcelIgnore
    @JsonProperty("IsNewCard")
    private boolean isNewCard;

    /**
     * 是否新开卡 - Excel 输出
     */
    @ExcelProperty("是否新开卡")
    private String isNewCardStr;

    /**
     * 赠送积分值
     */
    @ApiModelProperty("赠送积分值")
    @ExcelProperty("赠送积分值")
    @JsonProperty("PointValue")
    private Integer pointValue;

    /**
     * 加积分状态：0=未加积分，1=已加积分，2=加积分失败 - JSON 输出
     */
    @ApiModelProperty("加积分状态:0=未加积分,1=已加积分,2=加积分失败")
    @ExcelIgnore
    @JsonProperty("PointStatus")
    private Integer pointStatus;

    /**
     * 加积分状态文案 - Excel 输出
     */
    @ExcelProperty("加积分状态")
    private String pointStatusStr;

    /**
     * 增加积分操作唯一值
     */
    @ApiModelProperty("增加积分操作唯一值")
    @ExcelProperty("增加积分操作唯一值")
    @JsonProperty("PointOperateNo")
    private String pointOperateNo;

    /**
     * 创建时间
     */
    @ApiModelProperty("创建时间")
    @ExcelIgnore
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTime;
    @ExcelProperty("创建时间")
    private String createTimeStr;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public long getConfigID() {
        return configID;
    }

    public void setConfigID(long configID) {
        this.configID = configID;
    }

    public String getConfigName() {
        return configName;
    }

    public void setConfigName(String configName) {
        this.configName = configName;
    }

    public String getVCode() {
        return vCode;
    }

    public void setVCode(String vCode) {
        this.vCode = vCode;
    }

    public boolean isUse() {
        return isUse;
    }

    public void setUse(boolean use) {
        isUse = use;
        this.isUseStr = use ? "是" : "否";
    }

    public String getIsUseStr() {
        return isUseStr;
    }

    public void setIsUseStr(String isUseStr) {
        this.isUseStr = isUseStr;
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

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public LocalDateTime getRewardTime() {
        return rewardTime;
    }

    public void setRewardTime(LocalDateTime rewardTime) {
        this.rewardTime = rewardTime;
        if (rewardTime != null) {
            this.rewardTimeStr = DateTimeUtil.getLocalDateTimeToStr(rewardTime,"");;
        }
    }

    public String getRewardTimeStr() {
        return rewardTimeStr;
    }

    public void setRewardTimeStr(String rewardTimeStr) {
        this.rewardTimeStr = rewardTimeStr;
    }

    public String getCardTypeNameBefore() {
        return cardTypeNameBefore;
    }

    public void setCardTypeNameBefore(String cardTypeNameBefore) {
        this.cardTypeNameBefore = cardTypeNameBefore;
    }

    public Integer getCardTypeIdBefore() {
        return cardTypeIdBefore;
    }

    public void setCardTypeIdBefore(Integer cardTypeIdBefore) {
        this.cardTypeIdBefore = cardTypeIdBefore;
    }

    public String getCardTypeNameAfter() {
        return cardTypeNameAfter;
    }

    public void setCardTypeNameAfter(String cardTypeNameAfter) {
        this.cardTypeNameAfter = cardTypeNameAfter;
    }

    public Long getCardTypeIdAfter() {
        return cardTypeIdAfter;
    }

    public void setCardTypeIdAfter(Long cardTypeIdAfter) {
        this.cardTypeIdAfter = cardTypeIdAfter;
    }

    public Integer getCardLevelBefore() {
        return cardLevelBefore;
    }

    public void setCardLevelBefore(Integer cardLevelBefore) {
        this.cardLevelBefore = cardLevelBefore;
    }

    public Integer getTargetCardLevel() {
        return targetCardLevel;
    }

    public void setTargetCardLevel(Integer targetCardLevel) {
        this.targetCardLevel = targetCardLevel;
    }

    public Integer getUpgradeStatus() {
        return upgradeStatus;
    }

    public void setUpgradeStatus(Integer upgradeStatus) {
        this.upgradeStatus = upgradeStatus;
        XJZXUpgradeStatusEnum e = XJZXUpgradeStatusEnum.fromCode(upgradeStatus);
        this.upgradeStatusStr = e == null ? "" : e.getDesc();
    }

    public String getUpgradeStatusStr() {
        return upgradeStatusStr;
    }

    public void setUpgradeStatusStr(String upgradeStatusStr) {
        this.upgradeStatusStr = upgradeStatusStr;
    }

    public boolean isNewCard() {
        return isNewCard;
    }

    public void setNewCard(boolean newCard) {
        isNewCard = newCard;
        this.isNewCardStr = newCard ? "是" : "否";
    }

    public String getIsNewCardStr() {
        return isNewCardStr;
    }

    public void setIsNewCardStr(String isNewCardStr) {
        this.isNewCardStr = isNewCardStr;
    }

    public Integer getPointValue() {
        return pointValue;
    }

    public void setPointValue(Integer pointValue) {
        this.pointValue = pointValue;
    }

    public Integer getPointStatus() {
        return pointStatus;
    }

    public void setPointStatus(Integer pointStatus) {
        this.pointStatus = pointStatus;
        if (pointStatus == null) {
            this.pointStatusStr = "";
        } else {
            switch (pointStatus) {
                case 0:
                    this.pointStatusStr = "未加积分";
                    break;
                case 1:
                    this.pointStatusStr = "已加积分";
                    break;
                case 2:
                    this.pointStatusStr = "加积分失败";
                    break;
                default:
                    this.pointStatusStr = "";
                    break;
            }
        }
    }

    public String getPointStatusStr() {
        return pointStatusStr;
    }

    public void setPointStatusStr(String pointStatusStr) {
        this.pointStatusStr = pointStatusStr;
    }

    public String getPointOperateNo() {
        return pointOperateNo;
    }

    public void setPointOperateNo(String pointOperateNo) {
        this.pointOperateNo = pointOperateNo;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
        if (createTime != null) {
            this.createTimeStr = DateTimeUtil.getLocalDateTimeToStr(createTime,"");;
        }
    }

    public String getCreateTimeStr() {
        return createTimeStr;
    }

    public void setCreateTimeStr(String createTimeStr) {
        this.createTimeStr = createTimeStr;
    }
}