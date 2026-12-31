package com.jd.mallcoo.mp.mp.core.repository.mongo.shared;

import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.mp.common.enums.common.PlatForm;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageType;
import com.jd.mallcoo.mp.mp.core.business.PageBuild.VModel.VPageDraft;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.*;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPageDraft;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.core.io.ClassPathResource;
import org.springframework.stereotype.Service;

import java.io.IOException;
import java.io.InputStream;
import java.nio.charset.StandardCharsets;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * 小程序首页模板数据服务
 * 对应C#: PageTemplateDataHelperExt
 */
@Service
public class PageTemplateDataService {

    private static final Logger log = LoggerFactory.getLogger(PageTemplateDataService.class);

    private static final String JSON_PATH_FORMAT_CONTAINER = "JsonV2/PageTemplate_PageContainer%d.json";
    private static final String JSON_PATH_FORMAT_ITEMS = "JsonV2/PageTemplate_PageItems%d.json";

    private final ObjectMapper objectMapper = new ObjectMapper();

    /**
     * 获取小程序首页模板列表
     * 对应C#: GetMiniIndexPageTemplates
     */
    public List<Object> getMiniIndexPageTemplates(Mall mall) {
        List<Object> retObjects = new ArrayList<>();

        for (int i = 1; i <= 4; i++) {
            String containerJsonPath = String.format(JSON_PATH_FORMAT_CONTAINER, i);
            String pageItemsJsonPath = String.format(JSON_PATH_FORMAT_ITEMS, i);
            Object retObject = getOneMiniIndexPageTemplate(mall.getId(), mall.getName(), containerJsonPath, pageItemsJsonPath);
            if (retObject != null) {
                retObjects.add(retObject);
            }
        }

        return retObjects;
    }

    /**
     * 获取单个小程序首页模板
     * 对应C#: GetOneMiniIndexPageTemplate
     */
    private Object getOneMiniIndexPageTemplate(long mallID, String mallName, String containerJsonPath, String pageItemsJsonPath) {
        try {
            // 小程序首页
            PlatForm platForm = PlatForm.WeiXinMini;
            PageType pageType = PageType.IndexPage;

            // 页面整体
            IndexPageDraft page = readJsonFile(containerJsonPath, IndexPageDraft.class);
            if (page == null) {
                return null;
            }
            page.setMallID(mallID);
            page.setMallName(mallName);
            page.setPlatForm(platForm.getCode());
            page.setPageType(pageType.getCode());

            // 组件
            List<IPageItem> exPageItemList = deserializePageItemList(readJsonFileToString(pageItemsJsonPath));
            for (IPageItem item : exPageItemList) {
                if (item instanceof BasePageItem) {
                    ((BasePageItem) item).setMallID(mallID);
                }
            }

            // 组装结果
            VPageDraft vPage = new VPageDraft(page, exPageItemList, mallID, 0L, "");

            return createResultObject(vPage, new ArrayList<SysfunctionRes>());
        } catch (Exception e) {
            log.error("getOneMiniIndexPageTemplate error, path: {}, {}", containerJsonPath, pageItemsJsonPath, e);
            return null;
        }
    }

    /**
     * 反序列化页面组件列表
     * 对应C#: DeserializePageItemList
     */
    private List<IPageItem> deserializePageItemList(String strPageItemList) {
        List<IPageItem> pageItemList = new ArrayList<>();
        try {
            log.info("deserializePageItemList called, input length: {}, first 200 chars: {}",
                    strPageItemList != null ? strPageItemList.length() : 0,
                    strPageItemList != null ? strPageItemList.substring(0, Math.min(200, strPageItemList.length())) : "null");
            JsonNode rootNode = objectMapper.readTree(strPageItemList);
            log.info("JSON array size: {}", rootNode.size());
            for (JsonNode jToken : rootNode) {
                IPageItem pageItem = null;
                JsonNode pageAsseNode = jToken.get("PageAsse");
                if (pageAsseNode == null) {
                    log.warn("PageAsse is null for node: {}", jToken);
                    continue;
                }
                PageAsse pageAsse = PageAsse.fromcode(pageAsseNode.asInt());
                log.info("Processing PageAsse: {}", pageAsse);

                if (pageAsse == null) {
                    continue;
                }

                switch (pageAsse) {
                    case Navigator:
                        pageItem = objectMapper.treeToValue(jToken, IndexNavigatorDraft.class);
                        break;
                    case FocusPhotos:
                        pageItem = objectMapper.treeToValue(jToken, FocusPhotosDraft.class);
                        break;
                    case Menu:
                        pageItem = objectMapper.treeToValue(jToken, IndexMenuDraft.class);
                        break;
                    case Row:
                    case LongGraph:
                        pageItem = objectMapper.treeToValue(jToken, RowDraft.class);
                        break;
                    case Article:
                        pageItem = objectMapper.treeToValue(jToken, ArticlePageItemDraft.class);
                        break;
                    case Activity:
                    case Discount:
                    case Integral:
                    case Member:
                    case DyLongGraph:
                    case GoodsFlow:
                        pageItem = objectMapper.treeToValue(jToken, FlowPageItemDraft.class);
                        break;
                    case Custom:
                        pageItem = objectMapper.treeToValue(jToken, CustomPageItem.class);
                        break;
                    case UC_UserInfo:
                        pageItem = objectMapper.treeToValue(jToken, UserInfoPageItem.class);
                        break;
                    case UC_UserCard:
                        pageItem = objectMapper.treeToValue(jToken, UserCardPageItem.class);
                        break;
                    case UC_UserCardPlus:
                        pageItem = objectMapper.treeToValue(jToken, UserCardPlusPageItem.class);
                        break;
                    case Empty:
                        pageItem = objectMapper.treeToValue(jToken, EmptyPageItem.class);
                        break;
                    default:
                        continue;
                }

                if (pageItem != null) {
                    pageItemList.add(pageItem);
                }
            }
            log.info("deserializePageItemList returning {} items", pageItemList.size());
        } catch (Exception e) {
            log.error("deserializePageItemList error", e);
            return new ArrayList<>();
        }

        return pageItemList;
    }

    /**
     * 读取JSON文件（从classpath）
     * 对应C#: File.ReadAllText
     */
    private <T> T readJsonFile(String path, Class<T> clazz) {
        try {
            ClassPathResource resource = new ClassPathResource(path);
            if (!resource.exists()) {
                log.warn("JSON file not found in classpath: {}", path);
                return null;
            }
            try (InputStream is = resource.getInputStream()) {
                return objectMapper.readValue(is, clazz);
            }
        } catch (IOException e) {
            log.error("readJsonFile error, path: {}", path, e);
            return null;
        }
    }

    /**
     * 读取JSON文件内容为字符串（从classpath）
     * 对应C#: File.ReadAllText
     */
    private String readJsonFileToString(String path) {
        try {
            ClassPathResource resource = new ClassPathResource(path);
            if (!resource.exists()) {
                log.warn("JSON file not found in classpath: {}", path);
                return "[]";
            }
            try (InputStream is = resource.getInputStream()) {
                return new String(is.readAllBytes(), StandardCharsets.UTF_8);
            }
        } catch (IOException e) {
            log.error("readJsonFileToString error, path: {}", path, e);
            return "[]";
        }
    }

    /**
     * 创建结果对象
     */
    private Map<String, Object> createResultObject(VPageDraft vPage, List<SysfunctionRes> resList) {
        Map<String, Object> result = new HashMap<>();
        result.put("VPage", vPage);
        result.put("ResList", resList);
        return result;
    }
}