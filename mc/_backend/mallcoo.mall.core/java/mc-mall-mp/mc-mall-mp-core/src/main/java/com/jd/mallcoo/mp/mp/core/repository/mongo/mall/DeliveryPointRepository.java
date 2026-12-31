package com.jd.mallcoo.mp.mp.core.repository.mongo.mall;

import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.DeliveryPoint;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;

@Repository
public class DeliveryPointRepository extends SPMallBaseRepository<DeliveryPoint, Long> {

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
        Query query = new Query(Criteria.where("STQCID").is(stqcID));
        return getList(query);
    }

    public List<Long> getSTQCIDListByName(Long mallID, String name) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallID));
        if (name != null && !name.isEmpty()) {
            Pattern pattern = Pattern.compile(Pattern.quote(name), Pattern.CASE_INSENSITIVE);
            query.addCriteria(Criteria.where("ThirdPartyName").regex(pattern));
        }
        query.fields().include("STQCID");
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
        Query query = new Query(Criteria.where("STQCID").in(ticketIdList));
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
        Query query = new Query(Criteria.where("STQCID").is(ticketID));
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        query.skip(skip);
        query.limit(pageSize);
        return getList(query);
    }

    public long getCount(Long ticketID) {
        Query query = new Query(Criteria.where("STQCID").is(ticketID));
        return count(query);
    }

    /**
     * 分页查询投放点列表
     * 使用基类 {@link SPMallBaseRepository#getPageList} 统一处理分页逻辑
     *
     * @param ticketID  小票二维码ID
     * @param pageIndex 页码（从1开始）
     * @param pageSize  每页记录数
     * @return 分页结果
     */
    public Pager<DeliveryPoint> getPageList(Long ticketID, int pageIndex, int pageSize) {
        Query query = new Query(Criteria.where("STQCID").is(ticketID));
        return getPageList(query, pageIndex, pageSize, Sort.by(Sort.Direction.DESC, "_id"));
    }

    /**
     * 根据ID获取投放点
     */
    public DeliveryPoint getById(Long id) {
        return get(id);
    }
}
