package com.jd.mallcoo.cardvoucher.dto.v1.lifecycle.param;

import lombok.Data;

import java.io.Serializable;

/**
 * 根据券ID或VCode获取其对应的所有生命周期的列表 入参
 */
@Data
public class GetListByIDOrVCodeParam implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【必填】
     */
    private Long mallID;

    /**
     * 券ID【与VCode二选一】（建议用此列）
     */
    private Long cviiD;

    /**
     * 券VCode【与CVIID二选一】
     */
    private String vCode;
}
