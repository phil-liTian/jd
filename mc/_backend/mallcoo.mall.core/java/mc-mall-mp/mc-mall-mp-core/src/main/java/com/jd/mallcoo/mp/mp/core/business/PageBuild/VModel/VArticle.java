package com.jd.mallcoo.mp.mp.core.business.PageBuild.VModel;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.ArticlePageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.mp.core.business.PageBuild.VPageItem;
import lombok.extern.slf4j.Slf4j;

import java.util.List;

/**
 * 文章组件视图模型
 * TODO: 需要实现完整的业务逻辑
 */
@Slf4j
public class VArticle extends VPageItem {

    public VArticle(IPageItem pageItem, List<SysfunctionRes> sysResList, Object repo, 
            long mallID, long userID, String userName, boolean isPubModel) {
        super(pageItem, sysResList, repo, mallID, userID, userName, isPubModel);
    }

    @Override
    protected void convertPubModel() {
        // TODO: 实现转换发布模型逻辑
        // pageItem = JsonUtil.parseObject(JsonUtil.toJsonString(pageItem), ArticlePageItem.class);
    }

    @Override
    protected IPageItem setData(IPageItem orgPageItem) {
        ArticlePageItem orginModel = (ArticlePageItem) orgPageItem;
        ArticlePageItem model = (ArticlePageItem) pageItem;

        // update
        orginModel.setContent(model.getContent());

        return orginModel;
    }
}
