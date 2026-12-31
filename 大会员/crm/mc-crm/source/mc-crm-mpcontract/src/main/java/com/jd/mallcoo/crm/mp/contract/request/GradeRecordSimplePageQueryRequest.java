package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

/**
 * 等级变更记录分页查询参数
 *
 * @author YUANCENGMAN
 * @date 2020-09-14
 */
@ApiModel("等级变更记录分页查询参数")
public class GradeRecordSimplePageQueryRequest extends PageBaseRequest {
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
    @ApiModelProperty(value = "项目id", required = true)
    private Long projectId;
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
     * 会员池id
     */
    @Min(1)
    @ApiModelProperty(value = "会员池id")
    private Long memberPoolId;
    /**
     * 等级变更类型
     */
    @InList(value = {0, 1, 2})
    @ApiModelProperty(value = "等级变更类型，0-未设置，1-自动升降级，2-手动调整")
    private Integer gradeChangeType;

    /**
     * 起始等级变更时间
     */
    @ApiModelProperty(value = "起始等级变更时间")
    private LocalDateTime createTimeStart;

    /**
     * 截止等级变更时间
     */
    @ApiModelProperty(value = "截止等级变更时间")
    private LocalDateTime createTimeEnd;

    /**
     * 会员卡号
     */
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
     * 变更后等级id
     */
    @Min(1)
    @ApiModelProperty(value = "变更后等级id")
    private Long cardTypeAfterId;

    /**
     * 变更前等级id
     */
    @Min(1)
    @ApiModelProperty(value = "变更前等级id")
    private Long cardTypeBeforeId;

    /**
     * 升降级类型 1:升级|2：降级
     */
    @ApiModelProperty(value = "升降级类型 1:升级|2：降级")
    private Integer gradeType;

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

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public Integer getGradeChangeType() {
        return gradeChangeType;
    }

    public void setGradeChangeType(Integer gradeChangeType) {
        this.gradeChangeType = gradeChangeType;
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

    public Long getCardTypeAfterId() {
        return cardTypeAfterId;
    }

    public void setCardTypeAfterId(Long cardTypeAfterId) {
        this.cardTypeAfterId = cardTypeAfterId;
    }

    public Long getCardTypeBeforeId() {
        return cardTypeBeforeId;
    }

    public void setCardTypeBeforeId(Long cardTypeBeforeId) {
        this.cardTypeBeforeId = cardTypeBeforeId;
    }

    public Integer getGradeType() {
        return gradeType;
    }

    public void setGradeType(Integer gradeType) {
        this.gradeType = gradeType;
    }
}
