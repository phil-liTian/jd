package com.jd.mallcoo.service.contract.dto.v1.openapi.param;

import com.jd.mallcoo.service.contract.dto.v1.openapi.entity.GetCoupon_UserInfo;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;
import java.util.ArrayList;

/**
 * [多券领取接口]参数
 */
@ApiModel("[多券领取接口]参数")
public class GetMultiCouponParam {

    /**
     * 用户信息集合
     */
    @ApiModelProperty(value = "用户信息集合", required = false)
    private List<GetCoupon_UserInfo> UserList;

    /**
     * 领取平台
     */
    @ApiModelProperty(value = "领取平台（CouponChangePlatformV2枚举）", required = false)
    private int ChangePlatform;

    /**
     * 商场ID
     */
    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    /**
     * 默认构造函数
     */
    public GetMultiCouponParam() {
        this.UserList = new ArrayList<>();
    }

    public List<GetCoupon_UserInfo> getUserList() {
        return UserList;
    }

    public void setUserList(List<GetCoupon_UserInfo> userList) {
        UserList = userList;
    }

    public int getChangePlatform() {
        return ChangePlatform;
    }

    public void setChangePlatform(int changePlatform) {
        ChangePlatform = changePlatform;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }
}