package com.jd.mallcoo.custom.core.repository.mongo.hj.lease;

import com.jd.mallcoo.custom.contract.request.hjLease.GetLeaseOrderListRequest;
import com.jd.mallcoo.custom.contract.response.hjLease.GetLeaseOrderListResponse;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.hj_lease.HJLeaseOrder;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import com.jd.mallcoo.custom.contract.base.Pager;

import java.util.ArrayList;

@Repository
public class HJLeaseOrderRepository extends BaseIDRepository<HJLeaseOrder> {


    public Pager<GetLeaseOrderListResponse> qryLeaseOrderListPage(GetLeaseOrderListRequest req) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(req.getMallID());
        if(req.getUserId() > 0){
            criteria.and("UserID").is(req.getUserId());
        }else{
            criteria.and("UUID").is(req.getUuid()).orOperator(Criteria.where("UserID").is(null), Criteria.where("UserID").is(0));;
        }

        if (req.getOrderStatus() != null && req.getOrderStatus() > 0) {
            /**
             None(0,"无意义数据"),
             SUCCESS(1,"交易完成"),
             CLOSE(2,"交易关闭"),
             WAIT_PAY(3, "需归还，待支付押金"),
             WAIT_PAY_USE_FEE(4, "无需归还，待支付费用"),
             WAIT_LEND(5, "待出借"),
             WAIT_REMAND(6,"已出借，待归还"),
             WAIT_UF_PAY(7,"已归还，待支付使用费"),
             UF_PAYING(8,"使用费支付中"),
             REFUNDING(9, "押金退款中"),
             REFUND_FAILED(10, "押金退款失败"),
             LOSS(11, "遗失"),
             CLOSE_REFUND_FAILED(12, "异常订单，押金退款失败"),
             OPEN_DEVICE_TIMEOUT(13, "异常订单，开锁超时"),
             PAYING_USE_FEE(14, "无需归还，使用费支付中"),
             */
            switch (req.getOrderStatus()){
                case 1:
                    criteria.and("OrderStatus").is(1);
                    break;
                case 2:
                    criteria.and("OrderStatus").in(new ArrayList<>(){{
                        add(2);
                        add(11);
                    }});
                    break;
                case 3:
                    criteria.and("OrderStatus").in(new ArrayList<>() {{
                        add(3);
                        add(4);
                        add(5);
                        add(6);
                        add(7);
                        add(8);
                        add(9);
                        add(10);
                        add(14);
                    }});
                    break;
            }
        }

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GetLeaseOrderListResponse.class);
    }

    public void bindUserIDWithUUID(Long mallID, String uuid, Long userID){
        Criteria whereCriteria = Criteria.where(DBConsts.MAll_ID).is(mallID).and("UUID").is(uuid)
                .orOperator(Criteria.where("UserID").is(null), Criteria.where("UserID").is(0));
        Update update = new Update().set("UserID", userID);
        mongoTemplate.updateMulti(new Query(whereCriteria), update, HJLeaseOrder.class);

    }


    public void updateCabinetNoByOrderNo(Long mallID, String orderNo, String cabinetNo){
        if(StringUtils.isNotEmpty(cabinetNo)){
            Criteria whereCriteria = Criteria.where(DBConsts.MAll_ID).is(mallID).and("OrderNo").is(orderNo);
            Update update = new Update();
            update.set("CabinetNo", cabinetNo);
            Query query = new Query(whereCriteria);
            mongoTemplate.updateFirst(query, update, HJLeaseOrder.class);
        }
    }

}
