package com.jd.mallcoo.open.api.web.model.message;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 微信模板消息参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class WeiXinTemplateMsgParam {

    /**
     * Mall卡号
     */
    @JsonProperty("MallCardNo")
    private String mallCardNo;

    /**
     * 会员手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 消息数据
     */
    @JsonProperty("Data")
    private String data;

    /**
     * 消息模版ID
     */
    @JsonProperty("TemplateID")
    private String templateID;

    /**
     * 消息跳转URL
     */
    @JsonProperty("Url")
    private String url;

    /**
     * 所需跳转到的小程序AppId
     */
    @JsonProperty("AppID")
    private String appId;

    /**
     * 所需跳转到小程序的具体页面路径
     */
    @JsonProperty("PagePath")
    private String pagePath;
}
