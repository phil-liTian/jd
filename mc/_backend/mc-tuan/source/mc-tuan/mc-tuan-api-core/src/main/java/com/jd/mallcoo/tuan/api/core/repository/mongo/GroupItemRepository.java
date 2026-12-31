package com.jd.mallcoo.tuan.api.core.repository.mongo;


import com.jd.mallcoo.tuan.api.core.repository.mongo.base.TuanBaseRepository;
import com.jd.mallcoo.tuan.common.enums.GroupIdentityType;
import com.jd.mallcoo.tuan.common.enums.OfferedGroupStatus;
import com.jd.mallcoo.tuan.pojo.mongo.GroupItem;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

@Repository
public class GroupItemRepository extends TuanBaseRepository<GroupItem, Long> {

    /**
     * 获取用户已参团的拼单记录(参团中和参团成功)
     *
     * @param mallId 商场ID
     * @param tuanId 团购ID
     * @param userId 用户ID
     * @return 拼单记录列表
     */
    public List<GroupItem> getGroupItemList(Long mallId, Long tuanId, Long userId) {
        List<Integer> offeredStatusList = new ArrayList<>();
        offeredStatusList.add(OfferedGroupStatus.Offering.getCode());
        offeredStatusList.add(OfferedGroupStatus.OfferedSuccess.getCode());

        Query query = new Query();
        query.addCriteria(Criteria.where("MallId").is(mallId)
                .and("TuanId").is(tuanId)
                .and("UserId").is(userId)
                .and("OfferedStatus").in(offeredStatusList));
        query.with(Sort.by(Sort.Direction.DESC, "CreateTime"));

        return getList(query);
    }

    /**
     * 异步获取多个拼团参团成员拼单记录
     *
     * @param mallId   商场ID
     * @param tuanId   团购ID
     * @param groupIds 拼单ID列表
     * @return 拼团记录列表
     */
    public List<GroupItem> getItemListByGroupIds(Long mallId, Long tuanId, List<Long> groupIds) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallId").is(mallId)
                .and("TuanId").is(tuanId)
                .and("OfferedStatus").is(OfferedGroupStatus.OfferedSuccess.getCode())
                .and("IdentityType").is(GroupIdentityType.Member.getCode())
                .and("GroupId").in(groupIds));

        return getList(query);
    }

    /**
     * 异步获取拼团参团成员拼单记录
     * @param mallId 商场ID
     * @param tuanId 团购ID
     * @param groupId 拼团ID
     * @return 拼单记录列表
     */
    public List<GroupItem> getItemListByGroupId(Long mallId, Long tuanId, Long groupId) {
        List<Integer> offeredStatusList = new ArrayList<>();
        offeredStatusList.add(OfferedGroupStatus.Offering.getCode());
        offeredStatusList.add(OfferedGroupStatus.OfferedSuccess.getCode());

        Query query = new Query();
        query.addCriteria(Criteria.where("MallId").is(mallId)
                .and("TuanId").is(tuanId)
                .and("OfferedStatus").in(offeredStatusList)
                .and("GroupId").is(groupId));

        return getList(query);
    }

    /**
     * 获取用户参团信息
     */
    public GroupItem getUserGroupItemByGroupId(long mallID, long tuanId, long groupId, long userId) {
        List<Integer> offeredStatusList = new ArrayList<>();
        offeredStatusList.add(OfferedGroupStatus.Offering.getCode());
        offeredStatusList.add(OfferedGroupStatus.OfferedSuccess.getCode());

        Query query = new Query();
        query.addCriteria(Criteria.where("MallId").is(mallID)
                .and("TuanId").is(tuanId)
                .and("GroupId").is(groupId)
                .and("UserId").is(userId)
                .and("OfferedStatus").in(offeredStatusList));
        return get(query);
    }
}
