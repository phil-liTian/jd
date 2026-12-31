package com.jd.mallcoo.mp.pojo.entity.weixin;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 小程序按钮
 */
@Data
public class MiniprogramWeixinButton {

    /**
     * 是否第三方小程序
     */
    @Field("IsThird")
    private Boolean isThird;

    /**
     * 详情链接：1|系统功能，2|自定义链接
     */
    @Field("LinkType")
    private Integer linkType;

    /**
     * 具体系统功能
     * <p>枚举类型: ActivityType</p>
     */
    @Field("ActivityType")
    private Integer activityType;

    /**
     * 自定义链接
     */
    @Field("InnerUrl")
    private String innerUrl;
}
