package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;
import com.jd.mallcoo.crm.pojo.typehandles.ListIntegerTypeHandle;
import com.jd.mallcoo.crm.pojo.typehandles.ListStringTypeHandle;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 会员客服台配置
 */
@TableName(value = "member_ser_conf", autoResultMap = true)
public class MemberServiceDeskConfig implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * ID
     */
    @TableId(value = "id", type = IdType.AUTO)
    private Long id;

    /**
     * 集团id
     */
    @TableField(value = "group_id")
    private Long groupId;

    /**
     * 项目ID
     */
    @TableField(value = "project_id")
    private Long projectId;

    /**
     * 可见用户资料管理（选中字段才会展示在会员客服台的用户信息栏）
     *
     */
    @TableField(value = "vis_field", typeHandler = ListStringTypeHandle.class)
    private List<String> visibleFieldsList;

    /**
     * 脱敏可见用户资料管理（同时选中为可见与脱敏可见的，统一按脱敏可见处理）
     *
     */
    @TableField(value = "sens_field", typeHandler = ListStringTypeHandle.class)
    private List<String> sensitiveFieldsList;

    /**
     * 支持查看用户消费积分记录
     */
    @TableField("can_view_con")
    private Integer canViewConsume;

    //region 操作台管理

    /**
     * 客服台可操作  MSDCanOperateActionEnum
     */
    @TableField(value = "op", typeHandler = ListIntegerTypeHandle.class)
    private List<Integer> operateList;

    /**
     * 客服台可跳转业务操作  MSDCanJumpActionEnum
     */
    @TableField(value = "jump", typeHandler = ListIntegerTypeHandle.class)
    private List<Integer> jumpList;

    //endregion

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
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:删除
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

    public List<String> getVisibleFieldsList() {
        return visibleFieldsList;
    }

    public void setVisibleFieldsList(List<String> visibleFieldsList) {
        this.visibleFieldsList = visibleFieldsList;
    }

    public List<String> getSensitiveFieldsList() {
        return sensitiveFieldsList;
    }

    public void setSensitiveFieldsList(List<String> sensitiveFieldsList) {
        this.sensitiveFieldsList = sensitiveFieldsList;
    }

    public Integer getCanViewConsume() {
        return canViewConsume;
    }

    public void setCanViewConsume(Integer canViewConsume) {
        this.canViewConsume = canViewConsume;
    }

    public List<Integer> getOperateList() {
        return operateList;
    }

    public void setOperateList(List<Integer> operateList) {
        this.operateList = operateList;
    }

    public List<Integer> getJumpList() {
        return jumpList;
    }

    public void setJumpList(List<Integer> jumpList) {
        this.jumpList = jumpList;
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
