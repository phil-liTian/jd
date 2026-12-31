package com.jd.mallcoo.custom.mp.contract.request.henglong;

import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.response.henglong.SearchBonusBand;

import java.util.List;


public class SaveBonusBandConfigRequest extends IdRequest {


    /**设置积分档位区间*/
    private List<SearchBonusBand> searchBandList;

    public List<SearchBonusBand> getSearchBandList() {
        return searchBandList;
    }

    public void setSearchBandList(List<SearchBonusBand> searchBandList) {
        this.searchBandList = searchBandList;
    }
}
