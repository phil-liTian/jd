package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel;

import com.jd.mallcoo.mp.mp.core.business.SysfuncBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.IBaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.FunctionButton;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.UserInfoPageItem;
import org.springframework.stereotype.Component;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 用户信息页面项
 */
@Component
public class VUserInfo extends VPageItemV2 {

    private IPageItem orgPageItem;

    public VUserInfo() {
    }

    public VUserInfo(IPageItem pageItem, IPageItem orgPageItem, List<SysfunctionRes> sysResList,
                     IBaseETRepo repo, Long mallID, Long userID, String userName, Boolean isPubModel, SysfuncBusiness sysfuncBusiness) {
        super(pageItem, sysResList, repo, mallID, userID, userName, isPubModel, sysfuncBusiness);
        this.orgPageItem = orgPageItem;
    }

    public void setOrgPageItem(IPageItem orgPageItem) {
        this.orgPageItem = orgPageItem;
    }

    @Override
    public void update() {
        setSysRes(orgPageItem);
    }

    @Override
    protected List<ISysfunctionRes> getResList() {
        UserInfoPageItem model = (UserInfoPageItem) pageItem;
        List<FunctionButton> itemList = model.getButtonListExt();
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
        UserInfoPageItem model = (UserInfoPageItem) orgPageItem;
        if (model == null) {
            return null;
        }
        List<FunctionButton> itemList = model.getButtonListExt();
        if (itemList == null) {
            return null;
        }
        List<Long> orgResIDList = itemList.stream()
                .map(t -> t.getSysfunctionResID())
                .collect(Collectors.toList());
        return orgResIDList;
    }
}