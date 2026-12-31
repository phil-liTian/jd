package com.jd.mallcoo.custom.contract.dto.hj;

import com.jd.mallcoo.custom.contract.base.IdRequest;

public class RefundforServiceRequest extends IdRequest {
    private   Integer count;

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
    }

    @Override
    public String validate() {
        if(count<=0){
            return  "数量错误";
        }
        return super.validate();
    }
}
