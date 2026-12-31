package com.jd.mallcoo.mp.user.pmsn.innerauth.service;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.pmsn.innerauth.dao.ThirdUserDao;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * 菜单服务
 *
 * @author xyy
 * @date 2020-09-12
 */
@Service
public class ThirdUserService {

    @Autowired
    private ThirdUserDao thirdUserDao;

    private CMSUserDTO currentUser() {
        return AuthContextUtil.getCurrentUser();
    }


    /**
     * 删除认证用户信息
     * @param cmsUserId 后台用户ID
     */
    public boolean deleteUser(Long cmsUserId) {

       return thirdUserDao.deleteUser(cmsUserId);
    }
}
