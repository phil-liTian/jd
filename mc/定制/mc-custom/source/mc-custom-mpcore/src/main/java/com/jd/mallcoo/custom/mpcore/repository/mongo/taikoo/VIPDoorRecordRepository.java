package com.jd.mallcoo.custom.mpcore.repository.mongo.taikoo;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.taikoo.DoorRecordListReq;
import com.jd.mallcoo.custom.mp.contract.response.taikoo.GetVIPDoorRecordRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.TaikooLiOpenDoorRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;


@Repository
public class VIPDoorRecordRepository extends BaseIDRepository<TaikooLiOpenDoorRecord> {


    @Autowired
    protected MongoTemplate mongoTemplate;

    public Pager<GetVIPDoorRecordRes> qryDoorRecordPage(DoorRecordListReq req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if(StringUtils.isNotEmpty(req.getDoorID())){
            criteria.and("DoorID").is(req.getDoorID());
        }
        if(StringUtils.isNotEmpty(req.getMobile())){
            criteria.and("Mobile").is(req.getMobile());
        }
        if(req.getStatus() != null){
            if(req.getStatus() == 1){
                criteria.and("Status").is(1);
            }else{
                criteria.and("Status").ne(1);
            }
        }

        if (req.getTimeStart() != null && req.getTimeEnd() != null) {
            Criteria endTime = Criteria.where("CreateTime").gte(req.getTimeStart()); //展示结束时间 大于等于 搜索开始时间
            Criteria startTime = Criteria.where("CreateTime").lte(req.getTimeEnd()); //展示开始时间 小于【等于】 搜索结束时间
            criteria.andOperator(endTime, startTime);
        }

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GetVIPDoorRecordRes.class);
    }


}
