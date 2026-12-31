package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2;

import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel.*;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.IndexPageRepo;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.BasePageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.PageItem;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPage;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 发布构建服务 - 对应 .NET PageBuilder 中从草稿生成发布页的方法
 *
 * <p>职责：
 * <ul>
 *   <li>将 {@link VPageDraft} 转换为 {@link VPage}（PreparePage）</li>
 *   <li>复用线上已有组件 ID，避免每次发布都重新创建子表记录（ReUsePageItemID）</li>
 * </ul>
 *
 * <p>对应 .NET PageBuilder 中的：
 * PreparePage(VPageDraft) / ReUsePageItemID(VPageDraft, ...)
 */
@Slf4j
@Service
public class PagePublishBuilderService {

    private final IndexPageRepo indexPageRepo;
    private final ObjectMapper objectMapper;

    @Autowired
    public PagePublishBuilderService(IndexPageRepo indexPageRepo, ObjectMapper objectMapper) {
        this.indexPageRepo = indexPageRepo;
        this.objectMapper = objectMapper;
    }

    // =========================================================================
    // 公开方法
    // =========================================================================

    /**
     * 草稿 → 发布页：复用已有线上组件 ID，构建 VPage
     * 对应 .NET: private async Task<VPage> PreparePage(VPageDraft vPageDraft)
     *
     * <p>流程：
     * <ol>
     *   <li>深拷贝草稿主表，重置 ID=0</li>
     *   <li>查询线上同 mallID/platForm/pageType 的已发布页</li>
     *   <li>按 PageAsse 顺序匹配，复用已有 PageAsseID（防止组件每次发布都变 Insert）</li>
     *   <li>用 exItemList 重建 pageItemList，同步 item.ID = item.PageAsseID</li>
     *   <li>构建并返回 VPage</li>
     * </ol>
     *
     * @param vPageDraft 草稿数据（mallId/userId/userName 从其中读取）
     * @param appId      小程序 AppId
     */
    public VPage preparePage(VPageDraft vPageDraft, String appId) {
        IndexPage page = reUsePageItemID(vPageDraft, appId);
        return new VPage(page, vPageDraft.getExItemList(),
                vPageDraft.getMallId(), vPageDraft.getUserId(), vPageDraft.getUserName());
    }

    // =========================================================================
    // 私有方法
    // =========================================================================

    /**
     * 复用原有线上组件 ID
     * 对应 .NET: private async Task<IndexPage> ReUsePageItemID(VPageDraft vPageDraft, List<IPageItem> delPageItemList, string appId)
     *
     * <p>Custom 组件保留原 PageAsseID（Custom 不走子表，ID 稳定不变）；
     * 其余组件在线上已有同 PageAsse 记录时复用其 PageAsseID。
     */
    private IndexPage reUsePageItemID(VPageDraft vPageDraft, String appId) {
        List<IPageItem> exItemList = vPageDraft.getExItemList();

        // 深拷贝草稿主表，发布页 ID 重置为 0（让 repo.update 决定 insert 还是 update）
        IndexPage newPubPage = deepCopy(vPageDraft.getPage());
        newPubPage.setId(0L);
        if (newPubPage.getPageItemList() != null) {
            newPubPage.getPageItemList().forEach(t -> t.setPageAsseID(0L));
        }
        // 重置所有组件 PageAsseID（Custom 保留）
        if (exItemList != null) {
            exItemList.forEach(t -> {
                if (t.getPageAsse() != PageAsse.Custom.getCode()) {
                    t.setPageAsseID(0L);
                }
            });
        }

        // 查询线上已发布页
        IndexPage pubModel = indexPageRepo.getByMallIdAndPlatFormAndPageTypeAndAppId(
                newPubPage.getMallID(), newPubPage.getPlatForm(), newPubPage.getPageType(), appId);

        if (pubModel != null) {
            // 复用已发布页的主表 ID
            newPubPage.setId(pubModel.getId());

            if (pubModel.getPageItemList() != null && exItemList != null) {
                // 用可变副本逐一匹配，已匹配的从 pubList 中移除（防止同 PageAsse 多组件时重复复用）
                List<PageItem> pubList = new ArrayList<>(pubModel.getPageItemList());
                for (IPageItem newOne : exItemList) {
                    if (pubList.isEmpty()) {
                        break;
                    }
                    if (newOne.getPageAsse() == PageAsse.Custom.getCode()) {
                        continue;
                    }
                    PageItem pubOne = pubList.stream()
                            .filter(t -> t.getPageAsse() != null && t.getPageAsse().equals(newOne.getPageAsse()))
                            .findFirst()
                            .orElse(null);
                    if (pubOne == null) {
                        continue;
                    }
                    if (pubOne.getPageAsseID() != null && pubOne.getPageAsseID() > 0) {
                        newOne.setPageAsseID(pubOne.getPageAsseID());
                    }
                    pubList.remove(pubOne);
                }
            }
        }

        // 重建 pageItemList（发布主表只记录 PageAsse + PageAsseID）
        if (exItemList != null) {
            newPubPage.setPageItemList(
                    exItemList.stream()
                            .map(t -> {
                                PageItem item = new PageItem();
                                item.setPageAsse(t.getPageAsse());
                                item.setPageAsseID(t.getPageAsseID());
                                return item;
                            })
                            .collect(Collectors.toList()));
            // 同步 item.ID = item.PageAsseID（供子表 update 使用）
            exItemList.forEach(t -> {
                if (t instanceof BasePageItem) {
                    BasePageItem item = (BasePageItem) t;
                    item.setId(item.getPageAsseID());
                }
            });
        }

        return newPubPage;
    }

    /**
     * 深拷贝 IndexPage（通过 Jackson 序列化/反序列化实现）
     */
    private IndexPage deepCopy(IndexPage page) {
        try {
            return objectMapper.readValue(objectMapper.writeValueAsString(page), IndexPage.class);
        } catch (Exception ex) {
            log.error("deepCopy IndexPage error", ex);
            throw new RuntimeException("深拷贝 IndexPage 失败", ex);
        }
    }
}
