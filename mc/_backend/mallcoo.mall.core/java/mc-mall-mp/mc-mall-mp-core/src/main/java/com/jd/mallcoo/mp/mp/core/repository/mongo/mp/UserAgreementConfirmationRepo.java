package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.ClientUserBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.agreement.UserAgreementConfirmation;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

/**
 * 用户协议确认 Repository
 * 对应 .NET: UserAgreementConfirmationRepo
 * 注意：此类继承自 ClientUserBaseRepository，使用 SP_UserCenter 数据库
 */
@Repository
public class UserAgreementConfirmationRepo extends ClientUserBaseRepository<UserAgreementConfirmation, Long> {

    /**
     * MongoDB字段常量
     */
    private static final String ID = "_id";
    private static final String MALL_ID = "mallID";
    private static final String USER_ID = "userID";
    private static final String USER_AGREEMENT_ID = "userAgreementID";

    /**
     * 分页查询用户协议确认列表
     */
    public List<UserAgreementConfirmation> pageByMallIdAndUserIdAndUserAgreementId(Long mallId, Long userId, Long userAgreementId, int pageIndex, int pageSize) {
        Criteria criteria = buildFilter(mallId, userId, userAgreementId);
        Query query = new Query(criteria).with(Sort.by(Sort.Direction.DESC, ID));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 统计用户协议确认数量
     */
    public long countByMallIdAndUserIdAndUserAgreementId(Long mallId, Long userId, Long userAgreementId) {
        Criteria criteria = buildFilter(mallId, userId, userAgreementId);
        Query query = new Query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    /**
     * 构建过滤条件
     */
    private Criteria buildFilter(Long mallId, Long userId, Long userAgreementId) {
        List<Criteria> criteriaList = new ArrayList<>();
        if (mallId != null && mallId != 0) {
            criteriaList.add(Criteria.where(MALL_ID).is(mallId));
        }
        if (userId != null && userId != 0) {
            criteriaList.add(Criteria.where(USER_ID).is(userId));
        }
        if (userAgreementId != null && userAgreementId != 0) {
            criteriaList.add(Criteria.where(USER_AGREEMENT_ID).is(userAgreementId));
        }
        return new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
    }
}