package com.jd.mallcoo.mp.pojo.entity.pagebuild.row;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 块。Block对应thumb（<div class="thumb">）
 */
@Data
public class Block {

    /**
     * 参数集。编辑项集，标题/副标题/备注/图片/链接等。
     * 列表中同一VariableType仅出现一次
     */
    @Field("Variables")
    @JsonProperty("Variables")
    private List<Variable> variables;

    /**
     * block类型，静态结构、动态结构、标题结构等
     *
     * <p>枚举类型: BlockType</p>
     */
    @Field("BlockType")
    @JsonProperty("BlockType")
    private Integer blockType;

    /**
     * 图文内容，单图文只有一条数据，动态列表有一条或多条数据
     */
    @Field("Contents")
    @JsonProperty("Contents")
    private List<Content> contents;

    /**
     * 动画效果
     */
    @Field("Animation")
    @JsonProperty("Animation")
    private Animation animation;
}
