package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel;

import com.jd.mallcoo.mp.mp.core.business.SysfuncBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.IBaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.MedalPageItem;
import org.springframework.stereotype.Component;

import java.util.List;

/**
 * 勋章页面项
 */
@Component
public class VMedal extends VPageItemV2 {

    public VMedal() {
    }

    public VMedal(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo,
                  Long mallID, Long userID, String userName, Boolean isPubModel, SysfuncBusiness sysfuncBusiness) {
        super(pageItem, sysResList, repo, mallID, userID, userName, isPubModel, sysfuncBusiness);
    }

    @Override
    protected void convertPubModel() {
        MedalPageItem original = (MedalPageItem) pageItem;
        MedalPageItem cloned = convertToObject(convertToJson(original), MedalPageItem.class);
        pageItem = cloned;
    }

    @Override
    protected IPageItem setData(IPageItem orgPageItem) {
        MedalPageItem originModel = (MedalPageItem) orgPageItem;
        MedalPageItem model = (MedalPageItem) pageItem;

        // update
        return originModel;
    }

    private String convertToJson(Object obj) {
        try {
            return new com.fasterxml.jackson.databind.ObjectMapper().writeValueAsString(obj);
        } catch (Exception e) {
            return "{}";
        }
    }

    private <T> T convertToObject(String json, Class<T> clazz) {
        try {
            return new com.fasterxml.jackson.databind.ObjectMapper().readValue(json, clazz);
        } catch (Exception e) {
            return null;
        }
    }
}