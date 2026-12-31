package com.jd.mallcoo.mp.filter;

import org.springframework.data.mongodb.core.query.CriteriaDefinition;

import java.util.List;
import java.util.function.Supplier;

/**
 * MongoDB 动态查询条件收集器。
 */
public interface CriteriaPool<T> {
    CriteriaPool<T> add(CriteriaDefinition predicate);

    CriteriaPool<T> add(CriteriaDefinition predicate, Boolean when);

    CriteriaPool<T> add(CriteriaDefinition predicate, String whenTangible);

    CriteriaPool<T> add(CriteriaDefinition predicate, Integer whenTangible);

    CriteriaPool<T> add(CriteriaDefinition predicate, List<Long> whenTangible);

    CriteriaPool<T> add(Supplier<CriteriaDefinition> predicateSupplier, Boolean when);
}
