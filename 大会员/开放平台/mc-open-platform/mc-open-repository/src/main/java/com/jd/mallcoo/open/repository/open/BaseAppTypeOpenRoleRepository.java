package com.jd.mallcoo.open.repository.open;

import com.jd.mallcoo.open.model.mongo.open.entity.BaseAppTypeOpenRole;
import com.jd.mallcoo.open.repository.base.OpenBaseMongoRepository;
import java.util.List;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

/**
 * 基础应用类型角色关联表
 *
 * @author zhangzhiheng19
 */
@Repository
public class BaseAppTypeOpenRoleRepository extends OpenBaseMongoRepository<BaseAppTypeOpenRole, Long> {

    private static final String APP_ID = "AppTypeID";

    public List<BaseAppTypeOpenRole> findListByAppTypeId(long appTypeId) {

        Criteria criteria = Criteria.where(APP_ID).is(appTypeId);
        Query query = new Query(criteria);
        return getList(query);
    }

    private static final String APP_TYPE_ID = "AppTypeID";

    private static final String ROLE_ID = "RoleID";

    public void deleteByAppTypeId(long appTypeId) {
        Query query = new Query(Criteria.where(APP_TYPE_ID).is(appTypeId));
        delete(query);
    }

    public void insertBatch(List<BaseAppTypeOpenRole> baseAppTypeOpenRoleList) {
        if (!CollectionUtils.isEmpty(baseAppTypeOpenRoleList)) {
            super.insertBatch(baseAppTypeOpenRoleList);
        }
    }

    public boolean existsByRoleId(long roleId) {
        Query query = new Query(Criteria.where(ROLE_ID).is(roleId));
        return count(query) > 0;
    }

}
