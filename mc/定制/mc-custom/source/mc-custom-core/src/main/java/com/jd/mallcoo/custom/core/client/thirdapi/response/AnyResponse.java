package com.jd.mallcoo.custom.core.client.thirdapi.response;


import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.JSONObject;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.core.type.TypeReference;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.JsonUtil;

import java.lang.reflect.Type;
import java.util.List;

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

    public <T> List<T> getFormatDataList(Class<T> clazz)
    {
        return JsonUtil.json2ObjectList(this.data,clazz);
    }

    public String getValidateData(){
        success();
        return data;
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


    public Boolean success(){
        if(code==1){
            return  true;
        }
        throw new BizException(0,message);
    }
}

