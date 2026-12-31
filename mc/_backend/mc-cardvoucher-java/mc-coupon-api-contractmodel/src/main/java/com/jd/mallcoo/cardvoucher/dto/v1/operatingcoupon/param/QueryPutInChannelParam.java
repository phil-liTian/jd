package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param;

import lombok.Data;

import java.io.Serializable;

/**
 * 查询投放渠道数据
 */
@Data
public class QueryPutInChannelParam implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 渠道值
     */
    private Integer channelEnumValue;
}
