package com.jd.mallcoo.open.core.mp.mongo.open.service;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.open.common.exception.BizException;
import com.jd.mallcoo.open.contract.mpapi.*;
import com.jd.mallcoo.open.contract.mpapi.dto.ApiDocDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.ApiNotifyDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.ApiNotifyListDTO;
import com.jd.mallcoo.open.contract.mpapi.pojo.NotifyParam;
import com.jd.mallcoo.open.contract.proxy.client.DocumentService;
import com.jd.mallcoo.open.contract.proxy.request.DocumentRequest;
import com.jd.mallcoo.open.contract.utils.BizResultBuilder;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.core.mp.mongo.open.mapper.ApiNotifyMapper;
import com.jd.mallcoo.open.repository.open.ApiNotifyParamRepository;
import com.jd.mallcoo.open.repository.open.ApiNotifyRepository;
import com.jd.mallcoo.open.repository.open.AppNotifyRepository;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiNotify;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiNotifyParam;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

/**
 * 通知业务管理
 *
 * @author zhangzhiheng19
 */
@Service
public class ApiNotifyService {

    @Autowired
    private ApiNotifyRepository apiNotifyRepository;

    @Autowired
    private ApiNotifyParamRepository apiNotifyParamRepository;

    @Autowired
    private DocumentService documentService;

    @Autowired
    private MarkdownService markdownService;

    @Autowired
    private AppNotifyRepository appNotifyRepository;

    /**
     * 查询分页列表
     *
     * @param request
     */
    public BizResult<Pager<ApiNotifyListDTO>> getPageList(GetApiNotifyListPageRequest request) {

        var pager = apiNotifyRepository.pageList(request);
        return BizResultBuilder.Success(ApiNotifyMapper.INSTANCE.toApiNotifyListDTO(pager));
    }

    /**
     * 查询通知下拉列表
     *
     * @param status
     */
    public BizResult<List<ApiNotifyListDTO>> getList(Integer status) {

        var list = apiNotifyRepository.findListByStatus(status);
        return BizResultBuilder.Success(ApiNotifyMapper.INSTANCE.toApiNotifyListDTO(list));
    }

    /**
     * 查询所有通知列表
     */
    public List<ApiNotify> getAllList() {

        return apiNotifyRepository.listAll();
    }

    /**
     * 查询详情
     *
     * @param id 业务id
     * @return
     */
    public BizResult<ApiNotifyDTO> getDetail(Long id) {

        var apiNotify = apiNotifyRepository.getById(id);
        if (apiNotify == null) {
            return BizResultBuilder.Create(BizCodeEnum.DATA_IS_NULL);
        }

        var apiNotifyDTO = ApiNotifyMapper.INSTANCE.toApiNotifyDTO(apiNotify);

        // 通知参数
        var apiNotifyParamList = apiNotifyParamRepository.findListByRefNotifyId(id);
        var notifyParamList = buildNotifyParamList(apiNotifyParamList);
        apiNotifyDTO.setNotifyParamList(notifyParamList);
        return BizResultBuilder.Success(apiNotifyDTO);
    }

    /**
     * 组装参数列表
     *
     * @param apiNotifyParamList
     * @return
     */
    private List<NotifyParam> buildNotifyParamList(List<ApiNotifyParam> apiNotifyParamList) {

        if (CollectionUtils.isEmpty(apiNotifyParamList)) {
            return Collections.emptyList();
        }

        // 找出请求参数的根节点，即parentId为空的
        var rootParamList = new ArrayList<ApiNotifyParam>(apiNotifyParamList.size());
        var result = new ArrayList<NotifyParam>();

        var iterator = apiNotifyParamList.iterator();
        while (iterator.hasNext()) {
            var apiParam = iterator.next();
            if (apiParam.getParentId() == null) {
                rootParamList.add(apiParam);
                iterator.remove();
            }
        }

        // 递归组装子参数children
        rootParamList.forEach(rootParam -> {
            var param = ApiNotifyMapper.INSTANCE.toNotifyParam(rootParam);
            getParamRecursive(param, apiNotifyParamList);
            result.add(param);
        });

        return result;
    }

    /**
     * 递归组装子参数children
     */
    private NotifyParam getParamRecursive(NotifyParam parentNode, List<ApiNotifyParam> apiParams) {

        var childrenList = new ArrayList<NotifyParam>();

        apiParams.forEach(apiParam -> {
            if (parentNode.getId().equals(apiParam.getParentId())) {
                var param = ApiNotifyMapper.INSTANCE.toNotifyParam(apiParam);
                childrenList.add(param);
                getParamRecursive(param, apiParams);
            }
            if (!CollectionUtils.isEmpty(childrenList)) {
                parentNode.setChildren(childrenList);
            }
        });

        return parentNode;
    }

    /**
     * 新增
     *
     * @param request
     * @return
     */
    public BizResult<ApiNotifyDTO> add(AddApiNotifyRequest request) {

        // 名称和Code不能重复
        if (!request.getHotEditFlag()) {
            if (apiNotifyRepository.existsByName(request.getName(), null)) {
                return BizResultBuilder.Create(BizCodeEnum.NAME_HAS_EXIST);
            }
            if (apiNotifyRepository.existsByCode(request.getCode(), null)) {
                return BizResultBuilder.Create(BizCodeEnum.CODE_HAS_EXIST);
            }
        } else {
            var list = apiNotifyRepository.findListByName(request.getName());
            for (ApiNotify temp : list) {
                if (!request.getCode().equals(temp.getCode())) {
                    return BizResultBuilder.Create(BizCodeEnum.NAME_HAS_EXIST);
                }
            }
        }

        var apiNotify = ApiNotifyMapper.INSTANCE.toApiNotify(request);
        // 0-待启用 1-预发布 2-已下架 3-已上线
        apiNotify.setStatus(0);

        // 热更新，则此记录隐藏
        if (request.getHotEditFlag()) {
            apiNotify.setHideFlag(true);
        }

        apiNotify = apiNotifyRepository.addApiNotify(apiNotify);

        // 添加参数
        recursiveAddApiParams(request.getNotifyParamList(), apiNotify.getId(), null);

        // 热更新成功后，原纪录禁止再次热更新
        if (request.getHotEditFlag() && request.getRefNotifyId() != null) {
            ApiNotify refApiNotify = new ApiNotify();
            refApiNotify.setId(request.getRefNotifyId());
            refApiNotify.setLimitEditFlag(true);
            apiNotifyRepository.updateLimitEditFlag(refApiNotify);
        }

        return BizResultBuilder.Success(ApiNotifyMapper.INSTANCE.toApiNotifyDTO(apiNotify));
    }

    /**
     * 新增通知参数
     *
     * @param refNotifyId 关联配置表id
     * @param parentId    父级id
     */
    private void recursiveAddApiParams(List<NotifyParam> paramList, Long refNotifyId, Long parentId) {

        paramList.forEach(param -> {

            var apiParam = ApiNotifyMapper.INSTANCE.toApiNotifyParam(param);
            apiParam.setParentId(parentId);
            apiParam.setRefNotifyId(refNotifyId);

            var addedApiParam = apiNotifyParamRepository.addApiNotifyParam(apiParam);

            if (!CollectionUtils.isEmpty(param.getChildren())) {
                recursiveAddApiParams(param.getChildren(), refNotifyId, addedApiParam.getId());
            }
        });
    }

    /**
     * 编辑
     *
     * @param request
     * @return
     */
    public BizResult<Boolean> update(UpdateApiNotifyRequest request) {

        // 名称不能重复
        if (!request.getHotEditFlag() && apiNotifyRepository.existsByName(request.getName(), request.getId())) {
            return BizResultBuilder.Create(BizCodeEnum.NAME_HAS_EXIST);
        } else if (request.getHotEditFlag()) {
            var list = apiNotifyRepository.findListByName(request.getName());
            for (ApiNotify temp : list) {
                if (!request.getCode().equals(temp.getCode())) {
                    return BizResultBuilder.Create(BizCodeEnum.NAME_HAS_EXIST);
                }
            }
        }
        var apiNotify = ApiNotifyMapper.INSTANCE.toApiNotify(request);
        apiNotifyRepository.updateApiNotify(apiNotify);

        // 先删后加
        apiNotifyParamRepository.deleteByRefNotifyId(apiNotify.getId());
        recursiveAddApiParams(request.getNotifyParamList(), apiNotify.getId(), null);

        return BizResultBuilder.Success(Boolean.TRUE);
    }

    /**
     * 更新状态
     *
     * @param request
     * @return
     */
    public BizResult<Boolean> updateStatus(UpdateApiNotifyStatusRequest request) {

        var apiNotify = apiNotifyRepository.getById(request.getId());
        if (apiNotify == null) {
            return BizResultBuilder.Create(BizCodeEnum.DATA_IS_NULL);
        }

        apiNotify.setStatus(request.getStatus());

        // 接口上线时，取消热更新限制
        if (request.getStatus() == 3) {
            apiNotify.setHideFlag(Boolean.FALSE);
        }

        apiNotifyRepository.updateStatus(apiNotify);

        // 当更新热更新记录的状态时，需查看其它关联记录的状态，并同步更新
        if (request.getStatus() == 3) {
            this.updateRefNotifyStatus(apiNotify);
        }

        // 启用和上线时自动生成文档
        if (request.getStatus() == 1 || request.getStatus() == 3) {
            this.generateMarkdownDoc(request.getId(), request.getStatus() == 3 ? Boolean.FALSE : null);
        }

        return BizResultBuilder.Success(Boolean.TRUE);
    }

    /**
     * 当热更新记录上线时，需查看其它关联记录的状态，并同步更新
     *
     * @param apiNotify
     */
    private void updateRefNotifyStatus(ApiNotify apiNotify) {

        var list = apiNotifyRepository.findListByCode(apiNotify.getCode());
        var newId = apiNotify.getId();
        var idList = new ArrayList<Long>(list.size());

        if (!CollectionUtils.isEmpty(list)) {
            for (ApiNotify tempApiNotify : list) {
                if (tempApiNotify.getId() == apiNotify.getId()) {
                    apiNotifyParamRepository.updateHotEditFlag(tempApiNotify.getId());
                } else if (tempApiNotify.getStatus() == 3) {
                    idList.add(tempApiNotify.getId());
                    // 上线后该数据覆盖原先数据；原数据作为历史版本，记为”已下架“
                    tempApiNotify.setStatus(2);
                    tempApiNotify.setLimitEditFlag(Boolean.FALSE);
                    tempApiNotify.setHideFlag(Boolean.TRUE);
                    apiNotifyRepository.updateStatus(tempApiNotify);
                } else if (tempApiNotify.getHideFlag() == null || !tempApiNotify.getHideFlag()) {
                    idList.add(tempApiNotify.getId());
                    // 当多个热更新记录同时存在，且都是已下架，当更新其中任一记录为上线状态时，其它记录隐藏，只展示上线的记录
                    tempApiNotify.setLimitEditFlag(Boolean.FALSE);
                    tempApiNotify.setHideFlag(Boolean.TRUE);
                    apiNotifyRepository.updateStatus(tempApiNotify);
                }
            }
        }

        // 当订阅的通知热更新后，之前关联的id要同步替换成热更新之后的id
        appNotifyRepository.updateNotifyId(newId, idList);
    }

    /**
     * 删除
     *
     * @param request
     * @return
     */
    public BizResult<Boolean> delete(GetApiNotifyRequest request) {

        var apiNotify = apiNotifyRepository.getById(request.getId());
        if (apiNotify == null) {
            return BizResultBuilder.Create(BizCodeEnum.DATA_IS_NULL);
        }

        apiNotifyRepository.deleteById(request.getId());

        // 删除热更新数据后，原数据可再次编辑
        if (apiNotify.getRefNotifyId() != null && apiNotify.getHideFlag() != null && Boolean.TRUE.equals(apiNotify.getHideFlag())) {
            ApiNotify refApiNotify = new ApiNotify();
            refApiNotify.setId(apiNotify.getRefNotifyId());
            refApiNotify.setLimitEditFlag(Boolean.FALSE);
            apiNotifyRepository.updateLimitEditFlag(refApiNotify);
        }

        return BizResultBuilder.Success(Boolean.TRUE);
    }

    /**
     * 生成 markdown文档
     */
    public BizResult<ApiDocDTO> generateMarkdownDoc(Long id, Boolean isPreview) {

        // 获取接口数据
        var apiNotifyDTO = getDetail(id).getData();

        // 生成 markdown 文档
        var content = markdownService.generateMarkdownDoc(apiNotifyDTO);

        DocumentRequest request = new DocumentRequest();
        if (apiNotifyDTO.getDocId() != null) {
            request.setId(apiNotifyDTO.getDocId());
        }
        request.setContent(content);
        request.setTitle(apiNotifyDTO.getName());
        request.setUser(AuthContextUtil.getCurrentUser().getName());

        // 是否只能预览 接口状态 0：待发布；1：预发布；2：已下架；3：已上线
        if (Boolean.FALSE.equals(isPreview)) {
            request.setIspreview(Boolean.FALSE);
        } else if (apiNotifyDTO.getStatus() == 3) {
            request.setIspreview(Boolean.FALSE);
        } else {
            request.setIspreview(Boolean.TRUE);
        }

        // 向文档中心推送文档
        var docResult = documentService.generateDoc(request);

        if (docResult.code != 1) {
            throw new BizException(docResult.code, docResult.msg);
        }

        var documentResponse = docResult.data;
        var docId = documentResponse.getId();

        if (docId == null) {
            throw new BizException(0, "文档id为空");
        }

        // 更新接口配置表
        if (apiNotifyDTO.getDocId() == null) {
            apiNotifyRepository.updateDocumentId(id, docId);
        }

        ApiDocDTO apiDocDTO = new ApiDocDTO();
        apiDocDTO.setDocId(docId);
        return BizResultBuilder.Success(apiDocDTO);
    }

    /**
     * 查询热更新记录
     */
    public BizResult<List<ApiNotifyListDTO>> getHistoryList(GetApiNotifyHistoryListRequest request) {

        var apiNotifyList = apiNotifyRepository.findListByCode(request.getCode());
        if (apiNotifyList != null && apiNotifyList.size() == 1 && apiNotifyList.get(0).getId() == request.getId()) {
            return BizResultBuilder.Success();
        }

        var apiNotifyListDTOList = ApiNotifyMapper.INSTANCE.toApiNotifyListDTO(apiNotifyList);
        return BizResultBuilder.Success(apiNotifyListDTOList);
    }
}
