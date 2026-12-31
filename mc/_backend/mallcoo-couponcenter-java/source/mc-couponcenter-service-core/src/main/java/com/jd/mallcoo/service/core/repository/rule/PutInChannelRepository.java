package com.jd.mallcoo.service.core.repository.rule;

import com.jd.mallcoo.enums.State;
import com.jd.mallcoo.enums.basic.CouponChangeChannelV2;
import com.jd.mallcoo.pojo.basic.PutInChannel;
import com.jd.mallcoo.service.core.repository.base.CouponBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 投放渠道表 - 仓储
 */
@Repository
public class PutInChannelRepository extends CouponBaseRepository<PutInChannel, Long> {

    /**
     * 根据主键ID集合，获取其对应的投放渠道集合
     *
     * @param ids 渠道ID集合
     * @return
     */
    public List<PutInChannel> getListByIDs(List<Long> ids) {
        Query query = new Query(Criteria.where("_id").in(ids));
        query.fields().exclude("CreateID").exclude("CreateName").exclude("CreateTime")
                .exclude("UpdateID").exclude("UpdateName").exclude("UpdateTime");
        return super.getList(query);
    }

    /**
     * 根据主键ID获取其对应的投放渠道枚举值
     *
     * @param id 渠道主键ID
     * @return
     */
    public PutInChannel getChannelValue(long id) {
        Query query = new Query(Criteria.where("_id").is(id));
        query.fields().include("_id").include("ChannelEnumValue");
        return super.get(query);
    }

    /**
     * 查询投放渠道列表
     *
     * @return
     */
    public List<PutInChannel> getListByChannel(CouponChangeChannelV2 channel) {
        Query query = new Query(Criteria.where("State").is(State.Normal.getCode()));
        if (channel != null && channel.getCode() > 0) {
            query.addCriteria(Criteria.where("ChannelEnumValue").is(channel.getCode()));
        }
        return super.getList(query);
    }
}
