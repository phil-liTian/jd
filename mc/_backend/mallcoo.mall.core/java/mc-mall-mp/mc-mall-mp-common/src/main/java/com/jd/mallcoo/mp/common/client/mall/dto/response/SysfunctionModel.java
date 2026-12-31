package com.jd.mallcoo.mp.common.client.mall.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.io.Serializable;

/**
 * 系统功能模型
 * 对应C#: SysfunctionModel
 */
@Data
public class SysfunctionModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 系统功能资源ID
     */
    @JsonProperty("SysfunctionResID")
    private Long sysfunctionResID;

    /**
     * URL
     */
    @JsonProperty("Url")
    private String url;

    /**
     * JS事件
     */
    @JsonProperty("JsEvent")
    private Integer jsEvent;

    /**
     * 目标选项
     */
    @JsonProperty("TarOption")
    private Integer tarOption;
}
