package com.jdd.mallcoo.crm.risk.control.entity;

import com.baomidou.mybatisplus.annotation.*;
import com.jdd.mallcoo.crm.risk.control.entity.typehandler.ListIntegerTypeHandler;
import com.jdd.mallcoo.crm.risk.control.enums.RiskBonusHandleTypeEnum;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * <p>
 * 风控基础设置 风控基础设置，只跟集团层关联
 * </p>
 *
 * @author zzc
 * @since 2020-12-01
 */
@TableName(value = "risk_setting", autoResultMap = true)
public class RiskSetting implements Serializable {

    private static final long serialVersionUID = 1L;

    public RiskSetting() {
        bonusLimitSetting = RiskBonusHandleTypeEnum.ZERO.getCode();
        bonusRiskSetting = RiskBonusHandleTypeEnum.TO_AUDIT.getCode();
        blackRuleList = new ArrayList<>();
        blackRefuseRuleList = new ArrayList<>();
        whiteRuleList = new ArrayList<>();
        projectAloneSetting = 1;
        consBonusLimitSetting = 0;
        projectAddSubRules = 1;

    }

    /**
     * 主键
     */
    @TableId(value = "id", type = IdType.AUTO)
    private Long id;

    /**
     * 集团ID
     */
    @TableField("group_id")
    private Long groupId;

    /**
     * 超上限积分处理方式 0：未配置，1：消费积0分 其他驳回，2：进审核列表
     */
    @TableField("bonus_limit_setting")
    private Integer bonusLimitSetting;

    /**
     * 异常积分处理方式 0：未配置，1：消费积0分 其他驳回，2：进审核列表
     */
    @TableField("bonus_risk_setting")
    private Integer bonusRiskSetting;

    /**
     * 黑名单限制规则 0：未设置，1：禁止开卡，2：禁止增加积分（消费），3：禁止增加积分（其他），4：禁止使用积分，5：积分需要审核
     */
    @TableField(value = "black_rule_list", typeHandler = ListIntegerTypeHandler.class)
    private List<Integer> blackRuleList;

    /**
     * 黑名单用户直接驳回规则 0：未设置，1：异常积分规则&积分上限规则
     */
    @TableField(value = "black_refuse_rule_list", typeHandler = ListIntegerTypeHandler.class)
    private List<Integer> blackRefuseRuleList;

    /**
     * 白名单不受限规则 0：未设置，1：异常积分规则&积分上限规则，2：异常用户规则
     */
    @TableField(value = "white_rule_list", typeHandler = ListIntegerTypeHandler.class)
    private List<Integer> whiteRuleList;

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

    /**
     * 项目ID
     */
    @TableField("project_id")
    private Long projectId;


    /**
     * 允许项目使用独立配置/使用项目独立配置：1代表是，0代表否
     */
    @TableField("project_alone_setting")
    private Integer projectAloneSetting;

    /**
     * 消费积分超上限条件设置-以优先级最高的规则中积分额度上限进行剩余积分额度赋分：1代表是，0代表否
     */
    @TableField("cons_bonus_limit_setting")
    private Integer consBonusLimitSetting;

    /**
     * 允许项目添加限制子规则：1代表是，0代表否
     */
    @TableField("project_add_sub_rules")
    private Integer projectAddSubRules;

    public Integer getProjectAddSubRules() {
        return projectAddSubRules;
    }

    public void setProjectAddSubRules(Integer projectAddSubRules) {
        this.projectAddSubRules = projectAddSubRules;
    }

    public Integer getConsBonusLimitSetting() {
        return consBonusLimitSetting;
    }

    public void setConsBonusLimitSetting(Integer consBonusLimitSetting) {
        this.consBonusLimitSetting = consBonusLimitSetting;
    }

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

    public Integer getBonusLimitSetting() {
        return bonusLimitSetting;
    }

    public void setBonusLimitSetting(Integer bonusLimitSetting) {
        this.bonusLimitSetting = bonusLimitSetting;
    }

    public Integer getBonusRiskSetting() {
        return bonusRiskSetting;
    }

    public void setBonusRiskSetting(Integer bonusRiskSetting) {
        this.bonusRiskSetting = bonusRiskSetting;
    }

    public List<Integer> getBlackRuleList() {
        return blackRuleList;
    }

    public void setBlackRuleList(List<Integer> blackRuleList) {
        this.blackRuleList = blackRuleList;
    }

    public List<Integer> getBlackRefuseRuleList() {
        return blackRefuseRuleList;
    }

    public void setBlackRefuseRuleList(List<Integer> blackRefuseRuleList) {
        this.blackRefuseRuleList = blackRefuseRuleList;
    }

    public List<Integer> getWhiteRuleList() {
        return whiteRuleList;
    }

    public void setWhiteRuleList(List<Integer> whiteRuleList) {
        this.whiteRuleList = whiteRuleList;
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

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Integer getProjectAloneSetting() {
        return projectAloneSetting;
    }

    public void setProjectAloneSetting(Integer projectAloneSetting) {
        this.projectAloneSetting = projectAloneSetting;
    }

    @Override
    public String toString() {
        return "RiskSetting{" +
                "id=" + id +
                ", groupId=" + groupId +
                ", bonusLimitSetting=" + bonusLimitSetting +
                ", bonusRiskSetting=" + bonusRiskSetting +
                ", blackRule=" + blackRuleList +
                ", blackRefuseRule=" + blackRefuseRuleList +
                ", whiteRule=" + whiteRuleList +
                ", createrId=" + createrId +
                ", creater=" + creater +
                ", createTime=" + createTime +
                ", updaterId=" + updaterId +
                ", updater=" + updater +
                ", updateTime=" + updateTime +
                ", bizStatus=" + bizStatus +
                ", isDelete=" + isDelete +
                ", projectId=" + projectId +
                ", projectAloneSetting=" + projectAloneSetting +
                ", projectAddSubRules=" + projectAddSubRules +
                "}";
    }
}
