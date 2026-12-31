package com.jd.mallcoo.mp.common.client.opcservice.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.util.Map;

@Data
public class AliRequest  {

    @JsonProperty("MallID")
    private Long mallId = 0L;

    /// <summary>开放平台，默认为微信</summary>
    @JsonProperty("PlatForm")
    private Integer platForm ;

    /// <summary>扩展字段，用于指定测试等</summary>
    @JsonProperty("Extension")
    private Map<String , String> extension;

    /**
     * 业务参数，内容为json格式
     */
    @JsonProperty("BizContent")
    public String bizContent;


    /**
     * 商场应用的appid，不指定时一般默认为商圈应用appid（有些接口可忽略此参数）
     */
    @JsonProperty("AppId")
    public String appId ;
}
