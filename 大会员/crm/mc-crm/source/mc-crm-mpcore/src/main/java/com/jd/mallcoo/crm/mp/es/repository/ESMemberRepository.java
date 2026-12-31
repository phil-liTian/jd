package com.jd.mallcoo.crm.mp.es.repository;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.domain.MemberPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.MemberWrapper;
import com.jd.mallcoo.crm.mp.domain.ProjectBase;
import com.jd.mallcoo.crm.mp.es.entity.ESMember;
import com.jd.mallcoo.crm.mp.es.util.MobileUtil;
import com.jd.mallcoo.crm.mp.objmapping.MemberMapping;
import com.jd.mallcoo.crm.mp.repository.BusinessPoolRepository;
import com.jd.mallcoo.crm.mp.repository.MemberRepository;
import com.jd.mallcoo.crm.mp.repository.ProjectRepository;
import com.jd.mallcoo.crm.pojo.BusinessPool;
import org.apache.commons.lang3.NotImplementedException;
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
 * 会员ES仓储
 *
 * @author yuanchengman
 * @date 2023-01-05
 */
@Repository
public class ESMemberRepository extends MemberRepository {
    @Autowired
    private ElasticsearchRestTemplate esRestTemplate;
    @Autowired
    private ProjectRepository projectRepository;
    @Autowired
    private BusinessPoolRepository businessPoolRepository;

    /**
     * 会员列表查询（集团层）
     *
     * @param param
     * @return
     */
    @Override
    public long countMembers(MemberPageQueryParam param) {
        //查询条件
        BoolQueryBuilder boolQueryBuilder = getGroupBoolQueryBuilder(param);

        //创建查询条件构建器SearchSourceBuilder(对应ES外面的大括号)
        NativeSearchQuery nativeSearchQuery = new NativeSearchQueryBuilder()
                .withQuery(boolQueryBuilder)
                .build();

        //查询,获取查询结果
        long count = esRestTemplate.count(nativeSearchQuery, ESMember.class);

        return count;
    }

    /**
     * 会员列表查询（集团层）
     *
     * @param param
     * @return
     */
    @Override
    public List<MemberWrapper> listMembers(MemberPageQueryParam param) {
        //查询条件
        BoolQueryBuilder boolQueryBuilder = getGroupBoolQueryBuilder(param);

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
        SearchHits<ESMember> search = esRestTemplate.search(nativeSearchQuery, ESMember.class);

        //获取值返回
        List<ESMember> esMembers = search.getSearchHits().stream().map(SearchHit::getContent).collect(Collectors.toList());
        List<MemberWrapper> list = toMemberWrapperList(esMembers);

        return list;
    }

    private List<MemberWrapper> toMemberWrapperList(List<ESMember> esMembers) {
        List<MemberWrapper> list = new ArrayList<>();
        List<Long> projectIds = esMembers.stream().map(ESMember::getProjectId).collect(Collectors.toList());
        List<ProjectBase> projects = projectRepository.selectProjectNamesById(projectIds);

        List<Long> memberPoolIds = esMembers.stream().map(ESMember::getMemberPoolId).collect(Collectors.toList());
        List<BusinessPool> memberPools = businessPoolRepository.selectByIds(memberPoolIds);

        for (ESMember esMember : esMembers) {
            MemberWrapper wrapper = MemberMapping.INSTANCE.toMemberWrapper(esMember);
            //手机号以 'phone' 开头，则替换成空字符串。
            wrapper.setMobile(MobileUtil.getReplaceMobile(wrapper.getMobile()));
            Optional<ProjectBase> projectOpt = projects.stream().filter(t -> Objects.equals(t.getId(), esMember.getProjectId())).findFirst();
            projectOpt.ifPresent(projectBase -> wrapper.setProjectName(projectBase.getName()));

            Optional<BusinessPool> businessPoolOpt = memberPools.stream().filter(t -> Objects.equals(t.getId(), esMember.getMemberPoolId())).findFirst();
            businessPoolOpt.ifPresent(businessPool -> wrapper.setMemberPoolName(businessPool.getName()));

            list.add(wrapper);
        }

        return list;
    }

    /**
     * 组装查询条件（集团层会员列表）
     *
     * @param param
     * @return
     */
    private BoolQueryBuilder getGroupBoolQueryBuilder(MemberPageQueryParam param) {
        //集团层会员列表，只有以下几个筛选条件
        BoolQueryBuilder boolQueryBuilder = QueryBuilders.boolQuery();
        boolQueryBuilder.must(QueryBuilders.termQuery("group_id", param.getGroupId()));
        if (param.getSourceProjectId() != null) {
            boolQueryBuilder.must(QueryBuilders.termQuery("project_id", param.getSourceProjectId()));
        }
        if (param.getUserId() != null) {
            boolQueryBuilder.must(QueryBuilders.termQuery("user_id", param.getUserId()));
        }
        if (StrUtil.isNotBlank(param.getMobile())) {
            boolQueryBuilder.must(QueryBuilders.termQuery("mobile.keyword", param.getMobile()));
        }
        if (param.getBizStatus() != null) {
            boolQueryBuilder.must(QueryBuilders.termQuery("biz_status", param.getBizStatus()));
        } else {
            //此处必须声明数组，将数组以参数形式传入termsQuery中，否则会编译失败。
            int[] inList = {BizStatusEnum.NORMAL.getCode(), BizStatusEnum.FREEZED.getCode()};
            boolQueryBuilder.must(QueryBuilders.termsQuery("biz_status", inList));
        }
        if (param.getMemberCardConfigId() != null) {
            boolQueryBuilder.must(QueryBuilders.termQuery("member_card_config_id", param.getMemberCardConfigId()));
        }
        if (StrUtil.isNotBlank(param.getCardNo())) {
            boolQueryBuilder.must(QueryBuilders.termQuery("card_no.keyword", param.getCardNo()));
        }
        //范围查询要有头有尾，不然可能出现慢查询
        if (param.getCreateTimeStart() != null && param.getCreateTimeEnd() != null) {
            boolQueryBuilder.must(QueryBuilders.rangeQuery("create_time").gte(param.getCreateTimeStart()).lte(param.getCreateTimeEnd()));
        }
        if (param.getMemberPoolId() != null) {
            boolQueryBuilder.must(QueryBuilders.termQuery("member_pool_id", param.getMemberPoolId()));
        }
        return boolQueryBuilder;
    }

    /**
     * 会员列表查询（项目层）
     *
     * @param param
     * @return
     */
    @Override
    public long countMembersOfProjectLevel(MemberPageQueryParam param) {
        throw new NotImplementedException();
    }

    /**
     * 会员列表查询（项目层）
     *
     * @param param
     * @return
     */
    @Override
    public List<MemberWrapper> listMembersOfProjectLevel(MemberPageQueryParam param) {
        throw new NotImplementedException();
    }

    /**
     * 组装查询条件（项目层会员列表）
     *
     * @param param
     * @return
     */
    private BoolQueryBuilder getProjectBoolQueryBuilder(MemberPageQueryParam param) {
        //只有查询条件在member表中，才去查ES
        BoolQueryBuilder boolQueryBuilder = QueryBuilders.boolQuery();
        boolQueryBuilder.filter(QueryBuilders.termQuery("group_id", param.getGroupId()));
        if (param.getSourceProjectId() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("project_id", param.getSourceProjectId()));
        }
        if (param.getUserId() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("user_id", param.getUserId()));
        }
        if (param.getMemberPoolId() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("member_pool_id", param.getMemberPoolId()));
        }
        if (StrUtil.isNotBlank(param.getMobile())) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("mobile", param.getMobile()));
        }
        if (param.getBizStatus() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("biz_status", param.getBizStatus()));
        } else {
            //此处必须声明数组，将数组以参数形式传入termsQuery中，否则会编译失败。
            int[] inList = {BizStatusEnum.NORMAL.getCode(), BizStatusEnum.FREEZED.getCode()};
            boolQueryBuilder.filter(QueryBuilders.termsQuery("biz_status", inList));
        }
        if (param.getMemberCardConfigId() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("member_card_config_id", param.getMemberCardConfigId()));
        }
        if (StrUtil.isNotBlank(param.getCardNo())) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("card_no", param.getCardNo()));
        }
        //范围查询要有头有尾，不然可能出现慢查询
        if (param.getCreateTimeStart() != null && param.getCreateTimeEnd() != null) {
            boolQueryBuilder.filter(QueryBuilders.rangeQuery("create_time").gte(param.getCreateTimeStart()).lte(param.getCreateTimeEnd()));
        }
        if (param.getUpdateTimeStart() != null && param.getUpdateTimeEnd() != null) {
            boolQueryBuilder.filter(QueryBuilders.rangeQuery("update_time").gte(param.getUpdateTimeStart()).lte(param.getUpdateTimeEnd()));
        }
        if (param.getDatasource() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("datasource", param.getDatasource()));
        }
        if (param.getOriginSystem() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("origin_system", param.getOriginSystem()));
        }
        return boolQueryBuilder;
    }
}
