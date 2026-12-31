<template>
  <view>
    <view class="main" v-if="isShow" :style="'background:' + aiMainBGColor">
      <view class="img" v-if="status != 1">
        <view class="img-content">
          <view class="img-top" :style="'height:calc(100% - ' + (bottom + 720) + 'rpx)'" @click="seeMore" data-btntype="1"><image mode="aspectFit" :src="url"></image></view>
          <view class="img-bottom" v-if="status != 3" :style="'max-height: ' + maxh + 'rpx; min-height: ' + minh + 'rpx'">
            <view class="header" @click="seeMore" data-btntype="2">
              <view class="left-img" @click.stop="backcancel"><view class="arrow-l-back"></view></view>
              <view class="center">{{ seaMoreTips }}</view>
              <view class="right" v-if="isPrevSelectShop && status == 99 && selecedShop" @click="getShopRule">商户积分规则指引</view>
            </view>
            <!-- 无结果状态返回时 -->
            <view class="bottom" :style="'display: ' + bottomStyle" v-if="status == -1">
              <view class="title"><text v-if="bottom == 0">识别结果</text></view>
              <view class="fail-center">
                <view class="fail-img"><image mode="widthFix" src="/@sources_res/mobile/css/1.0.0/images/wx-mini/inavalable.png"></image></view>
                <view class="fail-text2">很抱歉 识别失败</view>
                <view class="fail-text-d" style="height: 112rpx">
                  <view class="fail-text1">{{ resultTips }}</view>
                </view>
                <view class="fail-textrules" @click="showShopListNoShop">查询商户积分规则指引</view>
              </view>
              <view class="bottom-btn">
                <view class="btn-list">
                  <view class="btn font28" @click="takePhotoAgain">重拍一张</view>
                  <view class="btn btn2" @click="humanreview">提交人工审核</view>
                </view>
              </view>
            </view>
            <!-- 状态：201、202 -->
            <view class="bottom" :style="'display: ' + bottomStyle" v-if="status == 4">
              <view class="title"><text v-if="bottom == 0">温馨提示</text></view>
              <view class="fail-center">
                <view class="fail-img"><image mode="widthFix" src="/@sources_res/mobile/css/1.0.0/images/wx-mini/inavalable.png"></image></view>
                <view class="fail-text-d">
                  <view class="title contentStatus7">{{ resultTips }}</view>
                </view>
              </view>
              <view class="bottom-btn">
                <view class="btn-list">
                  <block v-if="receiptRes.m == 201">
                    <view class="btn font28" @click="seerecord">查看申请记录</view>
                    <view class="btn btn2" @click="backcancel">好的</view>
                  </block>
                  <block v-else>
                    <view class="btn font28" @click="backcancel">暂不提交</view>
                    <view class="btn btn2" @click="humanreview">提交人工审核</view>
                  </block>
                </view>
              </view>
            </view>
            <!-- 状态：203 -->
            <view class="bottom" :style="'display: ' + bottomStyle" v-if="status == 5">
              <view class="title"><text v-if="bottom == 0">识别结果</text></view>
              <view class="f1"
                ><text v-if="bottom == 0">{{ resultTips }}</text></view
              >
              <view class="b-content mtb50">
                <view class="list">消费商户：{{ receiptRes.d.shopname }}</view>
                <view class="list">消费金额：￥{{ receiptRes.d.money }}</view>
                <view class="list">消费时间：{{ receiptRes.d.shopdate }}</view>
              </view>
              <view class="bottom-btn">
                <view class="count-down" v-if="timecountDown > 0">请先核对结果 （{{ timecountDown }}s）</view>
                <view class="btn-list" v-if="timecountDown < 1">
                  <view class="btn font28" @click="resultTipPop">识别结果有误</view>
                  <view class="btn btn2" @click="submitAIresult">确认结果准确</view>
                </view>
              </view>
            </view>
            <!-- 状态204 -->
            <view class="bottom" :style="'display: ' + bottomStyle" v-if="status == 6">
              <view class="title"><text v-if="bottom == 0">识别结果</text></view>
              <view class="f1" style="min-height: 250rpx"
                ><text v-if="bottom == 0">{{ resultTips }}</text>
                <view class="fail-textrules" @click="showShopListNoShop">查询商户积分规则指引</view>
              </view>
              <view class="bottom-btn">
                <view class="btn-list">
                  <view class="btn font28" @click="humanreview">提交人工审核</view>
                  <view class="btn btn2" @click="takePhotoAgain">重拍一张</view>
                </view>
              </view>
            </view>
            <!-- 状态：212、216、217... -->
            <view class="bottom" :style="'display: ' + bottomStyle" v-if="status == 7">
              <view class="title"><text v-if="bottom == 0">识别结果</text></view>
              <view class="f1" :style="'color:' + (receiptRes.m != 240 && receiptRes.m != 241 && receiptRes.m != 242 ? '#F56C6C' : '#F5A623')"
                ><text v-if="bottom == 0">{{ resultTips }}</text></view
              >
              <view class="f1" v-if="receiptRes.m == 231" style="color: #3aa0ff"><text v-if="bottom == 0" @click="getShopRule">《商户积分规则指引》</text></view>
              <view class="b-content mtb50">
                <view class="list">消费商户：{{ receiptRes.d.shopname }}</view>
                <block v-if="receiptRes.m != 216 && receiptRes.m != 217 && receiptRes.m != 218 && receiptRes.m != 231">
                  <view class="list">消费金额：￥{{ receiptRes.d.money }}</view>
                  <view class="list">消费时间：{{ receiptRes.d.shopdate }}</view>
                </block>
              </view>
              <view class="bottom-btn">
                <view class="btn-list">
                  <block v-if="receiptRes.m != 240 && receiptRes.m != 241 && receiptRes.m != 242">
                    <view class="btn font28" @click="resultTipPop">识别结果有误</view>
                    <view v-if="receiptRes.m == 226 || receiptRes.m == 230" class="btn btn2" @click="humanreview">确认提交人工审核</view>
                    <view v-else class="btn btn2" @click="backcancel">好的</view>
                  </block>
                  <block v-else>
                    <view class="btn font28" @click="backcancel">暂不提交</view>
                    <view class="btn btn2" @click="humanreview">提交人工审核</view>
                  </block>
                </view>
              </view>
            </view>
            <!-- 选商户 -->
            <view class="bottom" style="min-height: 300rpx" v-if="status == 99">
              <view class="shop" v-if="isPrevSelectShop" @click="showShopList" :style="isSupplementVoucherPic ? 'padding: 40rpx 0' : ''">
                <view class="tit">你要积分的商户</view>
                <view class="name-box">
                  <text :class="'name ' + (selecedShop ? '' : 'noshop')">{{ selecedShop ? shopData.Name : '请选择' }}</text>
                  <view class="r-arrow"></view>
                </view>
              </view>
              <view :class="'picture ' + (isPrevSelectShop ? 'line' : '')" v-if="isSupplementVoucherPic">
                <view style="width: 80%">
                  <view class="tit">添加凭证图片</view>
                  <view class="tips">{{ supplementVoucherGuide }}</view>
                </view>
                <view class="img-box" @click="voucherPicUpdate">
                  <view class="imgdef" v-if="!voucherPicUrl">
                    <view class="iconfont iconjia1 plus"></view>
                  </view>
                  <image mode="aspectFit" class="vimg" :src="voucherPicUrl" v-if="voucherPicUrl"></image>
                  <view class="r-arrow"></view>
                </view>
              </view>
              <view class="bottom-btn">
                <view class="btn-list">
                  <view class="btn font28" @click="takePhotoAgain">重拍一张</view>
                  <view v-if="isPrevSelectShop" :class="'btn ' + (selecedShop ? (isSupplementVoucherPic ? (voucherPicUrl ? 'btn2' : 'btn3') : 'btn2') : 'btn3')" @click="submit">{{ selecedShop ? subTxt : '提交' }}</view>
                  <view v-if="!isPrevSelectShop" :class="'btn ' + (voucherPicUrl ? 'btn2' : 'btn3')" @click="submit">提交自动审核</view>
                </view>
              </view>
            </view>
            <!-- 提交成功 -->
            <view class="bottom" :style="' display: ' + bottomStyle" v-if="status == 100">
              <view class="fail-center">
                <view class="fail-img w128"><image mode="widthFix" src="/@sources_res/mobile/css/1.0.0/images/handlesuc-v3.png"></image></view>
                <view class="fail-text2 pd5">提交成功</view>
                <view :class="recommendData.Photo ? 'mtp13' : 'fail-text-d pa138'">
                  <view class="fail-text1">{{ submitSuccessTips }}</view>
                </view>
              </view>
              <!-- 推荐位 -->
              <mc-featured :linkUrl="recommendData.ResUrl" :customStyle="'padding: 20rpx 0 10rpx;'" :imgUrl="recommendData.Photo"></mc-featured>
              <view class="bottom-btn">
                <view class="btn-list">
                  <view class="btn font28" @click="backcancel">再积一笔</view>
                  <view class="btn btn2" @click="seerecord">查看申请记录</view>
                </view>
              </view>
            </view>
            <!-- 提交失败 -->
            <view class="bottom" :style="' display: ' + bottomStyle" v-if="status == 101">
              <view class="fail-center">
                <view class="fail-img w128"><image mode="widthFix" src="/@sources_res/mobile/css/1.0.0/images/handlefail-v3.png"></image></view>
                <view class="fail-text2 pd5">您的请求提交失败</view>
                <view class="fail-text-d pd138">
                  <view class="fail-text1">{{ submitSuccessTips }}</view>
                </view>
              </view>
              <view class="bottom-btn">
                <view class="btn-list">
                  <view class="btn font28" @click="seerecord">去查看申请记录</view>
                  <view class="btn btn2" @click="backcancel">返回自助积分页面</view>
                </view>
              </view>
            </view>
            <!-- 重复提交 -->
            <view class="bottom" :style="'display: ' + bottomStyle" v-if="status == 102">
              <view class="title"><text v-if="bottom == 0">识别结果</text></view>
              <view class="f1" style="color: #f56c6c"
                ><text v-if="bottom == 0">{{ resultTips }}</text></view
              >
              <view class="b-content mtb50">
                <view class="list">消费商户：{{ receiptRes.d.shopname }}</view>
                <view class="list">消费金额：￥{{ receiptRes.d.money }}</view>
                <view class="list">消费时间：{{ receiptRes.d.shopdate }}</view>
              </view>
              <view class="bottom-btn">
                <view class="btn-list">
                  <view class="btn font28" @click="resultTipPop">识别结果有误</view>
                  <view class="btn btn2" @click="backcancel">好的</view>
                </view>
              </view>
            </view>
          </view>
        </view>
        <view class="btnList" v-if="status == 2">
          <view class="btn btn1" @click="takePhotoAgain">重新拍摄</view>
          <view class="btn" @click="usePhoto">确认使用</view>
        </view>
        <!-- 上传、识别时候 -->
        <view class="discern" v-if="status == 3">
          <view class="loading">
            <view class="img">
              <view class="yuan" style="animation-delay: 0s"></view>
              <view class="yuan" style="animation-delay: 0.8s"></view>
            </view>
            <view class="d-f1">{{ statusStr }}</view>
          </view>
          <view class="bottom" @click="catchDiscern">取消</view>
          <view class="dot-list">
            <view v-for="(item, index) in dotList" :key="index" class="dot" :style="'animation-delay: ' + item.delay + 's; left: ' + item.x + 'rpx; top: ' + item.y + 'rpx'"></view>
          </view>
        </view>
      </view>
    </view>
    <view class="pop" v-if="authPop && isShow">
      <view class="bg"></view>
      <view class="pop-content" :style="authPop ? 'bottom: 0' : ''">
        <view class="pop-title">提示</view>
        <view class="pop-content-text">AI拍照{{ jifen }}功能需要使用您的摄像头，用来获取小票图片。如需继续使用，请您开启授权！</view>
        <view class="pop-btn-list">
          <view class="pop-btn" @click="canceltake">暂不开启</view>
          <view class="pop-btn pop-camera-btn2" @click="authset">去开启</view>
        </view>
      </view>
    </view>
    <view class="tipmask" v-if="isTipPopShow"></view>
    <view class="tippop" v-if="isTipPopShow">
      <view class="dialog">
        <view class="title">{{ tipPopTitle }}</view>
        <scroll-view scroll-y="true" class="con">
          <text>{{ tipPopCon }}</text>
          <view class="mbox-y" v-if="isShopRulePIC">
            <view class="mbox-y-i" v-for="(item, index) in ShopTicketGuideList" :key="index">
              <image class="_img" v-if="item.Thumbnail" :src="item.Thumbnail" mode="widthFix" />
              <view class="mbox-y-i-tips" v-if="item.Thumbnail && item.ShopTicketGuideRemark">
                {{ item.ShopTicketGuideRemark }}
              </view>
            </view>
          </view>
        </scroll-view>
        <view class="btn-list">
          <view class="btn" v-if="!isRule" @click="humanreview">提交人工审核</view>
          <view class="btn btn2" v-if="isRule" style="width: 100%" @click="closepop">确定</view>
          <view class="btn btn2" v-else @click="takePhotoAgain">重拍一张</view>
        </view>
      </view>
      <image class="icon-close" v-if="!isRule" src="/@sources_i1/sp_mall/6fmfq697-1d68-4ebe-a063-8d40a39a97db.png" @click="closepop"></image>
    </view>
    <view class="shop-list" v-if="isShowShopList">
      <view :style="'height: ' + statusBarHeight + 'px'"></view>
      <view class="header" style="height: 44px">
        <view class="left">
          <text class="uiconfont uicon-arrow back" @click="closeShopList"></text>
          <text class="uiconfont uicon-home home" @click="backToHome"></text>
        </view>
        <view class="title">选择商户</view>
      </view>
      <view style="padding: 15rpx 32rpx">
        <view class="search" id="search" @click="searchTap">
          <view class="Sicon-glass iconimg"></view>
          <input class="input" @input="onKeyInput" @blur="onKeyBlur" :focus="focus" placeholder="请输入商户名搜索" />
        </view>
        <scroll-view scroll-y :style="'height: ' + height + 'px'">
          <block v-for="(item, index) in searchList" :key="index">
            <view class="shop-box" @click="shopSelect" :data-index="index">
              <view>
                <view :class="'shop-name ' + item.state">{{ item.Name }}</view>
                <view :class="'shop-tip ' + item.state" v-if="item.tips">{{ item.tips }}</view>
              </view>
              <view :class="'shop-type ' + item.state">{{ item.SubCommercialTypeName }}</view>
            </view>
            <view class="line"></view>
          </block>
        </scroll-view>
      </view>
    </view>
    <canvas id="canvasId" :style="{ width: canvasWidth + 'px', height: canvasHeight + 'px', visibility: 'hidden' }"></canvas>
  </view>
</template>

<script>
  export default {
    data() {
      return {
      canvasWidth: 750,
      canvasHeight: 1000,
        isShow: false,
        photo: true,
        discern: false,
        url: '',
        bottom: -750,
        status: 1,
        top: '',
        receiptRes: {
          m: 0,
          d: '',
        },
        imagedata: {},
        resultTips: '',
        timecountDown: 5,
        timeInterval: '',
        chooseimage: '',
        seaMoreTips: '↑点击图片查看详情',
        submitSuccessTips: '',
        cancelStatus: false,
        authPop: false,
        aiMainBGColor: '',
        dotList: [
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
        ],
        statusArray: {
          status4: [201, 202],
          status5: [203],
          status6: [204],
          status7: [212, 216, 217, 218, 222, 223, 224, 226, 227, 228, 230, 231, 240, 241, 242],
        },
        // eslint-disable-next-line max-len
        tipConDefault: `您可以调整拍摄环境或角度重拍一张（请保持小票平整、光线充足、背景干净，并确保小票无遮挡、阴影或涂改；拍摄内容需包含完整店铺信息、消费时间、消费金额及消费单号；如果小票过长，可折叠商品明细部分）。

    您也可以继续提交这张小票，我们将安排人工进行审核。`,
        tipPopCon: '',
        tipPopTitle: '抱歉未能准确识别您的小票',
        isTipPopShow: false,
        isRule: false,
        isPrevSelectShop: false,
        selecedShop: false,
        isShowShopList: false,
        isSupplementVoucherPic: false,
        voucherPic: '',
        statusBarHeight: this.$store.getters.systemInfo.statusBarHeight,
        homeUrl: this.$store.getters.homePageUrl,
        searchList: [],
        shopData: {},
        scanType: 0,
        bottomStyle: '',
        maxh: '850',
        minh: '100',
        focus: true,
        statusStr: '正在上传...',
        recommendData: {
          Photo: '',
          ResUrl: '',
        },
        supplementVoucherGuide: '',
        voucherPicUrl: false,
        jifen: '',
        isVoucherPic: false,
        height: '',
        subTxt: '',
        isShopRulePIC: false,
        ShopTicketGuideList: [],
        isShowShopItem: false,
      }
    },
    props: {
      ScanType: {
        type: Number,
        default: 0,
      },
      isOpenCamera: {
        default: false,
      },
      imageMessage: {
        default: null,
      },
    },
    watch: {
      ScanType(val) {
        this.scanType = val
      },
      isOpenCamera(val) {
        if (val) {
          this.$emit('changeShow', false)
          this.afterChooseImage(this.imageMessage)
        }
      },
    },
    options: {
      addGlobalClass: true,
    },

    mounted() {
      if (!this.token) return
      this.getMallRule()
      this.getrecommend()
      this.top = this.$store.getters.systemInfo.statusBarHeight + 54 + 'px'
      this.jifen = this.$store.getters.ext.jifen
    },

    methods: {
      setShow() {
        this.isShow = true
      },
      takePhotoAgain() {
        this.takealum()
      },

      takePhoto() {
        const ctx = uni.createCameraContext()
        ctx.takePhoto({
          quality: 'high',
          success: (res) => {
            this.url = res.tempImagePath
            this.status = 2
            this.chooseimage = [res.tempImagePath]
            this.cancelStatus = false
            this.timecountDown = 5
          },
        })
      },

      async voucherPicUpdate() {
        const self = this
        this.$common.chooseImage({
          count: 1,
          sizeType: ['original'],
          sourceType: ['camera', 'album'],
          success: async (res) => {
            const tempFiles = res.tempFiles
            // #ifdef H5
            self.voucherPicUrl = tempFiles[0].path
            const _file = await self.$common.compressImg(tempFiles[0], { size: 2 })
            self.setImgData([_file], true)
            // #endif
            // #ifndef H5
            self.compressImage(tempFiles, true)
            // #endif
          },
          fail: function (res) {
            // if (res.errMsg.search('fail cancel') == -1) {
            //   self.$common.showToast('图片选取失败 ：' + res.errMsg)
            // }
          },
        })
      },
      async afterChooseImage(res) {
        if (!res) return
        this.$emit('changeShow', false)
        this.aiMainBGColor = '#000'
        this.statusStr = '正在上传...'
        this.changeStatus(3, -750)
        const tempFiles = res.tempFiles
        // #ifdef H5
        const _file = await this.$common.compressImg(tempFiles[0], { size: 2 })
        this.chooseimage = [tempFiles[0].path]
        this.url = tempFiles[0].path
        this.cancelStatus = false
        this.timecountDown = 5
        this.setImgData([_file])
        // #endif
        // #ifndef H5
        this.compressImage(tempFiles)
        // #endif
      },
      //相册选取
      takealum() {
        const self = this
        self.url = ''
        self.status = 1
        self.isTipPopShow = false
        self.seaMoreTips = self.isSupplementVoucherPic ? '添加补充信息' : self.isPrevSelectShop ? '选择商户' : self.seaMoreTips
        this.$common.chooseImage({
          count: 1,
          sizeType: ['original'],
          sourceType: ['camera', 'album'],
          success(res) {
            self.afterChooseImage(res)
          },
          fail() {
            self.aiMainBGColor = ''
            self.backcancel()
            self.isShow = false
            self.$emit('changeShow', false)
          },
          complete() {
            self.$emit('changeShow', false)
          },
        })
      },

      compressImage(arrPath, isVoucherPic) {
        const self = this
        let qlt = 80
        let path = null
        arrPath.forEach((item, index, array) => {
          path = item.path
          
          if (item.size <= 1024*500) {
            qlt = 100
          } else if (item.size <= 1024*1024*1) {
            qlt = 80
          } else if (item.size <= 1024*1024*2) {
            qlt = 50
          } else if (item.size <= 1024*1024*3) {
            qlt = 40
          } else if (item.size <= 1024*1024*5) {
            qlt = 30
          } else {
            qlt = 20
          }
          // #ifndef H5
          uni.compressImage({
            src: path,
            // 图片路径
            quality: qlt,
            // 压缩质量
            success(res) {
              var tempFilePath = res.tempFilePath

              if (isVoucherPic) {
                self.voucherPicUrl = tempFilePath
                self.setImgData(tempFilePath.split(','), isVoucherPic)
                return
              }

              self.chooseimage = tempFilePath.split(',')
              self.url = tempFilePath
              self.cancelStatus = false
              self.timecountDown = 5
              self.setImgData(tempFilePath.split(','))
            },
            fail() {
              self.backcancel()
            },
          })
          // #endif
        })
      },
      //用户授权失败弹出提示框
      autherror() {
        this.authPop = true
        this.status = 10
      },
      //权限设置开启
      authset() {
        const self = this
        self.isShow = false
        uni.openSetting({
          success(res) {
            self.isShow = true
            self.authPop = false

            if (res.authSetting['scope.camera']) {
              self.url = ''
              self.status = 1
            } else {
              self.canceltake()
              self.url = ''
              self.status = 1
            }
          },
          fail() {
            self.isShow = true
            self.authPop = false
          },
        })
      },
      usePhoto() {
        const _this = this
        self.$common.throttle(function () {
          _this.statusStr = '正在上传...'
          _this.changeStatus(3, -750)
          _this.setImgData([this.url])
        })
      },
      //设置图片值
      setImgData(arr, isVoucherPic) {
        const self = this
        console.log(arr[0])
        self.$common.imgFilePathToBase64(
          {
            canvasId: 'canvasId',
            path: arr[0],
            success: (result) => {
              if (result) {
                const fileName = `camera_${Date.now()}.jpg`
                self.$common.uploadBase64(fileName, self.$common.img_folder, result, {
                  successCallback: function (res) {
                    if (isVoucherPic) {
                      self.setData({
                        voucherPic: res,
                      })
                      // console.log(JSON.stringify(self.voucherPic))
                      return
                    }

                    self.setData({
                      imagedata: res,
                    })

                    if (self.isPrevSelectShop || self.isSupplementVoucherPic) {
                      self.changeStatus(99, 0)
                    } else {
                      self.isUploadUserInfo(res)
                    }
                  },
                  errorCallback: function (res) {
                    // console.log(res)
                    self.$common.showToast('图片上传失败请重试')
                    self.backcancel()
                  },
                })
              }
            },
            fail: () => {
              // base64转换失败回调
            },
          },
          self
        )
      },
      // 图象识别接口
      async isUploadUserInfo(res1) {
        const self = this
        const res = await self.$axios({
          url: 'api/receiptdiscern/receiptdiscernV2/receiptdiscernV2',
          data: {
            MallID: self.$store.getters.mid,
            ImageUrl: res1.filePath,
          },
        })
        if (res) {
          uni.hideLoading()
          // console.log('返回结果', res)

          if (self.$common.isNullOrEmpty(res)) {
            self.changeStatus(-1, 0)
            self.setData({
              resultTips: '您可以继续提交这张小票，我们将安排人工进行审核，或者您也可以重拍一张试试。感谢您的理解！',
            })
          } else {
            if (self.cancelStatus) {
              self.takePhotoAgain()
            } else {
              var data = res.d //201，202,203,204,205   对应 产品的r1 到r5 成功是203
              // eslint-disable-next-line max-len
              //识别状态1：结果准确可提交，2：金额过大，3:超过可积分时间，4：识别失败,5:超过商场单日识别上限，6：超过用户单日识别上限,7:商场不支持自动识别,8:商户不参与积分，9：小票不参与积分，10：小票模板配置不存在

              const statusArray = self.statusArray

              if (statusArray.status4.indexOf(res.m) > -1) {
                self.changeStatus(4, 0)
              } else if (statusArray.status5.indexOf(res.m) > -1) {
                self.changeStatus(5, 0)
                self.timedCount()
              } else if (statusArray.status6.indexOf(res.m) > -1) {
                self.changeStatus(6, 0)
              } else if (statusArray.status7.indexOf(res.m) > -1) {
                self.changeStatus(7, 0)
              }

              if (!self.$common.isNullOrEmpty(data) && !self.$common.isNullOrEmpty(data.OcrDataList)) {
                for (var i in data.OcrDataList) {
                  var item = data.OcrDataList[i]

                  if (item.Key == 'shop') {
                    data.shopname = item.Value
                    data.shopid = item.RefID
                  }

                  if (item.Key == 'money') {
                    data.money = item.Value
                  }

                  if (item.Key == 'date') {
                    data.shopdate = self.$common.dateFormat(item.Value, 'yyyy年MM月dd日 HH:mm:ss')
                  }
                }
              }

              res.d = data
              self.setData({
                receiptRes: res,
                resultTips: res.e,
              })
            }
          }
        }
      },
      backcancel: function () {
        const self = this
        this.setData({
          aiMainBGColor: '',
          isShow: false,
          url: '',
          selecedShop: false,
          searchList: [],
          shopData: {},
          bottomStyle: '',
          voucherPic: '',
          isVoucherPic: false,
          voucherPicUrl: '',
          maxh: '850',
          minh: '100',
          seaMoreTips: self.isSupplementVoucherPic ? '添加补充信息' : self.isPrevSelectShop ? '选择商户' : self.seaMoreTips,
        })
        this.changeStatus(1, -750)
      },
      //取消拍照
      canceltake: function () {
        this.setData({
          isShow: false,
        })
      },

      //识别时候取消
      catchDiscern() {
        this.setData({
          cancelStatus: true,
        })
        this.changeStatus(1, -750)
      },

      changeStatus: function (status, bottom) {
        this.setData({
          status: status,
          bottom: bottom,
        })
      },
      //倒计时
      timedCount: function () {
        var self = this
        var timesInterval = setInterval(function () {
          var times = self.timecountDown

          if (times == 0) {
            clearInterval(timesInterval)
            return false
          } else {
            times = times - 1
          }

          self.setData({
            timecountDown: times,
          })
        }, 1000)
      },
      //获取商场推荐位
      async getrecommend() {
        var self = this
        const res = await self.$axios({
          url: 'api/content/Recommend/GetRecommend',
          data: {
            MallID: self.$store.getters.mid,
            ModuleID: 6,
            RefID: '',
            SubModuleID: 62,
          },
        })
        if (res != null && res.d != null) {
          var imgUrl = self.$common.formatImgUrl(res.d.Photo)
          res.d.Photo = imgUrl
          self.recommendData = res.d
        }
      },
      async humanreview() {
        const self = this
        self.$common.throttle(
          (async function () {
            self.setData({
              isTipPopShow: false,
            })
            var imageUrl = self.imagedata.filePath
            var checkcode = ''

            if (!self.$common.isNullOrEmpty(self.receiptRes) && !self.$common.isNullOrEmpty(self.receiptRes.d) && !self.$common.isNullOrEmpty(self.receiptRes.d.CheckCode)) {
              checkcode = self.receiptRes.d.CheckCode
            }

            uni.showLoading({
              title: '',
              mask: true,
            })
            const postData = {
              MallID: self.$store.getters.mid,
              CheckCode: checkcode,
              IsInvoiceAutomaticPass: false,
              PosTicketPhotoList: [imageUrl],
            }
            if (self.isSupplementVoucherPic) {
              postData.PosTicketPhotoList.push(self.voucherPic.filePath)
              postData.PosTicketPhoto = self.voucherPic.filePath
            }
            const res = await self.$axios({
              url: 'api/user/user/RegisterPosTicketAutoV2',
              data: postData,
            })
            uni.hideLoading()
            if (res.m == 1) {
              self.setData({
                submitSuccessTips: '我们将尽快为您完成' + self.$store.getters.ext.jifen + '审核，请保留您的小票直至确认' + self.$store.getters.ext.jifen + '成功！',
              })
              self.changeStatus(100, 0)
            } else {
              if (self.$common.isNullOrEmpty(res)) {
                self.$common.showToast('系统超时')
              } else {
                self.setData({
                  submitSuccessTips: res.e,
                })
                self.changeStatus(101, 0)
              }
            }
          })()
        )
      },
      //查看申请记录
      seerecord: function () {
        this.$common.goRoutePage({
          url: 'v/user/applyrecord/index',
        })
      },

      // },
      //查看更多
      seeMore(e) {
        if (this.status == 99) {
          return
        }

        const self = this
        var type = e.currentTarget.dataset.btntype
        var bottom = self.bottom == 0 ? -652 : type == 1 ? self.bottom : 0 // bottom == -652 && self.data.status == 6 ? bottom = -640 :'';
        // bottom == -652 && self.data.status == 4 ? bottom = -600 :'';

        var seemoretips = bottom == 0 ? '↑点击图片查看详情' : '↓点击查看识别结果'
        self.setData({
          seaMoreTips: seemoretips,
          bottomStyle: bottom != 0 ? 'none' : 'block',
          maxh: bottom != 0 ? '200' : this.recommendData.Photo ? '850' : '700',
          minh: bottom != 0 ? '100' : this.recommendData.Photo ? '850' : '700',
        })
        this.changeStatus(this.status, bottom)
      },
      async submitAIresult() {
        const self = this
        self.$common.throttle(
          (async function () {
            uni.showLoading({
              title: '',
              mask: true,
            })
            var imageUrl = self.imagedata.filePath
            const postData = {
              MallID: self.$store.getters.mid,
              CheckCode: self.receiptRes.d.CheckCode,
              IsInvoiceAutomaticPass: true,
              PosTicketPhotoList: [imageUrl],
            }

            if (self.isSupplementVoucherPic) {
              postData.PosTicketPhotoList.push(self.voucherPic.filePath)
              postData.PosTicketPhoto = self.voucherPic.filePath
            }
            const res = await self.$axios({
              url: 'api/user/user/RegisterPosTicketAutoV2',
              data: postData,
            })
            uni.hideLoading()
            if (res.m == 1) {
              self.setData({
                submitSuccessTips: '系统将自动为您完成消费' + self.$store.getters.ext.jifen + '！请保留您的小票直至确认' + self.$store.getters.ext.jifen + '成功！',
              })
              self.changeStatus(100, 0)
            } else {
              if (self.$common.isNullOrEmpty(res)) {
                self.$common.showToast('系统超时')
              } else {
                if (res.m == 3 || res.m == 8) {
                  self.setData({
                    resultTips: res.m == 3 ? '抱歉，系统检测到您的这张小票已成功提交，无需再次提交。感谢您的理解！' : '抱歉，系统检测到您的这笔订单已经被其他用户使用，无法再次提交。感谢您的理解！',
                  })
                  self.changeStatus(102, 0)
                } else {
                  self.setData({
                    submitSuccessTips: res.e,
                  })
                  self.changeStatus(101, 0)
                }
              }
            }
          })()
        )
      },
      async getShopRule(item) {
        const self = this
        self.$common.throttle(
          (async function () {
            uni.showLoading({
              title: '',
              mask: true,
            })
            let shopId
            let shopName

            if (item.ID && item.Name) {
              shopId = item.ID
              shopName = item.Name
            } else if (self.status == 99 && self.selecedShop) {
              shopId = self.shopData.ID
              shopName = self.shopData.Name
            } else {
              shopId = self.receiptRes.d.shopid
              shopName = self.receiptRes.d.shopname
            }
            const res = await self.$axios({
              url: 'api/user/user/GetRVShopRuleConfig',
              data: {
                MallID: self.$store.getters.mid,
                ShopID: shopId,
              },
            })
            uni.hideLoading()
            if (res.m == 1) {
              let rule = '暂无配置'

              if (res.d && !self.$common.isNullOrEmpty(res.d.BonusRuleGuideDefinition)) {
                rule = res.d.BonusRuleGuideDefinition
              }

              self.setData({
                isTipPopShow: true,
                isRule: true,
                tipPopCon: rule,
                isShopRulePIC: true,
                tipPopTitle: `${shopName} ${self.$store.getters.ext.jifen}规则指引`,
                ShopTicketGuideList: res.d.ShopTicketGuideList
                  ? res.d.ShopTicketGuideList.map((m) => {
                      if (m.Thumbnail) {
                        m.Thumbnail = self.$common.formatImgUrl(m.Thumbnail, null, null, 3, 100, '_row')
                      }
                      return m
                    })
                  : [],
              })
            } else {
              if (self.$common.isNullOrEmpty(res)) {
                self.$common.showToast('系统超时')
              } else {
                self.$common.showToast(res.e)
              }
            }
          })()
        )
      },
      async getMallRule() {
        const self = this
        self.$common.throttle(async () => {
          const res = await self.$axios({
            url: 'api/user/user/GetRVMallRuleConfig',
            data: {
              MallID: self.$store.getters.mid,
            },
          })
          if (res.m === 1) {
            if (res.d) {
              self.setData({
                isPrevSelectShop: res.d.IsPrevSelectShop,
                seaMoreTips: res.d.IsSupplementVoucherPic ? '添加补充信息' : res.d.IsPrevSelectShop ? '选择商户' : self.seaMoreTips,
                isSupplementVoucherPic: res.d.IsSupplementVoucherPic,
                supplementVoucherGuide: res.d.SupplementVoucherGuide,
              })
            }

            self.$emit('MallRule', {
              detail: {
                res: res,
              },
            })
          } else {
            uni.hideLoading()

            if (self.$common.isNullOrEmpty(res)) {
              self.$common.showToast('系统超时')
            } else {
              self.$common.showToast(res.e)
            }
          }
        })()
      },
      searchTap: function () {
        this.setData({
          focus: true,
        })
      },
      closepop: function () {
        this.setData({
          isTipPopShow: false,
          isShopRulePIC: false,
        })
      },
      resultTipPop: function () {
        this.setData({
          isTipPopShow: true,
          isRule: false,
          tipPopCon: this.tipConDefault,
          tipPopTitle: '抱歉未能准确识别您的小票',
        })
      },
      closeShopList: function () {
        this.setData({
          isShowShopList: false,
          isShowShopItem: false,
        })
      },
      backToHome: function () {
        this.$common.goHomePage()
      },
      showShopList: function () {
        this.setData({
          isShowShopList: true,
        })
        this.getShopList()
      },
      onKeyInput: function (e) {
        const value = e.detail.value
        this.getShopList(value)
      },
      onKeyBlur: function (e) {
        this.setData({
          focus: false,
        })
      },
      async getShopList(shopname) {
        const self = this
        const res = await self.$axios({
          url: 'api/user/user/GetReceiptShopList',
          data: {
            MallID: self.$store.getters.mid,
            ShopName: shopname,
          },
        })
        if (res.m == 1) {
          for (var i in res.d) {
            switch (res.d[i].ReceiptShopBonusType) {
              case 1:
                res.d[i].state = ''
                break

              case 2:
                res.d[i].state = ''
                res.d[i].tips = '该商户需人工审核' + self.$store.getters.ext.jifen
                break

              case 3:
                res.d[i].state = ''
                res.d[i].tips = '该商户需人工审核' + self.$store.getters.ext.jifen
                break

              case 4:
                res.d[i].state = 'disabled'
                res.d[i].tips = '该商户需服务台' + self.$store.getters.ext.jifen
                break

              case 5:
                res.d[i].state = 'disabled'
                res.d[i].tips = '该商户需扫码' + self.$store.getters.ext.jifen
                break

              case 6:
                res.d[i].state = 'disabled'
                res.d[i].tips = '该商户不参与拍照' + self.$store.getters.ext.jifen
                break

              default:
                res.d[i].state = 'disabled'
            }
          }

          uni
            .createSelectorQuery()
            .in(self)
            .select('#search')
            .boundingClientRect()
            .exec((res) => {
              if (res[0] == null) return
              const searchH = res[0].height
              const height = uni.getSystemInfoSync().windowHeight - searchH - self.statusBarHeight - 60
              self.setData({
                height: height,
              })
            })
          self.setData({
            searchList: res.d,
          })
        } else {
          if (self.$common.isNullOrEmpty(res)) {
            self.$common.showToast('系统超时')
          } else {
            self.$common.showToast(res.e)
          }
        }
      },
      shopSelect: function (e) {
        const index = e.currentTarget.dataset.index
        if (this.isShowShopItem) {
          this.getShopRule(this.searchList[index])
          return
        }
        const type = this.searchList[index].ReceiptShopBonusType

        if (type == 1 || type == 2 || type == 3) {
          let subTxt = '提交人工审核'

          if (type == 1) {
            subTxt = '提交自动审核'
          }

          this.setData({
            shopData: this.searchList[index],
            isShowShopList: false,
            selecedShop: true,
            searchList: [],
            subTxt: subTxt,
          })
        }
      },
      //选完商户后的提交
      async submit() {
        const self = this
        if (this.isSupplementVoucherPic && !this.voucherPicUrl) {
          return
        }

        if (!this.isPrevSelectShop) {
          this.setData({
            statusStr: '正在识别...',
          })
          this.changeStatus(3, -750)
          this.isUploadUserInfo(this.imagedata)
          return
        }

        if (!this.selecedShop) {
          return
        }

        if (this.shopData.ReceiptShopBonusType == 1) {
          this.setData({
            seaMoreTips: '↑点击图片查看详情',
            statusStr: '正在识别...',
          })
          this.changeStatus(3, -750)
          this.isUploadUserInfo(this.imagedata)
        } else {
          uni.showLoading({
            title: '',
            mask: true,
          })
          var imageUrl = this.imagedata.filePath
          var bonusImgList = []
          bonusImgList.push(imageUrl)

          if (this.isSupplementVoucherPic) {
            bonusImgList.push(this.voucherPic.filePath)
          }
          const res = await self.$axios({
            url: 'api/user/user/RegisterPosTicket',
            data: {
              MallID: self.$store.getters.mid,
              PosTicketPhotoList: bonusImgList,
              ShopID: this.shopData.ID,
              ShopName: this.shopData.Name,
            },
          })
          uni.hideLoading()
          if (res.m == 1) {
            const url = `v/user/selfintegralok/index?scanType=${self.scanType}`
            self.$common.goRoutePage({ url, routeType: 'replace' })
          } else {
            if (res.m == 403) {
              const localurl = 'v/user/selfintegral/index'
              var url = 'v/user/obc/index?redirectUrl=' + encodeURIComponent(localurl)
              self.$common.goRoutePage({ url, routeType: 'replace' })
            } else {
              self.$common.showToast(self.$common.errMsg(res.e))
            }
          }
        }
      },
      setData(obj) {
        const arr = Object.keys(obj)
        if (!arr.length) return
        arr.forEach((f) => {
          this[f] = obj[f]
        })
      },
      showShopListNoShop() {
        this.setData({
          isShowShopList: true,
          isShowShopItem: true,
        })
        this.getShopList()
      },
    },
  }
</script>

<style lang="scss" scoped>
  @import './mc-camera.scss';
</style>
