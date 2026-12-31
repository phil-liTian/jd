package com.jd.mallcoo.mp.filter;

import cn.hutool.core.util.ArrayUtil;
import org.springframework.data.mongodb.core.query.CriteriaDefinition;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.util.CollectionUtils;
import org.springframework.util.StringUtils;

import java.util.List;
import java.util.function.Supplier;

/**
 * MongoDB 动态查询条件基类。
 */
public abstract class CriteriaBase<T> implements CriteriaPool<T> {

    private Boolean noPaging = Boolean.FALSE;

    /** MongoDB 查询参数。 */
    private Query query;

    /** 分页参数。 */
    private PagingSpec paging = new PagingSpec();

    /** 查询字段。 */
    private String[] fields;

    protected abstract void onCollect(CriteriaPool<T> pool);

    public Long skip() {
        return noPaging ? 0 : (paging.getIndex() - 1) * paging.getSize();
    }

    public Integer limit() {
        return noPaging ? 0 : Math.toIntExact(paging.getSize());
    }

    public CriteriaBase<T> ignorePaging() {
        this.noPaging = Boolean.TRUE;
        return this;
    }

    public CriteriaBase<T> includeFiles(String... fields) {
        this.fields = fields;
        return this;
    }

    public Query queryDefinition() {
        query = null;
        onCollect(this);
        var definition = query == null ? new Query() : query;

        if (ArrayUtil.isNotEmpty(fields)) {
            definition.fields().include(fields);
        }

        return definition;
    }

    public CriteriaPool<T> add(CriteriaDefinition predicate) {
        if (query == null) {
            query = new Query();
        }

        query.addCriteria(predicate);
        return this;
    }

    public CriteriaPool<T> add(CriteriaDefinition predicate, Boolean when) {
        return !when ? this : add(predicate);
    }

    public CriteriaPool<T> add(CriteriaDefinition predicate, String whenTangible) {
        return !StringUtils.hasLength(whenTangible) ? this : add(predicate);
    }

    public CriteriaPool<T> add(CriteriaDefinition predicate, Integer whenTangible) {
        return whenTangible == null || whenTangible <= 0 ? this : add(predicate);
    }

    public CriteriaPool<T> add(CriteriaDefinition predicate, List<Long> whenTangible) {
        return CollectionUtils.isEmpty(whenTangible) ? this : add(predicate);
    }

    public CriteriaPool<T> add(Supplier<CriteriaDefinition> predicateSupplier, Boolean when) {
        return !when ? this : add(predicateSupplier.get());
    }

    public PagingSpec getPaging() {
        return paging;
    }

    public void setPaging(PagingSpec paging) {
        this.paging = paging;
    }
}
