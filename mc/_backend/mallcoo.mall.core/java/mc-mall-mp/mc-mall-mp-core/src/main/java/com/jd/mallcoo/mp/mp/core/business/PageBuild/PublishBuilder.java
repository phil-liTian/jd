package com.jd.mallcoo.mp.mp.core.business.PageBuild;

import com.jd.mallcoo.mp.common.cache.IndexPageCache;
import com.jd.mallcoo.mp.common.cache.IndexPageJsonCache;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.common.enums.common.PlatForm;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.mp.core.business.PageBuild.ViewModel.PageJsonSettings;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.CustomPageItemRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.PageJsonRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.RowHtmlRepo;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.CustomPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.PageJson;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.RowHtml;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPage;
import com.jd.mallcoo.mp.mp.core.business.PageBuild.VModel.VPage;
import jakarta.annotation.Resource;
import lombok.extern.slf4j.Slf4j;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

@Slf4j
@Component("pageBuildPublishBuilder")
public class PublishBuilder {

    @Resource
    private RowHtmlRepo rowHtmlRepo;

    @Resource
    private CustomPageItemRepo customPageItemRepo;

    @Resource
    private PageJsonRepo pageJsonRepo;

    @Resource
    private PageCDataHelper pageCDataHelper;

    @Resource
    private IndexPageCache indexPageCache;

    @Resource
    private IndexPageJsonCache indexPageJsonCache;

    public void publish(VPage vPage, List<String> htmlList, PageJsonSettings settings, long userID, String userName, String appId) {
        IndexPage page = vPage.getPage();
        saveHtml(page, htmlList, userID, userName);

        Integer platForm = page.getPlatForm();
        if (platForm != null && (platForm == PlatForm.Ali.getCode() || platForm == PlatForm.WeiXin.getCode())) {
            setPageCache(page, htmlList);
        }

        List<IPageItem> ipageItemList = new ArrayList<>();

        if (vPage.getExItemList() != null && !vPage.getExItemList().isEmpty()) {
            for (IPageItem item : vPage.getExItemList()) {
                Integer pageAsse = item.getPageAsse();
                if (pageAsse != null && pageAsse == PageAsse.Row.getCode()) {
                    ipageItemList.add(item);
                } else if (pageAsse != null && pageAsse == PageAsse.Menu.getCode()) {
                    ipageItemList.add(item);
                } else {
                    ipageItemList.add(item);
                }
            }
            vPage.setExItemList(ipageItemList);
        }

        savePageJson(vPage, settings, userID, userName, appId);
    }

    public void publish(VPage vPage, List<String> htmlList, PageJsonSettings settings, long userID, String userName) {
        publish(vPage, htmlList, settings, userID, userName, "");
    }

    protected void saveHtml(IndexPage page, List<String> htmlList, long userID, String userName) {
        if (htmlList == null) {
            return;
        }

        int index = 0;
        List<com.jd.mallcoo.mp.pojo.entity.pagebuild.PageItem> pageItemList = page.getPageItemList();
        if (pageItemList == null) {
            return;
        }

        for (com.jd.mallcoo.mp.pojo.entity.pagebuild.PageItem pageItem : pageItemList) {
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
            Long pageItemID, String htmlCode, Long mallID, long userID, String userName) {
        RowHtml rowHtml = null;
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
        rowHtml.setPageAsse(pageAsse != null ? pageAsse : null);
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
        rowHtmlRepo.update(entity.getId(),entity);
    }

    private Map<Long, String> getCustomHtmls(IndexPage page) {
        List<com.jd.mallcoo.mp.pojo.entity.pagebuild.PageItem> pageItemList = page.getPageItemList();
        if (pageItemList == null) {
            return new HashMap<>();
        }

        List<Long> idList = pageItemList.stream()
                .filter(t -> t.getPageAsse() != null && t.getPageAsse() == PageAsse.Custom.getCode())
                .map(com.jd.mallcoo.mp.pojo.entity.pagebuild.PageItem::getPageAsseID)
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

        List<CustomPageItem> htmlList = 
                customPageItemRepo.getMongoTemplate().find(query, CustomPageItem.class);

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
        List<com.jd.mallcoo.mp.pojo.entity.pagebuild.PageItem> pageItemList = page.getPageItemList();
        if (pageItemList == null) {
            return allHtmlList;
        }

        for (com.jd.mallcoo.mp.pojo.entity.pagebuild.PageItem pageItem : pageItemList) {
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

    private Map<Long, CustomPageItem> getCustoms(IndexPage page) {
        List<com.jd.mallcoo.mp.pojo.entity.pagebuild.PageItem> pageItemList = page.getPageItemList();
        if (pageItemList == null) {
            return new HashMap<>();
        }

        List<Long> idList = pageItemList.stream()
                .filter(t -> t.getPageAsse() != null && t.getPageAsse() == PageAsse.Custom.getCode())
                .map(com.jd.mallcoo.mp.pojo.entity.pagebuild.PageItem::getPageAsseID)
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

        List<CustomPageItem> list = 
                customPageItemRepo.getMongoTemplate().find(query, CustomPageItem.class);

        Map<Long, CustomPageItem> dict = new HashMap<>();
        for (CustomPageItem item : list) {
            dict.put(item.getId(), item);
        }
        return dict;
    }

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

    public void savePageJson(VPage vPage, PageJsonSettings settings, long userID, String userName, String appId) {
        setVPageCustoms(vPage);

        String finalJson = pageCDataHelper.getCDataJson(vPage, settings, false);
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
            insertPageJson(model, userID, userName);
        } else {
            model.setJson(finalJson);
            model.setPageId(vPage.getPage().getId());
            model.setAppId(appId);
            updatePageJson(model, userID, userName);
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
        pageJsonRepo.update(entity.getId(),entity);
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