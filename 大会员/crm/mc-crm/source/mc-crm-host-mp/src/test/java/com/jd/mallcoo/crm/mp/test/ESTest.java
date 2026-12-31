package com.jd.mallcoo.crm.mp.test;

import com.google.common.collect.Lists;
import com.jd.mallcoo.crm.mp.domain.*;
import com.jd.mallcoo.crm.mp.es.context.*;
import com.jd.mallcoo.crm.mp.es.entity.ESBonus;
import com.jd.mallcoo.crm.mp.repository.BonusHistoryUserRepository;
import com.jd.mallcoo.crm.mp.repository.ConsBonusHistoryRepository;
import com.jd.mallcoo.crm.mp.repository.MemberRepository;
import com.jd.mallcoo.crm.mp.repository.UserRepository;
import com.jd.mallcoo.crm.mp.web.ServiceInitializer;
import com.jd.mallcoo.framework.utils.JsonUtil;
import org.elasticsearch.index.query.MatchAllQueryBuilder;
import org.elasticsearch.index.query.QueryBuilders;
import org.elasticsearch.search.sort.FieldSortBuilder;
import org.elasticsearch.search.sort.SortBuilders;
import org.elasticsearch.search.sort.SortOrder;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.data.domain.PageRequest;
import org.springframework.data.elasticsearch.core.ElasticsearchRestTemplate;
import org.springframework.data.elasticsearch.core.SearchHit;
import org.springframework.data.elasticsearch.core.SearchHits;
import org.springframework.data.elasticsearch.core.query.NativeSearchQuery;
import org.springframework.data.elasticsearch.core.query.NativeSearchQueryBuilder;
import org.springframework.test.context.junit4.SpringJUnit4ClassRunner;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2023-01-03
 */
@RunWith(SpringJUnit4ClassRunner.class)
@SpringBootTest(classes = ServiceInitializer.class, webEnvironment = SpringBootTest.WebEnvironment.MOCK)
public class ESTest {
    @Autowired
    private ElasticsearchRestTemplate esRestTemplate;
    @Autowired
    private BonusRepoContext bonusRepoContext;
    @Autowired
    private MemberRepoContext memberRepoContext;
    @Autowired
    private BonusHistoryUserRepoContext bonusHistoryUserRepoContext;
    @Autowired
    private ConsBonusHistoryRepoContext consBonusHistoryRepoContext;
    @Autowired
    private UserRepoContext userRepoContext;

    @Test
    public void pageQuery() {
        //查询条件
        MatchAllQueryBuilder matchAllQueryBuilder = QueryBuilders.matchAllQuery();
        FieldSortBuilder fieldSortBuilder = SortBuilders.fieldSort("create_time").order(SortOrder.DESC);

        // 分页数据
        PageRequest pageRequest = PageRequest.of(0, 10);

        //创建查询条件构建器SearchSourceBuilder(对应ES外面的大括号)
        NativeSearchQuery nativeSearchQuery = new NativeSearchQueryBuilder()
                .withQuery(matchAllQueryBuilder)
                .withSorts(fieldSortBuilder)
                .withPageable(pageRequest)
                .build();

        //查询,获取查询结果
        SearchHits<ESBonus> search = esRestTemplate.search(nativeSearchQuery, ESBonus.class);

        //获取总记录数，当前页，每页大小
        System.out.println("totalHits = " + search.getTotalHits());
        System.out.println("pageNumber = " + pageRequest.getPageNumber());
        System.out.println("pageSize = " + pageRequest.getPageSize());
        //获取值返回
        search.getSearchHits().stream().map(SearchHit::getContent).forEach(item -> System.out.println(JsonUtil.serialize(item)));
    }

    @Test
    public void bonusPageQuery2() {
        BonusWrapperPageQueryParam param = new BonusWrapperPageQueryParam();
        param.setGroupId(1059L);
        //param.setUserId(0L);
        param.setMobile("18000001313");
        //param.setBonusPoolId(0L);
        //param.setBonusStart(new BigDecimal("1"));
        //param.setBonusEnd(new BigDecimal("2"));
        //param.setCreateTimeStart(LocalDateTime.of(2022, 12, 27, 0, 0));
        //param.setCreateTimeEnd(LocalDateTime.of(2022, 12, 28, 10, 28));
        //param.setLastId(0L);
        //param.setPrePageIndex(0);
        param.setPageIndex(1);
        param.setPageSize(10);

        long count = bonusRepoContext.getInstance().selectCountWrapperBonus(param);
        List<BonusWrapper> list = bonusRepoContext.getInstance().selectPageWrapperBonus(param);
        System.out.println(1);
    }

    @Test
    public void memberGroupPageQuery() {
        MemberPageQueryParam param = new MemberPageQueryParam();
        param.setGroupId(700L);
        param.setMobile("");
        //param.setMemberCardConfigId(0L);
        //param.setCardNo("");
        //param.setSourceProjectId(0L);
        //param.setCreateTimeStart(LocalDateTime.now());
        //param.setCreateTimeEnd(LocalDateTime.now());
        //param.setMemberPoolId(0L);
        //param.setUserId(0L);
        param.setPageIndex(1);
        param.setPageSize(10);

        MemberRepository instance = memberRepoContext.getInstance(param);
        long count = instance.countMembers(param);
        List<MemberWrapper> list = instance.listMembers(param);
        System.out.println("count:" + count);
    }

    @Test
    public void bonusHistoryUserPageQuery() {
        BonusHistoryUserPageQueryParam param = new BonusHistoryUserPageQueryParam();
        param.setGroupId(1059L);
        //param.setUserId(0L);
        //param.setMemberId(0L);
        param.setProjectId(10365L);
        param.setBonusPoolId(1979L);
        param.setBonusAction(23);
        //param.setBonusTimeStart(LocalDateTime.now());
        //param.setBonusTimeEnd(LocalDateTime.now());
        //param.setMobile("");
        //param.setCardNo("");
        param.setDiscardStatus(1);
        param.setAuditStatus(0);
        //param.setCreateTimeStart(LocalDateTime.now());
        //param.setCreateTimeEnd(LocalDateTime.now());
        param.setPageIndex(1);
        param.setPageSize(10);

        BonusHistoryUserRepository instance = bonusHistoryUserRepoContext.getInstance();
        long count = instance.selectCountWrapper(param);
        List<BonusHistoryUserWrapper> list = instance.selectPageWrapper(param);
        System.out.println("count:" + count);
    }

    @Test
    public void consBonusHistoryPageQuery() {
        ConsBonusHistoryPageQueryParam param = new ConsBonusHistoryPageQueryParam();
        param.setGroupId(844L);
        //param.setMemberPoolId(0L);
        //param.setProjectId(0L);
        //param.setUserId(0L);
        //param.setMemberId(0L);
        param.setShopIds(Lists.newArrayList(1011506L, 1011482L));
        //param.setTradeTimeStart(LocalDateTime.now());
        //param.setTradeTimeEnd(LocalDateTime.now());
        //param.setCardNo("");
        //param.setMobile("");
        //param.setCreateTimeStart(LocalDateTime.now());
        //param.setCreateTimeEnd(LocalDateTime.now());
        //param.setConsBonusOrigin(0);
        //param.setBonusPoolId(0L);
        //param.setTradeSerialNo("");
        //param.setCardTypeId(0L);
        //param.setAmountStart(new BigDecimal("0"));
        //param.setAmountEnd(new BigDecimal("0"));
        //param.setPayType(0);
        //param.setDiscardStatus(0);
        //param.setAuditStatus(0);
        param.setPageIndex(1);
        param.setPageSize(10);


        ConsBonusHistoryRepository instance = consBonusHistoryRepoContext.getInstance(param);
        long count = instance.selectWrapperCount(param);
        List<ConsBonusHistoryWrapper> list = instance.selectWrapperList(param);
        System.out.println("count:" + count);
    }

    @Test
    public void userPageQuery() {
        UserWrapperPageParam param = new UserWrapperPageParam();
        param.setGroupId(1059L);
        //param.setMobile("14000001116");
        //param.setBizStatus(0);
        //param.setBlackOrWhite(0);
        //param.setId(0L);
        //param.setCreateTimeStart(LocalDateTime.now());
        //param.setCreateTimeEnd(LocalDateTime.now());
        //param.setRegistedProjectId(0L);
        //param.setActivatedProjectId(0L);
        //param.setDataSource(0);
        //param.setOriginSystem(0);
        //param.setUserName("");
        //param.setGender(GenderEnum.MALE.getCode());
        //param.setAgeStart(0);
        //param.setAgeEnd(0);
        //param.setBirthYearStart(0);
        //param.setBirthYearEnd(0);
        //param.setBirthMonthStart(0);
        //param.setBirthMonthEnd(0);
        //param.setBirthDayStart(0);
        //param.setBirthDayEnd(0);
        //param.setCredentialsType(0);
        //param.setCredentials("");
        //param.setEducation(0);
        //param.setMarital(0);
        //param.setHasChildren(0);
        //param.setProvinceId(0L);
        //param.setCityId(0L);
        //param.setDistrcitsId(0L);
        //param.setBusiness("");
        //param.setChildBirthMonthStart(0);
        //param.setChildBirthMonthEnd(0);
        //param.setChildBirthDayStart(0);
        //param.setChildBirthDayEnd(0);
        //param.setUpdateTimeStart(LocalDateTime.now());
        //param.setUpdateTimeEnd(LocalDateTime.now());
        param.setPrePageIndex(1);
        param.setPageIndex(1);
        param.setPageSize(10);


        UserRepository instance = userRepoContext.getInstance(param);
        long count = instance.countWrapperUsers(param);
        List<UserDataWrapper> list = instance.selectWrapperUsers(param);
        System.out.println("count:" + count);
    }
}
