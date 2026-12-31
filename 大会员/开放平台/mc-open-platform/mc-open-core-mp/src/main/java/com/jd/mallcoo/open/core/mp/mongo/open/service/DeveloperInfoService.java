package com.jd.mallcoo.open.core.mp.mongo.open.service;

import com.jd.mallcoo.open.contract.mpapi.AddDeveloperInfoRequest;
import com.jd.mallcoo.open.contract.mpapi.GetDeveloperInfoListPageRequest;
import com.jd.mallcoo.open.contract.mpapi.UpdateDeveloperInfoRequest;
import com.jd.mallcoo.open.contract.mpapi.UpdateDeveloperInfoStateRequest;
import com.jd.mallcoo.open.contract.mpapi.dto.DeveloperInfoDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.DeveloperInfoListDTO;
import com.jd.mallcoo.open.contract.utils.BizResultBuilder;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.core.mp.mongo.open.mapper.DeveloperInfoMapper;
import com.jd.mallcoo.open.repository.open.DeveloperInfoRepository;
import com.jd.mallcoo.open.repository.open.DeveloperRoleRepository;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import com.jd.mallcoo.open.model.mongo.open.entity.DeveloperInfo;
import com.jd.mallcoo.open.model.mongo.open.entity.DeveloperRole;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 开发者管理
 *
 * @author zhangzhiheng19
 */
@Service
public class DeveloperInfoService {

    @Autowired
    private DeveloperRoleRepository developerRoleRepository;

    @Autowired
    private DeveloperInfoRepository developerInfoRepository;

    /**
     * 查询分页列表
     *
     * @param request
     * @return
     */
    public BizResult<Pager<DeveloperInfoListDTO>> getPageList(GetDeveloperInfoListPageRequest request) {

        var pager = developerInfoRepository.pageList(request);
        var data = DeveloperInfoMapper.INSTANCE.toDeveloperInfoPager(pager);
        return BizResultBuilder.Success(data);
    }

    /**
     * 查询详情
     *
     * @param id
     * @return
     */
    public BizResult<DeveloperInfoDTO> getDetail(long id) {

        var developerInfo = developerInfoRepository.getById(id);

        if (developerInfo == null) {
            return BizResultBuilder.Create(BizCodeEnum.DATA_IS_NULL);
        }

        var result = DeveloperInfoMapper.INSTANCE.toDeveloperInfoDTO(developerInfo);
        var roleList = developerRoleRepository.findListByDevId(result.getId());
        var roleIdList = roleList.stream().map(DeveloperRole::getRoleId).collect(Collectors.toList());
        result.setRoleIdList(roleIdList);
        return BizResultBuilder.Success(result);
    }

    /**
     * 新增开发者
     *
     * @return
     */
    public BizResult<Boolean> add(AddDeveloperInfoRequest request) {

        var developerInfo = DeveloperInfoMapper.INSTANCE.toDeveloperInfo(request);
        developerInfo.setState(1);
        developerInfo = developerInfoRepository.addDeveloperInfo(developerInfo);

        // 保存开发者关联角色信息
        List<DeveloperRole> roleList = new ArrayList<>(request.getRoleIdList().size());
        for (int index = 0; index < request.getRoleIdList().size(); index++) {
            var roleId = request.getRoleIdList().get(index);
            DeveloperRole role = new DeveloperRole();
            role.setRoleId(roleId);
            role.setDevId(developerInfo.getId());
            roleList.add(role);
        }
        developerRoleRepository.insertBatch(roleList);

        return BizResultBuilder.Success(Boolean.TRUE);
    }

    /**
     * 保存开发者
     *
     * @return
     */
    public BizResult<Boolean> update(UpdateDeveloperInfoRequest request) {

        var developerInfo = DeveloperInfoMapper.INSTANCE.toDeveloperInfo(request);
        developerInfoRepository.updateDeveloperInfo(developerInfo);
        // 删除基础应用类型关联角色信息
        developerRoleRepository.deleteByDevId(request.getId());

        // 保存开发者关联角色信息
        List<DeveloperRole> roleList = new ArrayList<>(request.getRoleIdList().size());
        for (int index = 0; index < request.getRoleIdList().size(); index++) {
            var roleId = request.getRoleIdList().get(index);
            DeveloperRole role = new DeveloperRole();
            role.setRoleId(roleId);
            role.setDevId(developerInfo.getId());
            roleList.add(role);
        }
        developerRoleRepository.insertBatch(roleList);

        return BizResultBuilder.Success(Boolean.TRUE);
    }

    /**
     * 更新状态
     *
     * @return
     */
    public BizResult<Boolean> updateState(UpdateDeveloperInfoStateRequest request) {

        var developerInfo = DeveloperInfoMapper.INSTANCE.toDeveloperInfo(request);
        developerInfoRepository.updateState(developerInfo);
        return BizResultBuilder.Success(Boolean.TRUE);
    }

    /**
     * 获取开发者关联角色id列表
     *
     * @param devId
     * @return
     */
    public List<Long> getDeveloperRoleIdList(long devId) {

        var roleList = developerRoleRepository.findListByDevId(devId);
        var roleIdList = roleList.stream().map(DeveloperRole::getRoleId).collect(Collectors.toList());
        return roleIdList;
    }

    /**
     * 查询已启用开发者下拉列表
     *
     * @return
     */
    public BizResult<List<DeveloperInfoListDTO>> getEnableList() {

        var list = developerInfoRepository.findListEnabled();
        var data = DeveloperInfoMapper.INSTANCE.toDeveloperInfoList(list);
        return BizResultBuilder.Success(data);
    }

    /**
     * 查询开发者列表
     *
     * @param devId
     * @return
     */
    public List<DeveloperInfo> getList(Long devId) {

        return developerInfoRepository.findListByDevId(devId);
    }

    /**
     * 查询开发者列表
     *
     * @param devIdList
     * @return
     */
    public List<DeveloperInfo> getList(List<Long> devIdList) {

        return developerInfoRepository.findListByDevIds(devIdList);
    }

    /**
     * 校验角色id是否已关联开发者
     *
     * @param roleId
     * @return
     */
    public boolean checkRoleIdHasExists(long roleId) {

        return developerRoleRepository.existsByRoleId(roleId);
    }
}
