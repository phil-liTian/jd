package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.Getter;

import java.net.URLEncoder;
import java.nio.charset.StandardCharsets;
import java.util.List;

/**
 * 商场待处理事项
 *
 * @auth xyy
 * @date 2020-09-11
 */
@Data
public class MallTodoDTO {
    /**
     * 待处理事项名称
     */
    @Getter
    @JsonProperty("Name")
    private String name;

    /**
     * 跳转地址
     */
    @Getter
    @JsonProperty("Url")
    private String url;


    /**
     * 待处理数量
     */
    @JsonProperty("Count")
    private Long count;

    /**
     * 部门编码列表，用于匹配用户的company字段
     * 推广部、客服部、财务部、客服+推广
     */
    private List<String> deptCodes;

    public void setName(String name) {
        this.name = "会员（森活）"+name;
    }

    public void setUrl(String url) {
        if (url == null) {
            this.url = null;
            return;
        }
        this.url = "https://mp-t.mallcoo.cn/a/pmsn/dingtalauth?corpid=ding9bf17a5a5fd680c7ffe93478753d9884&redirectUrl="+URLEncoder.encode(url, StandardCharsets.UTF_8);
    }
}
