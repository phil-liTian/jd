package com.jd.mallcoo.track.service.mapper;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 规则用例类，定义字段值匹配的转换规则。
 * <p>包含匹配条件、转换值和默认值。</p>
 */
@Data
public class RuleCase {

    /**
     * 字段值匹配
     */
    private String when;

    /**
     * 转换后的值
     */
    private Object then;

    /**
     * 未匹配后的值
     */
    @JsonProperty("else")
    private Object _else;
}
