package com.jd.mallcoo.invoicecenter.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/24 15:51
 * @desc : 文件描述
 */
public class KeyValueModel<TKey, TValue> {

    /**
     *  获取键/值对中的键
     */
    @JsonProperty("K")
    public TKey Key;

    /**
     * 获取键/值对中的值
      */
    @JsonProperty("V")
    public TValue Value;

    public KeyValueModel()
    {
    }

    public KeyValueModel(TKey key, TValue value)
    {
        Key = key;
        Value = value;
    }
}
