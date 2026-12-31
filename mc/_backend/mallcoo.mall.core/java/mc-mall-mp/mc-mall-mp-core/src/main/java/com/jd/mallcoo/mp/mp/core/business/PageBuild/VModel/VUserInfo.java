package com.jd.mallcoo.mp.mp.core.business.PageBuild.VModel;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.FunctionButton;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.UserInfoPageItem;
import com.jd.mallcoo.mp.mp.core.business.PageBuild.VPageItem;
import lombok.extern.slf4j.Slf4j;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 用户信息视图模型
 * TODO: 需要实现完整的业务逻辑
 */
@Slf4j
public class VUserInfo extends VPageItem {

    private IPageItem orgPageItem;

    public VUserInfo(IPageItem pageItem, IPageItem orgPageItem, List<SysfunctionRes> sysResList, Object repo, 
            long mallID, long userID, String userName, boolean isPubModel) {
        super(pageItem, sysResList, repo, mallID, userID, userName, isPubModel);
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
        return itemList.stream()
                .map(t -> (ISysfunctionRes) t)
                .collect(Collectors.toList());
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
        return itemList.stream()
                .map(t -> ((ISysfunctionRes) t).getSysfunctionResID())
                .collect(Collectors.toList());
    }
}
