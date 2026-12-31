<template>
  <view>
    <view class="ocr-main" :class="{ hide_bg: halfscreen && pageStatus > 3, none_bg: pageStatus === 0.1 }" v-if="pageStatus > 0">
      <block v-if="halfscreen">
        <view
          class="ocr-img"
          :style="{ transform: 'translateY' + scrollType === 1 ? rotateDistance : 0 + 'px)' }"
          v-if="(previewImage && pageStatus >= 2) || needRotate"
          @touchstart="handleTouchstart"
          @touchend="handleTouchend"
          @touchmove="handleTouchmove"
          @tap="handleTouchtap"
        >
          <image class="_image" :style="{ transform: 'rotate(' + rotateStyle + 'deg) scale(' + rotateScale + ')' }" mode="aspectFit" :src="previewImage" />
        </view>
      </block>
      <block v-else>
        <view
          class="ocr-img"
          :style="{ transform: 'translateY' + scrollType === 1 ? rotateDistance : 0 + 'px)' }"
          v-if="(previewImage && pageStatus >= 2) || needRotate"
          @touchstart="handleTouchstart"
          @touchend="handleTouchend"
          @touchmove="handleTouchmove"
          @tap="handleTouchtap"
        >
          <image class="_image" :style="{ transform: 'rotate(' + rotateStyle + 'deg) scale(' + rotateScale + ')' }" mode="aspectFit" :src="previewImage" />
        </view>
      </block>
      <!-- 上传动画 -->
      <view class="discern" v-if="pageStatus >= 2 && pageStatus <= 3">
        <view class="loading" v-if="ericconfig.enableElectronicBillIntercept && isEric">
          <view class="img">
            <view class="yuan" style="animation-delay: 0s"></view>
            <view class="yuan" style="animation-delay: 0.8s"></view>
          </view>
          <view class="d-f1" v-if="pageStatus === 2 || pageStatus === 2.1">上传中...</view>
          <view class="load_proc">
            <view class="pl_t">
              <view class="pl_tm" :style="{ width: uploadStatus + '%' }"></view>
            </view>
            <view class="pl_b">
              <view class="pl_m1">上传</view>
            </view>
          </view>
        </view>
        <view class="loading" v-else>
          <view class="img">
            <view class="yuan" style="animation-delay: 0s"></view>
            <view class="yuan" style="animation-delay: 0.8s"></view>
          </view>
          <view class="d-f1" v-if="pageStatus === 2 || pageStatus === 2.1">上传中...</view>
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
      <!-- 旋转 -->
      <view class="ocr-bottom bot_ro" v-if="needRotate && pageStatus <= 3">
        <view class="bot_ro_mask" v-if="pageStatus === 3"></view>
        <view class="ocr-bb-tip">
          请确保照片是摆正拍摄
          <image src="https://i1.mallcoo.cn/sp_mall/7au6q2fe-daf5-406b-804c-4c0ec14d2c47.png" mode="widthFix" style="width: 32rpx" />
        </view>
        <view class="ocr-botbtns">
          <view class="ocr-bb-l">
            <view class="ocr-bb-link l_s" @tap="reShowCamera">重拍</view>
          </view>
          <view class="ocr-bb-l">
            <view class="ocr-bb-litem ocr-bb_round" @tap="handlerotate" :data-t="1">
              <image src="https://i1.mallcoo.cn/sp_mall/75ueqe21-d2a5-464f-83b3-d0c484f70f44.png" mode="widthFix" style="width: 60rpx" />
              <view class="_txt">左旋转</view>
            </view>
            <view class="ocr-bb-litem ocr-bb_round" @tap="handlerotate" :data-t="2">
              <image src="https://i1.mallcoo.cn/sp_mall/73u8qe86-e58c-4699-9e80-c7d2b1227f95.png" mode="widthFix" style="width: 60rpx" />
              <view class="_txt">右旋转</view>
            </view>
          </view>
          <view class="ocr-bb-l">
            <view class="ocr-bb_btn l_s" @tap="handleIdentfy">确定</view>
          </view>
        </view>
      </view>
      <!-- 上传识别接口完成 -->
      <view class="ocr-botbox" :class="{ trans_bottom: scrollType === 2, sub_status: submitloading }" v-if="pageStatus > 3 && pageStatus < 6">
        <view class="ocr_scroll_icon" v-if="!halfscreen">
          <view class="uiconfont uicon-jiantou-copy-copy"></view>
          {{ scrollType === 2 ? '点击返回结果' : '点击查看完整票据' }}
        </view>
        <view class="ocr-bb-t">
          <view class="left-img">
            <view class="arrow_main" @tap.stop="backcancel"><view class="arrow-l-back"></view></view>
          </view>
          <view class="center" v-if="canSelectShop && identifyErrorStatus === 0">请选择交易商户</view>
          <view class="center" v-else-if="hasHumanbtn === 1">识别结果有误</view>
          <view class="center" v-else>
            <view class="mall-msg">
              <image class="_img" :src="MallPhoto" style="width: 40rpx; height: 40rpx" />
              <text class="mall-name">{{ MallName }}</text>
            </view>
          </view>
          <view class="left-img" v-if="identifyStatus < 8000">
            <view class="exp" @tap="openGuide4" v-if="identifyStatus === 3002 && shopReceiptImgUrl"> 票据示例 </view>
            <view class="exp" @tap="openGuide3" v-else>拍摄示例</view>
          </view>
          <view class="left-img" v-else></view>
        </view>
        <!-- 点击识别结果有误 -->
        <view v-if="identifyErrorStatus === 1">
          <view class="ocr-bb-inner">
            <view class="p_tip_center">
              <view class="p_tip_left">
                <view class="p_tip_li">请保持票面平整，并确保无遮挡、阴影或涂改</view>
                <view class="p_tip_li">如票据过长，可折叠商品明细部分重新拍摄</view>
                <view class="p_tip_li">
                  照片需清晰完整拍摄出
                  <text class="_bold">商场名、商户名、消费金额、消费时间</text>
                </view>
              </view>
              <view class="p_tip_link" v-if="customerservice.customerServicePhoneCheck">
                如有疑问，可截图后点击联系
                <view class="_link" @tap="openMoblie">
                  <image class="icon_phone" mode="aspectFit" src="https://i1.mallcoo.cn/sp_mall/72s379e0-d910-4689-a909-49c76b67cc15.png" />
                  商场工作人员
                </view>
              </view>
            </view>
          </view>
          <view class="ocr-bb_btns">
            <view class="ocr-bb_btn2 b_s3" @tap="openGuide" v-if="canRetake">重拍一次</view>
            <view class="ocr-bb_btn1 b_s3" :class="{ btn_loading: submitloading }" @tap="handleHumanSubmit" v-if="canReviewSubmit">
              {{ submitloading ? '提交中' : '提交人工审核' }}
            </view>
            <view class="ocr-bb_btn b_s3" @tap="backcancel" v-else>返回</view>
          </view>
        </view>
        <!-- 选择商户 -->
        <view v-else-if="canSelectShop && identifyData.shopList && identifyData.shopList.length">
          <view class="ocr-bb-inner">
            <view class="res_list">
              <view class="res_item res_item_mul" :class="{ active: shopsIndex === index }" v-for="(item, index) in identifyData.shopList" @tap="selectShop" :data-index="index" :key="index">
                <view class="res_item_l">
                  <image class="_image" mode="aspectFit" :src="item.shopLogo" />
                </view>
                <view class="res_item_r">{{ item.shopName }}</view>
                <view class="res_item_b" v-if="identifyData.shopList.length > 1">
                  <view class="uiconfont uicon-solidcheck res_s"></view>
                </view>
              </view>
            </view>
            <view class="res_list_b_tip">若重拍后仍识别有误，可选择提交人工审核</view>
            <view class="p_tip_center">
              <view class="p_tip_link" v-if="customerservice.customerServicePhoneCheck">
                如有疑问，可截图后点击联系
                <view class="_link" @tap="openMoblie">
                  <image class="icon_phone" mode="aspectFit" src="https://i1.mallcoo.cn/sp_mall/72s379e0-d910-4689-a909-49c76b67cc15.png" />
                  商场工作人员
                </view>
              </view>
            </view>
          </view>
          <view class="ocr-bb_btns">
            <!-- 左边按钮 -->
            <view class="ocr-bb_btn b_s" @tap="handleIdentifyError" v-if="hasErrorInfo">以上都不对</view>
            <view class="ocr-bb_btn b_s" @tap="backcancel" v-else>返回</view>
            <!-- 右边按钮 -->
            <view class="ocr-bb_btn1 b_s" :class="{ btn_loading: submitloading, canttap: shopsIndex > -1 }" @tap="handleSubmitShop">
              {{ submitloading ? '提交中' : '确定' }}
            </view>
          </view>
        </view>
        <!-- 识别后规则触发(高优先级) -->
        <view v-else-if="customRule">
          <view class="ocr-bb-inner">
            <view class="warn_head" v-if="customReject">
              <view class="uiconfont uicon-tips _err"></view>
              票据不可提交
            </view>
            <view class="warn_head" v-else-if="ruleClientPassType === 2">
              <image class="wh_i" mode="widthFix" src="https://i1.mallcoo.cn/sp_mall/72sc774a-6a8a-40f3-b520-8b973a5dc0c8.png" />
              请确认
            </view>
            <view class="res_list" v-else-if="ruleClientPassType === 1">
              <block v-if="identifyData.shopList && identifyData.shopList.length">
                <view class="res_item" v-for="(item, index) in identifyData.shopList" :data-index="index" :key="index">
                  <view class="res_item_l">
                    <image class="_image" mode="aspectFit" :src="item.shopLogo" />
                  </view>
                  <view class="res_item_r">{{ item.shopName }}</view>
                </view>
              </block>
              <view class="res_item" v-else>
                <view class="res_item_r _err">商户：未能识别</view>
              </view>
              <view class="res_item" :class="{ selected: shopErrForm.consumptionTime }" v-if="identifyData.consumptionTime" @tap="chooseShopProp" data-propname="consumptionTime">
                <view class="res_item_r">{{ identifyData.displayConsumptionTime }}</view>
              </view>
              <view class="res_item" v-else>
                <view class="res_item_r _err">消费时间：未能识别</view>
              </view>
              <view class="res_item" :class="{ selected: shopErrForm.amount }" v-if="identifyData.amount !== null && identifyData.amount >= 0" @tap="chooseShopProp" data-propname="amount">
                <view class="res_item_r">¥{{ identifyData.amount }}</view>
              </view>
              <view class="res_item" v-else>
                <view class="res_item_r _err">消费金额：未能识别</view>
              </view>
            </view>
            <view class="res_list" v-if="ruleClientShowDesc && (customReject || ruleClientPassType === 2)">
              <view class="res_item">
                <view class="res_item_r">{{ ruleClientShowDesc }}</view>
              </view>
            </view>
            <view class="p_tip_center">
              <view class="p_tip_link" v-if="customerservice.customerServicePhoneCheck">
                如有疑问，可截图后点击联系
                <view class="_link" @tap="openMoblie">
                  <image class="icon_phone" mode="aspectFit" src="https://i1.mallcoo.cn/sp_mall/72s379e0-d910-4689-a909-49c76b67cc15.png" />
                  商场工作人员
                </view>
              </view>
            </view>
          </view>
          <view class="ocr-bb_btns" style="margin-top: 64rpx" v-if="customReject">
            <view class="ocr-bb_btn b_s" @tap="openGuide" v-if="canRetake">重拍</view>
            <view class="ocr-bb_btn b_s" @tap="backcancel" v-else>返回</view>
            <view class="ocr-bb_btn1 b_s" @tap="backcancel">知道了</view>
          </view>
          <view class="ocr-bb_btns" style="margin-top: 64rpx" v-else-if="ruleClientPassType === 1">
            <!-- 左边按钮 -->
            <view class="ocr-bb_btn b_s _err" @tap="handleIdentifyError" v-if="hasErrorInfo">识别结果有误</view>
            <view class="ocr-bb_btn b_s" @tap="backcancel" v-else>返回</view>
            <!-- 右边按钮 -->
            <view class="ocr-bb_btn1 b_s" :class="{ btn_loading: submitloading }" @tap="handleSubmit" v-if="canSubmit">
              {{ submitloading ? '提交中' : '确定' }}
            </view>
            <view class="ocr-bb_btn1 b_s" :class="{ btn_loading: submitloading }" @tap="handleHumanSubmit" v-else-if="canReviewSubmit">
              {{ submitloading ? '提交中' : '提交人工审核' }}
            </view>
            <view class="ocr-bb_btn1 b_s" @tap="openGuide" v-else-if="canRetake">重拍一次</view>
          </view>
          <view class="ocr-bb_btns" style="margin-top: 64rpx" v-else-if="ruleClientPassType === 2">
            <!-- 左边按钮 -->
            <view class="ocr-bb_btn b_s" @tap="openGuide" v-if="canRetake">重拍一次</view>
            <view class="ocr-bb_btn b_s" @tap="backcancel" v-else>返回</view>
            <!-- 右边按钮 -->
            <view class="ocr-bb_btn1 b_s" :class="{ btn_loading: submitloading }" @tap="handleSubmit" v-if="canSubmit">
              {{ submitloading ? '提交中' : '确定' }}
            </view>
            <view class="ocr-bb_btn1 b_s" :class="{ btn_loading: submitloading }" @tap="handleHumanSubmit" v-else-if="canReviewSubmit">
              {{ submitloading ? '提交中' : '提交人工审核' }}
            </view>
          </view>
        </view>
        <!-- 识别结果正常 -->
        <view v-else-if="identifyStatus === 1 && identifyData">
          <view class="ocr-bb-inner">
            <view class="res_list">
              <block v-if="identifyData.shopList && identifyData.shopList.length">
                <view class="res_item" v-for="(item, index) in identifyData.shopList" :data-index="index" :key="index">
                  <view class="res_item_l">
                    <image class="_image" mode="aspectFit" :src="item.shopLogo" />
                  </view>
                  <view class="res_item_r">{{ item.shopName }}</view>
                </view>
              </block>
              <view class="res_item" v-else>
                <view class="res_item_r _err">商户：未能识别</view>
              </view>
              <view class="res_item" :class="{ selected: shopErrForm.consumptionTime, res_item_tips: identifyData.tradeTimeTips }" v-if="identifyData.consumptionTime" @tap="chooseShopProp" data-propname="consumptionTime">
                <view class="res_item_r">{{ identifyData.displayConsumptionTime }}</view>
                <view class="res_item_tip">{{ identifyData.tradeTimeTips }}</view>
              </view>
              <view class="res_item" v-else>
                <view class="res_item_r _err">消费时间：未能识别</view>
              </view>
              <view class="res_item" :class="{ selected: shopErrForm.amount }" v-if="identifyData.amount !== null && identifyData.amount >= 0" @tap="chooseShopProp" data-propname="amount">
                <view class="res_item_r">¥{{ identifyData.amount }}</view>
              </view>
              <view class="res_item" v-else>
                <view class="res_item_r _err">消费金额：未能识别</view>
              </view>
            </view>
            <view class="p_tip_center">
              <view class="p_tip_link" v-if="customerservice.customerServicePhoneCheck">
                如有疑问，可截图后点击联系
                <view class="_link" @tap="openMoblie">
                  <image class="icon_phone" mode="aspectFit" src="https://i1.mallcoo.cn/sp_mall/72s379e0-d910-4689-a909-49c76b67cc15.png" />
                  商场工作人员
                </view>
              </view>
            </view>
          </view>

          <view class="ocr-bb_btns">
            <!-- 左边按钮 -->
            <view class="ocr-bb_btn b_s _err" @tap="handleIdentifyError" v-if="hasErrorInfo">识别结果有误</view>
            <!-- 右边按钮 -->
            <view class="ocr-bb_btn1" :class="{ btn_loading: submitloading, b_s: hasErrorInfo, b_s3: !hasErrorInfo }" @tap="handleSubmit" v-if="canSubmit">
              {{ submitloading ? '提交中' : '确定' }}
            </view>
            <view class="ocr-bb_btn1" :class="{ btn_loading: submitloading, b_s: hasErrorInfo, b_s3: !hasErrorInfo }" @tap="handleHumanSubmit" v-else-if="canReviewSubmit">
              {{ submitloading ? '提交中' : '提交人工审核' }}
            </view>
            <view class="ocr-bb_btn1" :class="{ b_s: hasErrorInfo, b_s3: !hasErrorInfo }" @tap="openGuide" v-else-if="canRetake">重拍一次</view>
          </view>
        </view>
        <block v-else-if="identifyStatus !== 1">
          <view class="ocr-bb-inner _err_bb_inner">
            <view class="res_list new">
              <block v-if="identifyStatus === 3000">
                <view class="res_item flex_space_bet">
                  <view class="res_item_l">未识别到</view>
                  <view class="res_item_r theme">商户名</view>
                </view>
              </block>
              <block v-else-if="identifyStatus === 2999 || identifyStatus === 4004">
                <view class="res_item flex_space_bet">
                  <view class="res_item_r theme">此商户不支持拍照{{ jifen }}</view>
                </view>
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
              <block v-else-if="identifyStatus === 3001">
                <view class="res_item flex_space_bet">
                  <view class="res_item_l">未识别到</view>
                  <view class="res_item_r theme">商场信息</view>
                </view>
              </block>
              <block v-else-if="identifyStatus === 3003">
                <view class="res_item flex_space_bet _clo">
                  <view class="res_item_r theme">疑似异常票据</view>
                  <view class="res_item_l">请清晰拍摄完整纸质票据</view>
                </view>
              </block>
              <block v-else-if="identifyStatus === 3002">
                <view class="res_item flex_space_bet _clo">
                  <view class="res_item_r theme">不支持的票据类型</view>
                </view>
              </block>
              <block v-else-if="identifyStatus === 8002 || identifyStatus === 8003">
                <view class="res_item flex_space_bet _clo">
                  <view class="res_item_r theme">票据类型异常</view>
                </view>
              </block>
              <view class="res_item flex_space_bet" v-else>
                <view class="res_item_l">{{ errStatusStr }}</view>
                <view class="res_item_r">
                  <image class="err_icon_tip" mode="aspectFit" src="https://i1.mallcoo.cn/sp_mall/72sc774a-6a8a-40f3-b520-8b973a5dc0c8.png" />
                </view>
              </view>
            </view>
            <view class="p_tip_center">
              <view class="p_tip_left" v-if="identifyStatus === 3002">
                <view class="p_tip_l_t">本商场支持的票据类型如下</view>
                <view class="p_tip_ls">
                  <view class="p_tip_y_li" v-for="(item, index) in whiteBillTypeList" :key="index">
                    <view class="uiconfont uicon-zhichi"></view>
                    <view class="p_tip_y_t">{{ item }}</view>
                  </view>
                </view>
              </view>
              <view class="p_tip_left" v-if="identifyStatus === 2999 || identifyStatus === 4004">
                <view class="p_tip_shop" v-if="identifyData.allShopList && identifyData.allShopList.length">
                  <view class="p_tip_shop_t">商户</view>
                  <view class="p_tip_shop_li" v-for="(item, index) in identifyData.allShopList" :key="index">
                    <image class="_image" mode="aspectFit" :src="item.shopLogo" />
                    <view class="_name">{{ item.shopName }}</view>
                  </view>
                </view>
              </view>
              <view class="p_tip_y" v-if="identifyStatus === 3003">
                <view class="p_tip_y_t">异常票据示例</view>
                <view class="p_tip_ys">
                  <view class="p_tip_y_li">
                    <image class="_img" mode="heightFix" src="https://i1.mallcoo.cn/sp_mall/8f12c787-89cb-4788-910f-f66a6cf433b3.jpg" />
                    <view class="uiconfont uicon-buzhengque"></view>
                    <view class="p_tip_y_t">拍摄屏幕</view>
                  </view>
                  <view class="p_tip_y_li">
                    <image class="_img" mode="heightFix" src="https://i1.mallcoo.cn/sp_mall/8b16c4c6-1d0d-4905-9e70-fed17dd8ad3b.jpg" />
                    <view class="uiconfont uicon-buzhengque"></view>
                    <view class="p_tip_y_t">涂写/修改票据</view>
                  </view>
                  <view class="p_tip_y_li">
                    <image class="_img" mode="heightFix" src="https://i1.mallcoo.cn/sp_mall/8b1bc26e-d6c5-4579-8443-03e1d36ff4b9.jpg" />
                    <view class="uiconfont uicon-buzhengque"></view>
                    <view class="p_tip_y_t">遮挡票据</view>
                  </view>
                </view>
              </view>
              <view class="p_tip_left" v-if="identifyStatus === 3000">
                <view class="p_tip_li">请保持票面平整，并确保无遮挡、阴影或涂改</view>
                <view class="p_tip_li">如票据过长，可折叠商品明细部分重新拍摄</view>
                <view class="p_tip_li">
                  照片需清晰完整拍摄出
                  <text class="_bold">商场名、商户名、消费金额、消费时间</text>
                </view>
                <view class="p_tip_li">
                  若
                  <text class="_bold">2次重拍</text>
                  后仍识别有误，可选择提交人工审核
                </view>
              </view>
              <view class="p_tip_left" v-if="identifyStatus === 3001">
                <view class="p_tip_li no_li"> 温馨提示：请确保小票上的商场名与当前商场一致 </view>
                <view class="p_tip_li">
                  若
                  <text class="_bold">重拍</text>
                  后仍识别有误，可选择提交人工审核
                </view>
              </view>
              <view class="p_tip_left" v-if="identifyStatus === 1008 || identifyStatus === 1013 || identifyStatus === 1021">
                <view class="p_tip_li">请保持票面平整，并确保无遮挡、阴影或涂改</view>
                <view class="p_tip_li">如票据过长，可折叠商品明细部分重新拍摄</view>
                <view class="p_tip_li">
                  照片需清晰完整拍摄出
                  <text class="_bold">商场名、商户名、消费金额、消费时间</text>
                </view>
                <view class="p_tip_li">
                  若
                  <text class="_bold">重拍</text>
                  后仍识别有误，可选择提交人工审核
                </view>
              </view>
              <view class="p_tip_left" v-if="identifyStatus === 8002 || identifyStatus === 8003">
                <mc-richtext class="xheditorReset" :text="ericErr"></mc-richtext>
              </view>
              <view class="p_tip_link" v-if="customerservice.customerServicePhoneCheck">
                如有疑问，可截图后点击联系
                <view class="_link" @tap="openMoblie">
                  <image class="icon_phone" mode="aspectFit" src="https://i1.mallcoo.cn/sp_mall/72s379e0-d910-4689-a909-49c76b67cc15.png" />
                  商场工作人员
                </view>
              </view>
            </view>
          </view>
          <view class="ocr-bb_btns" v-if="identifyStatus === 8002">
            <view class="ocr-bb_btn b_s3" @tap="backcancel"> 返回拍照积分 </view>
          </view>
          <view class="ocr-bb_btns" v-else-if="identifyStatus === 8003">
            <view class="ocr-bb_btn b_s" @tap="backcancel">返回拍照积分</view>
            <view class="ocr-bb_btn1 b_s" :class="{ btn_loading: submitloading }" @tap="handleHumanEricSubmit">
              {{ submitloading ? '提交中' : '提交人工审核' }}
            </view>
          </view>
          <view class="ocr-bb_btns" v-else>
            <!-- 左边按钮 -->
            <view class="ocr-bb_btn b_s" @tap="openGuide" v-if="canRetake && canAutoPoints">重拍一次</view>
            <view class="ocr-bb_btn b_s" @tap="backcancel" v-if="!canRetake && canAutoPoints">返回</view>
            <!-- 右边按钮 -->
            <view class="ocr-bb_btn1 b_s3" :class="{ btn_loading: submitloading }" @tap="handleHumanSubmit" v-if="canReviewSubmit">
              {{ submitloading ? '提交中' : '提交人工审核' }}
            </view>
            <view class="ocr-bb_btn1 b_s3" @tap="openGuide" v-else-if="canRetake && !canAutoPoints">重拍一次</view>
            <view class="ocr-bb_btn1 b_s3" @tap="goPointList" :data-url="businesscircleurl" v-else-if="canAutoPoints && isOpenAutoPoint && !isH5">授权自助{{ jifen }}</view>
            <view class="ocr-bb_btn b_s3" @tap="backcancel" v-else>返回</view>
          </view>
        </block>
      </view>
      <!-- 七分屏积分成功 -->
      <view class="ocr-botbox" v-if="pageStatus >= 7 && halfscreen">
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
                  <image class="_image" mode="aspectFit" src="https://i1.mallcoo.cn/sp_mall/7fn7rba2-ff9f-4b26-92b4-b35d02ac4210.png" />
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
                <image class="_image" mode="aspectFit" src="https://i1.mallcoo.cn/sp_mall/71p2jfc6-f524-4483-a2a0-ad362cc85875.png" />
              </view>
              <view class="ocr_sus_load_t">提交中...</view>
            </view>
          </view>
        </view>
      </view>
      <!-- 识别结果 -->
      <view class="ocr-botbox" v-if="pageStatus === 9">
        <view class="ocr-bb-t">
          <view class="left-img" @tap="backcancel">
            <view class="arrow-l-back"></view>
          </view>
          <view class="center">识别结果</view>
          <view class="left-img"></view>
        </view>
        <view>
          <view class="ocr-bb-inner center_inner" v-if="submitStatus === 0">
            <view class="ocr_sus_load">
              <view class="ocr_sus_load_img">
                <image class="_image" mode="aspectFit" src="https://i1.mallcoo.cn/sp_mall/71p2jfc6-f524-4483-a2a0-ad362cc85875.png" />
              </view>
              <view class="ocr_sus_load_t">{{ rejectMsg }}</view>
              <view class="ocr_sus_load_t">{{ submitOrderNo }}</view>
            </view>
          </view>
          <!-- 提交成功 -->
          <view class="ocr-bb-inner center_inner" v-if="submitStatus === 1">
            <view class="uiconfont uicon-solidcheck sub_s"></view>
            <view class="res_sub">提交成功</view>
            <view class="sub_tip"> 消费{{ jifen }}将在1-3个工作日内进行审核，审核通过后发放{{ jifen }}，请保留您的票据直至确认{{ jifen }}成功 </view>
          </view>
          <!-- 提交结果失败 -->
          <view class="ocr-bb-inner center_inner" v-if="submitStatus === 2">
            <view class="uiconfont uicon-tips sub_s _err"></view>
            <view class="res_sub">消费{{ jifen }}审核驳回</view>
            <view class="sub_err">驳回原因：{{ rejectMsg }}</view>
            <view class="sub_err">{{ submitOrderNo }}</view>
          </view>
          <view class="ocr-bb_btns" v-if="submitStatus > 0">
            <view class="ocr-bb_btn b_s" @tap="reStart">再积一笔</view>
            <view class="ocr-bb_btn1 b_s" @tap="seeRecord">查看申请记录</view>
          </view>
        </view>
      </view>
      <!-- 提交人工结果 -->
      <view class="ocr-botbox" v-if="pageStatus === 6">
        <view class="ocr-bb-t">
          <view class="left-img">
            <!-- <view class="arrow-l-back"></view> -->
          </view>
          <view class="center"></view>
          <view class="left-img"></view>
        </view>
        <view>
          <!-- 提交结果成功 -->
          <view class="ocr-bb-inner center_inner" v-if="submitStatus === 1">
            <view class="uiconfont uicon-solidcheck sub_s"></view>
            <view class="res_sub">提交成功</view>
            <view class="sub_tip">将在2-3个工作日内进行审核，通过后发放{{ jifen }}，请保留您的票据直至{{ jifen }}成功</view>
          </view>
          <!-- 提交结果失败 -->
          <view class="ocr-bb-inner center_inner" v-else>
            <view class="uiconfont uicon-tips sub_s _err"></view>
            <view class="res_sub">消费{{ jifen }}审核未通过</view>
            <view class="sub_err">原因：{{ rejectMsg }}</view>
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
        <view class="ocr-bb_btns" :class="{ flex_center: halfscreen || showGuideNum === 3, vis_hide: !showGuideBtn }">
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
    <view class="alert_main" v-if="showGuideNum === 5">
      <view class="am_mask" @tap="backcancel"></view>
      <view class="am_body" style="padding: 0 32rpx">
        <view class="am_title"> 示例票据 </view>
        <view class="am_con">
          <mc-richtext class="xheditorReset" :text="ericconfig.electronicBillRule"></mc-richtext>
        </view>
        <view class="ocr-bb_btns flex_center">
          <view class="ocr-bb_btn b_s3" @tap="closeGuide5()">已知晓</view>
        </view>
      </view>
    </view>
    <view class="toast_main" :class="{ act: hasNoChance }">
      <view class="tm_body">
        <view class="tm_i">
          <view class="uiconfont uicon-tips"></view>
        </view>
        <view class="tm_con">抱歉，今日拍照次数已超限，您暂时无法使用拍照{{ jifen }}。如需{{ jifen }}可至客服台咨询，感谢您的理解！</view>
      </view>
    </view>
    <view class="toast_main" :class="{ act: hasNoAct }">
      <view class="tm_body">
        <view class="tm_i">
          <view class="uiconfont uicon-tips"></view>
        </view>
        <view class="tm_con">抱歉，您暂时无法使用拍照{{ jifen }}。如需{{ jifen }}可至客服台咨询，感谢您的理解！</view>
      </view>
    </view>
    <view class="toast_main" :class="{ act: hasErrCamera }">
      <view class="tm_body">
        <view class="tm_i">
          <view class="uiconfont uicon-tips"></view>
        </view>
        <view class="tm_con">需要授权拍摄票据照片后才能为您录入消费数据。请在右上角“...”中点击“设置-摄像头开启”后重新进入当前页面</view>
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
                  <image class="_image" src="https://i1.mallcoo.cn/sp_mall/76n2p957-bf0c-496a-b3a5-7312a65388ed.png"></image>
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
            <view class="sm_b_line" @tap="openGuide">查看拍照{{ jifen }}指南 ></view>
            <view class="ocr-bb_btns">
              <view class="ocr-bb_btn b_s" @tap="closeHalfScreen">关闭</view>
              <view class="ocr-bb_btn1 b_s" @tap="openOcr">拍照{{ jifen }}</view>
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
  import { executeRiskCheck } from '@/libs/utils/util/risk_helper'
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
  const BillTypeEnum = [
    { label: '支付渠道账单', value: 1 },
    { label: '点菜单', value: 2 },
    { label: '发票', value: 3 },
    { label: '非票据', value: 4 },
    { label: '结账单', value: 5 },
    { label: '客用单', value: 6 },
    { label: '签购单', value: 7 },
    { label: '消费清单', value: 8 },
    { label: '预结单', value: 9 },
    { label: '手写收据', value: 10 },
    { label: '外卖单', value: 11 },
  ]
  let timer = null
  let outTimer = null
  export default {
    props: {
      halfscreen: {
        default: false,
        type: Boolean,
      },
      recordlink: {
        type: String,
        default: '',
      },
      outstring: {
        type: String,
        default: '',
      },
      enabledoubleconfirm: {
        type: Boolean,
        default: false,
      },
      whitebills: {
        type: Array,
        default: [],
      },
      customerservice: {
        default: {
          customerServicePhoneCheck: false,
          customerServiceType: 1,
          customerServicePhone: '',
          onlineCustomerService: {
            jumpUrl: '',
            minAppId: '',
            minPath: '',
            onlineType: 1,
          },
        },
      },
      ericconfig: {
        default: {
          enableElectronicBill: false,
          enableElectronicBillIntercept: false,
          electronicBillInterceptSubmitContent: '',
          electronicBillInterceptOnlyRemindContent: '',
          electronicBillRule: '',
        },
      },
    },
    components: {
      mcOcrGuide,
    },
    data() {
      return {
        canvasWidth: 1000,
        canvasHeight: 1000,
        isH5: false,

        safeAreaHeight: 0,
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
        rotateDistance: 0,
        translateY: 0,
        needRotate: false,
        manualRotateAngle: 0,
        MallName: '',
        MallPhoto: '',
        notSuportTicketNum: 0,
        shopReceiptImgUrl: '',
        touchstartY: 0,
        scrollType: 1,
        isOpenAutoPoint: false,
        batchNo: '',
        serialNo: 0,
        submitloading: false,
        hasErrCamera: false,
        canAutoPoints: false,
        canRetake: false,
        canReviewSubmit: false,
        canSelectShop: false,
        hasErrorInfo: false,
        customRule: false,
        customReject: false,
        canSubmit: false,
        ruleClientPassType: '',
        ruleClientShowDesc: '',
        hasHumanbtn: 0,
        jifen: '积分',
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
        whiteBillTypeList: [],
        isEric: false,
        ericErr: '',
        ericOrderNo: '',
        checkLoading: false,
        showGuideBtn: false,
      }
    },
    mounted() {
      this.jifen = this.$store.getters.ext.jifen
      clearInterval(timer)
      clearTimeout(outTimer)
      const { pixelRatio, screenWidth, screenHeight } = uni.getSystemInfoSync()
      this.setData({ pixelRatio, screenWidth, screenHeight })
      //#ifdef H5
      this.isH5 = true
      //#endif
    },
    methods: {
      init() {
        this.getMallRule()
      },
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
      checkAct() {
        const self = this
        return new Promise(async (resolve, reject) => {
          if (self.checkLoading) {
            resolve(false)
            return
          }
          self.checkLoading = true
          const res = await self.$axios({
            url: 'api/photobonus/Ticket/GetCashPoolMoney',
            data: {
              mallId: self.$store.getters.mid,
            },
          })
          self.checkLoading = false
          if (res?.d) {
            if (res.d.bizCode === 6000) {
              self.$common.showToast('系统异常，紧急修复中', null, 3000)
              resolve(false)
            } else if (res.d.data) {
              resolve(true)
            } else {
              self.showNoAct()
              resolve(false)
            }
          } else {
            self.$common.showToast('系统异常，紧急修复中', null, 3000)
            resolve(false)
          }
        })
      },
      erroracmera() {
        this.setData({ hasErrCamera: true })
        setTimeout(() => {
          this.setData({ hasErrCamera: false })
        }, 6000)
      },
      closecamera() {
        this.setData({
          batchNo: '',
          serialNo: 0,
        })
        this.resetHandle()
      },
      successcamera() {
        this.setData({ pageStatus: 1 })
      },
      endcamera(res) {
        const self = this
        self.setData(
          {
            previewImage: res.detail.tempImagePath,
            tempFiles: res.detail.tempImagePath,
          },
          () => {
            self.setData(
              {
                realImageUrl: res.detail.tempImagePath,
                showUploadBtn: true,
              },
              () => {
                wx.getImageInfo({
                  src: res.detail.tempImagePath,
                  success: (i) => {
                    let scaleImgWidth = i.width
                    let scaleImgHeight = i.height
                    self.setData({
                      rotateRatio: scaleImgWidth / scaleImgHeight,
                      translateY: Math.floor((self.screenHeight - i.height / (i.width / self.screenWidth)) / 2),
                    })
                    self.uploadImage()
                  },
                })
              }
            )
          }
        )
      },
      openEric(res1) {
        const self = this
        self.setData({ pageStatus: 0.1, isEric: true })
        self.openGuide5(res1)
      },
      closeGuide5(res1) {
        const self = this
        this.setData({
          showGuideNum: 0,
        })
        if (res1) {
          const fileObj = {
            detail: {
              tempImagePath: res1.tempFilePaths[0],
            },
          }
          self.handleCameraData(res1)
        } else {
          this.$common.chooseImage({
            count: 1,
            sourceType: ['album'],
            success: (res) => {
              const fileObj = {
                detail: {
                  tempImagePath: res.tempFilePaths[0],
                },
              }
              self.handleCameraData(res)
            },
            fail: (res) => {
              self.closecamera()
            },
          })
        }
      },
      openOcr(res1) {
        const self = this
        if (self.halfscreen && !self.showHalf) {
          self.setData({ showHalf: true, isEric: false })
          return
        }
        self.setData({ pageStatus: 1 })
        if (res1) {
          self.handleCameraData(res1)
        } else {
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
        if (res1) {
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
        } else {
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
                realImageUrl: res,
              })
              resolve()
            },
            errorCallback: (res) => {
              // console.log(res)
            },
          })
          // #endif
          // #ifdef MP-ALIPAY
          my.compressImage({
            apFilePaths: res1.apFilePaths,
            compressLevel: 1,
            success(data) {
              let fs = my.getFileSystemManager()
              const base64 = 'data:image/jpg;base64,' + fs.readFileSync(data.apFilePaths[0], 'base64').data
              self.setData({
                realImageUrl: base64,
              })
              resolve()
            },
            fail(err) {
              console.log(err)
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
          rotateDistance: 0,
          translateY: 0,
          needRotate: false,
          manualRotateAngle: 0,
          shopReceiptImgUrl: '',
          showGuideBtn: false,
          isOpenAutoPoint: false,
          submitloading: false,
          hasHumanbtn: 0,
          isEric: false,
          ericErr: '',
          ericOrderNo: '',
        })
      },
      reShowCamera() {
        clearInterval(timer)
        this.resetHandle()
        if (this.halfscreen && !this.showHalf) {
          this.setData({ showHalf: true })
          return
        }
        this.setData({ pageStatus: 0.1 })
        this.selectComponent('#ocr_camera').reShowCamera()
      },
      reOpenCamera() {
        clearInterval(timer)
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
        const manualRotateAngle = t == 1 ? 360 + (m % 360) : m % 360
        this.setData({
          rotateStyle,
          rotateScale: rotationAngle === 0 || rotationAngle === 180 ? 1 : rotateRatio,
          manualRotateAngle,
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
          pageStatus: 2,
          hasUploading: false,
        })
        const path = this.realImageUrl
        if (!path) {
          self.$common.showToast('图片处理失败, 请重试', null, 3000)
          self.setData({
            pageStatus: 0,
            hasUploading: false,
          })
          self.clearUploadStatus()
          return
        }
        self.$common.uploadBase64('1.jpg', 'sp_photobonus', path, {
          successCallback: function (res) {
            self.setData({
              pageStatus: 2.1,
            })
            if (self.hasUploading) return
            if (res && res.fullPath) {
              const fullPath = res.fullPath.split('/sp_photobonus/')[0] + '/origin/sp_photobonus/' + res.fullPath.split('/sp_photobonus/')[1]

              self.setData({
                imageFullpath: res.fullPath,
                hasUploading: false,
              })
              if (self.isEric) {
                self.identifyEric(res.fullPath)
              } else {
                self.modelCheck(res.fullPath)
              }
              // #ifdef H5
              // self.setData({
              //   previewImage: fullPath,
              // })
              // #endif
              // uni.getImageInfo({
              //   src: fullPath,
              //   success: async (res1) => {
              //     let scaleImgWidth = res1.width
              //     let scaleImgHeight = res1.height
              //     self.setData({
              //       rotateRatio: scaleImgWidth / scaleImgHeight,
              //     })
              //   },
              // })
            } else {
              self.$common.showToast('图片上传失败，请重试', null, 3000)
              self.setData({
                pageStatus: 0,
                hasUploading: false,
              })
              self.clearUploadStatus()
            }
          },
          errorCallback: function (res) {
            self.$common.showToast('图片上传失败请重试', null, 3000)
            self.setData({
              pageStatus: 0,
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
              rotateStyle: Math.abs(rotateStyle % 360) === 0 ? 0 : rotateStyle,
              rotationAngle: rotationAngle,
              rotateScale: rotation === 0 || rotation === 180 ? 1 : rotateRatio,
              rotateDistance: -self.translateY,
              pageStatus: 1.1,
              needRotate: true,
            })
          } else {
            self.identify()
          }
        } else {
          self.setData({
            rotateStyle: 0,
            rotationAngle: 0,
            rotateScale: 1,
            rotateDistance: 0,
            translateY: 0,
            pageStatus: 1.1,
            needRotate: true,
          })
        }
      },
      async handleSubmitShop() {
        if (this.shopsIndex < 0) return
        if (this.submitloading) return
        this.setData({
          submitloading: true,
        })
        const self = this
        const { orderNo, shopList } = this.identifyData
        const res = await self.$axios({
          url: 'api/photobonus/v2/ticket/confirm',
          data: {
            mallId: self.$store.getters.mid,
            batchNo: self.batchNo,
            serialNo: self.serialNo,
            orderNo,
            shopId: shopList[this.shopsIndex].shopId,
          },
        })
        if (res) {
          clearInterval(timer)
          self.handleIdentifyData(res.d)
          if (res?.d?.data?.orderNo) {
            self.getRecognizeResult(res.d.data.orderNo)
          }
          self.setData({
            batchNo: res?.d?.data?.batchNo || '',
            submitloading: false,
          })
        } else {
          clearInterval(timer)
          self.$common.showToast('票据识别失败请重试')
          self.setData({
            pageStatus: 1,
            submitloading: false,
          })
          self.clearUploadStatus()
        }
      },
      async identifyEric() {
        const self = this
        this.setData({
          pageStatus: 3,
        })
        const res = await self.$axios({
          url: 'api/photobonus/electronicBill/recognize',
          data: {
            mallId: self.$store.getters.mid,
            receiptImgUrl: self.imageFullpath,
          },
        })
        if (res) {
          clearInterval(timer)
          self.setData({
            pageStatus: 4,
            rotateDistance: -self.translateY,
          })
          self.handleIdentifyEricData(res.d)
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
        if (this.submitloading) return
        this.setData({
          pageStatus: 3,
          serialNo: self.serialNo + 1,
          submitloading: true,
        })
        const res = await self.$axios({
          url: 'api/photobonus/v2/Ticket/Recognize',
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
          clearInterval(timer)
          self.setData({
            pageStatus: 4,
            rotateDistance: -self.translateY,
            submitloading: false,
          })
          self.handleIdentifyData(res.d)
          if (res?.d?.data?.orderNo) {
            self.getRecognizeResult(res.d.data.orderNo)
          }
          self.setData({
            batchNo: res?.d?.data?.batchNo || '',
          })
        } else {
          self.$common.showToast('票据识别失败请重试')
          self.setData({
            pageStatus: 1,
            submitloading: false,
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
      handleIdentifyEricData(res) {
        let { data, bizCode } = res
        const { electronicBillInterceptSubmitContent, electronicBillInterceptOnlyRemindContent, enableElectronicBillIntercept } = this.ericconfig
        if (!enableElectronicBillIntercept) {
          this.setData({
            pageStatus: 6,
            submitStatus: 1,
          })
          return
        }
        switch (bizCode) {
          case 8002:
            this.setData({
              identifyStatus: 8002,
              ericErr: electronicBillInterceptSubmitContent,
            })
            break
          case 8003:
            this.setData({
              identifyStatus: 8003,
              ericErr: electronicBillInterceptOnlyRemindContent,
              ericOrderNo: data?.orderNo,
            })
            break
          default:
            this.setData({
              pageStatus: 6,
              submitStatus: 1,
            })
            break
        }
      },
      handleIdentifyData(res) {
        let { data, bizCode } = res

        let {
          canAutoPoints, //是否可以跳转自动积分
          canRetake, //是否可以重拍
          canReviewSubmit, //是否可以提交人工审核
          canSelectShop, //是否可以选择商户
          hasErrorInfo, //是否识别有误
          customRule, //平台自定义规则命中
          customReject, //平台自定义规则的拒绝
          canSubmit,
        } = data.actions

        this.setData({
          canAutoPoints,
          canRetake,
          canReviewSubmit,
          canSelectShop,
          hasErrorInfo,
          customRule,
          customReject,
          canSubmit,
          ruleClientPassType: data.ruleClientPassType,
          ruleClientShowDesc: data.ruleClientShowDesc,
          whiteBillTypeList: data.whiteBillTypeList?.length ? data.whiteBillTypeList.map((m) => BillTypeEnum.find((n) => n.value == m)?.label) : this.whitebills,
        })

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
            errStatusStr = `商户不支持拍照${this.jifen}`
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
                f.shopLogo = 'https://i1.mallcoo.cn/sp_mall/77ncx673-e2ff-4e6b-8876-62e2eb4bf935_80x80_3_0_100.png'
              }
            })
            data.allShopList = data.shopList
            // data.shopList = data.shopList.filter((f) => f.openAIIdentify)
          }
          if (data.consumptionTime) {
            data.displayConsumptionTime = this.$common.dateFormat(data.consumptionTime, 'yyyy/MM/dd HH:mm')
          }
          this.setData({
            identifyData: data,
            shopsIndex: 0,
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
            errStatusStr: `此商户不支持拍照${this.jifen}`,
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
        const cantSubmitHuman = [3000].includes(bizCode)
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
        } else {
          this.$common.showToast(res.e)
        }
      },
      async handleSubmit() {
        const self = this
        if (self.submitloading) return
        //#ifdef MP-WEIXIN
        await this.requestSubscribeMessageByMsgkey({ msgkey: 1400 }, self)
        //#endif
        if (self.halfscreen) {
          this.setData({
            pageStatus: 7,
          })
        } else {
          this.setData({
            pageStatus: 5,
            submitloading: true,
          })
        }
        const { amount, consumptionTime, orderNo, shopList } = this.identifyData
        const shopID = shopList?.length > 0 ? shopList[this.shopsIndex].shopId : ''
        const mallId = self.$store.getters.mid

        const res = await executeRiskCheck({
          bizType: 'AI_TICKET',
          getExtra: () => ({ orderNo: self.identifyData?.orderNo || '', mallId }),
          sendRequest: (tdHeader, riskVerifyData) => {
            this.setData({
              submitloading: true,
            })
            return this.$axios({
              url: 'api/photobonus/v2/Ticket/Submit',
              header: tdHeader,
              data: {
                amount,
                consumptionTime,
                orderNo,
                ticketImageUrl: this.imageFullpath,
                shopID,
                mallId,
                // features: ['RISK_CONTROL'],
                ...riskVerifyData,
              },
            })
          },
        })
        uni.hideLoading()
        self.setData({ knowReopenNum: 0, notMallTicketNum: 0, unidentifyNum: 0, notSuportTicketNum: 0, batchNo: '', serialNo: 0, submitloading: false })
        if (res?.d?.data && res?.d?.bizCode === 1) {
          if (res.d.data.manualIdentify) {
            self.setData({
              pageStatus: 6,
              submitStatus: 1,
              rejectMsg: res.d.data.failureReason || '',
            })
          } else {
            if (self.halfscreen) {
              self.handleBonus()
            } else {
              self.$common.goRoutePage({ url: `v/user/selfintegralok/index?pagetype=ocr&orderNo=${orderNo}` })
              setTimeout(() => {
                self.backcancel()
              }, 500)
            }
          }
        } else if (res?.d?.bizCode === 10102 || res?.d?.bizCode === 10103) {
          self.setData({ submitloading: false })
        } else {
          self.setData({
            pageStatus: 6,
            submitStatus: res.d?.bizCode || 0,
            rejectMsg: res.d?.msg || '',
            submitloading: false,
          })
        }
      },
      backHome() {
        this.$common.goHomePage()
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
        self.$common.goRoutePage({ url: 'v/user/applyrecorddetals/index?orderNo=' + self.identifyData.orderNo + '&ocr=1' })
      },
      seeRecord() {
        const self = this
        self.$common.goRoutePage({ url: 'v/user/applyrecord/index?ocr=1' })
      },
      reStart() {
        this.setData({
          batchNo: '',
          serialNo: 0,
        })
        const iseric = this.isEric
        this.resetHandle()
        if (iseric) {
          this.openEric()
        } else {
          this.openOcr()
        }
      },
      backcancel() {
        if (this.submitloading) return
        this.setData({
          unidentifyNum: 0,
          notSuportTicketNum: 0,
          knowReopenNum: 0,
          notMallTicketNum: 0,
          batchNo: '',
          serialNo: 0,
          identifyErrorStatus: 0,
        })
        this.resetHandle()
      },
      goGuide() {
        const self = this
        const url = 'v/user/selfintegralguide/index?ocr=1'
        self.$common.goRoutePage({ url })
      },
      handleIdentifyError() {
        if (this.submitloading) return
        this.setData({
          identifyErrorStatus: 1,
        })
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
        const self = this
        clearTimeout(outTimer)
        outTimer = setTimeout(() => {
          self.setData({ showGuideBtn: true })
        }, 2000)
      },
      openGuide4() {
        this.setData({
          showGuideNum: 4,
        })
      },
      openGuide5() {
        this.setData({
          showGuideNum: 5,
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
      handleHumanSubmitBtn() {
        this.setData({
          hasHumanbtn: 1,
        })
      },
      async handleHumanEricSubmit() {
        const self = this
        if (self.submitloading) return
        self.setData({
          submitloading: true,
        })
        const postData = {
          mallId: this.$store.getters.mid,
          orderNo: self.ericOrderNo,
        }
        const res = await self.$axios({
          url: 'api/photobonus/electronicBill/submit',
          data: postData,
        })
        if (res) {
          self.setData({
            pageStatus: 6,
            submitStatus: res.d?.bizCode || 0,
            rejectMsg: res.d?.msg || '',
            submitloading: false,
          })
        } else {
          self.$common.showToast('提交人工审核失败请重试')
          self.setData({
            pageStatus: 4,
            submitloading: false,
          })
        }
      },
      async handleHumanSubmit() {
        const self = this
        if (self.submitloading) return
        //#ifdef MP-WEIXIN
        await this.requestSubscribeMessageByMsgkey({ msgkey: 1401 }, self)
        //#endif
        self.setData({
          submitloading: true,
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
        if (res) {
          self.setData({
            pageStatus: 6,
            submitStatus: res.d?.bizCode || 0,
            rejectMsg: res.d?.msg || '',
            knowReopenNum: 0,
            notMallTicketNum: 0,
            unidentifyNum: 0,
            batchNo: '',
            serialNo: 0,
            submitloading: false,
          })
        } else {
          self.$common.showToast('提交人工审核失败请重试')
          self.setData({
            pageStatus: 4,
            submitloading: false,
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
            MallPhoto: res.d.Logo ? this.$common.formatImgUrl(res.d.Logo, 72, 72) : 'https://i1.mallcoo.cn/sp_mall/73u9qb93-f43e-4d74-8f15-5b86d36f5946.png',
            businesscircleurl: this.$store.getters.domain + 'a/home/' + this.$store.getters.mid + '/general/wxBusinessCircle',
          })
        }
      },
      gobusiness(e) {
        let self = this
        common.goRoutePage(self.businesscircleurl)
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
      handleTouchtap() {
        const scrollType = this.scrollType === 2 ? 1 : 2
        this.setData({ scrollType: scrollType })
      },
      openMoblie() {
        const { customerServicePhoneCheck, customerServiceType, customerServicePhone, onlineCustomerService } = this.customerservice
        if (customerServiceType === 1 && customerServicePhone) {
          uni.makePhoneCall({
            phoneNumber: customerServicePhone,
          })
          return
        }
        if (customerServiceType === 2 && onlineCustomerService.onlineType === 1) {
          this.$common.goRoutePage({ url: onlineCustomerService.jumpUrl })
          return
        }
        if (customerServiceType === 2 && onlineCustomerService.onlineType === 2) {
          this.$common.goRoutePage({
            url: onlineCustomerService.minPath,
          })
          return
        }
      },
      stopPageScroll() {
        return
      },
    },
  }
</script>

<style lang="scss">
  @import './index.scss';
</style>
