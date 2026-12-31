package com.jd.mallcoo.custom.core.service.custom;

import cn.hutool.core.util.StrUtil;
import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardModel;
import com.jd.mallcoo.custom.contract.base.mq.UserMobileChangeRequest;
import com.jd.mallcoo.custom.contract.dto.comm.Element;
import com.jd.mallcoo.custom.contract.dto.comm.ModuleRequest;
import com.jd.mallcoo.custom.contract.dto.xajr.BindAddTagRequest;
import com.jd.mallcoo.custom.contract.dto.xajr.BindDataResponse;
import com.jd.mallcoo.custom.contract.dto.xajr.RemoveTagRequest;
import com.jd.mallcoo.custom.contract.dto.xajr.UserQueryResponse;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.user.UserBaseResponse;
import com.jd.mallcoo.custom.core.client.user.dto.*;
import com.jd.mallcoo.custom.core.service.MqSendService;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.core.service.comm.CustomPageService;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;

@Service
public class XAJRCService extends ServiceBase {
    @Resource
    private CustomPageService customPageService;

    private String Gender_New(int val) {
        String result = "0";
        if (val == 1) {
            result = "2";
        }
        if (val == 2) {
            result = "1";
        }
        return result;
    }

    private String SearchRegister(BaseUserIdRequest request) {
        var user = getCurrUser(new BaseUserIdRequest() {{
            setMallID(request.getMallID());
            setUserId(request.getUserId());
        }});
//        if (StrUtil.isEmpty(user.Remark20)) {
            var wxUserInfo = clientuser.getWxUserInfo(new GetUserSNSInfoRequest(request.getMallID(), request.getUserId(), 3));
            if (wxUserInfo.getCode() != 1 || wxUserInfo.getData() == null) {
                throw new BizException(wxUserInfo.getCode(), wxUserInfo.getMessage());
            }
            var SearchRegisterResp = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallID());
                setMethod("SearchRegister");
                setArgs(new ArrayList<>() {{
                    add(user.getMobile());
                    add(user.OpenID);
                    add(wxUserInfo.getData().Unionid);
                    add(String.format("https://i1.mallcoo.cn/sp_mall/%s", ("sp_mall/76/91/o1/91-4197-499f-8ca1-2c2db55eec87.png").replace("/", "").replace("sp_mall", "")));
                    add(user.NickName);
                    add(Gender_New(user.getGender_New()));
                    add(user.Province);
                    add("中国");
                    add(user.City);
                    add(user.IDNum);
                }});
            }});
            if (!SearchRegisterResp.success()) {
                throw new BizException(SearchRegisterResp.getCode(), SearchRegisterResp.getMessage());
            }
            Map<String, String> map = new HashMap<>();
            map.put("Remark20", SearchRegisterResp.getData());
            PostUserRequest postUserRequest = new PostUserRequest() {{
                setUserInfo(JSON.toJSONString(map));
                setUserPostCModel(new UserPostCModel() {{
                    setMallID(request.getMallID());
                    setID(request.getUserId());
                }});
            }};
            UserBaseResponse response = clientuser.postUser(postUserRequest);
            return SearchRegisterResp.getData();
//        }
//        return Tuples.of(user.getRemark20(), false);
    }

    public String CreateMemberNotify(MQOpenOrBindingMallCardModel request) {
        var cardConfig = getExtConfig(request.getMallID(), "XAJRC_SearchRegister");
        if (StringUtils.isEmpty(cardConfig)) {
            throw new BizException(0,"未开通此功能");
        }
        return SearchRegister(new BaseUserIdRequest() {{
            setMallID(request.getMallID());
            setUserId(request.UID);
        }});
    }

    public String mobileChange(UserMobileChangeRequest request) {
        var cardConfig = getExtConfig(request.getMallID(), "XAJRC_SearchRegister");
        if (StringUtils.isEmpty(cardConfig)) {
            throw new BizException(0, "未开通此功能");
        }
        return SearchRegister(new BaseUserIdRequest() {{
            setMallID(request.getMallID());
            setUserId(request.UserID);
        }});
//        Tuple2<String, Boolean> memberId = SearchRegister(new BaseUserIdRequest() {{
//            setMallID(request.getMallID());
//            setUserId(request.UserID);
//        }});
//        if (!memberId.getT2()) {
//            var userUpdateResp = thirdApi.AnyMallCard(new AnyRequest() {{
//                setMallID(request.MallID);
//                setMethod("userUpdate");
//                setArgs(new ArrayList<>() {{
//                    add(memberId.getT1());
//                    add(request.getNewMobile());
//                    add(null);
//                    add(null);
//                    add(null);
//                    add(null);
//                    add(null);
//                    add(null);
//                    add(null);
//                    add(null);
//                    add(null);
//                }});
//            }});
//            return userUpdateResp.success();
//        }
//        return true;
    }

    public List<BindDataResponse> bindData(BaseUserIdRequest request) {
        var moduls = customPageService.getModulsByName(new ModuleRequest() {{
            setConfigNo("authenticate");
            setMallID(request.getMallID());
        }});
        var userTagData = clientuser.GetMemberTagByUserID(new GetMemberTagByUserIDRequest() {{
            setMallid(request.getMallID());
            setUserId(request.getUserId());
        }});
        userTagData.success();

        String memberId = SearchRegister(request);
        var userQueryResponse = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("userQuery");
            setArgs(new ArrayList<>() {{
                add(memberId);
            }});
        }});
        userQueryResponse.success();
        var list = userQueryResponse.getFormatDataList(UserQueryResponse.class);
        var mallcard = getCurrUserCard(request);
        for (Element ele : moduls.stream().filter(x -> x.getModuleId().equals("module1")).findFirst().get().getElementList()) {
            if (list.stream().noneMatch(x -> !StrUtil.isEmpty(x.getSource()) && Arrays.stream(x.getSource().split(",")).anyMatch(k -> k.equals(ele.getProperty().get("sourceType").getValue()))) && userTagData.getData().getMemberTagList().stream().anyMatch(x -> x.getId().equals(Long.valueOf(ele.getProperty().get("tagId").getValue())))) {
                var removeTagResult = clientuser.DeleteMemberTag(new DeleteMemberTagRequest() {{
                    setMallID(request.getMallID());
                    setMobile(mallcard.getMobile());
                    setRemark("用户解绑认证");
                    setMemberTagIDList(new ArrayList<>() {{
                        add(Long.valueOf(ele.getProperty().get("tagId").getValue()));
                    }});
                }});
                if (removeTagResult.success()) {
                    userTagData.getData().setMemberTagList(userTagData.getData().getMemberTagList().stream().filter(x -> !Objects.equals(x.getId(), Long.valueOf(ele.getProperty().get("tagId").getValue()))).collect(Collectors.toList()));
                }
            }
        }
        return moduls.stream().filter(x -> x.getModuleId().equals("module1")).findFirst().get().getElementList().stream().map(x -> new BindDataResponse() {{
            setIcon(x.getProperty().get("icon").getValue());
            setIconDisabled(x.getProperty().get("iconDisabled").getValue());
            setName(x.getName());
            setTagId(Long.valueOf(x.getProperty().get("tagId").getValue()));
            setAuthenticate(userTagData.getData().getMemberTagList().stream().anyMatch(k -> k.getId().equals(Long.valueOf(x.getProperty().get("tagId").getValue()))));
        }}).collect(Collectors.toList());
    }
    @Autowired
    private MqSendService mqSendService;
    public Boolean bindAddTag(BindAddTagRequest request) {
        String memberId = SearchRegister(request);
        var moduls = customPageService.getModulsByName(new ModuleRequest() {{
            setConfigNo("authenticate");
            setMallID(request.getMallID());
        }});
        var userQueryResponse = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("userQuery");
            setArgs(new ArrayList<>() {{
                add(memberId);
            }});
        }});
        userQueryResponse.success();
        var list = userQueryResponse.getFormatDataList(UserQueryResponse.class);
        var mallcard = getCurrUserCard(request);
        var userTagData = clientuser.GetMemberTagByUserID(new GetMemberTagByUserIDRequest() {{
            setMallid(request.getMallID());
            setUserId(request.getUserId());
        }});
        userTagData.success();
        var ele = moduls.stream().filter(x -> x.getModuleId().equals("module1")).findFirst().get().getElementList().stream().filter(x -> Long.valueOf(x.getProperty().get("tagId").getValue()).equals(request.getTagId())).findFirst();
        if (ele.isEmpty()) {
            throw new BizException(0, "未找到对应的业主类型");
        }
        if (list.stream().noneMatch(x -> (!StrUtil.isEmpty(x.getSource())) && Arrays.stream(x.getSource().split(",")).anyMatch(k -> k.equals(ele.get().getProperty().get("sourceType").getValue())))) {
            throw new BizException(0, "请到线下认证完成后再试");
        }
        if (userTagData.getData().getMemberTagList().stream().anyMatch(x -> x.getId().equals(request.getTagId()))) {
            throw new BizException(0, String.format("您已完成了%s认证", ele.get().getName()));
        }
        var addTagResult = clientuser.addMemberTag(new AddMemberTagRequest() {{
            setMallID(request.getMallID());
            setMobile(mallcard.getMobile());
            setRemark("身份认证");
            setMemberTagIDList(new ArrayList<>() {
                {
                    add(request.getTagId());
                }
            });
        }});
        addTagResult.success();
        //region 推送
        Map<String, Object> result = new HashMap<>();
        result.put("MallID",request.getMallID());
        result.put("UserID",request.getUserId());
        result.put("ApplyTime", LocalDateTime.now());
        mqSendService.sendMessage("customtopic", "custom.ZhongHuan."+ele.get().getProperty().get("QueueName").getValue()+"." + request.getMallID(), result);
        //endregion
        return true;
    }

    public Boolean removeTag(RemoveTagRequest request) {
        var mallcard = getCurrUserCard(request);
        var removeTagResult = clientuser.DeleteMemberTag(new DeleteMemberTagRequest() {{
            setMallID(request.getMallID());
            setMobile(mallcard.getMobile());
            setRemark("用户解绑认证");
            setMemberTagIDList(new ArrayList<>() {{
                add(request.getTagId());
            }});
        }});
        return removeTagResult.success();
    }

    public String ApplyQrCode(BaseUserIdRequest request) {
        String memberId = SearchRegister(request);
        var ApplyQrCodeResult = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("ApplyQrCode");
            setArgs(new ArrayList<>() {{
                add(memberId);
            }});
        }});
        ApplyQrCodeResult.success();
        return ApplyQrCodeResult.getData();
    }
}
