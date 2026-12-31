package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 页面全局设置
 * 对应C#: PageGlobalSetting
 */
@Data
public class PageGlobalSetting {

    /**
     * 背景色
     */
    @Field("BgColor")
    @JsonProperty("BgColor")
    private String bgColor;

    /**
     * 背景图
     */
    @Field("BgPhoto")
    @JsonProperty("BgPhoto")
    private String bgPhoto;

    /**
     * 小程序收藏
     */
    @Field("IsCollect")
    @JsonProperty("IsCollect")
    private Boolean isCollect;

    /**
     * 是否开启灰白主题
     */
    @Field("IsGrayTheme")
    @JsonProperty("IsGrayTheme")
    private Boolean isGrayTheme;

    /**
     * 是否显示home键，默认显示[0、显示；1、不显示;]
     */
    @Field("IsTurnOnHomeBtn")
    @JsonProperty("IsTurnOnHomeBtn")
    private Integer isTurnOnHomeBtn;
}
