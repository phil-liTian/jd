package com.jd.mallcoo.custom.mpcore.repository.mongo.xhj;

import com.jd.mallcoo.custom.mp.contract.request.xhj.thePoint.ExchangeRecordPageRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xhj.ExchangeThePointRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-06-20
 */
@Repository
public class ExchangeThePointRecordRepository  extends BaseIDRepository<ExchangeThePointRecord> {


    /**
     * 获取list
     * @return
     */
    public List<ExchangeThePointRecord> getExportList(ExchangeRecordPageRequest request) {
        Query query = new Query(getCriteria(request));
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        var list = mongoTemplate.find(query, ExchangeThePointRecord.class);
        return list;
    }

    public Criteria  getCriteria(ExchangeRecordPageRequest request){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        List<Criteria> criteriaList = new ArrayList<>();
        if (request.getStatus() != null) {
            criteriaList.add(Criteria.where("Status").is(request.getStatus()));
        }
        if (!StringUtils.isEmpty(request.getMobile())) {
            criteriaList.add(Criteria.where("Mobile").is(request.getMobile()));
        }
        if (request.getUserId() != null) {
            criteriaList.add(Criteria.where("UserId").is(request.getUserId()));
        }
        if (!StringUtils.isEmpty(request.getCardNo())) {
            criteriaList.add(Criteria.where("CardNo").is(request.getCardNo()));
        }
        if (!StringUtils.isEmpty(request.getOrderNo())) {
            criteriaList.add(Criteria.where("OrderNo").is(request.getOrderNo()));
        }
        if (request.getStartTime() != null && request.getEndTime() != null) {
            criteriaList.add(Criteria.where("CreateTime").gte(request.getStartTime()).lt(request.getEndTime()));
        } else if (request.getStartTime() != null) {
            criteriaList.add(Criteria.where("CreateTime").gte(request.getStartTime()));
        } else if (request.getEndTime() != null) {
            criteriaList.add(Criteria.where("CreateTime").lt(request.getEndTime()));
        }
        if (!CollectionUtils.isEmpty(criteriaList)) {
            criteria = criteria.andOperator(criteriaList);
        }
        return criteria;
    }
}
