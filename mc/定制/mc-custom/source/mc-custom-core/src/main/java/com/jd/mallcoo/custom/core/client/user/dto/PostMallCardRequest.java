package com.jd.mallcoo.custom.core.client.user.dto;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @Autor： ygm
 * @date： 2022/5/7
 * @description：
 */
public class PostMallCardRequest extends BaseMallIDRequest {
    private MallCardPostCModel MallCardPostCModel;
    private String UserInfo;

    public com.jd.mallcoo.custom.core.client.user.dto.MallCardPostCModel getMallCardPostCModel() {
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
