package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.styleinvitenew;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.styleinvitenew.InviteNewRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.xtd.styleinvitenew.ReceiverRecordListRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.styleinvitenew.InviteNewRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-11-23
 */
@Repository
public class InviteNewRecordRepository extends BaseIDRepository<InviteNewRecord> {
    /**
     * 分页获取记录
     * @param request
     * @return
     */
    public Pager<InviteNewRecordDto> getInviteNewRecordList(ReceiverRecordListRequest request){
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        Criteria cri=null;
        if(StringUtils.isNotEmpty(request.getSharer())){
            try {
                criteria.orOperator(Criteria.where("SharerCardNo").is(request.getSharer())
                        ,Criteria.where("SharerNickName").is(request.getSharer())
                        ,Criteria.where("SharerMobile").is(request.getSharer()),
                        Criteria.where("SharerId").is(Long.valueOf(request.getSharer()).longValue()));
            }catch (Exception ex){
                criteria.orOperator(Criteria.where("SharerCardNo").is(request.getSharer())
                        ,Criteria.where("SharerNickName").is(request.getSharer())
                        ,Criteria.where("SharerMobile").is(request.getSharer()));
            }
        }
        if(StringUtils.isNotEmpty(request.getReceiver())){
            try {
                criteria.orOperator(Criteria.where("ReceiverCardNo").is(request.getReceiver())
                        ,Criteria.where("ReceiverNickName").is(request.getReceiver())
                        ,Criteria.where("ReceiverMobile").is(request.getReceiver()),
                        Criteria.where("ReceiverId").is(Long.valueOf(request.getReceiver()).longValue()));
            }catch (Exception ex){
                criteria.orOperator(Criteria.where("ReceiverCardNo").is(request.getReceiver())
                        ,Criteria.where("ReceiverNickName").is(request.getReceiver())
                        ,Criteria.where("ReceiverMobile").is(request.getReceiver()));
            }
        }
        if (request.getReceiveTimeStart() != null) {
            cri=Criteria.where("ReceiveTime").gte(request.getReceiveTimeStart());
        }
        if (request.getReceiveTimeEnd() != null) {
            if(cri==null){
                cri=Criteria.where("ReceiveTime").lt(request.getReceiveTimeEnd());
            }else{
                cri.lt(request.getReceiveTimeEnd());
            }
        }
        if(cri!=null){
            criteria.andOperator(cri);
        }
        cri=null;
        if (request.getUseTimeStart() != null) {
            cri=Criteria.where("UseTime").gte(request.getUseTimeStart());
        }
        if (request.getUseTimeEnd() != null) {
            if(cri==null){
                cri=Criteria.where("UseTime").lt(request.getUseTimeEnd());
            }else{
                cri.lt(request.getUseTimeEnd());
            }
        }
        if(cri!=null){
            criteria.andOperator(cri);
        }
        if(request.getReceiverStatus()!=null){
            criteria.and("ReceiverStatus").is(request.getReceiverStatus());
        }else{
            criteria.and("ReceiverStatus").in(0,1);
        }
        criteria.and("ActivityId").is(request.getActivityId());
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, InviteNewRecord.class);
        query.skip((request.getPageIndex() - 1) * request.getPageSize());
        query.limit(request.getPageSize());
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

        List<InviteNewRecord> list = mongoTemplate.find(query, InviteNewRecord.class);
        var dto = ModelConverterUtil.toVos(list, InviteNewRecordDto.class);
        return new Pager(request.getPageIndex(), request.getPageSize(), totalCount, dto);
    }
}
