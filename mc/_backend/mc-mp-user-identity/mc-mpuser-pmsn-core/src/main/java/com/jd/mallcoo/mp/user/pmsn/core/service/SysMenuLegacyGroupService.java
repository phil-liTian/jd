package com.jd.mallcoo.mp.user.pmsn.core.service;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.contract.pmsn.UpdateSysMenuLegacyGroupIdRequest;
import com.jd.mallcoo.mp.user.pmsn.core.dao.SysMenuDao;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * 旧版菜单分组配置服务。
 */
@Service
public class SysMenuLegacyGroupService {

    @Autowired
    private SysMenuDao sysMenuDao;

    public Boolean updateLegacyGroupId(UpdateSysMenuLegacyGroupIdRequest request) {
        var currentUser = AuthContextUtil.getCurrentUser();
        boolean updated = sysMenuDao.updateLegacyGroupId(request.getId(), request.getLegacyGroupId(),
                currentUser.getName(), currentUser.getId());
        if (!updated) {
            throw new BizException(ExceptionEnum.MENU_DATA_IS_NULL.getCode(), "菜单不存在或已删除");
        }
        return true;
    }
}
