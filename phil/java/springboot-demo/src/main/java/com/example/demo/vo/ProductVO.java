package com.example.demo.vo;

import io.swagger.v3.oas.annotations.media.Schema;

@Schema(description = "商品响应对象")
public class ProductVO {

    @Schema(description = "商品 ID", example = "1")
    private Long id;

    @Schema(description = "商品名称", example = "测试商品A")
    private String name;

    @Schema(description = "库存数量", example = "100")
    private Integer stock;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public Integer getStock() { return stock; }
    public void setStock(Integer stock) { this.stock = stock; }
}
