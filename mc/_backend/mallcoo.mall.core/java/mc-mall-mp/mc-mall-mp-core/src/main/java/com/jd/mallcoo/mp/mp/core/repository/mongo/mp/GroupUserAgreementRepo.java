package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.ClientUserBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.agreement.GroupUserAgreement;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

/**
 * 集团用户协议 Repository
 * 对应 .NET: GroupUserAgreementRepo
 * 注意：此类继承自 ClientUserBaseRepository，使用 SP_UserCenter 数据库
 */
@Repository
public class GroupUserAgreementRepo extends ClientUserBaseRepository<GroupUserAgreement, Long> {

    /**
     * MongoDB 字段名常量
     */
    private static final String FIELD_ID = "_id";
    private static final String FIELD_GROUP_ID = "GroupID";
    private static final String FIELD_IS_ENABLE = "IsEnable";
    private static final String FIELD_STATUS = "Status";
    private static final String FIELD_UPDATOR_ID = "UpdatorID";
    private static final String FIELD_UPDATOR = "Updator";
    private static final String FIELD_UPDATE_TIME = "UpdateTime";

    /**
     * 分页查询集团用户协议列表
     * @param groupId 集团ID
     * @param pageIndex 页码
     * @param pageSize 每页数量
     * @return 集团用户协议列表
     */
    public List<GroupUserAgreement> pageByGroupId(Long groupId, int pageIndex, int pageSize) {
        Criteria criteria = buildFilter(groupId);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc(FIELD_ID)));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 统计集团用户协议数量
     * @param groupId 集团ID
     * @return 数量
     */
    public long countByGroupId(Long groupId) {
        Criteria criteria = buildFilter(groupId);
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    /**
     * 根据集团ID获取启用的集团用户协议
     * @param groupId 集团ID
     * @return 启用的集团用户协议
     */
    public GroupUserAgreement getEnabledByGroupId(Long groupId) {
        Criteria criteria = Criteria.where(FIELD_GROUP_ID).is(groupId)
                .and(FIELD_IS_ENABLE).is(true)
                .and(FIELD_STATUS).is(Status.Normal.getCode());
        Query query = Query.query(criteria);
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 根据ID列表查询
     * @param ids ID列表
     * @return 集团用户协议列表
     */
    public List<GroupUserAgreement> findListByIds(List<Long> ids) {
        Criteria criteria = Criteria.where(FIELD_ID).in(ids)
                .and(FIELD_STATUS).is(Status.Normal.getCode());
        Query query = Query.query(criteria);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 根据条件查询单个
     * @param criteria 查询条件
     * @return 集团用户协议
     */
    public GroupUserAgreement getOne(Criteria criteria) {
        Query query = Query.query(criteria);
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 构建查询条件
     * @param groupId 集团ID
     * @return 查询条件
     */
    private Criteria buildFilter(Long groupId) {
        List<Criteria> criteriaList = new ArrayList<>();
        if (groupId != null && groupId != 0) {
            criteriaList.add(Criteria.where(FIELD_GROUP_ID).is(groupId));
        }
        criteriaList.add(Criteria.where(FIELD_STATUS).is(Status.Normal.getCode()));
        return new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
    }

    /**
     * 根据ID和集团ID查询
     * @param id 协议ID
     * @param groupId 集团ID
     * @return 集团用户协议
     */
    public GroupUserAgreement getByIdAndGroupId(Long id, Long groupId) {
        Criteria criteria = Criteria.where(FIELD_ID).is(id)
                .and(FIELD_GROUP_ID).is(groupId)
                .and(FIELD_STATUS).is(Status.Normal.getCode());
        Query query = Query.query(criteria);
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 根据集团ID禁用所有启用的协议
     * @param groupId 集团ID
     * @param updater 更新人
     * @param updaterId 更新人ID
     * @param updateTime 更新时间
     */
    public void disableAllEnabledByGroupId(Long groupId, String updater, Long updaterId, java.time.LocalDateTime updateTime) {
        Criteria criteria = Criteria.where(FIELD_GROUP_ID).is(groupId)
                .and(FIELD_IS_ENABLE).is(true)
                .and(FIELD_STATUS).is(Status.Normal.getCode());
        Update update = new Update()
                .set(FIELD_IS_ENABLE, false)
                .set(FIELD_UPDATOR_ID, updaterId)
                .set(FIELD_UPDATOR, updater)
                .set(FIELD_UPDATE_TIME, updateTime);
        Query query = Query.query(criteria);
        getMongoTemplate().updateMulti(query, update, getEntityClass());
    }
}
