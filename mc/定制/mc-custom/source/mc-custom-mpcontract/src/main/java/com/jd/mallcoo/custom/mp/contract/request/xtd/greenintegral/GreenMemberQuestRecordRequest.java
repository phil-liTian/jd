package com.jd.mallcoo.custom.mp.contract.request.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-09-07
 */
public class GreenMemberQuestRecordRequest extends BasePageRequest {
    /**
     * 自动化营销规则编号
     */
    @JsonProperty(value = "QuestId")
    private Long questId;
    /**
     * 规则名称
     */
    @JsonProperty(value = "PlanName")
    private String planName;

    /**
     * 会员卡号
     */
    @JsonProperty(value = "CardNo")
    private String cardNo;
    /**
     * 手机号
     */
    @JsonProperty(value = "Mobile")
    private String mobile;

    /**
     * 捐赠时间
     */
    @ApiModelProperty(value = "起始操作时间",name ="createTimeEnd" )
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty("CreateTimeStart")
    private LocalDateTime createTimeStart;

    /**
     * 捐赠时间
     */
    @ApiModelProperty(value = "截止操作时间",name ="createTimeEnd" )
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty("CreateTimeEnd")
    private LocalDateTime createTimeEnd;

    public Long getQuestId() {
        return questId;
    }

    public void setQuestId(Long questId) {
        this.questId = questId;
    }

    public String getPlanName() {
        return planName;
    }

    public void setPlanName(String planName) {
        this.planName = planName;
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
