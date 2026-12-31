package com.jd.mallcoo.custom.core.client.coupon.dto;

import java.util.ArrayList;
import java.util.List;

public class GetRuleListByIDReponse {
    public Long RuleID;
    public String RuleNo;
    public Integer PlatformID;
    public String Name;
    public Integer Type;
    public String Subtitle;
    public Double SingleCosts;
    /**
     * 减免金额【代金券专用】
     */
    public Double ReduceMoney;
    public Long StoreCount;
    public Long StoreOverCount;
    public String ValidityDateDesc;
    public Integer IndateType;
    public String FixedDateBegin;
    public String FixedDateEnd;
//    public List PartTimeList;
    public Long MallID;
    public Double InsteadMoney;
    public Long InsteadTime;
    public Double Subsidy;
    public Boolean IsCompensation;
    public Boolean IsCompenScale;
//    public List DPTList;
    public Boolean IsAllApplyBusiness;
//    public ArrayList ApplyChannelList;
    public Integer PlatformType;
    public Long GroupID;
    public Long GroupRuleID;
    public Long ShopID;
    public Long ShopRuleID;
}
