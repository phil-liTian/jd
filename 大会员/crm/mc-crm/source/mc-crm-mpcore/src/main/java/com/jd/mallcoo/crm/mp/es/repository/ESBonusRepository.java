package com.jd.mallcoo.crm.mp.es.repository;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.BonusWrapper;
import com.jd.mallcoo.crm.mp.domain.BonusWrapperPageQueryParam;
import com.jd.mallcoo.crm.mp.es.entity.ESBonus;
import com.jd.mallcoo.crm.mp.objmapping.BonusMapping;
import com.jd.mallcoo.crm.mp.repository.BonusRepository;
import com.jd.mallcoo.crm.mp.repository.UserRepository;
import com.jd.mallcoo.crm.pojo.User;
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
 * 用户积分ES仓储
 *
 * @author yuanchengman
 * @date 2023-01-04
 */
@Repository
public class ESBonusRepository extends BonusRepository {
    @Autowired
    private ElasticsearchRestTemplate esRestTemplate;
    @Autowired
    private UserRepository userRepository;

    @Override
    public long selectCountWrapperBonus(BonusWrapperPageQueryParam param) {
        //查询条件
        BoolQueryBuilder boolQueryBuilder = getBoolQueryBuilder(param);

        //创建查询条件构建器SearchSourceBuilder(对应ES外面的大括号)
        NativeSearchQuery nativeSearchQuery = new NativeSearchQueryBuilder()
                .withQuery(boolQueryBuilder)
                .build();

        //查询,获取查询结果
        long count = esRestTemplate.count(nativeSearchQuery, ESBonus.class);

        return count;
    }

    @Override
    public List<BonusWrapper> selectPageWrapperBonus(BonusWrapperPageQueryParam param) {
        //查询条件
        BoolQueryBuilder boolQueryBuilder = getBoolQueryBuilder(param);

        //排序条件
        FieldSortBuilder fieldSortBuilder = SortBuilders.fieldSort("create_time").order(SortOrder.DESC);

        // 分页数据
        PageRequest pageRequest = PageRequest.of(param.getPageIndex() - 1, param.getPageSize());

        //创建查询条件构建器SearchSourceBuilder(对应ES外面的大括号)
        NativeSearchQuery nativeSearchQuery = new NativeSearchQueryBuilder()
                .withQuery(boolQueryBuilder)
                .withSorts(fieldSortBuilder)
                .withPageable(pageRequest)
                .build();

        //查询,获取查询结果
        SearchHits<ESBonus> search = esRestTemplate.search(nativeSearchQuery, ESBonus.class);

        //获取值返回
        List<ESBonus> esBonuses = search.getSearchHits().stream().map(SearchHit::getContent).collect(Collectors.toList());
        List<BonusWrapper> list = toBonusWrapper(esBonuses);

        return list;
    }

    private List<BonusWrapper> toBonusWrapper(List<ESBonus> esBonuses) {
        List<BonusWrapper> list = new ArrayList<>();
        List<Long> userIds = esBonuses.stream().map(ESBonus::getUserId).collect(Collectors.toList());
        List<User> users = userRepository.selectByIds(userIds);

        for (ESBonus esBonus : esBonuses) {
            BonusWrapper wrapper = BonusMapping.INSTANCE.toBonusWrapper(esBonus);
            Optional<User> userOpt = users.stream().filter(t -> Objects.equals(t.getId(), esBonus.getUserId())).findFirst();
            //填充手机号
            userOpt.ifPresent(user -> wrapper.setMobile(user.getMobile()));
            list.add(wrapper);
        }
        return list;
    }


    /**
     * 分页查询
     *
     * @param param
     * @return
     */
    public Page<BonusWrapper> getWrapperBonus(BonusWrapperPageQueryParam param) {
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
        SearchHits<ESBonus> search = esRestTemplate.search(nativeSearchQuery, ESBonus.class);

        //获取值返回
        List<BonusWrapper> list = new ArrayList<>();
        search.getSearchHits().stream().map(SearchHit::getContent).forEach(item -> {
            list.add(BonusMapping.INSTANCE.toBonusWrapper(item));
        });

        Page<BonusWrapper> pageRes = new Page<>();
        pageRes.setPageIndex(pageRequest.getPageNumber());
        pageRes.setPageSize(pageRequest.getPageSize());
        pageRes.setTotalPage(search.getTotalHits());
        pageRes.setList(list);

        return pageRes;
    }

    /**
     * 组装查询条件
     *
     * @param param
     * @return
     */
    private BoolQueryBuilder getBoolQueryBuilder(BonusWrapperPageQueryParam param) {
        BoolQueryBuilder boolQueryBuilder = QueryBuilders.boolQuery();
        boolQueryBuilder.filter(QueryBuilders.termQuery("group_id", param.getGroupId()))
                .filter(QueryBuilders.termQuery("biz_status", BizStatusEnum.NORMAL.getCode()));
        if (param.getUserId() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("user_id", param.getUserId()));
        }
        if (StrUtil.isNotBlank(param.getMobile())) {
            User user = userRepository.selectUserByMobile(param.getGroupId(), param.getMobile());
            if (user != null) {
                boolQueryBuilder.filter(QueryBuilders.termQuery("user_id", user.getId()));
            }
        }
        if (param.getBonusPoolId() != null) {
            boolQueryBuilder.filter(QueryBuilders.termQuery("bonus_pool_id", param.getBonusPoolId()));
        }
        if (param.getBonusStart() != null) {
            boolQueryBuilder.filter(QueryBuilders.rangeQuery("bonus").gte(param.getBonusStart()));
        }
        if (param.getBonusEnd() != null) {
            boolQueryBuilder.filter(QueryBuilders.rangeQuery("bonus").lte(param.getBonusEnd()));
        }
        //范围查询要有头有尾，不然可能出现慢查询
        if (param.getCreateTimeStart() != null && param.getCreateTimeEnd() != null) {
            boolQueryBuilder.filter(QueryBuilders.rangeQuery("create_time").gte(param.getCreateTimeStart()).lte(param.getCreateTimeEnd()));
        }
        return boolQueryBuilder;
    }
}
