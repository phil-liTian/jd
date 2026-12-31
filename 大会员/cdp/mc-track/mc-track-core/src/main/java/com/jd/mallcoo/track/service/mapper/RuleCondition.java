package com.jd.mallcoo.track.service.mapper;

import lombok.Data;

import java.util.List;

/**
 * 规则条件模型类，定义规则匹配的条件。
 * <p>包含字段名称和字段值列表。</p>
 */
@Data
public class RuleCondition {

    /**
     * 字段
     */
    private String field;

    /**
     * 字段值列表
     */
    private List<String> values;
}
