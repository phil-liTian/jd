package com.jd.mallcoo.custom.mpcore.repository.mongo.xingheCZK;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.jinguanghua.GetStoredCardRefundOrderListRequest;
import com.jd.mallcoo.custom.mp.contract.response.xingheCZK.ShoppingCardRefundOrderResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHStoredRefundOrder;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

@Repository
public class XHStoredRefundOrderRepository extends BaseIDRepository<XHStoredRefundOrder> {



    public XHStoredRefundOrder getStoredCardRefundOrderByID(long id) {
        /**
         * 根据id查询配置信息
         */
        XHStoredRefundOrder entity = XHStoredRefundOrder.CreateEntity(XHStoredRefundOrder.class);
        entity.setId(id);
        return queryById(entity);

    }


    public Pager<ShoppingCardRefundOrderResponse> qryStoredCardRefundOrderListPage(GetStoredCardRefundOrderListRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if (StringUtils.isNotEmpty(req.getMobile())) {
            criteria.and("Mobile").is(req.getMobile());
        }
        if (StringUtils.isNotEmpty(req.getOrderNo())) {
            criteria.and("OrderNo").is(req.getOrderNo());
        }

        Criteria endTime = new Criteria();
        if (req.getTimeStart() != null) { //展示结束时间大于等于搜索开始时间
            endTime = Criteria.where("RefundTime").gte(req.getTimeStart());
        }
        Criteria startTime = new Criteria();
        if (req.getTimeEnd() != null) { //展示开始时间 小于【等于】 搜索结束时间
            startTime = Criteria.where("RefundTime").lte(req.getTimeEnd());
        }
        criteria.andOperator(endTime, startTime);
        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, ShoppingCardRefundOrderResponse.class, sortFunction, null);
    }

}
