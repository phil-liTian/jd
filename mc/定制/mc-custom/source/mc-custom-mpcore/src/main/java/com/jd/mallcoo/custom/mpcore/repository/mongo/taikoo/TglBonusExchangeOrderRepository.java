package com.jd.mallcoo.custom.mpcore.repository.mongo.taikoo;

import com.jd.mallcoo.custom.common.enums.CommonEnum;
import com.jd.mallcoo.custom.common.enums.tgl.TglBonusExchangeStatusEnum;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.taikoo.BonusExchangeOrderDto;
import com.jd.mallcoo.custom.mp.contract.request.taikoo.BonusExchangeOrderListRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.TglBonusExchangeOrder;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

/**
 * @Author penghaiqing3
 * @Date 2025-4-28 13:59:53
 * @Desc 太古里积分通兑订单
 */
@Repository
public class TglBonusExchangeOrderRepository extends BaseIDRepository<TglBonusExchangeOrder> {

    public Pager<BonusExchangeOrderDto> bonusExchangeOrderList(BonusExchangeOrderListRequest request) {
        Criteria criteria = getCriteria(request);
        return getPage(request.getPageIndex(), request.getPageSize(),criteria,BonusExchangeOrderDto.class,DBConsts.UPDATE_TIME,null);
    }
    
    /**
     * 根据请求参数构建查询条件
     * @param request 查询请求
     * @return 查询条件
     */
    private Criteria getCriteria(BonusExchangeOrderListRequest request) {
        Criteria criteria = new Criteria();
        
        // 发起项目ID
        if (request.getProjectId() != null) {
            criteria.and("projectId").is(request.getProjectId());
        }
        
        // 手机号
        if (StringUtils.isNotBlank(request.getMobile())) {
            criteria.and("mobile").is(request.getMobile());
        }
        
        // 兑换时间范围
        if (request.getExchangeStartTime() != null && request.getExchangeEndTime() != null) {
            criteria.and("exchangeTime").gte(request.getExchangeStartTime()).lte(request.getExchangeEndTime());
        }
        
        // 订单编号
        if (StringUtils.isNotBlank(request.getOrderNo())) {
            criteria.and("orderNo").is(request.getOrderNo());
        }
        
        // 集团或项目用户ID
        if (request.getUserId() != null) {
            // 查询条件：groupUserId=userId 或 projectUserId=userId
            criteria.orOperator(
                Criteria.where("groupUserId").is(request.getUserId()),
                Criteria.where("projectUserId").is(request.getUserId())
            );
        }
        
        // 兑换状态
        if (request.getExchangeStatus() != null) {
            criteria.and("orderStatus").is(CommonEnum.getEnum(request.getExchangeStatus(), TglBonusExchangeStatusEnum.class));
        }
        
        return criteria;
    }
}
