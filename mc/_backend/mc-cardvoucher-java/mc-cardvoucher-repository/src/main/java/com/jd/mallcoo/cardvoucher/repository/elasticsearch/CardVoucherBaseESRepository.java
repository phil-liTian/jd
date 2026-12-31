package com.jd.mallcoo.cardvoucher.repository.elasticsearch;

import org.springframework.data.elasticsearch.core.ElasticsearchOperations;
import org.springframework.data.repository.NoRepositoryBean;

/**
 * 卡券基础仓储ES基类
 * 对应 C#: CardVoucherBaseRepository_ES / CardVoucherBaseRepositoryAsync_ES
 *
 * 注意: 这是一个标记基类，实际的 ES Repository 应该继承 ElasticsearchRepository
 * 或通过 ElasticsearchOperations 进行操作
 *
 * @param <TEntity> 实体类型
 * @param <TKey> 主键类型
 */
@NoRepositoryBean
public abstract class CardVoucherBaseESRepository<TEntity, TKey> {

    /**
     * 支持的时间转字符串格式
     */
    protected static final String DATE_TIME_FORMAT = "yyyy-MM-ddTHH:mm:ss.000Z";

    /**
     * string类型的查询Name后缀
     */
    protected static final String KEYWORD_SUFFIX = ".keyword";

    protected final ElasticsearchOperations elasticsearchOperations;

    protected CardVoucherBaseESRepository(ElasticsearchOperations elasticsearchOperations) {
        this.elasticsearchOperations = elasticsearchOperations;
    }

    /**
     * 获取 ElasticsearchOperations 进行操作
     */
    protected ElasticsearchOperations getElasticsearchOperations() {
        return elasticsearchOperations;
    }
}
