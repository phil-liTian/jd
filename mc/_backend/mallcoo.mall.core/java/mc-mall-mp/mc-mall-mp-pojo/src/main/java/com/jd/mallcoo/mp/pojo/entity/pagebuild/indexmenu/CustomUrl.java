package com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 自定义链接
 * 对应C#: CustomUrl
 */
@Data
public class CustomUrl {
    @Field("CustomUrlType")
    @JsonProperty("CustomUrlType")
    private Integer customUrlType;
    @Field("Path")
    @JsonProperty("Path")
    private String path;
}
