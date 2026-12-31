package com.jd.mallcoo.invitelease.service.core.client.coupon.dto;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-11-23
 */
public class GetPutListByIDsParam {

    /**
     * 集团ID【集团业务必填，否则请勿传入】
     */
    public long GroupID ;
    /**
     * 商场ID【商场业务必填，集团业务请勿传入】
     */
    public long MallID ;
    /**
     *  投放ID集合
     */
    public List<Long> PICMIDList ;
}
