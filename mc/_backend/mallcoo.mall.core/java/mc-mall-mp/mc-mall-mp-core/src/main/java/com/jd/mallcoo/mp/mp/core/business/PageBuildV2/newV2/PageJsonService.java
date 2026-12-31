package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2;

import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel.*;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.PageJsonSettings;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.PageJsonDraftRepo;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.PageJsonDraft;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPage;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;

/**
 * PageJson 草稿写操作 Service
 *
 * <p>负责将页面 JSON 数据序列化后保存到 {@code PageJsonDraft} 集合。
 * 对应 .NET PublishBuilder.SaveDraftPlusPageJsonV2 中写 PageJson 的部分。
 *
 * <p>主流程：
 * <ol>
 *   <li>将 {@link VPageDraft}（或 {@link VPage}）序列化为 JSON 字符串</li>
 *   <li>先软删除同 mallID + pageID + appId 的旧记录（Status=99）</li>
 *   <li>插入新记录</li>
 * </ol>
 */
@Slf4j
@Service
public class PageJsonService {

    private final PageJsonDraftRepo pageJsonDraftRepo;
    private final ObjectMapper objectMapper;

    @Autowired
    public PageJsonService(PageJsonDraftRepo pageJsonDraftRepo, ObjectMapper objectMapper) {
        this.pageJsonDraftRepo = pageJsonDraftRepo;
        this.objectMapper = objectMapper;
    }

    // =========================================================================
    // 公开方法
    // =========================================================================

    /**
     * 保存草稿 PageJson（V2 流程）
     *
     * <p>对应 .NET: PublishBuilder.SaveDraftPlusPageJsonV2
     *
     * @param vPageDraft 草稿数据
     * @param settings   JSON 生成配置（图片域名等），当前传入但暂不参与序列化
     * @param userID     操作人 ID
     * @param userName   操作人名称
     * @param appId      小程序 AppId（可为 null）
     */
    public void saveDraftPlusPageJsonV2(VPageDraft vPageDraft, PageJsonSettings settings,
                                        Long userID, String userName, String appId) {
        if (vPageDraft == null || vPageDraft.getPage() == null) {
            return;
        }
        IndexPage page = vPageDraft.getPage();
        savePageJsonDraft(page.getMallID(), page.getId(), page.getPlatForm(), page.getPageType(),
                appId, vPageDraft, userID, userName);
    }

    // =========================================================================
    // 私有：构建并写入 PageJsonDraft
    // =========================================================================

    private void savePageJsonDraft(long mallId, long pageId, Integer platForm, Integer pageType,
                                   String appId, Object pageData, Long userID, String userName) {
        try {
            // 先软删除旧记录
            pageJsonDraftRepo.modifyPageJsonStatus(mallId, pageId, userName, userID);

            // 序列化页面数据
            String json = objectMapper.writeValueAsString(pageData);

            // 构建新记录
            PageJsonDraft draft = new PageJsonDraft();
            draft.setMallId(mallId);
            draft.setPageId(pageId);
            draft.setPlatForm(platForm);
            draft.setPageType(pageType);
            draft.setAppId(appId);
            draft.setJson(json);
            draft.setCreatorID(userID);
            draft.setCreator(userName);
            draft.setCreateTime(LocalDateTime.now());
            draft.setUpdatorID(userID);
            draft.setUpdator(userName);
            draft.setUpdateTime(LocalDateTime.now());

            pageJsonDraftRepo.insert(draft);
        } catch (Exception e) {
            log.error("savePageJsonDraft error, mallId={}, pageId={}", mallId, pageId, e);
        }
    }
}
