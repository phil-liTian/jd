package com.jd.mallcoo.open.api.web.model.park.model;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 会员信息
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class MemberInfo {

    /**
     * 会员卡号
     */
    private String cardNo;

    /**
     * 会员姓名
     */
    private String memberName;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 会员等级
     */
    private String memberLevel;
}
