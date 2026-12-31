package com.jd.mallcoo.open.repository.open;

import com.jd.mallcoo.open.model.mongo.open.entity.DeveloperRole;
import com.jd.mallcoo.open.repository.base.OpenBaseMongoRepository;
import java.util.List;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

/**
 * @author zhangzhiheng19
 */
@Repository
public class DeveloperRoleRepository extends OpenBaseMongoRepository<DeveloperRole, Long> {

    private static final String ID = "_id";
    private static final String DEV_ID = "DevID";
    private static final String ROLE_ID = "RoleID";

    /**
    * 根据开发者id查询关联角色信息
    *
    * @param devId
    * @return
    */
    public List<DeveloperRole> findListByDevId(long devId) {
        Query query = new Query(Criteria.where(DEV_ID).is(devId));
        return getList(query);
    }

    /**
    * 删除开发者对应角色信息
    *
    * @param devId
    */
    public void deleteByDevId(long devId) {
        Query query = new Query(Criteria.where(DEV_ID).is(devId));
        delete(query);
    }

    /**
    * 保存开发者关联角色信息
    *
    * @param developerRoleList
    */
    public void insertBatch(List<DeveloperRole> developerRoleList) {
        if (!CollectionUtils.isEmpty(developerRoleList)) {
            super.insertBatch(developerRoleList);
        }
    }

    /**
    * 校验角色id是否已关联开发者
    *
    * @param roleId
    * @return
    */
    public boolean existsByRoleId(long roleId) {
        Query query = new Query(Criteria.where(ROLE_ID).is(roleId));
        return count(query) > 0;
    }

}
