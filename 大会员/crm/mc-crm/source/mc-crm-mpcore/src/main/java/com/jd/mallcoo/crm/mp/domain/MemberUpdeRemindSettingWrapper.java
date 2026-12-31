package com.jd.mallcoo.crm.mp.domain;

import com.jd.mallcoo.crm.pojo.json.MallCardDeRemindRuleSetting;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-15
 */
public class MemberUpdeRemindSettingWrapper {
    /**
     * 主键
     */
    private Long id;

    /**
     * 集团ID from group id
     */
    private Long groupId;

    /**
     * 会员池ID
     */
    private Long memberPoolId;

    /**
     * 升级提醒开关 0:否|1:是
     */
    private Integer upRemindSwitch;

    /**
     * 降级提醒开关 0:否|1:是
     */
    private Integer deRemindSwitch;

    /**
     * 升级预提醒规则设置集合
     */
    private List<MallCardUpRemindRuleSettingWrapper> upRemindRuleList;

    /**
     * 降级预提醒规则设置集合
     */
    private List<MallCardDeRemindRuleSetting> deRemindRuleList;

    /**
     * 创建人ID
     */
    private Long createrId;

    /**
     * 创建人
     */
    private String creater;

    /**
     * 创建时间
     */
    private LocalDateTime createTime;

    /**
     * 更新人ID
     */
    private Long updaterId;

    /**
     * 更新人
     */
    private String updater;

    /**
     * 更新时间
     */
    private LocalDateTime updateTime;

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除
     */
    private Integer bizStatus;

    /**
     * 是否删除 0:否|1:是
     */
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

    public List<MallCardUpRemindRuleSettingWrapper> getUpRemindRuleList() {
        return upRemindRuleList;
    }

    public void setUpRemindRuleList(List<MallCardUpRemindRuleSettingWrapper> upRemindRuleList) {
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
}
