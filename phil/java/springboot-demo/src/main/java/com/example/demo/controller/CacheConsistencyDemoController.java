package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.mapstruct.ProductMapper;
import com.example.demo.service.CacheConsistencyDemoService;
import com.example.demo.vo.ProductVO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.Parameter;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

@Tag(name = "Redis 缓存一致性演示", description = "对比先写缓存 vs 先写 DB 的一致性差异")
@RestController
@RequestMapping("/api/cache-consistency")
public class CacheConsistencyDemoController {

    @Autowired
    private CacheConsistencyDemoService cacheConsistencyDemoService;

    @Autowired
    private ProductMapper productMapper;

    @Operation(summary = "读取商品（Cache-Aside）")
    @GetMapping("/product")
    public Result<ProductVO> getProduct(
            @Parameter(description = "商品 ID", example = "1") @RequestParam Long id) {
        return Result.success(productMapper.toVO(cacheConsistencyDemoService.getProduct(id)));
    }

    @Operation(summary = "【Bad】先写缓存再写 DB：failDb=true 时缓存被污染")
    @PutMapping("/bad")
    public Result<ProductVO> updateBad(
            @Parameter(description = "商品 ID", example = "1") @RequestParam Long id,
            @Parameter(description = "新库存", example = "999") @RequestParam Integer stock,
            @Parameter(description = "是否模拟 DB 失败", example = "false") @RequestParam(defaultValue = "false") boolean failDb) {
        return Result.success(productMapper.toVO(cacheConsistencyDemoService.updateBad(id, stock, failDb)));
    }

    @Operation(summary = "【Good】先写 DB 再删缓存：failDb=true 时缓存不受影响")
    @PutMapping("/good")
    public Result<ProductVO> updateGood(
            @Parameter(description = "商品 ID", example = "1") @RequestParam Long id,
            @Parameter(description = "新库存", example = "999") @RequestParam Integer stock,
            @Parameter(description = "是否模拟 DB 失败", example = "false") @RequestParam(defaultValue = "false") boolean failDb) {
        return Result.success(productMapper.toVO(cacheConsistencyDemoService.updateGood(id, stock, failDb)));
    }

    @Operation(summary = "手动清除缓存，重置演示状态")
    @DeleteMapping("/cache")
    public Result<String> evict(
            @Parameter(description = "商品 ID", example = "1") @RequestParam Long id) {
        cacheConsistencyDemoService.evict(id);
        return Result.success("缓存已清除: demo:cs:" + id);
    }
}
