package com.jdd.mallcoo.crm.risk.control.mp.service.common;

import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.dto.PermissionDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v3.UserBlackWhiteListRequest;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v3.UserSimpleListRequest;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v3.UserSimpleVO;
import com.jdd.mallcoo.crm.risk.control.mp.domain.ExportTaskSaveParam;
import com.jdd.mallcoo.crm.risk.control.mp.domain.UserBlackWhiteListParam;
import com.jdd.mallcoo.crm.risk.control.mp.domain.UserSimple;
import com.jdd.mallcoo.crm.risk.control.mp.domain.UserSimpleListParam;
import retrofit2.http.Body;
import retrofit2.http.POST;

import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-03
 */
public interface UserDataService {
    /**
     * 查询用户简要信息
     *
     * @param groupId   集团id
     * @param projectId 项目id
     * @param mobile    手机号
     * @return
     */
    UserSimple getUserSimple(Long groupId, Long projectId, @NotNull String mobile);

    /**
     * 查询用户简要信息
     *
     * @param groupId   集团id
     * @param projectId 项目id
     * @param userId    用户id
     * @return
     */
    UserSimple getUserSimple(Long groupId, Long projectId, Long userId);

    /**
     * 标记用户为黑白名单
     *
     * @param userId     用户id
     * @param groupId    集团id
     * @param blackWhite 名单类型，0：正常用户，1：黑名单，2：白名单
     * @return
     */
    boolean updateUserBlackWhite(Long userId, Long groupId, Integer blackWhite);

    /**
     * 查询用户的信息
     *
     * @param token
     * @return
     */
    CMSUserDTO getCurrentUser(String token);

    /**
     * 查询权限列表
     *
     * @param token
     * @return
     */
    List<PermissionDTO> getPermissions(String token);

    /**
     * 用户激活项目
     *
     * @param userId    用户id
     * @param projectId 项目id
     * @return
     */
    boolean activeProject(Long userId, Long projectId);

    /**
     * 标记用户为黑白名单,List操作
     *
     * @param request
     * @return
     */

    boolean updateUserBlackWhiteList(@Body UserBlackWhiteListParam request);


    /**
     * 查询用户简要信息-List
     * @return
     */

    List<UserSimple> getUserSimpleList(UserSimpleListParam request);

    boolean activeProjectList(List<Long> userIds, Long projectId);

    boolean exportTaskInsert(ExportTaskSaveParam param);
}
