package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel;

import com.jd.mallcoo.mp.mp.core.business.SysfuncBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.IBaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;
import org.springframework.stereotype.Component;

import java.util.List;

/**
 * 团购秒杀页面项
 */
@Component
public class VTuanSeckill extends VPageItemV2 {

    public VTuanSeckill() {
    }

    public VTuanSeckill(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo,
                        Long mallID, Long userID, String userName, Boolean isPubModel, SysfuncBusiness sysfuncBusiness) {
        super(pageItem, sysResList, repo, mallID, userID, userName, isPubModel, sysfuncBusiness);
    }

    @Override
    public void update() {
        // do nothing
    }

    @Override
    protected List<ISysfunctionRes> getResList() {
        return null;
    }
}