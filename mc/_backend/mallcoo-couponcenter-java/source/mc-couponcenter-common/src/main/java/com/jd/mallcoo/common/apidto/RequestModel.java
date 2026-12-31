package com.jd.mallcoo.common.apidto;

/**
 * @author yuanchengman
 * @date 2022-05-31
 */
public class RequestModel {
    public Header header;

    public RequestModel() {
        this.header = new Header();
    }

    public Header getHeader() {
        return header;
    }

    public void setHeader(Header header) {
        this.header = header;
    }
}
