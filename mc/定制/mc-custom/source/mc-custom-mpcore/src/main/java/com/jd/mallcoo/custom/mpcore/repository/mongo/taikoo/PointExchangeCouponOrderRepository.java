package com.jd.mallcoo.custom.mpcore.repository.mongo.taikoo;

import com.jd.mallcoo.custom.common.enums.dlsdgc.ExchangeStatusEnum;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.taikoo.ExchangeCouponOrderDto;
import com.jd.mallcoo.custom.mp.contract.request.taikoo.ExchangeOrderListRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.PointExchangeCouponCategory;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.PointExchangeCouponOrder;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2024/12/30 14:43
 * @Desc 太古里积分兑券订单
 */
@Repository
public class PointExchangeCouponOrderRepository extends BaseIDRepository<PointExchangeCouponOrder> {

    /**
     * 分页查询订单列表
     * @param request
     * @return
     */
    public Pager<ExchangeCouponOrderDto> exchangeOrderList(ExchangeOrderListRequest request) {
        Criteria criteria = getCriteria(request);
        return getPage(request.getPageIndex(), request.getPageSize(),criteria,ExchangeCouponOrderDto.class,DBConsts.UPDATE_TIME,null);
    }

    public List<PointExchangeCouponOrder> exchangeOrderAllList(ExchangeOrderListRequest request) {
        Query query = new Query(getCriteria(request));
        query.with(Sort.by(Sort.Direction.DESC,DBConsts.UPDATE_TIME));
        return query(query);
    }

    private static Criteria getCriteria(ExchangeOrderListRequest request) {
        Criteria criteria = Criteria.where(DBConsts.IS_DEL).is(false)
                .and(DBConsts.MAll_ID).is(request.getMallID())
                .and("exchangeStatus").ne(ExchangeStatusEnum.EXCHANGING);
        if(StringUtils.isNotBlank(request.getSettingNo())){
            criteria.and("settingNo").is(request.getSettingNo());
        }
        if(StringUtils.isNotBlank(request.getSettingName())){
            criteria.and("settingName").is(request.getSettingName());
        }
        if(!CollectionUtils.isEmpty(request.getCategorys())){
            criteria.and("categoryId").is(request.getCategorys().get(0));
            if(request.getCategorys().size()>1){
                criteria.and("subCategoryId").is(request.getCategorys().get(1));
            }
        }
        if(request.getExchangeStartTime()!=null&& request.getExchangeEndTime()!=null){
            criteria.and("exchangeTime").gt(request.getExchangeStartTime())
                    .lt(request.getExchangeEndTime());
        }
        if(StringUtils.isNotBlank(request.getOrderNo())){
            criteria.and("orderNo").is(request.getOrderNo());
        }
        if(StringUtils.isNotBlank(request.getMobile())){
            criteria.and("mobile").is(request.getMobile());
        }
        if(StringUtils.isNotBlank(request.getMallCode())){
            criteria.and("relatedId").is(request.getMallCode());
        }
        if(request.getExchangeStatus()!=null){
            criteria.and("exchangeStatus").is(request.getExchangeStatus());
        }
        return criteria;
    }
}
