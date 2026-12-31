package com.jd.mallcoo.crm.mp.es.repository;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.domain.GradeRecordSimple;
import com.jd.mallcoo.crm.mp.domain.GradeRecordSimplePageQueryParam;
import com.jd.mallcoo.crm.mp.es.entity.ESGradeRecord;
import com.jd.mallcoo.crm.mp.es.util.MobileUtil;
import com.jd.mallcoo.crm.mp.objmapping.GradeRecordMapping;
import com.jd.mallcoo.crm.mp.repository.BusinessPoolRepository;
import com.jd.mallcoo.crm.mp.repository.GradeRecordRepository;
import com.jd.mallcoo.crm.pojo.BusinessPool;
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
 * 等级变更记录ES仓储
 *
 * @author yuanchengman
 * @date 2023-01-05
 */
@Repository
public class ESGradeRecordRepository extends GradeRecordRepository {
    @Autowired
    private ElasticsearchRestTemplate esRestTemplate;
    @Autowired
    private BusinessPoolRepository businessPoolRepository;

    @Override
    public long selectSimpleCount(GradeRecordSimplePageQueryParam param) {
        //查询条件
        BoolQueryBuilder boolQueryBuilder = getBoolQueryBuilder(param);

        //创建查询条件构建器SearchSourceBuilder(对应ES外面的大括号)
        NativeSearchQuery nativeSearchQuery = new NativeSearchQueryBuilder()
                .withQuery(boolQueryBuilder)
                .build();

        //查询,获取查询结果
        long count = esRestTemplate.count(nativeSearchQuery, ESGradeRecord.class);

        return count;
    }

    @Override
    public List<GradeRecordSimple> selectSimpleList(GradeRecordSimplePageQueryParam param) {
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
        SearchHits<ESGradeRecord> search = esRestTemplate.search(nativeSearchQuery, ESGradeRecord.class);

        //获取值返回
        List<ESGradeRecord> esGradeRecords = search.getSearchHits().stream().map(SearchHit::getContent).collect(Collectors.toList());
        List<GradeRecordSimple> list = toGradeRecordSimpleList(esGradeRecords);

        return list;
    }

    private List<GradeRecordSimple> toGradeRecordSimpleList(List<ESGradeRecord> esGradeRecords) {
        List<GradeRecordSimple> list = new ArrayList<>();

        List<Long> memberPoolIds = esGradeRecords.stream().map(ESGradeRecord::getMemberPoolId).collect(Collectors.toList());
        List<BusinessPool> memberPools = businessPoolRepository.selectByIds(memberPoolIds);

        for (ESGradeRecord esGradeRecord : esGradeRecords) {
            GradeRecordSimple simple = GradeRecordMapping.INSTANCE.toGradeRecordSimple(esGradeRecord);
            simple.setMobile(MobileUtil.getReplaceMobile(simple.getMobile()));
            Optional<BusinessPool> businessPoolOpt = memberPools.stream().filter(t -> Objects.equals(t.getId(), esGradeRecord.getMemberPoolId())).findFirst();
            businessPoolOpt.ifPresent(businessPool -> simple.setMemberPoolName(businessPool.getName()));
            list.add(simple);
        }
        return list;
    }

    private BoolQueryBuilder getBoolQueryBuilder(GradeRecordSimplePageQueryParam param) {
        BoolQueryBuilder boolQueryBuilder = QueryBuilders.boolQuery();
        boolQueryBuilder.filter(QueryBuilders.termQuery("group_id", param.getGroupId()))
                .filter(QueryBuilders.termQuery("is_create_card", 0))
                .filter(QueryBuilders.termQuery("biz_status", BizStatusEnum.NORMAL.getCode()));
        if (param.getUserId() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("user_id", param.getUserId()));
        }
        if (param.getMemberId() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("member_id", param.getMemberId()));
        }
        if (param.getMemberPoolId() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("member_pool_id", param.getMemberPoolId()));
        }
        if (param.getGradeChangeType() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("grade_change_type", param.getGradeChangeType()));
        }
        if (StrUtil.isNotBlank(param.getCardNo())) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("card_no.keyword", param.getCardNo()));
        }
        if (StrUtil.isNotBlank(param.getMobile())) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("mobile.keyword", param.getMobile()));
        }
        if (param.getCardTypeBeforeId() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("card_type_before_id", param.getCardTypeBeforeId()));
        }
        if (param.getCardTypeAfterId() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("card_type_after_id", param.getCardTypeAfterId()));
        }
        //范围查询要有头有尾，不然可能出现慢查询
        if (param.getCreateTimeStart() != null && param.getCreateTimeEnd() != null) {
            boolQueryBuilder.filter(QueryBuilders.rangeQuery("create_time").gte(param.getCreateTimeStart()).lt(param.getCreateTimeEnd()));
        }
        if (param.getGradeType() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("grade_type", param.getGradeType()));
        }

        return boolQueryBuilder;
    }
}
