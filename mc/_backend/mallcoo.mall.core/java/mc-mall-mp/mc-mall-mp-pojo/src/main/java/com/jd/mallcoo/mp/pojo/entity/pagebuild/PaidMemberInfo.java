package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.ArrayList;
import java.util.List;

@Data
public class PaidMemberInfo {

    @Field("BgPhoto")
    @JsonProperty("BgPhoto")
    private String bgPhoto;

    @Field("BgColor")
    @JsonProperty("BgColor")
    private String bgColor;

    @Field("LeftIcon")
    @JsonProperty("LeftIcon")
    private String leftIcon;

    @Field("Content")
    @JsonProperty("Content")
    private List<TitleContent> content;

    @Field("Title")
    @JsonProperty("Title")
    private String title;

    @Field("Description")
    @JsonProperty("Description")
    private String description;

    @Field("Icon")
    @JsonProperty("Icon")
    private String icon;

    @Field("IsShow")
    @JsonProperty("IsShow")
    private Boolean isShow;

    public PaidMemberInfo() {
        this.content = new ArrayList<>();
    }
}