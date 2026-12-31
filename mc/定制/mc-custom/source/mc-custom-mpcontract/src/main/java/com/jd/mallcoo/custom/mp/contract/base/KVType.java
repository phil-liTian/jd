package com.jd.mallcoo.custom.mp.contract.base;

import cn.hutool.core.util.StrUtil;

public class KVType<T> implements ICustomValidate {

    public KVType(){}

    public KVType(T val,String key){
        this.key = key;
        this.val = val;
    }

    private String key;
    private T val;

    public String getKey() {
        return key;
    }

    public void setKey(String key) {
        this.key = key;
    }

    public T getVal() {
        return val;
    }

    public void setVal(T val) {
        this.val = val;
    }

    @Override
    public String validate() {
        if(StrUtil.isBlankIfStr(key)){
            return "Key错误";
        }
        if(StrUtil.isBlankIfStr(val)){
            return "Val错误";
        }
        return null;
    }
}
