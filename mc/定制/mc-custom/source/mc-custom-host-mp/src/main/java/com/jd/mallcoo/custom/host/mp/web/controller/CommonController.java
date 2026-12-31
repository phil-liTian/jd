package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.host.mp.web.dto.GetWxMiniAppListRequest;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.MyStrUtil;
import com.jd.mallcoo.custom.common.utils.laike.crypt.AesUtil;
import com.jd.mallcoo.custom.contract.response.BasicDataResponse;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.request.common.MaintCodeRequest;
import com.jd.mallcoo.custom.mpcore.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.mpcore.client.article.dto.ArticleCategoryRequest;
import com.jd.mallcoo.custom.mpcore.client.coupon.dto.GetRulesRequest;
import com.jd.mallcoo.custom.mpcore.client.coupon.dto.RulesList;
import com.jd.mallcoo.custom.mpcore.client.content.dto.GetModuleListRequest;
import com.jd.mallcoo.custom.mpcore.client.content.dto.ModuleModel;
import com.jd.mallcoo.custom.mpcore.client.custom.CustomExtConfigClient;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.AddMallExtentionConfigRequest;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.CustomBaseResponse;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.GetMallExtentionConfigDto;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.mpcore.client.gift.dto.GiftCategoryRequest;
import com.jd.mallcoo.custom.mpcore.client.gift.dto.GiftCategoryResponse;
import com.jd.mallcoo.custom.mpcore.client.gift.dto.GiftListRequest;
import com.jd.mallcoo.custom.mpcore.client.hui.dto.PromotionListWithTotalRequest;
import com.jd.mallcoo.custom.mpcore.client.liteapp.dto.AcquireWxMiniAppDto;
import com.jd.mallcoo.custom.mpcore.client.mall.MallClient;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.*;
import com.jd.mallcoo.custom.mpcore.client.medal.dto.MedalRequest;
import com.jd.mallcoo.custom.mpcore.client.shopping.ShoppingClient;
import com.jd.mallcoo.custom.mpcore.client.shopping.dto.GetParentCategoryList;
import com.jd.mallcoo.custom.mpcore.client.shopping.dto.GetProductListRequest;
import com.jd.mallcoo.custom.mpcore.client.liteapp.LiteAppClient;
import com.jd.mallcoo.custom.mpcore.client.liteapp.dto.AcquireWxMiniAppListRequest;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.AnyHttpRequest;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.AnyInvokeBaseModel;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.TrdHttpClient;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.model.LaikeLoginResponse;
import com.jd.mallcoo.custom.mpcore.client.tuan.ClientTuan;
import com.jd.mallcoo.custom.mpcore.client.tuan.dto.GetCategorysRequest;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.*;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.mpcore.service.comm.BasicDataService;
import com.jd.mallcoo.custom.mpcore.service.custom.CommonService;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.mall.contract.service.GetBasicDataByCodeRequest;
import com.jd.mallcoo.mall.contract.service.dto.BasicDataDTO;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.pms.contract.client.PMSServiceClient;
import com.jd.mallcoo.pms.contract.service.GetMaintRequest;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.util.CollectionUtils;
import org.springframework.web.bind.annotation.*;
import reactor.util.function.Tuple2;

import java.util.AbstractMap;
import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.*;
import java.util.stream.Collectors;

@RestController
@RequestMapping("Common")
@Api(tags = "公用接口")
public class CommonController extends BaseController {
    @Autowired
    private ClientCoupon couponCllient;
    @Autowired
    private ServiceBase serviceBase;

    @Autowired
    private MallClient mallClient;

    @Autowired
    private ShoppingClient shoppingClient;

    @Autowired
    private CustomExtConfigClient customExtConfigClient;

    @Autowired
    private TrdHttpClient trdHttpClient;

    @Autowired
    private PMSServiceClient pmsServiceClient;
    @Value("${laiKe.map.maintCode}")
    private String mainCode;

    @Autowired
    private BasicDataService basicDataService;

    @Autowired
    private LiteAppClient liteAppClient;


    @RequestMapping(value = "/getCouponRules", method = RequestMethod.POST)
    @ApiOperation("获取券模板列表")
    public BizResult<List<RulesList>> getCouponRules(@RequestBody GetRulesRequest request) {
        request.setType("1,2,3,4,5,6,7");
        request.setBlevelType(2);
        var data = couponCllient.getRules(request);
        if (data.getCode() == 1 && data.getData() != null) {
            return new BizResult<>(data.getData().getGetRulesList());
        }
        throw new BizException(data.getCode(), data.getMessage());
    }

    @ApiOperation("获取商场卡等级配置")
    @RequestMapping(value = "/MemberCardConfig", method = RequestMethod.POST)
    public BizResult<Object> getRentalGlobalConfig(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> serviceBase.MemberCardConfig(x), request);
    }

    @ApiOperation("获取商场业态V2")
    @RequestMapping(value = "/GetMallCategoryListV2", method = RequestMethod.POST)
    public BizResult GetMallCategoryListV2(@RequestBody GetMallCategoryListV2 request) {
        var res = mallClient.GetMallCategoryListV2(request);
        if (res.getCode() == 1 && res.getData() != null) {
            return new BizResult(res.getData());
        }
        return new BizResult(res.getCode(), res.getMessage());
    }

    /**
     * 获取商场业态
     *
     * @return
     */
    @ApiOperation("获取商场业态")
    @RequestMapping(value = "/GetMallCategoryList", method = RequestMethod.POST)
    public BizResult getMallCategoryList(@RequestBody BaseMallIDRequest request) {
        var mallCategoryRequest = new GetMallCateListRequest();
        mallCategoryRequest.MallID = request.getMallID();
        var mallCategoryRes = mallClient.GetMallCategoryList(mallCategoryRequest);
        if (mallCategoryRes.getCode() != 1) {
            return new BizResult(0, mallCategoryRes.getMessage());
        }
        return new BizResult(mallCategoryRes.getData());
    }

    @GetMapping(value = "getmallList")
    public BizResult<List<GetMallListModel>> getmallList() {
        return new BizResult<>() {{
            setData(mallClient.getMallList().getData());
        }};
    }

    @GetMapping(value = "getCurrentUserMallList")
    public BizResult<List<GetMallListModel>> getCurrentUserMallList() {
        List<GetMallListModel> mallList = mallClient.getMallList().getData();
        List<Long> mallIdList = AuthContextUtil.getCurrentUser().getMallIdList();
        if(!CollectionUtils.isEmpty(mallIdList)){
            mallList = mallList.stream().filter(e->mallIdList.contains(e.mallId)).collect(Collectors.toList());
        }
        return BizResultUtil.success(mallList);
    }

    //region 积分换礼
    @Autowired
    private CommonService commonService;

    @ApiOperation("获取积分换礼列表")
    @RequestMapping(value = "/GetGiftList", method = RequestMethod.POST)
    public ResultVO getGiftList(@RequestBody GiftListRequest request) {
        return commonService.getGiftList(request);
    }

    /**
     * 获取礼品分类
     *
     * @param request
     * @return
     */
    @ApiOperation("获取礼品分类")
    @RequestMapping(value = "/GetGiftCategoryList", method = RequestMethod.POST)
    public GiftCategoryResponse getGiftCategoryList(@RequestBody GiftCategoryRequest request) {
        return commonService.getGiftCategoryList(request);
    }
    //endregion

    //region 文章
    /**
     * 文章分类列表
     *
     * @param request
     * @return
     */
    @ApiOperation("文章分类列表")
    @RequestMapping(value = "/GetArticleCategoryList", method = RequestMethod.POST)
    public ResultVO getArticleCategoryList(@RequestBody ArticleCategoryRequest request) {
        if (request == null) {
            throw new BizException(0, "参数错误");
        }
        // 解包 content 服务响应，只透传 code/message/data，避免框架统一包装后出现双层 { d: { d: [...] } }
        var result = commonService.getArticleCategoryList(request);
        return new ResultVO<>(result.getCode(), result.getMessage(), result.getData());
    }
    //endregion

    //region 活动
    @ApiOperation("获取活动列表")
    @RequestMapping(value = "/GetActivityList", method = RequestMethod.POST)
    public ResultVO getActivityList(@RequestBody PromotionListWithTotalRequest request) {
        return commonService.getActivityList(request);
    }
    //endregion

    //region 勋章
    @ApiOperation("获取勋章列表")
    @RequestMapping(value = "/GetMedalList", method = RequestMethod.POST)
    public ResultVO getMedalList(@RequestBody MedalRequest request) {
        return commonService.getMedalList(request);
    }

    @ApiOperation("获取勋章列表")
    @RequestMapping(value = "/getMedalListByMallID", method = RequestMethod.POST)
    public ResultVO getMedalListByMallID(@RequestBody BaseMallIDRequest request) {
        return commonService.getMedalListByMallID(request);
    }
    //endregion

    //region 电商商品

    /**
     * 获取商品集合（返回spu）
     *
     * @param request
     * @return
     */
    @ApiOperation("获取商品集合（返回spu）")
    @RequestMapping(value = "/GetProductList", method = RequestMethod.POST)
    public ResultVO getProductList(@RequestBody GetProductListRequest request) {
        var result = shoppingClient.GetProductList(request);
        return new ResultVO<>(result.getCode(), result.getMessage(), result.getData());
    }

    /**
     * 获取一级分类
     *
     * @param request
     * @return
     */
    @ApiOperation("获取一级分类")
    @RequestMapping(value = "Shopping/GetParentCategoryList", method = RequestMethod.POST)
    public ResultVO GetParentCategoryList(@RequestBody GetParentCategoryList request) {
        var result = shoppingClient.GetParentCategoryList(request);
        return new ResultVO<>(result.getCode(), result.getMessage(), result.getData());
    }
    //endregion

    //region 来客地图授权

    @ApiOperation("来客地图授权token")
    @RequestMapping(value = "/laikeMapAuth", method = RequestMethod.POST)
    public BizResult laikeMapAuth(MaintCodeRequest request) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        // 身份类别，1：内部用户，2：商场用户，3：商户用户，4：多商场用户，5：连锁商户用户，6：运营用户，7：供应商用户，8：集团用户
        // 集团账号以及单商场多商场账号(需要销控判断)
        if (currentUser.getUserType() == 2 || currentUser.getUserType() == 4 || currentUser.getUserType() == 8) {
            if (StringUtils.isBlank(request.getMaintCode())) {
                request.setMaintCode(mainCode);
            }

            // 销控校验（根据商场并发调用）
            var ckFlag = checkMaint(request.getMaintCode(), currentUser.getMallIdList());
            if (!ckFlag.getKey()) {
                // 未接入销控
                return BizResultUtil.fail(21004, ckFlag.getValue());
            }
        }
        // 内部用户及运营用户(不需要销控判断)
        else if (currentUser.getUserType() != 1 && currentUser.getUserType() != 6) {
            return BizResultUtil.fail("仅支持集团账号、商场账号使用");
        }

        // 当前登录用户的名称
        String userName = AuthContextUtil.getCurrentUser().getName();
        String lastTwoChar = MyStrUtil.getLastTwoChar(AuthContextUtil.getCurrentUser().getId());
        var param = "{\"username\":\"" + userName + lastTwoChar + "\"}";
        var encry_Key = "e1892627a38747c092832becaca87a09";
        var ret_url = "http://insight.laikemap.com/#/city-map/insight/store-Insight";
        var encryKey = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest("LaikeEncryptKey", 10000L));
        if (encryKey.getCode() == 1 && encryKey.getData() != null && StringUtils.isNotBlank(encryKey.getData().getConfigValue())) {
            String[] keys = encryKey.getData().getConfigValue().split("_");
            encry_Key = keys[0];
            if (keys.length > 1) {
                ret_url = keys[1];
            }
        }

        String cryptData = AesUtil.encryptData(param, encry_Key);
        // 调用3rd接口
        var result = trdHttpClient.Any(new AnyHttpRequest() {{
            setMethod("LaikeLogin");
            setMallID(10000);
            setRequestObjs(new ArrayList<>() {{
                add(cryptData);
            }});
        }});
        String failMsg = result.getMessage();
        if (result.code == 1) {
            var mb_res = result.getFormatData(AnyInvokeBaseModel.class);
            failMsg = mb_res.getExceptionMessage();
            if (mb_res != null && mb_res.getSuccess()) {
                var mb_obj_res = JsonUtil.parseObject(mb_res.getResponse(),
                        LaikeLoginResponse.class);
                if (mb_obj_res != null && mb_obj_res.getData() != null) {
                    return BizResultUtil.success(ret_url + "?token=" + mb_obj_res.getData().getToken());
                }
                failMsg = mb_obj_res.getMessage();
            } else {
                var err_res = JsonUtil.parseObject(mb_res.getResponse(),
                        LaikeLoginResponse.class);
                if (err_res != null) {
                    if (err_res.getError().contains("帐号已过期")) {
                        failMsg = "账号已过期，如需续费请联系客户经理处理";
                    } else
                        failMsg = err_res.getMessage() + "," + err_res.getError();
                }
            }
        } else if (result.code == -1) {
            return BizResultUtil.fail("授权超时,请返回重试");
        }
        return BizResultUtil.fail(failMsg);
    }

    private AbstractMap.SimpleEntry<Boolean, String> checkMaint(String maintCode, List<Long> mids) {
        if (mids.size() == 0)
            return new AbstractMap.SimpleEntry<>(false, "您还未开通此服务");
        // ExecutorService executorService = Executors.newFixedThreadPool(mids.size());
        ExecutorService executorService = new ThreadPoolExecutor(mids.size(), mids.size(),
                0L, TimeUnit.MILLISECONDS,
                new LinkedBlockingQueue<Runnable>());
        List<Callable<AbstractMap.SimpleEntry<Boolean, String>>> tasks = new ArrayList<>();
        {
            if (mids != null && mids.size() > 0)
                // 创建任务列表
                for (int i = 0; i < mids.size(); i++) {
                    int finalI = i;
                    tasks.add(() -> {
                        // 执行任务的代码
                        var mid = mids.get(finalI);

                        GetMaintRequest getMaintRequest = new GetMaintRequest();
                        getMaintRequest.setProdCode(maintCode);
                        getMaintRequest.setMallId(mid);
                        try {
                            ResultVO<BizResult<Object>> maintResult = pmsServiceClient.check(getMaintRequest);
                            if (maintResult == null || maintResult.code != 1) {
                                return new AbstractMap.SimpleEntry<>(false, "您还未开通此服务");
                            }
                            if (((BizResult) maintResult.data).getBizCode() != 1) {
                                return new AbstractMap.SimpleEntry<>(false, ((BizResult) maintResult.data).getMsg());
                            }
                        } catch (Exception var10) {
                            return new AbstractMap.SimpleEntry<>(false, "您还未开通此服务");
                        }
                        return new AbstractMap.SimpleEntry<>(true, "");
                    });
                }
            try {
                // 提交所有任务并等待它们完成
                List<Future<AbstractMap.SimpleEntry<Boolean, String>>> futures = executorService.invokeAll(tasks);
                // 关闭执行器服务
                executorService.shutdown();
                // 处理任务结果
                AbstractMap.SimpleEntry<Boolean, String> retBol = new AbstractMap.SimpleEntry<>(false, "您还未开通此服务");
                for (Future<AbstractMap.SimpleEntry<Boolean, String>> future : futures) {
                    retBol = future.get();
                    if (retBol.getKey())
                        return retBol;
                }
                return retBol;
            } catch (Exception e) {
            }
        }
        return new AbstractMap.SimpleEntry<>(false, "您还未开通此服务");
    }
    //endregion

    //region
    @Autowired
    private ClientUser clientUser;

    @ApiOperation("获取商场卡等级配置")
    @RequestMapping(value = "GetMemberCardConfig", method = RequestMethod.POST)
    public BizResult getMemberCardConfig(@RequestBody BaseMallIDRequest request) {
        var mallCardRes = clientUser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallID()));
        return new BizResult(mallCardRes.getCode(), mallCardRes.getMessage(), mallCardRes.getData());
    }

    //endregion


    //region  CustomExtConfig
    /**
     * 根据key获取研发配置
     * @param request
     * @return
     */
    @ApiOperation("根据key获取研发配置")
    @RequestMapping(value = "GetMallExtentionConfig", method = RequestMethod.POST)
    public CustomBaseResponse<GetMallExtentionConfigDto> getMallExtentionConfig(@RequestBody GetMallExtentionConfigRequest request) {
        return customExtConfigClient.GetMallExtentionConfig(request);
    }

    /**
     * 根据key修改研发配置
     * @param request
     * @return
     */
    @ApiOperation("根据key修改研发配置")
    @RequestMapping(value = "AddMallExtentionConfig", method = RequestMethod.POST)
    public CustomBaseResponse<Boolean> addMallExtentionConfig(@RequestBody AddMallExtentionConfigRequest request)
    {
        CMSUserDTO currentUser=AuthContextUtil.getCurrentUser();
        request.setOpertor(currentUser.getName());
        request.setOpetorID(currentUser.getId());
        return customExtConfigClient.AddMallExtentionConfig(request);
    }
    //endregion

    //region
    @Autowired
    private  ClientTuan clientTuan;
    /**
     * 获取一级分类
     *
     * @param request
     * @return
     */
    @ApiOperation("获取团购分类")
    @RequestMapping(value = "Tuan/GetCategorys", method = RequestMethod.POST)
    public ResultVO GetCategorys(@RequestBody GetCategorysRequest request) {
        var result = clientTuan.GetCategorys(request);
        return new ResultVO<>(result.getCode(), result.getMessage(), result.getData());
    }

    //endregion


    //region 用户中心配置

    /**
     * 获取用户资料配置
     * @param request
     * @return
     */
    @ApiOperation("获取用户资料配置")
    @RequestMapping(value = "MallCardSetting/GetMallCardSetting", method = RequestMethod.POST)
    public BizResult<MallCardSettingCModel> getMallCardSetting(@RequestBody MallCardSettingGetRequest request){
        var mallSettingRes= clientUser.GetMallCardSetting(request);
        if(mallSettingRes.getCode()!=1){
            return new BizResult<>(0,"获取资料配置失败");
        }
        return new BizResult<>(mallSettingRes.getData());
    }

    /**
     * 获取商场所有用户标签
     * @param request
     * @return
     */
    @ApiOperation("获取商场所有用户标签")
    @RequestMapping(value = "User/GetMemberTagList", method = RequestMethod.POST)
    public BizResult<List<MemberTagCModel>> getMemberTagList(@RequestBody BaseMallIDRequest request) {
        var mallTagRes = clientUser.getMemberTagList(new GetMemberTagListRequest(request.getMallID()));
        if(mallTagRes.getCode()!=1){
            return new BizResult<>(0,"获取商场所有用户标签失败");
        }
        return new BizResult<>(mallTagRes.getData());
    }
    //endregion

    //region 获取省市区

    /**
     * 获取省市区
     * @param request
     * @return
     */
    @ApiOperation("获取省市区")
    @RequestMapping(value = "Region/GetRegionListByParentID", method = RequestMethod.POST)
    public ResponseModel<List<RegionModel>> getRegionListByParentID(@RequestBody GetRegionSubSetRequest request){
       return  mallClient.getRegionListByParentID(request);
    }
    //endregion

    //region 获取集团下所有的商场

    /**
     * 获取集团下所有的商场
     * @param request
     * @return
     */
    @ApiOperation("获取集团下所有的商场")
    @RequestMapping(value = "Mall/GetGroupMallList", method = RequestMethod.POST)
    public BizResult<List<MallInfoSimpleModel>> getGroupMallList(@RequestBody  GetGroupMallRequest request) {
        var mallListRes = mallClient.GetGroupMallList(request);
        if (mallListRes.getCode() != 1 || mallListRes.getData() == null) {
            return new BizResult<>(0, "获取集团下所有的商场失败");
        }
        return new BizResult<>(mallListRes.getData().List);
    }
    //endregion

    @ApiOperation("查询基础数据字典")
    @GetMapping(value = "/getBasicDataByCode")
    public BizResult<List<BasicDataResponse>> getBasicDataByCode(@RequestParam String code) {
        List<BasicDataResponse> basicData = basicDataService.getBasicDataByCode(code);
        return new BizResult<>(basicData);
    }

    @ApiOperation("获取商场的小程序列表")
    @RequestMapping(value = "/getWxMiniAppList", method = RequestMethod.POST)
    public BizResult<List<AcquireWxMiniAppDto>> getWxMiniAppList(@RequestBody GetWxMiniAppListRequest request) {
        // 使用请求中的isPublish参数，如果为null则默认为false
        Boolean isPublish = request.getIsPublish() != null ? request.getIsPublish() : false;
        AcquireWxMiniAppListRequest acquireRequest = new AcquireWxMiniAppListRequest(request.getMallID(), isPublish);
        var result = liteAppClient.acquireWxMiniAppList(acquireRequest);
        if (result.getCode() == 1 && result.getData() != null) {
            return new BizResult<>(result.getData());
        }
        throw new BizException(result.getCode(), result.getMessage());
    }

    /**
     * 获取商场信息
     * @param request 请求参数，包含商场ID
     * @return 商场信息
     */
    @ApiOperation("获取商场信息")
    @PostMapping("/GetMallInfo")
    public BizResult<MallInfoModel> getMallInfo(@RequestBody BaseMallIDRequest request) {
        var mallInfoRequest = new GetMallInfoRequest();
        mallInfoRequest.setMallid(request.getMallID());
        var result = mallClient.GetMallInfo(mallInfoRequest);
        if (result.getCode() == 1 && result.getData() != null) {
            return new BizResult<>(result.getData());
        }
        throw new BizException(result.getCode(), result.getMessage());
    }

    /**
     * 查询商场服务列表
     * @param request 请求参数，包含商场ID、状态、分页信息
     * @return 商场服务模块列表
     */
    @ApiOperation("查询商场服务列表")
    @PostMapping("/GetModuleList")
    public BizResult<List<ModuleModel>> getModuleList(@RequestBody GetModuleListRequest request) {
        return commonService.getModuleList(request);
    }
}
