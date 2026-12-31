package com.jd.mallcoo.tuan.mp.core.repository.mysql;

import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.tuan.mp.core.repository.mysql.mapper.OrderGoodsInfoMapper;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderGoodsInfo;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class OrderGoodsInfoRepository extends ServiceImpl<OrderGoodsInfoMapper, OrderGoodsInfo> {
    public List<OrderGoodsInfo> getList(List<String> orderItemIds) {
        return lambdaQuery()
                .in(OrderGoodsInfo::getOrderItemId, orderItemIds)
                .orderByDesc(OrderGoodsInfo::getId)
                .list();
    }

    public List<OrderGoodsInfo> getListByOrderItemId(String orderItemId) {
        return lambdaQuery()
                .eq(OrderGoodsInfo::getOrderItemId, orderItemId)
                .orderByDesc(OrderGoodsInfo::getId)
                .list();
    }

    public List<OrderGoodsInfo> getAllByPageBatch(long id, int limit) {
        return lambdaQuery().gt(OrderGoodsInfo::getId, id)
                .orderByAsc(OrderGoodsInfo::getId)
                .page(new Page<>(1, limit)).getRecords();
    }

    public void modifyInfoMall(List<OrderGoodsInfo> upList, long mallId) {
        upList.forEach(l -> l.setMallId(mallId));
        this.updateBatchById(upList);
    }
}
