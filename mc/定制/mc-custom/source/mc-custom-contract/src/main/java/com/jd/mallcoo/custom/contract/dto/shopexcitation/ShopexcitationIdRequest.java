package com.jd.mallcoo.custom.contract.dto.shopexcitation;

public class ShopexcitationIdRequest extends  ShopExcitationBase {
    private  Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    @Override
    public String validate() {
        if(id<=0){
            return  "id错误";
        }
        return super.validate();
    }
}
