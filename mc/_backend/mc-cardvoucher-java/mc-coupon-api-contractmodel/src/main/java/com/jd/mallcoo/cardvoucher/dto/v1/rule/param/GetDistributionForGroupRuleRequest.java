package com.jd.mallcoo.cardvoucher.dto.v1.rule.param;

import com.jd.mallcoo.cardvoucher.dto.BaseParam;

/**
 * 获取指定集团券模板下分配到商场的券模板基础信息 接口入参
 */
public class GetDistributionForGroupRuleRequest extends BaseParam {

    private static final long serialVersionUID = 1L;

    /**
     * 集团券模板编号【必填】
     */
    private String GroupRuleNo;

    /**
     * 商场ID【选填，传了表示查该商场的，不传表示查所有商场的】
     */
    private long MallID;

    public String getGroupRuleNo() {
        return GroupRuleNo;
    }

    public void setGroupRuleNo(String groupRuleNo) {
        GroupRuleNo = groupRuleNo;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }
}