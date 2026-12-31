package com.jd.mallcoo.open.repository.open;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.open.model.mongo.open.entity.AuthorityClassify;
import com.jd.mallcoo.open.repository.base.OpenBaseMongoRepository;
import java.time.LocalDateTime;
import java.util.List;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * 接口分类分类
 *
 * @author zhangzhiheng19
 */
@Repository
public class AuthorityClassifyRepository extends OpenBaseMongoRepository<AuthorityClassify, Long> {

    private static final String ID = "_id";
    private static final String NAME = "Name";

    /**
    * 查询接口分类列表
    */
    public List<AuthorityClassify> listAll() {
        Query query = new Query(new Criteria());
        query.with(Sort.by(Sort.Direction.ASC, ID));
        return getList(query);
    }

    /**
    * 校验分类名是否已存在
    */
    public boolean existsByName(String name, Long id) {
        Criteria criteria = Criteria.where(NAME).is(name);
        if (id != null) {
            criteria = criteria.and(ID).ne(id);
        }
        return count(new Query(criteria)) > 0;
    }

    /**
    * 新增接口权限分类
    *
    * @param authorityClassify
    * @return
    */
    public AuthorityClassify addAuthorityClassify(AuthorityClassify authorityClassify) {
        var userName = AuthContextUtil.getCurrentUser().getName();
        var userId = AuthContextUtil.getCurrentUser().getId();
        var now = LocalDateTime.now();

        authorityClassify.setCreateTime(now);
        authorityClassify.setCreator(userName);
        authorityClassify.setCreatorId(userId);
        authorityClassify.setUpdateTime(now);
        authorityClassify.setUpdator(userName);
        authorityClassify.setUpdatorId(userId);
        return insertAndReturn(authorityClassify);
    }

    /**
    * 更新接口权限分类
    *
    * @param authorityClassify
    * @return
    */
    public void updateAuthorityClassify(AuthorityClassify authorityClassify) {
        Query query = new Query(Criteria.where(ID).is(authorityClassify.getId()));
        Update update = new Update();
        update.set("UpdateID", AuthContextUtil.getCurrentUser().getId());
        update.set("UpdateName", AuthContextUtil.getCurrentUser().getName());
        update.set("UpdateTime", LocalDateTime.now());
        update.set("Level", authorityClassify.getLevel());
        update.set("Name", authorityClassify.getName());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
    * 删除接口权限分类
    *
    * @param id
    */
    public void deleteById(long id) {
        Query query = new Query(Criteria.where(ID).is(id));
        delete(query);
    }

}
