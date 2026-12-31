package com.jd.mallcoo.crm.mp.contract.response.dto;

import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.enums.BonusActionEnum;
import com.jd.mallcoo.crm.enums.SensitiveTypeEnum;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 积分变更记录返回信息
 *
 * @author YUANCHENGMAN
 * @date 2020-09-15
 */
@ApiModel("积分变更记录返回信息")
public class BonusHistoryUserWrapperDTO extends DTOBase {
    /**
     * 集团ID from group id
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 积分池ID
     */
    @ApiModelProperty(value = "积分池ID")
    private Long bonusPoolId;

    /**
     * 项目ID from project id
     */
    @ApiModelProperty(value = "项目ID")
    private Long projectId;

    /**
     * 积分清零明细列表
     */
    private List<BonusClearDetailsSimpleDTO> bonusClearDetailsList;

    /**
     * 用户ID from user id
     */
    @ApiModelProperty(value = "用户ID")
    private Long userId;

    /**
     * 会员ID
     */
    @ApiModelProperty(value = "会员ID")
    private Long memberId;

    /**
     * 会员卡号
     */
    @ApiModelProperty(value = "会员卡号")
    private String cardNo;

    /**
     * 用户手机号
     */
    @ApiModelProperty(value = "用户手机号")
    @Desensitized(SensitiveTypeEnum.MOBILE_PHONE)
    private String mobile;

    /**
     * 积分时间
     */
    @ApiModelProperty(value = "积分时间")
    private LocalDateTime bonusTime;

    /**
     * 积分动作
     */
    @ApiModelProperty(value = "积分动作")
    private Integer bonusAction;

    /**
     * 动作名称
     */
    @ApiModelProperty(value = "动作名称")
    private String actionName;

    /**
     * 变更积分
     */
    @ApiModelProperty(value = "变更积分")
    private BigDecimal bonus;

    /**
     * 实际积分
     */
    @ApiModelProperty(value = "实际积分")
    private BigDecimal realBonus;

    /**
     * 审核状态 0:未设置|1:已通过|2:已关闭|3:待审核|
     */
    @ApiModelProperty(value = "审核状态 0:未设置|1:已通过|2:已关闭|3:待审核")
    private Integer auditStatus;

    /**
     * 描述
     */
    @ApiModelProperty(value = "描述")
    private String bhuDesc;

    /**
     * 项目名称
     */
    @ApiModelProperty(value = "项目名称")
    private String projectName;

    /**
     * 积分池名称
     */
    @ApiModelProperty(value = "积分池名称")
    private String bonusPoolName;

    /**
     * 消费积分作废状态 0:未设置，1：正常，2：废弃
     */
    @ApiModelProperty("消费积分作废状态 0:未设置，1：正常，2：废弃")
    private Integer discardStatus;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public List<BonusClearDetailsSimpleDTO> getBonusClearDetailsList() {
        return bonusClearDetailsList;
    }

    public void setBonusClearDetailsList(List<BonusClearDetailsSimpleDTO> bonusClearDetailsList) {
        this.bonusClearDetailsList = bonusClearDetailsList;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getMemberId() {
        return memberId;
    }

    public void setMemberId(Long memberId) {
        this.memberId = memberId;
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

    public LocalDateTime getBonusTime() {
        return bonusTime;
    }

    public void setBonusTime(LocalDateTime bonusTime) {
        this.bonusTime = bonusTime;
    }

    public String getBonusActionDesc() {
        try {
            return BonusActionEnum.getEnum(this.getBonusAction()).getDesc();
        } catch (Exception e) {
            return "";
        }
    }

    public Integer getBonusAction() {
        return bonusAction;
    }

    public void setBonusAction(Integer bonusAction) {
        this.bonusAction = bonusAction;
    }

    public String getActionName() {
        return actionName;
    }

    public void setActionName(String actionName) {
        this.actionName = actionName;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public BigDecimal getRealBonus() {
        return realBonus;
    }

    public void setRealBonus(BigDecimal realBonus) {
        this.realBonus = realBonus;
    }

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }

    public String getBhuDesc() {
        return bhuDesc;
    }

    public void setBhuDesc(String bhuDesc) {
        this.bhuDesc = bhuDesc;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public String getBonusPoolName() {
        return bonusPoolName;
    }

    public void setBonusPoolName(String bonusPoolName) {
        this.bonusPoolName = bonusPoolName;
    }

    public Integer getDiscardStatus() {
        return discardStatus;
    }

    public void setDiscardStatus(Integer discardStatus) {
        this.discardStatus = discardStatus;
    }
}
