package com.jd.mallcoo.custom.contract.dto.xgll;

/**
 * @author : penghaiqing3
 * @date : 2023/6/15 14:43
 * @desc : 文件描述
 */
public class XGLLUserRegisterResponse {
    private String memberNo;
    private String memberTier;
    private String firstName;
    private String lastName;

    public String getMemberNo() {
        return memberNo;
    }

    public void setMemberNo(String memberNo) {
        this.memberNo = memberNo;
    }

    public String getMemberTier() {
        return memberTier;
    }

    public void setMemberTier(String memberTier) {
        this.memberTier = memberTier;
    }

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String firstName) {
        this.firstName = firstName;
    }

    public String getLastName() {
        return lastName;
    }

    public void setLastName(String lastName) {
        this.lastName = lastName;
    }
}
