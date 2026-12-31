package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 报名字段
 */
@Data
@Document(collection = "PromotionSignField")
public class PromotionSignField implements IAutoIncr<Long> {

    /**
     * 编号
     */
    @Id
    @AutoIncKey
    private Long id;
    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 字段英文名称
     */
    @Field("Name")
    private String name;

    /**
     * 字段名称 废弃 (由于要添加自定义字段)
     * <p>枚举类型: PromotionSignFieldType</p>
     */
    @Field("PromotionSignFieldType")
    private Integer promotionSignFieldType;

    /**
     * 中文说明
     */
    @Field("Desc")
    private String desc;

    /**
     * 输入类型
     * Text单行文本输入框|1,Area多行文本输入框|2,Suggest输入框|3,Radiobutton单选钮|4,
     * Checkbox复选框|5,Datepicker日期类型|6,Dropdownbox下拉框|7,Linkeddropdownbox联动下拉框|8,
     * Number数字类型|9
     * <p>枚举类型: MallCardFieldsType</p>
     */
    @Field("Type")
    private Integer type;

    /**
     * 字段来源 1|预置，2|自定义
     */
    @Field("FieldSource")
    private Integer fieldSource;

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
     * 是否必选字段
     */
    @Field("IsMust")
    private Boolean isMust;

    /**
     * 排序 废弃
     */
    @Field("Sort")
    private Integer sort;

    /**
     * 排序权重
     */
    @Field("Rank")
    private Integer rank;

    /**
     * 是否单选
     */
    @Field("IsSingleSelected")
    private Boolean isSingleSelected;

    /**
     * 关联BasicData->ID
     */
    @Field("RefID")
    private Long refID;

    /**
     * 是否默认勾选
     */
    @Field("IsChecked")
    private Boolean isChecked;

    /**
     * 状态
     * <p>枚举类型: Status</p>
     */
    @Field("Status")
    private Integer status;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录创建人ID
     */
    @Field("CreatorID")
    private Long creatorID;

    /**
     * 创建人
     */
    @Field("Creator")
    private String creator;

    /**
     * 最后一次修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @Field("UpdatorID")
    private Long updatorID;

    /**
     * 修改人
     */
    @Field("Updator")
    private String updator;

    public PromotionSignField() {
        this.createTime = LocalDateTime.now();
        this.updateTime = LocalDateTime.now();
    }
}
