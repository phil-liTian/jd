package com.jd.mallcoo.service.core.repository.coupon;

import cn.hutool.core.collection.CollectionUtil;
import com.jd.mallcoo.common.utils.EsUtil;
import com.jd.mallcoo.common.utils.JsonEsUtil;
import com.jd.mallcoo.common.utils.Tuple;
import com.jd.mallcoo.enums.basic.UseCouponState;
import com.jd.mallcoo.enums.basic.VerificationType;
import com.jd.mallcoo.enums.info.OperationMethod;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.service.contract.dto.v1.custom.param.GetCouponListByRuleRequest;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.param.GetMyCouponListBaseParam;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.param.GetMyCouponListParam;
import org.apache.commons.lang3.StringUtils;
import org.elasticsearch.action.search.SearchRequest;
import org.elasticsearch.action.search.SearchResponse;
import org.elasticsearch.client.RequestOptions;
import org.elasticsearch.client.RestHighLevelClient;
import org.elasticsearch.client.core.CountRequest;
import org.elasticsearch.client.core.CountResponse;
import org.elasticsearch.index.query.*;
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
 * 券-es-异步仓储
 *
 * @author wangchongfei
 * @date 2022/5/12
 */
@Repository
public class CardVoucherInfo_ESRepository {
    private final Logger logger = LoggerFactory.getLogger(getClass());

    @Autowired
    private RestHighLevelClient restHighLevelClient;


    private static final String INDEX_NAME = "cardvoucherinfo";


    /**
     * 获取某个用户下的更早的券（支持多条件查询）
     * @param request 查询参数
     * @param limit 获取数量
     * @return 券列表
     * @throws IOException
     */
    public List<CardVoucherInfo> getListByMyVeryEarlyCoupon(GetMyCouponListParam request, int limit) {
        SearchSourceBuilder builder = new SearchSourceBuilder();

        // 设置查询条件
        BoolQueryBuilder filter = getFilterByMyVeryEarlyCoupon(request);

        // 分页查询 - 根据ID分页
        if (request.getMinID() > 0) {
            filter.must(QueryBuilders.rangeQuery("ID").lt(request.getMinID()));
        } else if (request.getPageIndex() > 0) {
            int skipCount = (request.getPageIndex() - 1) * request.getPageSize();
            builder.from(skipCount);
        }

        // 排序：根据更新时间倒序
        builder.sort("UpdateTime", SortOrder.DESC);
        builder.size(limit);
        builder.query(filter);

        SearchRequest searchRequest = new SearchRequest().indices(INDEX_NAME).source(builder);
        SearchResponse response = null;
        try {
            response = restHighLevelClient.search(searchRequest, RequestOptions.DEFAULT);
        } catch (IOException e) {
            logger.error("getListByMyVeryEarlyCoupon Error：" + e.toString());
        }

        List<CardVoucherInfo> dataList = new ArrayList<>();
        for (SearchHit hit : response.getHits().getHits()) {
            String source = hit.getSourceAsString();
            CardVoucherInfo data = JsonEsUtil.string2Obj(source, CardVoucherInfo.class);
            dataList.add(data);
        }
        return dataList;
    }

    /**
     * 获取某个用户下的券列表数量（支持多条件查询）
     * @param request 查询参数
     * @return 券数量
     * @throws IOException
     */
    public long getCountByMyVeryEarlyCoupon(GetMyCouponListBaseParam request) {
        BoolQueryBuilder filter = getFilterByMyVeryEarlyCoupon(request);

        CountRequest countRequest = new CountRequest().indices(INDEX_NAME).query(filter);
        CountResponse countResponse = null;
        try {
            countResponse = restHighLevelClient.count(countRequest, RequestOptions.DEFAULT);
        } catch (IOException e) {
            logger.error("getCountByMyVeryEarlyCoupon Error：" + e.toString());
        }
        return countResponse.getCount();
    }

    /**
     * 获取某个用户下的更早的券，根据传入的多条件拼接
     * @param request 查询参数
     * @return 查询条件
     */
    private BoolQueryBuilder getFilterByMyVeryEarlyCoupon(GetMyCouponListBaseParam request) {
        BoolQueryBuilder allQuery = QueryBuilders.boolQuery();
        allQuery.must(QueryBuilders.termQuery("UserID", request.getUserID()));

        BoolQueryBuilder mallQuery = QueryBuilders.boolQuery();
        mallQuery.should(QueryBuilders.termQuery("MallID", request.getMallID()));
        mallQuery.should(QueryBuilders.termsQuery("JoinMallIDList", java.util.Collections.singleton(request.getMallID())));
        allQuery.must(mallQuery);

        // 查询券类别，4：更早历史券（不处于未使用、且数据更新时间在一年前）
        allQuery.mustNot(QueryBuilders.termQuery("UseState", UseCouponState.Normal.getCode()));

        // 更新时间在一年前
        LocalDateTime oneYearAgo = LocalDateTime.now().minusYears(1).minusDays(1).withHour(23).withMinute(59).withSecond(59);
        DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd'T'HH:mm:ss");
        String oneYearAgoStr = oneYearAgo.format(formatter);
        allQuery.must(QueryBuilders.rangeQuery("UpdateTime").lt(oneYearAgoStr));

        // 券类型集合
        if (CollectionUtil.isNotEmpty(request.getCouponTypeList())) {
            allQuery.must(QueryBuilders.termsQuery("Type", request.getCouponTypeList()));
        }

        return allQuery;
    }

    /**
     * 获取单张卡券信息
     * @param mallID 商场ID
     * @param userID 用户ID
     * @param couponID 券ID
     * @param vcode 券码
     * @return 卡券信息
     * @throws IOException
     */
    public CardVoucherInfo getVeryEarlyInfo(long mallID, long userID, long couponID, String vcode) {
        BoolQueryBuilder filter = QueryBuilders.boolQuery();

        BoolQueryBuilder mallQuery = QueryBuilders.boolQuery();
        mallQuery.should(QueryBuilders.termQuery("MallID", mallID));
        mallQuery.should(QueryBuilders.termsQuery("JoinMallIDList", java.util.Collections.singleton(mallID)));
        filter.must(mallQuery);

        if (userID > 0) {
            filter.must(QueryBuilders.termQuery("UserID", userID));
        }

        // 券主键ID 或 券码
        if (couponID > 0) {
            filter.must(QueryBuilders.termQuery("ID", couponID));
        } else {
            filter.must(QueryBuilders.termQuery("VCode", vcode));
        }

        SearchSourceBuilder builder = new SearchSourceBuilder();
        builder.query(filter);
        builder.size(1);

        SearchRequest searchRequest = new SearchRequest().indices(INDEX_NAME).source(builder);
        SearchResponse response = null;
        try {
            response = restHighLevelClient.search(searchRequest, RequestOptions.DEFAULT);
        } catch (IOException e) {
            logger.error("getVeryEarlyInfo Error：" + e.toString());
        }

        if (response.getHits().getHits().length > 0) {
            String source = response.getHits().getHits()[0].getSourceAsString();
            return JsonEsUtil.string2Obj(source, CardVoucherInfo.class);
        }
        return null;
    }

    /**
     * 根据券ID获取券基本信息
     * @param couponID 券ID
     * @return 卡券信息
     * @throws IOException
     */
    public CardVoucherInfo getBasicByID(long couponID) {
        BoolQueryBuilder filter = QueryBuilders.boolQuery();
        filter.must(QueryBuilders.termQuery("ID", couponID));

        SearchSourceBuilder builder = new SearchSourceBuilder();
        builder.query(filter);
        builder.size(1);

        SearchRequest searchRequest = new SearchRequest().indices(INDEX_NAME).source(builder);
        SearchResponse response = null;
        try {
            response = restHighLevelClient.search(searchRequest, RequestOptions.DEFAULT);
        } catch (IOException e) {
            logger.error("getBasicByID Error：" + e.toString());
        }

        if (response.getHits().getHits().length > 0) {
            String source = response.getHits().getHits()[0].getSourceAsString();
            return JsonEsUtil.string2Obj(source, CardVoucherInfo.class);
        }
        return null;
    }

    /**
     * 获取券发放统计明细 - 分页
     * @param mallID 发放商场ID
     * @param shopID 发放商户ID
     * @param cvrID 券模板ID
     * @param sendType 发放类别
     * @param startTime 发放间隔开始时间
     * @param endTime 发放间隔结束时间
     * @param pageSize 每页大小
     * @param pageIndex 当前页码
     * @return 券列表
     * @throws IOException
     */
    public List<CardVoucherInfo> getDetailSendList(long mallID, long shopID, long cvrID, OperationMethod sendType,
                                                   LocalDateTime startTime, LocalDateTime endTime, int pageSize, int pageIndex) {
        BoolQueryBuilder filter = QueryBuilders.boolQuery();
        filter.must(QueryBuilders.termQuery("MallID", mallID));
        filter.must(QueryBuilders.termQuery("SendShopID", shopID));
        filter.must(QueryBuilders.termQuery("SendType", sendType.getCode()));
        filter.must(QueryBuilders.termQuery("CouponCenterRuleID", cvrID));

        // 临时处理
        if (startTime == null) {
            startTime = LocalDateTime.now().minusMonths(1);
        }
        if (endTime == null) {
            endTime = LocalDateTime.now().plusHours(1);
        }

        // 指定时间间隔
        if (startTime != null && endTime != null) {
            filter.must(QueryBuilders.rangeQuery("CreateTime").gte(EsUtil.localDateTimeToString(startTime)));
            filter.must(QueryBuilders.rangeQuery("CreateTime").lte(EsUtil.localDateTimeToString(endTime)));
        }

        SearchSourceBuilder builder = new SearchSourceBuilder();
        builder.query(filter);
        builder.from((pageIndex - 1) * pageSize);
        builder.size(pageSize);
        builder.sort("CreateTime", SortOrder.DESC);

        SearchRequest searchRequest = new SearchRequest().indices(INDEX_NAME).source(builder);
        SearchResponse response = null;
        try {
            response = restHighLevelClient.search(searchRequest, RequestOptions.DEFAULT);
        } catch (IOException e) {
            logger.error("getDetailSendList Error：" + e.toString());
        }

        List<CardVoucherInfo> dataList = new ArrayList<>();
        for (SearchHit hit : response.getHits().getHits()) {
            String source = hit.getSourceAsString();
            CardVoucherInfo data = JsonEsUtil.string2Obj(source, CardVoucherInfo.class);
            dataList.add(data);
        }
        return dataList;
    }

    /**
     * 获取已核销券列表 - 分页
     * @param mallID 核销商场ID
     * @param shopID 核销商户ID
     * @param veriType 核销类别
     * @param cvrID 券模板ID
     * @param vcode 券码
     * @param startTime 时间段-开始时间
     * @param endTime 时间段-结束时间
     * @param pageSize 每页条数
     * @param pageIndex 当前页码
     * @return 券列表
     * @throws IOException
     */
    public List<CardVoucherInfo> getUseDetailList(long mallID, long shopID, VerificationType veriType, long cvrID,
                                                  String vcode, LocalDateTime startTime, LocalDateTime endTime, int pageSize, int pageIndex) {
        List<QueryBuilder> queryList = new ArrayList<>();
        queryList.add(QueryBuilders.termQuery("OperatorMallID", mallID));
        queryList.add(QueryBuilders.termQuery("OperatorShopID", shopID));
        queryList.add(QueryBuilders.termQuery("Verification", veriType.getCode()));
        queryList.add(QueryBuilders.termQuery("UseState", UseCouponState.Used.getCode()));

        // 按指定券模板ID查询
        if (cvrID > 0) {
            queryList.add(QueryBuilders.termQuery("CouponCenterRuleID", cvrID));
        }

        // 指定券码精确查询
        if (StringUtils.isNotBlank(vcode)) {
            queryList.add(QueryBuilders.termQuery("VCode", vcode.trim()));
        }

        // 当 pageIndex <= 2时，增加默认的时间范围查询（最近 1 个月），如果查询出的数据量 >= pageSize 则直接使用，如果 < pageSize，则将默认时间范围放开到最近 1 年再查一次
        // 入参中的精确查询都没传时才用默认的时间范围（精确查询字段：VCode、CVRID、StartTime、EndTime）
        boolean needSetDefaultDateTimeRange = StringUtils.isBlank(vcode) && cvrID < 1 && startTime == null && endTime == null;

        if (!needSetDefaultDateTimeRange || pageIndex > 2) {
            // 强制最近6个月，不可能查没有时间范围的全量数据
            if (startTime == null) {
                startTime = LocalDateTime.now().minusMonths(3);
            }
            return getUseDetailListAsync(queryList, pageSize, pageIndex, startTime, endTime);
        }

        startTime = LocalDateTime.now().minusMonths(2);
        endTime = LocalDateTime.now();
        return getUseDetailListAsync(queryList, pageSize, pageIndex, startTime, endTime);
    }

    /**
     * 查询已核销券列表（分页）
     * @param queryList 查询条件列表
     * @param pageSize 每页大小
     * @param pageIndex 当前页码
     * @param startTime 开始时间
     * @param endTime 结束时间
     * @return 券列表
     * @throws IOException
     */
    private List<CardVoucherInfo> getUseDetailListAsync(List<QueryBuilder> queryList, int pageSize, int pageIndex,
                                                        LocalDateTime startTime, LocalDateTime endTime) {
        // 指定核销时间间隔
        if (startTime != null) {
            queryList.add(QueryBuilders.rangeQuery("OperatorTime").gte(EsUtil.localDateTimeToString(startTime)));
        }
        if (endTime != null) {
            queryList.add(QueryBuilders.rangeQuery("OperatorTime").lte(EsUtil.localDateTimeToString(endTime)));
        }

        // 将生成的 elasticsearch 查询语句从must改为filter以提升性能（DBA建议）
        BoolQueryBuilder boolQuery = QueryBuilders.boolQuery();
        for (QueryBuilder query : queryList) {
            boolQuery.filter(query);
        }

        SearchSourceBuilder builder = new SearchSourceBuilder();
        builder.query(boolQuery);
        builder.from((pageIndex - 1) * pageSize);
        builder.size(pageSize);
        builder.sort("OperatorTime", SortOrder.DESC);

        SearchRequest searchRequest = new SearchRequest().indices(INDEX_NAME).source(builder);
        SearchResponse response = null;
        try {
            response = restHighLevelClient.search(searchRequest, RequestOptions.DEFAULT);
        } catch (IOException e) {
            logger.error("getUseDetailListAsync Error：" + e.toString());
        }

        List<CardVoucherInfo> dataList = new ArrayList<>();
        for (SearchHit hit : response.getHits().getHits()) {
            String source = hit.getSourceAsString();
            CardVoucherInfo data = JsonEsUtil.string2Obj(source, CardVoucherInfo.class);
            dataList.add(data);
        }
        return dataList;
    }

    /**
     * 分页获取指定券模板指定使用状态的券信息
     * @param request 接口入参
     * @return 券列表和总数
     * @throws IOException
     */
    public Tuple<Long, List<CardVoucherInfo>> getListByRule(GetCouponListByRuleRequest request) {
        BoolQueryBuilder allQuery = QueryBuilders.boolQuery();
        allQuery.must(QueryBuilders.termQuery("MallID", request.getMallID()));
        allQuery.must(QueryBuilders.termQuery("CouponCenterRuleID", request.getRuleID()));

        if (request.getUseState() > 0) {
            allQuery.must(QueryBuilders.termQuery("UseState", request.getUseState()));
        }
        if (request.getPageID() > 0) {
            allQuery.must(QueryBuilders.rangeQuery("ID").lt(request.getPageID()));
        }

        SearchSourceBuilder builder = new SearchSourceBuilder();
        builder.query(allQuery);
        builder.size(request.getPageSize());
        builder.sort("ID", SortOrder.DESC);

        SearchRequest searchRequest = new SearchRequest().indices(INDEX_NAME).source(builder);
        SearchResponse response = null;
        try {
            response = restHighLevelClient.search(searchRequest, RequestOptions.DEFAULT);
        } catch (IOException e) {
            logger.error("getListByRule Error" + e.toString());
        }

        List<CardVoucherInfo> dataList = new ArrayList<>();
        for (SearchHit hit : response.getHits().getHits()) {
            String source = hit.getSourceAsString();
            CardVoucherInfo data = JsonEsUtil.string2Obj(source, CardVoucherInfo.class);
            dataList.add(data);
        }
        return new Tuple<>(response.getHits().getTotalHits().value, dataList);
    }
}
