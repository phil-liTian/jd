package com.jd.mallcoo.open.core.mp.mongo.open.service;

import com.jd.mallcoo.open.contract.mpapi.AddOpenRoleRequest;
import com.jd.mallcoo.open.contract.mpapi.GetOpenRoleListPageRequest;
import com.jd.mallcoo.open.contract.mpapi.UpdateOpenRoleOtherRequest;
import com.jd.mallcoo.open.contract.mpapi.UpdateOpenRoleRequest;
import com.jd.mallcoo.open.contract.mpapi.dto.OpenRoleDetailDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.OpenRoleListDTO;
import com.jd.mallcoo.open.contract.utils.BizResultBuilder;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.core.mp.mongo.open.mapper.OpenRoleMapper;
import com.jd.mallcoo.open.repository.open.OpenRoleAuthorityRepository;
import com.jd.mallcoo.open.repository.open.OpenRoleRepository;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import com.jd.mallcoo.open.model.mongo.open.entity.OpenRoleAuthority;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @author zhangzhiheng19
 */
@Service
public class OpenRoleService {

    @Autowired
    private OpenRoleRepository openRoleRepository;

    @Autowired
    private OpenRoleAuthorityRepository openRoleAuthorityRepository;

    @Autowired
    private DeveloperInfoService developerInfoService;

    @Autowired
    private BaseAppTypeService baseAppTypeService;

    /**
     * 获取角色分页列表
     *
     * @param request
     * @return
     */
    public BizResult<Pager<OpenRoleListDTO>> getPageList(GetOpenRoleListPageRequest request) {

        var pager = openRoleRepository.pageList(request);
        var result = OpenRoleMapper.INSTANCE.toOpenRolePager(pager);
        return BizResultBuilder.Success(result);
    }

    /**
     * 查询启用的角色列表
     *
     * @return
     */
    public BizResult<List<OpenRoleListDTO>> getEnableList() {

        var list = openRoleRepository.findListEnabled();
        var result = OpenRoleMapper.INSTANCE.toOpenRoleLisDTO(list);
        return BizResultBuilder.Success(result);
    }

    /**
     * 查询启开发者关联角色信息
     *
     * @return
     */
    public BizResult<List<OpenRoleListDTO>> getDeveloperRoleList(long devId) {

        var roleIdList = developerInfoService.getDeveloperRoleIdList(devId);
        var roleList = openRoleRepository.findListEnabledByRoleIds(roleIdList);
        return BizResultBuilder.Success(OpenRoleMapper.INSTANCE.toOpenRoleLisDTO(roleList));
    }

    /**
     * 获取角色详情
     *
     * @param id
     * @return
     */
    public BizResult<OpenRoleDetailDTO> getDetail(long id) {

        var openRole = openRoleRepository.getById(id);

        if (openRole == null) {
            return BizResultBuilder.Create(BizCodeEnum.DATA_IS_NULL);
        }

        var authList = openRoleAuthorityRepository.findListByRoleId(id);
        var authIdList = authList.stream().map(OpenRoleAuthority::getAuthId).collect(Collectors.toList());
        var detail = OpenRoleMapper.INSTANCE.toOpenRoleDetailDTO(openRole);
        detail.setAuthIdList(authIdList);
        return BizResultBuilder.Success(detail);
    }

    /**
     * 新增角色
     *
     * @return
     */
    public BizResult<Boolean> add(AddOpenRoleRequest request) {

        if (openRoleRepository.existsByName(request.getRoleName(), null)) {
            return BizResultBuilder.Fail("角色名称已存在");
        }

        var openRole = OpenRoleMapper.INSTANCE.toOpenRole(request);
        openRole.setState(1);
        openRole = openRoleRepository.addOpenRole(openRole);

        // 保存角色拥有的接口信息
        List<OpenRoleAuthority> openRoleAuthorityList = new ArrayList<>(request.getAuthIdList().size());
        for (int index = 0; index < request.getAuthIdList().size(); index++) {
            var authId = request.getAuthIdList().get(index);
            OpenRoleAuthority openRoleAuthority = new OpenRoleAuthority();
            openRoleAuthority.setRoleId(openRole.getId());
            openRoleAuthority.setAuthId(authId);
            openRoleAuthorityList.add(openRoleAuthority);
        }
        openRoleAuthorityRepository.insertBatch(openRoleAuthorityList);

        return BizResultBuilder.Success(Boolean.TRUE);
    }

    /**
     * 保存角色
     *
     * @return
     */
    public BizResult<Boolean> update(UpdateOpenRoleRequest request) {

        if (openRoleRepository.existsByName(request.getRoleName(), request.getId())) {
            return BizResultBuilder.Fail("角色名称已存在");
        }

        var openRole = OpenRoleMapper.INSTANCE.toOpenRole(request);
        openRoleRepository.updateOpenRole(openRole);
        // 删除角色拥有的接口信息
        openRoleAuthorityRepository.deleteByRoleId(request.getId());

        // 保存角色拥有的接口信息
        List<OpenRoleAuthority> openRoleAuthorityList = new ArrayList<>(request.getAuthIdList().size());
        for (int index = 0; index < request.getAuthIdList().size(); index++) {
            var authId = request.getAuthIdList().get(index);
            OpenRoleAuthority openRoleAuthority = new OpenRoleAuthority();
            openRoleAuthority.setRoleId(openRole.getId());
            openRoleAuthority.setAuthId(authId);
            openRoleAuthorityList.add(openRoleAuthority);
        }
        openRoleAuthorityRepository.insertBatch(openRoleAuthorityList);

        return BizResultBuilder.Success(Boolean.TRUE);
    }

    /**
     * 更新状态
     *
     * @return
     */
    public BizResult<Boolean> updateState(UpdateOpenRoleOtherRequest request) {

        // 冻结 需判断 1、开发者已关联该角色,请先删除关联关系 2、基础应用类型中已关联该角色,请先删除关联关系
        if (request.getState() == 0) {
            var baseAppExists = baseAppTypeService.checkRoleIdHasExists(request.getId());
            var devExists = developerInfoService.checkRoleIdHasExists(request.getId());
            if (devExists) {
                return BizResultBuilder.Fail("开发者已关联该角色，请先删除关联关系");
            }
            if (baseAppExists) {
                return BizResultBuilder.Fail("基础应用类型中已关联该角色，请先删除关联关系");
            }
        }

        var openRole = OpenRoleMapper.INSTANCE.toOpenRole(request);
        openRoleRepository.updateState(openRole);
        return BizResultBuilder.Success(Boolean.TRUE);
    }

    /**
     * 更新权重
     *
     * @return
     */
    public BizResult<Boolean> updateRank(UpdateOpenRoleOtherRequest request) {

        var openRole = OpenRoleMapper.INSTANCE.toOpenRole(request);
        openRoleRepository.updateRank(openRole);
        return BizResultBuilder.Success(Boolean.TRUE);
    }

}
