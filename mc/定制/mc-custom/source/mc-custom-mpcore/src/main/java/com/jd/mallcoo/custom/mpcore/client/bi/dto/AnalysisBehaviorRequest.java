package com.jd.mallcoo.custom.mpcore.client.bi.dto;

import java.util.ArrayList;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/11/4 14:02
 * @Desc 事件分析
 */
public class AnalysisBehaviorRequest {
    /**
     * 商场ID
     */
    private long MallID;
    /**
     * 卡片API输出ID
     */
    private String ApiID;

    /**
     * 条件
     */
    private InjectionModel injection;

    public void InjectionByCardNo(String cardNo)
    {
        injection = new InjectionModel();
        InjectionModel.CustomFilter customFilter = new InjectionModel.CustomFilter();
        customFilter.setOperator("and");
        List<InjectionModel.FilterCondition> conditions = new ArrayList<>();
        InjectionModel.FilterCondition filterCondition = new InjectionModel.FilterCondition();
        filterCondition.setCode("_membercard_id");
        filterCondition.setOperator("=");
        filterCondition.setDataType("String");
        filterCondition.setCategory("user");
        filterCondition.setValues(new ArrayList<>(){{add(cardNo);}});
        conditions.add(filterCondition);
        customFilter.setConditions(conditions);
        injection.setFilter(customFilter);
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public String getApiID() {
        return ApiID;
    }

    public void setApiID(String apiID) {
        ApiID = apiID;
    }

    public InjectionModel getInjection() {
        return injection;
    }

    public void setInjection(InjectionModel injection) {
        this.injection = injection;
    }
}
