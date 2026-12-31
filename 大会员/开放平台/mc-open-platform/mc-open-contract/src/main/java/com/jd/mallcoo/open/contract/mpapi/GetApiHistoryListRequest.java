package com.jd.mallcoo.open.contract.mpapi;

import javax.validation.constraints.NotNull;

public class GetApiHistoryListRequest {

    @NotNull
    private String url;

    @NotNull
    private Long id;

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
