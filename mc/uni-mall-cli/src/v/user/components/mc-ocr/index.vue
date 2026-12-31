<template>
  <view>
    <view class="ocr-main" :class="{ hide_bg: halfscreen && pageStatus > 3 }" v-if="pageStatus > 0">
      <block v-if="halfscreen">
        <view class="ocr-img" v-if="previewImage && pageStatus <= 3" @touchstart="handleTouchstart" @touchend="handleTouchend" @touchmove="handleTouchmove">
          <image class="_image" :style="{ transform: 'rotate(' + rotateStyle + 'deg) scale(' + rotateScale + ')' }" mode="aspectFit" :src="previewImage" />
        </view>
      </block>
      <block v-else>
        <view class="ocr-img" v-if="previewImage" @touchstart="handleTouchstart" @touchend="handleTouchend" @touchmove="handleTouchmove">
          <image class="_image" :style="{ transform: 'rotate(' + rotateStyle + 'deg) scale(' + rotateScale + ')' }" mode="aspectFit" :src="previewImage" />
        </view>
      </block>
      <view class="discern" v-if="pageStatus === 2 || pageStatus === 3">
        <view class="loading">
          <view class="img">
            <view class="yuan" style="animation-delay: 0s"></view>
            <view class="yuan" style="animation-delay: 0.8s"></view>
          </view>
          <view class="d-f1" v-if="pageStatus === 2">上传中...</view>
          <view class="d-f1" v-if="pageStatus === 3">正在识别...</view>
          <view class="load_proc">
            <view class="pl_t">
              <view class="pl_tm" :class="{ p2: pageStatus === 3 }" :style="{ width: uploadStatus + '%' }"></view>
              <view class="pl_tm1" v-if="pageStatus === 3"></view>
            </view>
            <view class="pl_b">
              <view class="pl_m1">上传</view>
              <view class="pl_m2">识别</view>
            </view>
          </view>
        </view>
        <view class="dot-list">
          <view class="dot" v-for="(item, index) in dotList" :key="index" :style="{ 'animation-delay': item.delay + 's', left: item.x + 'rpx', top: item.y + 'rpx' }"></view>
        </view>
      </view>
      <view class="ocr-bottom" v-if="pageStatus > 0">
        <view class="ocr-bb-tip" v-if="pageStatus === 1.1">
          请旋转图片确保文字竖向可阅读
        </view>
        <view class="ocr-botbtns" v-if="pageStatus === 1.1">
          <view class="ocr-bb-l">
            <view class="ocr-bb-link l_s" @tap="reOpenCamera">重拍</view>
          </view>
          <view class="ocr-bb-l">
            <view class="ocr-bb-litem ocr-bb_btn1" @tap="handlerotate" :data-t="1">
              <image src="/@sources_i1/sp_mall/74sbc93f-ba0e-4ccf-8219-ffc3debaf489.png" mode="widthFix" style="width: 30rpx" />
              <view>左旋</view>
            </view>
            <view class="ocr-bb-litem ocr-bb_btn1" @tap="handlerotate" :data-t="2">
              <image src="/@sources_i1/sp_mall/71s9c56f-2d04-4c74-84b1-fac68607ac04.png" mode="widthFix" style="width: 30rpx" />
              <view>右旋</view>
            </view>
          </view>
          <view class="ocr-bb-l">
            <view class="ocr-bb_btn l_s" @tap="handleIdentfy">确定</view>
          </view>
        </view>
        <view class="ocr-botbtns" v-if="pageStatus === 2 || pageStatus === 3">
          <view class="ocr-bb-l">
            <view class="ocr-bb-link" @tap="handleCancle">取消</view>
          </view>
          <view class="ocr-bb-l"></view>
        </view>
      </view>
      <!-- 上传识别接口完成 -->
      <view class="ocr-botbox" :class="{ trans_bottom: scrollType === 2 }" v-if="pageStatus > 3 && pageStatus < 6">
        <view class="ocr_scroll_icon">
          <image class="_image" src="https://i1-t.mallcoo.cn/sp_mall/79sa9088-a253-4606-b3c4-9513d73298e4.png" mode="widthFix" style="width: 32rpx" />
          {{ scrollType === 2 ? '滑动返回结果' : '滑动查看票据' }}
        </view>
        <view class="ocr-bb-t">
          <view class="left-img" @tap.stop="backcancel">
            <view class="arrow-l-back"></view>
          </view>
          <view class="center">识别结果{{ identifyErrorStatus === 1 ? '有误' : '' }}</view>
          <view class="left-img"></view>
        </view>
        <!-- 识别结果 -->
        <block v-if="identifyStatus === 1 && identifyData">
          <view class="ocr-bb-inner">
            <view class="res_list" :class="{ es_list: identifyErrorStatus === 1 }">
              <block v-if="identifyData.shopList && identifyData.shopList.length">
                <block v-if="identifyErrorStatus === 1">
                  <view class="res_item" :class="{ selected: shopErrForm.shopId }" @tap="chooseShopProp" data-propname="shopId" style="display: block">
                    <view class="res_item_c" v-for="(item, index) in identifyData.shopList" :key="index">
                      <view class="res_item_l">
                        <image class="_image" mode="aspectFit" :src="item.shopLogo" />
                      </view>
                      <view class="res_item_r">{{ item.shopName }}</view>
                    </view>
                    <view class="res_item_b">
                      <view class="uiconfont uicon-solidcheck res_s"></view>
                    </view>
                  </view>
                </block>
                <block v-else>
                  <view class="p_tip" v-if="identifyData.shopList.length > 1"> 请您选择正确的商户识别结果，若您觉得以下识别结果存在错误，请点击“识别结果有误”按钮 </view>
                  <view class="res_item" :class="{ active: shopsIndex === index, res_item_mul: identifyData.shopList.length > 1 }" v-for="(item, index) in identifyData.shopList" :key="index" @tap="selectShop" :data-index="index">
                    <view class="res_item_l">
                      <image class="_image" mode="aspectFit" :src="item.shopLogo" />
                    </view>
                    <view class="res_item_r">{{ item.shopName }}</view>
                    <view class="res_item_b" v-if="identifyData.shopList.length > 1">
                      <view class="uiconfont uicon-solidcheck res_s"></view>
                    </view>
                  </view>
                </block>
              </block>
              <view class="res_item" :class="{ selected: shopErrForm.consumptionTime }" v-if="identifyData.consumptionTime" @tap="chooseShopProp" data-propname="consumptionTime">
                <view class="res_item_r">{{ identifyData.consumptionTime }}</view>
                <view class="res_item_b" v-if="identifyErrorStatus === 1">
                  <view class="uiconfont uicon-solidcheck res_s"></view>
                </view>
              </view>
              <view class="res_item" v-else>
                <view class="res_item_r _err">消费时间：未能识别</view>
              </view>
              <view class="res_item" :class="{ selected: shopErrForm.amount }" v-if="identifyData.amount !== null && identifyData.amount >= 0" @tap="chooseShopProp" data-propname="amount">
                <view class="res_item_r">¥{{ identifyData.amount }}</view>
                <view class="res_item_b" v-if="identifyErrorStatus === 1">
                  <view class="uiconfont uicon-solidcheck res_s"></view>
                </view>
              </view>
              <view class="res_item" v-else>
                <view class="res_item_r _err">消费金额：未能识别</view>
              </view>
            </view>
            <view class="p_tip" v-if="identifyErrorStatus === 1"> 抱歉，您可以重新拍摄，或标记出错误信息提交人工审核 </view>
            <view class="p_tip" v-else>请核对识别结果，如识别有误，您可重新拍摄</view>
          </view>
          <block v-if="hasUnidentify && unidentifyNum < 3">
            <view class="ocr-bb_btns">
              <view class="ocr-bb_btn b_s" @tap="backcancel">返回</view>
              <view class="ocr-bb_btn1 b_s" @tap="openGuide">重拍一张</view>
            </view>
          </block>
          <block v-else>
            <view class="ocr-bb_btns" v-if="identifyErrorStatus === 1">
              <view class="ocr-bb_btn b_s" @tap="backcancel" v-if="unidentifyNum >= 2 || knowReopenNum >= 3">返回</view>
              <view class="ocr-bb_btn2 b_s" @tap="openGuide" v-else>重拍一张</view>
              <view class="ocr-bb_btn3 b_s" :class="{ active_btn: isSelectShopErr }" @tap="handleHumanSubmit"> 提交人工审核 </view>
            </view>
            <view class="ocr-bb_btns" v-else-if="unidentifyNum >= 2 || knowReopenNum >= 3">
              <view class="ocr-bb_btn b_s" @tap="backcancel">返回</view>
              <view class="ocr-bb_btn3 b_s active_btn" @tap="handleHumanSubmit"> 提交人工审核 </view>
            </view>
            <view class="ocr-bb_btns" v-else>
              <view class="ocr-bb_btn b_s _err" @tap="handleIdentifyError">识别结果有误</view>
              <view class="ocr-bb_btn1 b_s" @tap="handleSubmit">确定</view>
            </view>
          </block>
        </block>
        <block v-if="identifyStatus !== 1">
          <view class="ocr-bb-inner _err_bb_inner">
            <view class="res_list">
              <block v-if="identifyStatus === 3000">
                <view class="res_item flex_space_bet">
                  <view class="res_item_l">未识别到</view>
                  <view class="res_item_r theme">商户名</view>
                </view>
              </block>
              <block v-else-if="identifyStatus === 2999 || identifyStatus === 4004">
                <view class="res_item flex_space_bet">
                  <view class="res_item_l">{{ errStatusStr }}</view>
                  <view class="res_item_r">
                    <image class="err_icon_tip" mode="aspectFit" src="/@sources_i1/sp_mall/72sc774a-6a8a-40f3-b520-8b973a5dc0c8.png" />
                  </view>
                </view>
                <block v-if="identifyData.allShopList && identifyData.allShopList.length">
                  <view class="res_item" v-for="(item, index) in identifyData.allShopList" :key="index">
                    <view class="res_item_l">
                      <image class="_image" mode="aspectFit" :src="item.shopLogo" />
                    </view>
                    <view class="res_item_r">{{ item.shopName }}</view>
                  </view>
                </block>
              </block>
              <block v-else-if="identifyStatus === 1008">
                <view class="res_item flex_space_bet">
                  <view class="res_item_l">未识别到</view>
                  <view class="res_item_r theme">时间</view>
                </view>
              </block>
              <block v-else-if="identifyStatus === 1013">
                <view class="res_item flex_space_bet">
                  <view class="res_item_l">未识别到</view>
                  <view class="res_item_r theme">金额</view>
                </view>
              </block>
              <block v-else-if="identifyStatus === 1021">
                <view class="res_item flex_space_bet">
                  <view class="res_item_l">未识别到</view>
                  <view class="res_item_r theme">时间、金额</view>
                </view>
              </block>
              <view class="res_item flex_space_bet" v-else>
                <view class="res_item_l">{{ errStatusStr }}</view>
                <view class="res_item_r">
                  <image class="err_icon_tip" mode="aspectFit" src="/@sources_i1/sp_mall/72sc774a-6a8a-40f3-b520-8b973a5dc0c8.png" />
                </view>
              </view>
              <view class="res_item flex_space_bet" v-if="identifyStatus === 3001">
                <view class="res_item_l title">本商场</view>
                <view class="res_item_r name">{{ MallName }}</view>
              </view>
            </view>
          </view>
          <view class="p_tip_center">
            <view v-if="identifyStatus === 3002">
              仅支持部分小票类型
              <block v-if="shopReceiptImgUrl"> ，点击查看<view class="_link" @tap="openGuide4">示例票据</view> </block>
            </view>
            <view v-if="identifyStatus === 3000 || identifyStatus === 1008 || identifyStatus === 1013 || identifyStatus === 1021"> 请拍摄清晰且完整的票据 </view>
            <view v-if="identifyData.customerServicePhoneCheck && identifyData.customerServicePhone">
              如有疑问可点击联系
              <view class="_link" @tap="openMoblie">
                <image class="icon_phone" mode="aspectFit" src="/@sources_i1/sp_mall/72s379e0-d910-4689-a909-49c76b67cc15.png" />
                商场工作人员
              </view>
            </view>
            <view v-else> 如有疑问请联系商场工作人员 </view>
          </view>
          <view class="ocr-bb_btns">
            <block v-if="notSuportTicketNum >= 3">
              <view class="ocr-bb_btn b_s3" @tap="backcancel">返回</view>
            </block>
            <block v-else-if="(notMallTicketNum >= 2 || unidentifyNum >= 2 || (serialNo === 3 && notMallTicketNum >= 1)) && identifyData.pointsTicket !== false && !cantSubmitHuman">
              <view class="ocr-bb_btn b_s" @tap="backcancel">返回</view>
              <view class="ocr-bb_btn3 b_s active_btn" @tap="handleHumanSubmit"> 提交人工审核 </view>
            </block>
            <block v-else-if="isOpenAutoPoint && (identifyStatus === 2999 || identifyStatus === 4004)">
              <view class="ocr-bb_btn b_s" @tap="backcancel">返回</view>
              <view class="ocr-bb_btn1 b_s" @tap="goPointList">去自动积分</view>
            </block>
            <block v-else-if="serialNo >= 3">
              <view class="ocr-bb_btn b_s3" @tap="backcancel">返回</view>
            </block>
            <block v-else>
              <view class="ocr-bb_btn b_s" @tap="backcancel">返回</view>
              <view class="ocr-bb_btn1 b_s" @tap="openGuide">重拍一张</view>
            </block>
          </view>
        </block>
      </view>
      <!-- 七分屏积分成功 -->
      <view class="ocr-botbox" v-if="pageStatus >= 7">
        <view class="ocr-bb-t">
          <view class="left-img" @tap.stop="backcancel">
            <view class="arrow-l-back"></view>
          </view>
          <view class="center">识别结果</view>
          <view class="left-img"></view>
        </view>
        <view v-if="pageStatus === 8">
          <!-- 提交结果成功 -->
          <view class="ocr-bb-inner center_inner">
            <view class="ocr_sus_main" v-if="infos">
              <view class="ocr_sus_t"></view>
              <view class="ocr_sus_b">
                <view class="ocr_sus_i_img">
                  <image class="_image" mode="aspectFit" src="/@sources_i1/sp_mall/7fn7rba2-ff9f-4b26-92b4-b35d02ac4210.png" />
                </view>
                <view class="ocr_sb_status">积分成功</view>
                <view class="ocr_sb_msg">
                  <view class="sm_item">
                    <view class="sm_l">成功积分</view>
                    <view class="sm_r bonus">{{ infos.consumeBonus }}</view>
                  </view>
                  <view class="sm_item">
                    <view class="sm_l">消费金额</view>
                    <view class="sm_r">¥{{ infos.amount }}</view>
                  </view>
                  <view class="sm_item">
                    <view class="sm_l">消费商户</view>
                    <view class="sm_r">
                      {{ infos.shopList && infos.shopList.length ? infos.shopList[0].shopName : '' }}
                    </view>
                  </view>
                  <view class="sm_item">
                    <view class="sm_l">消费时间</view>
                    <view class="sm_r">{{ infos.consumptionTime }}</view>
                  </view>
                </view>
              </view>
            </view>
          </view>
          <view class="ocr-bb_btns">
            <view class="ocr-bb_btn b_s" @tap="seeRecordDetail">查看详情</view>
            <view class="ocr-bb_btn1 b_s" @tap="reStart">再积一笔</view>
          </view>
        </view>
        <view v-else>
          <view class="ocr-bb-inner center_inner">
            <view class="ocr_sus_load">
              <view class="ocr_sus_load_img">
                <image class="_image" mode="aspectFit" src="/@sources_i1/sp_mall/71p2jfc6-f524-4483-a2a0-ad362cc85875.png" />
              </view>
              <view class="ocr_sus_load_t">提交中...</view>
            </view>
          </view>
        </view>
      </view>
      <!-- 提交人工结果 -->
      <view class="ocr-botbox" v-if="pageStatus === 6">
        <view class="ocr-bb-t">
          <view class="left-img" @tap.stop="backcancel">
            <view class="arrow-l-back"></view>
          </view>
          <view class="center">提交结果</view>
          <view class="left-img"></view>
        </view>
        <view>
          <!-- 提交结果成功 -->
          <view class="ocr-bb-inner center_inner" v-if="submitStatus === 1">
            <view class="uiconfont uicon-solidcheck sub_s"></view>
            <view class="res_sub">提交成功</view>
            <view class="sub_tip">消费积分将在2-3个工作日内进行审核，审核通过后发放积分，请保留您的票据直至确认积分成功</view>
          </view>
          <!-- 提交结果失败 -->
          <view class="ocr-bb-inner center_inner" v-else>
            <view class="uiconfont uicon-tips sub_s _err"></view>
            <view class="res_sub">消费积分审核未通过</view>
            <view class="sub_err">未通过原因：{{ rejectMsg }}</view>
          </view>
          <view class="ocr-bb_btns">
            <view class="ocr-bb_btn b_s" @tap="reStart">再积一笔</view>
            <view class="ocr-bb_btn1 b_s" @tap="seeRecord">查看申请记录</view>
          </view>
        </view>
      </view>
    </view>
    <view class="alert_main" v-if="showGuideNum === 1 || showGuideNum === 3">
      <view class="am_mask"></view>
      <view class="am_body">
        <view class="am_con">
          <mc-ocr-guide></mc-ocr-guide>
        </view>
        <view class="ocr-bb_btns" :class="{ 'flex_center': halfscreen, 'vis_hide': !showGuideBtn }">
          <view class="ocr-bb_btn b_s1" @tap="closeGuide">关闭</view>
          <view class="ocr-bb_btn1 b_s2" @tap="knowReopen" v-if="showGuideNum === 1">知晓并重拍</view>
        </view>
      </view>
    </view>
    <view class="alert_main" v-if="showGuideNum === 4">
      <view class="am_mask"></view>
      <view class="am_body">
        <view class="am_title"> 示例票据 </view>
        <view class="am_imgs">
          <image class="_image" mode="widthFix" :src="shopReceiptImgUrl"></image>
        </view>
        <view class="ocr-bb_btns flex_center">
          <view class="ocr-bb_btn1 b_s1" @tap="closeGuide">确定</view>
        </view>
      </view>
    </view>
    <view class="toast_main" :class="{ act: hasNoChance }">
      <view class="tm_body">
        <view class="tm_i">
          <view class="uiconfont uicon-tips"></view>
        </view>
        <view class="tm_con">抱歉，今日拍照次数已超限，您暂时无法使用拍照积分。如需积分可至客服台咨询，感谢您的理解！</view>
      </view>
    </view>
    <view class="toast_main" :class="{ act: hasNoAct }">
      <view class="tm_body">
        <view class="tm_i">
          <view class="uiconfont uicon-tips"></view>
        </view>
        <view class="tm_con">抱歉，您暂时无法使用拍照积分。如需积分可至客服台咨询，感谢您的理解！</view>
      </view>
    </view>
    <view class="screen_main" v-if="halfscreen && showHalf && pageStatus <= 3">
      <view class="sm_mask"></view>
      <view class="sm_box">
        <view class="sm_body">
          <view class="sm_tt">
            <text>自助积分</text>
            <view class="sm_icon" @tap="closeHalfScreen">x</view>
          </view>
          <view class="sm_m">
            <view class="ocr-msg">
              <view class="ocr-msg-con">
                <view class="ocr-msg-ch">
                  <text class="_text">拍照必要内容</text>
                </view>
                <view class="ocr-msg-cb">
                  <view class="ocr-msg-cb_item">商户名</view>
                  <view class="ocr-msg-cb_item">金额</view>
                  <view class="ocr-msg-cb_item">日期</view>
                </view>
              </view>
              <view class="ocr-msg-con">
                <view class="ocr-msg-ch">
                  <text class="_text">拍摄方式</text>
                </view>
                <view class="ocr-msg-cp">
                  <image class="_image" src="/@sources_i1/sp_mall/76n2p957-bf0c-496a-b3a5-7312a65388ed.png"></image>
                </view>
                <view class="ocr-msg-cb">
                  <view class="ocr-msg-cb_item _line">将小票拍摄完整清晰</view>
                  <view class="ocr-msg-cb_item _line">建议拍摄时，票面平行于手机</view>
                </view>
              </view>
              <view class="ocr-msg-con">
                <view class="ocr-msg-ch">
                  <text class="_text">支持票类</text>
                </view>
                <view class="ocr-msg-cb">
                  <view class="ocr-msg-cb_item">消费单</view>
                  <view class="ocr-msg-cb_item">结账单</view>
                </view>
              </view>
            </view>
          </view>
          <view class="sm_b">
            <view class="sm_b_line" @tap="openGuide">查看拍照积分指南 ></view>
            <view class="ocr-bb_btns">
              <view class="ocr-bb_btn b_s" @tap="closeHalfScreen">关闭</view>
              <view class="ocr-bb_btn1 b_s" @tap="openOcr">拍照积分</view>
            </view>
          </view>
        </view>
      </view>
    </view>
    <canvas id="canvasId" :style="{ width: canvasWidth + 'px', height: canvasHeight + 'px', visibility: 'hidden' }"></canvas>
  </view>
</template>

<script>
import mcOcrGuide from '../mc-ocr-guide/mc-ocr-guide.vue'
  const dotList = [
    {
      x: 10,
      y: 10,
      delay: 1.3,
    },
    {
      x: 110,
      y: 410,
      delay: 2.3,
    },
    {
      x: 10,
      y: 310,
      delay: 3.1,
    },
    {
      x: 210,
      y: 210,
      delay: 0.3,
    },
    {
      x: 610,
      y: 110,
      delay: 4.2,
    },
    {
      x: 70,
      y: 210,
      delay: 5.9,
    },
    {
      x: 510,
      y: 40,
      delay: 3.2,
    },
    {
      x: 10,
      y: 10,
      delay: 1.8,
    },
    {
      x: 190,
      y: 410,
      delay: 0.3,
    },
    {
      x: -40,
      y: 310,
      delay: 2.1,
    },
    {
      x: 310,
      y: 210,
      delay: 0.9,
    },
    {
      x: 510,
      y: 160,
      delay: 5.3,
    },
    {
      x: 170,
      y: 310,
      delay: 3.2,
    },
    {
      x: 550,
      y: 60,
      delay: 2.1,
    },
    {
      x: 190,
      y: 720,
      delay: 0.8,
    },
    {
      x: 240,
      y: 390,
      delay: 2.7,
    },
    {
      x: 390,
      y: 230,
      delay: 0,
    },
    {
      x: 510,
      y: -160,
      delay: 1,
    },
    {
      x: 200,
      y: 610,
      delay: 6,
    },
    {
      x: 500,
      y: 660,
      delay: 2,
    },
  ]

  let timer = null
  let outTimer = null
  export default {
    props: {
      halfscreen: {
        default: false,
        type: Boolean,
      },
    },
    components: {
      mcOcrGuide,
    },
    data() {
      return {
        canvasWidth: 1000,
        canvasHeight: 1000,

        seaMoreTips: '识别结果',
        dotList: dotList,

        businesscircleurl: '',
        pageStatus: 0,
        hasUploading: false,
        showUploadBtn: false,
        previewImage: '',
        imageFullpath: '',
        tempFiles: null,
        identifyStatus: 0,
        identifyData: null,
        cantSubmitHuman: false,
        hasUnidentify: false,
        submitStatus: 0,
        rejectMsg: '',
        errStatusStr: '',
        identifyErrorStatus: 0,
        shopsIndex: 0,
        shopErrForm: {
          shopId: false,
          consumptionTime: false,
          amount: false,
        },
        isSelectShopErr: false,
        showGuideNum: 0,
        hasNoChance: false,
        uploadStatus: 0,
        showHalf: false,
        hasNoAct: false,
        rotateStyle: 0,
        infos: null,
        subscribeMessageConfig: [
          {
            msgkey: 1400,
            template: null,
          },
          {
            msgkey: 1401,
            template: null,
          },
        ],
        knowReopenNum: 0,
        notMallTicketNum: 0,
        unidentifyNum: 0,
        pixelRatio: 1,
        screenWidth: 1,
        screenHeight: 1,
        rotationAngle: 0,
        scale: 1,
        imgRealWidth: 0,
        imgRealHeight: 0,
        destWidth: 0,
        destHeight: 0,
        canvas: null,
        ctx: null,
        image: null,
        realImageUrl: '',
        rotateRatio: 1,
        rotateScale: 1,
        manualRotateAngle: 0,
        MallName: '',
        notSuportTicketNum: 0,
        shopReceiptImgUrl: '',
        touchstartY: 0,
        scrollType: 1,
        showGuideBtn: false,
        isOpenAutoPoint: false,
        batchNo: '',
        serialNo: 0,
      }
    },
    mounted() {
      clearInterval(timer)
      clearTimeout(outTimer)
      const { pixelRatio, screenWidth, screenHeight } = uni.getSystemInfoSync()
      this.setData({ pixelRatio, screenWidth, screenHeight })
      this.getMallRule()
    },
    methods: {
      setData(obj) {
        Object.assign(this.$data, obj)
      },
      closeHalfScreen() {
        this.setData({ showHalf: false })
        this.resetHandle()
      },
      showNoAct() {
        this.setData({ hasNoAct: true })
        setTimeout(() => {
          this.setData({ hasNoAct: false })
        }, 2000)
      },
      openOcr(res1) {
        const self = this
        if (self.halfscreen && !self.showHalf) {
          self.setData({ showHalf: true })
          return
        }
        self.setData({ pageStatus: 1 })
        if(res1) {
          self.handleCameraData(res1)
        }else {
          this.$common.chooseImage({
            count: 1,
            sizeType: ['original'],
            sourceType: ['camera'],
            success: (res) => {
              self.handleCameraData(res)
            },
            fail(res) {
              self.setData({
                batchNo: '',
              })
              self.resetHandle()
            },
          })
        }
      },
      handleCameraData(res1) {
        const self = this
        if(res1) {
          self.setData({ pageStatus: 1 })
          self.setData({
            previewImage: res1.tempFilePaths[0],
            showUploadBtn: true,
          })
          uni.getImageInfo({
            src: res1.tempFilePaths[0],
            success: async (res) => {
              let scaleImgWidth = res.width
              let scaleImgHeight = res.height
              self.setData({
                rotateRatio: scaleImgWidth / scaleImgHeight,
                canvasWidth: scaleImgWidth,
                canvasHeight: scaleImgHeight,
                pageStatus: 2,
              })
              self.handleUploadStatus(0)
              await self.handlebase64(res1, scaleImgWidth, scaleImgHeight)
              self.uploadImage()
            },
          })
        }else {
          self.setData({
            batchNo: '',
          })
          self.resetHandle()
        }
      },
      handlebase64(res1, width, height) {
        const self = this
        let path = null
        // #ifdef H5
        path = res1.tempFiles[0]
        // #endif
        // #ifdef MP-ALIPAY
        path = res1.tempFilePaths[0]
        // #endif
        return new Promise((resolve, reject) => {
          // #ifdef H5
          self.$common.imgFilePathToBase64({
            canvasId: 'canvasId',
            path,
            width: self.canvasWidth,
            height: self.canvasHeight,
            success: (res) => {
              self.setData({
                realImageUrl: res
              })
              resolve()
            },
            errorCallback: (res) => {
              // console.log(res)
            }
          })
          // #endif
          // #ifdef MP-ALIPAY
          my.compressImage({
            apFilePaths: res1.apFilePaths,
            compressLevel: 1,
            success (data) {
              let fs = my.getFileSystemManager();
              const base64 = 'data:image/jpg;base64,' + fs.readFileSync(data.apFilePaths[0], 'base64').data
              self.setData({
                realImageUrl: base64
              })
              resolve()
            },
            fail (err) {
              console.log (err);
            },
          })
          // #endif
        })
      },
      resetHandle() {
        if (this.pageStatus === 2) {
          // 上传中点击取消操作
          this.setData({ hasUploading: true })
        }
        this.setData({
          pageStatus: 0,
          previewImage: '',
          tempFiles: null,
          imageFullpath: '',
          identifyStatus: 0,
          identifyData: null,
          cantSubmitHuman: false,
          hasUnidentify: false,
          showUploadBtn: false,
          submitStatus: 0,
          rejectMsg: '',
          errStatusStr: '',
          identifyErrorStatus: 0,
          shopsIndex: 0,
          shopErrForm: {
            shopId: false,
            consumptionTime: false,
            amount: false,
          },
          isSelectShopErr: false,
          showGuideNum: 0,
          uploadStatus: 0,
          rotateStyle: 0,
          infos: null,
          rotationAngle: 0,
          scale: 1,
          imgRealWidth: 0,
          imgRealHeight: 0,
          destWidth: 0,
          destHeight: 0,
          canvas: null,
          ctx: null,
          image: null,
          realImageUrl: '',
          rotateRatio: 1,
          rotateScale: 1,
          manualRotateAngle: 0,
          shopReceiptImgUrl: '',
          showGuideBtn: false,
          isOpenAutoPoint: false,
        })
      },
      reOpenCamera() {
        this.resetHandle()
        this.openOcr()
      },
      handleIdentfy() {
        this.identify()
      },
      handleCancle() {
        this.resetHandle()
        this.clearUploadStatus()
      },
      handlerotate(e) {
        const { t } = e.currentTarget.dataset
        const r = this.rotateStyle
        const rotateStyle = t == 1 ? r - 90 : r + 90
        const rotationAngle = Math.abs((rotateStyle + 360) % 360)
        const rotateRatio = this.rotateRatio
        const m = t == 1 ? this.manualRotateAngle - 90 : this.manualRotateAngle + 90
        const manualRotateAngle = t == 1 ? 360+m%360 : m%360
        this.setData({
          rotateStyle,
          rotateScale: rotationAngle === 0 || rotationAngle === 180 ? 1 : rotateRatio,
          manualRotateAngle,
        })
      },
      handleWaitUpImage() {
        const self = this
        let t = null
        return new Promise((resolve, reject) => {
          t = setInterval(() => {
            if (self.showUploadBtn) {
              resolve(true)
              clearInterval(t)
            }
          }, 100)
        })
      },
      canvasCreateImage(canvas, path) {
        return new Promise((resolve, reject) => {
          let image = canvas.createImage()
          image.src = path
          image.onload = () => {
            resolve(image)
          }
        })
      },
      getFileSize(path) {
        uni.getFileSystemManager().getFileInfo({
          filePath: path,
          success(res) {
            console.log('图片大小：' + res.size / 1024 / 1024)
          },
        })
      },
      handleUploadStatus(t) {
        const self = this
        let u = 0
        timer = setInterval(() => {
          let p = self.uploadStatus
          if (self.pageStatus === 3 && u === 0) {
            p = 80
            u = 1
          } else if (self.pageStatus === 4) {
            p = 100
            clearInterval(timer)
          } else {
            if (p === 0) {
              p = Math.floor(Math.random() * (50 - 30)) + 30
            } else if (p >= 30 && p < 50) {
              p += Math.floor(Math.random() * 10)
            } else if (p >= 50 && p < 60) {
              p += Math.floor(Math.random() * 5)
            } else if (p >= 60 && p < 70) {
              p += Math.floor(Math.random() * 2)
            } else if (p >= 70 && p < 80) {
              p += Math.floor(Math.random())
            } else if (p >= 80 && p < 90) {
              p += Math.floor(Math.random() * 10)
            } else if (p >= 90 && p < 95) {
              p += Math.floor(Math.random() * 2)
            } else if (p >= 95 && p < 100) {
              p += Math.floor(Math.random())
            }
          }
          self.setData({ uploadStatus: p })
        }, 600)
      },
      clearUploadStatus() {
        clearInterval(timer)
        this.setData({ uploadStatus: 0 })
      },
      async uploadImage() {
        const self = this
        this.setData({
          hasUploading: false,
        })
        const path = this.realImageUrl
        if (!path) return
        const fileName = `ocr_image_${Date.now()}.jpg`
        self.$common.uploadBase64(fileName, 'sp_photobonus', path, {
          successCallback: function (res) {
            if (self.hasUploading) return
            if (res && res.fullPath) {
              const fullPath = res.fullPath.split('/sp_photobonus/')[0] + '/origin/sp_photobonus/' + res.fullPath.split('/sp_photobonus/')[1]
              self.modelCheck(res.fullPath)
              self.setData({
                imageFullpath: res.fullPath,
                hasUploading: false,
              })
              // #ifdef H5
              self.setData({
                previewImage: fullPath
              })
              // #endif
              uni.getImageInfo({
                src: fullPath,
                success: async (res1) => {
                  let scaleImgWidth = res1.width
                  let scaleImgHeight = res1.height
                  self.setData({
                    rotateRatio: scaleImgWidth / scaleImgHeight,
                  })
                },
              })
            } else {
              self.$common.showToast('图片上传失败请重试')
              self.setData({
                pageStatus: 1,
                hasUploading: false,
              })
              self.clearUploadStatus()
            }
          },
          errorCallback: function (res) {
            self.$common.showToast('图片上传失败请重试')
            self.setData({
              pageStatus: 1,
              hasUploading: false,
            })
            self.clearUploadStatus()
          },
          authType: 1,
        })
      },
      async modelCheck(path) {
        const self = this
        const res = await self.$axios({
          url: 'api/photobonus/Ticket/getPhotoRotateAngle',
          data: {
            mallId: self.$store.getters.mid,
            receiptImgUrl: path,
          },
        })
        if (res?.m === 1 && res?.d?.data) {
          const rotationAngle = res.d.data.rotationAngle
          const rotationWithExif = res.d.data.rotationWithExif
          if (rotationWithExif !== 0) {
            const rotateStyle = 360 - rotationWithExif
            const rotation = (rotateStyle + 360) % 360
            const rotateRatio = self.rotateRatio
            self.setData({
              rotateStyle,
              rotationAngle: rotationAngle,
              rotateScale: rotation === 0 || rotation === 180 ? 1 : rotateRatio,
              pageStatus: 1.1,
            })
          } else {
            self.identify()
          }
        } else {
          self.$common.showToast('票据识别失败请重试')
          self.setData({
            pageStatus: 1,
          })
          self.clearUploadStatus()
        }
      },
      async identify() {
        const self = this
        this.setData({
          pageStatus: 3,
          serialNo: self.serialNo + 1
        })
        const res = await self.$axios({
          url: 'api/photobonus/Ticket/Recognize',
          data: {
            mallId: self.$store.getters.mid,
            receiptImgUrl: self.imageFullpath,
            rotateAngle: self.rotationAngle,
            manualRotateAngle: self.manualRotateAngle,
            batchNo: self.batchNo,
            serialNo: self.serialNo,
          },
        })
        if (res) {
          self.setData({
            pageStatus: 4,
          })
          self.handleIdentifyData(res.d)
          if (res?.d?.data?.orderNo) {
            self.getRecognizeResult(res.d.data.orderNo)
          }
          self.setData({
            batchNo: res?.d?.data?.batchNo || ''
          })
        } else {
          self.$common.showToast('票据识别失败请重试')
          self.setData({
            pageStatus: 1,
          })
          self.clearUploadStatus()
        }
      },
      checkChance() {
        this.setData({ hasNoChance: true })
        setTimeout(() => {
          this.setData({ hasNoChance: false })
        }, 2000)
      },
      async getRecognizeResult(orderNo) {
        const self = this
        const res = await self.$axios({
          url: 'api/photobonus/Ticket/getRecognizeResult',
          data: {
            mallId: self.$store.getters.mid,
            orderNo,
          },
        })
        let shopReceiptImgUrl = ''
        if (res?.d?.data?.length) {
          const { shopInfo } = res.d.data[0]
          if (shopInfo?.length) {
            shopReceiptImgUrl = shopInfo[0].shopReceiptImgUrl
          }
        }
        self.setData({
          shopReceiptImgUrl,
        })
      },
      handleIdentifyData(res) {
        // BIZ_SHOP_IDENTIFY_FAILED(3000, "商户识别失败，可重拍"),
        // BIZ_MallBELONG_ERROR(3001, "票据非本商场票据，可重拍"),
        // BIZ_BILL_TYPE_ERROR(3002, "票据类型异常，可重拍"),
        // BIZ_BILL_TRUTH_ERROR(3003, "票据真伪异常，可重拍"),
        // BIZ_IDENTIFY_ERROR(3004, "识别异常，可重拍"),
        // BIZ_SHOPCONFIG_NULL(3101, "商户配置不存在"),
        // BIZ_RECEIPT_IMG_CONVERT_ERROR(3102, "小票图片转换异常"),
        // BIZ_MALL_CONFIG_NULL(3101, "商场配置不存在"),
        // BIZ_AIFORM_NULL(4001, "查询不到AI识别单"),
        // BIZ_AI_IDENTIFY_SETTLEMENT_NULL(4002, "AI识别额度锁定异常"),
        let { data, bizCode } = res
        let errStatusStr = '识别失败'
        if (bizCode === 4003) {
          this.resetHandle()
          this.checkChance()
          return
        }
        switch (bizCode) {
          case 3000:
            errStatusStr = '商户识别失败'
            break
          case 3002:
            errStatusStr = '不支持的小票类型'
            break
          case 3003:
            errStatusStr = '疑似异常票据'
            break
          case 3001:
            errStatusStr = '非本商场票据'
            break
          case 2999:
            errStatusStr = '商户不支持拍照积分'
            break
          case 3004:
            errStatusStr = '识别异常'
            break
          case 3101:
            errStatusStr = '商户/商场配置不存在'
            break
          case 3102:
            errStatusStr = '图片转换异常'
            break
          case 4001:
            errStatusStr = '查询不到AI识别单'
            break
          case 4002:
            errStatusStr = 'AI识别额度锁定异常'
            break
          case 1008:
            errStatusStr = '票据日期识别异常'
            break
          case 1013:
            errStatusStr = '票据金额识别异常'
            break
          case 1021:
            errStatusStr = '票据日期金额识别异常'
            break
          default:
            break
        }
        this.setData({
          identifyStatus: bizCode,
          errStatusStr,
        })
        if (bizCode === 1) {
          if (data.shopList?.length) {
            data.shopList.forEach((f) => {
              if (f.shopLogo) {
                f.shopLogo = this.$common.formatImgUrl(f.shopLogo, 80, 80, 3, 100, '_row')
              } else {
                f.shopLogo = '/@sources_i1/sp_mall/77ncx673-e2ff-4e6b-8876-62e2eb4bf935_80x80_3_0_100.png'
              }
            })
            data.allShopList = data.shopList
            data.shopList = data.shopList.filter((f) => f.openAIIdentify)
          }
          if (data.consumptionTime) {
            data.displayConsumptionTime = this.$common.dateFormat(data.consumptionTime, 'yyyy/MM/dd HH:mm')
          }
          this.setData({
            identifyData: data,
          })
        } else {
          this.setData({
            identifyData: data,
          })
        }
        if (data?.mallTicket === false) {
          this.setData({
            identifyStatus: 3001,
            errStatusStr: '非本商场票据',
          })
          bizCode = 3001
        }
        if (data?.pointsTicket === false && bizCode === 1) {
          this.setData({
            identifyStatus: 4004,
            errStatusStr: '此商户不支持拍照积分',
          })
          bizCode = 4004
        }
        if (bizCode === 3001) {
          const notMallTicketNum = this.notMallTicketNum + 1
          this.setData({
            notMallTicketNum,
          })
        } else {
          this.setData({
            notMallTicketNum: 0,
          })
        }
        if (bizCode === 1008 || bizCode === 1013 || bizCode === 1021) {
          const hasUnidentify = !data.shopList?.length || data.amount === '' || data.amount === null || data.consumptionTime === '' || data.consumptionTime === null
          const unidentifyNum = hasUnidentify ? this.unidentifyNum + 1 : this.unidentifyNum
          this.setData({
            hasUnidentify,
            unidentifyNum,
          })
        }
        //排除不会进入人工审核的状态
        const cantSubmitHuman = [3000, 3002, 3003, 4004, 2999].includes(bizCode)
        this.setData({
          cantSubmitHuman,
        })
        if (cantSubmitHuman) {
          const notSuportTicketNum = this.notSuportTicketNum + 1
          this.setData({
            notSuportTicketNum,
          })
        } else {
          this.setData({
            notSuportTicketNum: 0,
          })
        }
        if (bizCode === 2999 || bizCode === 4004) {
          this.getAutoPoints()
        }
        this.clearUploadStatus()
      },
      async getAutoPoints() {
        // #ifdef H5
        return
        // #endif
        const self = this
        const allShopList = this.identifyData.allShopList
        let shopId = ''
        if (allShopList?.length) {
          shopId = allShopList[0].shopId
        }
        if (!shopId) return
        const res = await self.$axios({
          url: 'api/photobonus/Ticket/CheckOpenAutoBonusPoint',
          data: {
            mallId: self.$store.getters.mid,
            platformType: 1,
            shopId,
          },
        })
        if (res?.d?.data?.status) {
          self.setData({ isOpenAutoPoint: res.d.data.status === 1 })
        }
      },
      async goPointList() {
        const res = await this.$axios({
          url: 'api/user/Alipay/GetAlipayMallID',
          data: {
            MallID: this.$store.getters.mid,
          },
        })
        if (res.m === 1) {
          const AlipayMallId = res.d.AlipayMallID
          my.navigateToMiniProgram({
            appId: '2021002120625430',
            path: 'pages/index/index',
            extraData: {
              mallId: AlipayMallId,
            },
          })
        }else {
          this.$common.showToast(res.e)
        }
      },
      async handleSubmit() {
        const self = this
        //#ifdef MP-WEIXIN
        await this.requestSubscribeMessageByMsgkey(501)
        //#endif
        if (self.halfscreen) {
          this.setData({
            pageStatus: 7,
          })
        } else {
          this.setData({
            pageStatus: 5,
          })
          uni.showLoading({
            title: '',
            mask: true,
          })
        }
        const { amount, consumptionTime, orderNo, shopList } = this.identifyData
        const postData = {
          amount,
          consumptionTime,
          orderNo,
          ticketImageUrl: this.imageFullpath,
          shopID: shopList[this.shopsIndex].shopId,
          mallId: self.$store.getters.mid,
        }
        const res = await self.$axios({
          url: 'api/photobonus/Ticket/Submit',
          data: postData,
        })
        uni.hideLoading()
        self.setData({ knowReopenNum: 0, notMallTicketNum: 0, unidentifyNum: 0, notSuportTicketNum: 0, batchNo: '', serialNo: 0 })
        if (res?.d?.data) {
          if (res.d.data.manualIdentify) {
            uni.hideLoading()
            self.setData({
              pageStatus: 6,
              submitStatus: 1,
              rejectMsg: res.d.data.failureReason || '',
            })
          } else {
            if (self.halfscreen) {
              self.handleBonus()
            } else {
              self.$common.goRoutePage({ url: `v/user/selfintegralok/index?pagetype=ocr&orderNo=${orderNo}`, routeType: 'replace' })
            }
          }
        } else {
          self.setData({
            pageStatus: 6,
            submitStatus: res.d?.bizCode || 0,
            rejectMsg: res.d?.msg || '',
          })
        }
      },

      async handleBonus() {
        const self = this
        uni.showLoading({
          title: '',
          mask: true,
        })
        const res = await self.$axios({
          url: 'api/photobonus/Ticket/ReviewSuccess',
          data: {
            mallId: self.$store.getters.mid,
            orderNo: self.identifyData.orderNo,
          },
        })
        uni.hideLoading()
        if (res?.d?.data) {
          const infos = res.d.data
          if (infos.consumptionTime) {
            infos.displayConsumptionTime = this.$common.dateFormat(infos.consumptionTime, 'yyyy/MM/dd HH:mm')
          }
          self.setData({ infos, pageStatus: 8 })
        } else {
          self.$common.showToast(res.d.msg)
        }
      },
      seeRecordDetail() {
        const self = this
        self.$common.goRoutePage({ url: 'v/user/applyrecorddetals/index?orderNo=' + self.identifyData.orderNo + '&ocr=1', routeType: 'replace' })
      },
      seeRecord() {
        const self = this
        self.$common.goRoutePage({ url: 'v/user/applyrecord/index?ocr=1', routeType: 'replace' })
      },
      reStart() {
        this.setData({
          batchNo: '',
          serialNo: 0
        })
        this.resetHandle()
        this.openOcr()
      },
      backcancel() {
        if (this.identifyErrorStatus === 1 && this.knowReopenNum === 1) {
          this.setData({
            identifyErrorStatus: 0,
          })
          return
        }
        this.setData({
          unidentifyNum: 0,
          notSuportTicketNum: 0,
          knowReopenNum: 0,
          notMallTicketNum: 0,
          batchNo: '',
          serialNo: 0
        })
        this.resetHandle()
      },
      goGuide() {
        const self = this
        const url = 'v/user/selfintegralguide/index?ocr=1'
        self.$common.goRoutePage({ url })
      },
      handleIdentifyError() {
        if (this.knowReopenNum >= 2) {
          this.setData({
            knowReopenNum: this.knowReopenNum + 1,
            identifyErrorStatus: 1,
          })
          return
        }
        if (this.knowReopenNum >= 1) {
          this.setData({
            identifyErrorStatus: 1,
          })
          return
        }
        this.openGuide()
      },
      openGuide() {
        this.setData({
          showGuideNum: 1,
        })
        this.handleSetbtnTime()
      },
      openGuide3() {
        this.setData({
          showGuideNum: 3,
        })
        this.handleSetbtnTime()
      },
      handleSetbtnTime() {
        clearTimeout(outTimer)
        outTimer = setTimeout(() => {
          this.setData({ showGuideBtn: true })
        }, 2000)
      },
      openGuide4() {
        this.setData({
          showGuideNum: 4,
        })
      },
      closeGuide() {
        this.setData({
          showGuideNum: 2,
          showGuideBtn: false,
        })
      },
      knowReopen() {
        const knowReopenNum = this.knowReopenNum + 1
        this.setData({
          showGuideNum: 2,
          knowReopenNum,
          showGuideBtn: false,
        })
        this.reOpenCamera()
      },
      selectShop(e) {
        const { index } = e.currentTarget.dataset
        this.setData({
          shopsIndex: index,
        })
      },
      chooseShopProp(e) {
        if (this.identifyErrorStatus !== 1) return
        const { propname } = e.currentTarget.dataset
        const shopErrForm = this.shopErrForm
        shopErrForm[propname] = !this.shopErrForm[propname]
        const isSelectShopErr = Object.keys(shopErrForm).some((s) => shopErrForm[s])
        this.setData({
          shopErrForm,
          isSelectShopErr,
        })
      },
      async handleHumanSubmit() {
        const self = this
        //#ifdef MP-WEIXIN
        await this.requestSubscribeMessageByMsgkey(502)
        //#endif
        if (this.identifyErrorStatus === 1 && !this.isSelectShopErr) return
        uni.showLoading({
          title: '',
          mask: true,
        })
        const postData = {
          amountMark: this.shopErrForm.amount,
          consumptionTimeMark: this.shopErrForm.consumptionTime,
          merchantMark: this.shopErrForm.shopId,
          mallId: this.$store.getters.mid,
        }
        if (self.identifyData) {
          postData.mallTicket = self.identifyData.mallTicket
          postData.orderNo = self.identifyData.orderNo
        }
        const res = await self.$axios({
          url: 'api/photobonus/Ticket/SubmitReview',
          data: postData,
        })
        uni.hideLoading()
        if (res) {
          self.setData({
            pageStatus: 6,
            submitStatus: res.d?.bizCode || 0,
            rejectMsg: res.d?.msg || '',
            knowReopenNum: 0,
            notMallTicketNum: 0,
            unidentifyNum: 0,
            batchNo: '',
            serialNo: 0
          })
        } else {
          self.$common.showToast('提交人工审核失败请重试')
          self.setData({
            pageStatus: 4,
          })
        }
      },
      async getMallRule() {
        let self = this
        const res = await self.$axios({
          url: 'api/home/Mall/Get',
          data: {
            ID: this.$store.getters.mid,
          },
        })
        if (res.m == 1 && res.d) {
          self.setData({
            MallName: res.d.Name,
            businesscircleurl: this.$store.getters.domain + 'a/home/' + this.$store.getters.mid + '/general/wxBusinessCircle',
          })
        }
      },
      handleTouchstart(e) {
        if (e.changedTouches?.length) {
          this.setData({
            touchstartY: e.changedTouches[0].pageY,
          })
        }
      },
      handleTouchend(e) {
        // console.log('end', e)
      },
      handleTouchmove(e) {
        setTimeout(() => {
          if (e.changedTouches?.length) {
            const touchstartY = this.touchstartY
            if (e.changedTouches[0].pageY >= touchstartY) {
              this.setData({ scrollType: 2 })
            } else {
              this.setData({ scrollType: 1 })
            }
          }
        }, 300)
      },
      openMoblie() {
        const self = this
        uni.makePhoneCall({
          phoneNumber: self.identifyData.customerServicePhone,
        })
      },
    },
  }
</script>

<style lang="scss">
  @import './index.scss';
</style>
