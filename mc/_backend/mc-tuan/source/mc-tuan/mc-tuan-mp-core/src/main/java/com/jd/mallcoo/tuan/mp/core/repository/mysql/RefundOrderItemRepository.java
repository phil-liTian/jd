package com.jd.mallcoo.tuan.mp.core.repository.mysql;

import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.tuan.mp.core.repository.mysql.mapper.RefundOrderItemMapper;
import com.jd.mallcoo.tuan.pojo.mysql.entity.RefundOrderItem;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class RefundOrderItemRepository extends ServiceImpl<RefundOrderItemMapper, RefundOrderItem> {

    public List<RefundOrderItem> getList(String orderId) {
        return lambdaQuery().eq(RefundOrderItem::getRefundOrderId, orderId)
                .orderByDesc(RefundOrderItem::getId).list();
    }

    public List<RefundOrderItem> getAllByPageBatch(long id, int limit) {
        return lambdaQuery().gt(RefundOrderItem::getId, id)
                .orderByAsc(RefundOrderItem::getId)
                .page(new Page<>(1, limit)).getRecords();
    }

    public void modifyInfoMall(List<RefundOrderItem> upList, long mallId) {
        upList.forEach(l -> l.setMallId(mallId));
        this.updateBatchById(upList);
    }
}
