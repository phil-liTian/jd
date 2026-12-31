package com.jd.mallcoo.custom.core.client.coupon.dto;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2024/6/12 15:09
 * @desc : 文件描述
 */
public class CheckCancelVerifiParam {

    /**
     * 商场ID【必填】
      */
    public long mallID	;

    /**
     * 用户ID
     */
    public long uid	;

    /**
     * 券发放业务ID
     */
    public List<String> bussinessIDs;
}
