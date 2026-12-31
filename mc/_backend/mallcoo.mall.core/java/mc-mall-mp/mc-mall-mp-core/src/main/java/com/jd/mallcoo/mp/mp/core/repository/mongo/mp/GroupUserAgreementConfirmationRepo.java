package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.ClientUserBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.agreement.GroupUserAgreementConfirmation;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;

/**
 * 集团用户协议确认 Repository
 * 对应 .NET: GroupUserAgreementConfirmationRepo
 * 注意：此类继承自 ClientUserBaseRepository，使用 SP_UserCenter 数据库
 */
@Repository
public class GroupUserAgreementConfirmationRepo extends ClientUserBaseRepository<GroupUserAgreementConfirmation, Long> {

    /**
     * MongoDB 字段名常量
     */
    private static final String FIELD_ID = "_id";
    private static final String FIELD_GROUP_ID = "GroupID";
    private static final String FIELD_USER_ID = "UserID";
    private static final String FIELD_USER_AGREEMENT_ID = "UserAgreementID";

    /**
     * 分页查询集团用户协议确认列表
     * @param groupId 集团ID
     * @param userId 用户ID
     * @param userAgreementId 用户协议ID
     * @param pageIndex 页码
     * @param pageSize 每页数量
     * @return 集团用户协议确认列表
     */
    public List<GroupUserAgreementConfirmation> pageByGroupIdAndUserId(Long groupId, Long userId, Long userAgreementId, int pageIndex, int pageSize) {
        Criteria criteria = buildFilter(groupId, userId, userAgreementId);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc(FIELD_ID)));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 统计集团用户协议确认数量
     * @param groupId 集团ID
     * @param userId 用户ID
     * @param userAgreementId 用户协议ID
     * @return 数量
     */
    public long countByGroupIdAndUserId(Long groupId, Long userId, Long userAgreementId) {
        Criteria criteria = buildFilter(groupId, userId, userAgreementId);
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    /**
     * 构建查询条件
     * @param groupId 集团ID
     * @param userId 用户ID
     * @param userAgreementId 用户协议ID
     * @return 查询条件
     */
    private Criteria buildFilter(Long groupId, Long userId, Long userAgreementId) {
        List<Criteria> criteriaList = new ArrayList<>();
        if (groupId != null && groupId != 0) {
            criteriaList.add(Criteria.where(FIELD_GROUP_ID).is(groupId));
        }
        if (userId != null && userId != 0) {
            criteriaList.add(Criteria.where(FIELD_USER_ID).is(userId));
        }
        if (userAgreementId != null && userAgreementId != 0) {
            criteriaList.add(Criteria.where(FIELD_USER_AGREEMENT_ID).is(userAgreementId));
        }
        return new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
    }
}
