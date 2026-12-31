package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;
import com.jd.mallcoo.mp.common.utils.JsonUtil;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.ArticlePageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;

/**
 * 文章组件 handler - 对应 .NET VPageItem(Article)
 */
public class VArticle extends VPageItem {

    public VArticle(IPageItem pageItem) {
        super(pageItem);
    }

    @Override
    public void convertPubModel() {
        try {
            String json = JsonUtil.obj2String(pageItem);
            pageItem = JsonUtil.string2Obj(json, ArticlePageItem.class);
        } catch (Exception ignored) {
        }
    }

    @Override
    public IPageItem setData(IPageItem orgPageItem) {
        ArticlePageItem origin = (ArticlePageItem) orgPageItem;
        ArticlePageItem model = (ArticlePageItem) pageItem;
        origin.setContent(model.getContent());
        return origin;
    }
}
