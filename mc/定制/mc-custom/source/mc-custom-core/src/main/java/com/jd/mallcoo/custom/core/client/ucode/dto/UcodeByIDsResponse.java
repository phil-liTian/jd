package com.jd.mallcoo.custom.core.client.ucode.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.Map;

/**
 * 唯一码批量查询响应
 *
 * @author liuxiaoqing45
 */
public class UcodeByIDsResponse {

    /**
     * 返回标记：1=成功，0=失败
     */
    @JsonProperty("m")
    private Integer m;

    /**
     * 错误信息
     */
    @JsonProperty("e")
    private String e;

    /**
     * 数据：ID → 唯一码映射
     */
    @JsonProperty("d")
    private Map<String, String> d;

    public UcodeByIDsResponse() {
    }

    public UcodeByIDsResponse(Integer m, String e, Map<String, String> d) {
        this.m = m;
        this.e = e;
        this.d = d;
    }

    /**
     * 是否成功
     */
    public boolean isSuccess() {
        return m != null && m == 1;
    }

    public Integer getM() {
        return m;
    }

    public void setM(Integer m) {
        this.m = m;
    }

    public String getE() {
        return e;
    }

    public void setE(String e) {
        this.e = e;
    }

    public Map<String, String> getD() {
        return d;
    }

    public void setD(Map<String, String> d) {
        this.d = d;
    }
}