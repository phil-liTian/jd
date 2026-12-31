package com.jd.mallcoo.custom.core.repository.mongo.hj.car;

import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.request.hjLease.GetLeaseOrderListRequest;
import com.jd.mallcoo.custom.contract.request.hjcar.*;
import com.jd.mallcoo.custom.contract.response.hjLease.GetLeaseOrderListResponse;
import com.jd.mallcoo.custom.contract.response.hjcar.*;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.monthCard.HJMonthCardOrder;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;


@Repository
public class HJMonthCardOrderRepository extends BaseIDRepository<HJMonthCardOrder> {


    public Pager<GetCarOrderResponse> qryOrderListPage(GetOrderListRequest req) {

        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(req.getMallID()).and("UserID").is(req.getUserId());
        if (req.getOrderState() != null && req.getOrderState() > 0) {
            /**
             None(0,"无意义数据"),
             SUCCESS(1,"已完成"),
             CLOSE(2,"已取消"),
             WAIT_PAY(3, "待支付"),
                    WAIT_USE(4, "待生效"),
                    USING(5, "生效中"),
                    REFUNDING(6, "退款中"),
                    REFUNDED(7, "已退款"),
                    REFUND_FAILED(8, "退款失败")
             */
            switch (req.getOrderState()){
                case 1:
                    criteria.and("OrderStatus").is(1);
                    break;
                case 2:
                    criteria.and("OrderStatus").in(new ArrayList<>(){{
                        add(2);
                        add(6);
                        add(7);
                        add(8);
                    }});
                    break;
                case 3:
                    criteria.and("OrderStatus").is(3);
                    break;
                case 4:
                    criteria.and("OrderStatus").is(4);
                    break;
                case 5:
                    criteria.and("OrderStatus").is(5);
                    break;
            }
        }

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GetCarOrderResponse.class);
    }



}
