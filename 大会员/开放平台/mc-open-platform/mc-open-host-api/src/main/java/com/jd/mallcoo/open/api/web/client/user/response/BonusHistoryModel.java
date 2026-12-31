package com.jd.mallcoo.open.api.web.client.user.response;

import lombok.Data;

import java.util.List;

@Data
public class BonusHistoryModel {
    private Double bonus;
    private List<BonusHistoryItem> bonusHistoryList;
}