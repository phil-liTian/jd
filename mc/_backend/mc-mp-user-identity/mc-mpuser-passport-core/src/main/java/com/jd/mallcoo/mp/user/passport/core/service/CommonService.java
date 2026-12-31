
package com.jd.mallcoo.mp.user.passport.core.service;

import com.jd.mallcoo.mall.contract.client.MPServiceClient;
import com.jd.mallcoo.mall.contract.service.GetBasicDataByCodeRequest;
import com.jd.mallcoo.mall.service.WeakPwdService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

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
    //region 弱密码校验

    /**
     * 弱口令校验
     */
    public boolean checkWeakPassword(String name, String password) {

        //校验长度
        if (password.length() < 8 || password.length() > 32) return true;

        //校验空格
        if (password.contains(" ")) return true;
        //校验账号名
        if (password.contains(name)) return true;
        //正则校验
        if (!password.matches(REGEX_PWD)) return true;
        //校验连续字符
        if (checkSuccessivePassword(password)) return true;
        //检验自定义关键字
        if (checkKeyPassword(password)) return true;
        //校验弱密码库
        if (weakPwdService.exists(password)) return true;

        return false;
    }

    private boolean checkSuccessivePassword(String password) {
        var lowPassword = password.toLowerCase();
        for (var k : successiveKeys) {
            if (lowPassword.contains(k)) return true;
        }
        var arr = lowPassword.toCharArray();
        for (var i = 1; i < arr.length - 1; i++) {
            var firstIndex = Integer.valueOf(arr[i - 1]);
            var secondIndex = Integer.valueOf(arr[i]);
            var thirdIndex = Integer.valueOf(arr[i + 1]);
            if (firstIndex.equals(secondIndex) && firstIndex.equals(thirdIndex)) {
                return true;
            }
            if (thirdIndex - secondIndex == 1 && secondIndex - firstIndex == 1) {
                return true;
            }
        }
        return false;
    }

    private boolean checkKeyPassword(String password) {
        var keyPwd = false;
        GetBasicDataByCodeRequest request = new GetBasicDataByCodeRequest();
        request.setCode("26");
        var result = mpServiceClient.getBasicData(request);
        if (result.code == 1 && result.data != null && result.data.bizCode == 1 && result.data.data != null) {
            var keys = result.data.data.stream().map(x -> x.getName()).collect(Collectors.toList());
            var lowPassword = password.toLowerCase();
            for (var k : keys) {
                var lowKey = k.toLowerCase();
                if (lowPassword.contains(lowKey)) {
                    keyPwd = true;
                    break;
                }
            }
        }
        return keyPwd;
    }
    //endregion
}

