package com.example.demo.service;

import com.example.demo.entity.Product;

import java.util.List;
import java.util.Map;

public interface CacheProblemDemoService {

    // 缓存穿透
    Product penetrationBad(Long id);
    Product penetrationGood(Long id);

    // 缓存击穿
    Product breakdownBad(Long id);
    Product breakdownMutex(Long id);
    Product breakdownLogicalExpire(Long id);

    // 缓存雪崩
    Product avalancheBad(Long id);
    Product avalancheGood(Long id);

    // 预热 + 状态查看
    int preload();
    List<Map<String, Object>> stats();
}
