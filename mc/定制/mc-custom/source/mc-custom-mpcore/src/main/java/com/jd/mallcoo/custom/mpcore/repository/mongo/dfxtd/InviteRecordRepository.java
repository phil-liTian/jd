package com.jd.mallcoo.custom.mpcore.repository.mongo.dfxtd;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.dfxtd.GetInviteRecordListRequest;
import com.jd.mallcoo.custom.mp.contract.request.xingheCZK.GetShoppingCardOrderListRequest;
import com.jd.mallcoo.custom.mp.contract.response.dfxtd.GetInviteRecordResponse;
import com.jd.mallcoo.custom.mp.contract.response.xingheCZK.ShoppingCardOrderResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.dfxtd.DFXTDInviteRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;


@Repository
public class InviteRecordRepository extends BaseIDRepository<DFXTDInviteRecord> {


    public Pager<GetInviteRecordResponse> qryInviteRecordListPage(GetInviteRecordListRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if(req.getActivityID() != null){
            criteria.and("ActivityID").is(req.getActivityID());
        }
        if (req.getType() != null) {
            criteria.and("Type").is(req.getType());
        }
        if (StringUtils.isNotEmpty(req.getMobile())) {
            criteria.and("Mobile").is(req.getMobile());
        }
        if (req.getUpStatus() != null && req.getUpStatus() > 0) {
            criteria.and("UPStatus").is(req.getUpStatus());
        }
        Criteria endTime = new Criteria();
        if (req.getTimeStart() != null) { //展示结束时间大于等于搜索开始时间
            endTime = Criteria.where("CreateTime").gte(req.getTimeStart());
        }
        Criteria startTime = new Criteria();
        if (req.getTimeEnd() != null) { //展示开始时间 小于【等于】 搜索结束时间
            startTime = Criteria.where("CreateTime").lte(req.getTimeEnd());
        }
        criteria.andOperator(endTime, startTime);

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GetInviteRecordResponse.class);
    }





}
