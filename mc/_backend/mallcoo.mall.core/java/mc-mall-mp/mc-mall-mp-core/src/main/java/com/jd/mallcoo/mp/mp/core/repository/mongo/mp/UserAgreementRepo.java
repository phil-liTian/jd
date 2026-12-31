package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.ClientUserBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.agreement.UserAgreement;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 用户协议 Repository
 * 对应 .NET: UserAgreementRepo
 * 注意：此类继承自 ClientUserBaseRepository，使用 SP_UserCenter 数据库
 */
@Repository
public class UserAgreementRepo extends ClientUserBaseRepository<UserAgreement, Long> {

    /**
     * MongoDB字段常量
     */
    private static final String ID = "_id";
    private static final String MALL_ID = "mallID";
    private static final String IS_ENABLE = "isEnable";
    private static final String STATUS = "status";
    private static final String AGREEMENT_VERSION_NAME = "agreementVersionName";
    private static final String UPDATOR_ID = "updatorID";
    private static final String UPDATOR = "updator";
    private static final String UPDATE_TIME = "updateTime";

    /**
     * 分页查询用户协议列表
     */
    public List<UserAgreement> pageByMallId(Long mallId, int pageIndex, int pageSize) {
        Criteria criteria = buildMallFilter(mallId);
        Query query = new Query(criteria).with(Sort.by(Sort.Direction.DESC, ID));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 统计用户协议数量
     */
    public long countByMallId(Long mallId) {
        Criteria criteria = buildMallFilter(mallId);
        Query query = new Query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    /**
     * 根据商场ID获取启用的用户协议
     */
    public UserAgreement getEnabledByMallId(Long mallId) {
        Criteria criteria = Criteria.where(MALL_ID).is(mallId)
                .and(IS_ENABLE).is(true)
                .and(STATUS).is(Status.Normal.getCode());
        Query query = new Query(criteria);
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 根据商场ID和版本名称获取用户协议
     */
    public UserAgreement getByMallIdAndAgreementVersionName(Long mallId, String agreementVersionName) {
        Criteria criteria = Criteria.where(MALL_ID).is(mallId)
                .and(AGREEMENT_VERSION_NAME).is(agreementVersionName)
                .and(STATUS).is(Status.Normal.getCode());
        Query query = new Query(criteria);
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 禁用商场其他启用的协议
     */
    public void disableOtherEnabled(Long mallId, Long userId, String userName) {
        Criteria criteria = Criteria.where(MALL_ID).is(mallId)
                .and(IS_ENABLE).is(true)
                .and(STATUS).is(Status.Normal.getCode());
        Query query = new Query(criteria);
        Update update = new Update()
                .set(IS_ENABLE, false)
                .set(UPDATOR_ID, userId)
                .set(UPDATOR, userName)
                .set(UPDATE_TIME, LocalDateTime.now());
        getMongoTemplate().updateMulti(query, update, getEntityClass());
    }

    /**
     * 根据ID列表获取用户协议列表
     */
    public List<UserAgreement> findListByIds(List<Long> ids) {
        Criteria criteria = Criteria.where(ID).in(ids)
                .and(STATUS).is(Status.Normal.getCode());
        Query query = new Query(criteria);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 构建商场过滤条件
     */
    private Criteria buildMallFilter(Long mallId) {
        List<Criteria> criteriaList = new ArrayList<>();
        if (mallId != null && mallId != 0) {
            criteriaList.add(Criteria.where(MALL_ID).is(mallId));
        }
        criteriaList.add(Criteria.where(STATUS).is(Status.Normal.getCode()));
        return new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
    }
}