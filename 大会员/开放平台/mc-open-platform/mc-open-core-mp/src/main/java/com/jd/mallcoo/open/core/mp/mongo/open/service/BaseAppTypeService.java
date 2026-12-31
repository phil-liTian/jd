package com.jd.mallcoo.open.core.mp.mongo.open.service;

import com.jd.mallcoo.open.contract.mpapi.*;
import com.jd.mallcoo.open.contract.mpapi.dto.AppTypeSimDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.BaseAppTypeDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.BaseAppTypeListDTO;
import com.jd.mallcoo.open.contract.utils.BizResultBuilder;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.core.mp.mongo.open.mapper.BaseAppTypeMapper;
import com.jd.mallcoo.open.repository.open.BaseAppTypeOpenRoleRepository;
import com.jd.mallcoo.open.repository.open.BaseAppTypeRepository;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import com.jd.mallcoo.open.model.mongo.open.entity.BaseAppTypeOpenRole;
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
public class BaseAppTypeService {

    @Autowired
    private BaseAppTypeRepository baseAppTypeRepository;

    @Autowired
    private BaseAppTypeOpenRoleRepository baseAppTypeOpenRoleRepository;

    @Autowired
    private AppService appService;

    /**
     * 查询分页列表
     *
     * @param request
     * @return
     */
    public BizResult<Pager<BaseAppTypeListDTO>> getPageList(GetBaseAppTypeListPageRequest request) {

        var pager = baseAppTypeRepository.pageList(request);
        var data = BaseAppTypeMapper.INSTANCE.toBaseAppTypeListDTO(pager);
        return BizResultBuilder.Success(data);
    }

    /**
     * 查询详情
     *
     * @param request
     * @return
     */
    public BizResult<BaseAppTypeDTO> getDetail(GetBaseAppTypeRequest request) {

        var baseAppType = baseAppTypeRepository.getById(request.getId());

        if (baseAppType == null) {
            return BizResultBuilder.Create(BizCodeEnum.DATA_IS_NULL);
        }

        var result = BaseAppTypeMapper.INSTANCE.toBaseAppTypeDTO(baseAppType);
        var roleList = baseAppTypeOpenRoleRepository.findListByAppTypeId(result.getId());
        var roleIdList = roleList.stream().map(BaseAppTypeOpenRole::getRoleId).collect(Collectors.toList());
        result.setRoleIdList(roleIdList);
        return BizResultBuilder.Success(result);
    }

    /**
     * 新增角色
     *
     * @return
     */
    public BizResult<Boolean> add(AddBaseAppTypeRequest request) {

        if (baseAppTypeRepository.existsByName(request.getName(), null)) {
            return BizResultBuilder.Fail("应用类型名称已经存在");
        }

        var baseAppType = BaseAppTypeMapper.INSTANCE.toBaseAppType(request);
        baseAppType.setState(1);
        baseAppType = baseAppTypeRepository.addBaseAppType(baseAppType);

        // 保存基础应用关联角色信息
        List<BaseAppTypeOpenRole> roleList = new ArrayList<>(request.getRoleIdList().size());
        for (int index = 0; index < request.getRoleIdList().size(); index++) {
            var roleId = request.getRoleIdList().get(index);
            BaseAppTypeOpenRole openRole = new BaseAppTypeOpenRole();
            openRole.setRoleId(roleId);
            openRole.setAppTypeId(baseAppType.getId());
            roleList.add(openRole);
        }
        baseAppTypeOpenRoleRepository.insertBatch(roleList);

        return BizResultBuilder.Success(Boolean.TRUE);
    }

    /**
     * 编辑角色
     *
     * @return
     */
    public BizResult<Boolean> update(UpdateBaseAppTypeRequest request) {

        if (baseAppTypeRepository.existsByName(request.getName(), request.getId())) {
            return BizResultBuilder.Fail("应用类型名称已经存在");
        }

        var baseAppType = BaseAppTypeMapper.INSTANCE.toBaseAppType(request);
        baseAppTypeRepository.updateBaseAppType(baseAppType);
        // 删除基础应用类型关联角色信息
        baseAppTypeOpenRoleRepository.deleteByAppTypeId(request.getId());

        // 保存基础应用关联角色信息
        List<BaseAppTypeOpenRole> roleList = new ArrayList<>(request.getRoleIdList().size());
        for (int index = 0; index < request.getRoleIdList().size(); index++) {
            var roleId = request.getRoleIdList().get(index);
            BaseAppTypeOpenRole openRole = new BaseAppTypeOpenRole();
            openRole.setRoleId(roleId);
            openRole.setAppTypeId(baseAppType.getId());
            roleList.add(openRole);
        }
        baseAppTypeOpenRoleRepository.insertBatch(roleList);

        return BizResultBuilder.Success(Boolean.TRUE);
    }

    /**
     * 更新状态
     *
     * @return
     */
    public BizResult<Boolean> updateState(UpdateBaseAppTypeStateRequest request) {

        if (request.getState() == 0 && appService.checkBaseAppTypeHasExist(request.getId())) {
            return BizResultBuilder.Fail("应用管理已经关联该类型，请先删除关联关系");
        }

        var baseAppType = BaseAppTypeMapper.INSTANCE.toBaseAppType(request);
        baseAppTypeRepository.updateState(baseAppType);
        return BizResultBuilder.Success(Boolean.TRUE);
    }

    /**
     * 查询已启用的基础应用类型
     *
     * @return
     */
    public BizResult<List<AppTypeSimDTO>> getEnableList() {

        // 开发者自定义的应用类型
        var baseAppTypeList = baseAppTypeRepository.findListEnabled();
        var baseSimAppTypeList = BaseAppTypeMapper.INSTANCE.toAppTypeSimDTO(baseAppTypeList);
        return BizResultBuilder.Success(baseSimAppTypeList);
    }

    /**
     * 校验角色id是否已关联基础应用类型
     *
     * @param roleId
     * @return
     */
    public boolean checkRoleIdHasExists(long roleId) {

        return baseAppTypeOpenRoleRepository.existsByRoleId(roleId);
    }
}
