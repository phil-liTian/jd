package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-21
 */
@ApiModel
public class CsTicketBonusPageQueryRequest extends PageBaseRequest {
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
    @ApiModelProperty(value = "项目id")
    private Long projectId;
    /**
     * 会员卡号
     */
    @Length(max = 20)
    @ApiModelProperty(value = "会员卡号")
    private String cardNo;
    /**
     * 手机号
     */
//    @IsMobile
    @Length(max = 20)
    @ApiModelProperty(value = "手机号")
    private String mobile;
    /**
     * 起始录入时间
     */
    @ApiModelProperty(value = "起始录入时间")
    private LocalDateTime approvedTimeStart;
    /**
     * 截止录入时间
     */
    @ApiModelProperty(value = "截止录入时间")
    private LocalDateTime approvedTimeEnd;
    /**
     * 起始消费时间
     */
    @ApiModelProperty(value = "起始消费时间")
    private LocalDateTime tradeTimeStart;
    /**
     * 截止消费时间
     */
    @ApiModelProperty(value = "截止消费时间")
    private LocalDateTime tradeTimeEnd;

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

    public LocalDateTime getApprovedTimeStart() {
        return approvedTimeStart;
    }

    public void setApprovedTimeStart(LocalDateTime approvedTimeStart) {
        this.approvedTimeStart = approvedTimeStart;
    }

    public LocalDateTime getApprovedTimeEnd() {
        return approvedTimeEnd;
    }

    public void setApprovedTimeEnd(LocalDateTime approvedTimeEnd) {
        this.approvedTimeEnd = approvedTimeEnd;
    }

    public LocalDateTime getTradeTimeStart() {
        return tradeTimeStart;
    }

    public void setTradeTimeStart(LocalDateTime tradeTimeStart) {
        this.tradeTimeStart = tradeTimeStart;
    }

    public LocalDateTime getTradeTimeEnd() {
        return tradeTimeEnd;
    }

    public void setTradeTimeEnd(LocalDateTime tradeTimeEnd) {
        this.tradeTimeEnd = tradeTimeEnd;
    }
}
