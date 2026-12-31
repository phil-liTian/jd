package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.json.MallCardDeRemindRuleSetting;
import com.jd.mallcoo.crm.pojo.json.MallCardUpRemindRuleSetting;
import com.jd.mallcoo.crm.pojo.typehandles.MallCardDeRemindRuleSettingHandler;
import com.jd.mallcoo.crm.pojo.typehandles.MallCardUpRemindRuleSettingTypeHandler;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.List;

/**
 * <p>
 * 升降级预提醒设置
 * </p>
 *
 * @author zzc
 * @since 2020-09-09
 * 查询索引：member_pool_id
 */
@TableName(value = "member_upde_remind_setting", autoResultMap = true)
public class MemberUpdeRemindSetting implements Serializable {
    public MemberUpdeRemindSetting() {
        this.setDeRemindSwitch(0);
        this.setUpRemindSwitch(0);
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
     * 会员池ID
     */
    @TableField("member_pool_id")
    private Long memberPoolId;

    /**
     * 升级提醒开关 0:否|1:是
     */
    @TableField("up_remind_switch")
    private Integer upRemindSwitch;

    /**
     * 降级提醒开关 0:否|1:是
     */
    @TableField("de_remind_switch")
    private Integer deRemindSwitch;

    /**
     * 升级预提醒规则设置集合
     */
    @TableField(value = "up_remind_rule_list", typeHandler = MallCardUpRemindRuleSettingTypeHandler.class)
    private List<MallCardUpRemindRuleSetting> upRemindRuleList;

    /**
     * 降级预提醒规则设置集合
     */
    @TableField(value = "de_remind_rule_list", typeHandler = MallCardDeRemindRuleSettingHandler.class)
    private List<MallCardDeRemindRuleSetting> deRemindRuleList;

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

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public Integer getUpRemindSwitch() {
        return upRemindSwitch;
    }

    public void setUpRemindSwitch(Integer upRemindSwitch) {
        this.upRemindSwitch = upRemindSwitch;
    }

    public Integer getDeRemindSwitch() {
        return deRemindSwitch;
    }

    public void setDeRemindSwitch(Integer deRemindSwitch) {
        this.deRemindSwitch = deRemindSwitch;
    }

    public List<MallCardUpRemindRuleSetting> getUpRemindRuleList() {
        return upRemindRuleList;
    }

    public void setUpRemindRuleList(List<MallCardUpRemindRuleSetting> upRemindRuleList) {
        this.upRemindRuleList = upRemindRuleList;
    }

    public List<MallCardDeRemindRuleSetting> getDeRemindRuleList() {
        return deRemindRuleList;
    }

    public void setDeRemindRuleList(List<MallCardDeRemindRuleSetting> deRemindRuleList) {
        this.deRemindRuleList = deRemindRuleList;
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

    @Override
    public String toString() {
        return "MemberUpdeRemindSetting{" +
                "id=" + id +
                ", groupId=" + groupId +
                ", memberPoolId=" + memberPoolId +
                ", upRemindSwitch=" + upRemindSwitch +
                ", deRemindSwitch=" + deRemindSwitch +
                ", upRemindRuleList=" + upRemindRuleList +
                ", deRemindRuleList=" + deRemindRuleList +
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
