package com.jd.mallcoo.tuan.service.core.repository.mysql;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.tuan.service.core.repository.mysql.mapper.RefundOrderMapper;
import com.jd.mallcoo.tuan.common.enums.OrderRefundStatus;
import com.jd.mallcoo.tuan.pojo.mysql.entity.RefundOrder;
import org.springframework.stereotype.Repository;

@Repository
public class RefundOrderRepository extends ServiceImpl<RefundOrderMapper, RefundOrder> {

    /**
     * 获取待审核数量
     *
     * @param mallId 商城ID
     * @return 待审核数量
     */
    public long getAudingCount(Long mallId) {
        return lambdaQuery().eq(RefundOrder::getMallId, mallId)
                .eq(RefundOrder::getRefundStatus, OrderRefundStatus.Auditing.getCode()).count();
    }

    public RefundOrder getRefundOrder(String id) {
        return baseMapper.selectById(id);
    }
}
