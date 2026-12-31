package com.jd.mallcoo.mp.user.pmsn.web.controllers;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.JDThirdAccountDTO;
import com.jd.mallcoo.mp.user.pmsn.core.domain.PermissionList;
import com.jd.mallcoo.InnerAuth.ProjectConfig;
import com.jd.mallcoo.mp.user.contract.pmsn.ThirdAccountListRequest;
import com.jd.mallcoo.mp.user.pmsn.custom.service.ThirdAccountService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 金地定制接口 - 第三方账号管理
 */
@RestController
@CrossOrigin
@RequestMapping("/thirdAccount/")
public class ThirdAccountController {

    @Autowired
    private ThirdAccountService thirdAccountService;

    /**
     * 第三方账户列表
     */
    @PostMapping("list")
    @CheckPermission(value = {PermissionList.ThirdAccountList})
    public Pager<JDThirdAccountDTO> thirdAccountList(@RequestBody ThirdAccountListRequest request) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();

        // 获取所有状态为启用的项目配置
        List<ProjectConfig> prjConfigs = thirdAccountService.getProjectConfigList();

        List<Long> prjIdList = new  ArrayList<>();

        for (ProjectConfig prjConfig : prjConfigs) {
            List<Long> mallIDList;

            if (prjConfig.getProjectType() == 1) {
                // 集团项目：通过集团ID查询商场列表
                List<Long> mallsByGroup = thirdAccountService.getMallIdsByGroupId(prjConfig.getGroupID());
                mallIDList = new ArrayList<>(mallsByGroup);
            } else {
                // 单/多商场项目：使用配置中的商场ID列表
                mallIDList = prjConfig.getMallIDList() != null
                        ? new ArrayList<>(prjConfig.getMallIDList())
                        : new ArrayList<>();
                // 追加 MallID，去掉 0
                if (prjConfig.getMallID() != null && prjConfig.getMallID() > 0) {
                    mallIDList.add(prjConfig.getMallID());
                }
                mallIDList = mallIDList.stream().filter(id -> id > 0).collect(Collectors.toList());
            }

            // 去重
            mallIDList = mallIDList.stream().distinct().collect(Collectors.toList());
            if (mallIDList.isEmpty()) {
                continue;
            }

            // 判断当前用户是否有该项目的访问权限（商场交集）
            if (currentUser.getUserType() == 2 || currentUser.getUserType() == 4 ||currentUser.getUserType() == 8) {
                if (!currentUser.getMallIdList().isEmpty()) {
                    List<Long> intersection = mallIDList.stream()
                            .filter(currentUser.getMallIdList()::contains)
                            .collect(Collectors.toList());
                    if (intersection.isEmpty()) {
                        continue;
                    }


                }
            }
            prjIdList.add(prjConfig.getId());
        }

        // 将当前用户有权限的项目ID列表注入请求参数
        request.setProConfigIdList(prjIdList);

        return thirdAccountService.thirdAccountList(request);
    }
}
