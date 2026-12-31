package com.jd.mallcoo.mp.task.core.repository.mongo;

import com.jd.mallcoo.mp.pojo.entity.pqrtcode.DeliveryPoint;
import com.jd.mallcoo.mp.task.core.repository.mongo.base.MallSPBaseRepository;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;

@Repository
public class DeliveryPointRepository extends MallSPBaseRepository<DeliveryPoint, Long> {

    public List<DeliveryPoint> getDeliveryPointList(Query filter, int limit, int skip) {
        Query query = new Query();
//        if (filter != null) {
//            query.addCriteria(filter.getQueryObject());
//        }
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        query.limit(limit);
        query.skip(skip);
        return getList(query);
    }

    public List<DeliveryPoint> getListByStqcId(Long stqcID) {
        Query query = new Query(Criteria.where("smallTicketQrCodeID").is(stqcID));
        return getList(query);
    }

    public List<Long> getSTQCIDListByName(Long mallID, String name) {
        Query query = new Query();
        query.addCriteria(Criteria.where("mallID").is(mallID));
        if (name != null && !name.isEmpty()) {
            Pattern pattern = Pattern.compile(Pattern.quote(name), Pattern.CASE_INSENSITIVE);
            query.addCriteria(Criteria.where("thirdPartyName").regex(pattern));
        }
        query.fields().include("smallTicketQrCodeID");
        List<DeliveryPoint> list = getList(query);
        List<Long> result = new ArrayList<>();
        for (DeliveryPoint dp : list) {
            if (dp.getSmallTicketQrCodeID() != null) {
                result.add(dp.getSmallTicketQrCodeID());
            }
        }
        return result;
    }

    public List<DeliveryPoint> getByTicketIDList(List<Long> ticketIdList) {
        if (ticketIdList == null || ticketIdList.isEmpty()) {
            return new ArrayList<>();
        }
        Query query = new Query(Criteria.where("smallTicketQrCodeID").in(ticketIdList));
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        return getList(query);
    }

    public void insertBatch(List<DeliveryPoint> deliveryList) {
        if (deliveryList == null || deliveryList.isEmpty()) {
            return;
        }
        for (DeliveryPoint point : deliveryList) {
                insert(point);
            }
        }

    public List<DeliveryPoint> getList(Long ticketID, int skip, int pageSize) {
        Query query = new Query(Criteria.where("smallTicketQrCodeID").is(ticketID));
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        query.skip(skip);
        query.limit(pageSize);
        return getList(query);
    }

    public long getCount(Long ticketID) {
        Query query = new Query(Criteria.where("smallTicketQrCodeID").is(ticketID));
        return count(query);
    }
}
