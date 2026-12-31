package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.ArrayList;
import java.util.List;

@Data
public class TitleContent {

    @Field("Title")
    @JsonProperty("Title")
    private String title;

    @Field("SubTitle")
    @JsonProperty("SubTitle")
    private String subTitle;

    @Field("Content")
    @JsonProperty("Content")
    private String content;

    @Field("Attributes")
    @JsonProperty("Attributes")
    private List<Attribute> attributes;

    @Field("SubAttributes")
    @JsonProperty("SubAttributes")
    private List<Attribute> subAttributes;

    @Field("Icon")
    @JsonProperty("Icon")
    private String icon;

    @Field("LinkType")
    @JsonProperty("LinkType")
    private Integer linkType = 1;

    @Field("LinkUrl")
    @JsonProperty("LinkUrl")
    private String linkUrl;

    @Field("Url")
    @JsonProperty("Url")
    private String url;

    @Field("Sort")
    @JsonProperty("Sort")
    private Integer sort;

    public TitleContent() {
        this.linkType = 1;
        this.attributes = new ArrayList<>();
        this.subAttributes = new ArrayList<>();
    }

    public TitleContent(String title, String content) {
        this();
        this.title = title;
        this.content = content;
    }
}