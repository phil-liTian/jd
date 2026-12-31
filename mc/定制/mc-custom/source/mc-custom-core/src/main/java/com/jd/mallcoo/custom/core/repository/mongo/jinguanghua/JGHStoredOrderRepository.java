package com.jd.mallcoo.custom.core.repository.mongo.jinguanghua;

import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.request.jinguanghua.GetStoredCardOrderListRequest;
import com.jd.mallcoo.custom.contract.response.jinguanghua.GetStoredCardOrderResponse;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua.JGHStoredOrder;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;

@Repository
public class JGHStoredOrderRepository extends BaseIDRepository<JGHStoredOrder> {

    public Pager<GetStoredCardOrderResponse> qryStoredCardOrderListPage(GetStoredCardOrderListRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID()).and("UserID").is(req.getUserId());
        if (req.getOrderStatus() != null && req.getOrderStatus() > 0) {
            /**
             * 订单状态  【支付状态  0,待支付 ； 1,超时取消 ； 2,缴费失败 ； 3,缴费成功 ；4,制卡失败已退款(自动退款已屏蔽);5，退款成功能; 6,退款失败】
             * 0：全部
             * 1：已完成
             * 10：已完成 + 制卡中
             * 2：待支付
             * 3：已取消
             * 30：已取消 - 制卡中
             */
            switch (req.getOrderStatus()){
                case 1:
                    criteria.and("OrderStatus").is(3);
                    break;
                case 10:
                    criteria.and("OrderStatus").in(new ArrayList<>() {{
                        add(3);
                        add(4);//2023.2.7-制卡失败，作为制卡中状态，显示于已完成列表
                    }});
                    break;
                case 2:
                    criteria.and("OrderStatus").is(0);
                    break;
                case 3:
                    criteria.and("OrderStatus").in(new ArrayList<>() {{
                        add(1);
                        add(2);
                        add(4);
                        add(5);
                        add(6);
                    }});
                    break;
                case 30:
                    criteria.and("OrderStatus").in(new ArrayList<>() {{
                        add(1);
                        add(2);
                        add(5);
                        add(6);
                    }});
                    break;
            }
        }
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GetStoredCardOrderResponse.class);
    }
}
