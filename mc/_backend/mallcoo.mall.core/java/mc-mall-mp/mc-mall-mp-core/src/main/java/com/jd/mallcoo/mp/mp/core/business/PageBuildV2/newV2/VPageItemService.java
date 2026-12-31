package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2;

import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel.*;
import com.jd.mallcoo.mp.mp.core.business.SysfuncBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.IBaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.BaseCommonEntity;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.BasePageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IDraft;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 页面组件写操作 Service - 对应 .NET VPageItem.Update() 的完整编排流程
 *
 * <p>调用方创建好 {@link VPageItem} 子类实例后，传入本 Service 执行：
 * <ol>
 *   <li>从 DB 读取原始记录（PageAsseID &gt; 0 时）</li>
 *   <li>处理功能资源（updateSysRes / copySysRes / copyNewRes）</li>
 *   <li>调用 {@link VPageItem#setData(IPageItem)} merge 新值</li>
 *   <li>同步公共样式字段（setCommonData）</li>
 *   <li>发布时调用 {@link VPageItem#convertPubModel()} 清理草稿字段</li>
 *   <li>调用 repo.updateOne 写入 DB</li>
 * </ol>
 *
 * <p>资源处理三种模式：
 * <ul>
 *   <li>普通保存草稿（!isPubModel &amp;&amp; !isCopyDraft）→ updateSysRes</li>
 *   <li>发布（isPubModel）→ copySysRes</li>
 *   <li>复制草稿（isCopyDraft）→ copyNewRes</li>
 * </ul>
 */
@Slf4j
@Service
public class VPageItemService {

    private final SysfuncBusiness sysfuncBusiness;

    @Autowired
    public VPageItemService(SysfuncBusiness sysfuncBusiness) {
        this.sysfuncBusiness = sysfuncBusiness;
    }

    // =========================================================================
    // 公开方法
    // =========================================================================

    /**
     * 保存单个组件到 DB
     *
     * @param handler     组件 handler（由 {@link VPageItemFactory#create} 创建）
     * @param repo        目标 repo（草稿表或发布表）
     * @param mallID      商场 ID
     * @param userID      操作人 ID
     * @param userName    操作人名称
     * @param isPubModel  true = 发布模式
     * @param isCopyDraft true = 复制草稿模式
     */
    public void update(VPageItem handler, IBaseETRepo repo,
                       Long mallID, Long userID, String userName,
                       boolean isPubModel, boolean isCopyDraft) {
        IPageItem pageItem = handler.pageItem;
        Object bson = prepareData(handler, repo, mallID, userID, userName, isPubModel, isCopyDraft);

        if (isPubModel && pageItem instanceof IDraft) {
            handler.convertPubModel();
        }

        if (!(handler.pageItem instanceof BaseCommonEntity)) {
            return;
        }
        BaseCommonEntity model = (BaseCommonEntity) handler.pageItem;
        try {
            repo.updateOne(model, bson, userID, userName);
        } catch (Exception ex) {
            log.error("VPageItemService.update error, pageAsse={}", handler.pageItem.getPageAsse(), ex);
        }
    }

    /**
     * 仅做资源处理，不写 DB（底部菜单、UserInfo 等特殊组件使用）
     *
     * @param handler     组件 handler
     * @param orgPageItem 从 DB 读取的原始组件数据（可为 null）
     * @param mallID      商场 ID
     * @param userID      操作人 ID
     * @param userName    操作人名称
     * @param isPubModel  true = 发布模式
     * @param isCopyDraft true = 复制草稿模式
     */
    public void updateSysResOnly(VPageItem handler, IPageItem orgPageItem,
                                 Long mallID, Long userID, String userName,
                                 boolean isPubModel, boolean isCopyDraft) {
        setSysRes(handler, orgPageItem, mallID, userID, userName, isPubModel, isCopyDraft);
    }

    // =========================================================================
    // 私有：读取原始数据 + 资源处理 + merge
    // =========================================================================

    private Object prepareData(VPageItem handler, IBaseETRepo repo,
                               Long mallID, Long userID, String userName,
                               boolean isPubModel, boolean isCopyDraft) {
        IPageItem pageItem = handler.pageItem;
        Object bson = null;

        if (pageItem.getPageAsseID() != null && pageItem.getPageAsseID() > 0) {
            Object originModel = repo.getOne(pageItem.getPageAsseID());
            IPageItem orgPageItem = originModel instanceof IPageItem ? (IPageItem) originModel : null;

            if (orgPageItem != null && orgPageItem instanceof com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.IndexMenu) {
                handleMenuSpecial(pageItem, orgPageItem);
            }

            if (orgPageItem == null) {
                return null;
            }
            bson = originModel;

            setSysRes(handler, orgPageItem, mallID, userID, userName, isPubModel, isCopyDraft);

            IPageItem merged = handler.setData(orgPageItem);
            merged = setCommonData(pageItem, merged);
            handler.pageItem = merged;

        } else {
            setSysRes(handler, null, mallID, userID, userName, isPubModel, isCopyDraft);
        }
        return bson;
    }

    private void setSysRes(VPageItem handler, IPageItem orgPageItem,
                           Long mallID, Long userID, String userName,
                           boolean isPubModel, boolean isCopyDraft) {
        if (isPubModel) {
            copySysRes(handler, orgPageItem, userID, userName);
        } else if (isCopyDraft) {
            copyNewRes(handler, userID, userName);
        } else {
            updateSysRes(handler, mallID, userID, userName);
        }
    }

    /**
     * 普通保存草稿 - 更新现有资源记录
     * 对齐 C# VPageItem.UpdateSysRes：DealRes(mallID, itemList, SysResList, userID, userName)
     */
    private void updateSysRes(VPageItem handler, Long mallID, Long userID, String userName) {
        List<ISysfunctionRes> itemList = handler.getResList();
        if (itemList == null || itemList.isEmpty()) return;
        sysfuncBusiness.dealRes(mallID, itemList, handler.sysResList, userID, userName);
    }

    /**
     * 发布 - 将草稿资源复制到发布表
     */
    private void copySysRes(VPageItem handler, IPageItem orgPageItem, Long userID, String userName) {
        List<ISysfunctionRes> itemList = handler.getResList();
        List<Long> orgResIDList = handler.getOrgResIDList(orgPageItem);
        sysfuncBusiness.copyRes(itemList, orgResIDList, userID, userName);
    }

    /**
     * 复制草稿 - 复制资源并生成新 ID，新旧草稿不共用同一资源 ID
     */
    private void copyNewRes(VPageItem handler, Long userID, String userName) {
        List<ISysfunctionRes> itemList = handler.getResList();
        List<Long> srcResIDList = handler.getOrgResIDList(handler.pageItem);
        sysfuncBusiness.copyNewRes(itemList, srcResIDList, userID, userName);
    }

    /**
     * 同步公共样式字段（PageAsseID、背景、字色、边距）
     */
    private IPageItem setCommonData(IPageItem newPageItem, IPageItem orgPageItem) {
        if (!(newPageItem instanceof BasePageItem) || !(orgPageItem instanceof BasePageItem)) {
            return orgPageItem;
        }
        BasePageItem baseNew = (BasePageItem) newPageItem;
        BasePageItem baseOrg = (BasePageItem) orgPageItem;

        baseOrg.setPageAsseID(baseNew.getPageAsseID());
        baseOrg.setBgPhoto(baseNew.getBgPhoto());
        baseOrg.setBgColor(baseNew.getBgColor());
        baseOrg.setFontColor(baseNew.getFontColor());
        baseOrg.setMarginTop(baseNew.getMarginTop());
        baseOrg.setMarginLeft(baseNew.getMarginLeft());
        baseOrg.setMarginRight(baseNew.getMarginRight());
        return orgPageItem;
    }

    /**
     * Menu 组件特殊字段处理（RevealEffect / RevealRows / BgChoise）
     */
    private void handleMenuSpecial(IPageItem newPageItem, IPageItem orgPageItem) {
        if (!(newPageItem instanceof com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.IndexMenu)
                || !(orgPageItem instanceof com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.IndexMenu)) {
            return;
        }
        com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.IndexMenu current =
                (com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.IndexMenu) newPageItem;
        com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.IndexMenu org =
                (com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.IndexMenu) orgPageItem;

        org.setRevealEffect(current.getRevealEffect());
        org.setRevealRows(current.getRevealRows());
        org.setBgChoise(current.getBgChoise());
        org.setBgColor(current.getBgColor());

        int style = current.getIndexMenuStyle() != null ? current.getIndexMenuStyle() : 0;
        if (style == com.jd.mallcoo.mp.common.enums.pagebuild.IndexMenuStyle.OneLevel_NRows.getCode()
                || style == com.jd.mallcoo.mp.common.enums.pagebuild.IndexMenuStyle.TwoLevel_LeftRight.getCode()
                || style == com.jd.mallcoo.mp.common.enums.pagebuild.IndexMenuStyle.TwoLevel_UpDown.getCode()) {
            org.setRevealEffect(1);
            org.setRevealRows(0);
        }
    }
}
