package com.jd.mallcoo.custom.core.client.tuan;

import com.jd.mallcoo.custom.common.exception.BizException;

import java.util.List;

public class TuanBaseResponse<T> {
    private T data;
    private Integer code;
    private List<Object> extension;
    private String message;
    public boolean success(){
        return code==1;
    }

    public  T getValidateData(){
        if(success()){
            return  data;
        }
        throw new BizException(code,message);
    }


    public T getData() {
        return data;
    }

    public void setData(T data) {
        this.data = data;
    }

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public List<Object> getExtension() {
        return extension;
    }

    public void setExtension(List<Object> extension) {
        this.extension = extension;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }
}
