package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2;

import com.jd.mallcoo.mp.common.cache.IndexPageCache;
import com.jd.mallcoo.mp.common.cache.IndexPageJsonCache;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.common.enums.common.PlatForm;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageType;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.PageJsonSettings;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel.VPage;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.CustomPageItemRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.PageJsonRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.RowHtmlRepo;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.CustomPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.IndexMenu;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.PageJson;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.PageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Row;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Block;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Content;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.RowHtml;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPage;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import jakarta.annotation.Resource;
import lombok.extern.slf4j.Slf4j;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.Set;
import java.util.stream.Collectors;

/**
 * 发布 Builder（newV2）- 对应 .NET PublishBuilder.Publish。
 *
 * <p>职责（在 {@code PageBuilderService.publishV2} 的 save 之后调用）：
 * <ol>
 *   <li>{@link #fixUcPagePlatform} —— UCPage 平台修正（C# 步骤，V1 无）</li>
 *   <li>{@link #saveHtml} —— 组件 HTML 落库 RowHtml</li>
 *   <li>{@link #setPageCache} —— H5 HTML 缓存写入（Ali/WeiXin）</li>
 *   <li>{@link #applyTemplateJudgment} —— Row 图片模板 Title↔Data_Title 交换 + Menu IndexMenuType（C# 步骤，V1 无）</li>
 *   <li>{@link #savePageJson} —— SetVPageCustoms → getCDataJson → upsert PageJson → SetPageJsonCache</li>
 * </ol>
 *
 * <p>贫血 VPage 入参，复用 V1 {@link PageCDataHelper}（已加 (page, exItemList) 重载）。
 */
@Slf4j
@Service("newV2PublishBuilder")
public class PublishBuilder {

    private static final Set<Long> SWAP_TEMPLATE_IDS = Set.of(
            107L, 112L, 105L, 101L, 125L, 116L, 109L, 126L, 119L, 120L, 121L);
    private static final Set<Integer> INDEX_PAGE_STYLE_LIST = Set.of(3, 4, 5);
    private static final Set<Integer> CENTER_PAGE_STYLE_LIST = Set.of(101, 102, 103);

    @Resource
    private RowHtmlRepo rowHtmlRepo;

    @Resource
    private CustomPageItemRepo customPageItemRepo;

    @Resource
    private PageJsonRepo pageJsonRepo;

    @Resource(name = "newV2PageCDataHelper")
    private PageCDataHelper pageCDataHelper;

    @Resource
    private IndexPageCache indexPageCache;

    @Resource
    private IndexPageJsonCache indexPageJsonCache;

    /**
     * 发布主入口 - 对应 .NET PublishBuilder.Publish
     */
    public void publish(VPage vPage, List<String> htmlList, PageJsonSettings settings,
                        Long userID, String userName, String appId) {
        IndexPage page = vPage.getPage();

        // C# 步骤3：UCPage 平台修正（先修，RowHtml 用对的 platForm）
        fixUcPagePlatform(vPage);

        // C# 步骤1：HTML 落库
        saveHtml(page, htmlList, userID, userName);

        // H5 HTML 缓存写入（Ali/WeiXin）
        Integer platForm = page.getPlatForm();
        if (platForm != null && (platForm == PlatForm.Ali.getCode() || platForm == PlatForm.WeiXin.getCode())) {
            setPageCache(page, htmlList);
        }

        // C# 步骤2：模板判断（save 之后，Row 表保留原 Title，只 PageJson 换）
        applyTemplateJudgment(vPage);

        // C# 步骤4：C 端 PageJson 生成与落库
        savePageJson(vPage, settings, userID, userName, appId);
    }

    public void publish(VPage vPage, List<String> htmlList, PageJsonSettings settings,
                        Long userID, String userName) {
        publish(vPage, htmlList, settings, userID, userName, "");
    }

    // =========================================================================
    // C# 步骤3：UCPage 平台修正
    // =========================================================================

    /**
     * 个人中心页发布时，若非支付宝小程序，平台统一改为微信（老版本兼容）
     * 对应 C#: if (page.PageType == PageType.UCPage && page.PlatForm != PlatForm.AliPayMini) page.PlatForm = PlatForm.WeiXin;
     */
    public void fixUcPagePlatform(VPage vPage) {
        IndexPage page = vPage.getPage();
        if (page == null) {
            return;
        }
        if (page.getPageType() != null && page.getPageType() == PageType.UCPage.getCode()
                && page.getPlatForm() != null
                && !page.getPlatForm().equals(PlatForm.AliPayMini.getCode())) {
            page.setPlatForm(PlatForm.WeiXin.getCode());
        }
    }

    // =========================================================================
    // C# 步骤2：模板判断
    // =========================================================================

    /**
     * Row 图片模板 Title↔Data_Title 交换 + Menu IndexMenuType 标记
     * 对应 C# PublishBuilder.Publish 中的 #region 判断模板
     */
    public void applyTemplateJudgment(VPage vPage) {
        List<IPageItem> exItemList = vPage.getExItemList();
        if (exItemList == null || exItemList.isEmpty()) {
            return;
        }
        for (IPageItem item : exItemList) {
            if (item instanceof Row) {
                Row row = (Row) item;
                if (row.getTemplateID() != null
                        && SWAP_TEMPLATE_IDS.contains(row.getTemplateID())
                        && row.getBlocks() != null) {
                    for (Block block : row.getBlocks()) {
                        if (block.getContents() == null) {
                            continue;
                        }
                        for (Content content : block.getContents()) {
                            content.setDataTitle(content.getTitle());
                            content.setTitle("");
                        }
                    }
                }
            } else if (item instanceof IndexMenu) {
                IndexMenu menu = (IndexMenu) item;
                Integer style = menu.getIndexMenuStyle();
                if (style == null) {
                    continue;
                }
                if (INDEX_PAGE_STYLE_LIST.contains(style)) {
                    menu.setIndexMenuType(0);
                } else if (CENTER_PAGE_STYLE_LIST.contains(style)) {
                    menu.setIndexMenuType(1);
                }
            }
        }
    }

    // =========================================================================
    // C# 步骤1：SaveHtml（移植自 V1 PublishBuilder）
    // =========================================================================

    protected void saveHtml(IndexPage page, List<String> htmlList, Long userID, String userName) {
        if (htmlList == null) {
            return;
        }
        List<PageItem> pageItemList = page.getPageItemList();
        if (pageItemList == null) {
            return;
        }

        int index = 0;
        for (PageItem pageItem : pageItemList) {
            if (index >= htmlList.size() || htmlList.get(index) == null) {
                return;
            }
            Integer pageAsse = pageItem.getPageAsse();
            if (pageAsse != null && pageAsse == PageAsse.Custom.getCode()) {
                index++;
                continue;
            }
            saveItemHtml(page.getPlatForm(), page.getPageType(), page.getId(), pageAsse,
                    pageItem.getPageAsseID(), htmlList.get(index), page.getMallID(), userID, userName);
            index++;
        }

        com.jd.mallcoo.mp.pojo.entity.pagebuild.BottomMenu bottomMenu = page.getBottomMenu();
        if (bottomMenu != null && bottomMenu.getItemList() != null && !bottomMenu.getItemList().isEmpty()
                && index < htmlList.size() && htmlList.get(index) != null) {
            saveItemHtml(page.getPlatForm(), page.getPageType(), page.getId(), PageAsse.BottomMenu.getCode(),
                    bottomMenu.getPageAsseID(), htmlList.get(index), page.getMallID(), userID, userName);
        }
    }

    private void saveItemHtml(Integer platForm, Integer pageType, Long pageID, Integer pageAsse,
                             Long pageItemID, String htmlCode, Long mallID, Long userID, String userName) {
        RowHtml rowHtml;
        if (pageAsse != null && (pageAsse == PageAsse.BottomMenu.getCode()
                || pageAsse == PageAsse.UC_UserInfo.getCode()
                || pageAsse == PageAsse.UC_UserCard.getCode())) {
            rowHtml = getRowHtmlByCondition(mallID, pageAsse, pageItemID, platForm, pageType);
        } else {
            rowHtml = getRowHtmlByCondition(mallID, pageAsse, pageItemID, null, null);
        }

        if (rowHtml == null) {
            rowHtml = new RowHtml();
        }

        rowHtml.setPlatForm(platForm);
        rowHtml.setPageType(pageType);
        rowHtml.setMallID(mallID);
        rowHtml.setPageId(pageID);
        rowHtml.setRowId(pageItemID);
        rowHtml.setPageAsse(pageAsse);
        rowHtml.setPageAsseID(pageItemID);
        rowHtml.setHtmlCode(htmlCode);

        if (rowHtml.getId() == null || rowHtml.getId() <= 0) {
            insertRowHtml(rowHtml, userID, userName);
        } else {
            updateRowHtml(rowHtml, userID, userName);
        }
    }

    private RowHtml getRowHtmlByCondition(Long mallID, Integer pageAsse, Long rowID, Integer platForm, Integer pageType) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallID));
        query.addCriteria(Criteria.where("PageAsse").is(pageAsse));
        query.addCriteria(Criteria.where("rowID").is(rowID));
        query.addCriteria(Criteria.where("Status").is(Status.Normal.getCode()));
        if (platForm != null) {
            query.addCriteria(Criteria.where("PlatForm").is(platForm));
        }
        if (pageType != null) {
            query.addCriteria(Criteria.where("PageType").is(pageType));
        }
        return rowHtmlRepo.getMongoTemplate().findOne(query, RowHtml.class);
    }

    private void insertRowHtml(RowHtml entity, Long userID, String userName) {
        LocalDateTime now = LocalDateTime.now();
        entity.setCreateTime(now);
        entity.setCreatorID(userID);
        entity.setCreator(userName);
        entity.setUpdateTime(now);
        entity.setUpdatorID(userID);
        entity.setUpdator(userName);
        entity.setStatus(Status.Normal.getCode());
        rowHtmlRepo.insert(entity);
    }

    private void updateRowHtml(RowHtml entity, Long userID, String userName) {
        LocalDateTime now = LocalDateTime.now();
        entity.setUpdateTime(now);
        entity.setUpdatorID(userID);
        entity.setUpdator(userName);
        rowHtmlRepo.update(entity.getId(), entity);
    }

    // =========================================================================
    // SetPageCache + CustomHtmls（移植自 V1 PublishBuilder）
    // =========================================================================

    private Map<Long, String> getCustomHtmls(IndexPage page) {
        List<PageItem> pageItemList = page.getPageItemList();
        if (pageItemList == null) {
            return new HashMap<>();
        }

        List<Long> idList = pageItemList.stream()
                .filter(t -> t.getPageAsse() != null && t.getPageAsse() == PageAsse.Custom.getCode())
                .map(PageItem::getPageAsseID)
                .collect(Collectors.toList());

        if (idList.isEmpty()) {
            return new HashMap<>();
        }

        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(page.getMallID()));
        query.addCriteria(Criteria.where("Status").is(Status.Normal.getCode()));
        query.addCriteria(Criteria.where("ID").in(idList));
        query.addCriteria(new Criteria().orOperator(
                Criteria.where("UsedForType").is(0),
                Criteria.where("UsedForType").is(page.getPageType())
        ));

        List<CustomPageItem> htmlList = customPageItemRepo.getMongoTemplate().find(query, CustomPageItem.class);

        Map<Long, String> htmlDic = new HashMap<>();
        for (CustomPageItem item : htmlList) {
            String html = (item.getCss() != null ? item.getCss() : "")
                    + (item.getHtml() != null ? item.getHtml() : "")
                    + (item.getJs() != null ? item.getJs() : "");
            htmlDic.put(item.getId(), html);
        }
        return htmlDic;
    }

    private List<String> getAllItemHtmlList(IndexPage page, List<String> itemHtmlList, Map<Long, String> cusHtmlDic) {
        int index = 0;
        List<String> allHtmlList = itemHtmlList != null ? new ArrayList<>(itemHtmlList) : new ArrayList<>();
        List<PageItem> pageItemList = page.getPageItemList();
        if (pageItemList == null) {
            return allHtmlList;
        }

        for (PageItem pageItem : pageItemList) {
            if (index >= allHtmlList.size()) {
                break;
            }
            Long pageAsseID = pageItem.getPageAsseID();
            Integer pageAsse = pageItem.getPageAsse();
            if (pageAsse != null && pageAsse == PageAsse.Custom.getCode() && cusHtmlDic.containsKey(pageAsseID)) {
                String currentHtml = allHtmlList.get(index);
                if (currentHtml == null || currentHtml.trim().isEmpty()) {
                    String oneHtml = cusHtmlDic.get(pageAsseID);
                    if (oneHtml != null) {
                        allHtmlList.set(index, oneHtml);
                    }
                }
            }
            index++;
        }

        return allHtmlList;
    }

    protected void setPageCache(IndexPage page, List<String> htmlList) {
        Map<Long, String> cusHtmlList = getCustomHtmls(page);
        List<String> allItemHtmls = getAllItemHtmlList(page, htmlList, cusHtmlList);

        String cacheKey = buildPageCacheKey(page.getMallID(), page.getPlatForm(), page.getPageType(), page.getAppId());
        Map<String, Object> cacheData = new HashMap<>();
        cacheData.put("MallID", page.getMallID());
        cacheData.put("PlatForm", page.getPlatForm());
        cacheData.put("PageType", page.getPageType());
        cacheData.put("AppId", page.getAppId());
        cacheData.put("HtmlList", allItemHtmls);
        cacheData.put("IndexPage", page);

        indexPageCache.set(cacheKey, cacheData);
    }

    private String buildPageCacheKey(Long mallID, Integer platForm, Integer pageType, String appId) {
        StringBuilder key = new StringBuilder("IndexPageTotal_");
        key.append(mallID).append("_");
        key.append(platForm).append("_");
        key.append(pageType);
        if (appId != null && !appId.isEmpty()) {
            key.append("_").append(appId);
        }
        return key.toString();
    }

    // =========================================================================
    // C# 步骤4：SavePageJson（移植自 V1 PublishBuilder，改用 (page, exItemList) 重载）
    // =========================================================================

    private void setVPageCustoms(VPage vPage) {
        Map<Long, CustomPageItem> customs = getCustoms(vPage.getPage());
        List<IPageItem> exItemList = vPage.getExItemList();
        if (exItemList == null) {
            return;
        }

        for (IPageItem item : exItemList) {
            Integer pageAsse = item.getPageAsse();
            if (pageAsse == null || pageAsse != PageAsse.Custom.getCode()) {
                continue;
            }
            if (!(item instanceof CustomPageItem)) {
                continue;
            }
            CustomPageItem customPageItem = (CustomPageItem) item;
            Long itemId = customPageItem.getId();
            if (itemId == null || !customs.containsKey(itemId)) {
                continue;
            }
            CustomPageItem custom = customs.get(itemId);
            customPageItem.setName(custom.getName());
            customPageItem.setHtml(custom.getHtml());
            customPageItem.setJs(custom.getJs());
            customPageItem.setCss(custom.getCss());
        }
    }

    private Map<Long, CustomPageItem> getCustoms(IndexPage page) {
        List<PageItem> pageItemList = page.getPageItemList();
        if (pageItemList == null) {
            return new HashMap<>();
        }

        List<Long> idList = pageItemList.stream()
                .filter(t -> t.getPageAsse() != null && t.getPageAsse() == PageAsse.Custom.getCode())
                .map(PageItem::getPageAsseID)
                .collect(Collectors.toList());

        if (idList.isEmpty()) {
            return new HashMap<>();
        }

        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(page.getMallID()));
        query.addCriteria(Criteria.where("Status").is(Status.Normal.getCode()));
        query.addCriteria(Criteria.where("ID").in(idList));
        query.addCriteria(new Criteria().orOperator(
                Criteria.where("UsedForType").is(0),
                Criteria.where("UsedForType").is(page.getPageType())
        ));

        List<CustomPageItem> list = customPageItemRepo.getMongoTemplate().find(query, CustomPageItem.class);

        Map<Long, CustomPageItem> dict = new HashMap<>();
        for (CustomPageItem item : list) {
            dict.put(item.getId(), item);
        }
        return dict;
    }

    public void savePageJson(VPage vPage, PageJsonSettings settings, Long userID, String userName, String appId) {
        setVPageCustoms(vPage);

        // 用 (page, exItemList) 重载，避开 V1 充血 VPage
        String finalJson = pageCDataHelper.getCDataJson(vPage.getPage(), vPage.getExItemList(), settings, false);
        Long mallID = vPage.getPage().getMallID();
        Integer platForm = vPage.getPage().getPlatForm();
        Integer pageType = vPage.getPage().getPageType();

        PageJson model = pageJsonRepo.get(mallID, pageType, platForm, appId);
        if (model == null) {
            model = new PageJson();
            model.setMallId(mallID);
            model.setJson(finalJson);
            model.setPageId(vPage.getPage().getId());
            model.setPlatForm(platForm);
            model.setPageType(pageType);
            model.setAppId(appId);
            insertPageJson(model, AuthContextUtil.getCurrentUser().getId(), AuthContextUtil.getCurrentUser().getName());
        } else {
            model.setJson(finalJson);
            model.setPageId(vPage.getPage().getId());
            model.setAppId(appId);
            updatePageJson(model, AuthContextUtil.getCurrentUser().getId(), AuthContextUtil.getCurrentUser().getName());
        }

        setPageJsonCache(model);
    }

    private void insertPageJson(PageJson entity, Long userID, String userName) {
        LocalDateTime now = LocalDateTime.now();
        entity.setCreateTime(now);
        entity.setCreatorID(userID);
        entity.setCreator(userName);
        entity.setUpdateTime(now);
        entity.setUpdatorID(userID);
        entity.setUpdator(userName);
        pageJsonRepo.insert(entity);
    }

    private void updatePageJson(PageJson entity, Long userID, String userName) {
        LocalDateTime now = LocalDateTime.now();
        entity.setUpdateTime(now);
        entity.setUpdatorID(userID);
        entity.setUpdator(userName);
        pageJsonRepo.update(entity.getId(), entity);
    }

    private void setPageJsonCache(PageJson pageJson) {
        String cacheKey = buildPageJsonCacheKey(pageJson.getMallId(), pageJson.getPlatForm(),
                pageJson.getPageType(), pageJson.getAppId());
        indexPageJsonCache.set(cacheKey, pageJson);
    }

    private String buildPageJsonCacheKey(Long mallID, Integer platForm, Integer pageType, String appId) {
        StringBuilder key = new StringBuilder("PageJson_");
        key.append(mallID).append("_");
        key.append(platForm).append("_");
        key.append(pageType);
        if (appId != null && !appId.isEmpty()) {
            key.append("_").append(appId);
        }
        return key.toString();
    }
}
