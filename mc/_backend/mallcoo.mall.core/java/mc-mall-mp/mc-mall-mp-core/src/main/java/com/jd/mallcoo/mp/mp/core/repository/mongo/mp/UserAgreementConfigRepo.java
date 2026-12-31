package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.ClientUserBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.agreement.UserAgreementConfig;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 用户协议配置 Repository
 * 对应 .NET: UserAgreementConfigRepo
 * 注意：此类继承自 ClientUserBaseRepository，使用 SP_UserCenter 数据库
 */
@Repository
public class UserAgreementConfigRepo extends ClientUserBaseRepository<UserAgreementConfig, Long> {

    /**
     * MongoDB 字段名常量
     */
    private static final String ID = "_id";
    private static final String FIELD_MALL_ID = "MallID";
    private static final String FIELD_STATUS = "Status";
    private static final String FIELD_IS_USE_GROUP_USER_AGREEMENT = "IsUseGroupUserAgreement";
    private static final String FIELD_UPDATOR_ID = "UpdatorID";
    private static final String FIELD_UPDATOR = "Updator";
    private static final String FIELD_UPDATE_TIME = "UpdateTime";

    /**
     * 根据商场ID获取用户协议配置
     * @param mallId 商场ID
     * @return 用户协议配置
     */
    public UserAgreementConfig getByMallId(Long mallId) {
        Criteria criteria = Criteria.where(FIELD_MALL_ID).is(mallId)
                .and(FIELD_STATUS).is(Status.Normal.getCode());
        Query query = Query.query(criteria);
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 批量更新
     * @param criteria 查询条件
     * @param update 更新内容
     */
    public void updateMany(Criteria criteria, Update update) {
        Query query = Query.query(criteria);
        getMongoTemplate().updateMulti(query, update, getEntityClass());
    }

    /**
     * 禁用所有使用集团用户协议的商场配置
     * @param mallIdList 商场ID列表
     * @param updaterId 更新人ID
     * @param updater 更新人
     * @param updateTime 更新时间
     */
    public void disableUseGroupUserAgreementByMallIds(List<Long> mallIdList, Long updaterId, String updater, java.time.LocalDateTime updateTime) {
        Criteria criteria = Criteria.where(FIELD_IS_USE_GROUP_USER_AGREEMENT).is(true)
                .and(FIELD_STATUS).is(Status.Normal.getCode())
                .and(FIELD_MALL_ID).in(mallIdList);
        Update update = new Update()
                .set(FIELD_IS_USE_GROUP_USER_AGREEMENT, false)
                .set(FIELD_UPDATOR_ID, updaterId)
                .set(FIELD_UPDATOR, updater)
                .set(FIELD_UPDATE_TIME, updateTime);
        Query query = Query.query(criteria);
        getMongoTemplate().updateMulti(query, update, getEntityClass());
    }

    /**
     * 全量更新用户协议配置
     */
    public void update(UserAgreementConfig config) {
        Query query = new Query(Criteria.where(ID).is(config.getId()));
        getMongoTemplate().findAndReplace(query, config);
    }
}
