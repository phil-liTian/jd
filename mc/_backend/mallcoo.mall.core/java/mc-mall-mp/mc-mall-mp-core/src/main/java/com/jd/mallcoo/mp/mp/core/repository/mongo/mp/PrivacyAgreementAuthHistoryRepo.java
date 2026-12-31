package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.ClientUserBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.agreement.PrivacyAgreementAuthHistory;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 隐私协议授权历史 Repository
 * 对应 .NET: PrivacyAgreementAuthHistoryRepo
 * 注意：此类继承自 ClientUserBaseRepository，使用 SP_UserCenter 数据库
 */
@Repository
public class PrivacyAgreementAuthHistoryRepo extends ClientUserBaseRepository<PrivacyAgreementAuthHistory, Long> {

    /** 字段常量 */
    private static final String MALL_ID = "MallID";
    private static final String USER_ID = "UserID";
    private static final String USER_AGREEMENT_ID = "UserAgreementID";
    private static final String LIGHT_USER_ID = "LightUserID";
    private static final String DATA_SOURCE = "DataSource";
    private static final String CREATE_TIME = "CreateTime";
    private static final String ID = "_id";

    /**
     * 分页查询
     *
     * @param mallID          商场ID
     * @param userID          用户ID
     * @param userAgreementID 用户协议ID
     * @param lightUserID     轻用户ID
     * @param authTimeStart   授权时间开始
     * @param authTimeEnd     授权时间结束
     * @param authDataSource  授权数据源
     * @param pageIndex       页码
     * @param pageSize        页大小
     * @return 隐私协议授权历史列表
     */
    public List<PrivacyAgreementAuthHistory> pageByMallId(Long mallID, Long userID, Long userAgreementID,
                                                           String lightUserID, LocalDateTime authTimeStart,
                                                           LocalDateTime authTimeEnd, Integer authDataSource,
                                                           int pageIndex, int pageSize) {
        Criteria criteria = buildCriteria(mallID, userID, userAgreementID, lightUserID, authTimeStart, authTimeEnd, authDataSource);
        Query query = Query.query(criteria)
                .with(Sort.by(Sort.Order.desc(ID)))
                .skip((long) (pageIndex - 1) * pageSize)
                .limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 统计数量
     *
     * @param mallID          商场ID
     * @param userID          用户ID
     * @param userAgreementID 用户协议ID
     * @param lightUserID     轻用户ID
     * @param authTimeStart   授权时间开始
     * @param authTimeEnd     授权时间结束
     * @param authDataSource  授权数据源
     * @return 记录数量
     */
    public long countByMallId(Long mallID, Long userID, Long userAgreementID,
                              String lightUserID, LocalDateTime authTimeStart,
                              LocalDateTime authTimeEnd, Integer authDataSource) {
        Criteria criteria = buildCriteria(mallID, userID, userAgreementID, lightUserID, authTimeStart, authTimeEnd, authDataSource);
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    /**
     * 构建查询条件
     */
    private Criteria buildCriteria(Long mallID, Long userID, Long userAgreementID,
                                   String lightUserID, LocalDateTime authTimeStart,
                                   LocalDateTime authTimeEnd, Integer authDataSource) {
        List<Criteria> criteriaList = new ArrayList<>();

        if (mallID != null && mallID > 0) {
            criteriaList.add(Criteria.where(MALL_ID).is(mallID));
        }
        if (userID != null && userID > 0) {
            criteriaList.add(Criteria.where(USER_ID).is(userID));
        }
        if (userAgreementID != null && userAgreementID > 0) {
            criteriaList.add(Criteria.where(USER_AGREEMENT_ID).is(userAgreementID));
        }
        if (lightUserID != null && !lightUserID.isEmpty()) {
            criteriaList.add(Criteria.where(LIGHT_USER_ID).is(lightUserID));
        }
        if (authDataSource != null) {
            criteriaList.add(Criteria.where(DATA_SOURCE).is(authDataSource));
        }
        if (authTimeStart != null && authTimeEnd != null) {
            criteriaList.add(Criteria.where(CREATE_TIME).gte(authTimeStart).lte(authTimeEnd));
        } else if (authTimeStart != null) {
            criteriaList.add(Criteria.where(CREATE_TIME).gte(authTimeStart));
        } else if (authTimeEnd != null) {
            criteriaList.add(Criteria.where(CREATE_TIME).lte(authTimeEnd));
        }

        if (criteriaList.isEmpty()) {
            return new Criteria();
        }
        return new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
    }
}
