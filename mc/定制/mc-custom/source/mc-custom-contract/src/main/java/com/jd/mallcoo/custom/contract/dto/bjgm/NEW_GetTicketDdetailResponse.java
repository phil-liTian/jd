package com.jd.mallcoo.custom.contract.dto.bjgm;

import java.util.List;

public class NEW_GetTicketDdetailResponse {
    public String AtivityId;
    public String TicketId;
    public Double Bonus;
    public Double OldBonus;
    public String IsExchange;
    public String IsCollection;
    public List<String> BannerUrl;
    public String ListDesci;
    public String DetailDesc;
    public String QOH;
    public String Amount;
    public String CurrentAmount;
    public List<Season> Season;

    public static class Season {
        public String EB_SEASONID;
        public String EB_DESC;
    }
}
