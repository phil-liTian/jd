package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 功能按钮
 * 对应C#: FunctionButton
 */
@Data
public class FunctionButton implements ISysfunctionRes {

    /**
     * 列表中的序号，从1开始递增
     */
    @Field("ID")
    @JsonProperty("ID")
    private Long id;

    /**
     * 标题
     */
    @Field("Name")
    @JsonProperty("Name")
    private String name;

    /**
     * 图片URL
     */
    @Field("Photo")
    @JsonProperty("Photo")
    private String photo;

    /**
     * 图片完整URL(主要用于C端数据)
     */
    @Field("PhotoFullSrc")
    @JsonProperty("PhotoFullSrc")
    private String photoFullSrc;

    /**
     * 图片宽度
     */
    @Field("PhotoWidth")
    @JsonProperty("PhotoWidth")
    private Double photoWidth;

    /**
     * 图片高度
     */
    @Field("PhotoHeight")
    @JsonProperty("PhotoHeight")
    private Double photoHeight;

    /**
     * 图片标题（首页侧边栏有图片标题的应用）
     */
    @Field("PhotoForName")
    @JsonProperty("PhotoForName")
    private String photoForName;

    /**
     * 图片标题的图片宽度
     */
    @Field("PhotoForNameWidth")
    @JsonProperty("PhotoForNameWidth")
    private Double photoForNameWidth;

    /**
     * 图片标题的图片高度
     */
    @Field("PhotoForNameHeight")
    @JsonProperty("PhotoForNameHeight")
    private Double photoForNameHeight;

    /**
     * 排序权重
     */
    @Field("Rank")
    @JsonProperty("Rank")
    private Integer rank;

    /**
     * 系统功能资源ID
     */
    @Field("SysfunctionResID")
    @JsonProperty("SysfunctionResID")
    private Long sysfunctionResID;

    /**
     * 系统功能结果描述，如优惠>优惠分类>餐饮优惠，或自定义链接URL（页面上也叫打开内容）
     */
    @Field("ResDesc")
    @JsonProperty("ResDesc")
    private String resDesc;

    /**
     * 跳转链接地址
     */
    @Field("Url")
    @JsonProperty("Url")
    private String url;

    /**
     * 跳转选项对象
     */
    @Field("TarOption")
    @JsonProperty("TarOption")
    private Integer tarOption;

    public FunctionButton() {
    }

    public FunctionButton(String name, String photo) {
        this.name = name;
        this.photo = photo;
    }
}
