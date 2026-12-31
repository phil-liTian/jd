package com.jd.mallcoo.task.evaluation;

import com.jd.mallcoo.common.enums.EvaluationTypeEnum;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.util.EnumMap;
import java.util.List;
import java.util.Map;

/** 评估类型的唯一策略分派入口。 */
@Component
public class EvaluationStrategyRegistry {
    private final Map<EvaluationTypeEnum, EvaluationStrategy> strategies = new EnumMap<>(EvaluationTypeEnum.class);

    @Autowired
    public EvaluationStrategyRegistry(List<EvaluationStrategy> strategyList) {
        for (EvaluationStrategy strategy : strategyList) {
            if (strategies.put(strategy.supports(), strategy) != null) {
                throw new IllegalStateException("评估类型存在重复策略: " + strategy.supports());
            }
        }
    }

    /** 获取已注册策略，未注册类型在流程入口直接拒绝。 */
    public EvaluationStrategy get(EvaluationTypeEnum type) {
        var strategy = strategies.get(type);
        if (strategy == null) {
            throw new IllegalArgumentException("未注册的评估类型");
        }
        return strategy;
    }
}
