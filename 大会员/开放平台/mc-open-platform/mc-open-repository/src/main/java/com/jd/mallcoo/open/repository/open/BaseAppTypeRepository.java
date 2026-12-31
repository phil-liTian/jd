package com.jd.mallcoo.open.repository.open;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.open.contract.mpapi.GetBaseAppTypeListPageRequest;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.model.mongo.open.entity.BaseAppType;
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
 * 基础应用类型表
 *
 * @author zhangzhiheng19
 */
@Repository
public class BaseAppTypeRepository extends OpenBaseMongoRepository<BaseAppType, Long> {

    private static final String ID = "_id";
    private static final String NAME = "Name";
    private static final String STATE = "State";
    private static final String CREATE_TIME = "CreateTime";

    /**
    * 查询基础应用类型分页列表
    */
    public Pager<BaseAppType> pageList(GetBaseAppTypeListPageRequest request) {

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

        Query query = new Query(criteria);
        return getPageList(query, request.getPageIndex(), request.getPageSize(),
        Sort.by(Sort.Direction.DESC, ID));
    }

    /**
    * 查询基础应用类型
    */
    public BaseAppType getById(long id) {
        Query query = new Query(Criteria.where(ID).is(id));
        return get(query);
    }

    /**
    * 校验应用类型名称是否已存在
    */
    public boolean existsByName(String name, Long id) {
        Criteria criteria = Criteria.where(NAME).is(name);

        if (id != null) {
            criteria = criteria.and(ID).ne(id);
        }

        Query query = new Query(criteria);
        return count(query) > 0;
    }

    /**
    * 新增基础应用类型
    */
    public BaseAppType addBaseAppType(BaseAppType baseAppType) {
        var userName = AuthContextUtil.getCurrentUser().getName();
        var userId = AuthContextUtil.getCurrentUser().getId();
        var now = LocalDateTime.now();

        baseAppType.setCreateTime(now);
        baseAppType.setCreator(userName);
        baseAppType.setCreatorId(userId);
        baseAppType.setUpdateTime(now);
        baseAppType.setUpdator(userName);
        baseAppType.setUpdatorId(userId);
        return insertAndReturn(baseAppType);
    }

    /**
    * 更新基础应用类型信息
    */
    public void updateBaseAppType(BaseAppType baseAppType) {
        Query query = new Query(Criteria.where(ID).is(baseAppType.getId()));

        Update update = new Update();
        update.set("UpdateID", AuthContextUtil.getCurrentUser().getId());
        update.set("UpdateName", AuthContextUtil.getCurrentUser().getName());
        update.set("UpdateTime", LocalDateTime.now());
        update.set(NAME, baseAppType.getName());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
    * 更新基础应用类型状态
    */
    public void updateState(BaseAppType baseAppType) {
        Query query = new Query(Criteria.where(ID).is(baseAppType.getId()));

        Update update = new Update();
        update.set("UpdateID", AuthContextUtil.getCurrentUser().getId());
        update.set("UpdateName", AuthContextUtil.getCurrentUser().getName());
        update.set("UpdateTime", LocalDateTime.now());
        update.set("State", baseAppType.getState());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
    * 查询已启用的基础应用类型列表
    */
    public List<BaseAppType> findListEnabled() {
        Query query = new Query(Criteria.where(STATE).is(1));
        return getList(query);
    }

}
