package com.jd.mallcoo.crm.mp.es.entity;

import org.springframework.data.annotation.Id;
import org.springframework.data.elasticsearch.annotations.Document;
import org.springframework.data.elasticsearch.annotations.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author yuanchengman
 * @date 2023-01-05
 */
@Document(indexName = "crm_saas.grade_record")
public class ESGradeRecord {
    /**
     * 主键
     */
    @Id
    @Field(name = "id")
    private Long id;

    /**
     * 集团ID from group id
     */
    @Field("group_id")
    private Long groupId;

    /**
     * 项目ID
     */
    @Field("project_id")
    private Long projectId;

    /**
     * 会员池ID from business id
     */
    @Field("member_pool_id")
    private Long memberPoolId;

    /**
     * 升降级类型 0:未设置|1:升级|2：降级|3：保级
     */
    @Field("grade_type")
    private Integer gradeType;

    /**
     * 卡号
     */
    @Field("card_no")
    private String cardNo;

    /**
     * 用户id from user id
     */
    @Field("user_id")
    private Long userId;

    /**
     * 会员id from member id
     */
    @Field("member_id")
    private Long memberId;

    /**
     * 消费积分id
     */
    @Field("consume_bonus_id")
    private Long consumeBonusId;

    /**
     * 手机号
     */
    @Field("mobile")
    private String mobile;

    /**
     * 是否创建卡 0:否|1:是
     */
    @Field("is_create_card")
    private Integer isCreateCard;

    /**
     * 调整后卡样名称
     */
    @Field("title_after")
    private String titleAfter;

    /**
     * 调整后卡样id
     */
    @Field("card_type_after_id")
    private Long cardTypeAfterId;

    /**
     * 调整前卡样名称
     */
    @Field("title_before")
    private String titleBefore;

    /**
     * 调整前卡样id
     */
    @Field("card_type_before_id")
    private Long cardTypeBeforeId;

    /**
     * 是否手动调整 0:否|1:是
     */
    @Field("is_hand_adjustment")
    private Integer isHandAdjustment;

    /**
     * 升级后积分值
     */
    @Field("bonus")
    private BigDecimal bonus;

    /**
     * 是否属于重算记录 0:否|1:是
     */
    @Field("is_recalculate_create")
    private Integer isRecalculateCreate;

    /**
     * 是否属于无效记录 0:否|1:是
     */
    @Field("is_invalid")
    private Integer isInvalid;

    /**
     * 备注
     */
    @Field("remark")
    private String remark;

    /**
     * 升降级规则ID
     */
    @Field("grade_change_rule_id")
    private Long gradeChangeRuleId;

    /**
     * 升降级变更类型 0:未设置|1:自动升降级|2:手工调整|
     */
    @Field("grade_change_type")
    private Integer gradeChangeType;

    /**
     * 计算开始时间
     */
    @Field("start_time")
    private LocalDateTime startTime;

    /**
     * 计算结束时间
     */
    @Field("end_time")
    private LocalDateTime endTime;

    /**
     * 创建人ID
     */
    @Field("creater_id")
    private Long createrId;

    /**
     * 创建人
     */
    @Field("creater")
    private String creater;

    /**
     * 创建时间
     */
    @Field("create_time")
    private LocalDateTime createTime;

    /**
     * 更新人ID
     */
    @Field("updater_id")
    private Long updaterId;

    /**
     * 更新人
     */
    @Field("updater")
    private String updater;

    /**
     * 更新时间
     */
    @Field(value = "update_time")
    private LocalDateTime updateTime;

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:删除
     */
    @Field("biz_status")
    private Integer bizStatus;

    /**
     * 是否删除 0:否|1:是
     */
    @Field("is_delete")
    private Integer isDelete;

    /**
     * 触发升级项目ID
     */
    @Field("trigger_project_id")
    private Long triggerProjectId;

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

    public Long getConsumeBonusId() {
        return consumeBonusId;
    }

    public void setConsumeBonusId(Long consumeBonusId) {
        this.consumeBonusId = consumeBonusId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getIsCreateCard() {
        return isCreateCard;
    }

    public void setIsCreateCard(Integer isCreateCard) {
        this.isCreateCard = isCreateCard;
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

    public Integer getIsHandAdjustment() {
        return isHandAdjustment;
    }

    public void setIsHandAdjustment(Integer isHandAdjustment) {
        this.isHandAdjustment = isHandAdjustment;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public Integer getIsRecalculateCreate() {
        return isRecalculateCreate;
    }

    public void setIsRecalculateCreate(Integer isRecalculateCreate) {
        this.isRecalculateCreate = isRecalculateCreate;
    }

    public Integer getIsInvalid() {
        return isInvalid;
    }

    public void setIsInvalid(Integer isInvalid) {
        this.isInvalid = isInvalid;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public Long getGradeChangeRuleId() {
        return gradeChangeRuleId;
    }

    public void setGradeChangeRuleId(Long gradeChangeRuleId) {
        this.gradeChangeRuleId = gradeChangeRuleId;
    }

    public Integer getGradeChangeType() {
        return gradeChangeType;
    }

    public void setGradeChangeType(Integer gradeChangeType) {
        this.gradeChangeType = gradeChangeType;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public Long getCreaterId() {
        return createrId;
    }

    public void setCreaterId(Long createrId) {
        this.createrId = createrId;
    }

    public String getCreater() {
        return creater;
    }

    public void setCreater(String creater) {
        this.creater = creater;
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

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public Integer getIsDelete() {
        return isDelete;
    }

    public void setIsDelete(Integer isDelete) {
        this.isDelete = isDelete;
    }

    public Long getTriggerProjectId() {
        return triggerProjectId;
    }

    public void setTriggerProjectId(Long triggerProjectId) {
        this.triggerProjectId = triggerProjectId;
    }
}
