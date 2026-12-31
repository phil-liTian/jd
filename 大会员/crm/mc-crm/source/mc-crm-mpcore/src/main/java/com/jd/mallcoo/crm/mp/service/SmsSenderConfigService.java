package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.SmsChannelEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.SmsSenderConfigPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.SmsSenderConfigWrapper;
import com.jd.mallcoo.crm.mp.repository.OrganizeRepository;
import com.jd.mallcoo.crm.mp.repository.ProjectRepository;
import com.jd.mallcoo.crm.mp.repository.SmsSenderConfigRepository;
import com.jd.mallcoo.crm.pojo.Organize;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.crm.pojo.SmsSenderConfig;
import com.jd.mallcoo.crm.pojo.json.SmsSenderConfigItem;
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
 * 短信发送配置服务
 *
 * @author YUANCHENGMAN
 * @date 2020-09-07
 */
@Service
public class SmsSenderConfigService {

    private static final String MC_OPEN_SENDER = "McOpenSender";

    @Resource
    private SmsSenderConfigRepository smsSenderConfigRepository;

    @Resource
    private ProjectRepository projectRepository;

    @Resource
    private OrganizeRepository organizeRepository;

    /**
     * 查询
     *
     * @param id 短信发送配置id
     * @return
     */
    public SmsSenderConfig getById(@NotNull Long id) {
        return smsSenderConfigRepository.selectById(id);
    }

    /**
     * 新增
     *
     * @param groupId    集团id
     * @param projectId  项目id
     * @param appId      应用id
     * @param publicKey  公钥
     * @param privateKey 私钥
     * @param apiUrl     接口地址
     * @param desc       描述
     * @return
     */
    public Long insert(Long groupId, Long projectId, String appId, String publicKey, String privateKey, String apiUrl, String desc) {
        if (groupId != null) {
            Organize organize = organizeRepository.selectById(groupId);
            organize = Optional.ofNullable(organize).orElseThrow(() -> new BizException(MpBizCodeEnum.ORGANIZE_NOT_EXISTS));
        }
        if (projectId != null) {
            Project project = projectRepository.selectById(projectId);
            project = Optional.ofNullable(project).orElseThrow(() -> new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS));
            groupId = project.getGroupId();
        }

        // 判断项目的配置是否存在
        SmsSenderConfig config = smsSenderConfigRepository.selectOneByGroupIdProjectId(groupId, projectId);
        if (config != null) {
            throw new BizException(MpBizCodeEnum.SMS_SENDER_CONFIG_ALREADY_EXISTS);
        }

        config = new SmsSenderConfig();
        config.setSmsChannel(String.valueOf(SmsChannelEnum.MallcooOpen.getCode()));
        config.setSenderClass(MC_OPEN_SENDER);
        config.setGroupId(groupId);
        config.setProjectId(projectId);
        SmsSenderConfigItem item = new SmsSenderConfigItem(appId, publicKey, privateKey, apiUrl, desc);
        config.setConfigItems(item);

        smsSenderConfigRepository.insert(config);
        return config.getId();
    }

    /**
     * 更新
     *
     * @param id         短信发送配置id
     * @param appId      应用id
     * @param publicKey  公钥
     * @param privateKey 私钥
     * @param apiUrl     接口地址
     * @param desc       描述
     * @return
     */
    public boolean update(@NotNull Long id, String appId, String publicKey, String privateKey, String apiUrl, String desc) {
        SmsSenderConfig config = smsSenderConfigRepository.selectById(id);
        if (config == null || config.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.SMS_SENDER_CONFIG_NOT_EXIST);
        }

        SmsSenderConfigItem item = new SmsSenderConfigItem(appId, publicKey, privateKey, apiUrl, desc);
        config.setConfigItems(item);

        return smsSenderConfigRepository.updateById(config);
    }

    /**
     * 更新状态
     *
     * @param id        短信发送配置id
     * @param bizStatus 状态，1-正常，2-冻结，3-删除
     * @return
     */
    public boolean updateBizStatus(@NotNull Long id, Integer bizStatus) {
        SmsSenderConfig smsSenderConfig = smsSenderConfigRepository.selectById(id);
        if (smsSenderConfig == null || smsSenderConfig.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.SMS_SENDER_CONFIG_NOT_EXIST);
        }

        smsSenderConfig.setBizStatus(bizStatus);
        return smsSenderConfigRepository.updateById(smsSenderConfig);
    }

    /**
     * 分页查询
     *
     * @param param 分页查询参数
     * @return
     */
    public Page<SmsSenderConfigWrapper> page(@NotNull SmsSenderConfigPageQueryParam param) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        if (!currentUser.getUserType().equals(CMSUserType.InnerUser.getCode())) {
            param.setAvailableGroupIds(Optional.ofNullable(currentUser.getGroupIdList()).orElse(new ArrayList<>()));
            param.setAvailableProjectId(Optional.ofNullable(currentUser.getMallIdList()).orElse(new ArrayList<>()));
        }

        List<SmsSenderConfigWrapper> list = smsSenderConfigRepository.selectPage(param);
        long totalCount = smsSenderConfigRepository.selectCount(param);
        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }
}
