package com.jd.mallcoo.cardvoucher.repository.common;

import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import org.elasticsearch.index.query.BoolQueryBuilder;
import org.elasticsearch.index.query.QueryBuilder;
import org.elasticsearch.index.query.QueryBuilders;
import org.elasticsearch.index.query.TermQueryBuilder;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;

/**
 * 券表 ES 查询帮助类
 */
@Component
public class CardVoucherInfoEsUtil {

    /**
     * 券表通用的使用状态查询条件拼接
     *
     * @param queryList      查询条件列表
     * @param useState       券使用状态
     * @param dateTimeFormat 时间字段格式
     */
    public static void getUseStateFilter(List<QueryBuilder> queryList, UseCouponState useState, String dateTimeFormat) {
        if (useState == UseCouponState.None) {
            return;
        }

        // 券使用状态查询
        switch (useState) {
            case Normal: // 未使用券的应该要未到过期时间
                String nowNormal = LocalDateTime.now().format(DateTimeFormatter.ofPattern(dateTimeFormat));
                BoolQueryBuilder normalQuery = QueryBuilders.boolQuery()
                        .must(QueryBuilders.termQuery("UseState", UseCouponState.Normal.getCode()))
                        .must(QueryBuilders.rangeQuery("OverdueTime")
                                .gt(nowNormal));
                queryList.add(normalQuery);
                break;
            case Expire:
                String nowExpire = LocalDateTime.now().format(DateTimeFormatter.ofPattern(dateTimeFormat));
                /**
                 * 已过期的券有两种情况
                 * 1. 已处于过期状态
                 * 2. 处于未使用但是到了过期时间
                 */
                TermQueryBuilder expireQuery = QueryBuilders.termQuery("UseState", UseCouponState.Expire.getCode());
                BoolQueryBuilder normalOverQuery = QueryBuilders.boolQuery()
                        .must(QueryBuilders.termQuery("UseState", UseCouponState.Normal.getCode()))
                        .must(QueryBuilders.rangeQuery("OverdueTime")
                                .lte(nowExpire));
                BoolQueryBuilder overQuery = QueryBuilders.boolQuery()
                        .should(expireQuery)
                        .should(normalOverQuery);
                queryList.add(overQuery);
                break;
            default:
                BoolQueryBuilder defaultQuery = QueryBuilders.boolQuery()
                        .must(QueryBuilders.termQuery("UseState", useState.getCode()));
                queryList.add(defaultQuery);
                break;
        }
    }
}
