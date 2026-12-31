package com.jd.paas.custom.pojo.mongo.base;

import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/2/26 20:14
 * @Desc 会员身份信息
 */
@Data
public class MemberEntity {
    /**
     * 用户id
     */
    private Long userId;

    /**
     * 会员卡号
     */
    private String cardNo;

    /**
     * 会员名称
     */
    private String memberName;

    /**
     * 会员手机号
     */
    private String mobile;
}
