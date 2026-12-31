package com.jd.mallcoo.cardvoucher.client.user.dto.request;

public class GetUserBatchModel {
    /**
     * 参数类型
     * 1：用户ID
     * 2：手机号
     * 3：会员卡号
     * 4：会员ID
     * 5：ApliUID
     * 6：WXOpenID
     * 7：MiniOpenID
     */
    private int ParaType;

    /**
     * 参数值
     */
    private String ParaValue;

    /**
     * 参数唯一识别码
     */
    private String RefID;

    /**
     * 商场ID
     */
    private long MallID;

    public GetUserBatchModel() {
    }

    public GetUserBatchModel(long mallID,int paraType, String paraValue, String refID) {
        ParaType = paraType;
        ParaValue = paraValue;
        RefID = refID;
        MallID = mallID;
    }

    public int getParaType() {
        return ParaType;
    }

    public void setParaType(int ParaType) {
        this.ParaType = ParaType;
    }

    public String getParaValue() {
        return ParaValue;
    }

    public void setParaValue(String ParaValue) {
        this.ParaValue = ParaValue;
    }

    public String getRefID() {
        return RefID;
    }

    public void setRefID(String RefID) {
        this.RefID = RefID;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }
}
