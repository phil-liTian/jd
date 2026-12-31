package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param;

import java.util.List;

import com.jd.mallcoo.cardvoucher.dto.BaseParam;

/**
 * 根据第三方券码，批量获取其对应的券ID信息 入参
 */
public class GetTPVCodeInfoListParam extends BaseParam {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     */
    private long MallID;

    /**
     * 第三方券码集合
     */
    private List<String> VCodeList;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public List<String> getVCodeList() {
        return VCodeList;
    }

    public void setVCodeList(List<String> vCodeList) {
        VCodeList = vCodeList;
    }
}