package com.jd.mallcoo.open.api.web.model.message;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.List;

/**
 * App批量推送消息参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class AppBatchPushMsgParam {

    /**
     * 手机号列表
     */
    @JsonProperty("MobileList")
    private List<String> mobileList;

    /**
     * 消息标题
     */
    @JsonProperty("Title")
    private String title;

    /**
     * 消息内容
     */
    @JsonProperty("Content")
    private String content;

    /**
     * 跳转URL
     */
    @JsonProperty("Url")
    private String url;
}
