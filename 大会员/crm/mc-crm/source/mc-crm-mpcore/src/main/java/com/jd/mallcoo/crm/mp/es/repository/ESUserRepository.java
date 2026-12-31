package com.jd.mallcoo.crm.mp.es.repository;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.domain.UserDataWrapper;
import com.jd.mallcoo.crm.mp.domain.UserWrapperPageParam;
import com.jd.mallcoo.crm.mp.es.entity.ESUser;
import com.jd.mallcoo.crm.mp.es.util.MobileUtil;
import com.jd.mallcoo.crm.mp.objmapping.UserMapping;
import com.jd.mallcoo.crm.mp.repository.UserActiveRepository;
import com.jd.mallcoo.crm.mp.repository.UserRepository;
import com.jd.mallcoo.crm.pojo.UserActive;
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
import java.util.stream.Collectors;

/**
 * 用户ES仓储
 *
 * @author yuanchengman
 * @date 2023-01-06
 */
@Repository
public class ESUserRepository extends UserRepository {
    @Autowired
    private ElasticsearchRestTemplate esRestTemplate;
    @Autowired
    private UserActiveRepository userActiveRepository;

    @Override
    public long countWrapperUsers(UserWrapperPageParam param) {
        //查询条件
        BoolQueryBuilder boolQueryBuilder = getBoolQueryBuilder(param);

        //创建查询条件构建器SearchSourceBuilder(对应ES外面的大括号)
        NativeSearchQuery nativeSearchQuery = new NativeSearchQueryBuilder()
                .withQuery(boolQueryBuilder)
                .build();

        //查询,获取查询结果
        long count = esRestTemplate.count(nativeSearchQuery, ESUser.class);

        return count;
    }

    @Override
    public List<UserDataWrapper> selectWrapperUsers(UserWrapperPageParam param) {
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
        SearchHits<ESUser> search = esRestTemplate.search(nativeSearchQuery, ESUser.class);

        //获取值返回
        List<ESUser> esUsers = search.getSearchHits().stream().map(SearchHit::getContent).collect(Collectors.toList());
        List<UserDataWrapper> list = toUserDataWrapperList(param.getGroupId(), esUsers);

        return list;
    }

    private List<UserDataWrapper> toUserDataWrapperList(Long groupId, List<ESUser> esUsers) {
        List<UserDataWrapper> list = new ArrayList<>();

        List<Long> userIds = esUsers.stream().map(ESUser::getId).collect(Collectors.toList());
        List<UserActive> userActives = userActiveRepository.getListByUserIds(groupId, userIds);

        for (ESUser esUser : esUsers) {
            UserDataWrapper wrapper = UserMapping.INSTANCE.toUserDataWrapper(esUser);
            wrapper.setMobile(MobileUtil.getReplaceMobile(wrapper.getMobile()));

            String pjIds = userActives.stream().filter(t -> Objects.equals(t.getUserId(), esUser.getId()))
                    .map(t -> t.getProjectId().toString())
                    .collect(Collectors.joining(","));
            wrapper.setProjectIds(pjIds);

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
    private BoolQueryBuilder getBoolQueryBuilder(UserWrapperPageParam param) {
        BoolQueryBuilder boolQueryBuilder = QueryBuilders.boolQuery();
        boolQueryBuilder.filter(QueryBuilders.termQuery("group_id", param.getGroupId()));
        if (StrUtil.isNotBlank(param.getMobile())) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("mobile.keyword", param.getMobile()));
        }
        if (param.getBizStatus() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("biz_status", param.getBizStatus()));
        } else {
            //此处必须声明数组，将数组以参数形式传入termsQuery中，否则会编译失败。
            int[] inList = {BizStatusEnum.NORMAL.getCode(), BizStatusEnum.FREEZED.getCode()};
            boolQueryBuilder.filter(QueryBuilders.termsQuery("biz_status", inList));
        }
        if (param.getBlackOrWhite() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("black_or_white", param.getBlackOrWhite()));
        }
        if (param.getId() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("id", param.getId()));
        }
        //范围查询要有头有尾，不然可能出现慢查询
        if (param.getCreateTimeStart() != null && param.getCreateTimeEnd() != null) {
            boolQueryBuilder.filter(QueryBuilders.rangeQuery("create_time").gte(param.getCreateTimeStart()).lt(param.getCreateTimeEnd()));
        }
        if (param.getRegistedProjectId() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("project_id", param.getRegistedProjectId()));
        }
        if (param.getDataSource() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("data_source", param.getDataSource()));
        }
        if (param.getOriginSystem() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("origin_system", param.getOriginSystem()));
        }
        //范围查询要有头有尾，不然可能出现慢查询
        if (param.getUpdateTimeStart() != null && param.getUpdateTimeEnd() != null) {
            boolQueryBuilder.filter(QueryBuilders.rangeQuery("update_time").gte(param.getUpdateTimeStart()).lt(param.getUpdateTimeEnd()));
        }
        return boolQueryBuilder;
    }
}
