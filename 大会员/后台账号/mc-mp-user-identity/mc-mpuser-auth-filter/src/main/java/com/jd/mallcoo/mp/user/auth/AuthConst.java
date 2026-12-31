package com.jd.mallcoo.mp.user.auth;

/**
 * @author zzc
 */
public class AuthConst {
    public static final String SESSION_COOKIE_NAME = "mp_session";
    public static final int PASSWORD_LENGTH = 16;
    public static final String SESSION_SIGN_KEY = "&(H&%^$Fyghg55DVG";
    /**
     * 用户token错误或已过期
     */
    public static final int USER_NOT_EXIST = 1001;
    public static final int USER_TOKEN_ERROR = 1002;
    public static final int PASSWORD_ERROR = 1003;
    public static final int MALL_EXPIRE = 1004;
    public static final int SHOP_EXPIRE = 1005;

    public static final int NOT_GROUP_PERMISSION = 1006;

    public static final int NOT_PROJECT_PERMISSION = 1007;

    public static final int NOT_SHOP_PERMISSION = 1008;

    public static final int NO_PERMISSION = 1009;
}
