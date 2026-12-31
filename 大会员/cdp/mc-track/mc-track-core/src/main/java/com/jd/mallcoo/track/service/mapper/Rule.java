package com.jd.mallcoo.track.service.mapper;

import lombok.Data;

import java.util.List;

/**
 * 规则模型类，定义数据转换规则的配置。
 * <p>包含字段映射、条件判断、函数执行等规则定义。</p>
 */
@Data
public class Rule {

    /**
     * 转化后的字段名称
     */
    private String to;

    /**
     * 转化所依赖的字段名称
     */
    private List<String> from;

    /**
     * 转化时使用到的函数名称
     */
    private String function;

    /**
     * 值匹配，CASE WHEN
     */
    private List<RuleCase> cases;

    /**
     * 条件判断
     */
    private List<RuleCondition> conditions;
}
