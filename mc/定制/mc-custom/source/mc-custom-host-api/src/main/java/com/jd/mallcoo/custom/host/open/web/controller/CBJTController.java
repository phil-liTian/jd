package com.jd.mallcoo.custom.host.open.web.controller;

import cn.hutool.crypto.SecureUtil;
import cn.hutool.crypto.asymmetric.KeyType;
import cn.hutool.crypto.asymmetric.RSA;
import com.jd.mallcoo.custom.contract.request.CBJT.EncryptionMobileRequest;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2022-10-17
 */
@RestController
@Api(tags = "崇邦集团")
@RequestMapping("CBJT")
public class CBJTController extends BaseController {

    @ApiOperation("生成加密手机号")
    @PostMapping("GetShuYanEncryptionMobile")
   public BizResult<String> getShuYanEncryptionMobile(@RequestBody EncryptionMobileRequest request){

        String pub = "MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQCFMMGpgWArKe/sEF9XU+O3yhjgczB7tUUPk9+EfI1zjIjk3QIQf9Jh3soyhf4cs4YDASQUiUoiAAcISJUJavVxUY3UJUtaiTn54guxupSa8qlOpGivVnGfoZpMJETE2ICi3wReJ/U+7jFKobEmg6LYrBocAK+/CfHJSzUe4/DZnwIDAQAB";
        String pri = "MIICdQIBADANBgkqhkiG9w0BAQEFAASCAl8wggJbAgEAAoGBAIUwwamBYCsp7+wQX1dT47fKGOBzMHu1RQ+T34R8jXOMiOTdAhB/0mHeyjKF/hyzhgMBJBSJSiIABwhIlQlq9XFRjdQlS1qJOfniC7G6lJryqU6kaK9WcZ+hmkwkRMTYgKLfBF4n9T7uMUqhsSaDotisGhwAr78J8clLNR7j8NmfAgMBAAECgYBhw3UTn7RgWosSQr5I0nnfCQgTkFmxJFBJ6+fwTqBhhXFiVFtUkw5w6mCOj04D8T5X7Dl4nYF9zXlb+jLzU8BOToVxtZqMAYdBlfcP7HjkdcFEKXiwX3b4Dv8yqjcoiljbxGytsLu22+3aW4SI9SI7BDZ0l4L3mlYU2PTz85bNuQJBAPrLK87aWq9rX59CZOnwmEHyPjTq3z4G1n4mtWBcmNvK+EuBAA6wcSxAS2f6R1qVqnANxfZhTcfCi3wE4BmgcC0CQQCH9Jb7vhCeertrTrycOnHIUXk58gSmzs3aiwA3vAeZnL6FOjRPgrfuDe9PxfjfB/Qy+5sRbzvsRHq15/ooq0R7AkAgfDqzc5M1j7n2HhqGNvTx7dfi8N1z4lzcQFVUIwplxfe9h/si6/Xs3nMmB8RAVoyaMR6IWHhDvM5mhRcmGqMNAkBn2UDrEoeHRqCamw4fF9WJ+hHrXR6IfDdp0/tal1oG0GAHTCphAayVPjeqa8JqOp0hxGbyrlDLbJN/F69SGWC5AkAu6mUgzXRyav7HNgNAWy4e5spDY3bSSLUqeNTNZeyEMkp3ltgfKlQ2Eh1HT7eM+Kd4uDgUCfVyMn/j1cEx+bjx";

        RSA rsa = SecureUtil.rsa(null, pub);
        String string = rsa.encryptBase64(request.getMobile(), KeyType.PublicKey);
        System.out.println(string);

        RSA rsa2 = SecureUtil.rsa(pri, null);
        String decrypt = rsa2.decryptStr(string, KeyType.PrivateKey);
        return  new BizResult<>(string);
    }
}

