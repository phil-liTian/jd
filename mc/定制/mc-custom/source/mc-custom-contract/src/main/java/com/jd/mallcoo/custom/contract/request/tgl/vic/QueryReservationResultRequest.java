package com.jd.mallcoo.custom.contract.request.tgl.vic;


import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @Author penghaiqing3
 * @Date 2025/10/15 13:39
 * @Desc TODO
 */
public class QueryReservationResultRequest extends BaseMallIDRequest {
    /**
     * 会员码/预约单号/核销码
     */
    private String memberCode;

    public String getMemberCode() {
        return memberCode;
    }

    public void setMemberCode(String memberCode) {
        this.memberCode = memberCode;
    }
}
