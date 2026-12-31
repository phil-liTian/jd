package com.jd.mallcoo.crm.mp.contract.response.dto;

import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.enums.SensitiveTypeEnum;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * 等级变更记录列表类
 *
 * @author YUANCHENGMAN
 * @date 2020-09-14
 */
@ApiModel("等级变更记录列表类")
public class GradeRecordSimpleDTO {
    /**
     * 主键
     */
    @ApiModelProperty(value = "主键")
    private Long id;

    /**
     * 集团ID from group id
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 项目ID
     */
    @ApiModelProperty(value = "项目ID")
    private Long projectId;

    /**
     * 会员池ID from business id
     */
    @ApiModelProperty(value = "会员池ID")
    private Long memberPoolId;

    /**
     * 会员池名称
     */
    @ApiModelProperty(value = "会员池名称")
    private String memberPoolName;

    /**
     * 升降级类型 0:未设置|1:升级|2：降级
     */
    @ApiModelProperty(value = "升降级类型 0:未设置|1:升级|2：降级")
    private Integer gradeType;

    /**
     * 卡号
     */
    @ApiModelProperty(value = "卡号")
    private String cardNo;

    /**
     * 用户id from user id
     */
    @ApiModelProperty(value = "用户id")
    private Long userId;

    /**
     * 会员id from member id
     */
    @ApiModelProperty(value = "会员id")
    private Long memberId;

    /**
     * 手机号
     */
    @ApiModelProperty("手机号")
    @Desensitized(SensitiveTypeEnum.MOBILE_PHONE)
    private String mobile;

    /**
     * 调整后卡样名称
     */
    @ApiModelProperty(value = "调整后卡样名称")
    private String titleAfter;

    /**
     * 调整后卡样id
     */
    @ApiModelProperty(value = "调整后卡样id")
    private Long cardTypeAfterId;

    /**
     * 调整前卡样名称
     */
    @ApiModelProperty(value = "调整前卡样名称")
    private String titleBefore;

    /**
     * 调整前卡样id
     */
    @ApiModelProperty(value = "调整前卡样id")
    private Long cardTypeBeforeId;

    /**
     * 备注
     */
    @ApiModelProperty(value = "备注")
    private String remark;

    /**
     * 升降级变更类型 0:未设置|1:自动升降级|2:手工调整
     */
    @ApiModelProperty(value = "升降级变更类型 0:未设置|1:自动升降级|2:手工调整")
    private Integer gradeChangeType;

    /**
     * 创建时间
     */
    @ApiModelProperty(value = "创建时间")
    private LocalDateTime createTime;

    /**
     * 更新人ID
     */
    @ApiModelProperty(value = "更新人ID")
    private Long updaterId;

    /**
     * 更新人
     */
    @ApiModelProperty(value = "更新人")
    private String updater;

    /**
     * 更新时间
     */
    @ApiModelProperty(value = "更新时间")
    private LocalDateTime updateTime;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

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

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public String getMemberPoolName() {
        return memberPoolName;
    }

    public void setMemberPoolName(String memberPoolName) {
        this.memberPoolName = memberPoolName;
    }

    public Integer getGradeType() {
        return gradeType;
    }

    public void setGradeType(Integer gradeType) {
        this.gradeType = gradeType;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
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

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getTitleAfter() {
        return titleAfter;
    }

    public void setTitleAfter(String titleAfter) {
        this.titleAfter = titleAfter;
    }

    public Long getCardTypeAfterId() {
        return cardTypeAfterId;
    }

    public void setCardTypeAfterId(Long cardTypeAfterId) {
        this.cardTypeAfterId = cardTypeAfterId;
    }

    public String getTitleBefore() {
        return titleBefore;
    }

    public void setTitleBefore(String titleBefore) {
        this.titleBefore = titleBefore;
    }

    public Long getCardTypeBeforeId() {
        return cardTypeBeforeId;
    }

    public void setCardTypeBeforeId(Long cardTypeBeforeId) {
        this.cardTypeBeforeId = cardTypeBeforeId;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public Integer getGradeChangeType() {
        return gradeChangeType;
    }

    public void setGradeChangeType(Integer gradeChangeType) {
        this.gradeChangeType = gradeChangeType;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Long getUpdaterId() {
        return updaterId;
    }

    public void setUpdaterId(Long updaterId) {
        this.updaterId = updaterId;
    }

    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
}
