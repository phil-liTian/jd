package com.jd.mallcoo.open.repository.open;

import com.jd.mallcoo.open.model.mongo.open.entity.AppTypeOpenRole;
import com.jd.mallcoo.open.repository.base.OpenBaseMongoRepository;
import java.util.List;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

/**
 * 开发者应用类型角色关联表
 *
 * @author zhangzhiheng19
 */
@Repository
public class AppTypeOpenRoleRepository extends OpenBaseMongoRepository<AppTypeOpenRole, Long> {

    private static final String APP_ID = "AppTypeID";

    public List<AppTypeOpenRole> findListByAppTypeId(long appTypeId) {

        Criteria criteria = Criteria.where(APP_ID).is(appTypeId);
        Query query = new Query(criteria);
        return getList(query);
    }

    private static final String APP_TYPE_ID = "AppTypeID";

    private static final String DEV_ID = "DevID";

    public List<AppTypeOpenRole> findListByAppTypeId(long appTypeId, long devId) {
        Query query = new Query(Criteria.where(APP_TYPE_ID).is(appTypeId).and(DEV_ID).is(devId));
        return getList(query);
    }

    public void deleteByAppTypeIdAndDevId(long appTypeId, long devId) {
        Query query = new Query(Criteria.where(APP_TYPE_ID).is(appTypeId).and(DEV_ID).is(devId));
        delete(query);
    }

    public void insertBatch(List<AppTypeOpenRole> appTypeOpenRoleList) {
        if (!CollectionUtils.isEmpty(appTypeOpenRoleList)) {
            super.insertBatch(appTypeOpenRoleList);
        }
    }

}
