package com.jd.mallcoo.open.core.mp.mongo.open.service;

import com.baomidou.mybatisplus.core.toolkit.EncryptUtils;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.open.common.exception.BizException;
import com.jd.mallcoo.open.common.utils.JsonConvert;
import com.jd.mallcoo.open.common.utils.MD5Util;
import com.jd.mallcoo.open.contract.mpapi.*;
import com.jd.mallcoo.open.contract.mpapi.dto.*;
import com.jd.mallcoo.open.contract.mpapi.pojo.EnumData;
import com.jd.mallcoo.open.contract.mpapi.pojo.Param;
import com.jd.mallcoo.open.contract.mpapi.pojo.ReturnCode;
import com.jd.mallcoo.open.contract.proxy.client.DocumentService;
import com.jd.mallcoo.open.contract.proxy.client.OpenApiService;
import com.jd.mallcoo.open.contract.proxy.request.DocumentRequest;
import com.jd.mallcoo.open.contract.utils.BizResultBuilder;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.core.mp.mongo.open.mapper.ApiCodeMapper;
import com.jd.mallcoo.open.core.mp.mongo.open.mapper.ApiConfigMapper;
import com.jd.mallcoo.open.core.mp.mongo.open.mapper.ApiEnumMapper;
import com.jd.mallcoo.open.core.mp.mongo.open.mapper.ApiParamMapper;
import com.jd.mallcoo.open.repository.open.*;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiConfig;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.util.StringUtils;

import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.text.MessageFormat;
import java.util.*;
import java.util.stream.Collectors;

/**
 * 接口配置表服务
 */
@Service
public class ApiConfigService {

    @Autowired
    private ApiConfigRepository apiConfigRepository;

    @Autowired
    private ApiParamRepository apiParamRepository;

    @Autowired
    private ApiEnumRepository apiEnumRepository;

    @Autowired
    private ApiCodeRepository apiCodeRepository;

    @Autowired
    private SwaggerAnalyseService swaggerAnalyseService;

    @Autowired
    private MarkdownService markdownService;

    @Autowired
    private DocumentService documentService;

    @Autowired
    private OpenApiService openApiService;

    @Autowired
    private ApiParamService apiParamService;

    @Autowired
    private AppRepository appRepository;

    @Autowired
    private AppKeyRepository appKeyRepository;

    @Autowired
    private ApiCallbackParamService apiCallbackParamService;
    private static final Logger logger = LoggerFactory.getLogger(ApiConfigService.class);

    private static final String FixedPrefix = "main";
    private static final String AppID = "AppID";
    private static final String TimeStamp = "TimeStamp";
    private static final String PublicKey = "PublicKey";
    private static final String Sign = "Sign";
    private static final String TempVersion = "V0";

    /**
     * 查询接口配置列表
     */
    public BizResult<Pager<ApiConfigDTO>> getList(GetApiConfigListPageRequest request) {

        var apiConfigList = apiConfigRepository.pageList(request);
        var pagerConfigList = ApiConfigMapper.INSTANCE.toPagerApiConfigDTO(apiConfigList);
        return BizResultBuilder.Success(pagerConfigList);
    }

    /**
     * 查询接口配置详情
     */
    public BizResult<ApiConfigDetailDTO> getApiConfig(Long id) {

        var apiConfig = apiConfigRepository.getById(id);
        if (apiConfig == null) {
            return BizResultBuilder.Create(BizCodeEnum.DATA_IS_NULL);
        }

        var apiConfigDetailDTO = ApiConfigMapper.INSTANCE.toApiConfigDetailDTO(apiConfig);

        // 查询请求/返回参数/枚举
        var paramsMap = apiParamService.getApiParamSimList(id);
        apiConfigDetailDTO.setRequestParamsList(paramsMap.get("Req"));
        apiConfigDetailDTO.setResponseParamsList(paramsMap.get("Resp"));

        // 查询返回码
        var apiCodes = apiCodeRepository.findListByRefConfigId(id);
        var returnCodes = ApiCodeMapper.INSTANCE.toReturnCodeList(apiCodes);
        apiConfigDetailDTO.setReturnCodeList(returnCodes);

        // 查询回调参数
        apiConfigDetailDTO.setCallbackParamList(apiCallbackParamService.getCallbackParamList(id));

        return BizResultBuilder.Success(apiConfigDetailDTO);
    }

    /**
     * 新增接口配置
     * 热更新是新增一条记录，并且该条记录不显示在列表中，而是在对应接口的热更新记录中
     * 从json文件导入，要和热更新区分开，新增的接口不算热更新记录，并且接口名和接口url不能已经存在，只能用于从测试环境导出配置，再导入生产环境。
     */
    public BizResult addApiConfig(AddApiConfigRequest request) {

        var isImportFromJson = request.getImportFromJson() != null && request.getImportFromJson() == 1;
        if (isImportFromJson) {
            request.setRefConfigID(null);
        }

        var isHotEdit = request.getRefConfigID() != null;
        checkApiConfig(request.getApiName(), request.getApiUrl(), request.getRefConfigID(), isHotEdit, isImportFromJson);

        var openApiUrl = request.getApiUrl().toLowerCase();
        var bizPath = request.getBizPath().toLowerCase();
        if (openApiUrl.indexOf(FixedPrefix) != openApiUrl.lastIndexOf(FixedPrefix)) {
            return BizResultBuilder.Fail("外部请求地址不符合格式");
        } else if (openApiUrl.indexOf(FixedPrefix) > 0 && !bizPath.startsWith(FixedPrefix)) {
            return BizResultBuilder.Fail("外部请求地址不符合格式");
        }

        checkResponseIsCorrect(request.getSource(), request.getResponseParamsList());

        var paramList = new ArrayList<>(request.getResponseParamsList());
        if (!CollectionUtils.isEmpty(request.getRequestParamsList())) {
            paramList.addAll(request.getRequestParamsList());
        }
        checkParams(paramList);

        var apiConfig = ApiConfigMapper.INSTANCE.toApiConfig(request);

        // 0：待启用；1：预发布；2：已下架 3：已上线
        apiConfig.setStatus(0);

        // 这里表示是热更新拷贝数据；但是如果是从json文件导入的接口配置，则需要展示在列表页中
        if (request.getRefConfigID() != null && !isImportFromJson) {
            // 为了同时兼容两种版本的接口，在热更新时，将原来的版本号替换为 V0
            apiConfig.setApiUrl(request.getApiUrl().replaceFirst(request.getVersionPath(), TempVersion));
            apiConfig.setHideFlag(Boolean.TRUE);
            apiConfig.setOriginalVersionPath(request.getVersionPath());
        }

        var result = apiConfigRepository.addApiConfig(apiConfig);
        // 拿到ApiConfig表主键关联子表
        var refConfigId = result.getId();

        // 接口入参
        if (!CollectionUtils.isEmpty(request.getRequestParamsList())) {
            recursiveAddApiParams(request.getRequestParamsList(), refConfigId, 1, null);
        }

        // 接口返回参数
        if (!CollectionUtils.isEmpty(request.getResponseParamsList())) {
            recursiveAddApiParams(request.getResponseParamsList(), refConfigId, 2, null);
        }

        // 接口返回码
        if (!CollectionUtils.isEmpty(request.getReturnCodeList())) {
            addApiCodes(request.getReturnCodeList(), refConfigId);
        }

        // 回调参数
        if (request.getIsNeedCallback() && !CollectionUtils.isEmpty(request.getCallbackParamList())) {
            apiCallbackParamService.addApiCallbackParams(refConfigId, request.getCallbackParamList());
        }
        // 热更新拷贝了一条数据之后，原数据不能再编辑，也不能再次热更新，同时只能有一条热更新拷贝数据
        if (request.getRefConfigID() != null) {
            ApiConfig refApiConfig = new ApiConfig();
            refApiConfig.setId(request.getRefConfigID());
            refApiConfig.setLimitEditFlag(Boolean.TRUE);
            apiConfigRepository.updateLimitEditFlag(refApiConfig);
        }

        return BizResultBuilder.Success();
    }

    /**
     * 校验返回参数里是否有 Code、Message、Data
     */
    private void checkResponseIsCorrect(Integer source, List<Param> responseParamsList) {

        if (source != null && source == 1) {
            return;
        }
        int count = 0;

        for (Param param : responseParamsList) {
            if ("Code".equals(param.getName())) {
                count = count + 1;
            } else if ("Message".equals(param.getName())) {
                count = count + 1;
            } else if ("Data".equals(param.getName())) {
                count = count + 1;
            }
        }

        if (count < 3) {
            throw new BizException(0, "返回参数中Code、Message、Data缺一不可");
        }
    }

    /**
     * 校验参数
     */
    private void checkParams(List<Param> paramsList) {

        for (Param param : paramsList) {
            if (StringUtils.isEmpty(param.getDesc())) {
                throw new BizException(0, MessageFormat.format("参数名{0}的参数说明不能为空", param.getName()));
            }
            if (!CollectionUtils.isEmpty(param.getChildren())) {
                checkParams(param.getChildren());
            }
        }
    }

    /**
     * 校验接口名和开放平台地址是否重复
     *
     * @param apiName          接口名
     * @param apiUrl           开放平台地址
     * @param refConfigID      热更新关联接口id
     * @param isHotEdit        是否是热更新
     * @param isImportFromJson 是否是从json文件导入的
     */
    private void checkApiConfig(String apiName, String apiUrl, Long refConfigID, boolean isHotEdit, boolean isImportFromJson) {

        if (isHotEdit) {
            return;
        }

        if (apiName != null) {
            var apiConfigList = apiConfigRepository.findListByApiName(apiName);
            if (!CollectionUtils.isEmpty(apiConfigList)) {
                for (ApiConfig apiConfig : apiConfigList) {
                    if (apiConfig.getSource() != null && apiConfig.getSource() == 2) {
                        continue;
                    }
                    if (isImportFromJson) {
                        throw new BizException(0, "接口名称已存在");
                    }
                    // 如果是热更新关联数据，则名称重复可以通过
                    if (refConfigID != null && refConfigID.equals(apiConfig.getId())) {
                        continue;
                    }
                    if (apiConfig.getHideFlag() != null && apiConfig.getHideFlag()) {
                        continue;
                    }
                    throw new BizException(0, "接口名称已存在");
                }
            }
        }

        if (apiUrl != null) {
            var apiConfigList = apiConfigRepository.findListByApiUrl(apiUrl);
            if (!CollectionUtils.isEmpty(apiConfigList)) {
                for (ApiConfig apiConfig : apiConfigList) {
                    if (apiConfig.getSource() != null && apiConfig.getSource() ==  1) {
                        continue;
                    }
                    if (isImportFromJson) {
                        throw new BizException(0, "外部请求地址已存在");
                    }
                    if (refConfigID != null && refConfigID.equals(apiConfig.getId())) {
                        continue;
                    }
                    if (apiConfig.getHideFlag() != null && apiConfig.getHideFlag()) {
                        continue;
                    }
                    throw new BizException(0, "外部请求地址已存在");
                }
            }
        }
    }

    /**
     * 新增接口出入参
     *
     * @param refConfigId 关联配置表id
     * @param type        1：入参；2：返回值
     * @param parentId    父级id
     */
    private void recursiveAddApiParams(List<Param> paramList, Long refConfigId, Integer type, Long parentId) {

        paramList.forEach(param -> {

            var apiParam = ApiParamMapper.INSTANCE.toApiParam(param);
            apiParam.setParentID(parentId);
            apiParam.setRefConfigID(refConfigId);
            // 1：入参；2：返回值
            apiParam.setType(type);
            apiParam.setHasEnum(!CollectionUtils.isEmpty(param.getEnumData()));

            var addedApiParam = apiParamRepository.addApiParam(apiParam);

            // 新增枚举
            addApiEnums(param.getEnumData(), refConfigId, addedApiParam.getId());

            if (!CollectionUtils.isEmpty(param.getChildren())) {
                recursiveAddApiParams(param.getChildren(), refConfigId, type, addedApiParam.getId());
            }
        });
    }

    /**
     * 新增出入参枚举
     */
    private void addApiEnums(List<EnumData> enumDataList, Long refConfigId, Long refParamID) {

        if (!CollectionUtils.isEmpty(enumDataList)) {

            var apiEnumList = ApiEnumMapper.INSTANCE.toApiEnumList(enumDataList);

            apiEnumList.forEach(apiEnum -> {
                apiEnum.setRefConfigID(refConfigId);
                apiEnum.setRefParamID(refParamID);
            });

            apiEnumRepository.insertBatch(apiEnumList);
        }
    }

    /**
     * 新增接口返回码
     */
    private void addApiCodes(List<ReturnCode> returnCodeList, Long refConfigId) {

        if (!CollectionUtils.isEmpty(returnCodeList)) {

            var apiCodeList = ApiCodeMapper.INSTANCE.toApiCodeList(returnCodeList);

            apiCodeList.forEach(apiCode -> {
                apiCode.setRefConfigID(refConfigId);
            });

            apiCodeRepository.insertBatch(apiCodeList);
        }

    }

    /**
     * 更新接口配置
     * 更新时采取全删全插的策略，先删除全部的关联表数据，再重新插入
     */
    public BizResult updateApiConfig(UpdateApiConfigRequest request) {

        var oldApiConfig = apiConfigRepository.getById(request.getId());
        if (oldApiConfig == null) {
            return BizResultBuilder.Create(BizCodeEnum.DATA_IS_NULL);
        }

        var isHotEdit = oldApiConfig.getRefConfigID() != null && request.getVersionPath().contains(TempVersion);
        if (!oldApiConfig.getApiName().equals(request.getApiName())) {
            checkApiConfig(request.getApiName(), null, request.getRefConfigID(), isHotEdit, false);
        }

        if (!oldApiConfig.getApiUrl().equals(request.getApiUrl())) {
            checkApiConfig(null, request.getApiUrl(), request.getRefConfigID(), isHotEdit, false);
        }

        var openApiUrl = request.getApiUrl().toLowerCase();
        var bizPath = request.getBizPath().toLowerCase();
        if (openApiUrl.indexOf(FixedPrefix) != openApiUrl.lastIndexOf(FixedPrefix)) {
            return BizResultBuilder.Fail("外部请求地址不符合格式");
        } else if (openApiUrl.indexOf(FixedPrefix) > 0 && !bizPath.startsWith(FixedPrefix)) {
            return BizResultBuilder.Fail("外部请求地址不符合格式");
        }

        checkResponseIsCorrect(request.getSource(), request.getResponseParamsList());

        var paramList = new ArrayList<>(request.getResponseParamsList());
        if (!CollectionUtils.isEmpty(request.getRequestParamsList())) {
            paramList.addAll(request.getRequestParamsList());
        }
        checkParams(paramList);

        var apiConfig = ApiConfigMapper.INSTANCE.toApiConfig(request);
        apiConfigRepository.updateApiConfig(apiConfig);

        var refConfigId = request.getId();

        // 删除返回码
        apiCodeRepository.deleteByRefConfigId(refConfigId);
        // 删除枚举
        apiEnumRepository.deleteByRefConfigIdAndRefParamId(refConfigId, null);
        // 删除请求/返回参数
        apiParamRepository.deleteByRefConfigIdAndType(refConfigId, null);

        // 接口入参
        if (!CollectionUtils.isEmpty(request.getRequestParamsList())) {
            recursiveAddApiParams(request.getRequestParamsList(), refConfigId, 1, null);
        }

        // 接口返回参数
        if (!CollectionUtils.isEmpty(request.getResponseParamsList())) {
            recursiveAddApiParams(request.getResponseParamsList(), refConfigId, 2, null);
        }

        // 接口返回码
        if (!CollectionUtils.isEmpty(request.getReturnCodeList())) {
            addApiCodes(request.getReturnCodeList(), refConfigId);
        }
        // 回调参数
        if (request.getIsNeedCallback() && !CollectionUtils.isEmpty(request.getCallbackParamList())) {
            apiCallbackParamService.addApiCallbackParams(refConfigId, request.getCallbackParamList());
        }

        return BizResultBuilder.Success();
    }

    /**
     * 更新已上线的接口配置
     * 接口一旦上线，则只允许编辑接口业务类别、使用属性、接口名称、接口描述、注意事项；
     */
    public BizResult updateSimApiConfig(UpdateSimApiConfigRequest request) {

        var oldApiConfig = apiConfigRepository.getById(request.getId());
        if (oldApiConfig == null) {
            return BizResultBuilder.Create(BizCodeEnum.DATA_IS_NULL);
        }

        if (!oldApiConfig.getApiName().equals(request.getApiName())) {
            checkApiConfig(request.getApiName(), null, null, false, false);
        }

        var apiConfig = ApiConfigMapper.INSTANCE.toApiConfig(request);
        apiConfigRepository.updateSimApiConfig(apiConfig);

        // 已上线状态下，基础编辑保存时也同步文档
        this.generateMarkdownDoc(request.getId());
        return BizResultBuilder.Success();
    }

    /**
     * 更新接口配置状态
     * 接口状态 0：待发布；1：预发布；2：已下架；3：已上线
     */
    public BizResult updatePublishStatus(UpdateApiConfigStatusRequest request) {

        var oldApiConfig = apiConfigRepository.getById(request.getId());
        if (oldApiConfig == null) {
            return BizResultBuilder.Create(BizCodeEnum.DATA_IS_NULL);
        }

        var apiConfig = ApiConfigMapper.INSTANCE.toApiConfig(request);

        if (request.getStatus() == 3) {
            var url = oldApiConfig.getApiUrl();
            if (url.contains(TempVersion)) {
                // 当热更新数据上线时，将真正的path还原回来
                apiConfig.setApiUrl(url.replaceFirst(TempVersion, oldApiConfig.getOriginalVersionPath()));
            } else {
                apiConfig.setApiUrl(url);
            }
            apiConfig.setHideFlag(Boolean.FALSE);
            apiConfig.setFirstOnlineTime(oldApiConfig.getFirstOnlineTime());
        }

        apiConfigRepository.updatePublishStatus(apiConfig);

        if (request.getStatus() == 3) {
            // 当更新热更新记录的状态时，需查看其它关联记录的状态，并同步更新
            this.updateRefApiConfigStatus(apiConfig);
            // 生成文档，此时是草稿状态，文档会在待审核列表中显示
            this.generateMarkdownDoc(request.getId());
        } else if (request.getStatus() == 1) {
            // 启用接口时，自动生成文档，此时是预览状态，文档平台无法看到此文档
            this.generateMarkdownDoc(request.getId());
        }

        return BizResultBuilder.Success();
    }

    /**
     * 当热更新记录上线时，需查看其它关联记录的状态，并同步更新
     */
    private void updateRefApiConfigStatus(ApiConfig originalApiConfig) {

        var apiConfigList = apiConfigRepository.findListByApiUrl(originalApiConfig.getApiUrl());
        if (!CollectionUtils.isEmpty(apiConfigList)) {
            for (ApiConfig apiConfig : apiConfigList) {
                if (apiConfig.getId() == originalApiConfig.getId()) {
                    apiParamRepository.updateApiParamHotEditFlag(apiConfig.getId());
                    apiCallbackParamService.cancelHotEditLimit(apiConfig.getId());
                    apiEnumRepository.updateApiEnumHotEditFlag(apiConfig.getId());
                    apiCodeRepository.updateApiCodeHotEditFlag(apiConfig.getId());
                } else if (apiConfig.getStatus() == 3) {
                    // 上线后该数据覆盖原先数据；原数据作为历史版本，记为”已下架“
                    apiConfig.setStatus(2);
                    apiConfig.setLimitEditFlag(Boolean.FALSE);
                    apiConfig.setHideFlag(Boolean.TRUE);
                    apiConfigRepository.updatePublishStatus(apiConfig);
                } else if (apiConfig.getHideFlag() == null || !apiConfig.getHideFlag()) {
                    // 当多个热更新记录同时存在，且都是已下架，当更新其中任一记录为上线状态时，其它记录隐藏，只展示上线的记录
                    apiConfig.setLimitEditFlag(Boolean.FALSE);
                    apiConfig.setHideFlag(Boolean.TRUE);
                    apiConfigRepository.updatePublishStatus(apiConfig);
                }
            }
        }
    }

    /**
     * 删除
     * 被发布过的接口不允许删除
     */
    public BizResult deleteApiConfig(Long id) {

        var apiConfig = apiConfigRepository.getById(id);
        if (apiConfig == null) {
            return BizResultBuilder.Create(BizCodeEnum.DATA_IS_NULL);
        }

        if (apiConfig.getStatus() == 3) {
            return BizResultBuilder.Fail("已上线的接口不允许删除");
        }

        // 删除返回码
        apiCodeRepository.deleteByRefConfigId(id);
        // 删除枚举
        apiEnumRepository.deleteByRefConfigIdAndRefParamId(id, null);
        // 删除请求/返回参数
        apiParamRepository.deleteByRefConfigIdAndType(id, null);

        // 删除回调参数
        apiCallbackParamService.deleteByRefConfigId(id);

        // 删除接口配置表
        apiConfigRepository.deleteById(id);

        // 删除热更新数据后，原数据可再次编辑
        if (apiConfig.getRefConfigID() != null && apiConfig.getHideFlag() != null && apiConfig.getHideFlag()) {
            ApiConfig refApiConfig = new ApiConfig();
            refApiConfig.setId(apiConfig.getRefConfigID());
            refApiConfig.setLimitEditFlag(Boolean.FALSE);
            apiConfigRepository.updateLimitEditFlag(refApiConfig);
        }

        return BizResultBuilder.Success();
    }

    /**
     * 从swagger文档导入接口配置
     */
    public BizResult<ApiParamDTO> importApiConfig(ImportApiConfigRequest request) {

        try {
            var apiParam = swaggerAnalyseService.convert(request);
            return BizResultBuilder.Success(apiParam);
        } catch (BizException e) {
            logger.error("importApiConfig error", e);
            throw e;
        } catch (Exception e) {
            logger.error("importApiConfig error", e);
            throw new BizException(0, "从swagger导入文档失败");
        }
    }

    /**
     * 生成 markdown文档
     */
    public BizResult<ApiDocDTO> generateMarkdownDoc(Long id) {

        // 获取接口数据
        var apiConfig = getApiConfig(id).getData();
        // 生成 markdown 文档
        var content = markdownService.generateMarkdownDoc(apiConfig);

        DocumentRequest request = new DocumentRequest();
        if (apiConfig.getDocId() != null) {
            request.setId(apiConfig.getDocId());
        }
        request.setContent(content);
        request.setTitle(apiConfig.getApiName());
        request.setUser(AuthContextUtil.getCurrentUser().getName());

        // 是否只能预览 接口状态 0：待发布；1：预发布；2：已下架；3：已上线
        if (apiConfig.getStatus() == 3) {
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
        if (apiConfig.getDocId() == null) {
            apiConfigRepository.updateDocumentId(id, docId);
        }

        ApiDocDTO apiDocDTO = new ApiDocDTO();
        apiDocDTO.setDocId(docId);
        return BizResultBuilder.Success(apiDocDTO);
    }

    /**
     * 开放平台接口调试
     */
    public BizResult<OpenApiDTO> debugApiConfig(DebugApiRequest request) {

        if (StringUtils.hasText(request.getMethod())) {
            return debugMallCubeApiConfig(request);
        }
        var jsonStr = request.getRequestJsonStr().replaceAll("(\r\n|\n|\t)", "");

        String encryptString = "{publicKey:" + request.getPublicKey() + ",timeStamp:" + request.getTimeStamp()
                + ",data:" + jsonStr + ",privateKey:" + request.getPrivateKey() + "}";

        //md5加密
        String sign = null;
        try {
            sign = MD5Util.getMD5(encryptString);
        } catch (Exception e) {
            logger.error("getMD5 exception", e);
            throw new BizException(0, "加密失败");
        }

        // 设置当前线程上下文数据
        MyThreadLocalHelper.set(Sign, sign);
        MyThreadLocalHelper.set(AppID, request.getAppID());
        MyThreadLocalHelper.set(PublicKey, request.getPublicKey());
        MyThreadLocalHelper.set(TimeStamp, request.getTimeStamp());

        var jsonMap = JsonConvert.toBean(jsonStr, Map.class);
        Map result = null;
        try {
            result = openApiService.debugOpenApi(request.getApiUrl(), jsonMap);
        } catch (Exception e) {
            logger.error("debugOpenApi exception", e);
            throw new BizException(0, "调试失败");
        }

        OpenApiDTO openApiDTO = new OpenApiDTO();
        openApiDTO.setResult(result);
        openApiDTO.setSign(sign);
        openApiDTO.setTimeStamp(request.getTimeStamp());

        return BizResultBuilder.Success(openApiDTO);
    }

    public BizResult<OpenApiDTO> debugMallCubeApiConfig(DebugApiRequest request) {
        var app = appRepository.getById(request.getAppID());
        if (app == null || app.getSource() == 0) {
            throw new BizException(0, "APPID错误，该接口为魔方接口，请填写魔方应用APPID");
        }
        var appKeys = appKeyRepository.findListByAppId(app.getId()).stream().filter(n -> !n.getIsTemporary()).collect(Collectors.toList());
        if (CollectionUtils.isEmpty(appKeys)) {
            throw new BizException(0, "秘钥配置错误");
        }
        var privateKey = appKeys.get(0).getPrivateKey();
        Map<String, Object> map = JsonConvert.toBean(request.getRequestJsonStr(), Map.class);
        map.put("app_id", app.getOuterAppId());
        map.put("timestamp", request.getTimeStamp());
        map.put("method", request.getMethod());
        Map<String, Object> sortedMap = map.entrySet()
                .stream()
                .sorted((entry1, entry2) -> {
                    String key1 = entry1.getKey();
                    String key2 = entry2.getKey();
                    int result = key1.toLowerCase().compareTo(key2.toLowerCase());
                    if (result == 0) {
                        return key1.compareTo(key2);
                    }
                    return result;
                })
                .collect(Collectors.toMap(
                        Map.Entry::getKey,
                        Map.Entry::getValue,
                        (oldValue, newValue) -> oldValue,
                        LinkedHashMap::new // 保持插入顺序
                ));
        StringBuilder sb = new StringBuilder();
        sortedMap.forEach((k, v) -> {
            if (v != null && StringUtils.hasText(v.toString())) {
                sb.append(k).append("=").append(v).append("&");
            }
        });
        sb.append("key=").append(privateKey);
        int signType = app.getSignType();
        String sign;
        if (signType == 1) {
            sign = md5(sb.toString());
        } else {
            sign = sha256(sb.toString());
        }
        map.put("sign", sign);
        Map result = null;
        try {
            result = openApiService.debugOpenApi(request.getApiUrl(), map);
        } catch (Exception e) {
            logger.error("debugOpenApi exception", e);
            throw new BizException(0, "调试失败");
        }
        OpenApiDTO openApiDTO = new OpenApiDTO();
        openApiDTO.setResult(result);
        openApiDTO.setSign(sign);
        openApiDTO.setTimeStamp(request.getTimeStamp());

        return BizResultBuilder.Success(openApiDTO);
    }

    public static String md5(String input) {
        return hash(input, "MD5");
    }

    public static String sha256(String input) {
        return hash(input, "SHA-256");
    }

    private static String hash(String input, String algorithm) {
        try {
            MessageDigest digest = MessageDigest.getInstance(algorithm);
            byte[] hashBytes = digest.digest(input.getBytes());
            StringBuilder hexString = new StringBuilder();

            for (byte b : hashBytes) {
                String hex = Integer.toHexString(0xff & b);
                if (hex.length() == 1) hexString.append('0');
                hexString.append(hex);
            }

            return hexString.toString();
        } catch (NoSuchAlgorithmException e) {
            throw new RuntimeException("Hashing algorithm not found", e);
        }
    }

    /**
     * 查询热更新关联接口
     */
    public BizResult<List<ApiConfigDTO>> getDiffVersionApiList(GetApiHistoryListRequest request) {

        var apiConfig = apiConfigRepository.getById(request.getId());
        List<String> apiUrlList = new ArrayList<>();
        apiUrlList.add(request.getUrl());
        apiUrlList.add(request.getUrl().replaceFirst(apiConfig.getVersionPath(), TempVersion));

        var apiConfigList = apiConfigRepository.findListByApiUrl(apiUrlList).stream()
                .filter(n -> n.getSource() == null || n.getSource() != 1 || (n.getMethod() != null && n.getMethod().equals(apiConfig.getMethod()))).collect(Collectors.toList());

        if (apiConfigList != null && apiConfigList.size() == 1 && apiConfigList.get(0).getId() == request.getId()) {
            return BizResultBuilder.Success();
        }

        var apiConfigDTOList = ApiConfigMapper.INSTANCE.toApiConfigDTOList(apiConfigList);
        return BizResultBuilder.Success(apiConfigDTOList);
    }

}
