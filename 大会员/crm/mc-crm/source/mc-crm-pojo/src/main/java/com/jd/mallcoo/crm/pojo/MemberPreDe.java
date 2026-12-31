package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.json.MallCardPreDeDetail;
import com.jd.mallcoo.crm.pojo.json.MallCardPreRelegation;
import com.jd.mallcoo.crm.pojo.typehandles.MemberPreDeDetailTypeHandler;
import com.jd.mallcoo.crm.pojo.typehandles.MemberPreRelegationTypeHandler;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * <p>
 * 预降级记录
 * </p>
 *
 * @author zzc
 * @since 2020-09-09
 * 查询索引：group_id + biz_status + mobile
 *         group_id + biz_status + card_no
 */
@TableName(value = "member_pre_de",autoResultMap = true)
public class MemberPreDe implements Serializable {

    public MemberPreDe() {
        this.setUpdateTime(LocalDateTime.now());
        this.setUpdateTime(LocalDateTime.now());
        this.setBizStatus(BizStatusEnum.NORMAL.getCode());
        this.setIsDelete(0);
    }

    private static final long serialVersionUID = 1L;

    /**
     * 主键
     */
    @TableId(value = "id", type = IdType.AUTO)
    private Long id;

    /**
     * 集团ID from group id
     */
    @TableField("group_id")
    private Long groupId;

    /**
     * 项目ID from project id
     */
    @TableField("project_id")
    private Long projectId;

    /**
     * 会员池ID
     */
    @TableField("member_pool_id")
    private Long memberPoolId;

    /**
     * 用户ID from user id
     */
    @TableField("user_id")
    private Long userId;

    /**
     * 商场名称
     */
    @TableField("project_name")
    private String projectName;

    /**
     * 会员卡ID
     */
    @TableField("member_id")
    private Long memberId;

    /**
     * 会员卡号
     */
    @TableField("card_no")
    private String cardNo;

    /**
     * 手机号
     */
    @TableField("mobile")
    private String mobile;

    /**
     * 计算开始时间
     */
    @TableField("start_time")
    private LocalDateTime startTime;

    /**
     * 计算结束时间
     */
    @TableField("end_time")
    private LocalDateTime endTime;

    /**
     * 计算执行时间
     */
    @TableField("run_time")
    private LocalDateTime runTime;

    /**
     * 调整前等级
     */
    @TableField("card_type_before_id")
    private Long cardTypeBeforeId;

    /**
     * 调整前等级Level
     */
    @TableField("card_type_before_level")
    private Integer cardTypeBeforeLevel;

    /**
     * 调整前等级名称
     */
    @TableField("title_before")
    private String titleBefore;

    /**
     * 目标等级
     */
    @TableField("card_type_after_id")
    private Long cardTypeAfterId;

    /**
     * 目标等级 Level
     */
    @TableField("card_type_after_level")
    private Integer cardTypeAfterLevel;

    /**
     * 目标等级名称
     */
    @TableField("title_after")
    private String titleAfter;

    /**
     * 是否降级 0:否|1:是
     */
    @TableField("is_de")
    private Integer isDe;

    /**
     * 降级预计算周期详情
     */
    @TableField(value = "pre_de_detail_list", typeHandler = MemberPreDeDetailTypeHandler.class)
    private List<MallCardPreDeDetail> preDeDetailList;

    /**
     * 降级描述
     */
    @TableField("biz_remark")
    private String bizRemark;

    /**
     * 是否有保级记录 0:否|1:是
     */
    @TableField("is_relegation")
    private Integer isRelegation;

    /**
     * 降级规则ID
     */
    @TableField("grade_change_rule_id")
    private Long gradeChangeRuleId;

    /**
     * 升降级数值
     */
    @TableField("condition_value")
    private BigDecimal conditionValue;

    /**
     * 当前会员升降级数值
     */
    @TableField("current_condition_value")
    private BigDecimal currentConditionValue;

    /**
     * 降级条件 0:未设置|1:积分小于|2:金额小于|3:消费次数小于|4:消费积分小于|
     */
    @TableField("de_grade_condition")
    private Integer deGradeCondition;

    /**
     * 预保级记录List
     */
    @TableField(value = "pre_relegation_list", typeHandler = MemberPreRelegationTypeHandler.class)
    private List<MallCardPreRelegation> preRelegationList;

    /**
     * 创建人ID
     */
    @TableField("creater_id")
    private Long createrId;

    /**
     * 创建人
     */
    @TableField("creater")
    private String creater;

    /**
     * 创建时间
     */
    @TableField("create_time")
    private LocalDateTime createTime;

    /**
     * 更新人ID
     */
    @TableField("updater_id")
    private Long updaterId;

    /**
     * 更新人
     */
    @TableField("updater")
    private String updater;

    /**
     * 更新时间
     */
    @TableField(value = "update_time", updateStrategy = FieldStrategy.NEVER)
    private LocalDateTime updateTime;

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除
     */
    @TableField("biz_status")
    private Integer bizStatus;

    /**
     * 是否删除 0:否|1:是
     */
    @TableField("is_delete")
    private Integer isDelete;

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

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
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

    public LocalDateTime getRunTime() {
        return runTime;
    }

    public void setRunTime(LocalDateTime runTime) {
        this.runTime = runTime;
    }

    public Long getCardTypeBeforeId() {
        return cardTypeBeforeId;
    }

    public void setCardTypeBeforeId(Long cardTypeBeforeId) {
        this.cardTypeBeforeId = cardTypeBeforeId;
    }

    public Integer getCardTypeBeforeLevel() {
        return cardTypeBeforeLevel;
    }

    public void setCardTypeBeforeLevel(Integer cardTypeBeforeLevel) {
        this.cardTypeBeforeLevel = cardTypeBeforeLevel;
    }

    public String getTitleBefore() {
        return titleBefore;
    }

    public void setTitleBefore(String titleBefore) {
        this.titleBefore = titleBefore;
    }

    public Long getCardTypeAfterId() {
        return cardTypeAfterId;
    }

    public void setCardTypeAfterId(Long cardTypeAfterId) {
        this.cardTypeAfterId = cardTypeAfterId;
    }

    public Integer getCardTypeAfterLevel() {
        return cardTypeAfterLevel;
    }

    public void setCardTypeAfterLevel(Integer cardTypeAfterLevel) {
        this.cardTypeAfterLevel = cardTypeAfterLevel;
    }

    public String getTitleAfter() {
        return titleAfter;
    }

    public void setTitleAfter(String titleAfter) {
        this.titleAfter = titleAfter;
    }

    public Integer getIsDe() {
        return isDe;
    }

    public void setIsDe(Integer isDe) {
        this.isDe = isDe;
    }

    public String getBizRemark() {
        return bizRemark;
    }

    public void setBizRemark(String bizRemark) {
        this.bizRemark = bizRemark;
    }

    public Integer getIsRelegation() {
        return isRelegation;
    }

    public void setIsRelegation(Integer isRelegation) {
        this.isRelegation = isRelegation;
    }

    public Long getGradeChangeRuleId() {
        return gradeChangeRuleId;
    }

    public void setGradeChangeRuleId(Long gradeChangeRuleId) {
        this.gradeChangeRuleId = gradeChangeRuleId;
    }

    public BigDecimal getConditionValue() {
        return conditionValue;
    }

    public void setConditionValue(BigDecimal conditionValue) {
        this.conditionValue = conditionValue;
    }

    public BigDecimal getCurrentConditionValue() {
        return currentConditionValue;
    }

    public void setCurrentConditionValue(BigDecimal currentConditionValue) {
        this.currentConditionValue = currentConditionValue;
    }

    public Integer getDeGradeCondition() {
        return deGradeCondition;
    }

    public void setDeGradeCondition(Integer deGradeCondition) {
        this.deGradeCondition = deGradeCondition;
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

    public List<MallCardPreRelegation> getPreRelegationList() {
        return preRelegationList;
    }

    public void setPreRelegationList(List<MallCardPreRelegation> preRelegationList) {
        this.preRelegationList = preRelegationList;
    }

    public List<MallCardPreDeDetail> getPreDeDetailList() {
        return preDeDetailList;
    }

    public void setPreDeDetailList(List<MallCardPreDeDetail> preDeDetailList) {
        this.preDeDetailList = preDeDetailList;
    }

    @Override
    public String toString() {
        return "MemberPreDe{" +
                "id=" + id +
                ", groupId=" + groupId +
                ", projectId=" + projectId +
                ", memberPoolId=" + memberPoolId +
                ", userId=" + userId +
                ", projectName=" + projectName +
                ", memberId=" + memberId +
                ", cardNo=" + cardNo +
                ", mobile=" + mobile +
                ", startTime=" + startTime +
                ", endTime=" + endTime +
                ", runTime=" + runTime +
                ", cardTypeBeforeId=" + cardTypeBeforeId +
                ", cardTypeBeforeLevel=" + cardTypeBeforeLevel +
                ", titleBefore=" + titleBefore +
                ", cardTypeAfterId=" + cardTypeAfterId +
                ", cardTypeAfterLevel=" + cardTypeAfterLevel +
                ", titleAfter=" + titleAfter +
                ", isDe=" + isDe +
                ", preDeDetailList=" + preDeDetailList +
                ", bizRemark=" + bizRemark +
                ", isRelegation=" + isRelegation +
                ", gradeChangeRuleId=" + gradeChangeRuleId +
                ", conditionValue=" + conditionValue +
                ", currentConditionValue=" + currentConditionValue +
                ", deGradeCondition=" + deGradeCondition +
                ", preRelegationList=" + preRelegationList +
                ", createrId=" + createrId +
                ", creater=" + creater +
                ", createTime=" + createTime +
                ", updaterId=" + updaterId +
                ", updater=" + updater +
                ", updateTime=" + updateTime +
                ", bizStatus=" + bizStatus +
                ", isDelete=" + isDelete +
                "}";
    }
}
