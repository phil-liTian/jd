package com.jd.mallcoo.custom.mpcore.repository.mongo.message;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.message.AMNotifySettingDto;
import com.jd.mallcoo.custom.mp.contract.dto.message.NotifyRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.message.getNotifyRecordListRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.message.NotifyRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

@Repository
public class NotifyRecordRepository extends BaseIDRepository<NotifyRecord> {
    public Pager<NotifyRecordDto> getNotifyRecordList(getNotifyRecordListRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        if(request.getSettingId()!=null)
        {
            criteria.and("settingId").is(request.getSettingId());
        }
        if (StringUtils.isNotBlank(request.getNotifyAccount())) {
            criteria.orOperator(Criteria.where("recipient.managerAccount")
                            .is(request.getNotifyAccount()),
                    Criteria.where("recipient.managerName")
                            .is(request.getNotifyAccount()));
        }
        if (StringUtils.isNotBlank(request.getChannelUserId())) {
            criteria.orOperator(Criteria.where("recipient.weComId")
                            .is(request.getChannelUserId()),
                    Criteria.where("recipient.weComAccount")
                            .is(request.getChannelUserId()));
        }
        if (request.getSendResult() != null) {
            criteria.and("sendResult").is(request.getSendResult());
        }
        if (request.getStartTime() != null && request.getEndTime() != null) {
            Criteria timeOp = Criteria.where("createTime").gte(request.getStartTime())
                    .lt(request.getEndTime());
            criteria.andOperator(timeOp);
        }
        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
        return this.getPage(request.getPageIndex(), request.getPageSize(), criteria, NotifyRecordDto.class, sortFunction, null);
    }
}

