package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.ClientUserBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.agreement.GroupUserAgreementConfig;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * 集团用户协议配置 Repository
 * 对应 .NET: GroupUserAgreementConfigRepo
 * 注意：此类继承自 ClientUserBaseRepository，使用 SP_UserCenter 数据库
 */
@Repository
public class GroupUserAgreementConfigRepo extends ClientUserBaseRepository<GroupUserAgreementConfig, Long> {

    /**
     * MongoDB 字段名常量
     */
    private static final String FIELD_ID = "_id";
    private static final String FIELD_GROUP_ID = "GroupID";
    private static final String FIELD_IS_OPEN_USER_AGREEMENT = "IsOpenUserAgreement";
    private static final String FIELD_STATUS = "Status";
    private static final String FIELD_UPDATOR_ID = "UpdatorID";
    private static final String FIELD_UPDATOR = "Updator";
    private static final String FIELD_UPDATE_TIME = "UpdateTime";

    /**
     * 根据集团ID获取配置
     * @param groupId 集团ID
     * @return 集团用户协议配置
     */
    public GroupUserAgreementConfig getByGroupId(Long groupId) {
        Criteria criteria = Criteria.where(FIELD_GROUP_ID).is(groupId)
                .and(FIELD_STATUS).is(Status.Normal.getCode());
        Query query = Query.query(criteria);
        return get(query);
    }

    /**
     * 判断集团用户协议是否开启
     * @param groupId 集团ID
     * @return 是否开启
     */
    public boolean isOpen(Long groupId) {
        Criteria criteria = Criteria.where(FIELD_GROUP_ID).is(groupId)
                .and(FIELD_IS_OPEN_USER_AGREEMENT).is(true)
                .and(FIELD_STATUS).is(Status.Normal.getCode());
        Query query = Query.query(criteria);
        return getMongoTemplate().exists(query, getEntityClass());
    }

    /**
     * 更新配置开关及审计字段
     * @param id 配置ID
     * @param isOpenUserAgreement 是否开启用户协议
     * @param updatorId 更新人ID
     * @param updator 更新人名称
     * @param updateTime 更新时间
     */
    public void updateIsOpen(Long id, Boolean isOpenUserAgreement, Long updatorId, String updator, java.time.LocalDateTime updateTime) {
        Criteria criteria = Criteria.where(FIELD_ID).is(id);
        Update update = new Update()
                .set(FIELD_IS_OPEN_USER_AGREEMENT, isOpenUserAgreement)
                .set(FIELD_UPDATOR_ID, updatorId)
                .set(FIELD_UPDATOR, updator)
                .set(FIELD_UPDATE_TIME, updateTime);
        getMongoTemplate().updateFirst(Query.query(criteria), update, getEntityClass());
    }
}
