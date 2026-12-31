package com.jd.mallcoo.mp.mp.core.business.PageBuild.VModel;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.FocusPhotos;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.mp.core.business.PageBuild.VPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.PhotoInfo;
import lombok.extern.slf4j.Slf4j;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 焦点图视图模型
 * TODO: 需要实现完整的业务逻辑
 */
@Slf4j
public class VFPhoto extends VPageItem {

    public VFPhoto(IPageItem pageItem, List<SysfunctionRes> sysResList, Object repo, 
            long mallID, long userID, String userName, boolean isPubModel) {
        super(pageItem, sysResList, repo, mallID, userID, userName, isPubModel);
    }

    @Override
    protected void convertPubModel() {
        // TODO: 实现转换发布模型逻辑
        // pageItem = JsonUtil.parseObject(JsonUtil.toJsonString(pageItem), FocusPhotos.class);
    }

    @Override
    protected IPageItem setData(IPageItem orgPageItem) {
        FocusPhotos orginModel = (FocusPhotos) orgPageItem;
        FocusPhotos model = (FocusPhotos) pageItem;

        orginModel.setFocusPhotoStyle(model.getFocusPhotoStyle());
        orginModel.setIsBow(model.getIsBow());
        orginModel.setPhotoInfoList(model.getPhotoInfoList());
        orginModel.setDisplayWidth(model.getDisplayWidth());
        orginModel.setDisplayHeight(model.getDisplayHeight());
        orginModel.setFocusVideo(model.getFocusVideo());
        orginModel.setVideoCover(model.getVideoCover());
        orginModel.setVideoType(model.getVideoType());
        orginModel.setAttributes(model.getAttributes());

        return orginModel;
    }

    @Override
    protected List<ISysfunctionRes> getResList() {
        FocusPhotos model = (FocusPhotos) pageItem;
        List<PhotoInfo> itemList = model.getPhotoInfoList();
        if (itemList == null) {
            return null;
        }
        return itemList.stream()
                .map(t -> (ISysfunctionRes) t)
                .collect(Collectors.toList());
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
        return itemList.stream()
                .map(t -> ((ISysfunctionRes) t).getSysfunctionResID())
                .collect(Collectors.toList());
    }
}
