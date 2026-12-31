package com.jd.mallcoo.tuan.api.core.repository.mongo;

import com.jd.mallcoo.tuan.api.core.repository.mongo.base.TuanBaseRepository;
import com.jd.mallcoo.tuan.common.enums.GroupStatus;
import com.jd.mallcoo.tuan.pojo.mongo.GroupFound;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class GroupFoundRepository extends TuanBaseRepository<GroupFound, Long> {
    /**
     * 获取该团购多个拼主信息
     */
    public List<GroupFound> getGroupMasterInfos(long mallID, List<Long> tuanIds) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallId").is(mallID)
                .and("GroupStatus").is(GroupStatus.Spelling.getCode())
                .and("TuanId").in(tuanIds));
        return getList(query);
    }

    /**
     * 获取已经参加的正在拼单列表(拼单中,拼团人数未满)
     *
     * @param mallId         商场ID
     * @param tuanId         团购ID
     * @param groupOrderId   拼单订单ID列表
     * @param count          数量
     * @param groupPeopleNum 拼团人数
     * @return 拼单列表
     */
    public List<GroupFound> getOfferedGroupList(Long mallId, Long tuanId, List<Long> groupOrderId, Integer count, Integer groupPeopleNum) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallId").is(mallId)
                .and("TuanId").is(tuanId)
                .and("GroupStatus").is(GroupStatus.Spelling.getCode())
                .and("OfferedNumber").lt(groupPeopleNum)
                .and(ID).in(groupOrderId));
        query.with(Sort.by(Sort.Direction.ASC, "OpenGroupTime"));
        query.limit(count);

        return getList(query);
    }

    /**
     * 获取正在拼单列表(拼单中,拼团人数未满)
     *
     * @param mallId         商场ID
     * @param tuanId         团购ID
     * @param count          数量
     * @param groupIds       拼单ID列表
     * @param groupPeopleNum 拼团人数
     * @return 拼单列表
     */
    public List<GroupFound> getGroupList(Long mallId, Long tuanId, Integer count, List<Long> groupIds, Integer groupPeopleNum) {
        Query query = new Query();
        Criteria criteria = Criteria.where("MallId").is(mallId)
                .and("GroupStatus").is(GroupStatus.Spelling.getCode())
                .and("TuanId").is(tuanId)
                .and("OfferedNumber").lt(groupPeopleNum);

        if (groupIds != null && !groupIds.isEmpty()) {
            criteria.and(ID).nin(groupIds);
        }

        query.addCriteria(criteria);
        query.with(Sort.by(Sort.Direction.ASC, "OpenGroupTime"));
        query.limit(count);

        return getList(query);
    }


    /**
     * 获取正在拼单列表
     *
     * @param mallId 商场ID
     * @param tuanId 团购ID
     * @return 拼单列表
     */
    public List<GroupFound> getSpellingOrderList(Long mallId, Long tuanId) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallId").is(mallId)
                .and("GroupStatus").is(GroupStatus.Spelling.getCode())
                .and("TuanId").is(tuanId));
        query.fields().include(ID).include("OfferedNumber");

        return getList(query);
    }

    /**
     * 异步获取拼单记录
     * @param mallId 商场ID
     * @param tuanId 团购ID
     * @param groupId 拼团ID
     * @return 拼单记录
     */
    public GroupFound getGroupDetail(Long mallId, Long tuanId, Long groupId) {
        if (mallId < 0 || tuanId <= 0 || groupId <= 0) {
            return null;
        }
        Query query = new Query();
        query.addCriteria(Criteria.where("MallId").is(mallId)
                .and("TuanId").is(tuanId)
                .and(ID).is(groupId));

        return get(query);
    }

    public boolean updateGroupOfferedNumberInc(long groupId, long mallId, long tuanId, int groupPeopleNumber) {
        if (groupId < 0) {
            return false;
        }

        Query query = new Query();
        query.addCriteria(Criteria.where(ID).is(groupId)
                .and("MallId").is(mallId)
                .and("TuanId").is(tuanId)
                .and("OfferedNumber").lt(groupPeopleNumber));

        Update update = new Update();
        update.inc("OfferedNumber", 1);

        return updateOne(query, update).getModifiedCount() > 0;
    }
}
