package com.jd.mallcoo.tuan.mp.contract.response;

import lombok.Data;

/**
 * 库存调整
 */
@Data
public class SetStockRequest {
    private long id;
    private int stock;
    private int initVersion;
}
