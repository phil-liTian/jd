package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel;

import com.jd.mallcoo.mp.mp.core.business.SysfuncBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.IBaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ArticlePageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import org.springframework.stereotype.Component;

import java.util.List;

/**
 * 文章页面项
 */
@Component
public class VArticle extends VPageItemV2 {

    public VArticle() {
    }

    public VArticle(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo,
                   Long mallID, Long userID, String userName, Boolean isPubModel, SysfuncBusiness sysfuncBusiness) {
        super(pageItem, sysResList, repo, mallID, userID, userName, isPubModel, sysfuncBusiness);
    }

    /**
     * 防止db保存_t字段
     */
    @Override
    protected void convertPubModel() {
        ArticlePageItem original = (ArticlePageItem) pageItem;
        ArticlePageItem cloned = convertToObject(convertToJson(original), ArticlePageItem.class);
        pageItem = cloned;
    }

    @Override
    protected IPageItem setData(IPageItem orgPageItem) {
        ArticlePageItem originModel = (ArticlePageItem) orgPageItem;
        ArticlePageItem model = (ArticlePageItem) pageItem;

        // update
        originModel.setContent(model.getContent());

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