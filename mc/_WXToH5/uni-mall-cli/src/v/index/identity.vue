<template>
  <view>
    <view v-if="!viewHidden">
      <mc-head title="登录" :showHome="false" :showBack="!hidden" backdelta="-1" @goBack="backlog"></mc-head>
      <view class="logowrap" :style="platform === 'mp-alipay' ? '' : wrapStyle" :class="platform === 'mp-weixin' ? '' : ''">
        <view v-if="mallLogo" :class="'logoimg ' + (animatezoom ? 'zoomin' : 'zoomout')">
          <image class="wxlogo" :src="mallLogo" id="wxlogo" :style="'width:' + logodata.width + 'rpx;height:' + logodata.height + 'rpx;'" @load="getlogoScale"></image>
        </view>
        <!-- 快捷登录 -->
        <view class="wxloginpg" v-if="hidden">
          <view class="hd">
            <text>{{ mallName }}</text>
          </view>
          <view v-if="!imgUrl" style="height: 200rpx" id="imgUrl"></view>
          <view v-if="imgUrl">
            <image :src="imgUrl" :class="'adpic ' + (showadvice ? 'dis_block' : 'dis_none')" id="imgUrl" :style="'height:' + imgheight + 'px;'" @load="adImgLoad"></image>
          </view>
          <view :class="showadvice ? 'btnmar' : ''">
            <view class="btns">
              <!-- 云Mall开卡 -->
              <view v-if="isAliMall">
                <button type="default" :class="'highbtn ' + alipayBtnClass" @click="openAliCard">快捷注册登录并授权自动积分</button>
                <view class="wxcard_tip_icon" @click="aliCardInfos">
                  <image src="https://i1.mallcoo.cn/sp_mall/74v4h0f8-79af-4934-9c59-109125936201.png"></image>
                </view>
              </view>
              <template v-else>
                <!-- #ifdef MP-ALIPAY || MP-WEIXIN -->
                <button v-if="isShowNormalBtn" type="default" :class="'highbtn ' + alipayBtnClass" @click="loginTap">{{ loginName }}</button>
                <button v-else type="default" :class="'highbtn ' + alipayBtnClass" open-type="getPhoneNumber" @getphonenumber="decryptPhoneNumber">{{ loginName }}</button>
                <!-- #endif -->
              </template>
              <!-- #ifdef H5 -->
              <template v-if="isInsideWallet">
                <button v-if="isShowNormalBtn" type="default" class="highbtn" @click="loginTap">快捷登录</button>
                <UPButton v-else class="highbtn" @click="unionMobileCode" scope="scope.mobile,scope.paybonus">快捷登录</UPButton>
              </template>
              <!-- #endif -->
              <button class="borbtn" @click="showloginpg">{{ loginName2 }}</button>
            </view>

            <!-- 用户协议 -->
            <view class="agreement" v-if="agreement.IsOpenUserAgreement && agreement.IsEnable">
              <view class="icheckbox" @click="agreementClick">
                <view :class="'icheck ' + (agreement.IsDefultChecked ? 'cur' : '')"></view>
              </view>
              <view class="agreementsub">
                <text v-if="!!agreement.TipsCopywritingPrefix" class="consent" @click="agreementClick">{{ agreement.TipsCopywritingPrefix }}</text>
                <template v-if="agreement.IsAgreementContent">
                  <text v-if="(agreement.AgreementShowType === 0 || agreement.AgreementShowType === 2) && !!agreement.AgreementName" class="content" @click="showAgreement" data-type="agre" :data-config="agreement.Config"
                    >《{{ agreement.AgreementName }}》</text
                  >
                  <template v-if="agreement.AgreementShowType === 0 && !!agreement.AgreementName && !!agreement.PrivacyAgreementName">及</template>
                  <template v-if="agreement.AgreementShowType === 0 && !!agreement.PrivacyAgreementName">
                    <text class="content" @click="showAgreement" data-type="private" :data-config="agreement.Config1">《{{ agreement.PrivacyAgreementName }}》</text>
                  </template>
                  <view v-if="agreement.AgreementShowType === 1 && !!agreement.AgreementDiyContent" class="cus_content" @click="agreementClick">
                    <mc-richtext :text="agreement.AgreementDiyContent"></mc-richtext>
                  </view>
                </template>
              </view>
            </view>
          </view>
          <view class="fixedtxts taC">
            <text>未注册的手机号验证后将自动为您创建账户</text>
          </view>
        </view>

        <!-- 手机号登录 -->
        <view :class="'loginpg ' + (animateslide ? 'lslide' : 'rslide')">
          <view class="ltit dis_flex">
            <text>登录/注册</text>
          </view>
          <view class="inforbox">
            <view class="enterbar mobilebar">
              <view class="areatap" @click="showPicker"
                ><text class="arealabel"
                  >+<text id="txtInternationalCode">{{ selAreaCode }}</text></text
                ></view
              >
              <mc-picker :value="currentID" :visible.sync="isShowPicker" mode="selector" :default-props="defaultProps" :options="areaCode" default-type="ID" @confirm="confirmCodePicker($event, item)"><text>选择国际区号</text></mc-picker>
              <input :value="mobileV" type="number" class="sm-input" @input="getMobile" placeholder-class="place-holder" placeholder="手机号" />
            </view>
            <view class="enterbar dis_flex" style="padding: 30rpx 6rpx" v-if="isGraphicVcode && !passwordLog.isAccountLog && !isUserNewGraphic">
              <!-- 触发键盘时会导致页面底部留白很多 ios和安卓效果不同，故根据手机不同型号判断 ios enableNative为true 默认，安卓enableNative为false-->
              <input type="text" class="sm-input" v-if="isIos" :value="graphicVcode" @input="getGraphicVCode" placeholder-class="place-holder" placeholder="图形验证码" maxlength="4" />
              <input type="text" class="sm-input" v-else :enableNative="false" :value="graphicVcode" @input="getGraphicVCode" placeholder-class="place-holder" placeholder="图形验证码" maxlength="4" />
              <view class="codepic">
                <image :src="graphicVcodeImg" class="icodeimg"></image>
                <view class="uiconfont uicon-refresh" @click="getGraphicVcode"></view>
              </view>
            </view>
            <view class="enterbar dis_flex" v-if="!passwordLog.isAccountLog">
              <input type="number" class="sm-input" :enableNative="false" v-model="mobileVcode" @input="getMobileVCode" placeholder-class="place-holder" placeholder="短信验证码" />
              <view class="getcode" @click="getVcode">{{ btnVcodeText }}</view>
            </view>
            <view class="enterbar dis_flex" v-if="passwordLog.isAccountLog">
              <input :password="!passwordLog.passwordInvisible" class="sm-input" :enableNative="false" :value="password" @input="inputName('password', $event)" placeholder-class="place-holder" placeholder="登录密码" />
              <view :class="'uiconfont ' + (passwordLog.passwordInvisible ? 'uicon-visible' : 'uicon-mimayincang')" @click="handlepwdisvisible"></view>
            </view>
          </view>
          <!-- #ifdef H5 -->
          <!-- h5需要账号密码登录 -->
          <view class="accountlog" v-if="passwordLog.isSupport">
            <text @click="accountChange">{{ !passwordLog.isAccountLog ? '账号密码登录' : '短信验证码登录' }}</text>
            <text @click="gotopasswordreset">忘记密码?</text>
          </view>
          <!-- #endif -->
          <view class="lbtn">
            <view class="s_btn_lg marb10" :class="disabledLoginBtn" @click="checkForm">登录</view>
            <!-- #ifdef MP-ALIPAY -->
            <button class="borbtn" @click="backlog">返回</button>
            <!-- #endif -->
          </view>

          <!-- 用户协议 -->
          <view class="agreement" v-if="agreement.IsOpenUserAgreement && agreement.IsEnable">
            <view class="icheckbox" @click="agreementClick">
              <view :class="'icheck ' + (agreement.IsDefultChecked ? 'cur' : '')"></view>
            </view>
            <view class="agreementsub">
              <text v-if="!!agreement.TipsCopywritingPrefix" class="consent" @click="agreementClick">{{ agreement.TipsCopywritingPrefix }}</text>
              <template v-if="agreement.IsAgreementContent">
                <text v-if="(agreement.AgreementShowType === 0 || agreement.AgreementShowType === 2) && !!agreement.AgreementName" class="content" @click="showAgreement" data-type="agre" :data-config="agreement.Config"
                  >《{{ agreement.AgreementName }}》</text
                >
                <template v-if="agreement.AgreementShowType === 0 && !!agreement.AgreementName && !!agreement.PrivacyAgreementName">及</template>
                <template v-if="agreement.AgreementShowType === 0 && !!agreement.PrivacyAgreementName">
                  <text class="content" @click="showAgreement" data-type="private" :data-config="agreement.Config1">《{{ agreement.PrivacyAgreementName }}》</text>
                </template>
                <view v-if="agreement.AgreementShowType === 1 && !!agreement.AgreementDiyContent" class="cus_content" @click="agreementClick">
                  <mc-richtext :text="agreement.AgreementDiyContent"></mc-richtext>
                </view>
              </template>
            </view>
          </view>
        </view>
      </view>
    </view>

    <!--弹框-->
    <view class="modal-slot-text">
      <!--开卡中-->
      <block v-if="aliCardstate === 1">
        <view class="loadRound">
          <text></text>
          <text></text>
          <text></text>
          <text></text>
          <text></text>
          <text></text>
          <text></text>
          <text></text>
        </view>
        <view class="mcon">
          <view class="sword">正在开通您的会员卡</view>
        </view>
        <view class="btnbox">
          <view class="s_btn disabled"
            >正在开通<text class="stime">({{ waitTimeLoading }}s)</text></view
          >
        </view>
      </block>

      <!--开卡成功-->
      <block v-if="aliCardstate === 2">
        <view class="opensuc">
          <view class="mcon">
            <view class="mico"></view>
            <view class="sword">会员卡开通成功</view>
            <!-- <view class="sword1">开卡成功提示文案</view> -->
          </view>
          <view class="btnbox">
            <view class="s_btn" @click="aliOnComplated"
              >完成<text v-if="waitTimeLoading">({{ waitTimeSuccess }}s)</text></view
            >
            <view class="s_btn s_btn1" @click="gotoUser">去查看会员卡</view>
          </view>
        </view>
      </block>

      <!--开卡失败-->
      <block v-if="aliCardstate === 3">
        <view class="openfail">
          <view class="mcon">
            <view class="mico"></view>
            <view class="sword">会员卡排队中</view>
            <view class="sword1">抱歉，正在排队开卡，成功开通前您还不能使用会员相关功能及权益，可在个人中心中重试</view>
          </view>
          <view class="btnbox">
            <view class="s_btn" @click="gotoPage" data-url="/v/home/user/index" data-routetype="replaceAll">前往个人中心</view>
          </view>
        </view>
      </block>
    </view>

    <!-- 协议弹窗 -->
    <mc-popprotocol
      :useCustomEvent="true"
      :useUserAuthorize="useUserAuthorize"
      :agreement="agreementData"
      :isAliMall="isAliMall"
      :isAutoChecked="isAutoChecked"
      @confirm="handleConfirmAgreement"
      @cancel="handleCancelAgreement"
      @getUserAuthorize="getUserAuthorize"
    ></mc-popprotocol>

    <!-- 支付宝快捷开卡提示弹框 -->
    <mc-modal ref="cardinfoModal">
      <view class="cardinfo_hd">快捷注册登录并授权积分说明</view>
      <view class="cardinfo_bd">
        <view class="field"
          ><text class="label">- 授权积分：</text> 我们将利用支付宝会员卡功能，在下个页面由您授权后，通过支付宝获取您的<text class="label">手机号</text>。通过使用手机号完成注册登录同时，授权支付宝向我们分享您在场内使用支付宝支付产生的<text
            class="label"
            >交易数据（消费商户、消费时间、支付金额和支付宝UID），</text
          >以便我们自动为您累积消费积分。</view
        >
      </view>
    </mc-modal>

    <!--黑名单弹框-->
    <view class="modal_blacklist" v-if="blacklist.isShow">
      <view class="blackbox">
        <view class="modal-title">提示</view>
        <image src="https://i1.mallcoo.cn/sp_mall/72scj671-1c54-4c3b-98d9-fac6dc5c5393.png" class="tipico"></image>
        <!--禁用时-->
        <block v-if="blacklist.type === 1">
          <view class="contxt"><text>您使用的手机号存在风险\n请前往客服台寻找工作人员处理</text></view>
          <button class="confirmbtn" @click="closeblackpop">知道了</button>
        </block>
        <!--必须用小程序授权方式时-->
        <block v-else-if="blacklist.type === 2">
          <!-- #ifdef H5 -->
          <view class="contxt"><text>您使用的手机号存在风险\n请从小程序中登录并使用</text></view>
          <!-- #endif -->
          <!-- #ifdef MP-ALIPAY || MP-WEIXIN -->
          <view class="contxt"><text>您使用的手机号存在风险\n请使用快捷登录完成注册登录</text></view>
          <!-- #endif -->

          <view class="btns">
            <!-- 云Mall开卡 -->
            <button v-if="isAliMall" type="default" :class="'highbtn ' + alipayBtnClass" @click="openAliCard">快捷登录注册</button>
            <template v-else>
              <!-- #ifdef MP-ALIPAY || MP-WEIXIN -->
              <button v-if="isShowNormalBtn" type="default" :class="'highbtn ' + alipayBtnClass" @click="loginTap">{{ loginName }}</button>
              <button v-else type="default" :class="'highbtn ' + alipayBtnClass" open-type="getPhoneNumber" @getphonenumber="decryptPhoneNumber">{{ loginName }}</button>
              <!-- #endif -->
            </template>
            <!-- #ifdef H5 -->
            <template v-if="isInsideWallet">
              <button v-if="isShowNormalBtn" type="default" class="highbtn" @click="loginTap">快捷登录</button>
              <UPButton v-else :class="highbtn" @click="unionMobileCode" scope="scope.mobile,scope.paybonus">快捷登录</UPButton>
            </template>
            <template v-else>
              <button class="s_btn_lg" @click="closeblackpop">知道了</button>
            </template>
            <!-- #endif -->
            <button class="borbtn" @click="closeblackpop">其它手机号登录</button>
          </view>
        </block>
        <view class="telbox" @click="showphone" v-if="blacklist.serviceMobile"><view class="iconfont iconxianxingdianhua"></view>拨打客服电话</view>
        <mc-phonemodal :isShow="blacklist.isShowPhoneModal" :phone="blacklist.serviceMobile" @close="closePhoneModal"></mc-phonemodal>
      </view>
      <view class="modal-mask"></view>
    </view>

    <!-- 图形验证码插件 -->
    <mc-jdcode v-if="isUserNewGraphic" ref="mcJdcodeRef"></mc-jdcode>
  </view>
</template>

<script>
  import identity from './assets/user/index'
  export default identity
</script>
<style>
  page {
    background-color: #fff;
    min-height: 100vh;
  }
</style>
<style lang="scss" scoped>
  @import '/assets/css/login.scss';
</style>
