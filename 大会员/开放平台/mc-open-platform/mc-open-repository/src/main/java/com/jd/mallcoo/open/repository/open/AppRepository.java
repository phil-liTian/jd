package com.jd.mallcoo.open.repository.open;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.open.contract.service.GetAppListRequest;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.model.mongo.open.entity.App;
import com.jd.mallcoo.open.repository.base.OpenBaseMongoRepository;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;
import org.springframework.util.StringUtils;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;
import java.util.regex.Pattern;

/**
 * 应用管理
 *
 * @author zhangzhiheng19
 */
@Repository
public class AppRepository extends OpenBaseMongoRepository<App, String> {

    private static final String ID = "_id";
    private static final String DEV_ID = "DevID";
    private static final String MALL_ID = "MallID";
    private static final String MALL_GROUP_ID = "MallGroupID";
    private static final String ORG_TYPE = "OrgType";
    private static final String NAME = "Name";
    private static final String DESC = "Desc";
    private static final String LOGO = "Logo";
    private static final String STATE = "State";
    private static final String IS_PERPETUAL = "IsPerpetual";
    private static final String BEGIN_TIME = "BeginTime";
    private static final String END_TIME = "EndTime";
    private static final String IS_BASE_TYPE = "IsBaseType";
    private static final String APP_TYPE_ID = "AppTypeID";
    private static final String CREATE_TIME = "CreateTime";
    private static final String UPDATE_ID = "UpdateID";
    private static final String UPDATE_NAME = "UpdateName";
    private static final String UPDATE_TIME = "UpdateTime";

    /**
    * 查询分页列表（服务端契约）
    */
    public Pager<App> pageList(com.jd.mallcoo.open.contract.service.GetAppListPageRequest request) {
        Criteria criteria = new Criteria();

        if (StringUtils.hasLength(request.getId())) {
            criteria = criteria.and(ID).is(request.getId());
        }

        if (StringUtils.hasLength(request.getName())) {
            criteria = criteria.and(NAME).is(request.getName());
        }

        if (!CollectionUtils.isEmpty(request.getStateList())) {
            criteria = criteria.and(STATE).in(request.getStateList());
        }

        if (request.getDevId() != null) {
            criteria = criteria.and(DEV_ID).is(request.getDevId());
        }

        if (request.getMallId() != null) {
            criteria = criteria.and(MALL_ID).is(request.getMallId());
        }

        if (request.getMallGroupId() != null) {
            criteria = criteria.and(MALL_GROUP_ID).is(request.getMallGroupId());
        }

        Query query = new Query(criteria);
        return getPageList(query, request.getPageIndex(), request.getPageSize(),
        Sort.by(Sort.Direction.DESC, ID));
    }

    /**
    * 查询分页列表（管理端契约）
    */
    public Pager<App> pageList(com.jd.mallcoo.open.contract.mpapi.GetAppListPageRequest request) {
        Criteria criteria = new Criteria();

        if (request.getName() != null && !"".equals(request.getName())) {
            Pattern pattern = Pattern.compile("^.*" + request.getName() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and(NAME).regex(pattern);
        }

        if (StringUtils.hasLength(request.getCreateTimeStart()) && StringUtils.hasLength(request.getCreateTimeEnd())) {
            criteria = criteria.andOperator(
            Criteria.where(CREATE_TIME).gte(LocalDateTime.parse(request.getCreateTimeStart(), DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"))),
            Criteria.where(CREATE_TIME).lte(LocalDateTime.parse(request.getCreateTimeEnd(), DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")))
            );
        }

        if (request.getState() != null) {
            criteria = criteria.and(STATE).is(request.getState());
        }

        if (request.getDevId() != null) {
            criteria = criteria.and(DEV_ID).is(request.getDevId());
        }

        if (request.getMallId() != null) {
            criteria = criteria.and(MALL_ID).is(request.getMallId());
        }

        if (request.getMallGroupId() != null) {
            criteria = criteria.and(MALL_GROUP_ID).is(request.getMallGroupId());
        }

        if (request.getOrgType() != null) {
            criteria = criteria.and(ORG_TYPE).is(request.getOrgType());
        }

        if (StringUtils.hasLength(request.getId())) {
            criteria = criteria.and(ID).is(request.getId());
        }

        Query query = new Query(criteria);
        return getPageList(query, request.getPageIndex(), request.getPageSize(),
        Sort.by(Sort.Direction.DESC, ID));
    }

    /**
    * 查询应用列表
    */
    public List<App> findList(GetAppListRequest request) {
        Criteria criteria = new Criteria();

        if (!CollectionUtils.isEmpty(request.getStateList())) {
            criteria = criteria.and(STATE).in(request.getStateList());
        }

        if (request.getOrgType() != null) {
            criteria = criteria.and(ORG_TYPE).is(request.getOrgType());
        }

        if (request.getDevId() != null) {
            criteria = criteria.and(DEV_ID).is(request.getDevId());
        }

        if (request.getMallId() != null) {
            criteria = criteria.and(MALL_ID).is(request.getMallId());
        }

        if (request.getMallGroupId() != null) {
            criteria = criteria.and(MALL_GROUP_ID).is(request.getMallGroupId());
        }

        Query query = new Query(criteria);
        return getList(query);
    }

    /**
    * 查询详情
    */
    public App getById(String id) {
        Query query = new Query(Criteria.where(ID).is(id));
        return get(query);
    }

    /**
    * 根据appId列表查询应用信息
    */
    public List<App> findListByIds(List<String> appIdList) {
        Criteria criteria = Criteria.where(ID).in(appIdList);
        Query query = new Query(criteria);
        return getList(query);
    }

    /**
    * 新增
    */
    public App addApp(App app) {
        var userName = AuthContextUtil.getCurrentUser().getName();
        var userId = AuthContextUtil.getCurrentUser().getId();
        var now = LocalDateTime.now();

        app.setCreateTime(now);
        app.setCreator(userName);
        app.setCreatorId(userId);
        app.setUpdateTime(now);
        app.setUpdator(userName);
        app.setUpdatorId(userId);
        return insertAndReturn(app);
    }

    /**
    * 更新信息
    */
    public void updateApp(App app) {
        Query query = new Query(Criteria.where(ID).is(app.getId()));

        Update update = new Update();
        update.set(UPDATE_ID, AuthContextUtil.getCurrentUser().getId());
        update.set(UPDATE_NAME, AuthContextUtil.getCurrentUser().getName());
        update.set(UPDATE_TIME, LocalDateTime.now());

        update.set(NAME, app.getName());
        update.set(LOGO, app.getLogo());
        update.set(DESC, app.getDesc());
        update.set("MallIDList", app.getMallIdList());
        update.set(BEGIN_TIME, app.getBeginTime());
        update.set(END_TIME, app.getEndTime());
        update.set(IS_PERPETUAL, app.getIsPerpetual());
        update.set(IS_BASE_TYPE, app.getIsBaseType());
        update.set(APP_TYPE_ID, app.getAppTypeId());

        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
    * 更新状态
    */
    public void updateState(App app) {
        Query query = new Query(Criteria.where(ID).is(app.getId()));

        Update update = new Update();
        update.set(UPDATE_ID, AuthContextUtil.getCurrentUser().getId());
        update.set(UPDATE_NAME, AuthContextUtil.getCurrentUser().getName());
        update.set(UPDATE_TIME, LocalDateTime.now());
        update.set(STATE, app.getState());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
    * 校验开发者是否关联此基础应用类型
    */
    public boolean existsByBaseAppTypeId(long appTypeId) {
        Query query = new Query(Criteria.where(APP_TYPE_ID).is(appTypeId).and(IS_BASE_TYPE).is(true));
        return count(query) > 0;
    }

    /**
    * 校验开发者是否关联此应用类型
    */
    public boolean existsByAppTypeId(long appTypeId) {
        Query query = new Query(Criteria.where(APP_TYPE_ID).is(appTypeId).and(IS_BASE_TYPE).is(false));
        return count(query) > 0;
    }
}
