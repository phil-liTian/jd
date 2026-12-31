package com.jd.mallcoo.custom.mp.contract.dto.tianhuan;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import java.util.List;

public class SaveCradBackGroundRequest extends BaseMallIDRequest {
    private List<CradBackGround> cradBackGrounds;

    public List<CradBackGround> getCradBackGrounds() {
        return cradBackGrounds;
    }

    public void setCradBackGrounds(List<CradBackGround> cradBackGrounds) {
        this.cradBackGrounds = cradBackGrounds;
    }

    public static class CradBackGround {
        private long id;
        private Long cardTypeID;
        private String cradBackGround;

        public long getId() {
            return id;
        }

        public void setId(long id) {
            this.id = id;
        }

        public Long getCardTypeID() {
            return cardTypeID;
        }

        public void setCardTypeID(Long cardTypeID) {
            this.cardTypeID = cardTypeID;
        }

        public String getCradBackGround() {
            return cradBackGround;
        }

        public void setCradBackGround(String cradBackGround) {
            this.cradBackGround = cradBackGround;
        }
    }
}
