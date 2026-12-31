package com.jd.mallcoo.invitelease.service.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-01-13
 */
public  class MallCardFieldsSettingCModel {
    /**
     * ID
     */
    @JsonProperty("ID")
    private long id ;
    /**
     * 字段
     */
    @JsonProperty("Field")
    private MallCardFieldsCModel field ;

    /**
     * 字段英文名称
     */
    @JsonProperty("Name")
    private String name ;

    /**
     * 字段类型
     */
    @JsonProperty("OpenMallCardField")
    private int openMallCardField ;

    /**
     * 中文说明
     */
    @JsonProperty("Desc")
    private String Desc ;

    /**
     * 图标
     */
    @JsonProperty("Icon")
    private String icon ;

    /**
     * 输入类型
     * Text单行文本输入框|1,Area多行文本输入框|2,Suggest输入框|3,Radiobutton单选钮|4,
     * Checkbox复选框|5,Datepicker日期类型|6,Dropdownbox下拉框|7,Linkeddropdownbox联动下拉框|8,
     * Number数字类型|9，图片类|10，密码|11，省市区|12，车牌号|13，多选类（CheckBox）|14
     */
    @JsonProperty("Type")
    private int type ;

    /**
     * 占位提示
     */
    @JsonProperty("PlaceHolder")
    private String placeHolder ;

    /**
     * 字段最小长度，默认为0的时候不做判断
     */
    @JsonProperty("MinLength")
    private int minLength ;

    /**
     * 字段最大长度，默认为0的时候不做判断
     */
    @JsonProperty("MaxLength")
    private int maxLength ;

    /**
     * 是否为开卡字段
     */  
    @JsonProperty("IsCard")
    private Boolean hasCard ;

    /**
     * 是否必选字段
     */
    @JsonProperty("IsMust")
    private Boolean hasMust ;

    /**
     * 是否可修改
     */
    @JsonProperty("IsModify")
    private Boolean hasModify ;

    /**
     * 排序
     */
    @JsonProperty("Sort")
    private int sort ;
    /**
     * 是否预留
     */
    @JsonProperty("IsPre")
    private Boolean hasPre ;
    /**
     * 是否在C端显示
     */
    @JsonProperty("IsDisplay")
    private Boolean hasDisplay ;
    /**
     * 是否有默认值
     */
    @JsonProperty("IsDefaultValue")
    private Boolean hasDefaultValue ;
    /**
     * 默认值
     */
    @JsonProperty("DefaultValue")
    private String defaultValue ;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public MallCardFieldsCModel getField() {
        return field;
    }

    public void setField(MallCardFieldsCModel field) {
        this.field = field;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public int getOpenMallCardField() {
        return openMallCardField;
    }

    public void setOpenMallCardField(int openMallCardField) {
        this.openMallCardField = openMallCardField;
    }

    public String getDesc() {
        return Desc;
    }

    public void setDesc(String desc) {
        Desc = desc;
    }

    public String getIcon() {
        return icon;
    }

    public void setIcon(String icon) {
        this.icon = icon;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public String getPlaceHolder() {
        return placeHolder;
    }

    public void setPlaceHolder(String placeHolder) {
        this.placeHolder = placeHolder;
    }

    public int getMinLength() {
        return minLength;
    }

    public void setMinLength(int minLength) {
        this.minLength = minLength;
    }

    public int getMaxLength() {
        return maxLength;
    }

    public void setMaxLength(int maxLength) {
        this.maxLength = maxLength;
    }

    public Boolean getHasCard() {
        return hasCard;
    }

    public void setHasCard(Boolean hasCard) {
        this.hasCard = hasCard;
    }

    public Boolean getHasMust() {
        return hasMust;
    }

    public void setHasMust(Boolean hasMust) {
        this.hasMust = hasMust;
    }

    public Boolean getHasModify() {
        return hasModify;
    }

    public void setHasModify(Boolean hasModify) {
        this.hasModify = hasModify;
    }

    public int getSort() {
        return sort;
    }

    public void setSort(int sort) {
        this.sort = sort;
    }

    public Boolean getHasPre() {
        return hasPre;
    }

    public void setHasPre(Boolean hasPre) {
        this.hasPre = hasPre;
    }

    public Boolean getHasDisplay() {
        return hasDisplay;
    }

    public void setHasDisplay(Boolean hasDisplay) {
        this.hasDisplay = hasDisplay;
    }

    public Boolean getHasDefaultValue() {
        return hasDefaultValue;
    }

    public void setHasDefaultValue(Boolean hasDefaultValue) {
        this.hasDefaultValue = hasDefaultValue;
    }

    public String getDefaultValue() {
        return defaultValue;
    }

    public void setDefaultValue(String defaultValue) {
        this.defaultValue = defaultValue;
    }
}
