package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.common.utils.QRCodeUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.bi.GetUserTagsRequest;
import com.jd.mallcoo.custom.contract.dto.hj.BaseUserInfoResponse;
import com.jd.mallcoo.custom.contract.dto.hj.UserTagMobileChangeRequest;
import com.jd.mallcoo.custom.contract.dto.hj.UserTag_ChangeRequest;
import com.jd.mallcoo.custom.contract.dto.zhonghai.GetMemberCodeResponse;
import com.jd.mallcoo.custom.core.client.bi.dto.UserTagsResponse;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.dto.GetGroupMallRequest;
import com.jd.mallcoo.custom.core.client.mall.dto.MallInfoSimpleModel;
import com.jd.mallcoo.custom.core.client.open.OpenServiceClient;
import com.jd.mallcoo.custom.core.client.open.dto.GetThirdCodeByShopIDParam;
import com.jd.mallcoo.custom.core.client.open.dto.GetThirdCodeRes;
import com.jd.mallcoo.custom.core.client.opservice.OpServiceClient;
import com.jd.mallcoo.custom.core.client.opservice.dto.GetBaseUserInfoRequest;
import com.jd.mallcoo.custom.core.service.comm.SharedService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import javax.annotation.Resource;
import javax.servlet.http.HttpServletResponse;
import java.io.IOException;
import java.util.List;

@RestController
@RequestMapping
public class CommonController extends BaseController {
    @Autowired
    private OpServiceClient opServiceClient;
    @Resource
    private SharedService sharedService;

    @Autowired
    private OpenServiceClient openServiceClient;

    @Autowired
    private MallClient mallClient;
    @ApiOperation("生成二维码")
    @GetMapping("ShopExcitation/qrCode")
    public void getQRCode(String codeContent, HttpServletResponse response) throws IOException {
        System.out.println("codeContent=" + codeContent);
        try {
            /*
             * 调用工具类生成二维码并输出到输出流中
             */
            QRCodeUtil.createCodeToOutputStream(codeContent, response.getOutputStream());
//            log.info("成功生成二维码!");
        } catch (IOException e) {
//            log.warn("发生错误， 错误信息是：{}！", e.getMessage());
            throw e;
        }
    }

    @ApiOperation("根据openId获取用户信息")
    @PostMapping("Common/GetBaseUserInfo")
    public BizResult<BaseUserInfoResponse> GetBaseUserInfo(@RequestBody GetBaseUserInfoRequest request) {
        var data = opServiceClient.GetBaseUserInfo(request);
        BaseUserInfoResponse result = new BaseUserInfoResponse();
        BeanUtils.copyProperties(data.getData(), result);
        return new BizResult<>(result);
    }



    /**
     * 给用户打标签
     * @param request
     * @return
     */
    @RequestMapping(value = "Common/UserTag_Import", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> UserTag_Import(@RequestBody UserTag_ChangeRequest request)
    {
        return getResult(x->sharedService.UserTag_Import(x),request);
    }

    /**
     * 给用户打标签
     * @param request
     * @return
     */
    @RequestMapping(value = "Common/UserTag_Import_Mobile", method = RequestMethod.POST)
    public BizResult<Boolean> UserTag_Import(@RequestBody UserTagMobileChangeRequest request)
    {
        return getResult(x->sharedService.UserTag_Import(x),request);
    }



    /**
     * 给用户删除标签
     * @param request
     * @return
     */
    @RequestMapping(value = "Common/UserTag_Delete", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> UserTag_Delete(@RequestBody UserTag_ChangeRequest request)
    {
        return getResult(x->sharedService.UserTag_Delete(x),request);
    }

    /**
     * 查询用户是否有指定标签
     * @param request
     * @return
     */
    @RequestMapping(value = "Common/IsTagMatch", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> IsTagMatch(@RequestBody UserTag_ChangeRequest request)
    {
        return getResult(x->sharedService.IsTagMatch(x),request);
    }
    @RequestMapping(value = "Common/GetUserTags", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<UserTagsResponse.TagItem>> GetUserTags(@RequestBody GetUserTagsRequest request)
    {
        return getResult(x->sharedService.GetUserTags(x),request);
    }


    @RequestMapping(value = "Common/GetMemberCode", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetMemberCodeResponse> GetMemberCode(@RequestBody BaseUserIdRequest request)
    {
        return getResult(x->sharedService.GetMemberCode(x),request);
    }


    /**
     * 获取第三方code
     * @param request
     * @return
     */
    @RequestMapping(value = "Common/GetThirdCodeByShopID", method = RequestMethod.POST)
    public  BizResult<List<GetThirdCodeRes>> GetThirdCodeByShopID(@RequestBody GetThirdCodeByShopIDParam request){
        var res=openServiceClient.GetThirdCodeByShopID(request);
        return new BizResult<>(res.getCode(),res.getMessage(),res.getData());
    }

    /**
     * 获取集团下所有的商场
     * @param request
     * @return
     */
    @ApiOperation("获取集团下所有的商场")
    @RequestMapping(value = "Mall/GetGroupMallList", method = RequestMethod.POST)
    public BizResult<List<MallInfoSimpleModel>> getGroupMallList(@RequestBody GetGroupMallRequest request) {
        var mallListRes = mallClient.GetGroupMallList(request);
        if (mallListRes.getCode() != 1 || mallListRes.getData() == null) {
            return new BizResult<>(0, "获取集团下所有的商场失败");
        }
        return new BizResult<>(mallListRes.getData().getList());
    }

}
