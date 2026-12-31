package com.jd.mallcoo.crm.service;

import com.baomidou.mybatisplus.core.metadata.IPage;
import com.jd.mallcoo.common.core.userinfochangehistory.UserInfoChangeBiz;
import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.common.utils.DateUtil;
import com.jd.mallcoo.crm.contract.request.*;
import com.jd.mallcoo.crm.contract.response.dto.*;
import com.jd.mallcoo.crm.enums.*;
import com.jd.mallcoo.crm.objmapping.ConsumeSkuMapping;
import com.jd.mallcoo.crm.objmapping.UserInfoMapping;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.crm.repository.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.math.BigDecimal;
import java.util.*;
import java.util.stream.Collectors;

@Service
public class UserInfoService {

    @Autowired
    private UserInfoChangeHistoryRepository userInfoChangeHistoryRepository;
    @Autowired
    private UserInfoChangeItemRepository userInfoChangeItemRepository;
    @Autowired
    private ProjectRepository projectRepository;
    @Autowired
    private UserRepository userRepository;
    @Autowired
    private UserInfoChangeBiz userInfoChangeBiz;

    /**
     * 查询用户资料修改记录
     *
     * @param request
     * @return
     */
    public BizResult<Page<UserInfoChangeHistoryDTO>> getUserInfoChangeHistory(GetUserInfoChangeHistoryRequest request) {
        BizResult<Page<UserInfoChangeHistoryDTO>> result = new BizResult<>();
        var data= new Page<UserInfoChangeHistoryDTO>(request.getPageIndex(), request.getPageSize(), 0, new ArrayList<>());
        //region 接口参数验证
        if (request.getProjectId() == 0 || (request.getUserId() == 0)) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), BizCodeEnum.PARAMS_ERROR.getDesc());
        }
        //endregion
        Project project = projectRepository.selectById(request.getProjectId());
        if (project.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
            return new BizResult(BizCodeEnum.PROJECT_NOT_NORMAL.getCode(), BizCodeEnum.PROJECT_NOT_NORMAL.getDesc());
        }
        //region 获取用户
        User user = userRepository.selectNormalUserByGroupIdAndUserID(project.getGroupId(), request.getUserId());
        if (user == null) {

            return new BizResult(BizCodeEnum.USER_NOT_NORMAL.getCode(), BizCodeEnum.USER_NOT_NORMAL.getDesc());
        }
        //endregion

        long totalCount = userInfoChangeHistoryRepository.getHistoryCount( user.getId(), request.getCreateTimeStart(), request.getCreateTimeEnd(),request.getModifySource());
        data.setTotalCount(totalCount);
        if (totalCount == 0) {
            result.setData(data);
            return result;
        }

        IPage<UserInfoChangeHistory> historyIPage = userInfoChangeHistoryRepository.selectHistoryList(
                 user.getId(), request.getCreateTimeStart(), request.getCreateTimeEnd(),request.getModifySource(), request.getPageIndex(), request.getPageSize());
        List<UserInfoChangeHistory> historyList = historyIPage.getRecords();
        if (!CollectionUtils.isEmpty(historyList)) {
            var list= UserInfoMapping.INSTANCE.toChangeHistoryDtos(historyList);
            list.forEach(x -> x.autoFillEnumText());
            data.setList(list);
        }
        result.setData(data);
        return result;
    }

    /**
     * 查询用户资料修改记录明细
     *
     * @param request
     * @return
     */
    public BizResult<Page<UserInfoChangeItemDTO>> getUserInfoChangeItems(GetUserInfoChangeItemRequest request) {
        BizResult<Page<UserInfoChangeItemDTO>> result = new BizResult<>();
        var data= new Page<UserInfoChangeItemDTO>(request.getPageIndex(), request.getPageSize(), 0, new ArrayList<>());
        //region 接口参数验证
        if (request.getProjectId() == 0 || (request.getUserId() == 0)) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), BizCodeEnum.PARAMS_ERROR.getDesc());
        }
        //endregion
        Project project = projectRepository.selectById(request.getProjectId());
        if (project.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
            return new BizResult(BizCodeEnum.PROJECT_NOT_NORMAL.getCode(), BizCodeEnum.PROJECT_NOT_NORMAL.getDesc());
        }
        //region 获取用户
        User user = userRepository.selectNormalUserByGroupIdAndUserID(project.getGroupId(), request.getUserId());
        if (user == null) {

            return new BizResult(BizCodeEnum.USER_NOT_NORMAL.getCode(), BizCodeEnum.USER_NOT_NORMAL.getDesc());
        }
        //endregion

        long totalCount = userInfoChangeItemRepository.getItemCount( user.getId(), request.getHistoryId());
        data.setTotalCount(totalCount);
        if (totalCount == 0) {
            result.setData(data);
            return result;
        }

        IPage<UserInfoChangeItem> itemIPage = userInfoChangeItemRepository.selectItemList(
                user.getId(), request.getHistoryId(), request.getPageIndex(), request.getPageSize());
        List<UserInfoChangeItem> itemList = itemIPage.getRecords();
        if (!CollectionUtils.isEmpty(itemList)) {
            var list= UserInfoMapping.INSTANCE.toChangeItemsDtos(itemList);

            userInfoChangeBiz.autoFillValueDesc(list);
            data.setList(list);
        }
        result.setData(data);
        return result;
    }

}
