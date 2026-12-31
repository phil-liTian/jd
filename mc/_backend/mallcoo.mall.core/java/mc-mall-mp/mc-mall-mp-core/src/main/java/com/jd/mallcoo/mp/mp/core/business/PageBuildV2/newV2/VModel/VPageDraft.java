package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPage;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 草稿页面视图模型 - 纯数据类，对应 .NET VPageDraft
 * <p>
 * 与 VPage 唯一区别：pubModel = false，表示所有操作指向草稿表
 * 所有业务逻辑均在 PageDraftService 中实现
 * </p>
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class VPageDraft extends VPage {

    public VPageDraft() {
        super();
        this.setPubModel(false);
    }

    public VPageDraft(IndexPage page, List<IPageItem> exItemList, Long mallId, Long userId, String userName) {
        super(page, exItemList, mallId, userId, userName);
        this.setPubModel(false);
    }

    public VPageDraft(IndexPage page, List<IPageItem> exItemList, Long mallId, Long userId, String userName, LocalDateTime updateTime) {
        super(page, exItemList, mallId, userId, userName, updateTime);
        this.setPubModel(false);
    }
}
