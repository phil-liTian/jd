package com.jd.mallcoo.custom.mpcore.repository.mongo.hj.car;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.huiju.car.GetOrderListRequest;
import com.jd.mallcoo.custom.mp.contract.response.hjcar.GetCarOrderResponse;
import com.jd.mallcoo.custom.mp.contract.response.hjlease.GetLeaseOrderResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.monthCard.HJMonthCardOrder;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;


@Repository
public class HJMonthCardOrderRepository extends BaseIDRepository<HJMonthCardOrder> {


    public Pager<GetCarOrderResponse> qryOrderListPage(GetOrderListRequest req) {

        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if (StringUtils.isNotEmpty(req.getMobile())) {
            criteria.and("Mobile").is(req.getMobile());
        }
        if (StringUtils.isNotEmpty(req.getOrderNo())) {
            criteria.and("OrderNo").is(req.getOrderNo());
        }
        if (StringUtils.isNotEmpty(req.getPlateNo())) {
            criteria.and("PlateNo").regex(".*" + req.getPlateNo() + ".*");
        }
        if (StringUtils.isNotEmpty(req.getCardNo())) {
            criteria.and("CardNo").is(req.getCardNo());
        }
        if(req.getOrderStatus() != null){
            criteria.and("OrderStatus").is(req.getOrderStatus());
        }

//        Criteria endTime = new Criteria();
//        if (req.getTimeStart() != null) { //展示结束时间大于等于搜索开始时间
//            endTime = Criteria.where("CreateTime").gte(req.getTimeStart());
//        }
//        Criteria startTime = new Criteria();
//        if (req.getTimeEnd() != null) { //展示开始时间 小于【等于】 搜索结束时间
//            startTime = Criteria.where("CreateTime").lte(req.getTimeEnd());
//        }
//        criteria.andOperator(endTime, startTime);

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GetCarOrderResponse.class);
    }



}
