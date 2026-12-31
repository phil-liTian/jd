package com.jd.mallcoo.custom.mp.contract.request.zhonghuan;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;


public class ZhongHuanShopRecommendedDishesPageRequest extends BasePageRequest {

    private String keyword;
    public String getKeyword() { return keyword; }
    public void setKeyword(String keyword) { this.keyword = keyword; }
}
