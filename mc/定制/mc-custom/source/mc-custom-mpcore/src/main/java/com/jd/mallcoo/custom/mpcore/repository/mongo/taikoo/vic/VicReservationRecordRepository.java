package com.jd.mallcoo.custom.mpcore.repository.mongo.taikoo.vic;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.taikoo.vic.VicReservationRecordListByCalendarDayRequest;
import com.jd.mallcoo.custom.mp.contract.request.taikoo.vic.VicReservationRecordListRequest;
import com.jd.mallcoo.custom.mp.contract.response.taikoo.vic.VicReservationRecordResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.vic.VicReservationRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/10/10
 * @Desc 太古汇预约记录Repository
 */
@Repository
public class VicReservationRecordRepository extends BaseRepository<VicReservationRecord> {

    /**
     * 分页查询预约记录
     * @param request 查询请求
     * @return 分页结果
     */
    public Pager<VicReservationRecordResponse> pageQuery(VicReservationRecordListRequest request) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        
        if (StringUtils.isNotBlank(request.getMobile())) {
            criteria.and("mobile").is(request.getMobile());
        }
        
        if (request.getStatus() != null) {
            criteria.and("status").is(request.getStatus());
        }
        else
            criteria.and("status").ne(6);
        
        if (request.getReservationType() != null) {
            criteria.and("reservationType").is(request.getReservationType());
        }
        
        if (request.getReservationCategory() != null) {
            criteria.and("reservationCategory").is(request.getReservationCategory());
        }
        
        if (request.getIsServed() != null) {
            criteria.and("isServed").is(request.getIsServed());
        }
        
        if (request.getReservationStartDate()!=null && request.getReservationEndDate()!=null) {
            criteria.and("reservationDate").gte(request.getReservationStartDate())
                    .lte(request.getReservationEndDate());
        }
        
        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.UPDATE_TIME));
        return getPage(request.getPageIndex(), request.getPageSize(), criteria,
                VicReservationRecordResponse.class, sortFunction, null);
    }

    public List<VicReservationRecord> getReservationRecordListByCalendarDay(VicReservationRecordListByCalendarDayRequest request) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                .and("status").in(1,2,3,5);

        if (StringUtils.isNotBlank(request.getMobile())) {
            criteria.and("mobile").is(request.getMobile());
        }


        if (request.getReservationType() != null) {
            criteria.and("reservationType").is(request.getReservationType());
        }

        criteria = criteria.and("reservationDate").is(request.getCalendarDay());

        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.ASC, DBConsts.CREATE_TIME));
        return query(criteria, sortFunction);
    }

    public List<VicReservationRecord> findByReservationDate(Long mallID, LocalDate reservationDate,
                                      LocalTime reservationSession,
                                      List<String> tableIds) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and("status").in(1,2)
                .and("tableId").in(tableIds)
                .and("reservationDate").is(reservationDate)
                .and("reservationTime").gte(reservationSession);
        return query(criteria);
    }

    public boolean existReservationRecord(Long mallID, Long userId, LocalDate reservationDate) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and("status").nin(4,5)
                .and("userId").in(userId)
                .and("reservationDate").is(reservationDate);
        return count(criteria) > 0;
    }

    public VicReservationRecord findById(Long mallId,Long reservationId) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(reservationId)
                .and(DBConsts.MAll_ID).is(mallId);
        return queryOne(criteria);
    }


}