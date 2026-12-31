package com.jd.mallcoo.invoicecenter.api.core.client.user.dto;


import com.jd.mallcoo.invoicecenter.api.core.client.base.BaseMallIDRequest;

/**
 * @Autor： ygm
 * @date： 2022/5/7
 * @description：
 */
public class PostMallCardRequest extends BaseMallIDRequest {
    private MallCardPostCModel MallCardPostCModel;
    private String UserInfo;

    public MallCardPostCModel getMallCardPostCModel() {
        return MallCardPostCModel;
    }

    public void setMallCardPostCModel(MallCardPostCModel mallCardPostCModel) {
        MallCardPostCModel = mallCardPostCModel;
    }

    public String getUserInfo() {
        return UserInfo;
    }

    public void setUserInfo(String userInfo) {
        UserInfo = userInfo;
    }
}
