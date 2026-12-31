package com.jd.mallcoo.custom.contract.dto.bjgm;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

public class NEW_GetTicketListRequest extends BaseUserIdRequest {
    private String typeId;
    private String bonusTypeId;
    private String newSort;
    private String bonusSort;
    private String canExchange;
    private String rankingSort;
    private String catalogTypeId;
    private String pageIndex;
    private String pageSize;

    public String getPageIndex() {
        return pageIndex;
    }

    public void setPageIndex(String pageIndex) {
        this.pageIndex = pageIndex;
    }

    public String getPageSize() {
        return pageSize;
    }

    public void setPageSize(String pageSize) {
        this.pageSize = pageSize;
    }

    public String getTypeId() {
        return typeId;
    }

    public void setTypeId(String typeId) {
        this.typeId = typeId;
    }

    public String getBonusTypeId() {
        return bonusTypeId;
    }

    public void setBonusTypeId(String bonusTypeId) {
        this.bonusTypeId = bonusTypeId;
    }

    public String getNewSort() {
        return newSort;
    }

    public void setNewSort(String newSort) {
        this.newSort = newSort;
    }

    public String getBonusSort() {
        return bonusSort;
    }

    public void setBonusSort(String bonusSort) {
        this.bonusSort = bonusSort;
    }

    public String getCanExchange() {
        return canExchange;
    }

    public void setCanExchange(String canExchange) {
        this.canExchange = canExchange;
    }

    public String getRankingSort() {
        return rankingSort;
    }

    public void setRankingSort(String rankingSort) {
        this.rankingSort = rankingSort;
    }

    public String getCatalogTypeId() {
        return catalogTypeId;
    }

    public void setCatalogTypeId(String catalogTypeId) {
        this.catalogTypeId = catalogTypeId;
    }
}
