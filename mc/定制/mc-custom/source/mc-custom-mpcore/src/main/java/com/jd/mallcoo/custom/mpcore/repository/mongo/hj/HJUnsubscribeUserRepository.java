package com.jd.mallcoo.custom.mpcore.repository.mongo.hj;

import com.jd.mallcoo.custom.mpcore.client.coupon.dto.GetRuleListByIDReponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseStringRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.UnsubscribeUser.HJUnsubscribeUser;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHRewardRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHStoredOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHStoredOrderRewardInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHStoredValueCard;
import com.mongodb.bulk.BulkWriteResult;
import org.springframework.data.mongodb.core.BulkOperations;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

@Repository
public class HJUnsubscribeUserRepository extends BaseStringRepository<HJUnsubscribeUser> {


    public void upsertUnsubscribeUser(List<HJUnsubscribeUser> userList){

        BulkOperations bulkOps = mongoTemplate.bulkOps(BulkOperations.BulkMode.UNORDERED, HJUnsubscribeUser.class);

        for (HJUnsubscribeUser user : userList) {
            Query query = new Query(Criteria.where(DBConsts.MAll_ID).is(user.getMallId()).and("UserId").is(user.getUserId()).and("Mobile").is(user.getMobile())
                    .and("GroupName").is(user.getGroupName()).and("TagName").is(user.getTagName()));
            Update update = new Update();
            update.set("MallID", user.getMallId());
            update.set("UserId", user.getUserId());
            update.set("Mobile", user.getMobile());
            update.set("GroupName", user.getGroupName());
            update.set("TagName", user.getTagName());
            update.set("Creator", user.getCreator());
            update.set("CreatorID", user.getCreatorId());
            update.set("CreateTime", user.getCreateTime());

            // 将更新操作添加到批量操作中，upsert为true表示如果不存在则插入
            bulkOps.upsert(query, update);
        }
        // 执行批量操作
        BulkWriteResult result = bulkOps.execute();
        // 可以根据需要处理结果
        System.out.println("Modified count: " + result.getModifiedCount());

    }


}
