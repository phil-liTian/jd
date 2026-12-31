package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel;

import com.jd.mallcoo.mp.mp.core.business.SysfuncBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.IBaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.WeChatAdPageItem;
import org.springframework.stereotype.Component;

import java.util.List;

/**
 * 微信广告页面项
 */
@Component
public class VWeChatAd extends VPageItemV2 {

    public VWeChatAd() {
    }

    public VWeChatAd(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo,
                      Long mallID, Long userID, String userName, Boolean isPubModel, SysfuncBusiness sysfuncBusiness) {
        super(pageItem, sysResList, repo, mallID, userID, userName, isPubModel, sysfuncBusiness);
    }

    @Override
    protected void convertPubModel() {
        WeChatAdPageItem original = (WeChatAdPageItem) pageItem;
        WeChatAdPageItem cloned = convertToObject(convertToJson(original), WeChatAdPageItem.class);
        pageItem = cloned;
    }

    @Override
    protected IPageItem setData(IPageItem orgPageItem) {
        WeChatAdPageItem originModel = (WeChatAdPageItem) orgPageItem;
        WeChatAdPageItem model = (WeChatAdPageItem) pageItem;

        // update
        originModel.setWeChatId(model.getWeChatId());
        originModel.setWechatAdType(model.getWechatAdType());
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