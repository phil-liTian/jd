package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author yuanchengman
 * @date 2021-04-19
 */
@ApiModel
public class UserInfoFieldSettingDTO extends DTOBase {
    /**
     * 集团ID
     */
    @ApiModelProperty("集团ID")
    private Long groupId;

    /**
     * 字段代码名称
     */
    @ApiModelProperty("字段代码名称")
    private String codeName;

    /**
     * 字段显示名称
     */
    @ApiModelProperty("字段显示名称")
    private String displayName;

    /**
     * 字段类型
     */
    @ApiModelProperty("字段类型")
    private Integer fieldType;

    /**
     * 字段内容
     */
    @ApiModelProperty("字段内容")
    private String fieldContent;

    /**
     * 是否在C端显示
     */
    @ApiModelProperty("是否在C端显示")
    private Integer isDisplay;

    /**
     * 是否必填
     */
    @ApiModelProperty("是否必填")
    private Integer isRequired;

    /**
     * 是否可修改
     */
    @ApiModelProperty("是否可修改")
    private Integer isModified;

    /**
     * 是否有默认值 0:否|1:是
     */
    @ApiModelProperty("是否有默认值 0:否|1:是")
    private Integer hasDefaultValue;

    /**
     * 默认值
     */
    @ApiModelProperty("默认值")
    private String defaultValue;

    /**
     * 字段最小长度
     */
    @ApiModelProperty("字段最小长度")
    private Integer minLength;

    /**
     * 字段最大长度
     */
    @ApiModelProperty("字段最大长度")
    private Integer maxLength;

    /**
     * 输入提示
     */
    @ApiModelProperty("输入提示")
    private String placeHolder;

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
}
