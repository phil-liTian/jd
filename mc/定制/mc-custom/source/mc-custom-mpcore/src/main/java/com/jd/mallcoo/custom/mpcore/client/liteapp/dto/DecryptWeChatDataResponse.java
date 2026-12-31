package com.jd.mallcoo.custom.mpcore.client.liteapp.dto;

import com.jd.mallcoo.framework.utils.JsonUtil;

public class DecryptWeChatDataResponse {
    
    public String DecryptData;

    public String getDecryptData() {
        return DecryptData;
    }

    public void setDecryptData(String decryptData) {
        DecryptData = decryptData;
    }

    public <T> T convert(Class<T> classs) {
        return JsonUtil.parseObject(getDecryptData(), classs);
    }
}
