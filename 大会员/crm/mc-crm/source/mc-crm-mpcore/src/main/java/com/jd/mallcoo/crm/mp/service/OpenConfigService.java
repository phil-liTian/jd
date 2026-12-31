package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.OpenConfigPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.OpenConfigWrapper;
import com.jd.mallcoo.crm.mp.repository.OpenConfigRepository;
import com.jd.mallcoo.crm.mp.repository.OrganizeRepository;
import com.jd.mallcoo.crm.mp.repository.ProjectRepository;
import com.jd.mallcoo.crm.pojo.OpenConfig;
import com.jd.mallcoo.crm.pojo.Organize;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.crm.pojo.json.OpenConfigItem;
import com.jd.mallcoo.mp.user.auth.enums.CMSUserType;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import javax.validation.constraints.NotNull;
import java.util.ArrayList;
import java.util.List;
import java.util.Optional;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-07
 */
@Service
public class OpenConfigService {

    @Resource
    private OpenConfigRepository openConfigRepository;

    @Resource
    private ProjectRepository projectRepository;

    @Resource
    private OrganizeRepository organizeRepository;

    /**
     * 查询
     *
     * @param id 开放平台配置id
     * @return
     */
    public OpenConfig getById(@NotNull Long id) {
        return openConfigRepository.selectById(id);
    }

    /**
     * 新增
     *
     * @param groupId      集团id
     * @param projectId    项目id
     * @param platformType 平台类型
     * @param appId        应用id
     * @param publicKey    公钥
     * @param privateKey   私钥
     * @param apiUrl       接口地址
     * @param desc         描述
     * @return
     */
    public Long insert(Long groupId, Long projectId, Integer platformType, String appId, String publicKey, String privateKey, String apiUrl, String desc) {
        if (groupId != null) {
            Organize organize = organizeRepository.selectById(groupId);
            organize = Optional.ofNullable(organize).orElseThrow(() -> new BizException(MpBizCodeEnum.ORGANIZE_NOT_EXISTS));
        }
        if (projectId != null) {
            Project project = projectRepository.selectById(projectId);
            project = Optional.ofNullable(project).orElseThrow(() -> new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS));
            groupId = project.getGroupId();
        }

        OpenConfig config = openConfigRepository.selectOneByGroupIdProjectId(groupId, projectId);
        if (config != null) {
            throw new BizException(MpBizCodeEnum.OPEN_CONFIG_ALREADY_EXISTS);
        }

        config = new OpenConfig();
        config.setGroupId(groupId);
        config.setProjectId(projectId);
        config.setPlatformType(platformType);
        OpenConfigItem item = new OpenConfigItem(appId, publicKey, privateKey, apiUrl, desc);
        config.setConfigItems(item);

        openConfigRepository.insert(config);
        return config.getId();
    }

    /**
     * 更新
     *
     * @param id         开放平台配置id
     * @param appId      应用id
     * @param publicKey  公钥
     * @param privateKey 私钥
     * @param apiUrl     接口地址
     * @param desc       描述
     * @return
     */
    public boolean update(@NotNull Long id, String appId, String publicKey, String privateKey, String apiUrl, String desc) {
        OpenConfig config = openConfigRepository.selectById(id);
        if (config == null || config.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.OPEN_CONFIG_NOT_EXISTS);
        }

        OpenConfigItem item = new OpenConfigItem(appId, publicKey, privateKey, apiUrl, desc);
        config.setConfigItems(item);

        return openConfigRepository.updateById(config);
    }

    /**
     * 更新状态
     *
     * @param id        开放平台配置id
     * @param bizStatus 状态，1-正常，2-冻结，3-删除
     * @return
     */
    public boolean updateBizStatus(@NotNull Long id, Integer bizStatus) {
        OpenConfig openConfig = openConfigRepository.selectById(id);
        if (openConfig == null) {
            throw new BizException(MpBizCodeEnum.OPEN_CONFIG_NOT_EXISTS);
        }
        openConfig.setBizStatus(bizStatus);
        return openConfigRepository.updateById(openConfig);
    }

    /**
     * 分页查询
     *
     * @param param 分页查询参数
     * @return
     */
    public Page<OpenConfigWrapper> page(@NotNull OpenConfigPageQueryParam param) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        if (!currentUser.getUserType().equals(CMSUserType.InnerUser.getCode())) {
            param.setAvailableGroupIds(Optional.ofNullable(currentUser.getGroupIdList()).orElse(new ArrayList<>()));
            param.setAvailableProjectId(Optional.ofNullable(currentUser.getMallIdList()).orElse(new ArrayList<>()));
        }

        long totalCount = openConfigRepository.selectCount(param);
        List<OpenConfigWrapper> list = null;
        if (totalCount > 0) {
            list = openConfigRepository.selectPage(param);
        }
        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }
}
