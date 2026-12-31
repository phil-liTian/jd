package com.jd.mallcoo.custom.core.repository.mongo.xtd.greenintegral;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.GreenWeChatData;
import com.mongodb.ReadPreference;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2023-04-11
 */
@Repository
public class GreenWeChatDataRepository {
    @Autowired
    protected MongoTemplate mongoTemplate;

    /**
     * 新增或者编辑数据
     * @param data
     * @return
     */
    public GreenWeChatData findAndModify(GreenWeChatData data) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(data.getGroupId()+"_"+data.getUserId());
        Update update = new Update();
        update.set("GroupId", data.getGroupId());
        update.set("UserId", data.getUserId());
        update.set("Latitude", data.getLatitude());
        update.set("Longitude", data.getLongitude());
        update.set("Step", data.getStep());
        update.set("UpdateTime", data.getUpdateTime());
        FindAndModifyOptions options = new FindAndModifyOptions();
        options.upsert(true);
        options.returnNew(true);
        data= mongoTemplate.findAndModify(new Query(criteria), update, options, GreenWeChatData.class);
        return data;
    }

    /**
     * 获取数据
     * @return
     */
    public GreenWeChatData getWeChatData(long groupId,long userId){
        var where = Criteria.where("UserId").is(userId).and("GroupId").is(groupId).and(DBConsts.IS_DEL).ne(true);
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            return mongoTemplate.findOne(new Query(where), GreenWeChatData.class);
        }catch (Exception ex)
        {
            throw new BizException(0, "获取用户异常");
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

}
