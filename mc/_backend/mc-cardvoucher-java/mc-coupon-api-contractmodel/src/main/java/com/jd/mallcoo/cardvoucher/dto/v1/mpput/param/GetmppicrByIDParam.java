package com.jd.mallcoo.cardvoucher.dto.v1.mpput.param;

import lombok.Data;

import java.io.Serializable;

/**
 * 根据ID获取后台发券任务信息 入参
 */
@Data
public class GetmppicrByIDParam implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 任务规则ID
     */
    private Long mppicrid;
}
