package com.jd.mallcoo.custom.core.client.custom.dto;

public class AddMemberTagRequest {

    public AddMemberTagRequest(Long mallID,String tagName,String cardNo) {
        Mallid = mallID;
        TagName = tagName;
        CardNo = cardNo;
    }

    /**
     * 商场ID
     */
    private Long Mallid ;

    /**
     * 标签名
     */
    private String TagName ;

    /**
     * 卡号
     */
    private String CardNo ;

    public Long getMallid() {
        return Mallid;
    }

    public void setMallid(Long mallid) {
        Mallid = mallid;
    }

    public String getTagName() {
        return TagName;
    }

    public void setTagName(String tagName) {
        TagName = tagName;
    }

    public String getCardNo() {
        return CardNo;
    }

    public void setCardNo(String cardNo) {
        CardNo = cardNo;
    }
}
