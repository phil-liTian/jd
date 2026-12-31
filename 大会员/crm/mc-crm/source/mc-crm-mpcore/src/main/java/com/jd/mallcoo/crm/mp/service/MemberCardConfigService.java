package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.common.core.message.MessageBuilder;
import com.jd.mallcoo.common.core.message.MessageKeeperContext;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.business.CheckValidBizService;
import com.jd.mallcoo.crm.mp.contract.request.GetMCConfigsByProjectRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberCardConfigDTO;
import com.jd.mallcoo.crm.mp.domain.MemberCardConfigInsertParam;
import com.jd.mallcoo.crm.mp.domain.MemberCardConfigUpdateParam;
import com.jd.mallcoo.crm.mp.domain.MemberCardConfigWrapper;
import com.jd.mallcoo.crm.mp.objmapping.MemberCardConfigMapping;
import com.jd.mallcoo.crm.mp.repository.MemberCardConfigRepository;
import com.jd.mallcoo.crm.mp.repository.MemberRepository;
import com.jd.mallcoo.crm.mp.repository.ProjectRepository;
import com.jd.mallcoo.crm.pojo.Member;
import com.jd.mallcoo.crm.pojo.MemberCardConfig;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import javax.validation.constraints.NotNull;
import java.text.MessageFormat;
import java.util.List;

/**
 * 会员等级配置服务
 *
 * @author YUANCHENGMAN
 * @date 2020-09-03
 */
@Service
public class MemberCardConfigService {
    @Resource
    private MemberCardConfigRepository memberCardConfigRepository;

    @Resource
    private MemberRepository memberRepository;

    @Resource
    private ProjectRepository projectRepository;

    @Resource
    private CheckValidBizService checkValidBizService;

    @Autowired
    private MessageKeeperContext messageKeeperContext;

    @Value("${img.baseurl:null}")
    private String imgBaseUrl;

    @Value("${img.folder:null}")
    private String imgFolder;

    /**
     * 查询会员池下的会员等级配置
     *
     * @param businessPoolId 会员池id
     * @param bizStatus      状态
     * @return
     */
    public List<MemberCardConfig> getByBusinessPoolId(Long businessPoolId, Integer bizStatus) {
        List<MemberCardConfig> memberCardConfigs = memberCardConfigRepository.selectByBusinessPoolId(businessPoolId, bizStatus);
        String photoPrefix = MessageFormat.format("{0}{1}/", StringUtils.appendIfMissing(imgBaseUrl, "/"), imgFolder);
        memberCardConfigs.forEach(t ->
        {
            String photoPath = t.getPhoto().replace(imgFolder, "").replace("/", "");
            t.setPhoto(StringUtils.prependIfMissing(photoPath, photoPrefix));
        });
        return memberCardConfigs;
    }

    /**
     * 查询会员池下的会员等级配置
     *
     * @param businessPoolId 会员池id
     * @return
     */
    public List<MemberCardConfig> getDeletedByBusinessPoolId(Long businessPoolId) {
        return memberCardConfigRepository.selectByBusinessPoolId(businessPoolId, BizStatusEnum.DELETED.getCode());
    }

    /**
     * 查询项目下的所有可用会员等级
     *
     * @param request 接口入参
     * @return
     */
    public BizResult<List<MemberCardConfigDTO>> getListByProjectId(GetMCConfigsByProjectRequest request) {
        List<MemberCardConfig> memberCardConfigs = memberCardConfigRepository.selectListByProject(request.getGroupId(), request.getProjectId());
        List<MemberCardConfigDTO> dto = MemberCardConfigMapping.INSTANCE.toDTO(memberCardConfigs);
        return new BizResult<>(dto);
    }


    /**
     * 查询有效会员等级
     *
     * @param id 会员等级id
     * @return
     */
    public MemberCardConfig getNormalById(Long id) {
        return memberCardConfigRepository.selectById(id);
    }

    /**
     * 新增会员等级配置
     *
     * @param param 新增参数
     * @return 返回新增的id
     */
    public BizResult<Long> insert(@NotNull Long groupId, Long projectId, MemberCardConfigInsertParam param) {
        checkValidBizService.checkOrganizeValid(groupId, projectId);

        // 判断 cardLevel 是否存在
        checkMemberCardLevel(param.getGroupId(), param.getMemberPoolId(), param.getCardLevel());
        checkMemberCardTitle(param.getGroupId(), param.getMemberPoolId(), param.getTitle(), null);

        // 重置默认卡等级
        if (param.getIsDefault() != null && param.getIsDefault().equals(1)) {
            MemberCardConfig defaultConfig = memberCardConfigRepository.selectDefaultConfig(param.getGroupId(), param.getMemberPoolId());
            if (defaultConfig != null) {
                defaultConfig.setIsDefault(0);
                memberCardConfigRepository.updateById(defaultConfig);

                messageKeeperContext.getKeeper(MessageTypeEnum.MEMBER_CARD_CONFIG_CHANGE_EVENT)
                        .save(MessageBuilder.buildMemberCardTypeChangeEvent(defaultConfig));
            }
        }

        MemberCardConfig config = new MemberCardConfig();
        config.setGroupId(param.getGroupId());
        config.setMemberPoolId(param.getMemberPoolId());
        config.setTitle(param.getTitle());
        config.setCode(param.getCode());
        config.setCardLevel(param.getCardLevel());
        config.setIsDefault(param.getIsDefault());
        config.setPhoto(StringUtils.removeStart(param.getPhoto(), "/"));

        memberCardConfigRepository.insert(config);

        messageKeeperContext.getKeeper(MessageTypeEnum.MEMBER_CARD_CONFIG_CHANGE_EVENT)
                .save(MessageBuilder.buildMemberCardTypeChangeEvent(config));

        return new BizResult<>(config.getId());
    }

    private void checkMemberCardTitle(Long groupId, Long memberPoolId, String title, Long memberCardConfigId) {
        MemberCardConfig config = memberCardConfigRepository.selectByTitle(groupId, memberPoolId, title);
        if (config != null && !config.getId().equals(memberCardConfigId)) {
            throw new BizException(MpBizCodeEnum.MEMBER_CARD_CONFIG_TITLE_EXISTS);
        }
    }

    /**
     * 更新会员等级配置
     *
     * @param param 更新参数
     * @return
     */
    //@Transactional(rollbackFor = Exception.class)
    public boolean update(@NotNull Long groupId, Long projectId, MemberCardConfigUpdateParam param) {
        checkValidBizService.checkOrganizeValid(groupId, projectId);

        MemberCardConfig memberCardConfig = memberCardConfigRepository.selectById(param.getId());
        if (memberCardConfig == null) {
            throw new BizException(MpBizCodeEnum.MEMBER_CARD_CONFIG_NOT_EXISTS);
        }
        // 判断 cardLevel 是否存在
        MemberCardConfig originConfig = memberCardConfigRepository.selectByCardLevel(memberCardConfig.getGroupId(), memberCardConfig.getMemberPoolId(), param.getCardLevel());
        if (originConfig != null && !originConfig.getId().equals(memberCardConfig.getId())) {
            throw new BizException(MpBizCodeEnum.MEMBER_CARD_CONFIG_CARD_LEVEL_EXISTS);
        }

        checkMemberCardTitle(memberCardConfig.getGroupId(), memberCardConfig.getMemberPoolId(), param.getTitle(), param.getId());

        // 重置默认卡等级

        if (param.getIsDefault() != null && param.getIsDefault().equals(1) && memberCardConfig.getIsDefault() == 0) {
            MemberCardConfig defaultConfig = memberCardConfigRepository.selectDefaultConfig(memberCardConfig.getGroupId(), memberCardConfig.getMemberPoolId());
            if (defaultConfig != null) {
                defaultConfig.setIsDefault(0);
                memberCardConfigRepository.updateById(defaultConfig);

                messageKeeperContext.getKeeper(MessageTypeEnum.MEMBER_CARD_CONFIG_CHANGE_EVENT)
                        .save(MessageBuilder.buildMemberCardTypeChangeEvent(defaultConfig));
            }
        }

        memberCardConfig.setTitle(param.getTitle());
        memberCardConfig.setCode(param.getCode());
        memberCardConfig.setCardLevel(param.getCardLevel());
        memberCardConfig.setIsDefault(param.getIsDefault());
        memberCardConfig.setPhoto(StringUtils.removeStart(param.getPhoto(), "/"));

        memberCardConfigRepository.updateById(memberCardConfig);

        messageKeeperContext.getKeeper(MessageTypeEnum.MEMBER_CARD_CONFIG_CHANGE_EVENT)
                .save(MessageBuilder.buildMemberCardTypeChangeEvent(memberCardConfig));

        return true;
    }

    /**
     * 删除会员等级配置
     *
     * @param groupId
     * @param projectId
     * @param id        会员等级配置id
     * @return
     */
    public boolean delete(@NotNull Long groupId, Long projectId, Long id) {
        checkValidBizService.checkOrganizeValid(groupId, projectId);

        MemberCardConfig memberCardConfig = memberCardConfigRepository.selectById(id);
        if (memberCardConfig == null) {
            throw new BizException(MpBizCodeEnum.MEMBER_CARD_CONFIG_NOT_EXISTS);
        }
        if (memberCardConfig.getIsDefault().equals(1)) {
            throw new BizException(MpBizCodeEnum.MEMBER_CARD_CONFIG_DEFAULT_LEVEL_CANNOT_DELETED);
        }

        if (isExistMemberByMemberCardConfigId(id, memberCardConfig.getMemberPoolId(), memberCardConfig.getGroupId())) {
            throw new BizException(MpBizCodeEnum.MEMBER_CARD_CONFIG_EXIST_MEMBER);
        }

        memberCardConfig.setBizStatus(BizStatusEnum.DELETED.getCode());
        memberCardConfigRepository.updateById(memberCardConfig);

        messageKeeperContext.getKeeper(MessageTypeEnum.MEMBER_CARD_CONFIG_CHANGE_EVENT)
                .save(MessageBuilder.buildMemberCardTypeChangeEvent(memberCardConfig));

        return true;
    }

    /**
     * 查询集团下的会员池及会员等级配置
     *
     * @param groupId   集团id
     * @param projectId 项目id
     * @return
     */
    public List<MemberCardConfigWrapper> getMemberPoolInclude(Long groupId, Long projectId) {
        if ((groupId == null || groupId < 0L) && projectId != null && projectId > 0L) {
            Project project = projectRepository.getById(projectId);
            groupId = project.getGroupId();
        }
        return memberCardConfigRepository.selectMemberPoolIncludeByGroupId(groupId);
    }

    private boolean isExistMemberByMemberCardConfigId(Long id, Long memberPoolId, Long groupId) {
        Member member = memberRepository.selectByMemberCardConfigId(id, memberPoolId, groupId);
        return member != null;
    }

    private void checkMemberCardLevel(Long groupId, Long memberPoolId, Integer cardLevel) {
        MemberCardConfig originConfig = memberCardConfigRepository.selectByCardLevel(groupId, memberPoolId, cardLevel);
        if (originConfig != null) {
            throw new BizException(MpBizCodeEnum.MEMBER_CARD_CONFIG_CARD_LEVEL_EXISTS);
        }
    }
}
