package com.jd.mallcoo.custom.mpcore.repository.mongo.dlsdgc;

import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.dlsdgc.GiftActivityListRequest;
import com.jd.mallcoo.custom.mp.contract.response.dlsdgc.GiftActivityResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.dlsdgc.GiftActivity;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

@Repository
public class GiftActivityRepository extends BaseRepository<GiftActivity> {

    @Autowired
    private MongoTemplate mongoTemplate;

    public Pager<GiftActivityResponse> qryGiftActivityListPage(GiftActivityListRequest req) {

        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        //类型  展示时间  标题名称
        if (StringUtils.isNotEmpty(req.getName())) {
            criteria.and("Name").regex(".*" + req.getName() + ".*");
        }

        Criteria endTime = new Criteria();
        if (StringUtils.isNotEmpty(req.getTimeStart())) { //展示结束时间大于等于搜索开始时间
            endTime = Criteria.where("EndTime").gte(DateTimeUtil.parse(req.getTimeStart()));
        }
        Criteria startTime = new Criteria();
        if (StringUtils.isNotEmpty(req.getTimeEnd())) { //展示开始时间 小于【等于】 搜索结束时间
//            startTime = Criteria.where("StartTime").lte(DateTimeUtil.parse(req.getTimeEnd()));//注释掉
            startTime = Criteria.where("StartTime").lt(DateTimeUtil.parse(req.getTimeEnd()));
        }
        criteria.andOperator(endTime, startTime);
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GiftActivityResponse.class);
    }

    public GiftActivity getGiftActivity(long aid) {
        GiftActivity entity = GiftActivity.CreateEntity(GiftActivity.class);
        entity.setId(aid);
        return queryById(entity);
    }

}
