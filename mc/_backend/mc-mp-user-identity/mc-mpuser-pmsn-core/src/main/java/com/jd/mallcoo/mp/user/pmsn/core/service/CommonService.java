
package com.jd.mallcoo.mp.user.pmsn.core.service;

import com.jd.mallcoo.mall.contract.client.MPServiceClient;
import com.jd.mallcoo.mall.contract.service.GetBasicDataByCodeRequest;
import com.jd.mallcoo.mall.service.WeakPwdService;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.enums.UserTypeEnum;
import lombok.NonNull;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 公用服务
 *
 * @author xyy
 * @date 2020-09-01
 */
@Service
public class CommonService {


    @Autowired
    private MPServiceClient mpServiceClient;

    @Autowired
    private WeakPwdService weakPwdService;

    private static final String REGEX_PWD = "^(?![A-Za-z0-9]+$)(?![a-z0-9_\\W]+$)(?![A-Za-z_\\W]+$)(?![A-Z0-9_\\W]+$)(?![A-Z0-9\\W]+$)[\\w\\W]{8,}$";
    //"^(?![A-Z]*$)(?![a-z]*$)(?![0-9]*$)(?![^a-zA-Z0-9]*$)\\S{6,8}$"
    //"^(?![A-Za-z0-9]+$)(?![a-z0-9\\W]+$)(?![A-Za-z\\W]+$)(?![A-Z0-9\\W]+$)[a-zA-Z0-9\\W]{8,}$"
    //"^(?![A-Za-z0-9]+$)(?![a-z0-9\\W]+$)(?![A-Za-z\\W]+$)(?![A-Z0-9\\W]+$)[a-zA-Z0-9\\W]{8,}$";
    //"^(?![A-Za-z0-9]+$)(?![a-z0-9_\\W]+$)(?![A-Za-z_\\W]+$)(?![A-Z0-9_\\W]+$)(?![A-Z0-9\\W]+$)[\\w\\W]{8,}$"
    private static final String[] successiveKeys = new String[]{
            "qwe", "wer", "ert", "rty", "tyu", "yui", "uio", "iop",
            "ewq", "rew", "tre", "ytr", "uyt", "iuy", "oui", "poi",
            "asd", "sdf", "dfg", "fgh", "ghj", "hjk", "jkl",
            "dsa", "fds", "gfd", "hgf", "jhg", "kjh", "lkj",
            "zxc", "xcv", "cvb", "vbn", "bnm",
            "cxz", "vcx", "bvc", "nbv", "mnb",
            "qaz", "wsx", "edc", "rfv", "tgb", "yhn", "ujm",
            "zaq", "xsw", "cde", "vfr", "bgt", "nhy", "mju",
            "zse", "xdr", "cft", "vgy", "bhu", "nji", "mko",
            "esz", "rdx", "tfc", "ygv", "uhb", "ijn", "okm",
    };

    //region 用户类型校验
    /*
     * 查看当前用户类型可访问的用户类型数据
     *
     * @return List<Integer>
     */
    public List<Integer> buildAvailableUserTypes(@NonNull UserTypeEnum userType) {
        if (userType == null) {
            throw new NullPointerException("userType is marked non-null but is null");
        } else {
            List<Integer> userTypes = new ArrayList<>();
            switch (userType) {
                case INNER_USER:
                    userTypes.add(UserTypeEnum.INNER_USER.getCode());
                    userTypes.add(UserTypeEnum.OPERATION_USER.getCode());
                    userTypes.add(UserTypeEnum.GROUP_MALL_USER.getCode());
                    userTypes.add(UserTypeEnum.MALL_USER.getCode());
                    userTypes.add(UserTypeEnum.SHOP_USER.getCode());
                    userTypes.add(UserTypeEnum.MALL_GROUP_USER.getCode());
                    break;
                case OPERATION_USER:
                    userTypes.add(UserTypeEnum.OPERATION_USER.getCode());
                    userTypes.add(UserTypeEnum.GROUP_MALL_USER.getCode());
                    userTypes.add(UserTypeEnum.MALL_USER.getCode());
                    userTypes.add(UserTypeEnum.SHOP_USER.getCode());
                    userTypes.add(UserTypeEnum.MALL_GROUP_USER.getCode());
                    break;
                case GROUP_MALL_USER:
                    userTypes.add(UserTypeEnum.GROUP_MALL_USER.getCode());
                    userTypes.add(UserTypeEnum.MALL_USER.getCode());
                    userTypes.add(UserTypeEnum.SHOP_USER.getCode());
                    break;
                case MALL_USER:
                    userTypes.add(UserTypeEnum.MALL_USER.getCode());
                    userTypes.add(UserTypeEnum.SHOP_USER.getCode());
                    break;
                case GROUP_SHOP_USER:
                    userTypes.add(UserTypeEnum.SHOP_USER.getCode());
                    break;
                case SHOP_USER:
                    userTypes.add(UserTypeEnum.SHOP_USER.getCode());
                    break;
                case MALL_GROUP_USER:
                    userTypes.add(UserTypeEnum.MALL_GROUP_USER.getCode());
                    userTypes.add(UserTypeEnum.MALL_USER.getCode());
                    userTypes.add(UserTypeEnum.SHOP_USER.getCode());
                    break;
                default:
                    break;
            }
            return userTypes;
        }
    }

    /*
     * 查看当前用户类型可查看的用户类型数据，用于下拉框选择
     *
     * @return List<UserTypeEnum>
     */
    public List<UserTypeEnum> getAvailableUserTypes(@NonNull UserTypeEnum userType) {

        List<UserTypeEnum> userTypes = new ArrayList<>();
        switch (userType) {
            case INNER_USER:
                userTypes.add(UserTypeEnum.INNER_USER);
                userTypes.add(UserTypeEnum.OPERATION_USER);
                userTypes.add(UserTypeEnum.MALL_GROUP_USER);
                userTypes.add(UserTypeEnum.GROUP_MALL_USER);
                userTypes.add(UserTypeEnum.MALL_USER);
                userTypes.add(UserTypeEnum.SHOP_USER);
                break;
            case OPERATION_USER:
                userTypes.add(UserTypeEnum.OPERATION_USER);
                userTypes.add(UserTypeEnum.MALL_GROUP_USER);
                userTypes.add(UserTypeEnum.GROUP_MALL_USER);
                userTypes.add(UserTypeEnum.MALL_USER);
                userTypes.add(UserTypeEnum.SHOP_USER);
                break;
            case GROUP_MALL_USER:
                userTypes.add(UserTypeEnum.GROUP_MALL_USER);
                userTypes.add(UserTypeEnum.MALL_USER);
                userTypes.add(UserTypeEnum.SHOP_USER);
                break;
            case MALL_USER:
                userTypes.add(UserTypeEnum.MALL_USER);
                userTypes.add(UserTypeEnum.SHOP_USER);
                break;
            case GROUP_SHOP_USER:
                userTypes.add(UserTypeEnum.SHOP_USER);
                break;
            case SHOP_USER:
                userTypes.add(UserTypeEnum.SHOP_USER);
                break;
            case MALL_GROUP_USER:
                userTypes.add(UserTypeEnum.MALL_GROUP_USER);
                userTypes.add(UserTypeEnum.MALL_USER);
                userTypes.add(UserTypeEnum.SHOP_USER);
                break;
            default:
                break;
        }
        return userTypes;
    }

    /*
     * 查看当前用户类型可操作的用户类型数据，用于开户及编辑
     *
     * @return List<UserTypeEnum>
     */
    public List<UserTypeEnum> getAvailableOptionUserTypes(@NonNull UserTypeEnum userType) {

        List<UserTypeEnum> userTypes = new ArrayList<>();
        switch (userType) {
            case INNER_USER:
                userTypes.add(UserTypeEnum.INNER_USER);
                userTypes.add(UserTypeEnum.OPERATION_USER);
                break;
            case OPERATION_USER:
                userTypes.add(UserTypeEnum.MALL_GROUP_USER);
                userTypes.add(UserTypeEnum.MALL_USER);
                userTypes.add(UserTypeEnum.SHOP_USER);
                break;
            case GROUP_MALL_USER:
                userTypes.add(UserTypeEnum.MALL_USER);
                userTypes.add(UserTypeEnum.SHOP_USER);
                break;
            case MALL_USER:
                userTypes.add(UserTypeEnum.MALL_USER);
                userTypes.add(UserTypeEnum.SHOP_USER);
                break;
            case MALL_GROUP_USER:
                userTypes.add(UserTypeEnum.MALL_GROUP_USER);
                userTypes.add(UserTypeEnum.MALL_USER);
                userTypes.add(UserTypeEnum.SHOP_USER);
                break;
            default:
                break;
        }
        return userTypes;
    }
    //endregion

    //region 弱密码校验

    /**
     * 弱口令校验
     */
    public boolean checkWeakPassword(String name, String password) throws BizException {

        //校验长度
        if (password.length() < 8 || password.length() > 32) throw new BizException(ExceptionEnum.PWD_LENGTH_ERROR);

        //校验空格
        if (password.contains(" ")) throw new BizException(ExceptionEnum.PWD_SPACE_ERROR);
        //校验账号名
        if (password.contains(name)) throw new BizException(ExceptionEnum.PWD_NAME_ERROR);
        //正则校验
        if (!password.matches(REGEX_PWD))
            throw new BizException(ExceptionEnum.PWD_REGEX_ERROR);
        //校验连续字符
        checkSuccessivePassword(password);
        //检验自定义关键字
        checkKeyPassword(password);
        //校验弱密码库
        if (weakPwdService.exists(password)) throw new BizException(ExceptionEnum.PWD_WEAK_ERROR);

        return true;
    }

    private void checkSuccessivePassword(String password) {
        var lowPassword = password.toLowerCase();
        for (var k : successiveKeys) {
            if (lowPassword.contains(k)) throw new BizException(ExceptionEnum.PWD_SUCCESSIVE_ERROR);
        }
        var arr = lowPassword.toCharArray();
        for (var i = 1; i < arr.length - 1; i++) {
            var firstIndex = Integer.valueOf(arr[i - 1]);
            var secondIndex = Integer.valueOf(arr[i]);
            var thirdIndex = Integer.valueOf(arr[i + 1]);
            if (firstIndex.equals(secondIndex) && firstIndex.equals(thirdIndex)) {
                throw new BizException(ExceptionEnum.PWD_SUCCESSIVE_ERROR);
            }
            if (thirdIndex - secondIndex == 1 && secondIndex - firstIndex == 1) {
                throw new BizException(ExceptionEnum.PWD_SUCCESSIVE_ERROR);
            }
        }
    }

    private void checkKeyPassword(String password) {
        GetBasicDataByCodeRequest request = new GetBasicDataByCodeRequest();
        request.setCode("26");
        var result = mpServiceClient.getBasicData(request);
        if (result.code == 1 && result.data != null && result.data.bizCode == 1 && result.data.data != null) {
            var keys = result.data.data.stream().map(x -> x.getName()).collect(Collectors.toList());
            var lowPassword = password.toLowerCase();
            for (var k : keys) {
                var lowKey = k.toLowerCase();
                if (lowPassword.contains(lowKey)) throw new BizException(ExceptionEnum.PWD_KEY_ERROR);
            }
        }
    }
    //endregion
}

