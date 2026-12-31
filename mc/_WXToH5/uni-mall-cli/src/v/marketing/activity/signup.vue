<template>
  <view>
    <!--views/activity/joininfor/index.wxml-->
    <mc-head title="信息确认"></mc-head>
    <view class="bodyClass joininfor" :style="'padding-top:' + navigationBarHeight + 'px'">
      <view class="record-item">
        <view class="record-item-m">
          <image :src="activityInfo.Photo"></image>
          <view class="record-item-m-r">
            <view class="record-item-tit">{{ activityInfo.PromotionName }}</view>
            <view class="record-item-sectit" v-if="!isMulti">{{ activityInfo.times }}</view>
            <view class="record-item-point">
              <text :style="'display:' + freeOrScore + ';'">{{ freeOrScoreDec }}</text
              >{{ scoreUnit == 'block' ? scoreUnitDec : '' }} <text :style="'display:' + price + ';'">{{ priceDec }}</text
              >{{ priceUnit == 'block' ? '元' : '' }}
            </view>
          </view>
        </view>
      </view>
      <view class="joininfor-box" v-if="sessionList && sessionList.length > 0">
        <view class="infotit">活动明细</view>
        <template v-for="(item, index) in sessionList">
          <view class="session-item" :data-idx="index" :key="index" v-if="index < 3 || showMore">
            <view class="sestit"
              >场次{{ index + 1 }}<text>{{ item.name }}</text></view
            >
            <view :class="'sestime-lay ' + (index == sessionList.length - 1 ? 'nonborder' : '')">
              <view>
                <view class="sestime">场次时间：{{ item.sessionTime }}</view>
                <view class="sestime">入场时间：{{ item.enterTime }}</view>
              </view>
              <view class="sesnum">{{ item.Count }}人次</view>
            </view>
          </view>
        </template>
        <view class="session-more" v-if="sessionList.length > 3 && !showMore" @tap="showMoreTap">
          <text>查看更多({{ sessionList.length - 3 }})</text>
        </view>
      </view>
      <view v-if="realList && realList.length > 0" class="infotit">填写实名认证信息</view>
      <template v-for="(item, index) in realList" :data-idx="index">
        <view class="informain" :key="index">
          <view class="sessiontit" v-if="item.timeStr">{{ item.timeStr }}</view>
          <view class="join-item">
            <view class="join-item-label"
              >{{ item.RealNameKey }}
              <text>*</text>
            </view>
            <view class="join-item-box">
              <input placeholder-class="phcolor" :data-index="index" @input="bindNameInput" placeholder="请输入真实姓名(必填)" />
            </view>
          </view>
          <view class="join-item">
            <view class="join-item-label"
              >{{ item.IDCardKey }}
              <text>*</text>
            </view>
            <view class="join-item-box">
              <input placeholder-class="phcolor" :data-index="index" @input="bindIDCardInput" placeholder="请输入身份证号码(必填)" />
            </view>
          </view>
        </view>
      </template>
      <view v-if="signInfoList && signInfoList.length > 0" class="infotit">填写报名信息</view>
      <template v-for="(item, index) in signInfoList" :data-idx="index">
        <view class="informain" :key="index" v-if="item.Type != 2 && item.Type != 5 && item.Type != 14">
          <template v-if="item.Type == 1">
            <!--Type=1表示input-->
            <view class="join-item">
              <view class="join-item-label"
                >{{ item.Desc }}
                <text v-if="item.IsMust">*</text>
              </view>
              <view class="join-item-box">
                <input placeholder-class="phcolor" @input="bindKeyInput" :data-id="item.ID" :placeholder="item.PlaceHolder || item.Desc + '' + (item.IsMust ? '(必填)' : '')" />
              </view>
            </view>
          </template>
          <template v-else-if="item.Type == 4">
            <!--Type=4表示radiobutton-->
            <view class="join-item">
              <view class="join-item-label"
                >{{ item.Desc }}
                <text v-if="item.IsMust">*</text>
              </view>
              <view class="join-item-radio clearfix">
                <view v-for="(item, index2) in item.OptionsRelationsCModel" :key="index2" :class="'join-item-radio-item ' + item.ischecked" :data-id="item.modID" :data-index="index2" @tap="checkedRadio">{{ item.Name }}</view>
              </view>
            </view>
          </template>
          <template v-else-if="item.Type == 6">
            <!--Type=6表示日期-->
            <view class="join-item">
              <view class="join-item-label"
                >{{ item.Desc }}
                <text v-if="item.IsMust">*</text>
              </view>
              <view class="join-item-box sanjiao">
                <picker mode="date" :value="item.date" :data-id="item.ID" @change="bindDateChange">
                  <view>
                    <view class="colorccc" v-if="!item.date">{{ item.PlaceHolder || item.Desc }}{{ item.IsMust ? '(必填)' : '' }}</view>
                    <view class="picker">
                      {{ item.date ? item.date : '' }}
                    </view>
                  </view>
                </picker>
              </view>
            </view>
          </template>
          <template v-else-if="item.Type == 9">
            <!--Type=9表示数字格式-->
            <view class="join-item">
              <view class="join-item-label"
                >{{ item.Desc }}
                <text v-if="item.IsMust">*</text>
              </view>
              <view class="join-item-box">
                <input placeholder-class="phcolor" type="number" @input="bindNumberInput" :data-id="item.ID" :placeholder="item.PlaceHolder || item.Desc + '' + (item.IsMust ? '(必填)' : '')" />
              </view>
            </view>
          </template>
          <template v-else-if="item.Type == 7">
            <!--Type=7表示下拉框-->
            <view class="join-item">
              <view class="join-item-label"
                >{{ item.Desc }}
                <text v-if="item.IsMust">*</text>
              </view>
              <view class="join-item-box sanjiao">
                <picker @change="bindDropDownChange" :data-id="item.ID" mode="selector" :value="item.index" range-key="Name" :range="item.OptionsRelationsCModel">
                  <view>
                    <view class="colorccc" v-if="item.index == null">{{ item.PlaceHolder || item.Desc }}{{ item.IsMust ? '(必填)' : '' }}</view>
                    <view class="picker">
                      {{ item.index != null && item.OptionsRelationsCModel[item.index].Name ? item.OptionsRelationsCModel[item.index].Name : '' }}
                    </view>
                  </view>
                </picker>
              </view>
            </view>
          </template>
          <template v-else-if="item.Type == 8">
            <!--Type=8表示联动下拉框(省市区)-->
            <view class="join-item">
              <view class="join-item-label"
                >{{ item.Desc }}
                <text v-if="item.IsMust">*</text>
              </view>
              <view class="join-item-box sanjiao">
                <view :data-id="item.ID" @tap="openAreaPicker">
                  <view class="colorccc" v-if="!item.location">{{ item.PlaceHolder || item.Desc }}{{ item.IsMust ? '(必填)' : '' }}</view>
                  <view class="picker">
                    {{ item.location ? item.location : '' }}
                  </view>
                </view>
              </view>
            </view>
          </template>
          <template v-else-if="item.Type == 10">
            <!--Type=10表示图片上传-->
            <view class="join-item">
              <view class="join-item-label"
                >{{ item.Desc }}
                <text v-if="item.IsMust">*</text>
              </view>
              <view class="join-item-box join-item-uploadbox">
                <view class="fileupload clearfix">
                  <view class="showimg fl" v-for="(imgItem, imgIndex) in item.imgUrls" :key="imgIndex" @tap="previewImg" :data-index="imgIndex" :data-list="item.imgUrls">
                    <image :src="imgItem.base64"></image>
                    <text :data-id="item.ID" :data-url="imgItem.url" @tap.stop="clearimg">x</text>
                  </view>
                  <view class="img fl" @tap="uploadimg" :data-id="item.ID" v-if="!item.imgUrls || (item.imgUrls && item.imgUrls.length < 5)">
                    <text class="uiconfont uicon-shangchuantupian"></text>
                    <text class="placeholder fl">{{ item.PlaceHolder || item.Desc }}{{ item.IsMust ? '(必填)' : '' }}</text>
                  </view>
                  <!-- <view class="reselect fr" @tap="uploadimg" :data-id="item.ID" v-if="item.imgsrc">重新选择 ></view> -->
                </view>
              </view>
            </view>
          </template>

          <template v-else-if="item.Type == 17">
            <view class="join-item">
              <view class="join-item-label"
                >{{ item.Desc }}
                <text v-if="item.IsMust">*</text>
              </view>
              <view class="join-item-box join-item-uploadbox">
                <view class="fileupload clearfix">
                  <view class="showimg fl" v-if="item.videoUrl">
                    <video  
                      :show-play-btn="false"
                      :show-fullscreen-btn="false"
                      :show-background-playback-button="false"
                      :show-center-play-btn="false"
                      :controls="false"
                      @tap='playVideo' 
                      :id="`myVideo-${item.videoUrl}`"
                      :data-url="item.videoUrl"
                      :src="item.videoUrl"></video>
                    <!-- <text :data-id="item.ID" @tap="clearimg">x</text> -->
                    <text class="uiconfont uicon-close1" :data-id="item.ID" @tap="clearVideo"></text>
                  </view>
                  <view class="img fl" @tap="uploadVideo" :data-id="item.ID" v-if="!item.videoUrl">
                    <text class="uiconfont uicon-shangchuanshipin"></text>
                    <text class="placeholder fl" v-if="!item.videoUrl">{{ item.PlaceHolder || item.Desc }}{{ item.IsMust ? '(必填)' : '' }}</text>
                    <!-- <view class="reselect fr" @tap="uploadimg" :data-id="item.ID" v-if="item.imgsrc">重新选择 ></view> -->
                  </view>
                </view>
              </view>
            </view>
          </template>
        </view>
        <!--Type=2多行文本-->
        <template v-if="item.Type == 2">
          <view class="hobbyitem" :key="index">
            <view class="hobbyitem-label"
              >{{ item.Desc }}
              <text v-if="item.IsMust">*</text>
            </view>
            <view class="hobbyitem-box">
              <textarea placeholder-class="phcolor" @input="bindTextareaInput" :data-id="item.ID" :placeholder="item.PlaceHolder || item.Desc + '' + (item.IsMust ? '(必填)' : '')"></textarea>
            </view>
          </view>
        </template>
        <template v-else-if="item.Type == 5">
          <!--Type=5表示多选框-->
          <view class="hobbyitem" :key="index">
            <view class="hobbyitem-label"
              >{{ item.Desc }}
              <text v-if="item.IsMust">*</text>
            </view>
            <view class="hobbyitem-box">
              <text v-for="(item, index2) in item.OptionsRelationsCModel" :key="index2" :class="item.ischecked" @tap="multiSelect" :data-id="item.modID" :data-index="index2">{{ item.Name }}</text>
            </view>
          </view>
        </template>
        <template v-else-if="item.Type == 14">
          <!--Type=14CheckBox-->
          <view class="hobbyitem" :key="index">
            <view class="hobbyitem-label"
              >{{ item.Desc }}
              <text v-if="item.IsMust">*</text>
            </view>
            <view class="hobbyitem-box">
              <view v-for="(item, index2) in item.OptionsRelationsCModel" :key="index2" class="hobbyCheckbox" @tap="checkBox" :data-id="item.modID" :data-index="index2">
                <view :class="'hobbyCheckbox-label ' + item.ischecked"></view>
                <text>{{ item.Name }}</text>
              </view>
            </view>
          </view>
        </template>
      </template>
    </view>
    <mc-discount
      v-if="price == 'block'"
      id="discountModal"
      ref="discountModal"
      :dType="-1"
      :mallID="$store.getters.mid"
      :busiType="3"
      :extraData="extraData"
      :refreshData="refreshData"
      @RefreshEvent="discountRefresh"
    ></mc-discount>
    <view class="discinfo" v-if="discountList.length > 0">
      <view>
        <view class="txtsum">小计</view>
        <view class="txtsum mar">优惠券优惠</view>
        <view class="txtsum">合计</view>
      </view>
      <view>
        <view class="txtsum r">{{ scoreUnit == 'block' ? freeOrScoreDec + scoreUnitDec : '' }}{{ activityInfo.PayAmount }}元</view>
        <view class="txtsum r mar">-￥{{ discountAmount }}</view>
        <view class="txtsum r">{{ scoreUnit == 'block' ? freeOrScoreDec + scoreUnitDec : '' }}{{ priceDec }}元</view>
      </view>
    </view>
    <view class="flm-footer">
      <view class="flm-footer-signup">
        <button :class="'acct-btn font16 ' + signUpStyle" @tap="submitSignUp">{{ signUpDec }}</button>
        <view class="flm-footer-points">
          <text class="flm-footer-points-num" :style="'display:' + freeOrScore + ';'">{{ freeOrScoreDec }}</text>
          <text :style="'display:' + scoreUnit + ';'">{{ scoreUnitDec }}</text>
          <text class="flm-footer-points-num" :style="'display:' + price + ';'">{{ priceDec }}</text>
          <text :style="'display:' + priceUnit + ';'">元</text>
        </view>
      </view>
    </view>
    <mc-modal ref="showDiscountMcModal">
      <view class="result">
        <view class="infoendMain">
          <view class="infoend-top">
            <!--失败时加infoend-fail-->
            <view class="infoend-top-img"></view>
            <text class="infoend-statu">{{ signUpTitle }}</text>
            <text class="f_color999 font14">{{ signUpResult }}</text>
          </view>
        </view>
      </view>
    </mc-modal>
    <view class="areaPicker">
      <mc-area-picker
        @cancelAreaPicker="closeAreaPicker"
        :defaultValue="areaDefaultValue"
        :isHidden="hiddenAreaPicker"
        :loadData="loadAreaData"
        @confirmAreaPicker="selecteAddress"
        @touchmove.stop.prevent="preventTouchMove"
      ></mc-area-picker>
    </view>
    <!--mc-poppay组件-->
    <mc-poppay @closeCB="closepay" ref="popPay"></mc-poppay>
    <!-- 输入验证码 -->
    <mc-modal ref="showVerifyMcModal" @confirm="confirm">
      <div class="verify-title">输入验证码</div>
      <div class="verify-inner">
        <input type="text" v-model="inputVerifyText" placeholder="右侧验证符" auto-focus />
        <image @tap="refreshCaptch" :src="codeImage" mode="widthFix"></image>
      </div>
    </mc-modal>
    <canvas id="canvasId" class="canvasview" :style="{ width: canvasWidth + 'px', height: canvasHeight + 'px' }"></canvas>

    <MediaPreviewer :mediaList="mediaList" :visible="showMediaPreview" @close="showMediaPreview = false" />
  </view>
</template>

<script>
  import MediaPreviewer from './components/MediaPreviewer.vue'
  const site = require('./site.js')
  // views/activity/joininfor/index.js
  export default {
    components: { MediaPreviewer },
    data() {
      return {
        promotionID: -1,
        sessionID: -1,
        signInfoList: [],
        isMultiSession: false,
        freeOrScore: '',
        freeOrScoreDec: '免费参与',
        scoreUnit: 'none',
        scoreUnitDec: '积分+ ',
        price: 'none',
        priceDec: '',
        priceUnit: 'none',
        extraData: {},
        refreshData: {},
        discountList: [],
        discountAmount: 0,
        sessionList: [],
        showMore: false,
        signUpDec: '立即报名',
        signUpStyle: '',
        signUpTitle: '提交成功',
        isMulti: false, //是否多场次
        activityInfo: {
          Photo: '',
          PromotionName: '',
          times: '',
        },
        ID: '',
        signUpResult: '',
        customdata: '',
        hiddenmodalput: false,
        jifen: '',
        isAudit: '',
        isWriteRI: '',
        payType: '',
        promotionStartTime: '',
        signUpDetail: '',
        btnStartStyle: '',
        hiddenAreaPicker: true,
        areaPickerID: 0,
        areaDefaultValue: '',
        loadAreaData: false,
        canvasWidth: '', //绘制canvas的默认宽度
        canvasHeight: '', //绘制canvas的默认高度
        realList: [], //实名认证list
        inputVerifyText: '', //验证码输入框内容
        codeImage: '', //验证码图片
        showVideoUrl: '',
        showMediaPreview: false,
        mediaList: []
      }
    },

    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.options = this.$Route.query
      this.promotionID = this.options.id || -1
      this.isMulti = this.options.isMulti || false
      this.sessionID = this.options.sessionid || ''
      this.isWriteRI = this.options.isWriteRI || ''
      this.isAudit = this.options.isAudit || ''
      this.jifen = this.$store.getters.ext.jifen
      this.scoreUnitDec = this.$store.getters.ext.jifen + '+ '
      this.getActivityInfoConfirm()

      if (this.isWriteRI == 'true') {
        this.getSignUpInfo()
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},
    methods: {
      // 获取
        
      //取消按钮
      cancel: function () {
        this.hiddenmodalput = true
      },
      //确认
      confirm: function () {
        this.hiddenmodalput = true
      },

      //弹框
      poparch() {
        this.hiddenmodalput = false
      },

      //选中的地址
      selecteAddress(areaPicker) {
        //this.initAddr = areaPicker.address
        this.hiddenAreaPicker = true
        const signInfoList = this.signInfoList

        if (signInfoList.length <= 0) {
          return
        }

        for (var i in signInfoList) {
          switch (signInfoList[i].Type) {
            case 8:
              if (this.areaPickerID == signInfoList[i].ID) {
                const selected = areaPicker.detail.selected
                signInfoList[i].location = selected[0].name + ',' + selected[1].name + ',' + selected[2].name
                signInfoList[i].codes = selected[0].code + ',' + selected[1].code + ',' + selected[2].code
                signInfoList[i].defaultCodes = areaPicker.detail.codes
              }
          }
        }
        this.signInfoList = signInfoList
        this.$forceUpdate()
      },
      closeAreaPicker() {
        this.hiddenAreaPicker = true
      },
      openAreaPicker(e) {
        this.areaPickerID = e.currentTarget.dataset.id
        const signInfoList = this.signInfoList
        if (signInfoList.length <= 0) {
          this.hiddenAreaPicker = false
          return
        }
        for (var i in signInfoList) {
          switch (signInfoList[i].Type) {
            case 8:
              if (this.areaPickerID == signInfoList[i].ID) {
                this.areaDefaultValue = signInfoList[i].defaultCodes
              }
          }
        }
        this.hiddenAreaPicker = false
      },

      async refreshCaptch() {
        const res = await this.$axios({ url: `api/hui/Common/RefreshVCode`, data: { MallID: this.$store.getters.mid } })
        console.log('res', res);
        this.codeImage = res.d?.CodeImage
        this._imageKeyword = res.d?.ImageKeyword
      },
      discountRefresh(e) {
        const discountAmount = e.detail.data.Amount / 100
        const result = this.$refs.discountModal.getRightsModelList()
        const discountList = result.list
        let priceDec = this.activityInfo.PayAmount
        priceDec = priceDec - discountAmount < 0 ? 0 : (priceDec - discountAmount).toFixed(2)
        this.discountAmount = discountAmount
        this.discountList = discountList
        this.priceDec = priceDec
      },
      showMoreTap() {
        this.showMore = true
      },

      async getActivityInfoConfirm() {
        const promotionID = this.promotionID
        const sessionID = this.sessionID
        let activityInfo = this.activityInfo
        let promotionStartTime = this.promotionStartTime
        let freeOrScore = this.freeOrScore
        let freeOrScoreDec = this.freeOrScoreDec
        let scoreUnit = this.scoreUnit
        let price = this.price
        let priceUnit = this.priceUnit
        let payType = this.payType
        let priceDec = this.priceDec
        let scoreUnitDec = this.scoreUnitDec
        const isMulti = this.isMulti
        const postData = {
          MallID: this.$store.getters.mid,
          PromotionID: promotionID,
          Version: 1,
        }

        if (isMulti) {
          postData.ChoiseSessionList = this.$common.getCookie(site.Cookie_ActivitySessionList)
        } else {
          postData.SessionID = sessionID
        }

        const that = this
        const res = await this.$axios({ url: `api/hui/Activity/ActivityInfoConfirm`, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          activityInfo = res.d
          promotionStartTime = res.d.StartTime
          payType = res.d.PayType
          var weekDay = ['周日', '周一', '周二', '周三', '周四', '周五', '周六']
          var sessionDate = that.$common.dateFormat(res.d.SessionStartTime, 'yyyy-MM-dd')
          var week = new Date(Date.parse(sessionDate.replace(/-/g, '/')))
          var w = weekDay[week.getDay()]
          sessionDate = that.$common.dateFormat(res.d.SessionStartTime, 'yyyy年MM月dd日')
          var sessionStartTime = that.$common.dateFormat(res.d.SessionStartTime, 'HH:mm')
          var sessionEndTime = that.$common.dateFormat(res.d.SessionEndTime, 'HH:mm')
          activityInfo.Photo = that.$common.formatImgUrl(activityInfo.Photo, 160, 160, 1, 100, '_raw')
          activityInfo.times = sessionDate + ' ' + w + ' ' + sessionStartTime + '-' + sessionEndTime
          const sessionType = res.d.SessionType

          if (sessionType == 3) {
            const start = that.$common.dateFormat(res.d.SessionStartTime, 'yyyy-MM-dd HH:mm')
            const end = that.$common.dateFormat(res.d.SessionEndTime, 'yyyy-MM-dd HH:mm')
            activityInfo.times = start + ' 至 ' + end
          }

          const _bonus = res.d.DeductionBonus
          const _price = res.d.PayAmount

          if (payType == 0) {
            freeOrScoreDec = '免费参与'
          } else if (payType == 1) {
            //积分支付
            freeOrScoreDec = _bonus
            scoreUnit = 'block'
            scoreUnitDec = that.jifen
          } else if (payType == 2) {
            //金额支付
            freeOrScore = 'none'
            price = 'block'
            priceUnit = 'block'
            priceDec = _price
          } else if (payType == 3) {
            //混合支付
            scoreUnit = 'block'
            price = 'block'
            priceUnit = 'block'
            freeOrScoreDec = _bonus
            priceDec = _price
          }

          const tempE = { PromotionID: res.d.PromotionID }
          that.extraData = {
            MallID: that.$store.getters.mid,
            NeedPayAmount: _price * 100,
            canUse: true,
            ExtendFields: JSON.stringify(tempE),
            mType: 0,
            timetip: new Date().valueOf(),
          }

          let realList = []
          const realNameList = activityInfo.RealNameList
          const sessionComfirmList = activityInfo.SessionComfirmList
          if (realNameList && realNameList.length > 0) {
            let num = 0
            realNameList.forEach((element) => {
              num++
              if (sessionComfirmList && sessionComfirmList.length > 0) {
                sessionComfirmList.forEach((element2) => {
                  const date = that.$common.dateFormat(element2.SessionStartTime, 'yyyy/MM/dd')
                  const weekStr = weekDay[new Date(Date.parse(date)).getDay()]
                  const timeStr = `人次${realNameList.length > 1 ? num : ''}：${that.$common.dateFormat(element2.SessionStartTime, 'yyyy年MM月dd日')} ${weekStr} ${that.$common.dateFormat(
                    element2.SessionStartTime,
                    'HH:mm'
                  )} - ${that.$common.dateFormat(element2.SessionEndTime, 'HH:mm')}`
                  if (element.SessionID == element2.SessionID) {
                    element.timeStr = timeStr
                  }
                })
              }
            })
            realList = realNameList
          }

          let sessionList = []
          if (this.isMulti && sessionComfirmList && sessionComfirmList.length > 0) {
            sessionList = JSON.parse(this.$common.getCookie(site.Cookie_ActivitySessionList))
            sessionList.forEach((ele) => {
              sessionComfirmList.forEach((element) => {
                if (ele.SessionID == element.SessionID) {
                  ele.sessionTime = `${that.$common.dateFormat(element.SessionStartTime, 'yyyy年MM月dd日 HH:mm')} - ${that.$common.dateFormat(element.SessionEndTime, 'HH:mm')}`
                  ele.enterTime = `${that.$common.dateFormat(element.EnterStartTime, 'yyyy年MM月dd日 HH:mm')} - ${that.$common.dateFormat(element.EnterEndTime, 'HH:mm')}`
                  ele.name = element.Name
                }
              })
            })
          }
          that.sessionList = sessionList
          that.realList = realList
          that.payType = payType
          that.promotionStartTime = promotionStartTime
          that.activityInfo = activityInfo
          that.freeOrScore = freeOrScore
          that.freeOrScoreDec = freeOrScoreDec
          that.scoreUnit = scoreUnit
          that.price = price
          that.priceUnit = priceUnit
          that.priceDec = priceDec
          that.scoreUnitDec = scoreUnitDec
        } else {
          uni.showModal({
            content: res.e,
            success: function (res) {
              if (res.confirm) {
                //这里是点击了确定以后
                const promotion = `v/marketing/promotion/index?t=1`
                that.$common.goRoutePage({ url: promotion })
              }
            },
          })
        }
      },
      async getSignUpInfo() {
        let signInfoList = this.signInfoList
        const promotionID = this.promotionID
        const that = this
        const postData = {
          MallID: this.$store.getters.mid,
          PromotionID: promotionID,
        }
        const res = await this.$axios({ url: `api/hui/Activity/GetSignUpInfo`, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          signInfoList = res.d.SignInfoList

          for (var i in signInfoList) {
            const type = signInfoList[i].Type
            if (type == 4 || type == 5 || type == 14) {
              const modID = signInfoList[i].ID

              for (var n in signInfoList[i].OptionsRelationsCModel) {
                signInfoList[i].OptionsRelationsCModel[n].modID = modID
              }
            }
            if (type == 8) {
              that.loadAreaData = true
            }
          }
          that.signInfoList = signInfoList
        }
      },

      bindKeyInput(e) {
        var id = e.currentTarget.dataset.id
        const signInfoList = this.signInfoList

        if (signInfoList.length <= 0) {
          return
        }

        for (var i in signInfoList) {
          switch (signInfoList[i].Type) {
            case 1:
              if (id == signInfoList[i].ID) {
                signInfoList[i].inputValue = e.detail.value
              }
          }
        }
        this.signInfoList = signInfoList
      },

      bindNameInput(e) {
        var index = e.currentTarget.dataset.index
        if (this.realList.length <= 0) {
          return
        }
        for (var i in this.realList) {
          if (index == i) {
            this.realList[i].inputNameValue = e.detail.value
          }
        }
      },

      bindIDCardInput(e) {
        var index = e.currentTarget.dataset.index
        if (this.realList.length <= 0) {
          return
        }
        for (var i in this.realList) {
          if (index == i) {
            this.realList[i].inputIDCardValue = e.detail.value
          }
        }
      },

      bindNumberInput(e) {
        var id = e.currentTarget.dataset.id
        const signInfoList = this.signInfoList

        if (signInfoList.length <= 0) {
          return
        }

        for (var i in signInfoList) {
          switch (signInfoList[i].Type) {
            case 9:
              if (id == signInfoList[i].ID) {
                signInfoList[i].inputValue = e.detail.value
              }
          }
        }
        this.signInfoList = signInfoList
      },

      bindTextareaInput(e) {
        var id = e.currentTarget.dataset.id
        const signInfoList = this.signInfoList

        if (signInfoList.length <= 0) {
          return
        }

        for (var i in signInfoList) {
          switch (signInfoList[i].Type) {
            case 2:
              if (id == signInfoList[i].ID) {
                signInfoList[i].inputValue = e.detail.value
              }
          }
        }
        this.signInfoList = signInfoList
      },

      bindDropDownChange(e) {
        const signInfoList = this.signInfoList
        var id = e.currentTarget.dataset.id
        if (signInfoList.length <= 0) {
          return
        }

        for (var i in signInfoList) {
          switch (signInfoList[i].Type) {
            case 7:
              if (id == signInfoList[i].ID) {
                signInfoList[i].index = e.detail.value
              }
          }
        }
        this.signInfoList = signInfoList
        this.$forceUpdate()
      },

      bindDateChange(e) {
        const signInfoList = this.signInfoList
        var id = e.currentTarget.dataset.id

        if (signInfoList.length <= 0) {
          return
        }

        for (var i in signInfoList) {
          switch (signInfoList[i].Type) {
            case 6:
              if (id == signInfoList[i].ID) {
                signInfoList[i].date = e.detail.value
              }
          }
        }
        this.signInfoList = signInfoList
        this.$forceUpdate()
      },

      bindRegionChange: function (e) {
        var id = e.currentTarget.dataset.id //console.log(e.detail);

        const signInfoList = this.signInfoList

        if (signInfoList.length <= 0) {
          return
        }

        for (var i in signInfoList) {
          switch (signInfoList[i].Type) {
            case 8:
              if (id == signInfoList[i].ID) {
                signInfoList[i].location = e.detail.value[0] + ',' + e.detail.value[1] + ',' + e.detail.value[2]
                signInfoList[i].codes = e.detail.code[0] + ',' + e.detail.code[1] + ',' + e.detail.code[2]
              }
          }
        }
        this.signInfoList = signInfoList
        this.$forceUpdate()
      },

      multiSelect(e) {
        var index = e.currentTarget.dataset.index
        var id = e.currentTarget.dataset.id
        const signInfoList = this.signInfoList

        if (signInfoList.length <= 0) {
          return
        }

        for (var i in signInfoList) {
          switch (signInfoList[i].Type) {
            case 5:
              if (id == signInfoList[i].ID) {
                if (signInfoList[i].OptionsRelationsCModel[index].ischecked == 'checked') {
                  signInfoList[i].OptionsRelationsCModel[index].ischecked = ''
                } else {
                  signInfoList[i].OptionsRelationsCModel[index].ischecked = 'checked'
                }
              }
          }
        }
        this.signInfoList = signInfoList
        this.$forceUpdate()
      },

      checkBox(e) {
        var index = e.currentTarget.dataset.index
        var id = e.currentTarget.dataset.id
        const signInfoList = this.signInfoList

        if (signInfoList.length <= 0) {
          return
        }

        for (var i in signInfoList) {
          switch (signInfoList[i].Type) {
            case 14:
              if (id == signInfoList[i].ID) {
                if (signInfoList[i].OptionsRelationsCModel[index].ischecked) {
                  signInfoList[i].OptionsRelationsCModel[index].ischecked = ''
                } else {
                  signInfoList[i].OptionsRelationsCModel[index].ischecked = 'checked'
                }
              }
          }
        }
        this.signInfoList = signInfoList
        this.$forceUpdate()
      },

      //radio{
      checkedRadio: function (e) {
        var index = e.currentTarget.dataset.index
        var id = e.currentTarget.dataset.id
        const signInfoList = this.signInfoList

        if (signInfoList.length <= 0) {
          return
        }

        for (var i in signInfoList) {
          switch (signInfoList[i].Type) {
            case 4:
              if (id == signInfoList[i].ID) {
                for (var n in signInfoList[i].OptionsRelationsCModel) {
                  if (index == n) {
                    signInfoList[i].OptionsRelationsCModel[n].ischecked = 'selecked'
                  } else {
                    signInfoList[i].OptionsRelationsCModel[n].ischecked = ''
                  }
                }
              }
          }
        }
        this.signInfoList = signInfoList
        this.$forceUpdate()
      },

      uploadimg(e) {
        var that = this
        const signInfoList = this.signInfoList
        var id = e.currentTarget.dataset.id

        if (signInfoList.length <= 0) {
          return
        }

        for (var i in signInfoList) {
          switch (signInfoList[i].Type) {
            case 10:
              if (id == signInfoList[i].ID) {
                if ( !signInfoList[i].imgUrls ) {
                  signInfoList[i].imgUrls = []
                }
                this.$common.chooseImage({
                  count: 5 - signInfoList[i].imgUrls?.length || 0,
                  sizeType: ['compressed'],
                  sourceType: ['album', 'camera'],
                  success: async (res) => {
                    
                    const needCompress = true // 微信环境是否开启压缩
                    for (let j = 0; j < res.tempFiles.length; j++) {
                      const tempFilesItem = res.tempFiles[j]
                      const imgUploadFilePath = await this.$common.getUploadImgFilePath(tempFilesItem, needCompress)
                      try {
                        const resFile = await this.$common.getUploadImageData(
                          {
                            canvasId: 'canvasId',
                            path: imgUploadFilePath,
                          },
                          this
                        )

                        const _imgSrc = tempFilesItem.path
                        const _imgUrl = 'sp_mall/' + resFile.filePath

                        signInfoList[i].imgsrc = _imgSrc
                        signInfoList[i].imgUrl = _imgUrl
                        
                        signInfoList[i].imgUrls.push({
                          url: _imgUrl,
                          base64: _imgSrc
                        })

                        that.signInfoList = signInfoList
                        that.$forceUpdate()
                      } catch (e) {
                        console.error(e)
                      }
                    }
                  },
                })
                return
              }
          }
        }
      },

      uploadVideo(e) {
        var that = this
        let signInfoList = this.signInfoList
        var id = e.currentTarget.dataset.id
        if (signInfoList.length <= 0) {
          return
        }

        for (var i in signInfoList) {
          switch (signInfoList[i].Type) {
            case 17:
              if (id == signInfoList[i].ID) {
                if( process.env.UNI_PLATFORM === 'h5' ) {
                  const input = document.createElement('input');
                  
                  input.type = 'file';
                  input.accept = 'video/*'; // 只接受视频文件
                  input.onchange = async (e) => {
                    const file = e.target.files[0];
                    
                    if (!file) {
                      uni.showToast({ title: '未选择视频', icon: 'none' });
                      return;
                    }
                    
                    // 验证文件大小（可选）
                    const maxSize = 20 * 1024 * 1024; // 50MB
                    if (file.size > maxSize) {
                      uni.showToast({ title: '视频不能超过20MB', icon: 'none' });
                      return;
                    }
                    this.videoFile = file;

                    const uploadRes = await this.uploadFile()
                    
                    this.signInfoList[i].videoUrl = uploadRes?.fullPath

                    uni.hideLoading()
                    this.$forceUpdate()
                  }

                  // 触发文件选择
                  input.click()
                  return
                }


                
                uni.chooseVideo({
                  count: 1,
                  // sizeType: ['original', 'compressed'],
                  sourceType: ['album', 'camera'],
                  mediaType: ['video'],
                  success: async (res) => {
                    const fileInfo = res.tempFile
                    // 可上传大小20M以内的视频
                    if ( fileInfo.type !== 'video/mp4' ) {
                      this.$common.showToast('视频文件仅支持mp4格式')
                      return
                    }
                    
                    if (fileInfo.size > 20 * 1024 * 1024) {
                      this.$common.showToast('视频大小不能超过20M')
                      return
                    }
                    console.log('fileInfo', fileInfo);
                    
                    if ( fileInfo ) {
                      const uploadRes = await this.uploadFile(res)
                      this.signInfoList[i].videoUrl = uploadRes?.fullPath
                    }
                  },
                })
                return
              }
          }
        }
      },

      clearimg(e) {
        const that = this
        const signInfoList = this.signInfoList
        const { id, url } = e.currentTarget.dataset

        if (signInfoList.length <= 0) {
          return
        }

        for (var i in signInfoList) {
          switch (signInfoList[i].Type) {
            case 10:
              if (id == signInfoList[i].ID) {
                // signInfoList[i].imgsrc = ''
                // signInfoList[i].imgUrl = ''
                signInfoList[i].imgUrls = signInfoList[i].imgUrls.filter(v => v.url !== url)
                
                that.signInfoList = signInfoList
                that.$forceUpdate()
                return
              }
          }
        }
      },

      clearVideo(e) {
        let that = this
        let signInfoList = this.signInfoList
        // var id = e.currentTarget.dataset.id
        const { id } = e.currentTarget.dataset
        console.log('id', id);
        
        if (signInfoList.length <= 0) {
          return
        }
        for (var i in signInfoList) {
          switch (signInfoList[i].Type) {
            case 17:
              if (id == signInfoList[i].ID) {
                // signInfoList[i].imgsrc = ''`
                // ;(signInfoList[i].imgUrl = ''),`
                signInfoList[i].videoUrl = ''

                // that.setData({
                //   signInfoList: signInfoList,
                // })

                this.signInfoList = signInfoList
                this.$forceUpdate()
                return
              }
          }
        }
      },

      playVideo(e) {
        const { url } = e.currentTarget.dataset
        // 获取 video 上下文
        // const videoContext = wx.createVideoContext(`myVideo-${url}`)

        // if ( videoContext ) {
        //   videoContext.play()
        // }

        console.log('url', url);
        
        this.showVideoUrl = url
        this.showMediaPreview = true
        this.mediaList = [{ type: 'video', url }]

        // uni.previewMedia({
        //   sources: [ { url, type: 'video' } ]
        // })
      },

      previewImg(e) {
        const { index, list } = e.currentTarget.dataset
        
        uni.previewImage({
          urls: list.map(v => v.base64),
          current: index
        })
      },

      uploadFile(data) {
        
        return new Promise((resolve, reject) => {
          // 由于浏览器的安全策略: 浏览器限制了对本地文件系统的直接访问, 所以这里要对h5环境进行特殊处理
          
          if( process.env.UNI_PLATFORM === 'h5' ) {
            if (!this.videoFile) return;
            uni.showLoading({ title: '上传中...' });
            const formData = new FormData();
            formData.append('file', this.videoFile); // 与后端参数名一致
            formData.append('folder', 'sp_mall');
            formData.append('authType', 3);
            this.$axios({
              url: 'https://upload3-t.mallcoo.cn/',
              method: 'POST',
              data: formData,
              header: {
                'content-type': 'multipart/form-data', // 必须设置为多部分表单
                accept: '*/*',
                Token: this.$store.getters.token,
                SSOCookie: 'ec051478-0f40-41fb-8377-6c013baba427',
              },
            }).then(res => {
              resolve(res)
            })

            return
          }

          uni.uploadFile({
            url: `https://upload3-t.mallcoo.cn/`,
            filePath: data.tempFilePath,
            name: 'file',
            formData: {
              folder: 'sp_mall',
              authType: 3,
            },
            header: {
              'content-type': 'multipart/form-data', // 必须设置为多部分表单
              accept: '*/*',
              SSOCookie: 'ec051478-0f40-41fb-8377-6c013baba427',
            },
            success: res => {
              let data = JSON.parse(res.data)
              if (data.code == 1) {
                resolve(data)
              } else {
                reject(data)
              }
            },
            fail(err) {
              reject(err)
            },
          })
        })
      },

      async submitSignUp() {
        const { query } = this.$Route
        const isWriteRI = this.isWriteRI
        const payType = this.payType
        const isAudit = this.isAudit
        const realNameList = this.getRealString()

        const { activityInfo } = this
        console.log('activityInfo.isShowAntiBrushing', activityInfo)
        if (query.showBrushing && !this.inputVerifyText) {
          await this.refreshCaptch()
          this.$showModal({
            name: 'showVerifyMcModal',
            cancelAutoClose: true,
            confirmAutoClose: false,
            success: (res) => {
              if (res.confirm) {
                if (!this.inputVerifyText) {
                  uni.showToast({
                    title: '请输入验证码',
                    icon: 'none',
                  })
                  return
                }
                this.$refs.showVerifyMcModal.hideModal()
                this.submitSignUp()
              }
            },
          })
          return
        }

        if (!realNameList) {
          return false
        }
       

        var signInfo = this.getReturnString()
        const that = this

        if (isWriteRI == 'true' && !this.$common.isNullOrEmpty(signInfo) && !signInfo) {
          return false
        }

        this.signUpDec = '提交中...'
        this.signUpStyle = 'disabled'
        var url = 'api/hui/Activity/SignUp'

        const isMulti = this.isMulti
        const postData = {
          MallID: this.$store.getters.mid,
          PromotionID: this.promotionID,
          PromotionName: this.activityInfo.PromotionName,
          PromotionStartTime: this.promotionStartTime,
        }

        if (this.inputVerifyText) {
          postData.ImageKeyword = this._imageKeyword
          postData.InputCode = this.inputVerifyText
        }

        if (this.discountList.length > 0) {
          postData.RightsList = this.discountList
        }

        if (isMulti) {
          postData.ChoiseSessionList = this.$common.getCookie(site.Cookie_ActivitySessionList)
        } else {
          postData.SessionID = this.sessionID
        }
        if (this.realList.length > 0) {
          postData.RealNameList = realNameList
        }
        if (isWriteRI == 'true') {
          postData.SignUpInfo = signInfo
          url = 'api/hui/Activity/ActivitySignUpWithSignInfo'
        }

        const res = await this.$axios({ url: url, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (res.d.SignResult) {
            // common.goRoutePage(signUpResult);
            let isShowDiscountMcComfirm = true
            let signUpResult = ''
            let signUpTitle = '提交成功'

            if (payType == 0) {
              //无积分无金额
              if (isAudit == 'true') {
                //需要审核
                signUpResult = '请耐心等待审核结果'
              } else {
                //无需审核
                signUpTitle = '报名成功'
                signUpResult = '已成功报名，请留意入场时间以免错过精彩活动'
              }
            } else if (payType == 1) {
              //积分支付
              if (isAudit == 'true') {
                //需要审核
                signUpResult = '请耐心等待审核结果，若未审核成功，系统将自动退还已支付的' + that.jifen
              } else {
                //无需审核
                signUpTitle = '报名成功'
                signUpResult = '已成功报名，请留意入场时间以免错过精彩活动'
              }
            } else if (payType == 2 || payType == 3) {
              //金额支付 混合支付
              if (!res.d.IsNeedPayAmount) {
                //无需实付（积分支付）
                if (isAudit == 'true') {
                  //需要审核
                  signUpResult = payType == 2 ? '已成功报名，请留意入场时间以免错过精彩活动' : '请耐心等待审核结果，若未审核成功，系统将自动退还已支付的' + that.jifen
                } else {
                  //无需审核
                  signUpTitle = '报名成功'
                  signUpResult = '已成功报名，请留意入场时间以免错过精彩活动'
                }
              } else {
                const parUrl = res.d.PayUrl
                isShowDiscountMcComfirm = false
                const id = that.getQueryString(parUrl, 'id')
                that.$refs.popPay.accquireOrderInfo(id)
              }
            }

            const signUpDetail = `v/marketing/activity/record/detail?id=${that.promotionID}&oid=${res.d.OrderID}&sessionid=${res.d.SessionID}`
            that.signUpTitle = signUpTitle
            that.signUpDetail = signUpDetail
            that.signUpResult = signUpResult
            if (isShowDiscountMcComfirm) {
              that.$showModal({
                name: 'showDiscountMcModal',
                cancelText: '返回列表首页',
                confirmText: '查看报名详情',
                success: (res) => {
                  if (res.confirm) {
                    that.checkDetail()
                  } else if (res.cancel) {
                    that.backToList()
                  }
                },
              })
            }
          } else {
            that.showFail(res, '提交失败')
          }
        } else if (res.m == 329) {
          uni.showModal({
            content: '您还没有绑定手机号，无法报名此活动。是否去绑定手机号？',
            success: function (res) {
              if (res.confirm) {
                //这里是点击了确定以后
                const redirectUrl = encodeURIComponent(`v/marketing/activity/detail?id=${that.promotionID}`)
                const Bindmobile = `${that.$store.getters.domain}a/user/${that.$store.getters.mid}/bindmobile?redirectUrl=${redirectUrl}`
                that.$common.goRoutePage({ url: Bindmobile })
              }
            },
          })
        } else if (res.m == 403) {
          uni.showModal({
            content: '您还不是会员，无法报名此活动。是否先去开通会员卡？',
            success: function (res) {
              if (res.confirm) {
                //这里是点击了确定以后
                const redirectUrl = encodeURIComponent(`v/marketing/activity/detail?id=${that.promotionID}`)
                const Obc = `v/user/obc/index?redirectUrl=${redirectUrl}`
                that.$common.goRoutePage({ url: Obc })
              }
            },
          })
        } else if (res.m == 332) {
          //验证码失败
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
          that.inputVerifyText = ''
          that.signUpDec = '立即报名'
          that.signUpStyle = ''
        } else {
          that.showFail(res)
        }
      },
      getRealString: function () {
        const realList = this.realList
        const list = []
        for (var i in realList) {
          if (!realList[i].inputNameValue) {
            this.$common.showToast('请输入姓名')
            return false
          }
          if (!realList[i].inputIDCardValue) {
            this.$common.showToast('请输入身份证号')
            return false
          }
          if (!this.$common.checkIDCard(realList[i].inputIDCardValue)) {
            this.$common.showToast('您输入的身份证无效，请重新输入有效证件')
            return false
          }
          list.push({
            SessionID: realList[i].SessionID,
            RealNameValue: realList[i].inputNameValue,
            IDCardValue: realList[i].inputIDCardValue,
          })
        }
        return JSON.stringify(list)
      },
      getQueryString: function (parUrl, name) {
        var reg = new RegExp('(^|&)' + name + '=([^&]*)(&|$)', 'i')
        var num = parUrl.indexOf('?')
        parUrl = parUrl.substr(num + 1).match(reg)
        if (parUrl != null) return unescape(parUrl[2])
        return null
      },
      closepay: function () {
        const signUpDetail = this.signUpDetail

        if (!this.$common.isNullOrEmpty(signUpDetail)) {
          this.$common.goRoutePage({ url: signUpDetail })
        }
      },
      checkDetail: function () {
        const signUpDetail = this.signUpDetail

        if (!this.$common.isNullOrEmpty(signUpDetail)) {
          this.$common.goRoutePage({ url: signUpDetail })
        }
      },
      backToList: function () {
        var pages = getCurrentPages() //当前页面栈

        let index = 0

        for (var i in pages) {
          if (pages[i].route == 'v/marketing/promotion/index') {
            index = i
          }
        }

        if (index != 0) {
          const number = pages.length - index - 1
          uni.navigateBack({
            delta: number,
          })
        } else {
          const list = `v/marketing/promotion/index?t=1`
          this.$common.goRoutePage({ url: list, routeType: 'replace' })
        }
      },
      showFail: function (res, message) {
        if (message) {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: message,
          })
        } else {
          if (res.m == 505) {
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: '所有剩余场次您均已报名参与',
            })
          } else if (res.m == 508) {
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: '太火爆了，所有场次均已报满',
            })
          } else if (res.m == 520) {
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: '来晚了一步，所有场次报名时间已结束',
            })
          } else if (res.m == 523) {
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: '您的' + this.jifen + '不足，无法报名',
            })
          } else {
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
          }
        }
        this.signUpDec = '提交失败'
        this.btnStartStyle = 'disabled'
      },
      getReturnString: function () {
        const signInfoList = this.signInfoList
        const settings = []

        if (signInfoList.length <= 0) {
          return
        }
        for (var i in signInfoList) {
          if (signInfoList[i].IsMust) {
            const type = signInfoList[i].Type

            if (type == 1 || type == 2 || type == 9) {
              const inputValue = signInfoList[i].inputValue

              if (this.$common.isNullOrEmpty(inputValue)) {
                uni.showToast({
                  icon: 'none',
                  duration: 2000,
                  title: '请输入' + signInfoList[i].Desc,
                })
                return false
              }

              if (!(signInfoList[i].MaxLength == 0 && signInfoList[i].MinLength == 0)) {
                if (inputValue.length < signInfoList[i].MinLength || inputValue.length > signInfoList[i].MaxLength) {
                  uni.showToast({
                    icon: 'none',
                    duration: 2000,
                    title: `请输入${signInfoList[i].Desc}的指定长度为${signInfoList[i].MinLength}至${signInfoList[i].MaxLength}`,
                  })
                  return false
                }
              }
            } else if (type == 4 || type == 5 || type == 14) {
              let isHaveChecked = false

              for (var n in signInfoList[i].OptionsRelationsCModel) {
                if (!this.$common.isNullOrEmpty(signInfoList[i].OptionsRelationsCModel[n].ischecked)) {
                  isHaveChecked = true
                }
              }

              if (!isHaveChecked) {
                uni.showToast({
                  icon: 'none',
                  duration: 2000,
                  title: '请选择' + signInfoList[i].Desc,
                })
                return false
              }
            } else if (type == 6) {
              const date = signInfoList[i].date

              if (this.$common.isNullOrEmpty(date)) {
                uni.showToast({
                  icon: 'none',
                  duration: 2000,
                  title: '请选择' + signInfoList[i].Desc,
                })
                return false
              }
            } else if (type == 8) {
              const location = signInfoList[i].location

              if (this.$common.isNullOrEmpty(location)) {
                uni.showToast({
                  icon: 'none',
                  duration: 2000,
                  title: '请选择' + signInfoList[i].Desc,
                })
                return false
              }
            } else if (type == 7) {
              const index = signInfoList[i].index

              if (this.$common.isNullOrEmpty(index)) {
                uni.showToast({
                  icon: 'none',
                  duration: 2000,
                  title: '请选择' + signInfoList[i].Desc,
                })
                return false
              }
            } else if (type == 10) {
              // const imgsrc = signInfoList[i].imgsrc

              let imgsrc = signInfoList[i].imgUrls?.length
              if (this.$common.isNullOrEmpty(imgsrc)) {
                uni.showToast({
                  icon: 'none',
                  duration: 2000,
                  title: '请选择' + signInfoList[i].Desc,
                })
                return false
              }
            } else if ( type == 17 ) {
              let videoUrl = signInfoList[i].videoUrl
              if (this.$common.isNullOrEmpty(videoUrl)) {
                uni.showToast({ icon: 'none', duration: 2000, title: '请选择' + signInfoList[i].Desc })
                return false
              }
            }
          }

          const each = {}
          each.ID = signInfoList[i].ID
          each.Name = signInfoList[i].Name
          each.PromotionSignFieldType = signInfoList[i].PromotionSignFieldType
          each.Desc = signInfoList[i].Desc
          each.Key = this.getKey(signInfoList[i])
          each.Value = this.getValue(signInfoList[i])
          settings.push(each)
        }

        return JSON.stringify(settings)
      },
      getKey: function (field) {
        const type = field.Type

        if (type == 1 || type == 2 || type == 6 || type == 7 || type == 9 || type == 10 || type == 17) {
          return ''
        } else if (type == 4) {
          for (var i in field.OptionsRelationsCModel) {
            if (field.OptionsRelationsCModel[i].ischecked == 'selecked') {
              return field.OptionsRelationsCModel[i].ID
            }
          }
        } else if (type == 5 || type == 14) {
          var arr = []

          for (const i in field.OptionsRelationsCModel) {
            if (field.OptionsRelationsCModel[i].ischecked == 'checked') {
              arr.push(field.OptionsRelationsCModel[i].ID)
            }
          }

          return arr.join()
        } else if (type == 8) {
          return field.codes || ''
        }
      },
      getValue: function (field) {
        const type = field.Type

        if (type == 1 || type == 2 || type == 9) {
          return field.inputValue
        } else if (type == 4) {
          for (var i in field.OptionsRelationsCModel) {
            if (field.OptionsRelationsCModel[i].ischecked == 'selecked') {
              return field.OptionsRelationsCModel[i].Name
            }
          }
        } else if (type == 5 || type == 14) {
          var arr = []

          for (const i in field.OptionsRelationsCModel) {
            if (field.OptionsRelationsCModel[i].ischecked == 'checked') {
              arr.push(field.OptionsRelationsCModel[i].Name)
            }
          }

          return arr.join()
        } else if (type == 6) {
          return field.date || ''
        } else if (type == 7) {
          if (!this.$common.isNullOrEmpty(field.index)) {
            return field.OptionsRelationsCModel[field.index].Name
          } else {
            return ''
          }
        } else if (type == 8) {
          return field.location || ''
        } else if (type == 10) {
          // return field.imgUrl || ''
          return field.imgUrls?.map(v => v.url)?.join(',')
        } else if ( type == 17 ) {
          return field.videoUrl
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  @charset "UTF-8";
  page {
    background: $bg-gray-color;
    /* 报名信息 */
    .joininfor {
      padding-bottom: 220rpx;
      .infotit {
        font-size: 28rpx;
        color: $gray-300;
        letter-spacing: 0;
        line-height: 28rpx;
        font-weight: 400;
        margin: 20rpx 32rpx;
      }
      .informain {
        background: $white;
        padding-bottom: 20rpx;
        .sessiontit {
          width: 100%;
          font-size: 28rpx;
          color: #c8924b;
          background-color: #fff7d6;
          font-weight: 400;
          padding: 16rpx 32rpx;
        }
        .join-item {
          padding: 10rpx 0;
          margin: 0 32rpx;
          border-bottom: 1rpx solid #eee;
          .join-item-label {
            font-size: $h4-font-size;
            margin: 20rpx 0 10rpx;
            color: $gray-300;
            text {
              color: red;
              font-size: 27rpx;
            }
          }
          .join-item-box {
            height: 54rpx;
            position: relative;
            input {
              font-size: $h3-font-size;
              color: $gray-500;
            }
            .phcolor {
              color: $gray-200;
            }
            picker {
              height: 100%;
              font-size: $h3-font-size;
              color: $gray-500;
              .picker {
                height: 54rpx;
                line-height: 54rpx;
                color: $gray-500;
              }
              .colorccc {
                height: 54rpx;
                line-height: 54rpx;
                color: $gray-200;
              }
            }
            view {
              height: 100%;
              font-size: $h3-font-size;
              color: $gray-500;
              .picker {
                height: 54rpx;
                line-height: 54rpx;
                color: $gray-500;
              }
              .colorccc {
                height: 54rpx;
                line-height: 54rpx;
                color: $gray-200;
              }
            }
            &.join-item-uploadbox {
              height: 100rpx;
              margin-top: 20rpx;
              .fileupload {
                .reselect {
                  margin-top: 30rpx;
                  margin-left: 20rpx;
                  font-size: $h4-font-size;
                  color: $gray-200;
                }
                .fileupload-text {
                  margin-top: 30rpx;
                  margin-left: 20rpx;
                  font-size: $h4-font-size;
                  color: $gray-200;
                }
                .img {
                  position: relative;
                  width: 100rpx;
                  height: 100rpx;
                  border: 1rpx solid #eee;
                  border-radius: 2px;
                  padding: 10rpx;
                  background-color: #F2F2F2;
                  border-radius: 12rpx;
                  color: #576B95;
                  text-align: center;

                  .uiconfont {
                    font-size: 48rpx;
                  }

                  .placeholder {
                    display: inline-block;
                    width: 90rpx;
                    text-overflow: ellipsis;
                    overflow: hidden;
                    white-space: nowrap;
                    color: #576B95;
                    font-size: 22rpx;
                  }

                  // &:before {
                  //   position: absolute;
                  //   top: 50%;
                  //   left: 50%;
                  //   display: block;
                  //   margin-top: -12rpx;
                  //   margin-left: -1rpx;
                  //   width: 1rpx;
                  //   height: 24rpx;
                  //   background: $gray-100;
                  //   content: '';
                  // }
                  // &:after {
                  //   position: absolute;
                  //   top: 50%;
                  //   left: 50%;
                  //   display: block;
                  //   margin-top: -1rpx;
                  //   margin-left: -12rpx;
                  //   width: 24rpx;
                  //   height: 1rpx;
                  //   background: $gray-100;
                  //   content: '';
                  // }
                }
              }
              .showimg {
                position: relative;
                margin-right: 10rpx;
                border-radius: 12rpx;
                image, video {
                  width: 100rpx;
                  height: 100rpx;
                }
                // text {
                //   width: 14rpx;
                //   height: 14rpx;
                //   position: absolute;
                //   top: 0;
                //   right: 0;
                // }

                text {
                  position: absolute;
                  top: 10rpx;
                  right: 10rpx;
                  background-color: #e3d9d2;
                  border-radius: 50%;
                  width: 30rpx;
                  height: 30rpx;
                  font-size: 20rpx;
                  color: #606060;
                  font-weight: 600;
                  text-align: center;
                  line-height: 30rpx;
                }
              }
            }
            &.sanjiao:after {
              display: block;
              content: '';
              position: absolute;
              right: 20rpx;
              bottom: 5rpx;
              width: 0;
              height: 0;
              border-width: 12rpx;
              border-style: solid;
              border-color: #ccc #fff #fff #fff;
            }
          }
          .join-item-radio {
            .join-item-radio-item {
              float: left;
              margin: 10rpx 40rpx 10rpx 0;
              font-size: $h3-font-size;
              &:before {
                content: '\e917';
                font-family: 'smcfont';
                padding-right: 10px;
                font-size: 22px;
                vertical-align: middle;
                color: $gray-200;
              }
              &.selecked::before {
                content: '\e91e';
                color: $theme-color;
              }
            }
          }
        }
      }
      .hobbyitem {
        .hobbyitem-label {
          line-height: 60rpx;
          font-size: $h4-font-size;
          color: $gray-300;
          padding: 0 30rpx;
          > text {
            font-size: 27rpx;
            color: red;
          }
        }
        .hobbyitem-box {
          overflow: hidden;
          background: $white;
          padding: 20rpx 20rpx;
          > text {
            display: block;
            float: left;
            padding: 10rpx 20rpx;
            background: $white;
            box-shadow: 0 0 10px 0 rgba(0, 0, 0, 0.1);
            border-radius: 40rpx;
            color: $gray-400;
            margin: 10rpx;
            font-size: $h5-font-size;
            &.checked {
              background: $theme-color;
              color: $white;
              box-shadow: 0 0 10px 0 rgba(0, 0, 0, 0.1);
            }
          }
          .hobbyCheckbox {
            overflow: hidden;
            padding: 0 10rpx;
            margin: 20rpx 0;
            .hobbyCheckbox-label {
              width: 40rpx;
              height: 40rpx;
              border-radius: 20rpx;
              border: 1rpx solid $gray-200;
              float: left;
              &.checked {
                background: $theme-color;
                border: 1rpx solid $theme-color;
                text-align: center;
                line-height: 40rpx;
                &:after {
                  display: block;
                  margin: 5rpx auto 0;
                  content: '';
                  width: 4px;
                  height: 10px;
                  border-color: $white;
                  border-width: 0 2px 2px 0;
                  border-style: solid;
                  transform: rotate(45deg);
                }
              }
            }
            > text {
              font-size: $h4-font-size;
              color: $gray-500;
              margin-left: 30rpx;
              float: left;
              line-height: 40rpx;
            }
          }
          textarea {
            padding: 0 10rpx;
            font-size: $h3-font-size;
            color: $gray-500;
            height: 200rpx;
          }
          .phcolor {
            color: $gray-200;
          }
        }
      }
    }
    .record-item {
      padding: 0 32rpx;
      background: $white;
      margin-bottom: 16rpx;
      .record-item-m {
        overflow: hidden;
        padding: 30rpx 0;
        border-bottom: 1rpx solid $bg-gray-color;
        display: flex;
        align-items: center;
        image {
          width: 160rpx;
          height: 160rpx;
          float: left;
          border-radius: 16rpx;
        }
        .record-item-m-r {
          float: left;
          width: calc(100% - 180rpx);
          height: 140rpx;
          margin-left: 32rpx;
          position: relative;
          .record-item-tit {
            font-size: $h3-font-size;
            color: $gray-500;
            max-width: 420rpx;
            line-height: 44rpx;
            @extend %ellipsis;
          }
          .record-item-sectit {
            color: $gray-500;
            font-size: 24rpx;
            margin: 12rpx 0;
            @extend %ellipsis;
          }
          .record-item-point {
            position: absolute;
            left: 0;
            bottom: 0;
            color: $gray-300;
            display: flex;
            align-items: center;
            text {
              color: $theme-color;
              font-size: $h1-font-size;
              margin-right: 5rpx;
            }
          }
        }
      }
    }
    .flm-footer {
      position: fixed;
      z-index: 22;
      width: 100%;
      background: $white;
      bottom: 0;
      left: 0;
      padding: 0 24rpx;
      padding-bottom: calc(18rpx + var(--safe-bottom));
      border-top: 1rpx solid #e4e4e4;
      .flm-footer-signup {
        width: 100%;
        height: 100%;
        .flm-footer-points {
          display: flex;
          float: right;
          height: 88rpx;
          line-height: 88rpx;
          margin-top: 18rpx;
          margin-right: 20rpx;
          color: $gray-300;
          .flm-footer-points-num {
            color: $theme-color;
            font-size: $h1-font-size;
            vertical-align: center;
          }
        }
        .acct-btn {
          float: right;
          width: 240rpx;
          height: 88rpx;
          line-height: 88rpx;
          margin-top: 18rpx;
          border-radius: 44rpx;
          color: $white;
          background: $btn-bg;
        }
      }
    }
    .result {
      padding: 25rpx 0;
      .infoendMain {
        .infoend-top {
          text-align: center;
          .infoend-top-img {
            width: 128rpx;
            height: 128rpx;
            border-radius: 70rpx;
            background: url('https://res.mallcoo.net/mobile/css/1.0.0/images/handlesuc-v3.png');
            background-size: 100% 100%;
            margin: 0 auto;
            font-size: 100rpx;
          }
          > text {
            display: block;
            text-align: center;
            width: 80%;
            margin: 30rpx auto 0;
          }
          > .infoend-statu {
            font-size: $h3-font-size;
            color: $common-color;
          }
          > .infoend-tips {
            font-size: $h4-font-size;
            margin-top: 20rpx;
            color: $gray-300;
            line-height: 40rpx;
          }
          &.infoend-fail {
            .infoend-top-img {
              background: url('https://res.mallcoo.net/mobile/css/1.0.0/images/handlefail-v3.png');
              background-size: 100% 100%;
            }
            .infoend-statu {
              color: $redtip-color;
            }
          }
        }
      }
    }
    .areaPicker {
      display: block;
      /deep/ .picker-view {
        height: 480rpx !important;
      }
      /deep/ .btn.confirm-btn {
        float: right;
        color: #007aff;
      }
    }
    .verify-title {
      margin: 10px 0;
      text-align: center;
      font-weight: 600;
      font-size: 20px;
    }
    .verify-inner {
      display: flex;
      align-items: center;
      justify-content: center;
      margin: 20px 0;
      text-align: center;

      input {
        display: inline-block;
        margin-top: 10px;
        margin-right: 20px;
        padding-right: 20rpx;
        border-right: 1px $text-lv3 solid;
        text-align: center;
        width: 100px;
      }
      image {
        width: 100px;
        height: 25px;
      }
    }
    .canvasview {
      position: absolute;
      top: -2000px;
      opacity: 0;
    }
  }
  .discinfo {
    background: #fff;
    padding: 40rpx 30rpx;
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin: 20rpx 0;
    .txtsum {
      font-size: 28rpx;
      color: #999;
      &.mar {
        margin: 20rpx 0;
      }
      &.r {
        color: #444;
        text-align: right;
      }
    }
  }
  .joininfor-box {
    background: #fff;
    border-radius: 16rpx;
    padding: 32rpx 0;
    margin-top: 24rpx;
  }
  .session-item {
    padding: 0 32rpx;
    margin-bottom: 24rpx;
    .sestit {
      font-size: 28rpx;
      color: #444;
      line-height: 28rpx;
      font-weight: 500;
      margin-bottom: 12rpx;
      text {
        font-size: 28rpx;
        color: #f5a623;
        font-weight: 500;
        margin-left: 16rpx;
      }
    }
    .sestime-lay {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding-bottom: 24rpx;
      border-bottom: 1rpx solid #ececec;
      &.nonborder {
        border: none;
      }
      .sestime {
        font-size: 24rpx;
        color: #666;
        margin-bottom: 8rpx;
      }
      .sesnum {
        border: 1px solid #ececec;
        border-radius: 8rpx;
        font-size: 22rpx;
        color: #666;
        padding: 5rpx 10rpx;
      }
    }
  }
  .session-more {
    display: flex;
    align-items: center;
    justify-content: center;
    text {
      font-size: 26rpx;
      color: #666;
    }
  }
  .infotit {
    font-size: 28rpx;
    color: #444;
    letter-spacing: 0;
    line-height: 28rpx;
    font-weight: 500;
    margin: 20rpx 32rpx;
  }
</style>
