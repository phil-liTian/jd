package com.jd.mallcoo.cardvoucher.repository.elasticsearch;

import org.springframework.data.elasticsearch.core.ElasticsearchOperations;

/**
 * 卡券基础仓储ES基类
 * 对应 C#: CardVoucherBaseRepository_ES
 *
 * @param <TEntity> 实体类型
 * @param <TKey> 主键类型
 */
public abstract class CardVoucherBaseRepositoryEs<TEntity, TKey> extends CardVoucherBaseESRepository<TEntity, TKey> {

    protected CardVoucherBaseRepositoryEs() {
        super(null);
    }

    protected CardVoucherBaseRepositoryEs(ElasticsearchOperations elasticsearchOperations) {
        super(elasticsearchOperations);
    }

    /**
     * 根据ID获取实体
     */
    protected TEntity get(TKey id) {
        // 实际实现需要通过 ElasticsearchOperations 查询
        return null;
    }
}
