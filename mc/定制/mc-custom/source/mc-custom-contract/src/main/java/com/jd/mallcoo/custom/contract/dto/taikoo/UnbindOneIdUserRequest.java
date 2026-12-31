package com.jd.mallcoo.custom.contract.dto.taikoo;

public class UnbindOneIdUserRequest {

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 商场ID
     */
    private Long mallId;

    /**
     * open用户id
     */
    private String openUserId;

    /**
     * 商场编码
     */
    private String mallCode;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getOpenUserId() {
        return openUserId;
    }

    public void setOpenUserId(String openUserId) {
        this.openUserId = openUserId;
    }

    public String getMallCode() {
        return mallCode;
    }

    public void setMallCode(String mallCode) {
        this.mallCode = mallCode;
    }
}
