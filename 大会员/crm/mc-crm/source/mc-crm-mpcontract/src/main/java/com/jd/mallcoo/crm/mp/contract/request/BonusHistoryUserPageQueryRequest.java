package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

/**
 * 积分变更记录分页查询参数
 *
 * @author YUANCHENGMAN
 * @date 2020-09-15
 */
@ApiModel("积分变更记录分页查询参数")
public class BonusHistoryUserPageQueryRequest extends PageBaseRequest {
    /**
     * 集团id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;
    /**
     * 用户id
     */
    @Min(1)
    @ApiModelProperty(value = "用户id")
    private Long userId;
    /**
     * 会员id
     */
    @Min(1)
    @ApiModelProperty(value = "会员id")
    private Long memberId;
    /**
     * 项目id
     */
    @Min(1)
    @ApiModelProperty(value = "项目id")
    private Long projectId;
    /**
     * 积分池id
     */
    @Min(1)
    @ApiModelProperty(value = "积分池id")
    private Long bonusPoolId;
    /**
     * 积分类型
     */
    @ApiModelProperty(value = "积分类型")
    private Integer bonusAction;
    /**
     * 起始积分变更时间
     */
    @ApiModelProperty(value = "起始积分变更时间")
    private LocalDateTime bonusTimeStart;
    /**
     * 截止积分变更时间
     */
    @ApiModelProperty(value = "截止积分变更时间")
    private LocalDateTime bonusTimeEnd;
    /**
     * 手机号
     */
//    @IsMobile
    @Length(max = 20)
    @ApiModelProperty(value = "手机号")
    private String mobile;
    /**
     * 会员卡号
     */
    @Length(max = 20)
    @ApiModelProperty(value = "会员卡号，不超过20个字符")
    private String cardNo;
    /**
     * 积分状态 1：正常，2：已作废，3：异常已通过，4：异常已关闭，5：异常待处理
     */
    @ApiModelProperty(value = "积分状态 1：正常，2：已作废，3：异常已通过，4：异常已关闭，5：异常待处理")
    private Integer status;

    /**
     * 起始创建时间
     */
    @ApiModelProperty(value = "起始创建时间")
    private LocalDateTime createTimeStart;

    /**
     * 截止创建时间
     */
    @ApiModelProperty(value = "截止创建时间")
    private LocalDateTime createTimeEnd;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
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

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public Integer getBonusAction() {
        return bonusAction;
    }

    public void setBonusAction(Integer bonusAction) {
        this.bonusAction = bonusAction;
    }

    public LocalDateTime getBonusTimeStart() {
        return bonusTimeStart;
    }

    public void setBonusTimeStart(LocalDateTime bonusTimeStart) {
        this.bonusTimeStart = bonusTimeStart;
    }

    public LocalDateTime getBonusTimeEnd() {
        return bonusTimeEnd;
    }

    public void setBonusTimeEnd(LocalDateTime bonusTimeEnd) {
        this.bonusTimeEnd = bonusTimeEnd;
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

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public LocalDateTime getCreateTimeStart() {
        return createTimeStart;
    }

    public void setCreateTimeStart(LocalDateTime createTimeStart) {
        this.createTimeStart = createTimeStart;
    }

    public LocalDateTime getCreateTimeEnd() {
        return createTimeEnd;
    }

    public void setCreateTimeEnd(LocalDateTime createTimeEnd) {
        this.createTimeEnd = createTimeEnd;
    }
}
