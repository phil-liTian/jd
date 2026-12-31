package com.jd.mallcoo.open.contract.mpapi;

import javax.validation.constraints.NotBlank;

/**
 * @author zhangzhiheng19
 */
public class CheckUrlRequest {

    @NotBlank(message = "url不能为空")
    private String url;

    public String getUrl() {
        return this.url;
    }

    public void setUrl(String url) {
        this.url = url;
    }
}
