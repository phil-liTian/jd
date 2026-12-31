package com.jd.mallcoo.mp.pojo.entity.picks;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 小程序登录配置
 */
@Data
public class AppletTempForm {

    /**
     * 小程序ID
     */
    @Field("AppletAppId")
    @JsonProperty("AppletAppId")
    private String appletAppId;

    /**
     * 小程序名称
     */
    @Field("AppletAppName")
    @JsonProperty("AppletAppName")
    private String appletAppName;

    /**
     * 是否开启微信快捷登录
     */
    @Field("IsOpenQuickLogin")
    @JsonProperty("IsOpenQuickLogin")
    private Boolean isOpenQuickLogin;
}
