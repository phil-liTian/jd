package com.jd.mallcoo.cardvoucher.dto.v1.openapi.param;

import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 批量查询券状态【第三方平台专用】 入参
 */
@Data
public class GetBatchUseStateByVCodeParam implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     */
    private Long mallID;

    /**
     * 券码集合
     */
    private List<String> vCodeList;
}
