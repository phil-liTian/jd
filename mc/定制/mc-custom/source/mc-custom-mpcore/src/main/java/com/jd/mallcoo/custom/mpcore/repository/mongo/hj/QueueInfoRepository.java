package com.jd.mallcoo.custom.mpcore.repository.mongo.hj;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.hjactivity.QueueInfoRecordRequest;
import com.jd.mallcoo.custom.mp.contract.response.hjactivity.QueueInfoRecordDTO;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;

import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.HJQueueInfo;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

@Repository
public class QueueInfoRepository extends BaseIDRepository<HJQueueInfo> {


    public Pager<QueueInfoRecordDTO> qryQueueInfoListPage(QueueInfoRecordRequest req) {

        LocalDateTime nowTime = LocalDateTime.now();
        LocalDateTime dayTime = LocalDateTime.of(nowTime.getYear(),nowTime.getMonth(),nowTime.getDayOfMonth(),0,0,0);;
        Criteria criteria = Criteria.where("MallID").is(req.getMallID()).and("EntryMethodType").is(1).and("QueueTime").gte(dayTime);

        if(StringUtils.isNotEmpty(req.getMobile())){
            criteria.and("Mobile").is(req.getMobile());
        }
        if (req.getStatus() != null && req.getStatus() > 0) {
            criteria.and("Status").is(req.getStatus());
        }

        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, "QueueTime"));

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, QueueInfoRecordDTO.class,  sortFunction, null);
    }

    public Pager<QueueInfoRecordDTO> qryQueueInfoListPageV2(QueueInfoRecordRequest req) {

        Criteria criteria = Criteria.where("MallID").is(req.getMallID());

        if(StringUtils.isNotEmpty(req.getMobile())){
            criteria.and("Mobile").is(req.getMobile());
        }
        if (req.getStatus() != null && req.getStatus() > 0) {
            criteria.and("Status").is(req.getStatus());
        }

        Criteria endTime = new Criteria();
        if (req.getTimeStart() != null) { //展示结束时间大于等于搜索开始时间
            endTime = Criteria.where("QueueTime").gte(req.getTimeStart());
        }
        Criteria startTime = new Criteria();
        if (req.getTimeEnd() != null) { //展示开始时间 小于【等于】 搜索结束时间
            startTime = Criteria.where("QueueTime").lte(req.getTimeEnd());
        }
        criteria.andOperator(endTime, startTime);

        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, "QueueTime"));

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, QueueInfoRecordDTO.class,  sortFunction, null);
    }

}
