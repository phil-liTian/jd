package com.jd.mallcoo.custom.contract.dto.yidigang;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

public class UpdateCardandUserRequest extends BaseMallIDRequest {
    private String carinfoId;
    private String cardId;
    private String userinfoId;
    private String cardNo;

    public String getCarinfoId() {
        return carinfoId;
    }

    public void setCarinfoId(String carinfoId) {
        this.carinfoId = carinfoId;
    }

    public String getCardId() {
        return cardId;
    }

    public void setCardId(String cardId) {
        this.cardId = cardId;
    }

    public String getUserinfoId() {
        return userinfoId;
    }

    public void setUserinfoId(String userinfoId) {
        this.userinfoId = userinfoId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }
}
