package com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 菜单元素
 * 对应C#: MenuItem
 */
@Data
public class MenuItem implements ISysfunctionRes {
    @Field("Photo")
    @JsonProperty("Photo")
    private String photo;
    @Field("PhotoWidth")
    @JsonProperty("PhotoWidth")
    private Integer photoWidth;
    @Field("PhotoHeight")
    @JsonProperty("PhotoHeight")
    private Integer photoHeight;
    @Field("Name")
    @JsonProperty("Name")
    private String name;
    @Field("SysfunctionResID")
    @JsonProperty("SysfunctionResID")
    private Long sysfunctionResID;
    @Field("ResDesc")
    @JsonProperty("ResDesc")
    private String resDesc;
    @Field("TarOption")
    @JsonProperty("TarOption")
    private Integer tarOption;
    @Field("TargetPageType")
    @JsonProperty("TargetPageType")
    private Integer targetPageType;
    @Field("Type")
    @JsonProperty("Type")
    private Integer type;
    @Field("CategoryID")
    @JsonProperty("CategoryID")
    private Long categoryID;
    @Field("CategoryName")
    @JsonProperty("CategoryName")
    private String categoryName;
    @Field("SubCategoryID")
    @JsonProperty("SubCategoryID")
    private Long subCategoryID;
    @Field("SubCategoryName")
    @JsonProperty("SubCategoryName")
    private String subCategoryName;
    @Field("ActivityID")
    @JsonProperty("ActivityID")
    private Long activityID;
    @Field("ActivityName")
    @JsonProperty("ActivityName")
    private String activityName;
    @Field("Url")
    @JsonProperty("Url")
    private String url;
    @Field("CustomUrls")
    @JsonProperty("CustomUrls")
    private List<CustomUrl> customUrls;
    @Field("Remarks")
    @JsonProperty("Remarks")
    private String remarks;

    public MenuItem() {
    }

    public MenuItem(String name, String photo, String resDesc) {
        this.name = name;
        this.photo = photo;
        this.resDesc = resDesc;
    }
}
