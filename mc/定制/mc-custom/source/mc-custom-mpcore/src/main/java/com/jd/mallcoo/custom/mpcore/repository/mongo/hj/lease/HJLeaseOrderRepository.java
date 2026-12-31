package com.jd.mallcoo.custom.mpcore.repository.mongo.hj.lease;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.hjlease.GetLeaseOrderListRequest;
import com.jd.mallcoo.custom.mp.contract.response.hjlease.GetLeaseOrderResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.hj_lease.HJLeaseOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHStoredOrder;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;


@Repository
public class HJLeaseOrderRepository extends BaseIDRepository<HJLeaseOrder> {

    public HJLeaseOrder getStoredCardOrderByID(long id) {
        HJLeaseOrder entity = HJLeaseOrder.CreateEntity(HJLeaseOrder.class);
        entity.setId(id);
        return queryById(entity);

    }

    public Pager<GetLeaseOrderResponse> qryLeaseOrderListPage(GetLeaseOrderListRequest req) {

        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if (StringUtils.isNotEmpty(req.getMobile())) {
            criteria.and("Mobile").is(req.getMobile());
        }
        if (StringUtils.isNotEmpty(req.getOrderNo())) {
            criteria.and("OrderNo").is(req.getOrderNo());
        }
        if (StringUtils.isNotEmpty(req.getDeviceNo())) {
            criteria.and("DeviceNo").is(req.getDeviceNo());
        }
        if (req.getDeviceType() != null) {
            criteria.and("DeviceType").is(req.getDeviceType());
        }
        if(req.getOrderStatus() != null){
            criteria.and("OrderStatus").is(req.getOrderStatus());
        }
        if (StringUtils.isNotEmpty(req.getItemTitle())) {
            criteria.and("ItemTitle").regex(".*" + req.getItemTitle() + ".*");
        }

        Criteria endTime = new Criteria();
        if (req.getTimeStart() != null) { //展示结束时间大于等于搜索开始时间
            endTime = Criteria.where("CreateTime").gte(req.getTimeStart());
        }
        Criteria startTime = new Criteria();
        if (req.getTimeEnd() != null) { //展示开始时间 小于【等于】 搜索结束时间
            startTime = Criteria.where("CreateTime").lte(req.getTimeEnd());
        }
        criteria.andOperator(endTime, startTime);

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GetLeaseOrderResponse.class);
    }


    public void updateOrderInfo(HJLeaseOrder request){
        if(request.getId() > 0){
            Criteria whereCriteria = Criteria.where(DBConsts.ID).is(request.getId());
            Update update = new Update();
            update.set("UUID", request.getUuid());
            if(request.getUserID() != null && request.getUserID() > 0){
                update.set("UserID", request.getUserID());
            }
            if(StringUtils.isNotEmpty(request.getMobile())){
                update.set("Mobile", request.getMobile());
            }
            if(StringUtils.isNotEmpty(request.getCardNo())){
                update.set("CardNo", request.getCardNo());
            }
            if(request.getCardTypeID() != null && request.getCardTypeID() > 0){
                update.set("CardTypeID", request.getCardTypeID());
            }
            if(StringUtils.isNotEmpty(request.getCardTitle())){
                update.set("CardTitle", request.getCardTitle());
            }
            if(request.getCardLevel() != null && request.getCardLevel() > 0){
                update.set("CardLevel", request.getCardLevel());
            }
            Query query = new Query(whereCriteria);
            mongoTemplate.updateFirst(query, update, HJLeaseOrder.class);
        }
    }

}
