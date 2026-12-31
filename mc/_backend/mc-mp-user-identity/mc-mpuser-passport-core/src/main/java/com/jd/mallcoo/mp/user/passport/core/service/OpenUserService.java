package com.jd.mallcoo.mp.user.passport.core.service;

import com.jd.mallcoo.mall.service.ShopService;
import com.jd.mallcoo.mp.user.common.IDHelper;
import com.jd.mallcoo.mp.user.passport.core.dao.OpenUserDao;
import com.jd.mallcoo.mp.user.pojo.OpenUser;
import lombok.NonNull;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.util.List;

/**
 * @author damon
 * @date 2020-08-17
 */
@Service
public class OpenUserService {

    @Autowired
    private OpenUserDao openUserDao;

    @Autowired
    private ShopService shopService;

    /**
     * 新增批量开启信息记录
     *
     * @param userId   用户id
     * @param userName 用户登录名
     * @param password 用户密码
     * @param mallIds 商场id集合
     * @param shopIds 商户id集合
     */
    public void insert(long userId, @NonNull String userName, @NonNull String password, List<Long> mallIds, List<Long> shopIds) {
        OpenUser openUser = new OpenUser();
        openUser.setId(userId);
        openUser.setGuid(IDHelper.buildUUId32());
        if (!CollectionUtils.isEmpty(mallIds)) {
            openUser.setMallId(mallIds.get(0));
        }
        if (!CollectionUtils.isEmpty(shopIds)) {
            var shop = shopService.getShop(shopIds.get(0));
            if (shop != null) {
                openUser.setName(shop.getName());
            }
        }
        openUser.setUserName(userName);
        openUser.setUserPwd(password);
        openUserDao.insertOpenUser(openUser);
    }

    /**
     * 删除开启信息
     *
     * @param userId 用户id
     */
    public void deleteOpenUser(long userId) {
        openUserDao.deleteOpenUser(userId);
    }
}
