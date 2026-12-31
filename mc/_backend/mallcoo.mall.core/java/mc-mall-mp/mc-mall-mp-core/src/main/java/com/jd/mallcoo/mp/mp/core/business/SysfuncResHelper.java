package com.jd.mallcoo.mp.mp.core.business;

import com.jd.mallcoo.mp.common.enums.ActivityType;
import com.jd.mallcoo.mp.common.enums.TargetPageType;
import com.jd.mallcoo.mp.common.enums.common.MSysfunctionList;
import com.jd.mallcoo.mp.common.enums.common.CmsType;
import com.jd.mallcoo.mp.common.enums.common.SysfuncOptionType;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.core.config.WebConfig;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.SysfunctionResRepo;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.picks.ItemActivityInfo;
import com.jd.mallcoo.mp.pojo.entity.picks.TempleteActivity;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;
import org.springframework.util.StringUtils;

import java.net.URLEncoder;
import java.nio.charset.StandardCharsets;
import java.time.LocalDateTime;
import java.util.List;

@Component
@Slf4j
public class SysfuncResHelper {

    @Autowired
    private SysfunctionResRepo sysfunctionResRepo;

    public void updateSysfunctionRes(SysfunctionRes model, Long userID, String userName) {
        LocalDateTime now = LocalDateTime.now();
        fillMiniprogramUrl(model);

        if (model.getId() != null && model.getId() > 0) {
            SysfunctionRes originModel = sysfunctionResRepo.findById(model.getId());
            if (originModel == null) {
                return;
            }

            originModel.setCmsType(model.getCmsType());
            originModel.setUrl(model.getUrl());
            originModel.setOptionType(model.getOptionType());
            originModel.setOptionLevel1(model.getOptionLevel1());
            originModel.setOptionLevel2(model.getOptionLevel2());
            originModel.setCategoryID(model.getCategoryID());
            originModel.setSubCategoryID(model.getSubCategoryID());
            originModel.setRefID(model.getRefID());
            originModel.setRefName(model.getRefName());
            originModel.setJsEvent(model.getJsEvent());
            originModel.setResDesc(model.getResDesc());
            originModel.setMiniprogram(model.getMiniprogram());
            originModel.setUpdateTime(now);
            originModel.setUpdatorID(userID);
            originModel.setUpdator(userName);

            sysfunctionResRepo.update(originModel.getId(),originModel);
            log.info("[sysfunc-debug] save 完成 id={}, 落库后 OL1={}, OL2={}",
                    originModel.getId(), originModel.getOptionLevel1(), originModel.getOptionLevel2());
        } else {
            model.setCreateTime(now);
            model.setCreatorID(userID);
            model.setCreator(userName);
            model.setUpdateTime(now);
            model.setUpdatorID(userID);
            model.setUpdator(userName);

            sysfunctionResRepo.insert(model);
            log.info("[sysfunc-debug] updateSysfunctionRes(新增分支) save 完成, 新 id={}, OL1={}, OL2={}",
                    model.getId(), model.getOptionLevel1(), model.getOptionLevel2());
        }
    }

    public void delSysfunctionRes(Long id, Long userID, String userName) {
        if (id <= 0) {
            return;
        }

        LocalDateTime now = LocalDateTime.now();
        SysfunctionRes originModel = sysfunctionResRepo.findById(id);
        if (originModel == null) {
            return;
        }

        originModel.setStatus(Status.Deleted.getCode());
        originModel.setUpdateTime(now);
        originModel.setUpdatorID(userID);
        originModel.setUpdator(userName);

        sysfunctionResRepo.save(originModel);
    }

    public void coverSysfunctionRes(Long srcID, Long trgID, Long userID, String userName) {
        if (srcID == null || trgID == null) {
            return;
        }
        SysfunctionRes srcModel = sysfunctionResRepo.findById(srcID);
        SysfunctionRes trgModel = sysfunctionResRepo.findById(trgID);
        if (srcModel != null && trgModel != null) {
            Long id = trgModel.getId();
            BeanUtils.copyProperties(srcModel, trgModel);
            trgModel.setId(id);
            updateSysfunctionRes(trgModel, userID, userName);
        }
    }

    public void dealRes(Long mallID, List<ISysfunctionRes> itemList, List<SysfunctionRes> sysResList, Long userID, String userName) {
        log.info("[sysfunc-debug] dealRes(list) 进入, mallID={}, itemList.size={}, sysResList.size={}",
                mallID, itemList != null ? itemList.size() : 0, sysResList != null ? sysResList.size() : 0);
        if (itemList == null || sysResList == null) {
            log.info("[sysfunc-debug] dealRes(list) 直接返回 (itemList/sysResList 为 null)");
            return;
        }
        int resIndex = 0;
        for (ISysfunctionRes item : itemList) {
            if (resIndex >= sysResList.size()) {
                log.info("[sysfunc-debug] dealRes(list) resIndex({}) >= sysResList.size({}) 直接返回", resIndex, sysResList.size());
                return;
            }
            SysfunctionRes sysRes = sysResList.get(resIndex);
            log.info("[sysfunc-debug] dealRes(list) 配对 index={}, item.SysfunctionResID={}, sysRes={}",
                    resIndex, item.getSysfunctionResID(), sysRes != null ? "ID=" + sysRes.getId() + ",CmsType=" + sysRes.getCmsType() : "null");
            dealRes(mallID, item, sysRes, userID, userName);
            resIndex++;
        }
    }

    public void dealRes(Long mallID, ISysfunctionRes item, SysfunctionRes sysRes, Long userID, String userName) {
        if (sysRes == null) {
            log.info("[sysfunc-debug] dealRes(single) sysRes==null 跳过 (item.SysfunctionResID={})", item.getSysfunctionResID());
            return;
        }
        // 删除分支：ID > 0 且 CmsType == 0（表示要清除已有资源）
        if (sysRes.getId() != null && sysRes.getId() > 0 && sysRes.getCmsType() == 0) {
            log.info("[sysfunc-debug] dealRes(single) 走删除分支, sysRes.id={}, item.SysfunctionResID={}", sysRes.getId(), item.getSysfunctionResID());
            delSysfunctionRes(item.getSysfunctionResID(), userID, userName);
            item.setSysfunctionResID(0L);
        } else {
            log.info("[sysfunc-debug] dealRes(single) 走更新分支, sysRes.id(改写前)={}, item.SysfunctionResID={}, 改写后 id={}",
                    sysRes.getId(), item.getSysfunctionResID(), item.getSysfunctionResID());
            sysRes.setId(item.getSysfunctionResID());
            sysRes.setMallID(mallID);
            updateSysfunctionRes(sysRes, userID, userName);
            item.setSysfunctionResID(sysRes.getId());
        }
    }

    public void copyRes(List<ISysfunctionRes> itemList, List<Long> orgResIDList, Long userID, String userName) {
        if (itemList == null) {
            return;
        }
        int resCount = orgResIDList != null ? orgResIDList.size() : 0;
        int resIndex = 0;
        for (ISysfunctionRes item : itemList) {
            // orgResIDList 元素可能为 null（某些组件无系统功能资源），降级为 0L 避免 NPE
            Long resID = (resIndex < resCount) ? orgResIDList.get(resIndex) : null;
            if (resID == null) {
                resID = 0L;
            }
            copyRes(item, resID, userID, userName);
            resIndex++;
        }
    }

    private void copyRes(ISysfunctionRes item, Long orgResID, Long userID, String userName) {
        SysfunctionRes sysRes = copySysfunctionRes(item.getSysfunctionResID(), orgResID, userID, userName);
        if (sysRes != null) {
            item.setSysfunctionResID(sysRes.getId());
        }
    }

    public void copyNewRes(List<ISysfunctionRes> itemList, List<Long> srcResIDList, Long userID, String userName) {
        if (itemList == null || srcResIDList == null) {
            return;
        }
        int resCount = srcResIDList.size();
        int resIndex = 0;
        for (ISysfunctionRes item : itemList) {
            if (resIndex >= resCount) {
                break;
            }
            Long resID = srcResIDList.get(resIndex);
            copyNewRes(item, resID, userID, userName);
            resIndex++;
        }
    }

    private void copyNewRes(ISysfunctionRes item, Long srcResID, Long userID, String userName) {
        if (item == null || srcResID == null || srcResID <= 0) {
            return;
        }
        SysfunctionRes sysRes = copySysfunctionRes(srcResID, 0L, userID, userName);
        if (sysRes != null) {
            item.setSysfunctionResID(sysRes.getId());
        }
    }

    public SysfunctionRes copySysfunctionRes(Long srcID, Long orginID, Long userID, String userName) {
        if (srcID == null || srcID <= 0) {
            return null;
        }
        SysfunctionRes srcModel = sysfunctionResRepo.findById(srcID);
        if (srcModel == null) {
            return null;
        }
        
        SysfunctionRes model = new SysfunctionRes();
        BeanUtils.copyProperties(srcModel, model);
        model.setId(orginID != null && orginID > 0 ? orginID : 0L);
        model.setCreateTime(LocalDateTime.now());
        model.setCreatorID(userID);
        model.setCreator(userName);
        
        if (orginID != null && orginID > 0) {
            updateSysfunctionRes(model, userID, userName);
        } else {
            model.setUpdateTime(LocalDateTime.now());
            model.setUpdatorID(userID);
            model.setUpdator(userName);
            sysfunctionResRepo.save(model);
        }
        return model;
    }

    public SysfunctionRes getNewSysfunctionRes(Long mallID, ItemActivityInfo oldModel) {
        return getNewSysfunctionRes(mallID, 
            oldModel.getTargetPageType(), oldModel.getType(), 
            oldModel.getActivityID(), oldModel.getActivityName(), oldModel.getUrl(),
            oldModel.getCategoryID(), oldModel.getCategoryName(),
            oldModel.getSubCategoryID(), oldModel.getSubCategoryName());
    }

    public SysfunctionRes getNewSysfunctionRes(Long mallID, TempleteActivity oldModel) {
        return getNewSysfunctionRes(mallID, 
            oldModel.getTargetPageType(), oldModel.getType(), 
            null, "", oldModel.getUrl(),
            oldModel.getCategoryID(), oldModel.getCategoryName(),
            oldModel.getSubCategoryID(), oldModel.getSubCategoryName());
    }

    private SysfunctionRes getNewSysfunctionRes(Long mallID, Integer targetPageType, Integer type,
                                                 Long refID, String refName, String url,
                                                 Long categoryID, String cateName,
                                                 Long subCategoryID, String subCateName) {
        SysfunctionRes res = new SysfunctionRes();
        res.setMallID(mallID);
        res.setUsage(1);
        res.setPublishState(1);
        res.setRefName(refName);

        long cateID = categoryID != null ? categoryID : -1;
        long subCateID = subCategoryID != null ? subCategoryID : -1;

        if (targetPageType != null && targetPageType == TargetPageType.WebView.getCode()) {
            res.setCmsType(CmsType.CustomUrl.getCode());
            res.setOptionType(SysfuncOptionType.CustomUrl.getCode());
            res.setUrl(url);
            res.setResDesc(url);
            return res;
        } else if (targetPageType != null && 
            (targetPageType == TargetPageType.List.getCode() || targetPageType == TargetPageType.Detail.getCode())) {
            res.setCmsType(CmsType.Sysfunc.getCode());
            if (targetPageType == TargetPageType.List.getCode()) {
                res.setOptionType(SysfuncOptionType.Url.getCode());
            } else {
                res.setOptionType(SysfuncOptionType.Detail.getCode());
            }

            if (type == null) {
                return null;
            }

            ActivityType actType = fromCode(ActivityType.class, type);
            if (actType == null) {
                return null;
            }

            switch (actType) {
                case Activity:
                    res.setOptionLevel1(MSysfunctionList.Activity.getCode());
                    if (targetPageType == TargetPageType.List.getCode()) {
                        if (cateID <= 0) {
                            res.setOptionLevel2(MSysfunctionList.ActivityList.getCode());
                            res.setResDesc(MSysfunctionList.Activity.getDesc() + ">" + MSysfunctionList.ActivityList.getDesc());
                        } else {
                            res.setOptionType(SysfuncOptionType.Category.getCode());
                            res.setOptionLevel2(MSysfunctionList.ActivityCategory.getCode());
                            res.setCategoryID(cateID);
                            res.setCategoryName(cateName);
                            if (subCateID <= 0) {
                                res.setResDesc(MSysfunctionList.Activity.getDesc() + ">" + MSysfunctionList.ActivityCategory.getDesc() + ">" + cateName);
                            } else {
                                res.setSubCategoryID(subCateID);
                                res.setSubCategoryName(subCateName);
                                res.setResDesc(MSysfunctionList.Activity.getDesc() + ">" + MSysfunctionList.ActivityCategory.getDesc() + ">" + subCateName);
                            }
                        }
                    } else if (targetPageType == TargetPageType.Detail.getCode()) {
                        if (refID != null) {
                            res.setOptionLevel2(MSysfunctionList.ActivityDetail.getCode());
                            res.setRefID(refID);
                            res.setRefName(refName);
                            res.setResDesc(MSysfunctionList.Activity.getDesc() + ">" + MSysfunctionList.ActivityDetail.getDesc() + ">" + refName);
                        } else {
                            return null;
                        }
                    }
                    break;

                case Promotion:
                    res.setOptionLevel1(MSysfunctionList.Promotion.getCode());
                    if (targetPageType == TargetPageType.List.getCode()) {
                        if (cateID <= 0) {
                            res.setOptionLevel2(MSysfunctionList.PromotionList.getCode());
                            res.setResDesc(MSysfunctionList.Promotion.getDesc() + ">" + MSysfunctionList.PromotionList.getDesc());
                        } else {
                            res.setOptionType(SysfuncOptionType.Category.getCode());
                            res.setOptionLevel2(MSysfunctionList.PromotionCategory.getCode());
                            res.setCategoryID(cateID);
                            res.setCategoryName(cateName);
                            if (subCateID <= 0) {
                                res.setResDesc(MSysfunctionList.Promotion.getDesc() + ">" + MSysfunctionList.PromotionCategory.getDesc() + ">" + cateName);
                            } else {
                                res.setSubCategoryID(subCateID);
                                res.setSubCategoryName(subCateName);
                                res.setResDesc(MSysfunctionList.Promotion.getDesc() + ">" + MSysfunctionList.PromotionCategory.getDesc() + ">" + subCateName);
                            }
                        }
                    } else if (targetPageType == TargetPageType.Detail.getCode()) {
                        if (refID != null) {
                            res.setOptionLevel2(MSysfunctionList.PromotionDetail.getCode());
                            res.setRefID(refID);
                            res.setRefName(refName);
                            res.setResDesc(MSysfunctionList.Promotion.getDesc() + ">" + MSysfunctionList.PromotionDetail.getDesc() + ">" + refName);
                        } else {
                            return null;
                        }
                    }
                    break;

                case Shop:
                    res.setOptionLevel1(MSysfunctionList.Shop.getCode());
                    if (targetPageType == TargetPageType.List.getCode()) {
                        res.setOptionLevel2(MSysfunctionList.ShopList.getCode());
                        res.setResDesc(MSysfunctionList.Shop.getDesc() + ">" + MSysfunctionList.ShopList.getDesc());
                    } else if (targetPageType == TargetPageType.Detail.getCode()) {
                        if (refID != null) {
                            res.setOptionLevel2(MSysfunctionList.ShopDetail.getCode());
                            res.setRefID(refID);
                            res.setRefName(refName);
                            res.setResDesc(MSysfunctionList.Shop.getDesc() + ">" + MSysfunctionList.ShopDetail.getDesc() + ">" + refName);
                        } else {
                            return null;
                        }
                    }
                    break;

                case ResShop:
                case Food:
                    res.setOptionLevel1(MSysfunctionList.Food.getCode());
                    if (targetPageType == TargetPageType.List.getCode()) {
                        res.setOptionLevel2(MSysfunctionList.FoodList.getCode());
                        res.setResDesc(MSysfunctionList.Food.getDesc() + ">" + MSysfunctionList.FoodList.getDesc());
                    } else {
                        return null;
                    }
                    break;

                case MallGroupon:
                    res.setOptionLevel1(MSysfunctionList.MallGroupon.getCode());
                    if (targetPageType == TargetPageType.List.getCode()) {
                        if (cateID <= 0) {
                            res.setOptionLevel2(MSysfunctionList.MallGrouponList.getCode());
                            res.setResDesc(MSysfunctionList.MallGroupon.getDesc() + ">" + MSysfunctionList.MallGrouponList.getDesc());
                        } else {
                            res.setOptionType(SysfuncOptionType.Category.getCode());
                            res.setOptionLevel2(MSysfunctionList.MallGrouponCategory.getCode());
                            res.setCategoryID(cateID);
                            if (subCateID <= 0) {
                                res.setCategoryName(cateName);
                                res.setResDesc(MSysfunctionList.MallGroupon.getDesc() + ">" + MSysfunctionList.MallGrouponCategory.getDesc() + ">" + cateName);
                            } else {
                                res.setSubCategoryID(subCateID);
                                res.setSubCategoryName(subCateName);
                                res.setResDesc(MSysfunctionList.MallGroupon.getDesc() + ">" + MSysfunctionList.MallGrouponCategory.getDesc() + ">" + subCateName);
                            }
                        }
                    } else if (targetPageType == TargetPageType.Detail.getCode()) {
                        if (refID != null) {
                            res.setOptionLevel2(MSysfunctionList.MallGrouponDetail.getCode());
                            res.setRefID(refID);
                            res.setRefName(refName);
                            res.setResDesc(MSysfunctionList.MallGroupon.getDesc() + ">" + MSysfunctionList.MallGrouponDetail.getDesc() + ">" + refName);
                        } else {
                            return null;
                        }
                    }
                    break;

                case Movie:
                    res.setOptionLevel1(MSysfunctionList.Movie.getCode());
                    if (targetPageType == TargetPageType.List.getCode()) {
                        res.setOptionLevel2(MSysfunctionList.CinemaList.getCode());
                        res.setResDesc(MSysfunctionList.Movie.getDesc() + ">" + MSysfunctionList.CinemaList.getDesc());
                    } else if (targetPageType == TargetPageType.Detail.getCode()) {
                        if (refID != null) {
                            res.setOptionLevel2(MSysfunctionList.CinemaDetail.getCode());
                            res.setRefID(refID);
                            res.setRefName(refName);
                            res.setResDesc(MSysfunctionList.Movie.getDesc() + ">" + MSysfunctionList.CinemaDetail.getDesc() + ">" + refName);
                        } else {
                            return null;
                        }
                    }
                    break;

                default:
                    return null;
            }

            return res;
        }

        return null;
    }

    private void fillMiniprogramUrl(SysfunctionRes res) {
        if (res.getCmsType() == null || res.getCmsType() != CmsType.Miniprogram.getCode()) {
            return;
        }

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

        res.setUrl(String.format("http://m%s.mallcoo.cn/a/liteapp/%d/navigateToMiniProgram?appId=%s&path=%s&params=%s",
            envFlag, mallId, appid, path, extraData));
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