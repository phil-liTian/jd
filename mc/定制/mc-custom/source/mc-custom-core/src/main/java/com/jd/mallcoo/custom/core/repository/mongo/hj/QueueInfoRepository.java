package com.jd.mallcoo.custom.core.repository.mongo.hj;

import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import com.jd.mallcoo.custom.contract.dto.hjactivity.QueueInfoRecordDTO;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.HJQueueConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.HJQueueInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.HJSessionInfo;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import com.jd.mallcoo.custom.contract.base.Pager;

import java.time.LocalDateTime;

@Repository
public class QueueInfoRepository extends BaseIDRepository<HJQueueInfo> {

    public Pager<QueueInfoRecordDTO> qryQueueInfoListPage(BasePageRequest req) {

        LocalDateTime nowTime = LocalDateTime.now();
        LocalDateTime dayTime = LocalDateTime.of(nowTime.getYear(),nowTime.getMonth(),nowTime.getDayOfMonth(),0,0,0);;
        Criteria criteria = Criteria.where("MallID").is(req.getMallID()).and("EntryMethodType").is(1).and("Status").in(1,2,3,4,5,6).and("QueueTime").gte(dayTime);

        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.ASC, "Status")).with(Sort.by(Sort.Direction.ASC, "QueueTime"));
//        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, "QueueTime"));
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, QueueInfoRecordDTO.class, sortFunction, null);

    }


    /**
     * 回滚积分
     * 更新 排号状态
     */
    public HJQueueInfo updateQueueBonusStatus(HJQueueInfo request, OperateLog log)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(request.getId()).and("BonusStatus").in(1, -2);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("BonusStatus", request.getBonusStatus());
        if(log != null){
            update.push("Logs", log);
        }
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(query, update, options, HJQueueInfo.class);
    }

}
