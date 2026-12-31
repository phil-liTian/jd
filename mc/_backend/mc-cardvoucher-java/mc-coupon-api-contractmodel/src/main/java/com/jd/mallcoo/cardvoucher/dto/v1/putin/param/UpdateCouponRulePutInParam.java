package com.jd.mallcoo.cardvoucher.dto.v1.putin.param;

import java.util.List;

import com.jd.mallcoo.cardvoucher.dto.BaseParam;
import com.jd.mallcoo.cardvoucher.dto.v1.putin.entity.PutInInfoUpdateCouponRulePutIn;

/**
 * [更新券模板投放信息接口]参数
 */
public class UpdateCouponRulePutInParam extends BaseParam {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【必填】
     */
    private long MallID;

    /**
     * 投放渠道ID【必填】【找券系统负责人获取渠道ID】
     */
    private long PutInChannelID;

    /**
     * 是否必须全部成功（如果此字段等于true，则有一个券模板投放信息修改失败则全部投放信息的修改都将失败）【必填】
     */
    private boolean IsAllSuccess;

    /**
     * 投放信息集合
     */
    private List<PutInInfoUpdateCouponRulePutIn> PutInInfoList;

    /**
     * 变更人ID【必填】
     */
    private long ChangePeopleID;

    /**
     * 变更人【必填】
     */
    private String ChangePeople;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public long getPutInChannelID() {
        return PutInChannelID;
    }

    public void setPutInChannelID(long putInChannelID) {
        PutInChannelID = putInChannelID;
    }

    public boolean isIsAllSuccess() {
        return IsAllSuccess;
    }

    public void setIsAllSuccess(boolean isAllSuccess) {
        IsAllSuccess = isAllSuccess;
    }

    public List<PutInInfoUpdateCouponRulePutIn> getPutInInfoList() {
        return PutInInfoList;
    }

    public void setPutInInfoList(List<PutInInfoUpdateCouponRulePutIn> putInInfoList) {
        PutInInfoList = putInInfoList;
    }

    public long getChangePeopleID() {
        return ChangePeopleID;
    }

    public void setChangePeopleID(long changePeopleID) {
        ChangePeopleID = changePeopleID;
    }

    public String getChangePeople() {
        return ChangePeople;
    }

    public void setChangePeople(String changePeople) {
        ChangePeople = changePeople;
    }
}