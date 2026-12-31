package com.jd.mallcoo.mp.mp.core.business;

import com.jd.mallcoo.mp.common.client.gift.GiftClient;
import com.jd.mallcoo.mp.common.client.gift.dto.request.GiftCategoryRequest;
import com.jd.mallcoo.mp.common.client.gift.dto.response.GiftCategoryModel;
import com.jd.mallcoo.mp.common.client.gift.dto.response.GiftCategoryResponse;
import com.jd.mallcoo.mp.common.client.shopping.ShoppingClient;
import com.jd.mallcoo.mp.common.client.shoppingmall.dto.request.GetCategoryChosenRequest;
import com.jd.mallcoo.mp.common.client.shoppingmall.dto.response.CategoryChosenModel;
import com.jd.mallcoo.mp.common.client.tuan.TuanClient;
import com.jd.mallcoo.mp.common.client.tuan.dto.request.GetCategorysRequest;
import com.jd.mallcoo.mp.common.client.tuan.dto.response.CategoryModel;
import com.jd.mallcoo.mp.common.client.mall.dto.response.SysfunctionModel;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.mp.common.enums.ActivityType;
import com.jd.mallcoo.mp.common.enums.common.MSysfunctionList;
import com.jd.mallcoo.mp.common.enums.promotion.PromotionUsedForType;
import com.jd.mallcoo.mp.mp.core.config.WebConfig;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.SysfunctionResRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.PromotionCategoryRepo;
import com.jd.mallcoo.mp.pojo.entity.pqrcode.PQRLocation;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;
import com.jd.mallcoo.mp.mp.contract.dto.SysfuncCategoryVM;
import com.jd.mallcoo.mp.mp.contract.dto.SysFuncOptionVM;
import com.jd.mallcoo.mp.mp.contract.request.GetSysfunctionUrlRequest;
import com.jd.mallcoo.mp.mp.contract.request.GetSysfunctionUrlListRequest;
import com.jd.mallcoo.mp.mp.contract.response.GetSysfunctionUrlResponse;
import com.jd.mallcoo.mp.mp.contract.response.GetSysfunctionUrlListResponse;
import com.jd.mallcoo.mp.pojo.entity.picks.ItemActivityInfo;
import com.jd.mallcoo.mp.pojo.entity.picks.TempleteActivity;
import com.jd.mallcoo.mp.pojo.entity.promotion.PromotionCategory;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;

@Service
public class SysfuncBusiness {

    @Autowired
    private SysfunctionResRepo sysfunctionResRepo;

    @Autowired
    private PromotionCategoryRepo promotionCategoryRepo;

    @Autowired
    private SysfuncUrlHelper sysfuncUrlHelper;

    @Autowired
    private SysfuncResHelper sysfuncResHelper;

    @Autowired
    private SysfuncFixHelper sysfuncFixHelper;

    @Autowired
    private GiftClient giftClient;

    @Autowired
    private TuanClient tuanClient;

    @Autowired
    private ShoppingClient shoppingClient;

    public GetSysfunctionUrlResponse getSysfunctionUrl(GetSysfunctionUrlRequest request, PQRLocation pqrLocation) {
        GetSysfunctionUrlResponse res = new GetSysfunctionUrlResponse();
        res.setData(new SysfunctionModel());
        res.getData().setSysfunctionResID(request.getSysfunctionResID());

        try {
            SysfunctionRes entity = null;
            if (request.getSysfunctionResID() > 0) {
                entity = sysfunctionResRepo.findById(request.getSysfunctionResID());
            }
            if (entity == null) {
                res.setCode(1);
                res.setMessage("找不到系统功能资源");
                return res;
            }
            return sysfuncUrlHelper.getSysfunctionUrl(entity, request.getMallID());
        } catch (Exception ex) {
            res.setCode(1);
            res.setMessage("异常：" + ex.getMessage());
        }

        return res;
    }

    public GetSysfunctionUrlListResponse getSysfunctionUrlList(GetSysfunctionUrlListRequest request) {
        return sysfuncUrlHelper.getSysfunctionUrlList(request);
    }

    public String getSysFuncURL(Long mallID, ActivityType activityType) {
        String url = "";
        if (activityType == null) {
            return url;
        }

        switch (activityType) {
            case Wait:
                url = WebConfig.getSiteDomainSPLapp() + mallID + "/Other/Comingsoon";
                break;
            case Feedback:
                url = WebConfig.getSiteDomainSPLapp() + mallID + "/Feedback/List";
                break;
            case CouponPack:
                url = WebConfig.getSiteDomainSPLapp() + mallID + "/Coupon/Index";
                break;
            case MyQueue:
                url = WebConfig.getSiteDomainSPLapp() + mallID + "/Food/RankList";
                break;
            case Mine:
                url = WebConfig.getSiteDomainUserCenter() + mallID + "/Center";
                break;
            case BonusSearch:
                url = WebConfig.getSiteDomainUserCenter() + mallID + "/Point/List";
                break;
            case MemberBenefits:
                url = WebConfig.getSiteDomainUserCenter() + mallID + "/Right/Privilege";
                break;
            case CheckIn:
                url = WebConfig.getSiteDomainUserCenter() + mallID + "/Checkin/Detail";
                break;
            case Notice:
                url = WebConfig.getSiteDomainUserCenter() + mallID + "/Notice/List";
                break;
            case SelfIntegral:
                url = WebConfig.getSiteDomainUserCenter() + mallID + "/SelfIntegral";
                break;
            case Park:
                url = WebConfig.getSiteDomainPark() + mallID + "/Park/List";
                break;
            case ParkOrder:
                url = WebConfig.getSiteDomainPark() + mallID + "/Order/List";
                break;
            case MallGroupon:
                url = WebConfig.getSiteDomainSPLappTuan() + mallID + "/Order/Index";
                break;
            case MovieOrder:
                url = WebConfig.getSiteDomainSPLappMovie() + mallID + "/Order/List";
                break;
            default:
                break;
        }

        return url;
    }

    public List<SysfuncCategoryVM> getSysfuncCategoryList(Long mallID, MSysfunctionList parentMsysfunction) {
        List<SysfuncCategoryVM> categoryList = new ArrayList<>();

        if (parentMsysfunction == null) {
            return categoryList;
        }

        switch (parentMsysfunction) {
            case ActivityCategory:
                List<PromotionCategory> activityList =
                    promotionCategoryRepo.getList(mallID, PromotionUsedForType.Activity, false);
                if (activityList != null) {
                    for (com.jd.mallcoo.mp.pojo.entity.promotion.PromotionCategory t : activityList) {
                        SysfuncCategoryVM vm = new SysfuncCategoryVM();
                        vm.setId(t.getId() != null ? t.getId().toString() : "");
                        vm.setName(t.getName());
                        vm.setLevel(t.getLevel());
                        vm.setParentID(t.getParentID() != null ? t.getParentID().toString() : "");
                        categoryList.add(vm);
                    }
                }
                break;
            case PromotionCategory:
                List<PromotionCategory> promotionList =
                    promotionCategoryRepo.getList(mallID, PromotionUsedForType.Promotion, false);
                if (promotionList != null) {
                    for (PromotionCategory t : promotionList) {
                        SysfuncCategoryVM vm = new SysfuncCategoryVM();
                        vm.setId(t.getId() != null ? t.getId().toString() : "");
                        vm.setName(t.getName());
                        vm.setLevel(t.getLevel());
                        vm.setParentID(t.getParentID() != null ? t.getParentID().toString() : "");
                        categoryList.add(vm);
                    }
                }
                break;
            case MallGrouponCategory:
                GetCategorysRequest tuanRequest = new GetCategorysRequest();
                tuanRequest.setMallID(mallID);
                ResultVO<List<CategoryModel>> tuanResult = tuanClient.getCategorys(tuanRequest);
                if (tuanResult != null && tuanResult.code == 1 && tuanResult.data != null) {
                    for (CategoryModel t : tuanResult.data) {
                        SysfuncCategoryVM vm = new SysfuncCategoryVM();
                        vm.setId(t.getId() != null ? t.getId().toString() : "");
                        vm.setName(t.getName());
                        vm.setLevel(1);
                        vm.setParentID("");
                        categoryList.add(vm);
                    }
                }
                break;
            case GiftCategory:
                // 礼品分类（对应 C# Mc.Gift.Client.GetCategoryListAsync）
                GiftCategoryRequest giftRequest = new GiftCategoryRequest();
                giftRequest.setMallId(mallID);
                giftRequest.setPageSize(50);
                GiftCategoryResponse<List<GiftCategoryModel>> giftResult = giftClient.getCategoryList(giftRequest);
                if (giftResult != null && giftResult.code == 1 && giftResult.data != null) {
                    for (GiftCategoryModel t : giftResult.data) {
                        SysfuncCategoryVM vm = new SysfuncCategoryVM();
                        vm.setId(t.getId() != null ? t.getId().toString() : "");
                        vm.setName(t.getName());
                        vm.setLevel(1);
                        vm.setParentID("");
                        categoryList.add(vm);
                    }
                }
                break;
            case ProductChoiseCategory:
                // 电商精选分类（对应 C# ShoppingMall.Service.Client.GetCategoryChosen）
                GetCategoryChosenRequest chosenRequest = new GetCategoryChosenRequest();
                chosenRequest.setMallId(mallID);
                ResultVO<List<CategoryChosenModel>> chosenResult =
                        shoppingClient.getCategoryChosen(mallID);
                if (chosenResult != null && chosenResult.code == 1 && chosenResult.data != null) {
                    for (CategoryChosenModel t : chosenResult.data) {
                        SysfuncCategoryVM vm = new SysfuncCategoryVM();
                        vm.setId(t.getId() != null ? t.getId().toString() : "");
                        vm.setName(t.getName());
                        vm.setLevel(1);
                        vm.setParentID("");
                        categoryList.add(vm);
                    }
                }
                break;
            default:
                break;
        }

        return categoryList;
    }

    public void updateSysfunctionRes(SysfunctionRes model, Long userID, String userName) {
        sysfuncResHelper.updateSysfunctionRes(model, userID, userName);
    }

    public void delSysfunctionRes(Long id, Long userID, String userName) {
        sysfuncResHelper.delSysfunctionRes(id, userID, userName);
    }

    public String getDomain(Integer site) {
        return sysfuncUrlHelper.getDomain(site);
    }

    public List<SysFuncOptionVM> getSysFuncOptionList() {
        return sysfuncUrlHelper.getSysFuncOptionList();
    }

    public void coverSysfunctionRes(Long srcID, Long trgID, Long userID, String userName) {
        sysfuncResHelper.coverSysfunctionRes(srcID, trgID, userID, userName);
    }

    public void fixSysfunctionRes_SelfIntegral(Long userID, String userName) {
        sysfuncFixHelper.fixSysfunctionRes_SelfIntegral(userID, userName);
    }

    public void fixSysfunctionRes_OptionType(Long userID, String userName) {
        sysfuncFixHelper.fixSysfunctionRes_OptionType(userID, userName);
    }

    public List<Long> fixSysfunctionRes_UCUrl(Long userID, String userName) {
        return sysfuncFixHelper.fixSysfunctionRes_UCUrl(userID, userName);
    }

    public void fixSysfunctionRes_Notice(Long userID, String userName) {
        sysfuncFixHelper.fixSysfunctionRes_Notice(userID, userName);
    }

    public List<SysfunctionRes> getSysfunctionRes_RowNotice() {
        return sysfuncFixHelper.getSysfunctionRes_RowNotice();
    }

    public String getMiniprogramUrl(SysfunctionRes res) {
        return sysfuncUrlHelper.getMiniprogramUrl(res);
    }

    public void dealRes(Long mallID, List<ISysfunctionRes> itemList, List<SysfunctionRes> sysResList, Long userID, String userName) {
        sysfuncResHelper.dealRes(mallID, itemList, sysResList, userID, userName);
    }

    public void dealRes(Long mallID, ISysfunctionRes item, SysfunctionRes sysRes, Long userID, String userName) {
        sysfuncResHelper.dealRes(mallID, item, sysRes, userID, userName);
    }

    public void copyRes(List<ISysfunctionRes> itemList, List<Long> orgResIDList, Long userID, String userName) {
        sysfuncResHelper.copyRes(itemList, orgResIDList, userID, userName);
    }

    public void copyNewRes(List<ISysfunctionRes> itemList, List<Long> srcResIDList, Long userID, String userName) {
        sysfuncResHelper.copyNewRes(itemList, srcResIDList, userID, userName);
    }

    public SysfunctionRes copySysfunctionRes(Long srcID, Long orginID, Long userID, String userName) {
        return sysfuncResHelper.copySysfunctionRes(srcID, orginID, userID, userName);
    }

    public SysfunctionRes getNewSysfunctionRes(Long mallID, ItemActivityInfo oldModel) {
        return sysfuncResHelper.getNewSysfunctionRes(mallID, oldModel);
    }

    public SysfunctionRes getNewSysfunctionRes(Long mallID, TempleteActivity oldModel) {
        return sysfuncResHelper.getNewSysfunctionRes(mallID, oldModel);
    }

    public String getMallcooPayUrl() {
        return sysfuncUrlHelper.getMallcooPayUrl();
    }
}