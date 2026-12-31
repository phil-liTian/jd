package com.jd.mallcoo.service.core.repository.coupon;

import com.jd.mallcoo.common.utils.EsUtil;
import com.jd.mallcoo.common.utils.JsonEsUtil;
import com.jd.mallcoo.enums.info.CouponChangeType;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.pojo.info.CouponLifeCycle;
import org.elasticsearch.action.search.SearchRequest;
import org.elasticsearch.action.search.SearchResponse;
import org.elasticsearch.client.RequestOptions;
import org.elasticsearch.client.RestHighLevelClient;
import org.elasticsearch.index.query.BoolQueryBuilder;
import org.elasticsearch.index.query.QueryBuilder;
import org.elasticsearch.index.query.QueryBuilders;
import org.elasticsearch.index.query.RangeQueryBuilder;
import org.elasticsearch.search.SearchHit;
import org.elasticsearch.search.builder.SearchSourceBuilder;
import org.elasticsearch.search.sort.SortOrder;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;
import org.springframework.stereotype.Service;

import java.io.IOException;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;

/**
 * 券生命周期表 - es仓储
 */
@Repository
public class CouponLifeCycle_ESRepository {
    private final Logger logger = LoggerFactory.getLogger(getClass());

    private static final String INDEX_NAME = "couponlifecycle";

    @Autowired
    private RestHighLevelClient restHighLevelClient;

    /**
     * 获取指定商场-商户 下指定操作的分页列表
     *
     * @param mallID    猫酷商场ID
     * @param shopID    猫酷商户ID
     * @param changeType 操作类别
     * @param pageSize  每页展示条数
     * @param pageIndex 当前页码
     * @return 券生命周期列表
     */
    public List<CouponLifeCycle> getCancelUseList(long mallID, long shopID, CouponChangeType changeType, int pageSize, int pageIndex) {
        List<QueryBuilder> queryList = new ArrayList<>();
        queryList.add(QueryBuilders.termQuery("MallID", mallID));
        queryList.add(QueryBuilders.termQuery("ShopID", shopID));
        queryList.add(QueryBuilders.termQuery("ChangeType", changeType.getCode()));

        // 当 pageIndex <= 2时，增加默认的时间范围查询（最近3个月），如果查询出的数据量 >= pageSize 则直接使用，如果 < pageSize，则将默认时间范围放开到最近2年再查一次
        if (pageIndex > 2) {
            return getCancelUseListWithDateRangeAsync(queryList, pageSize, pageIndex, LocalDateTime.now().minusMonths(6));
        }
        LocalDateTime startTime = LocalDateTime.now().minusMonths(3);
        List<CouponLifeCycle> data = getCancelUseListWithDateRangeAsync(queryList, pageSize, pageIndex, startTime);
        //TODO 临时去掉最近2年的
        //if (data.size() < pageSize) {
        //    startTime = LocalDateTime.now().minusYears(2);
        //    data = getCancelUseListWithDateRangeAsync(queryList, pageSize, pageIndex, startTime);
        //}
        return data;
    }

    /**
     * 当 pageIndex <= 2时，增加默认的时间范围查询（最近3个月），如果查询出的数据量 >= pageSize 则直接使用，如果 < pageSize，则将默认时间范围放开到最近2年再查一次
     *
     * @param queryList 查询条件列表
     * @param pageSize  每页大小
     * @param pageIndex 当前页码
     * @param startTime 开始时间
     * @return 券生命周期列表
     */
    private List<CouponLifeCycle> getCancelUseListWithDateRangeAsync(List<QueryBuilder> queryList, int pageSize, int pageIndex, LocalDateTime startTime) {
        if (startTime != null) {
            queryList.add(QueryBuilders.rangeQuery("ChangeTime").gte(EsUtil.localDateTimeToString(startTime)));
        }

        BoolQueryBuilder boolQuery = QueryBuilders.boolQuery();
        for (QueryBuilder query : queryList) {
            boolQuery.filter(query);
        }

        SearchSourceBuilder builder = new SearchSourceBuilder();
        builder.query(boolQuery);
        int skipCount = (pageIndex - 1) * pageSize;
        builder.from(skipCount);
        builder.size(pageSize);
        builder.sort("ChangeTime", SortOrder.DESC);

        SearchRequest searchRequest = new SearchRequest().indices(INDEX_NAME).source(builder);
        SearchResponse response = null;
        try {
            response = restHighLevelClient.search(searchRequest, RequestOptions.DEFAULT);
        } catch (IOException e) {
            logger.error("getCancelUseListWithDateRangeAsync Error：" + e.toString());
        }

        List<CouponLifeCycle> dataList = new ArrayList<>();
        for (SearchHit hit : response.getHits().getHits()) {
            String source = hit.getSourceAsString();
            CouponLifeCycle data = JsonEsUtil.string2Obj(source, CouponLifeCycle.class);
            dataList.add(data);
        }
        return dataList;
    }

    /**
     * 获取指定券的全部生命周期数据
     *
     * @param mallID 商场ID
     * @param cviID  券ID
     * @return 券生命周期列表
     */
    public List<CouponLifeCycle> getListByCVIID(long mallID, long cviID) {
        BoolQueryBuilder filter = QueryBuilders.boolQuery();
        filter.must(QueryBuilders.termQuery("MallID", mallID));
        filter.must(QueryBuilders.termQuery("CVIID", cviID));

        SearchSourceBuilder builder = new SearchSourceBuilder();
        builder.query(filter);
        builder.size(50);
        builder.sort("ChangeTime", SortOrder.DESC);

        SearchRequest searchRequest = new SearchRequest().indices(INDEX_NAME).source(builder);
        SearchResponse response = null;
        try {
            response = restHighLevelClient.search(searchRequest, RequestOptions.DEFAULT);
        } catch (IOException e) {
            logger.error("getListByCVIID Error：" + e.toString());
        }

        List<CouponLifeCycle> dataList = new ArrayList<>();
        for (SearchHit hit : response.getHits().getHits()) {
            String source = hit.getSourceAsString();
            CouponLifeCycle data = JsonEsUtil.string2Obj(source, CouponLifeCycle.class);
            dataList.add(data);
        }
        return dataList;
    }
}