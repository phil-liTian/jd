package com.jd.mallcoo.custom.core.client.thirdapi.response;

import cn.hutool.core.lang.copier.Copier;
import com.alibaba.fastjson.JSONObject;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.core.type.TypeReference;
import com.jd.mallcoo.custom.common.utils.JsonUtil;

import java.util.List;

public class ApiResult {

    @JsonProperty("m")
    public Integer code;

    //
    // 摘要:
    //     返回数据
    @JsonProperty("d")
    public String data;

    @JsonProperty("_e")
    public String Message;
    public Object Extension;

    public Object getExtension() {
        return Extension;
    }

    public void setExtension(Object extension) {
        Extension = extension;
    }

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public String getData() {
        return data;
    }

    public void setData(String data) {
        this.data = data;
    }

    public String getMessage() {
        return Message;
    }

    public void setMessage(String message) {
        Message = message;
    }

    /**
     * 获取格式化后的返回值
     * @param clazz
     * @param <T>
     */
    public <T> T getFormatData(Class<T> clazz)
    {
        return com.jd.mallcoo.custom.common.utils.JsonUtil.string2Obj(this.data,clazz);
    }

    public <T> List<T> getFormatDataList(Class<T> clazz)
    {
        return JSONObject.parseArray(this.data, clazz);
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
}
