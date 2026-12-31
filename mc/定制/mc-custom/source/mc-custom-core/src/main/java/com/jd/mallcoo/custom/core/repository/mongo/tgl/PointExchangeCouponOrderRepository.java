package com.jd.mallcoo.custom.core.repository.mongo.tgl;

import com.jd.mallcoo.custom.common.enums.dlsdgc.ExchangeStatusEnum;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.taikoo.GiftInfoModel;
import com.jd.mallcoo.custom.contract.dto.taikoo.UserOrderListRequest;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.PointExchangeCouponOrder;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;
import org.springframework.util.StringUtils;

import java.time.LocalDateTime;
import java.util.Collection;
import java.util.Optional;

/**
 * @Author penghaiqing3
 * @Date 2024/12/30 14:43
 * @Desc 太古里积分兑券订单
 */
@Repository
public class PointExchangeCouponOrderRepository extends BaseIDRepository<PointExchangeCouponOrder> {


    public PointExchangeCouponOrder getOrderByBusinessId(long mallID, String businessId) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and("businessId").is(businessId);
        return queryOne(criteria);
    }

    public Pager<PointExchangeCouponOrder> userOrderList(UserOrderListRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                .and("exchangeStatus").ne(ExchangeStatusEnum.EXCHANGING)
                .and("mobile").is(request.getMobile());
        if (!CollectionUtils.isEmpty(request.getGiftIds())) {
            criteria.and("settingId").in(request.getGiftIds());
        }

        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC,
                DBConsts.ID));
        return getPage(request.getPageIndex(), request.getPageSize(), criteria, PointExchangeCouponOrder.class, sortFunction, null);
    }
}
