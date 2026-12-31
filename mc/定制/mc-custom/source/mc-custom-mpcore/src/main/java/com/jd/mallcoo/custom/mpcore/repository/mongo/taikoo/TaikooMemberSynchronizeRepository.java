package com.jd.mallcoo.custom.mpcore.repository.mongo.taikoo;

import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.taikoo.MemberSyncRecordListReq;
import com.jd.mallcoo.custom.mp.contract.response.taikoo.TaikooMemberSyncRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.TaikooMemberSynchronize;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;

@Repository
public class TaikooMemberSynchronizeRepository extends BaseIDRepository<TaikooMemberSynchronize> {


    @Autowired
    protected MongoTemplate mongoTemplate;

    public Pager<TaikooMemberSyncRes> qryMemberSyncRecordPage(MemberSyncRecordListReq req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if(StringUtils.isNotEmpty(req.getMobile())){
            criteria.and("Mobile").is(req.getMobile());
        }
        if (req.getStatus() != null) {
            switch (req.getStatus()){
                case 1:
                    criteria.and("Status").is(1);
                    break;
                case 0:
                    criteria.and("Status").in(new ArrayList<>() {{
                        add(2);
                        add(3);
                        add(4);
                        add(5);
                    }});
                    break;
            }
        }
        Criteria endTime = new Criteria();
        if (req.getStartTime() != null) { //展示结束时间大于等于搜索开始时间
            endTime = Criteria.where("CreateTime").gte(req.getStartTime());
        }
        Criteria startTime = new Criteria();
        if (req.getEndTime() != null) { //展示开始时间 小于【等于】 搜索结束时间
            startTime = Criteria.where("CreateTime").lte(req.getEndTime());
        }
        criteria.andOperator(endTime, startTime);
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, TaikooMemberSyncRes.class);
    }


}
