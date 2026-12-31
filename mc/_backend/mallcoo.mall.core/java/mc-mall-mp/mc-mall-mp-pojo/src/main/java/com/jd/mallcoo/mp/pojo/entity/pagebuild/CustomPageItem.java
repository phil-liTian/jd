package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 页面自定义组件
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "CustomPageItem")
public class CustomPageItem extends BasePageItem {

    public CustomPageItem() {
        setPageAsse(PageAsse.Custom.getCode());
    }

    /**
     * 组件名称
     */
    @Field("Name")
    @JsonProperty("Name")
    private String name;

    /**
     * 用途：0|适用于所有（首页及个人中心），1|首页，2|个人中心
     */
    @Field("UsedForType")
    @JsonProperty("UsedForType")
    private Integer usedForType;

    @Field("Html")
    @JsonProperty("Html")
    private String html;

    @Field("Js")
    @JsonProperty("Js")
    private String js;

    @Field("Css")
    @JsonProperty("Css")
    private String css;

    @Field("Type")
    @JsonProperty("Type")
    private Integer type;

    /**
     * 获取类型
     * @return 类型
     */
    public Integer getType() {
        return type;
    }
}