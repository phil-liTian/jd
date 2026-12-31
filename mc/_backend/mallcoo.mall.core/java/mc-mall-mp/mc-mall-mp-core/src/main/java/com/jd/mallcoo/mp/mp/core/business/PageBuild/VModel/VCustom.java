package com.jd.mallcoo.mp.mp.core.business.PageBuild.VModel;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.mp.core.business.PageBuild.VPageItem;
import lombok.extern.slf4j.Slf4j;

import java.util.List;

/**
 * 自定义组件视图模型
 */
@Slf4j
public class VCustom extends VPageItem {

    public VCustom(IPageItem pageItem, List<SysfunctionRes> sysResList, Object repo, 
            long mallID, long userID, String userName, boolean isPubModel) {
        super(pageItem, sysResList, repo, mallID, userID, userName, isPubModel);
    }

    @Override
    public void update() {
    }
}
