package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param;

import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 通过商场ID+券模板ID查询券模板接口 入参
 */
@Data
public class CVRByMallIDAndIDsParam implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 需要查询的券模板入参集合
     */
    private List<CVRSearch> cvrSearchList;
}
