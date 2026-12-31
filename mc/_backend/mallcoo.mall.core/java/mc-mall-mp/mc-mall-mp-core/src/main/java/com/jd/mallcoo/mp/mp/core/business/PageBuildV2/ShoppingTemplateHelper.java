package com.jd.mallcoo.mp.mp.core.business.PageBuildV2;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.IndexMenu;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.MenuItem;

import com.jd.mallcoo.mp.common.enums.pagebuild.IndexMenuStyle;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageTemplateStyle;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageType;
import com.jd.mallcoo.mp.common.enums.common.PlatForm;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel.VPageDraftV2;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.*;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPageDraft;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

@Component
public class ShoppingTemplateHelper {

    public Object getShoppingTemplateData(Mall mall, PageTemplateStyle templateStyle, PlatForm platForm) {
        List<SysfunctionRes> resList = new ArrayList<>();
        List<IPageItem> exPageItemList = new ArrayList<>();

        Long mallID = mall.getId();
        String mallName = mall.getName();
        if (mallName != null && mallName.length() > 20) {
            mallName = mallName.substring(0, 20);
        }

        IndexPageDraft page = new IndexPageDraft();
        page.setMallID(mallID);
        page.setPageTemplateStyle(templateStyle.getCode());
        page.setPlatForm(platForm.getCode());
        page.setPageType(PageType.IndexPage.getCode());

        FocusPhotosDraft fp = new FocusPhotosDraft();
        fp.setMallID(mallID);
        fp.setPlatForm(platForm.getCode());

        IndexMenu menu = null;

        if (templateStyle == PageTemplateStyle.ShoppingIndexTemplate1) {
            menu = new IndexMenu();
            menu.setMallID(mallID);
            menu.setPlatForm(platForm.getCode());
            menu.setIndexMenuStyle(IndexMenuStyle.Four.getCode());
            menu.setRevealEffect(2);
            menu.setRevealRows(2);
            menu.setMenuItemList(new ArrayList<>());
            menu.getMenuItemList().add(new MenuItem("居家用品", "sp_mall/62/t7/s3/b7-448d-46df-808f-cd89ce6f00fc.png", "居家用品"));
            menu.getMenuItemList().add(new MenuItem("手机配件", "sp_mall/68/t5/s8/6b-81ff-465a-9e71-4f06335d20fb.png", "手机配件"));
            menu.getMenuItemList().add(new MenuItem("电器用品", "sp_mall/69/td/sb/a8-5a8d-413c-a523-6b6b02b5da12.png", "电器用品"));
            menu.getMenuItemList().add(new MenuItem("出行用品", "sp_mall/60/t5/s3/d3-9f86-4525-b1b3-336a7342b253.png", "出行用品"));
            menu.getMenuItemList().add(new MenuItem("鞋配", "sp_mall/6f/t4/s7/fc-198b-4326-950a-67120c14719c.png", "鞋配"));
            menu.getMenuItemList().add(new MenuItem("男/女服装", "sp_mall/64/t8/s8/1c-f0e0-46df-abb2-3d35ad786f5a.png", "男/女服装"));
            menu.getMenuItemList().add(new MenuItem("纸品", "sp_mall/6b/tc/s4/4d-af75-45ba-b250-e38542da1a40.png", "纸品"));
            menu.getMenuItemList().add(new MenuItem("活动用品", "sp_mall/6a/t2/s2/f8-4c35-4841-acba-4ff9943ad64b.png", "活动用品"));
        }

        switch (templateStyle) {
            case ShoppingIndexTemplate1:
                fp.setFocusPhotoStyle(1);
                fp.setDisplayWidth(750.0);
                fp.setDisplayHeight(320.0);
                fp.setIsBow(true);
                fp.setPhotoInfoList(new ArrayList<>());
                fp.getPhotoInfoList().add(new PhotoInfo("图1", "sp_mall/6a/tb/sc/69-e006-4e6c-8719-391013ff4ab8.png"));
                fp.getPhotoInfoList().add(new PhotoInfo("图2", "sp_mall/63/tc/sf/1a-5c2a-4e89-805c-d3b8b2e63131.png"));
                break;
            default:
                break;
        }

        page.setPageItemList(new ArrayList<>());
        page.getPageItemList().add(new PageItem(PageAsse.Navigator.getCode(), null));
        page.getPageItemList().add(new PageItem(PageAsse.FocusPhotos.getCode(), null));
        if (menu != null) {
            page.getPageItemList().add(new PageItem(PageAsse.Menu.getCode(), null));
        }

        exPageItemList.add(fp);
        if (menu != null) {
            exPageItemList.add(menu);
        }

        page.getPageItemList().add(new PageItem(PageAsse.Tuan_Seckill.getCode(), null));
        TuanSeckillPageItem tuanSeckillPageItem = new TuanSeckillPageItem();
        tuanSeckillPageItem.setMallID(mallID);
        tuanSeckillPageItem.setPlatForm(platForm.getCode());
        exPageItemList.add(tuanSeckillPageItem);

        page.getPageItemList().add(new PageItem(PageAsse.Merchant_List.getCode(), null));
        MerchantPageItem merchantPageItem = new MerchantPageItem();
        merchantPageItem.setMallID(mallID);
        merchantPageItem.setPlatForm(platForm.getCode());
        exPageItemList.add(merchantPageItem);

        page.getPageItemList().add(new PageItem(PageAsse.GoodsFlow.getCode(), null));
        FlowPageItem flowPageItem = new FlowPageItem();
        flowPageItem.setPageAsse(PageAsse.GoodsFlow.getCode());
        flowPageItem.setMallID(mallID);
        flowPageItem.setPlatForm(platForm.getCode());
        flowPageItem.setAttributes(new ArrayList<>());
        flowPageItem.getAttributes().add(new Attribute("margin-top", "0px"));
        flowPageItem.setProductDisplayStyle(2);
        flowPageItem.setProductDataSource(2);
        flowPageItem.setProductShowType(3);
        exPageItemList.add(flowPageItem);

        page.getPageItemList().add(new PageItem(PageAsse.GoodsFlow.getCode(), null));
        FlowPageItem flowPageItem1 = new FlowPageItem();
        flowPageItem1.setPageAsse(PageAsse.GoodsFlow.getCode());
        flowPageItem1.setMallID(mallID);
        flowPageItem1.setPlatForm(platForm.getCode());
        flowPageItem1.setAttributes(new ArrayList<>());
        flowPageItem1.getAttributes().add(new Attribute("margin-top", "0px"));
        flowPageItem1.setProductDisplayStyle(2);
        flowPageItem1.setProductDataSource(2);
        flowPageItem1.setProductShowType(3);
        exPageItemList.add(flowPageItem1);

        page.getPageItemList().add(new PageItem(PageAsse.BottomMenu.getCode(), null));
        BottomMenu bottomMenu = new BottomMenu();
        bottomMenu.setPageAsse(PageAsse.BottomMenu.getCode());
        bottomMenu.setMallID(mallID);
        bottomMenu.setPlatForm(platForm.getCode());
        bottomMenu.setItemList(new ArrayList<>());
        bottomMenu.getItemList().add(createBottomMenuItem("首页", "sp_mall/68/t9/sf/47-3000-4b9b-b577-6b242d1ee159.png", 40, 40));
        bottomMenu.getItemList().add(createBottomMenuItem("分类", "sp_mall/6a/te/s3/66-0725-4c09-a446-36aa068056dc.png", 40, 40));
        bottomMenu.getItemList().add(createBottomMenuItem("购物车", "sp_mall/69/ta/sb/0e-9397-4861-923a-123424a4aedb.png", 40, 40));
        bottomMenu.getItemList().add(createBottomMenuItem("我的订单", "sp_mall/69/t4/se/53-6e6e-4e95-89f7-06089b372264.png", 40, 40));
        bottomMenu.getItemList().add(createBottomMenuItem("个人中心", "sp_mall/61/ta/s4/70-eaae-498c-9cf8-54553dc66d2e.png", 40, 40));
        page.setBottomMenu(bottomMenu);

        VPageDraftV2 vPage = new VPageDraftV2(page, exPageItemList, mallID, 0L, "");

        Map<String, Object> result = new HashMap<>();
        result.put("VPage", vPage);
        result.put("ResList", resList);

        return result;
    }

    private BottomMenu createBottomMenuItem(String name, String photo, int width, int height) {
        BottomMenu item = new BottomMenu();
        item.setName(name);
        item.setPhoto(photo);
        item.setPhotoWidth(width);
        item.setPhotoHeight(height);
        return item;
    }
}