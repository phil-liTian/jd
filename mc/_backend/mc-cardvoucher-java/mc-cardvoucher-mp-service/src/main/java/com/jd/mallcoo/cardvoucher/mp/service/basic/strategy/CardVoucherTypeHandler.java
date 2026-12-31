package com.jd.mallcoo.cardvoucher.mp.service.basic.strategy;

import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;

/**
 * 券类型处理策略接口
 * 每种券类型有不同的校验和转换逻辑
 */
public interface CardVoucherTypeHandler {

    /**
     * 校验该类型券的专属字段
     *
     * @param cvrV2 券模板实体
     * @return 错误信息，null 表示校验通过
     */
    String validate(CardVoucherRuleV2 cvrV2);

    /**
     * 处理该类型券的特殊转换（如入场券覆盖有效期）
     *
     * @param cvrV2 券模板实体
     */
    default void process(CardVoucherRuleV2 cvrV2) {
        // 默认无特殊处理
    }
}