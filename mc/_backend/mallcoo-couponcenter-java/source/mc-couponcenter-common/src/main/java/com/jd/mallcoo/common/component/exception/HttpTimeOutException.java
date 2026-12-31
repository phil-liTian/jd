package com.jd.mallcoo.common.component.exception;

/**
 * http调用超时
 *
 * @author gelian
 * @date 2022/7/15
 */
public class HttpTimeOutException extends Exception {
    public HttpTimeOutException(){
        super("http 调用超时");
    }

    public HttpTimeOutException(String message){
        super(message);
    }
}
