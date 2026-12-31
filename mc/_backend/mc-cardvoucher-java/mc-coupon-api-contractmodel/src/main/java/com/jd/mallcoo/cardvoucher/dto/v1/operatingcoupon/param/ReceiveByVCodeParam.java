package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param;

import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 根据券码领取指定券
 */
@Data
public class ReceiveByVCodeParam implements Serializable {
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
