package com.jd.mallcoo.open.repository.open;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.open.model.mongo.open.entity.Authority;
import com.jd.mallcoo.open.repository.base.OpenBaseMongoRepository;
import java.time.LocalDateTime;
import java.util.List;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * 权限管理
 *
 * @author zhangzhiheng19
 */
@Repository
public class AuthorityRepository extends OpenBaseMongoRepository<Authority, Long> {

    private static final String API_NAME = "APIName";

    public Authority getByApiName(String apiName) {

        Criteria criteria = Criteria.where(API_NAME).is(apiName.toLowerCase());
        Query query = new Query(criteria);
        return get(query);
    }

    private static final String ID = "_id";

    private static final String ACID = "ACID";

    public List<Authority> listAll() {
        Query query = new Query(new Criteria());
        query.with(Sort.by(Sort.Direction.ASC, ID));
        return getList(query);
    }

    public List<Authority> findListByClassifyId(long classifyId) {
        Query query = new Query(Criteria.where(ACID).is(classifyId));
        return getList(query);
    }

    public boolean existsByApiName(String apiName, Long id) {
        Criteria criteria = Criteria.where(API_NAME).is(apiName);
        if (id != null) {
            criteria = criteria.and(ID).ne(id);
        }
        return count(new Query(criteria)) > 0;
    }

    public Authority addAuthority(Authority authority) {
        var userName = AuthContextUtil.getCurrentUser().getName();
        var userId = AuthContextUtil.getCurrentUser().getId();
        var now = LocalDateTime.now();

        authority.setCreateTime(now);
        authority.setCreator(userName);
        authority.setCreatorId(userId);
        authority.setUpdateTime(now);
        authority.setUpdator(userName);
        authority.setUpdatorId(userId);
        return insertAndReturn(authority);
    }

    public void updateAuthority(Authority authority) {
        Query query = new Query(Criteria.where(ID).is(authority.getId()));
        Update update = new Update();
        update.set("UpdateID", AuthContextUtil.getCurrentUser().getId());
        update.set("UpdateName", AuthContextUtil.getCurrentUser().getName());
        update.set("UpdateTime", LocalDateTime.now());
        update.set("ACID", authority.getAuthorityClassifyID());
        update.set("IsRedirect", authority.getIsRedirect());
        update.set("Name", authority.getName());
        update.set("APIName", authority.getApiName());
        update.set("APIDesc", authority.getApiDesc());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    public void deleteById(long id) {
        Query query = new Query(Criteria.where(ID).is(id));
        delete(query);
    }

}
