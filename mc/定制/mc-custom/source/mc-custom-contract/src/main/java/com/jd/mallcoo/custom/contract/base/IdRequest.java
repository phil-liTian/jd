package com.jd.mallcoo.custom.contract.base;

public class IdRequest extends BaseUserIdRequest {
    private long id;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    @Override
    public String validate() {
        if (id < 0) {
            return "Id错误";
        }
        return null;
    }
}
