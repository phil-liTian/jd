package com.jd.mallcoo.open.repository.open;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.open.model.mongo.open.constant.ModelConstant;
import com.jd.mallcoo.open.model.mongo.open.entity.AppKey;
import com.jd.mallcoo.open.repository.base.OpenBaseMongoRepository;
import java.time.LocalDateTime;
import java.util.List;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * 应用密钥管理
 *
 * @author zhangzhiheng19
 */
@Repository
public class AppKeyRepository extends OpenBaseMongoRepository<AppKey, Long> {

    private static final String PUBLIC_KEY = "PublicKey";

    public AppKey getByPublicKey(String publicKey) {
        Criteria criteria = Criteria.where(PUBLIC_KEY).is(publicKey);
        Query query = new Query(criteria);
        return get(query);
    }

    public AppKey getByPublicKeyAndAppId(String publicKey, String appId) {
        Criteria criteria = Criteria.where(PUBLIC_KEY).is(publicKey).and(ModelConstant.APP_IDList).in(appId);
        Query query = new Query(criteria);
        return get(query);
    }

    public AppKey getByAppId(String appId) {
        Criteria criteria = Criteria.where(ModelConstant.APP_IDList).is(appId);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, ModelConstant.ID));
        return get(query);
    }

    public List<AppKey> findListByAppIdAndDevId(long devId, String appId) {
        Query query = new Query(Criteria.where(ModelConstant.DEV_ID).is(devId).and(ModelConstant.APP_IDList).is(appId));
        query.with(Sort.by(Sort.Direction.DESC, ModelConstant.ID));
        return getList(query);
    }

    public List<AppKey> findListByAppId(String appId) {
        Query query = new Query(Criteria.where(ModelConstant.APP_IDList).is(appId));
        query.with(Sort.by(Sort.Direction.DESC, ModelConstant.ID));
        return getList(query);
    }

    public AppKey addAppKey(AppKey appKey) {
        return insertAndReturn(appKey);
    }

    public AppKey updateAnnulInfo(AppKey appKey) {
        Criteria criteria = Criteria.where(ModelConstant.DEV_ID).is(appKey.getDevId())
        .and(ModelConstant.PUBLIC_KEY).is(appKey.getPublicKey())
        .and(ModelConstant.PRIVATE_KEY).is(appKey.getPrivateKey());
        Query query = new Query(criteria);

        Update update = new Update();
        update.set(ModelConstant.ANNUL_ID, AuthContextUtil.getCurrentUser().getId());
        update.set(ModelConstant.ANNUL_NAME, AuthContextUtil.getCurrentUser().getName());
        update.set(ModelConstant.ANNUL_TIME, LocalDateTime.now());
        update.set(ModelConstant.END_TIME, LocalDateTime.now());
        update.set(ModelConstant.IS_TEMPORARY, true);
        return findOneAndUpdate(query, update);
    }

}
