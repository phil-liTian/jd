package com.jd.mallcoo.crm.mp.service;

import com.alibaba.fastjson.JSONObject;
import com.alibaba.fastjson.serializer.SerializerFeature;
import com.jd.mallcoo.common.core.userinfochangehistory.UserInfoChangeBiz;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.contract.request.GetUserInfoChangeHistoryRequest;
import com.jd.mallcoo.crm.contract.request.GetUserInfoChangeItemRequest;
import com.jd.mallcoo.crm.contract.request.UpdateUserInfoRequest;
import com.jd.mallcoo.crm.contract.response.dto.Page;
import com.jd.mallcoo.crm.contract.response.dto.UserInfoChangeHistoryDTO;
import com.jd.mallcoo.crm.contract.response.dto.UserInfoChangeItemDTO;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.client.CrmServiceApi;
import com.jd.mallcoo.crm.mp.contract.request.MemberUpdateRequest;
import com.jd.mallcoo.crm.mp.domain.UserInfoUpdateParam;
import com.jd.mallcoo.crm.mp.objmapping.UserInfoMapping;
import com.jd.mallcoo.crm.mp.repository.UserInfoRepository;
import com.jd.mallcoo.crm.mp.repository.UserRepository;
import com.jd.mallcoo.crm.pojo.UserInfo;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import javax.validation.constraints.NotNull;
import java.time.LocalDate;

/**
 * 用户资料服务
 *
 * @author YUANCHENGMAN
 * @date 2020-09-02
 */
@Service
public class UserInfoService {

    @Resource
    private UserRepository userRepository;

    @Resource
    private UserInfoRepository userInfoRepository;

    @Autowired
    private UserInfoChangeBiz userInfoChangeBiz;

    @Resource
    private CrmServiceApi crmServiceApi;

    /**
     * 查询用户信息
     *
     * @param userId 用户id
     * @return
     */
    public UserInfo getUserInfoByUserId(@NotNull Long userId) {
        UserInfo userInfo = userInfoRepository.getUserInfoByUserId(userId);
        setAge(userInfo);
        return userInfo;
    }

    /**
     * 通过手机号查询用户资料
     *
     * @param mobile 手机号
     * @return
     */
    public UserInfo getUserInfoByMobile(@NotNull Long groupId, @NotNull String mobile) {
        UserInfo userInfo = userInfoRepository.selectByMobile(groupId, mobile);
        setAge(userInfo);
        return userInfo;
    }

    /**
     * 更新会员资料
     *
     * @param param 更新参数
     * @return
     */
    public boolean update(@NotNull UserInfoUpdateParam param) {
        var oldUserInfo=userInfoRepository.getUserInfoByUserId(param.getUserId());

        UserInfo userInfo = UserInfoMapping.INSTANCE.toUserInfo(param);
        int rows = userInfoRepository.updateById(userInfo);
        if (rows != 1) {
            throw new BizException(MpBizCodeEnum.USER_INFO_NOT_EXISTS);
        }

        //记录用户资料变更记录
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        userInfoChangeBiz.userInfoChangeHistory(userInfo,oldUserInfo,1,user.getId(),user.getName());

        return true;
    }

    private void setAge(UserInfo userInfo) {
        if (userInfo != null) {
            Integer birthYear = userInfo.getBirthYear();
            if (birthYear == null) {
                LocalDate birthday = userInfo.getBirthday();
                if (birthday != null) {
                    birthYear = birthday.getYear();
                }
            }

            if (birthYear != null) {
                userInfo.setAge(LocalDate.now().getYear() - birthYear);
            }
        }
    }

    /**
     * 查询用户资料修改记录
     *
     * @param request 更新参数
     * @return
     */
    public BizResult<Page<UserInfoChangeHistoryDTO>> getUserInfoChangeHistory(@NotNull GetUserInfoChangeHistoryRequest request) {

        if(request.getProjectId()==null)
        {
            var user=userRepository.selectById(request.getUserId());
            request.setProjectId(user.getProjectId());
        }

        ResultVO<BizResult<Page<UserInfoChangeHistoryDTO>>> resultResultVO = crmServiceApi.getUserInfoChangeHistory(request);
        if (resultResultVO.code == 1) {
            return resultResultVO.data;
        }

        return new BizResult();
    }

    /**
     * 查询用户资料修改记录明细
     *
     * @param request 更新参数
     * @return
     */
    public BizResult<Page<UserInfoChangeItemDTO>> getUserInfoChangeItems(@NotNull GetUserInfoChangeItemRequest request) {

        if(request.getProjectId()==null)
        {
            var user=userRepository.selectById(request.getUserId());
            request.setProjectId(user.getProjectId());
        }
        
        ResultVO<BizResult<Page<UserInfoChangeItemDTO>>> resultResultVO = crmServiceApi.getUserInfoChangeItems(request);
        if (resultResultVO.code == 1) {
            return resultResultVO.data;
        }

        return new BizResult();
    }
}
