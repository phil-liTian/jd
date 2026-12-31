package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 页面构建CSS属性
 * 对应C#: PageBuild.Attribute
 */
@Data
@AllArgsConstructor
@NoArgsConstructor
public class Attribute {

    /**
     * 属性名。margin-top/margin-left/margin-right/color/font-size/自定义组合样式（图片分割）等等
     */
    @Field("Name")
    @JsonProperty("Name")
    private String name;

    /**
     * 属性值（在模板中，这个就是默认值）
     */
    @Field("Value")
    @JsonProperty("Value")
    private String value;
}
