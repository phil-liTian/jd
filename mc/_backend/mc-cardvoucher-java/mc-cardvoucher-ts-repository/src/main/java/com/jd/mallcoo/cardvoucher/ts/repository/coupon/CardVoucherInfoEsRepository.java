package com.jd.mallcoo.cardvoucher.ts.repository.coupon;

import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.enums.Basic.ReceiveState;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.common.utils.JsonEsUtil;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.repository.common.CardVoucherInfoEsUtil;
import org.elasticsearch.action.DocWriteResponse;
import org.elasticsearch.action.delete.DeleteRequest;
import org.elasticsearch.action.search.SearchRequest;
import org.elasticsearch.client.RequestOptions;
import org.elasticsearch.client.RestHighLevelClient;
import org.elasticsearch.common.unit.TimeValue;
import org.elasticsearch.search.builder.SearchSourceBuilder;
import org.elasticsearch.search.sort.SortOrder;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;


import java.time.LocalDateTime;
import java.time.ZoneOffset;
import java.util.ArrayList;
import java.util.List;


/**
 * 券表 - es - 异步仓储
 * 对应 C#: CardVoucherInfoRepository_ES
 */
@Repository
public class CardVoucherInfoEsRepository {

    private static final String DATE_TIME_FORMAT = "yyyy-MM-dd'T'HH:mm:ss.SSS'Z'";

    @Autowired
    private RestHighLevelClient restHighLevelClient;

    private static final String INDEX_NAME = "cardvoucherinfo";

    /**
     * 删除指定ID的券数据文档
     *
     * @param couponId 券ID
     */
    public void deleteById(long couponId) {
        try {

            DeleteRequest deleteRequest = new DeleteRequest(INDEX_NAME);
            deleteRequest.id(String.valueOf(couponId));
            deleteRequest.timeout(TimeValue.timeValueMinutes(2));

            var deleteResponse = restHighLevelClient.delete(deleteRequest, RequestOptions.DEFAULT);

            if (deleteResponse.getResult() == DocWriteResponse.Result.NOT_FOUND) {
                System.out.println("未找到需要删除的数据");
            }
        } catch (Exception ex) {
        }
    }

    /**
     * 获取即将过期的券【券过期推送服务使用】
     *
     * @param overdueTime 过期时间
     * @param tpList      券类型列表
     * @param mallId      商场ID
     * @param id          当前页最小ID[因为是倒序](首页则填写0)
     * @return 券信息列表
     */
    public List<CardVoucherInfo> getExpiredCouponAll(LocalDateTime overdueTime, List<Integer> tpList, long mallId, long id) throws Exception {
        List<org.elasticsearch.index.query.QueryBuilder> queryList = new ArrayList<>();

        // 商场ID
        queryList.add(org.elasticsearch.index.query.QueryBuilders.termQuery("MallID", mallId));
        // 状态
        queryList.add(org.elasticsearch.index.query.QueryBuilders.termQuery("State", State.Normal.getCode()));
        // 领取状态
        queryList.add(org.elasticsearch.index.query.QueryBuilders.termQuery("ReceiveState", ReceiveState.Receive.getCode()));

        // 使用状态
        CardVoucherInfoEsUtil.getUseStateFilter(queryList, UseCouponState.Normal, DATE_TIME_FORMAT);

        // 过期时间
        String overdueTimeStr = overdueTime.toInstant(ZoneOffset.UTC).toString();
        String overdueTimeEndStr = overdueTime.plusDays(1).toInstant(ZoneOffset.UTC).toString();
        queryList.add(org.elasticsearch.index.query.QueryBuilders.rangeQuery("OverdueTime")
                .gte(overdueTimeStr).lte(overdueTimeEndStr));

        // 券类别
        if (tpList != null && !tpList.isEmpty()) {
            org.elasticsearch.index.query.BoolQueryBuilder typeQuery = org.elasticsearch.index.query.QueryBuilders.boolQuery();
            for (Integer type : tpList) {
                typeQuery.should(org.elasticsearch.index.query.QueryBuilders.termQuery("Type", type));
            }
            queryList.add(typeQuery);
        }

        // ID分页
        queryList.add(org.elasticsearch.index.query.QueryBuilders.rangeQuery("ID").gt(id));

        SearchSourceBuilder builder = new SearchSourceBuilder();
        // 构建bool查询
        org.elasticsearch.index.query.BoolQueryBuilder boolQuery = org.elasticsearch.index.query.QueryBuilders.boolQuery();
        for (org.elasticsearch.index.query.QueryBuilder qb : queryList) {
            boolQuery.filter(qb);
        }
        SearchSourceBuilder query = builder.query(boolQuery);
        // includes
        org.elasticsearch.search.fetch.subphase.FetchSourceContext sourceContext = new org.elasticsearch.search.fetch.subphase.FetchSourceContext(
                true,
                new String[]{"ID", "UserID", "Name", "EnableTime", "OverdueTime", "Type"},
                null);
        query.size(10000);
        builder.sort("ID", SortOrder.ASC);
        SearchRequest request = new SearchRequest().indices(INDEX_NAME).source(builder);
        var response = restHighLevelClient.search(request, RequestOptions.DEFAULT);
        var hits = response.getHits();
        List<CardVoucherInfo> dataList = new ArrayList<>();
        for (org.elasticsearch.search.SearchHit hit : hits.getHits()) {
            String source = hit.getSourceAsString();
            CardVoucherInfo data = JsonEsUtil.string2Obj(source, CardVoucherInfo.class);
            dataList.add(data);
        }
        return dataList;
    }
}
