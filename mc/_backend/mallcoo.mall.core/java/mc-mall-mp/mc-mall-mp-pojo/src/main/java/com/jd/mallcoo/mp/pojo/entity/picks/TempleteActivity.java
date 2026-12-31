package com.jd.mallcoo.mp.pojo.entity.picks;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.BasePageItem;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 首页活动模板（活动、团购、特卖、美食）
 */
@Data
@Document(collection = "TempleteActivity")
public class TempleteActivity extends BasePageItem {

    /**
     * 图标
     */
    @Field("Icon")
    @JsonProperty("Icon")
    private String icon;

    /**
     * 跳转图标
     */
    @Field("IconMore")
    @JsonProperty("IconMore")
    private String iconMore;

    /**
     * 图标（宽）
     */
    @Field("Width")
    @JsonProperty("Width")
    private Integer width;

    /**
     * 图标（长）
     */
    @Field("Height")
    @JsonProperty("Height")
    private Integer height;

    /**
     * 名称（主题）
     */
    @Field("Name")
    @JsonProperty("Name")
    private String name;

    /**
     * 跳转文字
     */
    @Field("NameMore")
    @JsonProperty("NameMore")
    private String nameMore;

    /**
     * 排序权重
     */
    @Field("Rank")
    @JsonProperty("Rank")
    private Integer rank;

    /**
     * 模板ID
     */
    @Field("TempleteID")
    @JsonProperty("TempleteID")
    private Long templeteID;

    /**
     * 模板名称
     */
    @Field("TempleteName")
    @JsonProperty("TempleteName")
    private String templeteName;

    /**
     * 是否显示"更多"(去掉)
     */
    @Field("IsDisplayMore")
    @JsonProperty("IsDisplayMore")
    private Boolean isDisplayMore;

    /**
     * 是否显示"Title"
     */
    @Field("IsDisplayTitle")
    @JsonProperty("IsDisplayTitle")
    private Boolean isDisplayTitle;

    /**
     * 目标也类型（现在只有列表）
     */
    @Field("TargetPageType")
    @JsonProperty("TargetPageType")
    private Integer targetPageType;

    /**
     * 活动类型
     */
    @Field("Type")
    @JsonProperty("Type")
    private Integer type;

    /**
     * 活动类型下属的分类ID
     */
    @Field("CategoryID")
    @JsonProperty("CategoryID")
    private Long categoryID;

    /**
     * 活动类型下属的分类名称
     */
    @Field("CategoryName")
    @JsonProperty("CategoryName")
    private String categoryName;

    /**
     * 活动类型下属的分类ID(二级分类)
     */
    @Field("SubCategoryID")
    @JsonProperty("SubCategoryID")
    private Long subCategoryID;

    /**
     * 活动类型下属的分类名称(二级分类)
     */
    @Field("SubCategoryName")
    @JsonProperty("SubCategoryName")
    private String subCategoryName;

    /**
     * 活动集合
     */
    @Field("ActivityInfoList")
    @JsonProperty("ActivityInfoList")
    private List<ItemActivityInfo> activityInfoList;

    /**
     * 商场名字
     */
    @Field("MallName")
    @JsonProperty("MallName")
    private String mallName;

    /**
     * 模板跳转链接
     */
    @Field("Url")
    @JsonProperty("Url")
    private String url;

    /**
     * 商户ID
     */
    @Field("ShopID")
    @JsonProperty("ShopID")
    private Long shopID;

    /**
     * 商户名字
     */
    @Field("ShopName")
    @JsonProperty("ShopName")
    private String shopName;

    /**
     * 是否万象城回迁数据
     */
    @Field("IsWxcImport")
    @JsonProperty("IsWxcImport")
    private Boolean isWxcImport;
}