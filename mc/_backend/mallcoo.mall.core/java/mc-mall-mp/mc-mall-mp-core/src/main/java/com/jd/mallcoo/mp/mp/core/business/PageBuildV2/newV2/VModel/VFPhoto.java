package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;
import com.jd.mallcoo.mp.common.utils.JsonUtil;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.FocusPhotos;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.PhotoInfo;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 焦点图组件 handler - 对应 .NET VPageItem(FocusPhotos)
 */
public class VFPhoto extends VPageItem {

    public VFPhoto(IPageItem pageItem) {
        super(pageItem);
    }

    @Override
    public void convertPubModel() {
        try {
            String json = JsonUtil.obj2String(pageItem);
            pageItem = JsonUtil.string2Obj(json, FocusPhotos.class);
        } catch (Exception ignored) {
        }
    }

    @Override
    public IPageItem setData(IPageItem orgPageItem) {
        FocusPhotos origin = (FocusPhotos) orgPageItem;
        FocusPhotos model = (FocusPhotos) pageItem;

        origin.setFocusPhotoStyle(model.getFocusPhotoStyle());
        origin.setIsBow(model.getIsBow());
        origin.setPhotoInfoList(model.getPhotoInfoList());
        origin.setDisplayWidth(model.getDisplayWidth());
        origin.setDisplayHeight(model.getDisplayHeight());
        origin.setFocusVideo(model.getFocusVideo());
        origin.setVideoCover(model.getVideoCover());
        origin.setVideoType(model.getVideoType());
        origin.setAttributes(model.getAttributes());
        return origin;
    }

    @Override
    public List<ISysfunctionRes> getResList() {
        FocusPhotos model = (FocusPhotos) pageItem;
        List<PhotoInfo> itemList = model.getPhotoInfoList();
        if (itemList == null) return null;
        return itemList.stream().map(t -> (ISysfunctionRes) t).collect(Collectors.toList());
    }

    @Override
    public List<Long> getOrgResIDList(IPageItem orgPageItem) {
        FocusPhotos model = (FocusPhotos) orgPageItem;
        if (model == null || model.getPhotoInfoList() == null) return null;
        return model.getPhotoInfoList().stream()
                .map(t -> t.getSysfunctionResID()).collect(Collectors.toList());
    }
}
