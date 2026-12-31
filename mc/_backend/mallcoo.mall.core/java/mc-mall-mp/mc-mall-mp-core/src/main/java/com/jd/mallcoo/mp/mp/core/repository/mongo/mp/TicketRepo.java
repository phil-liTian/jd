package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.restaurant.Ticket;
import com.jd.mallcoo.mp.common.enums.restaurant.TicketOrderStatus;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 排号小票 Repository
 * 对应 .NET: TicketRepo
 */
@Repository
public class TicketRepo extends SPMallBaseRepository<Ticket, Long> {

    public List<Ticket> getList(Long mallID, Long shopID, Long userId, LocalDateTime startDate, LocalDateTime endDate,
                                 TicketOrderStatus orderStatus, Integer vipStatus, String mobile, int pageIndex, int pageSize, Long id) {
        Criteria criteria = getFilter(mallID, shopID, userId, startDate, endDate, orderStatus, vipStatus, mobile, id);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc("TicketDate")));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    public long getCount(Long mallID, Long shopID, Long userId, LocalDateTime startDate, LocalDateTime endDate,
                        TicketOrderStatus orderStatus, Integer vipStatus, String mobile) {
        Criteria criteria = getFilter(mallID, shopID, userId, startDate, endDate, orderStatus, vipStatus, mobile, null);
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    private Criteria getFilter(Long mallID, Long shopID, Long userId, LocalDateTime startDate, LocalDateTime endDate,
                              TicketOrderStatus orderStatus, Integer vipStatus, String mobile, Long id) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("MallID").is(mallID));
        criteriaList.add(Criteria.where("IsSuccess").is(true));
        if (shopID != null && shopID != 0) {
            criteriaList.add(Criteria.where("ShopID").is(shopID));
        }
        if (userId != null &&  userId > 0) {
            try {
                criteriaList.add(Criteria.where("UserID").is(userId));
            } catch (NumberFormatException e) {
                criteriaList.add(Criteria.where("UserID").is(-1L));
            }
        }
        if (startDate != null) {
            criteriaList.add(Criteria.where("TicketDate").gte(startDate));
        }
        if (endDate != null) {
            criteriaList.add(Criteria.where("TicketDate").lte(endDate.plusDays(1)));
        }
        if (orderStatus != null) {
            criteriaList.add(Criteria.where("OrderStatus").is(orderStatus.getValue()));
        }
        if (vipStatus != null) {
            criteriaList.add(Criteria.where("IsVipQueue").is(vipStatus == 1));
        }
        if (mobile != null && !mobile.isEmpty()) {
            criteriaList.add(Criteria.where("Mobile").regex(mobile));
        }
        if (id != null && id > 0) {
            criteriaList.add(Criteria.where("ID").is(id));
        }
        return new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
    }
}
