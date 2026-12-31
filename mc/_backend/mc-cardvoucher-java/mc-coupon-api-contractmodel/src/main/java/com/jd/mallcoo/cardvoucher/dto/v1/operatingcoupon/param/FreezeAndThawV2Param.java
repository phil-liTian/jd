package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param;

import lombok.Data;

import java.io.Serializable;

/**
 * 券 冻结/解冻 V2 接口入参
 */
@Data
public class FreezeAndThawV2Param extends FreezeAndThawParam implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 是否必须全部成功（如果此字段等于true，有一张券核销失败则全部券都将核销失败）【必填】
     */
    private Boolean isAllSuccess = false;
}
