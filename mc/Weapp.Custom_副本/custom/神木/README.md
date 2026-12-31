2023/08/15
定制登录，添加 cookie 里面有 shenmu_mobile_num，先展示验证码登录

identity.js

var shenmu_mobile_num= common.getCookie("shenmu_mobile_num");
if(shenmu_mobile_num){
    this.setData({
        mobile: shenmu_mobile_num,
    })
    this.showloginpg()
}

identity.wxml
 <input type="number" class="sm-input" bindinput="getMobile" placeholder-class="place-holder" placeholder="手机号"  value="{{mobile}}"/>
