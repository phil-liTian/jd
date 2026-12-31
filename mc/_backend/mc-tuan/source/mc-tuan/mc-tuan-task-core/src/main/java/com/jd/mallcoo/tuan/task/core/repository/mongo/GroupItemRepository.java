package com.jd.mallcoo.tuan.task.core.repository.mongo;


import com.jd.mallcoo.tuan.common.enums.OfferedGroupStatus;
import com.jd.mallcoo.tuan.pojo.mongo.GroupItem;
import com.jd.mallcoo.tuan.task.core.repository.mongo.base.TuanBaseRepository;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class GroupItemRepository extends TuanBaseRepository<GroupItem, Long> {

    /**
     * 同步获取参团成功的拼团记录
     */
    public List<GroupItem> getGroupItemList(long mallId, long tuanId, long groupId, Integer offeredStatus) {
        if (mallId <= 0 || tuanId <= 0) {
            return null;
        }
        Criteria criteria = Criteria.where("MallId").is(mallId)
                .and("TuanId").is(tuanId)
                .and("GroupId").is(groupId)
                .and("OfferedStatus").is(offeredStatus);
        Query query = new Query(criteria);
        return getList(query);
    }

    public List<GroupItem> getGroupItemList(long mallId, long tuanId, long groupId, List<Integer> offeredStatusList) {
        if (mallId <= 0 || tuanId <= 0 || groupId <= 0) {
            return null;
        }
        Criteria criteria = Criteria.where("MallId").is(mallId)
                .and("TuanId").is(tuanId)
                .and("GroupId").is(groupId);
        if (!offeredStatusList.isEmpty()) {
            criteria = criteria.and("OfferedStatus").in(offeredStatusList);
        }
        Query query = new Query(criteria);
        return getList(query);
    }

    /**
     * 更改参团信息
     * @param groupItem 团购项目信息
     */
    public void updateOfferedGroupInfo(GroupItem groupItem) {
        Criteria criteria = Criteria.where(ID).is(groupItem.getId())
                .and("MallId").is(groupItem.getMallId())
                .and("TuanId").is(groupItem.getTuanId())
                .and("GroupId").is(groupItem.getGroupId());

        Query query = new Query(criteria);

        Update update = new Update()
                .set("OffertdSuccessTime", groupItem.getOffertdSuccessTime())
                .set("OfferedStatus", groupItem.getOfferedStatus());

        updateOne(query, update);
    }

    public GroupItem getGroupItem(Long mallId, Long tuanId, Long groupId, String orderId) {
        if (StringUtils.isEmpty(orderId) || mallId <= 0 || tuanId <= 0 || groupId <= 0)
            return null;

        Criteria criteria = Criteria.where("MallId").is(mallId)
                .and("TuanId").is(tuanId)
                .and("OrderId").is(orderId)
                .and("GroupId").is(groupId)
                .and("OfferedStatus").is(OfferedGroupStatus.Offering.getCode());

        Query query = new Query(criteria);

        return get(query);
    }

    /**
     * 参团失败处理结果
     * @param groupItem 团购项目信息
     */
    public void updateOfferedGroupFailedResult(GroupItem groupItem) {
        if (groupItem.getMallId() <= 0 || groupItem.getTuanId() <= 0 || groupItem.getGroupId() <= 0)
            return;

        Criteria criteria = Criteria.where(ID).is(groupItem.getId())
                .and("MallId").is(groupItem.getMallId())
                .and("TuanId").is(groupItem.getTuanId())
                .and("GroupId").is(groupItem.getGroupId());

        Query query = new Query(criteria);

        Update update = new Update().set("OfferedStatus", groupItem.getOfferedStatus());

        updateOne(query, update);
    }
}
