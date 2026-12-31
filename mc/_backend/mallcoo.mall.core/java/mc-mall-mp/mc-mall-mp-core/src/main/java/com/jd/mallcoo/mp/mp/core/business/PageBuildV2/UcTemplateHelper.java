package com.jd.mallcoo.mp.mp.core.business.PageBuildV2;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.MenuItem;

import com.jd.mallcoo.mp.common.enums.common.CmsType;
import com.jd.mallcoo.mp.common.enums.common.MSysfunctionList;
import com.jd.mallcoo.mp.common.enums.common.SysfuncOptionType;
import com.jd.mallcoo.mp.common.enums.pagebuild.IndexMenuStyle;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageTemplateStyle;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageType;
import com.jd.mallcoo.mp.common.enums.common.PlatForm;
import com.jd.mallcoo.mp.common.enums.pagebuild.UserInfoButtonType;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel.VPageDraftV2;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.*;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPageDraft;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

@Component
public class UcTemplateHelper {

    public Object getUcTemplateData(long mallID, PageTemplateStyle templateStyle, PlatForm platForm) {
        List<SysfunctionRes> resList = new ArrayList<>();
        List<IPageItem> exPageItemList = new ArrayList<>();

        IndexPageDraft page = new IndexPageDraft();
        page.setMallID(mallID);
        page.setPlatForm(PlatForm.WeiXin.getCode());
        page.setPageType(PageType.UCPage.getCode());
        page.setPageSettingName("默认配置");
        page.setPageTemplateStyle(templateStyle.getCode());

        int userInfoStyle = 0;
        int userCardStyle = 0;
        String userInfoBgPhoto = "";
        String defBgPhoto = "sp_mall/c1/6f/f1/5b-0466-4030-893b-a19b3f56690f.png";
        boolean cardBg = false;
        String fontColor = null;

        switch (templateStyle) {
            case Uc1:
                userInfoStyle = 1;
                userCardStyle = 1;
                break;
            case Uc2:
                userInfoStyle = 2;
                userInfoBgPhoto = defBgPhoto;
                userCardStyle = 1;
                break;
            case Uc3:
                userInfoStyle = 1;
                userInfoBgPhoto = defBgPhoto;
                fontColor = "#FFFFFF";
                userCardStyle = 2;
                break;
            case Uc4:
                userInfoStyle = 1;
                userInfoBgPhoto = defBgPhoto;
                cardBg = true;
                userCardStyle = 2;
                break;
            case Uc5:
                userInfoStyle = 5;
                fontColor = "rgba(255,255,254,1)";
                defBgPhoto = "sp_mall/6d/g5/63/14-7120-407a-a17b-7fd2cc16c332.png";
                userInfoBgPhoto = defBgPhoto;
                cardBg = false;
                break;
            case UcThirdIndex:
                VPageDraftV2 vPage = new VPageDraftV2(page, exPageItemList, mallID, 0L, "");
                Map<String, Object> thirdResult = new HashMap<>();
                thirdResult.put("VPage", vPage);
                thirdResult.put("ResList", resList);
                return thirdResult;
            default:
                return null;
        }

        UserInfoPageItem userInfo = new UserInfoPageItem();
        userInfo.setUserInfoStyle(userInfoStyle);
        userInfo.setUserInfoBgPhoto(userInfoBgPhoto);
        userInfo.setHasCardBg(cardBg);
        userInfo.setFontColor(fontColor);

        if (templateStyle == PageTemplateStyle.Uc5) {
            userInfo = buildUc5UserInfo(userInfo);
        } else {
            userInfo.setButtonList(getUserInfoButtonsDef());
        }
        page.setUserInfo(userInfo);

        if (templateStyle != PageTemplateStyle.Uc5) {
            UserCardPageItem userCard = new UserCardPageItem();
            userCard.setUserCardStyle(userCardStyle);
            page.setUserCard(userCard);
        }

        IndexMenuDraft menu1 = new IndexMenuDraft();
        menu1.setIndexMenuStyle(IndexMenuStyle.TwoLevel_LeftRight.getCode());
        menu1.setName("会员中心");
        menu1.setPhoto("sp_mall/e3/ff/8d/f0-d6a4-47c9-a5bf-f5beb662cb3a.png");
        menu1.setMenuItemList(new ArrayList<>());
        menu1.getMenuItemList().add(new MenuItem("积分查询", "", "个人中心>积分查询"));
        menu1.getMenuItemList().add(new MenuItem("会员权益", "", "个人中心>会员权益"));
        menu1.getMenuItemList().add(new MenuItem("意见反馈", "", "意见反馈"));

        IndexMenuDraft menu2 = new IndexMenuDraft();
        menu2.setIndexMenuStyle(IndexMenuStyle.TwoLevel_LeftRight.getCode());
        menu2.setName("我的卡券");
        menu2.setPhoto("sp_mall/4e/d2/8b/db-e2ba-450c-bf78-2956c95c0220.png");
        menu2.setMenuItemList(new ArrayList<>());
        menu2.getMenuItemList().add(new MenuItem("我的券包", "", "个人中心>我的券包"));

        IndexMenuDraft menu3 = new IndexMenuDraft();
        menu3.setIndexMenuStyle(IndexMenuStyle.OneLevel_NRows.getCode());
        menu3.setName("");
        menu3.setMenuItemList(new ArrayList<>());
        menu3.getMenuItemList().add(new MenuItem("我的收藏", "sp_mall/69/q7/g1/3c-b07c-46a5-8972-9b1abd8604b8.png", ""));
        menu3.getMenuItemList().add(new MenuItem("停车缴费", "sp_mall/6b/q1/gc/34-83dd-4cec-a131-af8a9c175c54.png", ""));
        menu3.getMenuItemList().add(new MenuItem("我的团购", "sp_mall/61/q7/ga/77-ba13-44a8-90fe-4ea488b2cc45.png", ""));
        menu3.getMenuItemList().add(new MenuItem("报名活动", "sp_mall/61/q1/g6/eb-da2c-41bd-b69e-9dc6138158bb.png", ""));
        menu3.getMenuItemList().add(new MenuItem("优惠订单", "sp_mall/60/qf/ga/26-d95a-4ec8-8b76-b66a20743ae3.png", ""));
        menu3.getMenuItemList().add(new MenuItem("积分换礼", "sp_mall/6c/qe/g4/65-0b38-4730-8833-0e3a3e667431.png", ""));

        page.setPageItemList(new ArrayList<>());
        page.getPageItemList().add(new PageItem(PageAsse.UC_UserInfo.getCode(), null));
        exPageItemList.add(page.getUserInfo());

        if (templateStyle != PageTemplateStyle.Uc5) {
            resList = getUcResList(mallID);
            page.getPageItemList().add(new PageItem(PageAsse.UC_UserCard.getCode(), null));
            exPageItemList.add(page.getUserCard());
            page.getPageItemList().add(new PageItem(PageAsse.Menu.getCode(), null));
            exPageItemList.add(menu1);
            page.getPageItemList().add(new PageItem(PageAsse.Menu.getCode(), null));
            exPageItemList.add(menu2);
        } else {
            page.getPageItemList().add(new PageItem(PageAsse.Menu.getCode(), null));
            exPageItemList.add(menu3);
        }

        for (IPageItem pageItem : exPageItemList) {
            if (pageItem instanceof BasePageItem) {
                BasePageItem basePageItem = (BasePageItem) pageItem;
                basePageItem.setMallID(mallID);
                basePageItem.setPlatForm(platForm.getCode());
                basePageItem.setPageType(PageType.UCPage.getCode());
            }
        }

        VPageDraftV2 vPage = new VPageDraftV2(page, exPageItemList, mallID, 0L, "");
        Map<String, Object> result = new HashMap<>();
        result.put("VPage", vPage);
        result.put("ResList", resList);

        return result;
    }

    private UserInfoPageItem buildUc5UserInfo(UserInfoPageItem userInfo) {
        List<UserInfoButton> buttonList = new ArrayList<>();
        buttonList.add(new UserInfoButton(UserInfoButtonType.FavorShop.getCode(), true));
        buttonList.add(new UserInfoButton(UserInfoButtonType.Message.getCode(), true));
        buttonList.add(new UserInfoButton(UserInfoButtonType.CheckIn.getCode(), true));
        buttonList.add(new UserInfoButton(UserInfoButtonType.Integral.getCode(), true));
        userInfo.setButtonList(buttonList);

        userInfo.setSubFontColor("rgba(255,255,255,1)");
        userInfo.setSetUpIcon("sp_mall/6e/ga/63/d1-2ede-42b4-8c72-c977d9f82760.png");
        userInfo.setCardIcon("sp_mall/6a/g5/65/b0-7cd8-4f59-be23-8c22e50b28e2.png");
        userInfo.setIsSeniorMember(true);

        PaidMemberInfo seniorMember = new PaidMemberInfo();
        seniorMember.setBgPhoto("sp_mall/67/gd/66/52-4e88-4a41-aa4f-9f18fb7b10d7.png");
        seniorMember.setBgColor("");
        seniorMember.setLeftIcon("sp_mall/65/gd/65/4a-bc45-40c7-85e7-bcf90267ccf5.png?w=60&amp;h=50");
        seniorMember.setContent(new ArrayList<>());

        TitleContent titleContent1 = new TitleContent();
        titleContent1.setTitle("加入超级会员");
        titleContent1.setSubTitle("每月领100元优惠券，每年约省1200元");
        List<Attribute> attributes1 = new ArrayList<>();
        attributes1.add(new Attribute("font-size", "16px"));
        attributes1.add(new Attribute("color", "#ffffff"));
        attributes1.add(new Attribute("text-align", "left"));
        titleContent1.setAttributes(attributes1);
        List<Attribute> subAttributes1 = new ArrayList<>();
        subAttributes1.add(new Attribute("font-size", "12px"));
        subAttributes1.add(new Attribute("color", "#919191"));
        subAttributes1.add(new Attribute("text-align", "left"));
        titleContent1.setSubAttributes(subAttributes1);
        titleContent1.setIcon("sp_mall/62/g2/64/06-3cc2-44f7-aa27-8d301011f291.png?w=158&amp;h=50");
        titleContent1.setLinkType(1);
        seniorMember.getContent().add(titleContent1);

        TitleContent titleContent2 = new TitleContent();
        titleContent2.setTitle("尊敬的超级会员");
        titleContent2.setSubTitle("花小积分兑大权益");
        List<Attribute> attributes2 = new ArrayList<>();
        attributes2.add(new Attribute("font-size", "16px"));
        attributes2.add(new Attribute("color", "#ffffff"));
        attributes2.add(new Attribute("text-align", "left"));
        titleContent2.setAttributes(attributes2);
        List<Attribute> subAttributes2 = new ArrayList<>();
        subAttributes2.add(new Attribute("font-size", "12px"));
        subAttributes2.add(new Attribute("color", "#919191"));
        subAttributes2.add(new Attribute("text-align", "left"));
        titleContent2.setSubAttributes(subAttributes2);
        titleContent2.setIcon("sp_mall/6b/ge/6d/01-253e-4c56-bbc4-22303ed7be0d.png?w=158&amp;h=50");
        titleContent2.setLinkType(1);
        seniorMember.getContent().add(titleContent2);

        userInfo.setSeniorMember(seniorMember);
        return userInfo;
    }

    private List<UserInfoButton> getUserInfoButtonsDef() {
        List<UserInfoButton> btnList = new ArrayList<>();
        btnList.add(new UserInfoButton(UserInfoButtonType.FavorShop.getCode(), true));
        btnList.add(new UserInfoButton(UserInfoButtonType.Message.getCode(), true));
        btnList.add(new UserInfoButton(UserInfoButtonType.CheckIn.getCode(), true));
        return btnList;
    }

    private List<SysfunctionRes> getUcResList(long mallID) {
        List<SysfunctionRes> resList = new ArrayList<>();

        SysfunctionRes res1 = new SysfunctionRes();
        res1.setMallID(mallID);
        res1.setCmsType(CmsType.Sysfunc.getCode());
        res1.setOptionType(SysfuncOptionType.Url.getCode());
        res1.setOptionLevel1(MSysfunctionList.UserCenter.getCode());
        res1.setOptionLevel2(MSysfunctionList.BonusSearch.getCode());
        res1.setResDesc("个人中心>积分查询");
        resList.add(res1);

        SysfunctionRes res2 = new SysfunctionRes();
        res2.setMallID(mallID);
        res2.setCmsType(CmsType.Sysfunc.getCode());
        res2.setOptionType(SysfuncOptionType.Url.getCode());
        res2.setOptionLevel1(MSysfunctionList.UserCenter.getCode());
        res2.setOptionLevel2(MSysfunctionList.MemberBenefits.getCode());
        res2.setResDesc("个人中心>会员权益");
        resList.add(res2);

        SysfunctionRes res3 = new SysfunctionRes();
        res3.setMallID(mallID);
        res3.setCmsType(CmsType.Sysfunc.getCode());
        res3.setOptionType(SysfuncOptionType.Url.getCode());
        res3.setOptionLevel1(MSysfunctionList.Application.getCode());
        res3.setOptionLevel2(MSysfunctionList.Feedback.getCode());
        res3.setResDesc("意见反馈");
        resList.add(res3);

        SysfunctionRes res4 = new SysfunctionRes();
        res4.setMallID(mallID);
        res4.setCmsType(CmsType.Sysfunc.getCode());
        res4.setOptionType(SysfuncOptionType.Url.getCode());
        res4.setOptionLevel1(MSysfunctionList.UserCenter.getCode());
        res4.setOptionLevel2(MSysfunctionList.CouponIndex.getCode());
        res4.setResDesc("个人中心>我的券包");
        resList.add(res4);

        return resList;
    }
}