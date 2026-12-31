package com.jd.mallcoo.custom.contract.dto.hj;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.contract.base.IdRequest;

public class ApplyHJEmployeeRequest extends IdRequest {
//    private String mobile;
    private String userName;
    private String email;
    private String office;
    private String company;

    /**
     * 男
     * 女
     */
    private String gender;

    public String getGender() {
        return gender;
    }

    public void setGender(String gender) {
        this.gender = gender;
    }
//    public String getMobile() {
//        return mobile;
//    }
//
//    public void setMobile(String mobile) {
//        this.mobile = mobile;
//    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public String getOffice() {
        return office;
    }

    public void setOffice(String office) {
        this.office = office;
    }

    public String getCompany() {
        return company;
    }

    public void setCompany(String company) {
        this.company = company;
    }

    @Override
    public String validate() {
//        if(StrUtil.isEmpty(mobile)){
//            return "手机号不能为空";
//        }
        if(StrUtil.isEmpty(userName)){
            return "姓名不能为空";
        }
        //if(StrUtil.isEmpty(email)){
        //    return "邮箱不能为空";
        //}
        if(StrUtil.isEmpty(office)){
            return "办公楼不能为空";
        }
        if(StrUtil.isEmpty(company)){
            return "公司不能为空";
        }
        if(StrUtil.isEmpty(gender)){
            return "性别不能为空";
        }
        return super.validate();
    }
}
