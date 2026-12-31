package com.jd.mallcoo.custom.core.repository.mongo.henglong;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.henglong.HLMembershipChangeHistory;
import org.springframework.stereotype.Repository;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:07
 */
@Repository
public class MembershipChangeHistoryRepository extends BaseIDRepository<HLMembershipChangeHistory> {
    public HLMembershipChangeHistory getChangeInfo(long id) {
        HLMembershipChangeHistory entity = HLMembershipChangeHistory.CreateEntity(HLMembershipChangeHistory.class);
        entity.setId(id);
        return queryById(entity);
    }

}
