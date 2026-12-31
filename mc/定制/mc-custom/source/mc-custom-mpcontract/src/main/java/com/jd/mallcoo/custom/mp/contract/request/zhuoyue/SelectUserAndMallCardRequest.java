package com.jd.mallcoo.custom.mp.contract.request.zhuoyue;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2023-03-30
 */
public class SelectUserAndMallCardRequest extends BaseMallIDRequest {
    /**
     * 查询类型
     * 1：手机号
     * 2：会员卡号
     */
     @JsonProperty("Type")
     private int type;
    /**
     * 关键字
     */
     @JsonProperty("KeyWord")
     private String keyWord;
    /**
     * 商场名称
     */
    @JsonProperty("MallName")
     private String MallName;
    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public String getKeyWord() {
        return keyWord;
    }

    public void setKeyWord(String keyWord) {
        this.keyWord = keyWord;
    }

    public String getMallName() {
        return MallName;
    }

    public void setMallName(String mallName) {
        MallName = mallName;
    }
}
