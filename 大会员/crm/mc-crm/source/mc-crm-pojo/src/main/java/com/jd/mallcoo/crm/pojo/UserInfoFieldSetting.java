package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * <p>
 * 用户资料字段配置
 * </p>
 *
 * @author zzc
 * @since 2021-04-20
 */
@TableName("user_info_field_setting")
public class UserInfoFieldSetting implements Serializable {

    private static final long serialVersionUID = 1L;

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
     * 字段代码名称
     */
    @TableField("code_name")
    private String codeName;

    /**
     * 字段显示名称
     */
    @TableField("display_name")
    private String displayName;

    /**
     * 字段类型 1: "文本类",  2: "文本类（多行）",  3: "数字类",  4: "车牌类",  5: "单选类",  6: "多选类",  7: "日期类",  8: "图片类",  9: "省市区",  10: "多级下拉选择"
     */
    @TableField("field_type")
    private Integer fieldType;

    /**
     * 字段内容
     */
    @TableField(value = "field_content", updateStrategy = FieldStrategy.IGNORED)
    private String fieldContent;

    /**
     * 是否在C端显示 0:否|1:是
     */
    @TableField("is_display")
    private Integer isDisplay;

    /**
     * 是否必填 0:否|1:是
     */
    @TableField("is_required")
    private Integer isRequired;

    /**
     * 是否可修改 0:否|1:是
     */
    @TableField("is_modified")
    private Integer isModified;

    /**
     * 是否有默认值 0:否|1:是
     */
    @TableField("has_default_value")
    private Integer hasDefaultValue;

    /**
     * 默认值
     */
    @TableField(value = "default_value", updateStrategy = FieldStrategy.IGNORED)
    private String defaultValue;

    /**
     * 字段最小长度
     */
    @TableField(value = "minLength", updateStrategy = FieldStrategy.IGNORED)
    private Integer minLength;

    /**
     * 字段最大长度
     */
    @TableField(value = "maxLength", updateStrategy = FieldStrategy.IGNORED)
    private Integer maxLength;

    /**
     * 输入提示
     */
    @TableField(value = "placeHolder", updateStrategy = FieldStrategy.IGNORED)
    private String placeHolder;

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

    public String getCodeName() {
        return codeName;
    }

    public void setCodeName(String codeName) {
        this.codeName = codeName;
    }

    public String getDisplayName() {
        return displayName;
    }

    public void setDisplayName(String displayName) {
        this.displayName = displayName;
    }

    public Integer getFieldType() {
        return fieldType;
    }

    public void setFieldType(Integer fieldType) {
        this.fieldType = fieldType;
    }

    public String getFieldContent() {
        return fieldContent;
    }

    public void setFieldContent(String fieldContent) {
        this.fieldContent = fieldContent;
    }

    public Integer getIsDisplay() {
        return isDisplay;
    }

    public void setIsDisplay(Integer isDisplay) {
        this.isDisplay = isDisplay;
    }

    public Integer getIsRequired() {
        return isRequired;
    }

    public void setIsRequired(Integer isRequired) {
        this.isRequired = isRequired;
    }

    public Integer getIsModified() {
        return isModified;
    }

    public void setIsModified(Integer isModified) {
        this.isModified = isModified;
    }

    public Integer getHasDefaultValue() {
        return hasDefaultValue;
    }

    public void setHasDefaultValue(Integer hasDefaultValue) {
        this.hasDefaultValue = hasDefaultValue;
    }

    public String getDefaultValue() {
        return defaultValue;
    }

    public void setDefaultValue(String defaultValue) {
        this.defaultValue = defaultValue;
    }

    public Integer getMinLength() {
        return minLength;
    }

    public void setMinLength(Integer minLength) {
        this.minLength = minLength;
    }

    public Integer getMaxLength() {
        return maxLength;
    }

    public void setMaxLength(Integer maxLength) {
        this.maxLength = maxLength;
    }

    public String getPlaceHolder() {
        return placeHolder;
    }

    public void setPlaceHolder(String placeHolder) {
        this.placeHolder = placeHolder;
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
        return "UserInfoFieldSetting{" +
                "id=" + id +
                ", groupId=" + groupId +
                ", codeName=" + codeName +
                ", displayName=" + displayName +
                ", fieldType=" + fieldType +
                ", fieldContent=" + fieldContent +
                ", isDisplay=" + isDisplay +
                ", isRequired=" + isRequired +
                ", isModified=" + isModified +
                ", hasDefaultValue=" + hasDefaultValue +
                ", defaultValue=" + defaultValue +
                ", minLength=" + minLength +
                ", maxLength=" + maxLength +
                ", placeHolder=" + placeHolder +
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
