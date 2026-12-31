package com.jd.mallcoo.mp.user.contract.auth;

import javax.validation.constraints.NotBlank;
import java.util.List;

public class GetUserListByCompanyRequest {

    private String company;

    private List<Integer> identityType;

    public String getCompany() {
        return company;
    }

    public void setCompany(String company) {
        this.company = company;
    }

    public List<Integer> getIdentityType() {
        return identityType;
    }

    public void setIdentityType(List<Integer> identityType) {
        this.identityType = identityType;
    }
}
