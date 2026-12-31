package com.jd.mallcoo.crm.mp.es.repository;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.crm.enums.AuditStatusEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.domain.BonusHistoryUserAuditPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.BonusHistoryUserPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.BonusHistoryUserWrapper;
import com.jd.mallcoo.crm.mp.es.entity.ESBonusHistoryUser;
import com.jd.mallcoo.crm.mp.es.util.MobileUtil;
import com.jd.mallcoo.crm.mp.objmapping.BonusHistoryUserMapping;
import com.jd.mallcoo.crm.mp.repository.BonusHistoryUserRepository;
import com.jd.mallcoo.crm.pojo.BonusHistoryUser;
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

/**
 * 积分变更记录ES仓储
 *
 * @author yuanchengman
 * @date 2023-01-06
 */
@Repository
public class ESBonusHistoryUserRepository extends BonusHistoryUserRepository {
    @Autowired
    private ElasticsearchRestTemplate esRestTemplate;

    @Override
    public long selectCountWrapper(BonusHistoryUserPageQueryParam param) {
        //查询条件
        BoolQueryBuilder boolQueryBuilder = getBoolQueryBuilder(param);

        //创建查询条件构建器SearchSourceBuilder(对应ES外面的大括号)
        NativeSearchQuery nativeSearchQuery = new NativeSearchQueryBuilder().withQuery(boolQueryBuilder).build();

        //查询,获取查询结果
        long count = esRestTemplate.count(nativeSearchQuery, ESBonusHistoryUser.class);

        return count;
    }

    @Override
    public List<BonusHistoryUserWrapper> selectPageWrapper(BonusHistoryUserPageQueryParam param) {
        //查询条件
        BoolQueryBuilder boolQueryBuilder = getBoolQueryBuilder(param);

        //排序条件
        FieldSortBuilder fieldSortBuilder = SortBuilders.fieldSort("create_time").order(SortOrder.DESC);

        // 分页数据（查mysql页索引从1开始，查ES页索引从0开始）
        PageRequest pageRequest = PageRequest.of(param.getPageIndex() - 1, param.getPageSize());

        //创建查询条件构建器SearchSourceBuilder(对应ES外面的大括号)
        NativeSearchQuery nativeSearchQuery = new NativeSearchQueryBuilder().withQuery(boolQueryBuilder).withSorts(fieldSortBuilder).withPageable(pageRequest).build();

        //查询,获取查询结果
        SearchHits<ESBonusHistoryUser> search = esRestTemplate.search(nativeSearchQuery, ESBonusHistoryUser.class);

        //获取值返回
        List<BonusHistoryUserWrapper> list = new ArrayList<>();
        search.getSearchHits().stream().map(SearchHit::getContent).forEach(item -> {
            list.add(toBonusHistoryUserWrapper(item));
        });

        return list;
    }

    private BonusHistoryUserWrapper toBonusHistoryUserWrapper(ESBonusHistoryUser item) {
        BonusHistoryUserWrapper wrapper = BonusHistoryUserMapping.INSTANCE.toBonusHistoryUserWrapper(item);
        wrapper.setMobile(MobileUtil.getReplaceMobile(wrapper.getMobile()));
        return wrapper;
    }

    private BoolQueryBuilder getBoolQueryBuilder(BonusHistoryUserPageQueryParam param) {
        BoolQueryBuilder boolQueryBuilder = QueryBuilders.boolQuery();
        boolQueryBuilder.filter(QueryBuilders.termQuery("group_id", param.getGroupId()));
        if (param.getProjectId() != null) {
            BoolQueryBuilder boolQueryBuilder1 = QueryBuilders.boolQuery().must(QueryBuilders.termQuery("bonus_pool_id", param.getBonusPoolId()));

            BoolQueryBuilder boolQueryBuilder2 = QueryBuilders.boolQuery().must(QueryBuilders.termQuery("project_id", param.getProjectId()));
            BoolQueryBuilder boolQueryBuilder3 = QueryBuilders.boolQuery().must(QueryBuilders.termQuery("project_id", 0)).must(QueryBuilders.termQuery("bonus_action", 1023));
            BoolQueryBuilder boolQueryBuilder4 = QueryBuilders.boolQuery().should(boolQueryBuilder2).should(boolQueryBuilder3);
            BoolQueryBuilder boolQueryBuilder5 = boolQueryBuilder1.must(boolQueryBuilder4);
            boolQueryBuilder.must(boolQueryBuilder5);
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
        if (param.getBonusAction() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("bonus_action", param.getBonusAction()));
        }
        if (StrUtil.isNotBlank(param.getCardNo())) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("card_no.keyword", param.getCardNo()));
        }
        if (StrUtil.isNotBlank(param.getMobile())) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("mobile.keyword", param.getMobile()));
        }
        //范围查询要有头有尾，不然可能出现慢查询
        if (param.getBonusTimeStart() != null && param.getBonusTimeEnd() != null) {
            boolQueryBuilder.filter(QueryBuilders.rangeQuery("bonus_time").gte(param.getBonusTimeStart()).lt(param.getBonusTimeEnd()));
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
        boolQueryBuilder.filter(QueryBuilders.termQuery("biz_status", BizStatusEnum.NORMAL.getCode()));

        return boolQueryBuilder;
    }

    @Override
    public long selectAuditCount(BonusHistoryUserAuditPageQueryParam param) {
        //查询条件
        BoolQueryBuilder boolQueryBuilder = getBoolQueryBuilder(param);

        //创建查询条件构建器SearchSourceBuilder(对应ES外面的大括号)
        NativeSearchQuery nativeSearchQuery = new NativeSearchQueryBuilder().withQuery(boolQueryBuilder).build();

        //查询,获取查询结果
        long count = esRestTemplate.count(nativeSearchQuery, ESBonusHistoryUser.class);

        return count;
    }

    @Override
    public List<BonusHistoryUser> selectAuditList(BonusHistoryUserAuditPageQueryParam param) {
        //查询条件
        BoolQueryBuilder boolQueryBuilder = getBoolQueryBuilder(param);

        //排序条件
        FieldSortBuilder fieldSortBuilder = SortBuilders.fieldSort("create_time").order(SortOrder.DESC);

        // 分页数据（查mysql页索引从1开始，查ES页索引从0开始）
        PageRequest pageRequest = PageRequest.of(param.getPageIndex() - 1, param.getPageSize());

        //创建查询条件构建器SearchSourceBuilder(对应ES外面的大括号)
        NativeSearchQuery nativeSearchQuery = new NativeSearchQueryBuilder().withQuery(boolQueryBuilder).withSorts(fieldSortBuilder).withPageable(pageRequest).build();

        //查询,获取查询结果
        SearchHits<ESBonusHistoryUser> search = esRestTemplate.search(nativeSearchQuery, ESBonusHistoryUser.class);

        //获取值返回
        List<BonusHistoryUser> list = new ArrayList<>();
        search.getSearchHits().stream().map(SearchHit::getContent).forEach(item -> {
            list.add(toBonusHistoryUser(item));
        });

        return list;
    }

    private BonusHistoryUser toBonusHistoryUser(ESBonusHistoryUser item) {
        BonusHistoryUser wrapper = BonusHistoryUserMapping.INSTANCE.toBonusHistoryUser(item);
        wrapper.setMobile(MobileUtil.getReplaceMobile(wrapper.getMobile()));
        return wrapper;
    }

    private BoolQueryBuilder getBoolQueryBuilder(BonusHistoryUserAuditPageQueryParam param) {
        BoolQueryBuilder boolQueryBuilder = QueryBuilders.boolQuery();
        boolQueryBuilder.filter(QueryBuilders.termQuery("group_id", param.getGroupId()));
        if (param.getProjectId() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("project_id", param.getProjectId()));
        }
        if (param.getAuditStatus() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("audit_status", param.getAuditStatus()));
        } else {
            int[] auditStatusList = new int[]{AuditStatusEnum.VERIFIED.getCode(), AuditStatusEnum.CLOSED.getCode(), AuditStatusEnum.UNAUDIT.getCode()};
            boolQueryBuilder.filter(QueryBuilders.termsQuery("audit_status", auditStatusList));
        }
        if (StrUtil.isNotBlank(param.getCardNo())) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("card_no.keyword", param.getCardNo()));
        }
        if (StrUtil.isNotBlank(param.getMobile())) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("mobile.keyword", param.getMobile()));
        }
        if (param.getBonusAction() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("bonus_action", param.getBonusAction()));
        }
        //范围查询要有头有尾，不然可能出现慢查询
        if (param.getBonusTimeStart() != null && param.getBonusTimeEnd() != null) {
            boolQueryBuilder.filter(QueryBuilders.rangeQuery("bonus_time").gte(param.getBonusTimeStart()).lt(param.getBonusTimeEnd()));
        }
        boolQueryBuilder.filter(QueryBuilders.termQuery("biz_status", BizStatusEnum.NORMAL.getCode()));

        return boolQueryBuilder;
    }
}
