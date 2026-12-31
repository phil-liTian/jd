package com.jd.mallcoo.custom.mp.contract.response.wuyue;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

import java.io.Serializable;

/**
 * @Autor： ygm
 * @date： 2022/3/7
 * @description：
 */
public class SelectedMallInfoRes implements Serializable {

    private Long mallId;

    private String mallName;

    private String mallPinyin;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public String getMallPinyin() {
        return mallPinyin;
    }

    public void setMallPinyin(String mallPinyin) {
        this.mallPinyin = mallPinyin;
    }
}
