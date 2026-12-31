package com.jd.mallcoo.custom.mp.contract.request.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2022-08-15
 */
public class UpdateGreenComponentConfigRequest extends BaseMallIDRequest {
    /**
     * code
     */
    @JsonProperty(value = "Code")
    private  String code;
    /**
     * 内容
     */
    @JsonProperty(value = "Content")
    private String Content;

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getContent() {
        return Content;
    }

    public void setContent(String content) {
        Content = content;
    }
}
