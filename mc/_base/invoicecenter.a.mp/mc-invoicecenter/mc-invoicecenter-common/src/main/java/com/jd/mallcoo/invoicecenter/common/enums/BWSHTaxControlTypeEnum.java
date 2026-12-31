package com.jd.mallcoo.invoicecenter.common.enums;

/**
 * @author : penghaiqing3
 * @date : 2023/8/23 17:06
 * @desc : 文件描述
 */
public enum BWSHTaxControlTypeEnum implements CommonEnum{

    /**
     * 税控服务器托管
     */
    SkfwqTg(1, "税控服务器托管"),

    /**
     * 税控盘托管
     */
    SkpTg(2, "税控盘托管"),

    /**
     * 税控盘企业本地部署
     */
    SkpBdBs(3, "税控盘企业本地部署");

    private final int code;
    private final String desc;

    BWSHTaxControlTypeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public int getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }
}
