package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel;

import com.jd.mallcoo.mp.mp.core.business.SysfuncBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.IBaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.FocusPhotos;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.PhotoInfo;
import org.springframework.stereotype.Component;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 焦点图页面项
 */
@Component
public class VFPhoto extends VPageItemV2 {

    public VFPhoto() {
    }

    public VFPhoto(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo,
                   Long mallID, Long userID, String userName, Boolean isPubModel, SysfuncBusiness sysfuncBusiness) {
        super(pageItem, sysResList, repo, mallID, userID, userName, isPubModel, sysfuncBusiness);
    }

    @Override
    protected void convertPubModel() {
        FocusPhotos original = (FocusPhotos) pageItem;
        FocusPhotos cloned = convertToObject(convertToJson(original), FocusPhotos.class);
        pageItem = cloned;
    }

    @Override
    protected IPageItem setData(IPageItem orgPageItem) {
        FocusPhotos originModel = (FocusPhotos) orgPageItem;
        FocusPhotos model = (FocusPhotos) pageItem;

        originModel.setFocusPhotoStyle(model.getFocusPhotoStyle());
        originModel.setIsBow(model.getIsBow());
        originModel.setPhotoInfoList(model.getPhotoInfoList());
        originModel.setDisplayWidth(model.getDisplayWidth());
        originModel.setDisplayHeight(model.getDisplayHeight());
        originModel.setFocusVideo(model.getFocusVideo());
        originModel.setVideoCover(model.getVideoCover());
        originModel.setVideoType(model.getVideoType());
        originModel.setAttributes(model.getAttributes());

        return originModel;
    }

    @Override
    protected List<ISysfunctionRes> getResList() {
        FocusPhotos model = (FocusPhotos) pageItem;
        List<PhotoInfo> itemList = model.getPhotoInfoList();
        if (itemList == null) {
            return null;
        }
        List<ISysfunctionRes> iResList = itemList.stream()
                .map(t -> (ISysfunctionRes) t)
                .collect(Collectors.toList());
        return iResList;
    }

    @Override
    protected List<Long> getOrgResIDList(IPageItem orgPageItem) {
        FocusPhotos model = (FocusPhotos) orgPageItem;
        if (model == null) {
            return null;
        }
        List<PhotoInfo> itemList = model.getPhotoInfoList();
        if (itemList == null) {
            return null;
        }
        List<Long> orgResIDList = itemList.stream()
                .map(t -> t.getSysfunctionResID())
                .collect(Collectors.toList());
        return orgResIDList;
    }

    private String convertToJson(Object obj) {
        try {
            return new com.fasterxml.jackson.databind.ObjectMapper().writeValueAsString(obj);
        } catch (Exception e) {
            return "{}";
        }
    }

    private <T> T convertToObject(String json, Class<T> clazz) {
        try {
            return new com.fasterxml.jackson.databind.ObjectMapper().readValue(json, clazz);
        } catch (Exception e) {
            return null;
        }
    }
}