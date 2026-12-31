package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.ClientUserBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.agreement.GroupPrivacyAgreementAuthHistory;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 集团隐私协议授权历史 Repository
 * 对应 .NET: GroupPrivacyAgreementAuthHistoryRepo
 * 注意：此类继承自 ClientUserBaseRepository，使用 SP_UserCenter 数据库
 */
@Repository
public class GroupPrivacyAgreementAuthHistoryRepo extends ClientUserBaseRepository<GroupPrivacyAgreementAuthHistory, Long> {

    /**
     * MongoDB 字段名常量
     */
    private static final String FIELD_ID = "_id";
    private static final String FIELD_GROUP_ID = "GroupID";
    private static final String FIELD_USER_ID = "UserID";
    private static final String FIELD_USER_AGREEMENT_ID = "UserAgreementID";
    private static final String FIELD_LIGHT_USER_ID = "LightUserID";
    private static final String FIELD_DATA_SOURCE = "DataSource";
    private static final String FIELD_CREATE_TIME = "CreateTime";

    /**
     * 分页查询集团隐私协议授权历史列表
     * @param groupId 集团ID
     * @param userId 用户ID
     * @param userAgreementId 用户协议ID
     * @param lightUserID 轻量用户ID
     * @param authTimeStart 授权开始时间
     * @param authTimeEnd 授权结束时间
     * @param authDataSource 数据来源
     * @param pageIndex 页码
     * @param pageSize 每页数量
     * @return 集团隐私协议授权历史列表
     */
    public List<GroupPrivacyAgreementAuthHistory> pageByGroupId(Long groupId, Long userId, Long userAgreementId,
                                                          String lightUserID, LocalDateTime authTimeStart, LocalDateTime authTimeEnd,
                                                          Integer authDataSource, int pageIndex, int pageSize) {
        Criteria criteria = buildCriteria(groupId, userId, userAgreementId, lightUserID, authTimeStart, authTimeEnd, authDataSource);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc(FIELD_ID)));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 统计集团隐私协议授权历史数量
     * @param groupId 集团ID
     * @param userId 用户ID
     * @param userAgreementId 用户协议ID
     * @param lightUserID 轻量用户ID
     * @param authTimeStart 授权开始时间
     * @param authTimeEnd 授权结束时间
     * @param authDataSource 数据来源
     * @return 数量
     */
    public long countByGroupId(Long groupId, Long userId, Long userAgreementId,
                        String lightUserID, LocalDateTime authTimeStart, LocalDateTime authTimeEnd,
                        Integer authDataSource) {
        Criteria criteria = buildCriteria(groupId, userId, userAgreementId, lightUserID, authTimeStart, authTimeEnd, authDataSource);
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    /**
     * 构建查询条件
     * @param groupId 集团ID
     * @param userId 用户ID
     * @param userAgreementId 用户协议ID
     * @param lightUserID 轻量用户ID
     * @param authTimeStart 授权开始时间
     * @param authTimeEnd 授权结束时间
     * @param authDataSource 数据来源
     * @return 查询条件
     */
    private Criteria buildCriteria(Long groupId, Long userId, Long userAgreementId,
                                  String lightUserID, LocalDateTime authTimeStart, LocalDateTime authTimeEnd,
                                  Integer authDataSource) {
        List<Criteria> criteriaList = new ArrayList<>();
        
        if (groupId != null && groupId > 0) {
            criteriaList.add(Criteria.where(FIELD_GROUP_ID).is(groupId));
        }
        if (userId != null && userId > 0) {
            criteriaList.add(Criteria.where(FIELD_USER_ID).is(userId));
        }
        if (userAgreementId != null && userAgreementId > 0) {
            criteriaList.add(Criteria.where(FIELD_USER_AGREEMENT_ID).is(userAgreementId));
        }
        if (lightUserID != null && !lightUserID.isEmpty()) {
            criteriaList.add(Criteria.where(FIELD_LIGHT_USER_ID).is(lightUserID));
        }
        if (authDataSource != null) {
            criteriaList.add(Criteria.where(FIELD_DATA_SOURCE).is(authDataSource));
        }
        if (authTimeStart != null && authTimeEnd != null) {
            criteriaList.add(Criteria.where(FIELD_CREATE_TIME).gte(authTimeStart).lte(authTimeEnd));
        } else if (authTimeStart != null) {
            criteriaList.add(Criteria.where(FIELD_CREATE_TIME).gte(authTimeStart));
        } else if (authTimeEnd != null) {
            criteriaList.add(Criteria.where(FIELD_CREATE_TIME).lte(authTimeEnd));
        }
        
        if (criteriaList.isEmpty()) {
            return new Criteria();
        }
        return new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
    }
}
