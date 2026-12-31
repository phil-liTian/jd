package com.jd.mallcoo.open.core.mongo.open.service;

import com.jd.mallcoo.open.common.utils.IDHelper;
import com.jd.mallcoo.open.contract.service.dto.OpenUserDTO;
import com.jd.mallcoo.open.contract.utils.BizResultBuilder;
import com.jd.mallcoo.open.core.mongo.open.mapper.OAuthMapper;
import com.jd.mallcoo.open.repository.open.ext.OpenUserRepository;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import com.jd.mallcoo.open.model.mongo.open.ext.entity.OpenUser;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import java.util.List;

/**
 * 开放平台关联用户信息
 *
 * @author zhangzhiheng19
 */
@Service
public class OpenUserService {

    @Autowired
    private OpenUserRepository openUserRepository;

    /**
     * 新增用户
     *
     * @param openUser
     * @return
     */
    public OpenUser addOpenUser(OpenUser openUser) {

        String id = openUser.getUserId().toString() + openUser.getType().toString() + openUser.getProjectId().toString()
                + openUser.getDevId().toString();

        if (StringUtils.hasLength(openUser.getThirdPartySysTypeId())) {
            id = id + openUser.getThirdPartySysTypeId();
        }

        openUser.setId(id);
        openUser.setOpenUserId(IDHelper.getBy16());
        return openUserRepository.addOpenUser(openUser);
    }

    /**
     * 查询OpenUser信息
     *
     * @param userId    用户ID
     * @param projectId 集团ID（项目ID）SP_Mall.ProjectConfig.ID
     * @param devId     开发者ID
     * @return
     */
    public OpenUser getByUserIdAndDevIdAndProjectId(Long userId, Long devId, Long projectId) {

        return openUserRepository.getByUserIdAndDevIdAndProjectId(userId, devId, projectId);
    }

    /**
     * 获取用户信息（根据UserID + TPSTID + UserType.SP_Lapp（默认））
     */
    public OpenUser getByUserIdAndTpstId(Long userId, String tpstId) {

        return openUserRepository.getByUserIdAndTpstId(userId, tpstId);
    }

    /**
     * 根据UserID + UserType.SP_Lapp（默认） + DevID 获取其对应的OpenUser
     */
    public OpenUser getByUserIdAndDevId(Long userId, Long devId) {

        return openUserRepository.getByUserIdAndDevId(userId, devId);
    }

    /**
     * 根据UserID + UserType.SP_Lapp（默认） + DevID 获取其对应的OpenUser
     */
    public OpenUser getByOpenUserIdAndDevId(String openUserId, Long devId) {

        return openUserRepository.getByOpenUserIdAndDevId(openUserId, devId);
    }

    /**
     * 根据 openUserId 查询 OpenUser
     */
    public OpenUser getOpenUserByOpenUserId(String openUserId) {

        return openUserRepository.getByOpenUserId(openUserId);
    }

    /**
     * 根据 openUserId 查询 OpenUser
     */
    public BizResult<OpenUserDTO> getOpenUserByOpenUid(String openUserId) {

        var openUser = openUserRepository.getByOpenUserId(openUserId);
        if (openUser == null) {
            return BizResultBuilder.Create(BizCodeEnum.USER_IS_NULL);
        }

        var openUserDTO = OAuthMapper.INSTANCE.toOpenUserDTO(openUser);
        return BizResultBuilder.Success(openUserDTO);
    }

    /**
     * 根据 openUserId列表 查询 OpenUser列表
     */
    public BizResult<List<OpenUserDTO>> getOpenUserByOpenUids(List<String> openUserIdList) {

        var openUserList = openUserRepository.findListByOpenUserIds(openUserIdList);
        var openUserDTOList = OAuthMapper.INSTANCE.toOpenUserDTO(openUserList);
        return BizResultBuilder.Success(openUserDTOList);
    }

}
