package com.jd.mallcoo.custom.mpcore.repository.mongo.hj.queue;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.hjactivity.BlacklistQueryRequest;
import com.jd.mallcoo.custom.mp.contract.request.hjlease.GetLeaseOrderListRequest;
import com.jd.mallcoo.custom.mp.contract.response.hjactivity.BlacklistRecordDTO;
import com.jd.mallcoo.custom.mp.contract.response.hjlease.GetLeaseOrderResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.HJBlacklistRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

/**
 * 黑名单配置Repository
 */
@Repository
public class HJBlacklistRecordRepository extends BaseRepository<HJBlacklistRecord> {

    public Pager<BlacklistRecordDTO> qryListPage(BlacklistQueryRequest request) {

        // 构建查询条件
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());

        // 添加过滤条件
        if (request.getMobile() != null && !request.getMobile().isEmpty()) {
            criteria.and("Mobile").is(request.getMobile());
        }

        if (request.getNickName() != null && !request.getNickName().isEmpty()) {
            criteria.and("NickName").is(request.getNickName());
        }

        if (request.getViolationType() != null) {
            criteria.and("ViolationType").is(request.getViolationType());
        }

        if (request.getRestrictionStatus() != null) {
            criteria.and("RestrictionStatus").is(request.getRestrictionStatus());
        }
        if (request.getAddType() != null) {
            criteria.and("AddType").is(request.getAddType());
        }

        Criteria endTime = new Criteria();
        if (request.getTimeStart() != null) { //展示结束时间大于等于搜索开始时间
            endTime = Criteria.where("CreateTime").gte(request.getTimeStart());
        }
        Criteria startTime = new Criteria();
        if (request.getTimeEnd() != null) { //展示开始时间 小于【等于】 搜索结束时间
            startTime = Criteria.where("CreateTime").lte(request.getTimeEnd());
        }
        criteria.andOperator(endTime, startTime);

        return getPage(request.getPageIndex(), request.getPageSize(), criteria, BlacklistRecordDTO.class);
    }

}