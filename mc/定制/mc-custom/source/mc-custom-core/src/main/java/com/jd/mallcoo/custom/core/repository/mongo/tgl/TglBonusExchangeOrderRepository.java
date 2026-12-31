package com.jd.mallcoo.custom.core.repository.mongo.tgl;

import com.jd.mallcoo.custom.common.enums.tgl.TglBonusExchangeStatusEnum;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.TglBonusExchangeOrder;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

/**
 * @Author penghaiqing3
 * @Date 2024/12/30 14:43
 * @Desc 太古里积分通兑订单
 */
@Repository
public class TglBonusExchangeOrderRepository extends BaseIDRepository<TglBonusExchangeOrder> {

    public TglBonusExchangeOrder getOrderByBusinessId(long relatedMallId,
                                                      String businessId,TglBonusExchangeStatusEnum exchangeStatus) {
        Criteria criteria = Criteria.where("projectId").is(relatedMallId)
                .and("businessId").is(businessId)
                .and("orderStatus").is(exchangeStatus);
        return queryOne(criteria);
    }

    /**
     * 校验是否存在有效的兑换单
     * @param mallId
     * @param businessId
     * @return
     */
    public boolean businessIdExist(long mallId, String businessId) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("businessId").is(businessId)
                .and("orderStatus").is(TglBonusExchangeStatusEnum.SUCCESS);
        return queryOne(criteria)!=null;
    }
}
