package com.jd.mallcoo.mp.mp.core.business;

import com.jd.mallcoo.mp.common.client.mall.dto.response.SysfunctionModel;
import com.jd.mallcoo.mp.common.enums.CodeEnum;
import com.jd.mallcoo.mp.common.enums.common.MSysfunctionList;
import com.jd.mallcoo.mp.common.enums.common.SysfuncOptionType;
import com.jd.mallcoo.mp.mp.core.config.WebConfig;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.mp.contract.dto.SysFuncOptionVM;
import com.jd.mallcoo.mp.mp.contract.request.GetSysfunctionUrlRequest;
import com.jd.mallcoo.mp.mp.contract.request.GetSysfunctionUrlListRequest;
import com.jd.mallcoo.mp.mp.contract.response.GetSysfunctionUrlResponse;
import com.jd.mallcoo.mp.mp.contract.response.GetSysfunctionUrlListResponse;
import org.springframework.stereotype.Component;
import org.springframework.util.StringUtils;

import java.net.URLEncoder;
import java.nio.charset.StandardCharsets;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

@Component
public class SysfuncUrlHelper {

    public GetSysfunctionUrlResponse getSysfunctionUrl(SysfunctionRes entity, Long mallID) {
        GetSysfunctionUrlResponse res = new GetSysfunctionUrlResponse();
        res.setData(new SysfunctionModel());

        try {
            if (entity == null) {
                res.setCode(CodeEnum.FAIL.getCode());
                res.setMessage("找不到系统功能资源");
                return res;
            }

            res.getData().setSysfunctionResID(entity.getId());

            if (entity.getCmsType() != null && entity.getCmsType() == 2) {
                res.getData().setUrl(entity.getUrl());
                return res;
            }

            if (entity.getCmsType() != null && entity.getCmsType() == 3) {
                res.getData().setUrl(getMiniprogramUrl(entity));
                return res;
            }

            Integer optionType = entity.getOptionType();
            if (optionType != null && (optionType == 1 || optionType == 2 || optionType == 4 || optionType == 5 || optionType == 6)) {
                SysfuncOptionType optType = fromCode(SysfuncOptionType.class, optionType);
                MSysfunctionList level1 = fromCode(MSysfunctionList.class, entity.getOptionLevel1());
                MSysfunctionList level2 = fromCode(MSysfunctionList.class, entity.getOptionLevel2());
                
                res.getData().setUrl(getSysFuncURL(
                    entity.getMallID(), optType, level1, level2,
                    entity.getCategoryID(), entity.getSubCategoryID(), entity.getRefID()));
            } else if (optionType != null && optionType == 3) {
                res.getData().setJsEvent(entity.getJsEvent());
            } else {
                res.setCode(CodeEnum.FAIL.getCode());
                res.setMessage("无效的系统功能类型");
                return res;
            }

            if (entity.getOptionLevel1() != null) {
                res.getData().setTarOption(entity.getOptionLevel1());
            }
            if (entity.getOptionLevel2() != null) {
                res.getData().setTarOption(entity.getOptionLevel2());
            }

            if (res.getData() == null || (!StringUtils.hasText(res.getData().getUrl()) && res.getData().getJsEvent() == null)) {
                res.setCode(CodeEnum.FAIL.getCode());
                res.setMessage("解析url失败");
            }
        } catch (Exception ex) {
            res.setCode(CodeEnum.FAIL.getCode());
            res.setMessage("异常：" + ex.getMessage());
        }

        return res;
    }

    public GetSysfunctionUrlListResponse getSysfunctionUrlList(GetSysfunctionUrlListRequest request) {
        GetSysfunctionUrlListResponse res = new GetSysfunctionUrlListResponse();
        res.setData(new ArrayList<>());

        try {
            if (request.getSysfunctionResIDList() != null) {
                for (Long itemResID : request.getSysfunctionResIDList()) {
                    GetSysfunctionUrlRequest itemRequest = new GetSysfunctionUrlRequest();
                    itemRequest.setMallID(request.getMallID());
                    itemRequest.setSysfunctionResID(itemResID);

                    SysfunctionModel model = new SysfunctionModel();
                    model.setSysfunctionResID(itemResID);
                    res.getData().add(model);
                }
            }
        } catch (Exception ex) {
            res.setCode(CodeEnum.FAIL.getCode());
            res.setMessage("异常：" + ex.getMessage());
        }

        return res;
    }

    private String getSysFuncURL(Long mallID, SysfuncOptionType optionType,
                                  MSysfunctionList optionLevel1, MSysfunctionList optionLevel2,
                                  Long categoryID, Long subCategoryID, Long refID) {
        String url = "";
        String siteDomain = "";
        String urlFormat = "";

        SysFuncOptionVM tarSysFuncOptionVM = new SysFuncOptionVM();
        List<SysFuncOptionVM> optionList = getSysFuncOptionList();
        
        final MSysfunctionList level1 = optionLevel1;
        List<SysFuncOptionVM> optionList1 = optionList.stream()
            .filter(t -> t.getMSysfunction() != null && fromCode(MSysfunctionList.class, t.getMSysfunction()) == level1)
            .collect(Collectors.toList());
        
        if (optionList1 == null || optionList1.isEmpty()) {
            return url;
        }

        if (optionLevel2 == null) {
            tarSysFuncOptionVM = optionList1.get(0);
        } else {
            if (optionList1.get(0).getChildrenList() != null) {
                final MSysfunctionList level2 = optionLevel2;
                List<SysFuncOptionVM> optionList2 = optionList1.get(0).getChildrenList().stream()
                    .filter(t -> t.getMSysfunction() != null && fromCode(MSysfunctionList.class, t.getMSysfunction()) == level2)
                    .collect(Collectors.toList());
                if (optionList2 != null && !optionList2.isEmpty()) {
                    tarSysFuncOptionVM = optionList2.get(0);
                }
            }
        }

        urlFormat = tarSysFuncOptionVM.getUrl();
        if (!StringUtils.hasText(urlFormat)) {
            return url;
        }
        siteDomain = getDomain(tarSysFuncOptionVM.getSite());

        if (optionType == null) {
            return url;
        }

        switch (optionType) {
            case Label:
            case Url:
                url = siteDomain + urlFormat.replace("{mallID}", mallID.toString());
                break;
            case Category:
                url = siteDomain + urlFormat.replace("{mallID}", mallID.toString())
                    .replace("{cateID}", categoryID != null ? categoryID.toString() : "-1")
                    .replace("{subCateID}", "-1");
                break;
            case SubCategory:
                url = siteDomain + urlFormat.replace("{mallID}", mallID.toString())
                    .replace("{cateID}", categoryID != null ? categoryID.toString() : "-1")
                    .replace("{subCateID}", subCategoryID != null ? subCategoryID.toString() : "-1");
                break;
            case Detail:
                url = siteDomain + urlFormat.replace("{mallID}", mallID.toString())
                    .replace("{refID}", refID != null ? refID.toString() : "0");
                break;
            default:
                break;
        }

        return url;
    }

    public String getDomain(Integer site) {
        if (site == null) {
            return "";
        }
        String domain = "";
        switch (site) {
            case 1:
                domain = WebConfig.getSiteDomainSPLapp();
                break;
            case 2:
                domain = WebConfig.getSiteDomainUserCenter();
                break;
            case 3:
                domain = WebConfig.getSiteDomainSPLappTuan();
                break;
            case 4:
                domain = WebConfig.getSiteDomainPark();
                break;
            case 5:
                domain = WebConfig.getSiteDomainSPLappMovie();
                break;
            case 6:
                domain = WebConfig.getSiteDomainSPLuckDraw();
                break;
            case 7:
                domain = WebConfig.getSiteDomainLappContent();
                break;
            default:
                break;
        }
        return domain;
    }

    public List<SysFuncOptionVM> getSysFuncOptionList() {
        List<SysFuncOptionVM> optionList = new ArrayList<>();
        
        addSysFuncOption(optionList, MSysfunctionList.Movie, "电影", 
            buildChildrenList(
                createOptionVM(MSysfunctionList.CinemaList, "影院列表", "/{mallID}/Movie/CinemaList", 1),
                createOptionVM(MSysfunctionList.CinemaDetail, "影院详情", "/{mallID}/Movie/CinemaDetail?cinemaID={refID}", 1)
            ));
        
        addSysFuncOption(optionList, MSysfunctionList.MallGroupon, "团购",
            buildChildrenList(
                createOptionVM(MSysfunctionList.MallGrouponList, "团购列表", "/{mallID}/Tuan/List", 1),
                createOptionVM(MSysfunctionList.MallGrouponCategory, "团购分类", "/{mallID}/Tuan/List?categoryID={cateID}&subCategoryID={subCateID}", 1),
                createOptionVM(MSysfunctionList.MallGrouponDetail, "团购详情", "/{mallID}/Tuan/Detail?grouponID={refID}", 1)
            ));
        
        addSysFuncOption(optionList, MSysfunctionList.Promotion, "优惠",
            buildChildrenList(
                createOptionVM(MSysfunctionList.PromotionList, "优惠列表", "/{mallID}/Promotion/List", 1),
                createOptionVM(MSysfunctionList.PromotionCategory, "优惠分类", "/{mallID}/Promotion/List?categoryID={cateID}&subCategoryID={subCateID}", 1),
                createOptionVM(MSysfunctionList.PromotionDetail, "优惠详情", "/{mallID}/Promotion/Detail?promotionID={refID}", 1)
            ));
        
        addSysFuncOption(optionList, MSysfunctionList.Activity, "活动",
            buildChildrenList(
                createOptionVM(MSysfunctionList.ActivityList, "活动列表", "/{mallID}/Activity/List", 1),
                createOptionVM(MSysfunctionList.ActivityCategory, "活动分类", "/{mallID}/Activity/List?categoryID={cateID}&subCategoryID={subCateID}", 1),
                createOptionVM(MSysfunctionList.ActivityDetail, "活动详情", "/{mallID}/Activity/Detail?activityID={refID}", 1)
            ));
        
        addSysFuncOption(optionList, MSysfunctionList.Shop, "商户",
            buildChildrenList(
                createOptionVM(MSysfunctionList.ShopList, "商户列表", "/{mallID}/Shop/List", 1),
                createOptionVM(MSysfunctionList.ShopDetail, "商户详情", "/{mallID}/Shop/Detail?shopID={refID}", 1)
            ));
        
        addSysFuncOption(optionList, MSysfunctionList.Food, "美食",
            buildChildrenList(
                createOptionVM(MSysfunctionList.FoodList, "美食列表", "/{mallID}/Food/List", 1)
            ));
        
        addSysFuncOption(optionList, MSysfunctionList.Integral, "积分",
            buildChildrenList(
                createOptionVM(MSysfunctionList.SelfIntegral, "自动积分", "/{mallID}/Integral/Self", 2),
                createOptionVM(MSysfunctionList.BonusSearch, "积分查询", "/{mallID}/Point/List", 2)
            ));
        
        addSysFuncOption(optionList, MSysfunctionList.Park, "停车场",
            buildChildrenList(
                createOptionVM(MSysfunctionList.ParkList, "停车场首页", "/{mallID}/Park/List", 4),
                createOptionVM(MSysfunctionList.ParkOrderList, "停车缴费记录", "/{mallID}/Park/Order/List", 4)
            ));
        
        addSysFuncOption(optionList, MSysfunctionList.Application, "应用功能",
            buildChildrenList(
                createOptionVM(MSysfunctionList.ScanQRCode, "扫一扫", "/{mallID}/Scan/Index", 1),
                createOptionVM(MSysfunctionList.Checkin, "签到", "/{mallID}/Checkin/Detail", 2),
                createOptionVM(MSysfunctionList.Wait, "敬请期待", "/{mallID}/Other/Comingsoon", 1),
                createOptionVM(MSysfunctionList.Feedback, "意见反馈", "/{mallID}/Feedback/List", 1),
                createOptionVM(MSysfunctionList.MyQueue, "我的排号", "/{mallID}/Food/RankList", 1)
            ));
        
        addSysFuncOption(optionList, MSysfunctionList.Notice, "消息中心", null);
        
        addSysFuncOption(optionList, MSysfunctionList.UserCenter, "个人中心",
            buildChildrenList(
                createOptionVM(MSysfunctionList.UserCenterIndex, "会员首页", "/{mallID}/Center", 2),
                createOptionVM(MSysfunctionList.CouponIndex, "我的券包", "/{mallID}/Coupon/Index", 1),
                createOptionVM(MSysfunctionList.MemberBenefits, "会员权益", "/{mallID}/Right/Privilege", 2)
            ));
        
        addSysFuncOption(optionList, MSysfunctionList.Gift, "积分换礼",
            buildChildrenList(
                createOptionVM(MSysfunctionList.GiftList, "礼品列表", "/{mallID}/Gift/List", 1),
                createOptionVM(MSysfunctionList.GiftCategory, "礼品分类", "/{mallID}/Gift/List?categoryID={cateID}", 1),
                createOptionVM(MSysfunctionList.GiftDetail, "礼品详情", "/{mallID}/Gift/Detail?giftID={refID}", 1)
            ));
        
        addSysFuncOption(optionList, MSysfunctionList.MallcooPay, "买单",
            buildChildrenList(
                createOptionVM(MSysfunctionList.MallcooPayDetail, "买单详情", "/{mallID}/Pay/Detail", 1)
            ));
        
        return optionList;
    }

    private void addSysFuncOption(List<SysFuncOptionVM> list, MSysfunctionList msysfunction, String name, List<SysFuncOptionVM> children) {
        SysFuncOptionVM vm = new SysFuncOptionVM();
        vm.setMSysfunction(msysfunction.getCode());
        vm.setName(name);
        vm.setChildrenList(children);
        list.add(vm);
    }

    private List<SysFuncOptionVM> buildChildrenList(SysFuncOptionVM... items) {
        List<SysFuncOptionVM> list = new ArrayList<>();
        for (SysFuncOptionVM item : items) {
            if (item != null) {
                list.add(item);
            }
        }
        return list.isEmpty() ? null : list;
    }

    private SysFuncOptionVM createOptionVM(MSysfunctionList msysfunction, String name, String url, Integer site) {
        SysFuncOptionVM vm = new SysFuncOptionVM();
        vm.setMSysfunction(msysfunction.getCode());
        vm.setName(name);
        vm.setUrl(url);
        vm.setSite(site);
        return vm;
    }

    public String getMiniprogramUrl(SysfunctionRes res) {
        String envFlag = WebConfig.getEnvironmentDomainFlag();
        Long mallId = res.getMallID();
        String appid = res.getMiniprogram() != null ? res.getMiniprogram().getAppID() : "";
        String path = "";
        String extraData = "";

        try {
            if (res.getMiniprogram() != null && StringUtils.hasText(res.getMiniprogram().getPath())) {
                path = URLEncoder.encode(res.getMiniprogram().getPath(), StandardCharsets.UTF_8);
            }
            if (res.getMiniprogram() != null && StringUtils.hasText(res.getMiniprogram().getExtraData())) {
                extraData = URLEncoder.encode(res.getMiniprogram().getExtraData(), StandardCharsets.UTF_8);
            }
        } catch (Exception e) {
        }

        return String.format("http://m%s.mallcoo.cn/a/liteapp/%d/navigateToMiniProgram?appId=%s&path=%s&params=%s",
            envFlag, mallId, appid, path, extraData);
    }

    public String getMallcooPayUrl() {
        String envFlag = WebConfig.getEnvironmentDomainFlag();
        return String.format("https://m%s.mallcoo.cn/a/mallcoopay/", envFlag);
    }

    private <T extends Enum<T> & com.jd.mallcoo.mp.common.enums.CommonEnum> T fromCode(Class<T> enumClass, Integer code) {
        if (code == null) {
            return null;
        }
        for (T e : enumClass.getEnumConstants()) {
            if (e.getCode() == code) {
                return e;
            }
        }
        return null;
    }
}