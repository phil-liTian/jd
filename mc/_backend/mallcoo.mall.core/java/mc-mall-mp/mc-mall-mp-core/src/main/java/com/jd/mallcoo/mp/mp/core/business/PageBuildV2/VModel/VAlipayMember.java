package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel;

import com.jd.mallcoo.mp.mp.core.business.SysfuncBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.IBaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.AlipayMemberPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import org.springframework.stereotype.Component;

import java.util.List;

/**
 * 支付宝会员页面项
 */
@Component
public class VAlipayMember extends VPageItemV2 {

    public VAlipayMember() {
    }

    public VAlipayMember(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo,
                        Long mallID, Long userID, String userName, Boolean isPubModel, SysfuncBusiness sysfuncBusiness) {
        super(pageItem, sysResList, repo, mallID, userID, userName, isPubModel, sysfuncBusiness);
    }

    /**
     * 防止db保存_t字段
     */
    @Override
    protected void convertPubModel() {
        AlipayMemberPageItem original = (AlipayMemberPageItem) pageItem;
        // 使用Jackson进行深拷贝
        AlipayMemberPageItem cloned = convertToObject(convertToJson(original), AlipayMemberPageItem.class);
        pageItem = cloned;
    }

    @Override
    protected IPageItem setData(IPageItem orgPageItem) {
        AlipayMemberPageItem originModel = (AlipayMemberPageItem) orgPageItem;
        AlipayMemberPageItem model = (AlipayMemberPageItem) pageItem;

        // update
        originModel.setSupportApplyList(model.getSupportApplyList());
        originModel.setUserCardAvatar(model.getUserCardAvatar());
        originModel.setUserCardName(model.getUserCardName());
        originModel.setDisplayEffect(model.getDisplayEffect());
        originModel.setUserCardColor(model.getUserCardColor());
        originModel.setUserCardBgImg(model.getUserCardBgImg());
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