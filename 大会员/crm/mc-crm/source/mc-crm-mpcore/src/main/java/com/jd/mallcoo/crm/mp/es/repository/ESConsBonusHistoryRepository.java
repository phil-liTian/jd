package com.jd.mallcoo.crm.mp.es.repository;

import cn.hutool.core.collection.CollUtil;
import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.domain.ConsBonusHistoryPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.ConsBonusHistoryWrapper;
import com.jd.mallcoo.crm.mp.domain.ProjectBase;
import com.jd.mallcoo.crm.mp.es.entity.ESConsBonusHistory;
import com.jd.mallcoo.crm.mp.es.util.MobileUtil;
import com.jd.mallcoo.crm.mp.objmapping.ConsBonusHistoryMapping;
import com.jd.mallcoo.crm.mp.repository.ConsBonusHistoryRepository;
import com.jd.mallcoo.crm.mp.repository.ProjectRepository;
import org.elasticsearch.index.query.BoolQueryBuilder;
import org.elasticsearch.index.query.QueryBuilders;
import org.elasticsearch.search.sort.FieldSortBuilder;
import org.elasticsearch.search.sort.SortBuilders;
import org.elasticsearch.search.sort.SortOrder;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.PageRequest;
import org.springframework.data.elasticsearch.core.ElasticsearchRestTemplate;
import org.springframework.data.elasticsearch.core.SearchHit;
import org.springframework.data.elasticsearch.core.SearchHits;
import org.springframework.data.elasticsearch.core.query.NativeSearchQuery;
import org.springframework.data.elasticsearch.core.query.NativeSearchQueryBuilder;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import java.util.Optional;
import java.util.stream.Collectors;

/**
 * 消费积分记录ES仓储
 *
 * @author yuanchengman
 * @date 2023-01-06
 */
@Repository
public class ESConsBonusHistoryRepository extends ConsBonusHistoryRepository {
    @Autowired
    private ElasticsearchRestTemplate esRestTemplate;
    @Autowired
    private ProjectRepository projectRepository;

    @Override
    public long selectWrapperCount(ConsBonusHistoryPageQueryParam param) {
        //查询条件
        BoolQueryBuilder boolQueryBuilder = getBoolQueryBuilder(param);

        //创建查询条件构建器SearchSourceBuilder(对应ES外面的大括号)
        NativeSearchQuery nativeSearchQuery = new NativeSearchQueryBuilder()
                .withQuery(boolQueryBuilder)
                .build();

        //查询,获取查询结果
        long count = esRestTemplate.count(nativeSearchQuery, ESConsBonusHistory.class);

        return count;
    }

    @Override
    public List<ConsBonusHistoryWrapper> selectWrapperList(ConsBonusHistoryPageQueryParam param) {
        //查询条件
        BoolQueryBuilder boolQueryBuilder = getBoolQueryBuilder(param);

        //排序条件
        FieldSortBuilder fieldSortBuilder = SortBuilders.fieldSort("create_time").order(SortOrder.DESC);

        // 分页数据（查mysql页索引从1开始，查ES页索引从0开始）
        PageRequest pageRequest = PageRequest.of(param.getPageIndex() - 1, param.getPageSize());

        //创建查询条件构建器SearchSourceBuilder(对应ES外面的大括号)
        NativeSearchQuery nativeSearchQuery = new NativeSearchQueryBuilder()
                .withQuery(boolQueryBuilder)
                .withSorts(fieldSortBuilder)
                .withPageable(pageRequest)
                .build();

        //查询,获取查询结果
        SearchHits<ESConsBonusHistory> search = esRestTemplate.search(nativeSearchQuery, ESConsBonusHistory.class);

        //获取值返回
        List<ESConsBonusHistory> esConsBonusHistories = search.getSearchHits().stream().map(SearchHit::getContent).collect(Collectors.toList());
        List<ConsBonusHistoryWrapper> list = toConsBonusHistoryWrapperList(esConsBonusHistories);

        return list;
    }

    private List<ConsBonusHistoryWrapper> toConsBonusHistoryWrapperList(List<ESConsBonusHistory> esConsBonusHistories) {
        List<ConsBonusHistoryWrapper> list = new ArrayList<>();

        List<Long> projectIds = esConsBonusHistories.stream().map(ESConsBonusHistory::getProjectId).collect(Collectors.toList());
        List<ProjectBase> projects = projectRepository.selectProjectNamesById(projectIds);

        for (ESConsBonusHistory esConsBonusHistory : esConsBonusHistories) {
            ConsBonusHistoryWrapper wrapper = ConsBonusHistoryMapping.INSTANCE.toConsBonusHistoryWrapper(esConsBonusHistory);
            wrapper.setMobile(MobileUtil.getReplaceMobile(wrapper.getMobile()));
            Optional<ProjectBase> projectOpt = projects.stream().filter(t -> Objects.equals(t.getId(), esConsBonusHistory.getProjectId())).findFirst();
            projectOpt.ifPresent(projectBase -> wrapper.setProjectName(projectBase.getName()));
            list.add(wrapper);
        }

        return list;
    }

    /**
     * 组装查询条件
     *
     * @param param
     * @return
     */
    private BoolQueryBuilder getBoolQueryBuilder(ConsBonusHistoryPageQueryParam param) {
        BoolQueryBuilder boolQueryBuilder = QueryBuilders.boolQuery();
        boolQueryBuilder.filter(QueryBuilders.termQuery("group_id", param.getGroupId()));
        if (param.getProjectId() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("project_id", param.getProjectId()));
        }
        if (param.getUserId() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("user_id", param.getUserId()));
        }
        if (param.getMemberId() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("member_id", param.getMemberId()));
        }
        if (param.getBonusPoolId() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("bonus_pool_id", param.getBonusPoolId()));
        }
        if (param.getMemberPoolId() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("member_pool_id", param.getMemberPoolId()));
        }
        if (CollUtil.isNotEmpty(param.getShopIds())) {
            boolQueryBuilder.filter(QueryBuilders.termsQuery("shop_id", param.getShopIds()));
        }
        if (param.getConsBonusOrigin() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("cons_bonus_origin", param.getConsBonusOrigin()));
        }
        if (StrUtil.isNotBlank(param.getCardNo())) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("card_no.keyword", param.getCardNo()));
        }
        if (StrUtil.isNotBlank(param.getMobile())) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("mobile.keyword", param.getMobile()));
        }
        if (StrUtil.isNotBlank(param.getTradeSerialNo())) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("trade_serial_no.keyword", param.getTradeSerialNo()));
        }
        if (param.getCardTypeId() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("card_type_id", param.getCardTypeId()));
        }
        if (param.getDiscardStatus() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("discard_status", param.getDiscardStatus()));
        }
        if (param.getAuditStatus() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("audit_status", param.getAuditStatus()));
        }
        //范围查询要有头有尾，不然可能出现慢查询
        if (param.getCreateTimeStart() != null && param.getCreateTimeEnd() != null) {
            boolQueryBuilder.filter(QueryBuilders.rangeQuery("create_time").gte(param.getCreateTimeStart()).lt(param.getCreateTimeEnd()));
        }
        //范围查询要有头有尾，不然可能出现慢查询
        if (param.getTradeTimeStart() != null && param.getTradeTimeEnd() != null) {
            boolQueryBuilder.filter(QueryBuilders.rangeQuery("trade_time").gte(param.getTradeTimeStart()).lt(param.getTradeTimeEnd()));
        }
        if (param.getAmountStart() != null) {
            boolQueryBuilder.filter(QueryBuilders.rangeQuery("amount").gte(param.getAmountStart()));
        }
        if (param.getAmountEnd() != null) {
            boolQueryBuilder.filter(QueryBuilders.rangeQuery("amount").lte(param.getAmountEnd()));
        }
        boolQueryBuilder.filter(QueryBuilders.termQuery("biz_status", BizStatusEnum.NORMAL.getCode()));

        return boolQueryBuilder;
    }
}
