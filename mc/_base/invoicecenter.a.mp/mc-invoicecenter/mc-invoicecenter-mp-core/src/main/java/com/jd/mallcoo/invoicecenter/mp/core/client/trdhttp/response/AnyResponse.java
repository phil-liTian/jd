package com.jd.mallcoo.invoicecenter.mp.core.client.trdhttp.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invoicecenter.common.utils.JsonUtil;

/**
 * @author : penghaiqing3
 * @date : 2023/8/17 17:32
 * @desc : 文件描述
 */
public class AnyResponse {

    /**
     * code
     */
    @JsonProperty("Code")
    private  int code;
    /**
     * 返回值
     */
    @JsonProperty("Data")
    private String data;
    /**
     *
     */
    @JsonProperty("Message")
    private  String message;

    /**
     * 获取格式化后的返回值
     * @param clazz
     * @param <T>
     */
    public <T> T getFormatData(Class<T> clazz)
    {
        return JsonUtil.string2Obj(this.data,clazz);
    }

    /**
     * 获取格式化后的返回值
     * @param collectionClazz
     * @param elementClazzes
     * @param <T>
     * @return
     */
    public <T> T getFormatData(Class<?> collectionClazz, Class<?>... elementClazzes){
        return JsonUtil.string2Obj(this.data,collectionClazz,elementClazzes);
    }

    public int getCode() {
        return code;
    }

    public void setCode(int code) {
        this.code = code;
    }

    public String getData() {
        return data;
    }

    public void setData(String data) {
        this.data = data;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }
}
