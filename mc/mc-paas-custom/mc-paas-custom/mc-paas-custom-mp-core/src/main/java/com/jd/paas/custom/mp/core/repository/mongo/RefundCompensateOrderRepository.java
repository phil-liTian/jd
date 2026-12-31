package com.jd.paas.custom.mp.core.repository.mongo;

import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.mp.contract.request.CancelCompensateOrderRequest;
import com.jd.paas.custom.mp.contract.request.CompensateOrderListRequest;
import com.jd.paas.custom.mp.contract.response.dto.RefundCompensateOrderDto;
import com.jd.paas.custom.pojo.mongo.pos.RefundCompensateOrder;
import org.apache.commons.collections4.CollectionUtils;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/2/8 17:52
 * @Desc 补偿单
 */
@Repository
public class RefundCompensateOrderRepository extends GrandJoyBaseRepository<RefundCompensateOrder, Long> {
    /**
     * 分页查询退货补偿订单列表
     * @param request
     * @return
     */
    public Pager<RefundCompensateOrderDto> compensateOrderList(CompensateOrderListRequest request) {
        Criteria criteria = Criteria.where(DBConst.IS_DEL).is(false)
                .and("mallId").is(request.getMallId());
        if (StringUtils.isNotBlank(request.getCardNo())) {
            criteria.and("cardNo").is(request.getCardNo());
        }
        if (StringUtils.isNotBlank(request.getMobile())) {
            criteria.and("mobile").is(request.getMobile());
        }
        if (StringUtils.isNotBlank(request.getSerialNo())) {
            criteria.and("tradeSerialNo").is(request.getSerialNo());
        }
        if(request.getStatus()!=null)
        {
            criteria.and("compensateStatus").is(request.getStatus());
        }
        if(CollectionUtils.isNotEmpty(request.getConsumeTimes())&&request.getConsumeTimes().size() == 2){
            criteria.and("consumeTime").gte(request.getConsumeTimes().get(0))
                    .lt(request.getConsumeTimes().get(1));
        }
        else if(request.getConsumeStartTime()!=null&&request.getConsumeEndTime()!=null)
        {
            criteria.and("consumeTime").gte(request.getConsumeStartTime())
                    .lt(request.getConsumeEndTime());
        }
        if(CollectionUtils.isNotEmpty(request.getCreateTimes())&&request.getCreateTimes().size() == 2){
            criteria.and("createTime").gte(request.getCreateTimes().get(0))
                    .lt(request.getCreateTimes().get(1));
        }
        else if(request.getCreateEndTime()!=null&&request.getCreateStartTime()!=null)
        {
            criteria.and("createTime").gte(request.getCreateStartTime())
                    .lt(request.getCreateEndTime());
        }
        return getPageList(criteria, request, DBConst.CREATE_TIME, Sort.Direction.DESC, RefundCompensateOrderDto.class,null);
    }

    public RefundCompensateOrder findByCompensateOrderId(CancelCompensateOrderRequest request) {
        Criteria criteria = Criteria.where(DBConst.IS_DEL).is(false)
                .and("mallId").is(request.getMallId())
                .and(DBConst.ID).is(request.getId());
        return get(new Query(criteria));
    }

    public List<RefundCompensateOrder> getExistCompensateOrderBySerialNos(Long mallId, List<String> tradeIds) {
        Criteria criteria = Criteria.where(DBConst.IS_DEL).is(false)
                .and("mallId").is(mallId)
                .and("compensateStatus").ne(3)
                .and("tradeId").in(tradeIds);
        return getList(new Query(criteria));
    }

    public RefundCompensateOrder getByIdAndMallId(Long id, Long mallId) {
        Criteria criteria = Criteria.where(DBConst.IS_DEL).is(false)
                .and("mallId").is(mallId)
                .and(DBConst.ID).is(id);
        return get(new Query(criteria));
    }

    public boolean existWaitConfirmOrder(long userId) {
        Criteria criteria = Criteria.where(DBConst.IS_DEL).is(false)
                .and("userId").is(userId)
                .and("compensateStatus").is(1);
        return exist(new Query(criteria));
    }
}
