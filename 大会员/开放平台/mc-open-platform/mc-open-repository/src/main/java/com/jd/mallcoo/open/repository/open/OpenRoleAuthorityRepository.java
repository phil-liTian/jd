package com.jd.mallcoo.open.repository.open;

import com.jd.mallcoo.open.model.mongo.open.entity.OpenRoleAuthority;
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
public class OpenRoleAuthorityRepository extends OpenBaseMongoRepository<OpenRoleAuthority, Long> {

    private static final String ROLE_ID = "RoleID";

    private static final String AUTH_ID = "AuthID";

    public List<OpenRoleAuthority> findListByRoleIdAndAuthId(List<Long> roleIdList, Long authId) {

        Criteria criteria = Criteria.where(ROLE_ID).in(roleIdList).and(AUTH_ID).is(authId);
        Query query = new Query(criteria);
        return getList(query);
    }

    public List<OpenRoleAuthority> findListByRoleId(long roleId) {
        Query query = new Query(Criteria.where(ROLE_ID).is(roleId));
        return getList(query);
    }

    public void deleteByRoleId(long roleId) {
        Query query = new Query(Criteria.where(ROLE_ID).is(roleId));
        delete(query);
    }

    public void insertBatch(List<OpenRoleAuthority> openRoleAuthorityList) {
        if (!CollectionUtils.isEmpty(openRoleAuthorityList)) {
            super.insertBatch(openRoleAuthorityList);
        }
    }

}
