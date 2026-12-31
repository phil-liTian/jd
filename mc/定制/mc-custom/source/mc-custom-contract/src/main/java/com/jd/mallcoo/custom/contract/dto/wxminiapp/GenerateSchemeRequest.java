package com.jd.mallcoo.custom.contract.dto.wxminiapp;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-01-10
 */
public class GenerateSchemeRequest extends BaseMallIDRequest
{
    /**
     * appId
     */
     @ApiModelProperty(value = "appId")
     private String appId;
    /**
     * 跳转的链接
     */
     @ApiModelProperty(value = "跳转的链接")
     private String url;

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }
}
