package com.example.demo.service.impl;

import com.example.demo.entity.Product;
import com.example.demo.mapper.ProductMapper;
import com.example.demo.service.OptimisticLockService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

@Service
public class OptimisticLockServiceImpl implements OptimisticLockService {

    @Autowired
    private ProductMapper productMapper;

    @Override
    @Transactional
    public void deductStock(Long productId) {
        Product product = productMapper.findById(productId)
                .orElseThrow(() -> new RuntimeException("商品不存在: " + productId));

        if (product.getStock() <= 0) {
            throw new RuntimeException("库存不足");
        }

        int affected = productMapper.updateStockByVersion(productId, product.getVersion());
        // affected == 0 有两种情况：version 被其他事务修改（并发冲突），或读取到 stock>0 后被并发消耗到 0
        if (affected == 0) {
            throw new RuntimeException("库存竞争失败，请重试");
        }
    }
}
