package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-19
 */
public class BonusHistoryUserAuditPageQueryRequest extends PageBaseRequest {
    /**
     * 集团id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;
    /**
     * 项目id
     */
    @Min(1)
    @ApiModelProperty(value = "项目id")
    private Long projectId;
    /**
     * 会员卡号
     */
    @ApiModelProperty(value = "会员卡号")
    @Length(max = 20)
    private String cardNo;
    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号")
//    @IsMobile
    @Length(max = 20)
    private String mobile;
    /**
     * 处理状态
     */
    @ApiModelProperty(value = "处理状态，1-已通过，2-已关闭，3-已审核")
    @InList(value = {1, 2, 3})
    private Integer auditStatus;
    /**
     * 积分类型
     */
    @ApiModelProperty(value = "积分类型")
    private Integer bonusAction;
    /**
     * 起始积分时间
     */
    @ApiModelProperty(value = "起始积分时间")
    private LocalDateTime bonusTimeStart;
    /**
     * 截止积分时间
     */
    @ApiModelProperty(value = "截止积分时间")
    private LocalDateTime bonusTimeEnd;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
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

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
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
}
