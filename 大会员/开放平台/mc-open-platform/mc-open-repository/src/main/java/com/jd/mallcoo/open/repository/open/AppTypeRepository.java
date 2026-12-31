package com.jd.mallcoo.open.repository.open;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.open.contract.mpapi.GetAppTypeListPageRequest;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.model.mongo.open.entity.AppType;
import com.jd.mallcoo.open.repository.base.OpenBaseMongoRepository;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;
import java.util.regex.Pattern;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.StringUtils;

/**
 * 开发者应用类型管理
 *
 * @author zhangzhiheng19
 */
@Repository
public class AppTypeRepository extends OpenBaseMongoRepository<AppType, Long> {

    private static final String ID = "_id";
    private static final String DEV_ID = "DevID";
    private static final String NAME = "Name";
    private static final String STATE = "State";
    private static final String CREATE_TIME = "CreateTime";

    /**
    * 查询开发者应用类型分页列表
    */
    public Pager<AppType> pageList(GetAppTypeListPageRequest request) {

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

        Query query = new Query(criteria);
        return getPageList(query, request.getPageIndex(), request.getPageSize(),
        Sort.by(Sort.Direction.DESC, ID));
    }

    /**
    * 查询开发者应用类型
    */
    public AppType getById(long id) {
        Query query = new Query(Criteria.where(ID).is(id));
        return get(query);
    }

    /**
    * 校验应用类型名称是否已存在
    */
    public boolean existsByName(String name, Long id, Long devId) {
        Criteria criteria = Criteria.where(NAME).is(name).and(DEV_ID).is(devId);

        if (id != null) {
            criteria = criteria.and(ID).ne(id);
        }

        Query query = new Query(criteria);
        return count(query) > 0;
    }

    /**
    * 新增开发者应用类型
    */
    public AppType addAppType(AppType appType) {
        var userName = AuthContextUtil.getCurrentUser().getName();
        var userId = AuthContextUtil.getCurrentUser().getId();
        var now = LocalDateTime.now();

        appType.setCreateTime(now);
        appType.setCreator(userName);
        appType.setCreatorId(userId);
        appType.setUpdateTime(now);
        appType.setUpdator(userName);
        appType.setUpdatorId(userId);
        return insertAndReturn(appType);
    }

    /**
    * 更新开发者应用类型信息
    */
    public void updateAppType(AppType appType) {
        Query query = new Query(Criteria.where(ID).is(appType.getId()));

        Update update = new Update();
        update.set("UpdateID", AuthContextUtil.getCurrentUser().getId());
        update.set("UpdateName", AuthContextUtil.getCurrentUser().getName());
        update.set("UpdateTime", LocalDateTime.now());
        update.set(NAME, appType.getName());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
    * 更新开发者应用类型状态
    */
    public void updateState(AppType appType) {
        Query query = new Query(Criteria.where(ID).is(appType.getId()));

        Update update = new Update();
        update.set("UpdateID", AuthContextUtil.getCurrentUser().getId());
        update.set("UpdateName", AuthContextUtil.getCurrentUser().getName());
        update.set("UpdateTime", LocalDateTime.now());
        update.set("State", appType.getState());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
    * 查询已启用的开发者应用类型列表
    */
    public List<AppType> findListEnabledByDevId(long devId) {
        Query query = new Query(Criteria.where(DEV_ID).is(devId).and(STATE).is(1));
        return getList(query);
    }

}
