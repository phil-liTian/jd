package com.jd.mallcoo.cardvoucher.mp.repository.es;

import com.jd.mallcoo.cardvoucher.common.utils.BaseNumberUtil;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.common.utils.JsonEsUtil;
import com.jd.mallcoo.cardvoucher.contract.common.Tuple;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.UseDetailExportParam;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.VoucherDetailsListView;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.VoucherDetailsListViewBase;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.VoucherDetailsListViewNoNumber;
import com.jd.mallcoo.cardvoucher.contract.enums.MPLevelType;
import com.jd.mallcoo.cardvoucher.contract.enums.PageType;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.enums.Basic.LevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.mp.repository.util.HandleCouponHelper;
import org.elasticsearch.action.search.SearchRequest;
import org.elasticsearch.client.RequestOptions;
import org.elasticsearch.client.core.CountRequest;
import org.elasticsearch.client.core.CountResponse;
import org.elasticsearch.index.query.BoolQueryBuilder;
import org.elasticsearch.index.query.QueryBuilder;
import org.elasticsearch.index.query.QueryBuilders;
import org.elasticsearch.search.builder.SearchSourceBuilder;
import org.elasticsearch.search.sort.SortOrder;
import org.elasticsearch.client.RestHighLevelClient;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.io.IOException;
import java.time.ZoneId;
import java.time.ZoneOffset;
import java.util.ArrayList;
import java.util.List;

/**
 * 券-ES-异步仓储
 * 对应 C#: CardVoucherInfoRepositoryAsync_ES (Mc.CardVoucher.MP.Repository.Info)
 */
@Repository
public class CardVoucherInfoESRepository {

    private static final Logger log = LoggerFactory.getLogger(CardVoucherInfoESRepository.class);

    @Autowired
    private RestHighLevelClient restHighLevelClient;

    private static final String INDEX_NAME = "cardvoucherinfo";

    /**
     * 券核销分页查询[后台]
     *
     * @param param 查询参数
     * @return Tuple(列表, 总数)
     */
    public Tuple getMPVerificationPageList(VoucherDetailsListViewBase param) throws IOException {
        return getPageList(param);
    }

    /**
     * 分页查询[后台]-页码分页
     *
     * @param param 券明细查询条件DTO
     * @return Tuple(列表, 总数)
     */
    public Tuple getPageList(VoucherDetailsListViewBase param) throws IOException {
        BoolQueryBuilder filter = getSelectWhere(param);
        SearchSourceBuilder builder = new SearchSourceBuilder();
        builder.sort("ID", SortOrder.DESC);
        builder.from((param.getPageIndex() - 1) * param.getPageSize());
        builder.size(param.getPageSize());
        builder.query(filter);

        SearchRequest request = new SearchRequest().indices(INDEX_NAME).source(builder);
        log.info("ES query index: {}, body: {}", INDEX_NAME, builder.toString());
        var response = restHighLevelClient.search(request, RequestOptions.DEFAULT);
        log.info("ES response totalHits: {}, hitsCount: {}",
                response.getHits().getTotalHits().value,
                response.getHits().getHits().length);
        long totalCount = getTotalCount(filter);

        var hits = response.getHits();
        List<CardVoucherInfo> dataList = new ArrayList<>();
        for (org.elasticsearch.search.SearchHit hit : hits.getHits()) {
            String source = hit.getSourceAsString();
            log.info("ES hit source: {}", source);
            CardVoucherInfo data = JsonEsUtil.string2Obj(source, CardVoucherInfo.class);
            if (data == null) {
                log.warn("ES hit deserialization failed for source: {}", source);
            }
            dataList.add(data);
        }
        return new Tuple<>(HandleCouponHelper.handleCouponList(dataList), totalCount);
    }

    /**
     * 获取符合条件的总条数
     *
     * @param builder
     * @return
     * @throws IOException
     */
    private long getTotalCount(QueryBuilder builder) throws IOException {
        CountRequest countRequest = new CountRequest().indices(INDEX_NAME).query(builder);
        CountResponse countResponse = restHighLevelClient.count(countRequest, RequestOptions.DEFAULT);
        return countResponse.getCount();
    }

    /**
     * 分页查询[后台]-无页码分页（上一页下一页）
     *
     * @param param 券明细查询条件DTO
     * @return Tuple(列表, 总数)
     */
    public Tuple<List<CardVoucherInfo>, Long> getPageWithOutPageNumber(VoucherDetailsListViewNoNumber param) throws IOException {
        BoolQueryBuilder filter = getSelectWhere(param);
        long sumCount = getTotalCount(filter);
        if (BaseNumberUtil.lteZero(sumCount)) {
            return new Tuple<>(new java.util.ArrayList<>(), 0L);
        }

        SortOrder sortOrder = getPageWhere(param);
        SearchSourceBuilder builder = new SearchSourceBuilder();
        builder.query(filter);
        builder.from(0);
        builder.size(param.getPageSize());

        if (sortOrder == SortOrder.ASC) {
            builder.sort("ID", SortOrder.ASC);
        } else {
            builder.sort("ID", SortOrder.DESC);
        }

        if (BaseNumberUtil.gtZero(param.getPageID())) {
            if (param.getPageType() == PageType.PrevPage.getCode()) {
                filter.must(QueryBuilders.rangeQuery("ID").gt(param.getPageID()));
            } else if (param.getPageType() == PageType.NextPage.getCode()) {
                filter.must(QueryBuilders.rangeQuery("ID").lt(param.getPageID()));
            }
            builder.query(filter);
        }

        SearchRequest request = new SearchRequest().indices(INDEX_NAME).source(builder);
        var response = restHighLevelClient.search(request, RequestOptions.DEFAULT);

        var hits = response.getHits();
        List<CardVoucherInfo> dataList = new ArrayList<>();
        for (org.elasticsearch.search.SearchHit hit : hits.getHits()) {
            String source = hit.getSourceAsString();
            CardVoucherInfo data = JsonEsUtil.string2Obj(source, CardVoucherInfo.class);
            dataList.add(data);
        }

        if (sortOrder == SortOrder.ASC) {
            java.util.Collections.reverse(dataList);
        }

        return new Tuple<>(HandleCouponHelper.handleCouponList(dataList), sumCount);
    }

    /**
     * 获取分页处理
     *
     * @param param 查询参数
     * @return 排序方向
     */
    private SortOrder getPageWhere(VoucherDetailsListViewNoNumber param) {
        PageType pageType = CommonEnum.getEnum(param.getPageType(), PageType.class);
        switch (pageType) {
            case HomePage:
                return SortOrder.DESC;
            case PrevPage:
                return SortOrder.ASC;
            case NextPage:
                return SortOrder.DESC;
            case EndPage:
                return SortOrder.ASC;
            default:
                return SortOrder.DESC;
        }
    }

    /**
     * 券明细列表导出查询
     *
     * @param selectWhereJson 查询条件JSON
     * @param limit           限制数量
     * @param searchAfterID   搜索起始ID
     * @return Tuple(列表, 总数)
     */
    public Tuple getExportList(String selectWhereJson, int limit, Long searchAfterID) throws IOException {
        BoolQueryBuilder filter = QueryBuilders.boolQuery();
        filter.must(QueryBuilders.wrapperQuery(selectWhereJson));

        SearchSourceBuilder builder = new SearchSourceBuilder();
        builder.query(filter);
        builder.from(0);
        builder.size(limit);
        builder.sort("ID", SortOrder.DESC);

        if (searchAfterID != null) {
            filter.must(QueryBuilders.rangeQuery("ID").lt(searchAfterID));
            builder.query(filter);
        }

        SearchRequest request = new SearchRequest().indices(INDEX_NAME).source(builder);
        var response = restHighLevelClient.search(request, RequestOptions.DEFAULT);

        var hits = response.getHits();
        List<CardVoucherInfo> dataList = new ArrayList<>();
        for (org.elasticsearch.search.SearchHit hit : hits.getHits()) {
            String source = hit.getSourceAsString();
            CardVoucherInfo data = JsonEsUtil.string2Obj(source, CardVoucherInfo.class);
            dataList.add(data);
        }
        long total = hits.getTotalHits().value;

        return new Tuple<>(HandleCouponHelper.handleCouponList(dataList), total);
    }

    /**
     * 获取要导出的总数量
     *
     * @param selectWhereJson 查询条件JSON
     * @return 数量
     */
    public long getExportCount(String selectWhereJson) throws IOException {
        BoolQueryBuilder filter = QueryBuilders.boolQuery();
        filter.must(QueryBuilders.wrapperQuery(selectWhereJson));
        CountRequest countRequest = new CountRequest().indices(INDEX_NAME).query(filter);
        CountResponse countResponse = restHighLevelClient.count(countRequest, RequestOptions.DEFAULT);
        return countResponse.getCount();
    }

    /**
     * 获取查询条件拼接成的json字符串
     *
     * @param param 券明细查询条件DTO
     * @return json字符串
     */
    public String getSelectWhereJson(VoucherDetailsListViewBase param) {
        BoolQueryBuilder filter = getSelectWhere(param);
        return filter.toString();
    }

    /**
     * 获取查询条件
     *
     * @param param 券明细查询条件DTO
     * @return 查询条件
     */
    private BoolQueryBuilder getSelectWhere(VoucherDetailsListViewBase param) {
        BoolQueryBuilder query = QueryBuilders.boolQuery();
        final String keyword = ".keyword";

        // 商场层和集团层和商户层处理
        if (BaseNumberUtil.eq(param.getMpLevelType(), MPLevelType.Mall.getCode())) {
            query.must(QueryBuilders.termQuery("MallID", param.getMallID()));
        } else if (BaseNumberUtil.eq(param.getMpLevelType(), MPLevelType.Group.getCode())) {
            query.must(QueryBuilders.termQuery("GroupID", param.getGroupID()));
            query.must(QueryBuilders.termQuery("LevelType", LevelType.Group.getCode()));
        } else {
            query.must(QueryBuilders.termQuery("MallID", param.getMallID()));
            query.must(QueryBuilders.termQuery("ShopID", param.getShopID()));
            query.must(QueryBuilders.termQuery("LevelType", LevelType.Shop.getCode()));
        }

        // 券模板ID搜索处理
        if (BaseNumberUtil.gtZero(param.getCardVoucherRuleID()) || BaseNumberUtil.eq(param.getCardVoucherRuleID(), -1L)) {
            query.must(QueryBuilders.termQuery("CouponCenterRuleID", param.getCardVoucherRuleID()));
        }
        if (BaseNumberUtil.gtZero(param.getGroupRuleID()) || BaseNumberUtil.eq(param.getGroupRuleID(), -1L)) {
            query.must(QueryBuilders.termQuery("GroupRuleID", param.getGroupRuleID()));
        }

        // 各种时间查询（ES存储ISO字符串格式，LocalDateTime按东八区处理后转UTC）
        if (param.getCreateTimeBegin() != null) {
            query.must(QueryBuilders.rangeQuery("CreateTime").gte(param.getCreateTimeBegin().atZone(ZoneId.of("Asia/Shanghai")).toInstant().toString()));
        }
        if (param.getCreateTimeEnd() != null) {
            query.must(QueryBuilders.rangeQuery("CreateTime").lte(param.getCreateTimeEnd().atZone(ZoneId.of("Asia/Shanghai")).toInstant().toString()));
        }
        if (param.getOperatorTimeBegin() != null) {
            query.must(QueryBuilders.rangeQuery("OperatorTime").gte(param.getOperatorTimeBegin().atZone(ZoneId.of("Asia/Shanghai")).toInstant().toString()));
        }
        if (param.getOperatorTimeEnd() != null) {
            query.must(QueryBuilders.rangeQuery("OperatorTime").lte(param.getOperatorTimeEnd().atZone(ZoneId.of("Asia/Shanghai")).toInstant().toString()));
        }
        if (param.getOverdueTimeBegin() != null) {
            query.must(QueryBuilders.rangeQuery("OverdueTime").gte(param.getOverdueTimeBegin().atZone(ZoneId.of("Asia/Shanghai")).toInstant().toString()));
        }
        if (param.getOverdueTimeEnd() != null) {
            query.must(QueryBuilders.rangeQuery("OverdueTime").lte(param.getOverdueTimeEnd().atZone(ZoneId.of("Asia/Shanghai")).toInstant().toString()));
        }
        if (param.getReceiveTimeBegin() != null) {
            query.must(QueryBuilders.rangeQuery("ReceiveTime").gte(param.getReceiveTimeBegin().atZone(ZoneId.of("Asia/Shanghai")).toInstant().toString()));
        }
        if (param.getReceiveTimeEnd() != null) {
            query.must(QueryBuilders.rangeQuery("ReceiveTime").lte(param.getReceiveTimeEnd().atZone(ZoneId.of("Asia/Shanghai")).toInstant().toString()));
        }
        if (param.getEnableTimeBegin() != null) {
            query.must(QueryBuilders.rangeQuery("EnableTime").gte(param.getEnableTimeBegin().atZone(ZoneId.of("Asia/Shanghai")).toInstant().toString()));
        }
        if (param.getEnableTimeEnd() != null) {
            query.must(QueryBuilders.rangeQuery("EnableTime").lte(param.getEnableTimeEnd().atZone(ZoneId.of("Asia/Shanghai")).toInstant().toString()));
        }

        // 用户
        if (BaseNumberUtil.gtZero(param.getUserID())) {
            query.must(QueryBuilders.termQuery("UserID", param.getUserID()));
        }
        if (param.getMobile() != null && !param.getMobile().isEmpty()) {
            query.must(QueryBuilders.termQuery("Mobile" + keyword, param.getMobile()));
        }
        if (param.getNickName() != null && !param.getNickName().isEmpty()) {
            query.must(QueryBuilders.termQuery("NickName" + keyword, param.getNickName()));
        }

        if (param.getName() != null && !param.getName().isEmpty()) {
            query.must(QueryBuilders.termQuery("Name" + keyword, param.getName()));
        }

        if (param.getReceiveState() > 0) {
            query.must(QueryBuilders.termQuery("ReceiveState", param.getReceiveState()));
        }

        if (param.getState() > 0) {
            query.must(QueryBuilders.termQuery("State", param.getState()));
        } else {
            query.mustNot(QueryBuilders.termQuery("State", com.jd.mallcoo.cardvoucher.enums.State.Deleted.getCode()));
        }

        // 使用状态过滤
        getUseStateFilter(query, param.getUseState());

        if (param.getVCode() != null && !param.getVCode().isEmpty()) {
            query.must(QueryBuilders.termQuery("VCode" + keyword, param.getVCode()));
        }

        if (param.getVerification() > 0) {
            query.must(QueryBuilders.termQuery("Verification", param.getVerification()));
        }

        if (param.getVerificationSource() > 0) {
            query.must(QueryBuilders.termQuery("VerificationSource", param.getVerificationSource()));
        }

        if (param.getType() != null && param.getType() > 0) {
            query.must(QueryBuilders.termQuery("Type", param.getType()));
        }

        if (param.getPutInChannelIDs() != null && !param.getPutInChannelIDs().isEmpty()) {
            query.must(QueryBuilders.termsQuery("PICID", param.getPutInChannelIDs()));
        }

        if (param.getThirdPartyIDs() != null && !param.getThirdPartyIDs().isEmpty()) {
            query.must(QueryBuilders.termsQuery("ThirdPartyID" + keyword, param.getThirdPartyIDs()));
        }

        // 发券名称
        if (param.getThirdPartyName() != null && !param.getThirdPartyName().isEmpty()) {
            query.must(QueryBuilders.termQuery("ThirdPartyName" + keyword, param.getThirdPartyName()));
        }

        if (param.getThirdPartyItemIDs() != null && !param.getThirdPartyItemIDs().isEmpty()) {
            query.must(QueryBuilders.termsQuery("TPIID" + keyword, param.getThirdPartyItemIDs()));
        }

        if (param.getBussinessIDs() != null && !param.getBussinessIDs().isEmpty()) {
            query.must(QueryBuilders.termsQuery("BussinessID" + keyword, param.getBussinessIDs()));
        }

        if (param.getTraceIDs() != null && !param.getTraceIDs().isEmpty()) {
            query.must(QueryBuilders.termsQuery("TraceID" + keyword, param.getTraceIDs()));
        }

        // 核销商场/商户名称、核销人名称
        if (param.getOperatorName() != null && !param.getOperatorName().isEmpty()) {
            query.must(QueryBuilders.termQuery("OperatorName" + keyword, param.getOperatorName()));
        }

        if (param.getOperatorMallOrShopIDList() != null && !param.getOperatorMallOrShopIDList().isEmpty()) {
            BoolQueryBuilder mallOrShopQuery = QueryBuilders.boolQuery();
            for (Long operatorMallOrShopID : param.getOperatorMallOrShopIDList()) {
                if (operatorMallOrShopID == null) {
                    continue;
                }
                mallOrShopQuery.should(QueryBuilders.termQuery("OperatorMallID", operatorMallOrShopID));
                mallOrShopQuery.should(QueryBuilders.termQuery("OperatorShopID", operatorMallOrShopID));
            }
            mallOrShopQuery.minimumShouldMatch(1);
            query.must(mallOrShopQuery);
        }

        if (param.getPlatformType() > 0) {
            query.must(QueryBuilders.termQuery("PlatformType", param.getPlatformType()));
        }

        if (param.getPutInLevelType() > 0) {
            query.must(QueryBuilders.termQuery("PutInLevelType", param.getPutInLevelType()));
        }

        com.jd.mallcoo.cardvoucher.enums.Basic.BlevelType blevelType = CommonEnum.getEnum(
                param.getBlevelType(),
                com.jd.mallcoo.cardvoucher.enums.Basic.BlevelType.class
        );
        if (blevelType != null) {
            switch (blevelType) {
                case Mall:
                    query.must(QueryBuilders.termQuery("LevelType", LevelType.Mall.getCode()));
                    query.must(QueryBuilders.termQuery("CreateLevelType", com.jd.mallcoo.cardvoucher.enums.Basic.CreateLevelType.OneSelf.getCode()));
                    break;
                case GroupToMall:
                    query.must(QueryBuilders.termQuery("LevelType", LevelType.Group.getCode()));
                    query.must(QueryBuilders.termQuery("CreateLevelType", com.jd.mallcoo.cardvoucher.enums.Basic.CreateLevelType.Distribution.getCode()));
                    break;
                case Shop:
                    query.must(QueryBuilders.termQuery("LevelType", LevelType.Shop.getCode()));
                    query.must(QueryBuilders.termQuery("CreateLevelType", com.jd.mallcoo.cardvoucher.enums.Basic.CreateLevelType.OneSelf.getCode()));
                    break;
                case Shop_And_ShopToMall:
                    query.must(QueryBuilders.termQuery("LevelType", LevelType.Shop.getCode()));
                    break;
                default:
                    break;
            }
        }

        if (param.getJoinMallIDList() != null && !param.getJoinMallIDList().isEmpty()) {
            query.must(QueryBuilders.termsQuery("JoinMallIDList", param.getJoinMallIDList()));
        }

        if (param.getSendMallIDList() != null && !param.getSendMallIDList().isEmpty()) {
            query.must(QueryBuilders.termsQuery("MallID", param.getSendMallIDList()));
        }

        if (param.getOperatorMallIDIDList() != null && !param.getOperatorMallIDIDList().isEmpty()) {
            query.must(QueryBuilders.termsQuery("OperatorMallID", param.getOperatorMallIDIDList()));
        }

        if (param.getIsDonation() != null) {
            query.must(QueryBuilders.termQuery("IsDonation", param.getIsDonation()));
        }

        if (param.getCombination() != null && !param.getCombination().trim().isEmpty()) {
            String combination = param.getCombination().trim();
            BoolQueryBuilder mvnQuery = QueryBuilders.boolQuery()
                    .should(QueryBuilders.termQuery("Mobile" + keyword, combination))
                    .should(QueryBuilders.termQuery("VCode" + keyword, combination))
                    .should(QueryBuilders.termQuery("Name" + keyword, combination));
            mvnQuery.minimumShouldMatch(1);
            query.must(mvnQuery);
        }

        return query;
    }

    /**
     * 券表通用的使用状态查询条件拼接
     *
     * @param query    查询构建器
     * @param useState 券使用状态
     */
    private void getUseStateFilter(BoolQueryBuilder query, Integer useState) {
        // 根据使用状态添加过滤条件
        if (useState != null && !useState.equals(UseCouponState.None.getCode())) {
            query.must(QueryBuilders.termQuery("UseState", useState));
        }
    }

    /**
     * 猫管家券核销列表导出任务用 - 分页查询数据
     *
     * @param request   查询条件
     * @param pageIndex 页码
     * @param pageSize  每页大小
     * @return 券列表
     */
    public List<CardVoucherInfo> getUseDetailList(UseDetailExportParam request, int pageIndex, int pageSize) throws IOException {
        BoolQueryBuilder query = getUseDetailListFilter(request);
        int skipCount = (pageIndex - 1) * pageSize;

        SearchSourceBuilder builder = new SearchSourceBuilder();
        builder.query(query);
        builder.from(pageIndex - 1);
        builder.size(pageSize);
        builder.sort("OperatorTime", SortOrder.DESC);

        SearchRequest searchRequest = new SearchRequest().indices(INDEX_NAME).source(builder);
        var response = restHighLevelClient.search(searchRequest, RequestOptions.DEFAULT);

        var hits = response.getHits();
        List<CardVoucherInfo> dataList = new ArrayList<>();
        for (org.elasticsearch.search.SearchHit hit : hits.getHits()) {
            String source = hit.getSourceAsString();
            CardVoucherInfo data = JsonEsUtil.string2Obj(source, CardVoucherInfo.class);
            dataList.add(data);
        }
        return dataList;
    }

    /**
     * 猫管家券核销列表导出任务用 - 总数据量
     *
     * @param request 查询条件
     * @return 数量
     */
    public long getUseDetailListTotalCount(UseDetailExportParam request) throws IOException {
        BoolQueryBuilder query = getUseDetailListFilter(request);
        CountRequest countRequest = new CountRequest().indices(INDEX_NAME).query(query);
        CountResponse countResponse = restHighLevelClient.count(countRequest, RequestOptions.DEFAULT);
        return countResponse.getCount();
    }

    /**
     * 猫管家券核销列表导出任务用 - 获取查询条件
     *
     * @param request 查询条件
     * @return 查询构建器
     */
    private BoolQueryBuilder getUseDetailListFilter(UseDetailExportParam request) {
        BoolQueryBuilder query = QueryBuilders.boolQuery()
                .must(QueryBuilders.termQuery("OperatorMallID", request.getMallID()))
                .must(QueryBuilders.termQuery("OperatorShopID", request.getShopID()))
                .must(QueryBuilders.termQuery("Verification", request.getVerification()))
                .must(QueryBuilders.termQuery("UseState", UseCouponState.Used.getCode()));

        if (request.getOperatorTimeBegin() != null) {
            query.must(QueryBuilders.rangeQuery("OperatorTime").gte(request.getOperatorTimeBegin().atZone(ZoneId.of("Asia/Shanghai")).toInstant().toString()));
        }
        if (request.getOperatorTimeEnd() != null) {
            query.must(QueryBuilders.rangeQuery("OperatorTime").lte(request.getOperatorTimeEnd().atZone(ZoneId.of("Asia/Shanghai")).toInstant().toString()));
        }

        return query;
    }


}

