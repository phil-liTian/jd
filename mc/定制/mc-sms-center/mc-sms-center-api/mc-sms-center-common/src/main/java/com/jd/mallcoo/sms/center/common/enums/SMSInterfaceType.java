package com.jd.mallcoo.sms.center.common.enums;

/**
 * @author lxq
 * @date 2023-04-25
 */
public enum SMSInterfaceType implements CommonEnum
{
    /**
     * WebService
     */
    WEBSERVICE(0,"WebService"),
    /**
     * HttpGet
     */
    HTTP_GET(1,"HttpGet"),
    /**
     * HttpPost
     */
    HTTP_POST(2,"HttpPost"),
    /**
     * HttpPut
     */
    HTTP_PUT(3,"HttpPut");
    private final int code;
    private final String desc;

    SMSInterfaceType(int code, String desc) {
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
