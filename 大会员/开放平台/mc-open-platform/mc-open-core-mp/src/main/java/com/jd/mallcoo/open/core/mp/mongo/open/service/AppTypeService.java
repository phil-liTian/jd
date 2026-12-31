package com.jd.mallcoo.open.core.mp.mongo.open.service;

import com.jd.mallcoo.open.contract.mpapi.*;
import com.jd.mallcoo.open.contract.mpapi.dto.AppTypeDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.AppTypeListDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.AppTypeSimDTO;
import com.jd.mallcoo.open.contract.utils.BizResultBuilder;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.core.mp.mongo.open.mapper.AppTypeMapper;
import com.jd.mallcoo.open.repository.open.AppTypeOpenRoleRepository;
import com.jd.mallcoo.open.repository.open.AppTypeRepository;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import com.jd.mallcoo.open.model.mongo.open.entity.AppTypeOpenRole;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 开发者应用类型管理
 *
 * @author zhangzhiheng19
 */
@Service
public class AppTypeService {

    @Autowired
    private AppTypeRepository appTypeRepository;

    @Autowired
    private AppTypeOpenRoleRepository appTypeOpenRoleRepository;

    @Autowired
    private BaseAppTypeService baseAppTypeService;

    @Autowired
    private AppService appService;

    /**
     * 查询分页列表
     *
     * @param request
     * @return
     */
    public BizResult<Pager<AppTypeListDTO>> getPageList(GetAppTypeListPageRequest request) {

        var pager = appTypeRepository.pageList(request);
        var data = AppTypeMapper.INSTANCE.toAppTypeListDTO(pager);
        return BizResultBuilder.Success(data);
    }

    /**
     * 查询详情
     *
     * @param request
     * @return
     */
    public BizResult<AppTypeDTO> getDetail(GetAppTypeRequest request) {

        var appType = appTypeRepository.getById(request.getId());

        if (appType == null) {
            return BizResultBuilder.Create(BizCodeEnum.DATA_IS_NULL);
        }

        var result = AppTypeMapper.INSTANCE.toAppTypeDTO(appType);
        var roleList = appTypeOpenRoleRepository.findListByAppTypeId(result.getId(), appType.getDevId());
        var roleIdList = roleList.stream().map(AppTypeOpenRole::getRoleId).collect(Collectors.toList());
        result.setRoleIdList(roleIdList);
        return BizResultBuilder.Success(result);
    }

    /**
     * 新增开发者应用类型
     *
     * @return
     */
    public BizResult<Boolean> add(AddAppTypeRequest request) {

        if (appTypeRepository.existsByName(request.getName(), null, request.getDevId())) {
            return BizResultBuilder.Fail("名称已存在");
        }

        var appType = AppTypeMapper.INSTANCE.toAppType(request);
        appType.setState(1);
        appType = appTypeRepository.addAppType(appType);

        // 保存开发者应用类型关联角色信息
        List<AppTypeOpenRole> roleList = new ArrayList<>(request.getRoleIdList().size());
        for (int index = 0; index < request.getRoleIdList().size(); index++) {
            var roleId = request.getRoleIdList().get(index);
            AppTypeOpenRole openRole = new AppTypeOpenRole();
            openRole.setRoleId(roleId);
            openRole.setAppTypeId(appType.getId());
            openRole.setDevId(request.getDevId());
            roleList.add(openRole);
        }
        appTypeOpenRoleRepository.insertBatch(roleList);

        return BizResultBuilder.Success(Boolean.TRUE);
    }

    /**
     * 更新开发者应用类型
     *
     * @return
     */
    public BizResult<Boolean> update(UpdateAppTypeRequest request) {

        if (appTypeRepository.existsByName(request.getName(), request.getId(), request.getDevId())) {
            return BizResultBuilder.Fail("名称已存在");
        }

        var appType = AppTypeMapper.INSTANCE.toAppType(request);
        appTypeRepository.updateAppType(appType);

        // 删除应用类型关联角色信息
        appTypeOpenRoleRepository.deleteByAppTypeIdAndDevId(request.getId(), request.getDevId());

        // 保存开发者应用类型关联角色信息
        List<AppTypeOpenRole> roleList = new ArrayList<>(request.getRoleIdList().size());
        for (int index = 0; index < request.getRoleIdList().size(); index++) {
            var roleId = request.getRoleIdList().get(index);
            AppTypeOpenRole openRole = new AppTypeOpenRole();
            openRole.setRoleId(roleId);
            openRole.setAppTypeId(appType.getId());
            openRole.setDevId(request.getDevId());
            roleList.add(openRole);
        }
        appTypeOpenRoleRepository.insertBatch(roleList);

        return BizResultBuilder.Success(Boolean.TRUE);
    }

    /**
     * 更新状态
     *
     * @return
     */
    public BizResult<Boolean> updateState(UpdateAppTypeStateRequest request) {

        if (request.getState() == 0 && appService.checkAppTypeHasExist(request.getId())) {
            return BizResultBuilder.Fail("应用管理已经关联该类型，请先删除关联关系");
        }

        var baseAppType = AppTypeMapper.INSTANCE.toAppType(request);
        appTypeRepository.updateState(baseAppType);
        return BizResultBuilder.Success(Boolean.TRUE);
    }

    /**
     * 查询已启用的应用类型列表
     *
     * @param devId
     * @return
     */
    public BizResult<List<AppTypeSimDTO>> getAppTypeListByDevId(long devId) {

        // 开发者自定义的应用类型
        var devAppTypeList = appTypeRepository.findListEnabledByDevId(devId);
        var devSimAppTypeList = AppTypeMapper.INSTANCE.toAppTypeSimDTO(devAppTypeList);
        return BizResultBuilder.Success(devSimAppTypeList);
    }

}
