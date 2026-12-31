package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.IndexMenu;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.MenuItem;

import com.jd.mallcoo.mp.common.enums.pagebuild.*;
import com.jd.mallcoo.mp.common.utils.ModelConverter;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel.*;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.PageJsonSettings;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.*;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Row;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Block;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Variable;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Content;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPage;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel.VPage;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.fasterxml.jackson.databind.SerializationFeature;
import com.fasterxml.jackson.datatype.jsr310.JavaTimeModule;
import lombok.extern.slf4j.Slf4j;
import org.springframework.stereotype.Component;

import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

@Slf4j
@Component("newV2PageCDataHelper")
public class PageCDataHelper {

    private final ImgUrlHelper imgUrlHelper;
    private final RowCDataHandler rowCDataHandler;
    private final NaviCDataHandler naviCDataHandler;
    private final UserInfoCDataHandler userInfoCDataHandler;
    private final UserCardCDataHandler userCardCDataHandler;
    private final UcMenuCDataHandler ucMenuCDataHandler;
    private final EmptyPageItemCDataHandler emptyPageItemCDataHandler;

    private final ObjectMapper objectMapper;

    public PageCDataHelper() {
        // 无 Spring 依赖，直接 new（避免与 V1 同名 @Component bean 冲突）
        this.imgUrlHelper = new ImgUrlHelper();
        this.rowCDataHandler = new RowCDataHandler(imgUrlHelper);
        this.naviCDataHandler = new NaviCDataHandler();
        this.userInfoCDataHandler = new UserInfoCDataHandler(imgUrlHelper);
        this.userCardCDataHandler = new UserCardCDataHandler();
        this.ucMenuCDataHandler = new UcMenuCDataHandler(imgUrlHelper);
        this.emptyPageItemCDataHandler = new EmptyPageItemCDataHandler();

        this.objectMapper = new ObjectMapper();
        this.objectMapper.registerModule(new JavaTimeModule());
        this.objectMapper.disable(SerializationFeature.WRITE_DATES_AS_TIMESTAMPS);
    }

    public String getCDataJson(VPage vPage, PageJsonSettings settings, boolean inMP) {
        return getCDataJson(vPage.getPage(), vPage.getExItemList(), settings, inMP);
    }

    /**
     * C 端 JSON 生成（VPage 无关重载，供 newV2 贫血 VPage 调用）
     */
    public String getCDataJson(IndexPage page, List<IPageItem> exItemList, PageJsonSettings settings, boolean inMP) {
        try {
            List<BasePageItem> cdatas = getCData(page, exItemList, settings, inMP);
            Map<String, Object> finalVModel = new HashMap<>();
            finalVModel.put("Page", page);
            finalVModel.put("ExItemList", cdatas);
            return objectMapper.writeValueAsString(finalVModel);
        } catch (Exception e) {
            log.error("获取C端数据JSON失败", e);
            throw new RuntimeException("获取C端数据JSON失败", e);
        }
    }

    public List<BasePageItem> getCData(VPage vPage, PageJsonSettings settings, boolean inMP) {
        return getCData(vPage.getPage(), vPage.getExItemList(), settings, inMP);
    }

    /**
     * C 端数据构建（VPage 无关重载，供 newV2 贫血 VPage 调用）
     */
    public List<BasePageItem> getCData(IndexPage page, List<IPageItem> exItemList, PageJsonSettings settings, boolean inMP) {
        List<BasePageItem> res = new ArrayList<>();
        Long mallID = page.getMallID();

        String imageDomain = settings.getImageDomain();
        String noImageSrc = settings.getNoImageSrc();
        String ucCenterUrl = settings.getUcSiteDomain() + mallID + "/center";
        String imgKoubei = settings.getImgKoubei();
        String imgLoading = settings.getImgLoading();

        List<IPageItem> exPageItemList = exItemList;

        setCFullScreen(exPageItemList);

        PageType pageType = getPageType(page.getPageType());

        for (IPageItem exPageItem : exPageItemList) {
            BasePageItem resItem = (BasePageItem) exPageItem;
            PageAsse pageAsse = PageAsse.fromcode(exPageItem.getPageAsse());

            if (pageAsse == null) {
                res.add(resItem);
                continue;
            }

            switch (pageAsse) {
                case Navigator:
                    resItem = naviCDataHandler.getCData((IndexNavigator) exPageItem, ucCenterUrl);
                    break;
                case Row:
                    resItem = (BasePageItem) rowCDataHandler.getCData((Row) exPageItem, inMP, imageDomain, noImageSrc);
                    break;
                case Article:
                    if (resItem instanceof ArticlePageItem) {
                        ArticlePageItem articlePageItem = (ArticlePageItem) resItem;
                        if (articlePageItem.getContent() != null) {
                            articlePageItem.setContent(htmlEncode(articlePageItem.getContent()));
                        }
                    }
                    break;
                default:
                    break;
            }

            if (pageType != PageType.UCPage) {
                res.add(resItem);
                continue;
            }

            switch (pageAsse) {
                case UC_UserInfo:
                    resItem = userInfoCDataHandler.getCData((UserInfoPageItem) exPageItem, imageDomain);
                    break;
                case UC_UserCard:
                    resItem = userCardCDataHandler.getCData((UserCardPageItem) exPageItem, imgKoubei, imgLoading);
                    break;
                case Menu:
                    resItem = (BasePageItem) ucMenuCDataHandler.getCData((IndexMenu) exPageItem, pageType, imageDomain);
                    break;
                case Empty:
                    resItem = emptyPageItemCDataHandler.getCData((EmptyPageItem) exPageItem);
                    break;
                default:
                    break;
            }

            res.add(resItem);
        }

        return res;
    }

    private void setCFullScreen(List<IPageItem> pageItemList) {
        IndexNavigator navi = null;
        FocusPhotos fp = null;

        if (pageItemList.size() == 1 && pageItemList.get(0) != null 
            && PageAsse.FocusPhotos.getCode() == pageItemList.get(0).getPageAsse()) {
            fp = (FocusPhotos) pageItemList.get(0);
        } else if (pageItemList.size() == 2 && pageItemList.get(0) != null 
            && PageAsse.Navigator.getCode() == pageItemList.get(0).getPageAsse()
            && pageItemList.get(1) != null 
            && PageAsse.FocusPhotos.getCode() == pageItemList.get(1).getPageAsse()) {
            navi = (IndexNavigator) pageItemList.get(0);
            fp = (FocusPhotos) pageItemList.get(1);
        }

        if (fp != null) {
            fp.setIsFull(fp.getFocusPhotoStyle() != null 
                && fp.getFocusPhotoStyle() == PageFocusPhotoStyle.BannerFullScreen.getCode());
            if (navi != null) {
                navi.setIsNaviFloat(true);
            }
        }
    }

    private String htmlEncode(String input) {
        if (input == null) {
            return null;
        }
        StringBuilder result = new StringBuilder();
        for (char c : input.toCharArray()) {
            switch (c) {
                case '<':
                    result.append("&lt;");
                    break;
                case '>':
                    result.append("&gt;");
                    break;
                case '&':
                    result.append("&amp;");
                    break;
                case '"':
                    result.append("&quot;");
                    break;
                case '\'':
                    result.append("&#39;");
                    break;
                default:
                    result.append(c);
                    break;
            }
        }
        return result.toString();
    }

    private PageType getPageType(Integer code) {
        if (code == null) {
            return PageType.None;
        }
        for (PageType type : PageType.values()) {
            if (type.getCode() == code) {
                return type;
            }
        }
        return PageType.None;
    }
}

@Slf4j
class RowCDataHandler {

    private final ImgUrlHelper imgUrlHelper;

    RowCDataHandler(ImgUrlHelper imgUrlHelper) {
        this.imgUrlHelper = imgUrlHelper;
    }

    public RowViewModel getCData(Row row, boolean inMP, String imageDomain, String noImgSrc) {
        RowViewModel res = ModelConverter.convertObject(row, RowViewModel.class);
        res.setFull(false);
        res.setInMP(inMP);
        res.setTextFloatClass(row.getIsTextFloat() != null && row.getIsTextFloat() ? "tempmask" : "");
        res.setBlocks(new ArrayList<>());
        res.setTitleBlocks(new ArrayList<>());
        res.setDyBlocks(new ArrayList<>());
        res.setVDyBlocks(new ArrayList<>());
        res.setVDyTitleBlocks(new ArrayList<>());

        String mpUrlMark = inMP ? "#" : "";

        res.setClassEx(getClassEx(row.getAttributes()));
        res.setWholeStyle(getWholeStyle(row.getAttributes()));

        int imgType = (row.getTemplateID() != null && row.getTemplateID() != 5 
            && row.getTemplateID() != 7 && row.getTemplateID() != 14) ? 1 : 3;

        if (row.getBlocks() == null) {
            return res;
        }

        for (int m = 0; m < row.getBlocks().size(); m++) {
            Block block = row.getBlocks().get(m);
            BlockViewModel blockEx = ModelConverter.convertObject(block, BlockViewModel.class);
            
            BlockType blockType = BlockType.fromcode(block.getBlockType());
            if (blockType == null) {
                blockType = BlockType.Normal;
            }

            switch (blockType) {
                case Normal:
                    res.getBlocks().add(blockEx);
                    break;
                case Title:
                    res.getTitleBlocks().add(blockEx);
                    break;
                case ScrollHorz:
                    res.getDyBlocks().add(blockEx);
                    break;
                case ScrollVert:
                    res.getVDyBlocks().add(blockEx);
                    break;
                case ScrollVert_Title:
                    res.getVDyTitleBlocks().add(blockEx);
                    break;
                default:
                    break;
            }

            if (blockEx.getContents() != null) {
                for (int ci = 0; ci < blockEx.getContents().size(); ci++) {
                    Content content = blockEx.getContents().get(ci);
                    ContentViewModel contentViewModel = getContentViewModel(
                        content, row.getTmplClass(), mpUrlMark, inMP, imageDomain, imgType, noImgSrc);
                    blockEx.getContents().set(ci, contentViewModel);
                }
            }

            if (inMP && (blockType == BlockType.ScrollHorz || blockType == BlockType.ScrollVert) 
                && (blockEx.getContents() == null || blockEx.getContents().isEmpty())) {
                ContentViewModel emContent = getDyEmptyContent(blockEx.getVariables(), noImgSrc);
                if (blockEx.getContents() == null) {
                    blockEx.setContents(new ArrayList<>());
                }
                blockEx.getContents().add(emContent);
                if (row.getTemplateID() != null && (row.getTemplateID() == 120 || row.getTemplateID() == 121)) {
                    blockEx.getContents().add(emContent);
                }
            }

            Map<String, String> blockStyles = getBlockStyles(blockEx, m == 0);
            blockEx.setStyles(blockStyles);
        }

        setDyInfo(res.getDyBlocks(), inMP);

        return res;
    }

    private ContentViewModel getContentViewModel(Content oriContent, String tmplClass, 
            String mpUrlMark, boolean inMP, String imageDomain, int imgType, String noImgSrc) {
        ContentViewModel content = ModelConverter.convertObject(oriContent, ContentViewModel.class);
        content.setUrl(content.getUrl() != null && !content.getUrl().isEmpty() ? mpUrlMark + content.getUrl() : "");
        
        String photoSrc = imgUrlHelper.formatImgUrl(imageDomain, content.getPhoto(), 
            content.getWidth() != null ? content.getWidth() : 0, 
            content.getHeight() != null ? content.getHeight() : 0, imgType);
        content.setPhotoSrc(content.getPhoto() != null && !content.getPhoto().isEmpty() ? photoSrc : (inMP ? noImgSrc : ""));
        
        DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd");
        content.setTimeRegion(content.getStartTime() != null && content.getEndTime() != null 
            ? content.getStartTime().format(formatter) + "～" + content.getEndTime().format(formatter) : "");
        
        int width = content.getPhoto() != null && !content.getPhoto().isEmpty() && content.getWidth() != null && content.getWidth() > 0 
            ? content.getWidth() : (content.getDisplayWidth() != null ? content.getDisplayWidth() : 0);
        int height = content.getPhoto() != null && !content.getPhoto().isEmpty() && content.getHeight() != null && content.getHeight() > 0 
            ? content.getHeight() : (content.getDisplayHeight() != null ? content.getDisplayHeight() : 0);
        
        content.setWidthVm(width);
        content.setHeightVm(height);
        
        String divStyle = height <= 0 ? "" : String.format("padding-top:%.2f%%;", height * 100.0 / (width > 0 ? width : height));
        content.setDivStyle(divStyle);
        
        if ("temp24".equals(tmplClass) || "temp25".equals(tmplClass)) {
            if (width > 0) {
                content.setDivStyle(content.getDivStyle() + String.format("width:%.1fpx;", width / 2.0));
            }
            if (height > 0) {
                content.setDivStyle(content.getDivStyle() + String.format("height:%.1fpx;", height / 2.0));
            }
        }
        
        return content;
    }

    private String getClassEx(List<Attribute> attrs) {
        String classEx = "";
        if (attrs == null) {
            return classEx;
        }
        for (Attribute item : attrs) {
            if ("margin-between".equals(item.getName())) {
                if ("1px".equals(item.getValue())) {
                    classEx = "imgstyle1";
                } else if ("10px".equals(item.getValue())) {
                    classEx = "imgstyle2";
                }
                break;
            }
        }
        return classEx;
    }

    private String getWholeStyle(List<Attribute> attrs) {
        StringBuilder style = new StringBuilder();
        if (attrs == null) {
            return style.toString();
        }
        for (Attribute item : attrs) {
            style.append(item.getName()).append(":").append(item.getValue()).append(";");
        }
        return style.toString();
    }

    @SuppressWarnings("unchecked")
    private Map<String, String> getBlockStyles(BlockViewModel blockEx, boolean isFirstBlock) {
        Map<String, String> blockStyles = new HashMap<>();
        blockStyles.put("Title", "");
        blockStyles.put("SubTitle", "");
        blockStyles.put("Remark", "");
        blockStyles.put("TimeRegion", "");
        blockStyles.put("CountDown", "");

        if (blockEx == null || blockEx.getVariables() == null) {
            return blockStyles;
        }

        for (Variable item : blockEx.getVariables()) {
            String style = getAttrStyle(item.getAttributes());
            
            BlockType blockType = BlockType.fromcode(blockEx.getBlockType());
            if (blockType == BlockType.Title && style.contains("color:;") && isFirstBlock) {
                style = style.replace("color:;", "color:#f37474;");
            }

            VariableType varType = VariableType.fromcode(item.getVarType());
            if (varType == null) {
                continue;
            }

            switch (varType) {
                case Title:
                    blockStyles.put("Title", style);
                    break;
                case SubTitle:
                    blockStyles.put("SubTitle", style);
                    break;
                case Remark:
                    int i0 = style.indexOf("color:");
                    if (i0 >= 0) {
                        int i1 = style.indexOf(";", i0 + 6);
                        if (i1 >= 0) {
                            style = style.substring(0, i1) + " !important" + style.substring(i1);
                        }
                    }
                    blockStyles.put("Remark", style);
                    break;
                case TimeRegion:
                    blockStyles.put("TimeRegion", style);
                    break;
                case CountDown:
                    blockStyles.put("CountDown", style);
                    break;
                default:
                    break;
            }
        }
        return blockStyles;
    }

    private ContentViewModel getDyEmptyContent(List<Variable> vars, String noImgSrc) {
        ContentViewModel content = new ContentViewModel();
        content.setPhotoSrc(noImgSrc);
        content.setUrl("");
        
        if (vars == null) {
            return content;
        }
        
        for (Variable item : vars) {
            VariableType varType = VariableType.fromcode(item.getVarType());
            if (varType == VariableType.Photo && item.getImgConstraint() != null) {
                content.setDisplayWidth(item.getImgConstraint().getDisplayWidth());
                content.setDisplayHeight(item.getImgConstraint().getDisplayHeight());
                int width = content.getDisplayWidth() != null ? content.getDisplayWidth() : 0;
                int height = content.getDisplayHeight() != null ? content.getDisplayHeight() : 0;
                String divStyle = height <= 0 ? "" : String.format("padding-top:%.2f%%;", height * 100.0 / (width > 0 ? width : height));
                content.setDivStyle(divStyle);
                return content;
            }
        }
        return content;
    }

    private String getAttrStyle(List<Attribute> attrs) {
        StringBuilder style = new StringBuilder();
        if (attrs == null) {
            return style.toString();
        }
        for (Attribute item : attrs) {
            style.append(item.getName()).append(":").append(item.getValue()).append(";");
        }
        return style.toString();
    }

    private void setDyInfo(List<Block> dyBlocks, boolean inMP) {
        if (dyBlocks == null || dyBlocks.isEmpty()) {
            return;
        }
        
        for (Block block : dyBlocks) {
            if (!(block instanceof BlockViewModel)) {
                continue;
            }
            BlockViewModel blockVm = (BlockViewModel) block;
            
            blockVm.setSlideCount(block.getAnimation() != null ? block.getAnimation().getSlideCount() : 0);
            
            boolean isVert = block.getAnimation() != null && block.getAnimation().getDirection() != null
                && SlideDirection.Vert.getCode() == block.getAnimation().getDirection();
            blockVm.setDirectionClass(isVert ? "tmpl-slide-vert" : "tmpl-slide-horz");
            
            int vertMaxHeight = 0;
            if (isVert && block.getContents() != null) {
                for (Content content : block.getContents()) {
                    if (content instanceof ContentViewModel) {
                        ContentViewModel contentVm = (ContentViewModel) content;
                        int hg = contentVm.getHeightVm() != null && contentVm.getHeightVm() > 0 ? contentVm.getHeightVm()
                            : (content.getDisplayHeight() != null ? content.getDisplayHeight() : 0);
                        if (hg > vertMaxHeight) {
                            vertMaxHeight = hg;
                        }
                    }
                }
            }
            
            if (inMP && vertMaxHeight > 0) {
                vertMaxHeight = vertMaxHeight * 640 / 750;
            }
            
            if (inMP) {
                blockVm.setHeightStyle(isVert && vertMaxHeight > 0 
                    ? String.format("height:%.1fpx;", vertMaxHeight / 2.0) : "");
            } else {
                blockVm.setHeightStyle(isVert && vertMaxHeight > 0 
                    ? String.format("height:%.4frem;", vertMaxHeight / 2.0 * 2 / 75) : "");
            }
        }
    }
}

@Slf4j
class NaviCDataHandler {

    public NaviViewModel getCData(IndexNavigator pageItem, String ucCenterUrl) {
        NaviViewModel vm = ModelConverter.convertObject(pageItem, NaviViewModel.class);
        vm.setCenterUrl(ucCenterUrl);
        return vm;
    }
}

@Slf4j
class UserInfoCDataHandler {

    private final ImgUrlHelper imgUrlHelper;

    UserInfoCDataHandler(ImgUrlHelper imgUrlHelper) {
        this.imgUrlHelper = imgUrlHelper;
    }

    public UserInfoViewModel getCData(UserInfoPageItem pageItem, String imageDomain) {
        UserInfoViewModel vm = ModelConverter.convertObject(pageItem, UserInfoViewModel.class);
        
        String photoSrc = imgUrlHelper.formatImgUrl(imageDomain, vm.getUserInfoBgPhoto(), 750, 0, 3);
        vm.setUserInfoBgPhotoUrl(vm.getUserInfoBgPhoto() != null && !vm.getUserInfoBgPhoto().isEmpty() ? photoSrc : "");

        List<UserInfoButton> buttonList = vm.getButtonList();
        if (buttonList == null || buttonList.size() < 3) {
            vm.setDisplayBtnCount(0);
        } else {
            int displayBtnCount = (buttonList.get(0).getDisplay() != null && buttonList.get(0).getDisplay() ? 1 : 0)
                + (buttonList.get(1).getDisplay() != null && buttonList.get(1).getDisplay() ? 1 : 0)
                + (buttonList.get(2).getDisplay() != null && buttonList.get(2).getDisplay() ? 1 : 0);
            vm.setDisplayBtnCount(displayBtnCount);
        }

        List<FunctionButton> buttonListExt = vm.getButtonListExt();
        if (buttonListExt != null) {
            for (FunctionButton button : buttonListExt) {
                if (button.getPhotoFullSrc() != null) {
                    button.setPhotoFullSrc(imgUrlHelper.formatImgUrl(imageDomain, button.getPhoto(),0,0,0));
                }
            }
        }

        return vm;
    }
}

@Slf4j
class UserCardCDataHandler {

    public UserCardViewModel getCData(UserCardPageItem pageItem, String imgKoubei, String imgLoading) {
        UserCardViewModel vm = ModelConverter.convertObject(pageItem, UserCardViewModel.class);
        vm.setImgKoubei(imgKoubei);
        vm.setImgLoading(imgLoading);
        return vm;
    }
}

@Slf4j
class UcMenuCDataHandler {

    private final ImgUrlHelper imgUrlHelper;

    UcMenuCDataHandler(ImgUrlHelper imgUrlHelper) {
        this.imgUrlHelper = imgUrlHelper;
    }

    public IndexMenuViewModel getCData(IndexMenu pageItem, PageType pageType, String imageDomain) {
        IndexMenuViewModel vm = ModelConverter.convertObject(pageItem, IndexMenuViewModel.class);
        
        List<MenuItem> itemList = vm.getMenuItemList();
        if (itemList == null) {
            return vm;
        }
        
        IndexMenuStyle indexMenuStyle = getIndexMenuStyle(vm.getIndexMenuStyle());
        if (indexMenuStyle == IndexMenuStyle.TwoLevel_UpDown) {
            String classCol = getColClass(itemList.size(), vm.getButtonNumPerRow(), pageType);
            vm.setClassCol(classCol);
        }
        
        vm.setPhotoSrc(imgUrlHelper.formatImgUrl(imageDomain, vm.getPhoto(), 92, 92, 3));

        for (MenuItem menuItem : itemList) {
            String photoSrc = imgUrlHelper.formatImgUrl(imageDomain, menuItem.getPhoto(), 92, 92, 3);
            menuItem.setPhoto(photoSrc);
        }

        return vm;
    }

    private IndexMenuStyle getIndexMenuStyle(Integer code) {
        if (code == null) {
            return IndexMenuStyle.Three;
        }
        for (IndexMenuStyle style : IndexMenuStyle.values()) {
            if (style.getCode() == code) {
                return style;
            }
        }
        return IndexMenuStyle.Three;
    }

    private String getColClass(int count, Integer colNum, PageType pageType) {
        String classCol = "col-3";
        
        if (colNum == null || colNum == 0) {
            if (count > 8 || count == 5) {
                classCol = "col-5";
            } else if (count > 6 || count == 4) {
                classCol = "col-4";
            } else {
                classCol = "col-3";
            }
        } else {
            classCol = "col-" + colNum;
        }

        if (pageType == PageType.UCPage) {
            classCol = classCol.replace("col", "col-md");
        }
        
        return classCol;
    }
}

@Slf4j
class EmptyPageItemCDataHandler {

    public EmptyPageItemViewModel getCData(EmptyPageItem pageItem) {
        return ModelConverter.convertObject(pageItem, EmptyPageItemViewModel.class);
    }
}