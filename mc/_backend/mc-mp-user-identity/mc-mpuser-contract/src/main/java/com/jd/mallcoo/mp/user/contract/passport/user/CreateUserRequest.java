package com.jd.mallcoo.mp.user.contract.passport.user;

import javax.validation.constraints.NotNull;

public class CreateUserRequest {
    @NotNull
    private Long mallId;

    @NotNull
    private String mallName;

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
}
