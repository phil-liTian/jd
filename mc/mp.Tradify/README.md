<!--
 * @Author: phil
 * @Date: 2025-08-08 17:10:58
-->

## 数智用户业务部 - 交易运营平台

### components 文件说明：

jd-base 存放基础组件， 通用组件, 与业务无关
jd-business 存放业务组件

### jd-base 组件要求最外层 class 类名与组件名相同 具体可见 jd-button

    base组件命名要求 JdXxxx 驼峰命名 使用Jd开头

### antdv 通用样式可在 utils/theme 里面调整

### 要求有单元测试 已集成 vitest

```js
npm i && npm run start
```

## 业务

### 登录和退出登录

#### 地址： https://passport.jd.com/new/login.aspx

#### 测试环境对接时需要配置 host: 11.138.99.154 passport.jd.com

#### 退出登录(🌟🌟🌟)：

接口文档 https://joyspace.jd.com/pages/lw440H8g4vSn7EtxSieI?clientId=65dbb3bb116d4fadbdea54b9e828b229

实践下来，文档中第一种方式无法清空 cookie,在生产中有相同问题。第二种方式可以发到生产中,亲测是有效的，注意必须配置 credentials

```js
const lp = `${location.origin}/login`;
fetch('https://sso.jd.com/exit?callback=?', { method: 'get', credentials: 'include' }).then(() => {
	window.location.href = lp;
});
```

### 实名认证

#### 生产环境地址: https://eauth.jd.com/?channel=00006&source=JYYYPT&bussCode=REAL_NAME&scene=SMRZ

测试环境地址: http://qyrz-pc-new.jd.com/detail?channel=00006&source=RAS_TEST&scene=SMRZ&bussCode=REAL_NAME
测试环境需要配置 host, 同时需要注意的是，在 chrome 浏览器中包括无痕模式使用都可能有问题。建议使用火狐浏览器测试。

```host
# SwitchHosts! （用户中心和合同中心共用版host）

#登录服务
11.183.142.57 passport.jdpay.com passport.jddglobal.com ams.jdpay.com passport.jdtest.net
#127.0.0.1 passport.jdpay.com passport.jddglobal.com ams.jdpay.com

11.183.142.54 biz.jd.com biz.jdpay.com

#京东pin登录  负责人：董宗磊（dongzonglei）  金鹏（ jinpeng15）
11.50.81.23 passport.jd.net
#11.158.100.247 passport.jd.com
# 11.159.209.245 passport.jd.com
11.138.99.154 passport.jd.com

#商城注册，默认验证码：123456
11.158.49.226 reg.jd.com

#滑块，备用host，当只能访问内网时需要开启才能登录。负责人：胡伟（huwei111）
11.205.1.184 iv.jd.com

11.91.176.89 sso.jd.com sso.jdpay.com authcode.jd.com sso.jdwl.com sso.baitiao.com sso.yiyaojd.com sso.jdazcn.com sso.jdcloud.com

#H5登陆：http://biz.jd.com/login/h5/guide.do
11.183.137.207 h5-tobs.jd.com qiye.jd.com

#商城m站登录 负责人：卞祥（bianxiang）沈志明(shenzhiming)
192.168.144.119 plogin.jdpay.com
11.159.22.64 plogin.m.jd.com bplogin.m.jd.com

# 短链host，邀请操作员链接使用
11.158.69.5 3.cn

#测试环境
11.183.141.163 qyerp.jd.com
11.183.137.185 shanhai.jd.com shanhai-test.jd.com

#京东商城pin注册地址
11.158.90.80 account-toolkit.jd.com

#jdos新
11.183.152.132 ums.testerp.jd.com

# oss测试环境（合同相关）
11.183.18.20  s3-internal.guan-test-1.jdd-beta.local

#科技登录
11.183.193.131 uas.jd.com


#产品中心host
11.183.137.116 test-damai-prod.jd.com
# 测试环境
# 前端
11.183.136.35 jxt-oms.jd.com # 前端新应用
11.183.93.156 jccaba-s.jd.com # 前端旧应用

# 后端
11.183.86.101 jccaba-s.service.jd.com #菁管+后端 sit2 // 后端老应用
11.183.157.183 jkfws-unicard.jd.com  # 后端新服务-nginx配置转发到后端机器

#-------CCO测试------
#11.159.105.33 reg.jd.com
11.138.1.171 reg.jdtest.net
#融资的测试host
#11.183.226.172 loan.jd.com
11.183.136.35 loan.jd.com
#测试CCO修改手机和邮箱
121.226.221.7 aq.jd.com
121.226.221.7 sec.m.jd.com
```
