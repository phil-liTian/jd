package com.jd.mallcoo.mp.common.cache;

import lombok.Data;

@Data
public class UserCenterConfig {

    private Long mallId;

    private Boolean isThirdCRM;

    private Integer crmType;

    private Boolean isChangeMallCard;

    private Boolean isOpenCard;

    private Boolean isBingMallCard;

    private Boolean isWXOpenCard;

    private Boolean isWXCreatUser;

    private Boolean isRegisterOpenCard;

    private Integer bindSearchType;

    public static String getKey(Long mallID) {
        return "UserCenter:UserCenterConfig:" + mallID;
    }
}
