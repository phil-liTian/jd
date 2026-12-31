package com.jd.mallcoo.mp.pojo.entity.pagebuild.row;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 动画效果
 */
@Data
public class Animation {

    /**
     * 水平滑动每次展现的图片个数
     */
    @Field("SlideCount")
    @JsonProperty("SlideCount")
    private Integer slideCount;

    /**
     * 滑动方向
     *
     * <p>枚举类型: SlideDirection</p>
     */
    @Field("Direction")
    @JsonProperty("Direction")
    private Integer direction;
}
