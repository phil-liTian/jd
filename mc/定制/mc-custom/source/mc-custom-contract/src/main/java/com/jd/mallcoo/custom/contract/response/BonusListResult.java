package com.jd.mallcoo.custom.contract.response;

import org.apache.commons.lang3.ArrayUtils;

import java.util.HashMap;
import java.util.List;

public class BonusListResult {
    private List<BonusHistoryCModel> getBonusHistoryList;
    private Double totalBonus;
    private String telPhone;
    private HashMap<String,Object> Extends;

    public List<BonusHistoryCModel> getGetBonusHistoryList() {
        return getBonusHistoryList;
    }

    public void setGetBonusHistoryList(List<BonusHistoryCModel> getBonusHistoryList) {
        this.getBonusHistoryList = getBonusHistoryList;
    }

    public String getTotalBonusStr() {
        StringBuilder result = new StringBuilder();
        var interval = totalBonus.intValue();
        var dval = totalBonus - interval;
        var arr= (interval + "").toCharArray();
        ArrayUtils.reverse(arr);
        for (int i = 0; i < arr.length; i++) {
            result.append(arr[i]);
            if(i%3==0){
                result.append(",");
            }
        }
        if(dval>0){
            result.append(dval);
        }
        return result.toString();
    }

    public Double getTotalBonus() {
        return totalBonus;
    }

    public void setTotalBonus(Double totalBonus) {
        this.totalBonus = totalBonus;
    }



    public String getTelPhone() {
        return telPhone;
    }

    public void setTelPhone(String telPhone) {
        this.telPhone = telPhone;
    }

    public HashMap<String, Object> getExtends() {
        return Extends;
    }

    public void setExtends(HashMap<String, Object> anExtends) {
        Extends = anExtends;
    }
}
