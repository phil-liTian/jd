package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.ClientUserBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.agreement.GroupCustomAgreement;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 集团自定义协议 Repository
 * 对应 .NET: GroupCustomAgreementRepo
 * 注意：此类继承自 ClientUserBaseRepository，使用 SP_UserCenter 数据库
 */
@Repository
public class GroupCustomAgreementRepo extends ClientUserBaseRepository<GroupCustomAgreement, Long> {

    /**
     * MongoDB 字段名常量
     */
    private static final String FIELD_ID = "_id";
    private static final String FIELD_AGREEMENT_VERSION_ID = "AgreementVersionID";
    private static final String FIELD_STATUS = "Status";

    /**
     * 根据协议版本ID获取列表
     * @param agreementVersionId 协议版本ID
     * @return 集团自定义协议列表
     */
    public List<GroupCustomAgreement> findListByAgreementVersionId(Long agreementVersionId) {
        Criteria criteria = Criteria.where(FIELD_AGREEMENT_VERSION_ID).is(agreementVersionId)
                .and(FIELD_STATUS).is(Status.Normal.getCode());
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.asc(FIELD_ID)));
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 批量插入
     * @param list 集团自定义协议列表
     */
    public void insertBatch(List<GroupCustomAgreement> list) {
        if (list != null && !list.isEmpty()) {
            super.insertBatch(list);
        }
    }
}
