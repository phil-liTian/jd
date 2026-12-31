package com.jd.mallcoo.custom.mp.contract.dto.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-08-15
 */
public class GreenComponentConfigDto {
    /**
     * code
     */
    @JsonProperty(value = "Code")
    private  String code;
    /**
     * 内容
     */
    @JsonProperty(value = "Content")
    private String content;

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }
}
