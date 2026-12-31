package com.jd.mallcoo.open.repository.open;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.open.contract.mpapi.GetOpenRoleListPageRequest;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.model.mongo.open.entity.OpenRole;
import com.jd.mallcoo.open.repository.base.OpenBaseMongoRepository;
import java.time.LocalDateTime;
import java.util.List;
import java.util.regex.Pattern;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * 开放平台角色
 *
 * @author zhangzhiheng19
 */
@Repository
public class OpenRoleRepository extends OpenBaseMongoRepository<OpenRole, Long> {

    private static final String ID = "_id";
    private static final String RANK = "Rank";
    private static final String ROLE_NAME = "RoleName";

    /**
    * 查询角色分页列表
    */
    public Pager<OpenRole> pageList(GetOpenRoleListPageRequest request) {

        Criteria criteria = new Criteria();

        if (request.getRoleName() != null && !"".equals(request.getRoleName())) {
            Pattern pattern = Pattern.compile("^.*" + request.getRoleName() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and(ROLE_NAME).regex(pattern);
        }

        Query query = new Query(criteria);
        return getPageList(query, request.getPageIndex(), request.getPageSize(),
        Sort.by(Sort.Direction.DESC, RANK, ID));
    }

    /**
    * 查询启用的角色列表
    */
    public List<OpenRole> findListEnabled() {
        Query query = new Query(new Criteria());
        query.with(Sort.by(Sort.Direction.DESC, RANK, ID));
        return getList(query);
    }

    /**
    * 查询启用的角色列表
    */
    public List<OpenRole> findListEnabledByRoleIds(List<Long> roleIdList) {
        Query query = new Query(Criteria.where(ID).in(roleIdList));
        query.with(Sort.by(Sort.Direction.DESC, RANK, ID));
        return getList(query);
    }

    /**
    * 查询详情
    */
    public OpenRole getById(long id) {
        Query query = new Query(Criteria.where(ID).is(id));
        return get(query);
    }

    /**
    * 校验分类名是否已存在
    */
    public boolean existsByName(String name, Long id) {
        Criteria criteria = Criteria.where(ROLE_NAME).is(name);

        if (id != null) {
            criteria = criteria.and(ID).ne(id);
        }

        Query query = new Query(criteria);
        return count(query) > 0;
    }

    /**
    * 新增角色
    */
    public OpenRole addOpenRole(OpenRole openRole) {
        var userName = AuthContextUtil.getCurrentUser().getName();
        var userId = AuthContextUtil.getCurrentUser().getId();
        var now = LocalDateTime.now();

        openRole.setCreateTime(now);
        openRole.setCreator(userName);
        openRole.setCreatorId(userId);
        openRole.setUpdateTime(now);
        openRole.setUpdator(userName);
        openRole.setUpdatorId(userId);
        return insertAndReturn(openRole);
    }

    /**
    * 编辑角色
    */
    public void updateOpenRole(OpenRole openRole) {
        Query query = new Query(Criteria.where(ID).is(openRole.getId()));

        Update update = new Update();
        update.set("LastUpdatorID", AuthContextUtil.getCurrentUser().getId());
        update.set("LastUpdator", AuthContextUtil.getCurrentUser().getName());
        update.set("LastUpdateTime", LocalDateTime.now());
        update.set(ROLE_NAME, openRole.getRoleName());
        update.set("RoleDesc", openRole.getRoleDesc());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
    * 编辑状态
    */
    public void updateState(OpenRole openRole) {
        Query query = new Query(Criteria.where(ID).is(openRole.getId()));

        Update update = new Update();
        update.set("LastUpdatorID", AuthContextUtil.getCurrentUser().getId());
        update.set("LastUpdator", AuthContextUtil.getCurrentUser().getName());
        update.set("LastUpdateTime", LocalDateTime.now());
        update.set("State", openRole.getState());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
    * 编辑权重
    */
    public void updateRank(OpenRole openRole) {
        Query query = new Query(Criteria.where(ID).is(openRole.getId()));

        Update update = new Update();
        update.set("LastUpdatorID", AuthContextUtil.getCurrentUser().getId());
        update.set("LastUpdator", AuthContextUtil.getCurrentUser().getName());
        update.set("LastUpdateTime", LocalDateTime.now());
        update.set("Rank", openRole.getRank());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

}
