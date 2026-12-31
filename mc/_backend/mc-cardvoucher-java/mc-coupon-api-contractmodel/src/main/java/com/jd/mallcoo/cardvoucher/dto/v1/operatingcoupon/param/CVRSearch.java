package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param;

import lombok.Data;

import java.io.Serializable;

/**
 * 券模板搜索条件
 */
@Data
public class CVRSearch implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     */
    private Long mallID;

    /**
     * 券模板ID
     */
    private Long cvrid;
}
