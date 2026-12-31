package com.jd.mallcoo.custom.mpcore.repository.mongo.wuyue;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.yubei.WYDrawLotsRecordRequest;
import com.jd.mallcoo.custom.mp.contract.request.yubei.WYDrawLotsRequest;
import com.jd.mallcoo.custom.mp.contract.response.yubei.WYDrawLotsRecordResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYDrawLotsRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

@Repository
public class WYDrawLotsRecordRepository extends BaseIDRepository<WYDrawLotsRecord> {

    @Autowired
    private MongoTemplate mongoTemplate;

    public Pager<WYDrawLotsRecordResponse> qryWYDrawLotsRecordPage(WYDrawLotsRecordRequest req) {

        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if (StringUtils.isNotEmpty(req.getItemTitle())) {
            criteria.and("ItemTitle").regex(".*" + req.getItemTitle() + ".*");
        }

        if(req.getUserID() != null){
            criteria.and("UserID").is(req.getUserID());
        }

        if (StringUtils.isNotEmpty(req.getMobile())) {
            criteria.and("Mobile").is(req.getMobile());
        }

        if(req.getHasWon() != null){
            criteria.and("HasWon").is(req.getHasWon());
        }

        if(req.getHasWhiteList() != null){
            criteria.and("HasWhiteList").is(req.getHasWhiteList());
        }

        if (req.getApplyTimeEnd() != null && req.getApplyTimeStart() != null) {
            Criteria endTime = Criteria.where("ApplyTime").gte(req.getApplyTimeStart()); //申请时间 大于等于 搜索开始时间
            Criteria startTime = Criteria.where("ApplyTime").lte(req.getApplyTimeEnd()); //申请时间 小于【等于】 搜索结束时间
            criteria.andOperator(endTime, startTime);
        }

        if (req.getDrawTimeStart() != null && req.getDrawTimeEnd() != null) {
            Criteria endTime = Criteria.where("DrawTime").gte(req.getDrawTimeStart()); //开奖时间 大于等于 搜索开始时间
            Criteria startTime = Criteria.where("DrawTime").lte(req.getDrawTimeEnd()); //开奖时间 小于【等于】 搜索结束时间
            criteria.andOperator(endTime, startTime);
        }

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, WYDrawLotsRecordResponse.class);
    }

}
