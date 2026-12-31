package com.example.demo.service;

import com.example.demo.entity.Product;

public interface CacheConsistencyDemoService {

    Product getProduct(Long id);

    Product updateBad(Long id, Integer stock, boolean failDb);

    Product updateGood(Long id, Integer stock, boolean failDb);

    void evict(Long id);
}
