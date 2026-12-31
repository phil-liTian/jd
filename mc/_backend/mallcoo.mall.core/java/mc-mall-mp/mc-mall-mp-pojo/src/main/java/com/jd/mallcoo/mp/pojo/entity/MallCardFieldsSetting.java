package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;

/**
 * 会员卡字段设置
 */
@Data
@Document(collection = "MallCardFieldsSetting")
public class MallCardFieldsSetting implements IAutoIncr<Long>, Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * ID
     */
    @Id
    @AutoIncKey
    @Field("ID")
    private Long id;

    /**
     * 获取自增ID
     */
    @Override
    public Long getId() {
        return id;
    }

    /**
     * 设置自增ID
     */
    @Override
    public void setId(Long id) {
        this.id = id;
    }

    /**
     * 字段(开卡字段配置模块出来后 废弃)
     * @deprecated 请使用 {@link #openMallCardField} 字段
     */
    @Deprecated
    @Field("Field")
    private Integer field;

    /**
     * 字段英文名称
     */
    @Field("Name")
    private String name;

    /**
     * 开卡字段(枚举code值)
     */
    @Field("OpenMallCardField")
    private Integer openMallCardField;

    /**
     * 中文说明
     */
    @Field("Desc")
    private String desc;

    /**
     * 输入类型(枚举code值) Text单行文本输入框|1,Area多行文本输入框|2,Suggest输入框|3,Radiobutton单选钮|4,
     * Checkbox复选框|5,Datepicker日期类型|6,Dropdownbox下拉框|7,Linkeddropdownbox联动下拉框|8,
     * Number数字类型|9
     */
    @Field("Type")
    private Integer type;

    /**
     * 图标
     */
    @Field("Icon")
    private String icon;

    /**
     * 占位提示
     */
    @Field("PlaceHolder")
    private String placeHolder;

    /**
     * 字段最小长度，默认为0的时候不做判断
     */
    @Field("MinLength")
    private Integer minLength;

    /**
     * 字段最大长度，默认为0的时候不做判断
     */
    @Field("MaxLength")
    private Integer maxLength;

    /**
     * 是否为开卡字段
     */
    @Field("IsCard")
    private Boolean isCard;

    /**
     * 是否必选字段
     */
    @Field("IsMust")
    private Boolean isMust;

    /**
     * 是否可修改
     */
    @Field("IsModify")
    private Boolean isModify;

    /**
     * 排序
     */
    @Field("Sort")
    private Integer sort;

    /**
     * 是否预留
     */
    @Field("IsPre")
    private Boolean isPre;

    /**
     * 选项
     */
    @Field("Options")
    private String options;

    /**
     * 是否在C端显示
     */
    @Field("IsDisplay")
    private Boolean isDisplay = true;

    /**
     * 是否有默认值
     */
    @Field("IsDefaultValue")
    private Boolean isDefaultValue;

    /**
     * 默认值
     */
    @Field("DefaultValue")
    private String defaultValue;

    /**
     * 构造函数
     */
    public MallCardFieldsSetting() {
        this.isDisplay = true;
    }

    /**
     * 构造函数
     *
     * @param type        输入类型(枚举code值)
     * @param placeHolder 占位提示
     * @param minLength   最小长度
     * @param maxLength   最大长度
     */
    public MallCardFieldsSetting(Integer type, String placeHolder, Integer minLength, Integer maxLength) {
        this.type = type;
        this.placeHolder = placeHolder;
        this.minLength = minLength;
        this.maxLength = maxLength;
        this.isDisplay = true;
    }
}