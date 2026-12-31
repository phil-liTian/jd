package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;

/**
 * @author yuanchengman
 * @date 2021-04-19
 */
@ApiModel
public class FieldSettingBatchUpdateRequest {

    /**
     * ID，新增时为NULL，更新时传值。
     */
    @ApiModelProperty(value = "Id", required = true)
    private Long id;

    /**
     * 集团ID
     */
    @NotNull
    @ApiModelProperty(value = "集团ID", required = true)
    private Long groupId;

    /**
     * 字段代码名称
     */
    @NotBlank
    @ApiModelProperty(value = "字段代码名称", required = true)
    private String codeName;

    /**
     * 字段显示名称
     */
    @NotBlank
    @ApiModelProperty(value = "字段显示名称", required = true)
    private String displayName;

    /**
     * 字段类型 1: "文本类",  2: "文本类（多行）",  3: "数字类",  4: "车牌类",  5: "单选类",  6: "多选类",  7: "日期类",
     * 8: "图片类",  9: "省市区",  10: "多级下拉选择", 11："证件类"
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
    @NotNull
    @ApiModelProperty(value = "是否在C端显示", required = true)
    private Integer isDisplay;

    /**
     * 是否必填
     */
    @NotNull
    @ApiModelProperty(value = "是否必填", required = true)
    private Integer isRequired;

    /**
     * 是否可修改
     */
    @NotNull
    @ApiModelProperty(value = "是否可修改", required = true)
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
}
