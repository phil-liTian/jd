package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel;

import com.jd.mallcoo.mp.mp.core.business.SysfuncBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.IBaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;
import org.springframework.stereotype.Component;

import java.util.List;

/**
 * 会员页面项
 */
@Component
public class VMember extends VPageItemV2 {

    public VMember() {
    }

    public VMember(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo,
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