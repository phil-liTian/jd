package com.jd.mallcoo.mp.pojo.entity.pagebuild.row;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.Attribute;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.BasePageItem;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * Row组件
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "Row")
public class Row extends BasePageItem {

    /**
     * 模板ID。AppTemplete表的ID
     */
    @Field("TemplateID")
    @JsonProperty("TemplateID")
    private Long templateID;

    /**
     * 模板指定class，用于模板样式控制，如temp1
     */
    @Field("TmplClass")
    @JsonProperty("TmplClass")
    private String tmplClass;

    /**
     * Row级别的CSS属性集，目前有上边距、左右边距、图片间隔。（在模板中，此为编辑项集）
     */
    @Field("Attributes")
    @JsonProperty("Attributes")
    private List<Attribute> attributes;

    /**
     * 模板高度【默认高度,可输入】
     */
    @Field("TempHeight")
    @JsonProperty("TempHeight")
    private Integer tempHeight;

    /**
     * 块集合。Block对应thumb（<div class="thumb">）
     */
    @Field("Blocks")
    @JsonProperty("Blocks")
    private List<Block> blocks;

    /**
     * 发布状态：0未发布，1已发布
     */
    @Field("PublishState")
    @JsonProperty("PublishState")
    private Integer publishState;

    /**
     * 模板图文迁移前的ID
     */
    @Field("TempleteActivityID")
    @JsonProperty("TempleteActivityID")
    private Long templeteActivityID;

    /**
     * 文字悬浮（目前用于大图文和双图文浮动）
     */
    @Field("IsTextFloat")
    @JsonProperty("IsTextFloat")
    private Boolean isTextFloat;

    /**
     * 左图对齐方式 1、垂直居中对齐 2、底部对齐
     */
    @Field("AlignType")
    @JsonProperty("AlignType")
    private Long alignType;

    public Row() {
        setPageAsse(PageAsse.Row.getCode());
    }
}
