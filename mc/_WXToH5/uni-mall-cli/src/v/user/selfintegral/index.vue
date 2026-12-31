<template>
  <view class="full-main">
    <canvas id="selfintegralCanvasId" v-if="version !== 'V2'" class="canvasview" :style="{ width: canvasWidth + 'px', height: canvasHeight + 'px' }"></canvas>
    <mc-head :title="'自助' + jifen"></mc-head>
    <block v-if="!pageLoading">
      <view class="wrap ocr-bg" :style="wrapStyle" v-if="version === 'V2'">
        <image class="ocr-bg_image" src="https://i1.mallcoo.cn/sp_mall/8a1ba5a4-630f-4a96-953f-408ba3357c76.jpg"></image>
        <view class="ocr-mem">
          <view class="malls">
            <image class="m_image" :src="Photo" mode="widthFix"></image>
            <text class="m_text1">{{MallName}}</text>
          </view>
          <view class="points">
            <view class="p-text2" @tap='gotoPage' :data-url='mybonusUrl'>{{mallCardData.Bonus}}</view>
            <view class="p-text1" @tap='gotoPage' :data-url='mybonusUrl'>我的{{jifen}}<view class="uiconfont uicon-arrow-right-copy p_i"></view></view>
          </view>
        </view>
        <view class="ocr-tabs-msg">
          <view class="ocr-tabs-btns" v-if="scanType != 1">
            <view class="ocr-t-btn" :class="{'active': currentPageBtnType === 1}" @tap="switchBtn" :data-val="1">拍照{{jifen}}</view>
            <view class="ocr-t-btn" :class="{'active': currentPageBtnType === 2}" @tap="switchBtn" :data-val="2">扫码{{jifen}}</view>
          </view>
          <view class="ocr-msg" v-if="currentPageBtnType === 1">
            <view class="ocr-msg-con">
              <view class="ocr-msg-ch"><text class="_text">需清晰拍摄以下四要素</text></view>
              <view class="ocr-msg-cb">
                <view class="ocr-msg-cb_item">
                  <view class="i"><view class="uiconfont uicon-shangchang"></view></view>
                  <view class="n">商场名</view>
                </view>
                <view class="ocr-msg-cb_item">
                  <view class="i"><view class="uiconfont uicon-shanghu"></view></view>
                  <view class="n">商户名</view>
                </view>
                <view class="ocr-msg-cb_item">
                  <view class="i"><view class="uiconfont uicon-xiaofeijine"></view></view>
                  <view class="n">消费金额</view>
                </view>
                <view class="ocr-msg-cb_item">
                  <view class="i"><view class="uiconfont uicon-xiaofeishijian"></view></view>
                  <view class="n">消费时间</view>
                </view>
              </view>
            </view>
            <view class="ocr-msg-con">
              <view class="ocr-msg-ch"><text class="_text">拍摄方式</text></view>
              <view class="ocr-msg-cps">
                <view class="ocr-msg-cp">
                  <image class="_image" src="https://i1.mallcoo.cn/sp_mall/851db7ee-c9f8-4e19-adea-156f8e6e891c.jpg"></image>
                  <view class="ocr-msg-cb_i uiconfont uicon-zhengque"></view>
                  <view class="ocr-msg-cb_item _line">拍摄票据</view>
                  <view class="ocr-msg-cb_item _line">完整清晰</view>
                </view>
                <view class="ocr-msg-cp">
                  <image class="_image" src="https://i1.mallcoo.cn/sp_mall/871bb8d6-647f-46b9-a04c-2d4de3bf38af.jpg"></image>
                  <view class="ocr-msg-cb_i uiconfont uicon-zhengque"></view>
                  <view class="ocr-msg-cb_item _line">建议拍摄时</view>
                  <view class="ocr-msg-cb_item _line">票面平行于手机</view>
                </view>
              </view>
            </view>
            <view class="ocr-msg-con" v-if="whiteBills.length">
              <view class="ocr-msg-ch"><text class="_text">支持票类</text><text class="_text1">以商户实际支持票类为准</text></view>
              <view class="ocr-msg-cb st" style="margin-bottom: 0;">
                <view class="ocr-msg-cb_item_st" v-for="(item, index) in whiteBills" :key="index">
                  <view class="uiconfont uicon-zhichi"></view>
                  <view class="ocr-msg-cb_item _line">{{item}}</view>
                </view>
              </view>
            </view>
          </view>
          <view class="ocr-msg" v-if="currentPageBtnType === 2">
            <view class="ocr-msg-con">
              <view class="ocr-msg-ch"><text class="_text">扫码{{jifen}}指南</text></view>
              <view class="ocr-msg-cb">
                <view class="ocr-msg-cb_text" v-if="scanPointsRule">
                  <mc-richtext class="xheditorReset" :text="scanPointsRule"></mc-richtext>
                </view>
                <view class="ocr-msg-cb_text" v-else>
                  <view class="integral-tools-tip">
                    不知如何{{jifen}}？看看
                    <text @tap='gotoPage' :data-url="consumeConfigData.url" class="cur1">
                      自助{{jifen}}指南
                    </text>
                  </view>
                </view>
              </view>
            </view>
          </view>
        </view>
        <view class="ocr_bot" v-if="currentPageBtnType === 1">
          <view class="ocr-ibtns">
            <view class="btns_in" v-if="ericConfig.enableElectronicBill">
              <view class="ocr-ibtn os1" @tap="openEric">
                <view class="uiconfont uicon-shangchuanjietu"></view>
                <view class="_txt">订单截图上传</view>
                <view class="_tip">人工审核</view>
              </view>
              <view class="ocr-ibtn os2" @tap="openOcr">
                <image class="_i" mode="heightFix" src="https://i1.mallcoo.cn/sp_mall/8413b187-e24e-4a2f-9f86-b48484473fa8.png"></image>
                <view class="_txt">拍票据得{{jifen}}</view>
                <view class="_tip"><view class="uiconfont uicon-jisushenhe"></view>AI 极速审核</view>
              </view>
            </view>
            <view class="btns_in" v-else>
              <view class="ocr-ibtn" @tap="openOcr">
                <image class="_i" mode="heightFix" src="https://i1.mallcoo.cn/sp_mall/8413b187-e24e-4a2f-9f86-b48484473fa8.png"></image>
                <view class="_txt">拍票据得{{jifen}}</view>
              </view>
            </view>
          </view>
          <view class="ocr-tabs" v-if="showConfigRules">
            <view class="ocr-tab-item" :data-url="selfintegralGuideUrlOcr" @tap='gotoPage' v-if="enableBonusRule">
              <view class="uiconfont uicon-jifenguize _image"></view>
              <view>{{jifen}}规则</view>
            </view>
            <view class="ocr-tab-line" v-if="enableBonusRule"></view>
            <view class="ocr-tab-item" :data-url="applyRecordUrl" @tap='gotoPage'>
              <view class="uiconfont uicon-shenqingjilu _image"></view>
              <view>申请记录</view>
            </view>
          </view>
        </view>
        <block v-if="currentPageBtnType === 2">
          <view class="ocr-ibtns">
            <view class="ocr-ibtn _code" @tap="scanCode">
              <image class="_i" style="height: 40rpx" mode="heightFix" src="https://i1.mallcoo.cn/sp_mall/8813v529-8724-40a6-8ce0-4cf2469d378c.png"></image>
              <view class="_txt">扫票据得{{jifen}}</view>
            </view>
          </view>
          <view class="ocr-tabs">
            <view class="ocr-tab-item">
              <text>欢迎使用扫码{{jifen}}</text>
            </view>
          </view>
        </block>
      </view>
      <view class="wrap" :style="wrapStyle" v-else>
        <view class="scroll-content">
          <view class="integral-con">
            <view class="card-img">
              <image src="http://i1.mallcoo.cn/sp_mall//6cg1wa4a-d50c-4394-9ffb-265a61a102e6.png"></image>
              <view class="new-points">
                <view class="points" @click="gotoPage" :data-url="mybonusUrl">
                  <view class="p-text2">{{ mallCardData.Bonus }}</view>
                  <view class="p-text1">我的{{ jifen }} ></view>
                </view>
                <view class="no-card">
                  <view class="no-card-left">NO.</view>
                  <view class="no-card-right">{{ mallCardData.cardnoformat }}</view>
                </view>
              </view>
            </view>
            <view class="integral-tools" v-if="scanType != 2 || scanType != 1" :style="scanType != 2 && scanType != 1 ? '' : 'justify-content: center;'">
              <view v-if="scanType != 2" class="item new-btn1" @click="cameraBtnclick">
                <view class="uiconfont uicon-camera si"></view><text>拍照{{ jifen }}</text>
                <view v-if="mpdata.IsOpenInvoiceDiscern && isInvoiceAutomaticPass" class="san"> AI </view>
              </view>
              <view v-if="scanType != 1" class="item new-btn2" @click="scanCode">
                <view class="uiconfont uicon-scancode si"></view><text>扫码{{ jifen }}</text>
              </view>
            </view>
            <view class="integral-tools-tip"
              >{{ consumeConfigData.nomorlDes }}
              <text v-if="consumeConfigData.lightDes != ''" @click="gotoPage" :data-url="consumeConfigData.url" class="cur">{{ consumeConfigData.lightDes }}</text>
            </view>
          </view>

          <view class="set-pg mart8" v-if="scanType != 2">
            <view class="t0 dis_flex" @click="gotoPage" :data-url="applyRecordUrl">
              <view class="name">拍照申请记录</view>
              <view class="snum box_flex">查看</view>
              <view class="icon-arrow-r"></view>
            </view>
          </view>
        </view>
      </view>
    </block>
    <mc-ocr 
      ref="ocrComponent"
      :enabledoubleconfirm="enableDoubleConfirm"
      :whitebills="whiteBills"
      :customerservice="customerService"
      :ericconfig="ericConfig"
    ></mc-ocr>
    <mc-camera 
      :imageMessage="imageMessage" 
      :isOpenCamera="isOpenCamera" 
      @changeShow="changeShow" 
      @MallRule="initMallRule" 
      :superData="mpdata" 
      :ScanType="scanType" 
      id="aiCamera" 
      ref="aiCamera"
    ></mc-camera>
  </view>
</template>

<script>
  import mcCamera from '../components/mc-camera/mc-camera.vue'
  import mcOcr from '../components/mc-ocr/index.vue'

  let timeout
  function debounce() {
    return new Promise((resolve, reject) => {
      clearTimeout(timeout)
      timeout = setTimeout(() => {
        resolve()
        clearTimeout(timeout)
      }, 300)
    })
  }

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

  export default {
    data() {
      return {
        wrapStyle: '',
        scanType: -1,
        //
        mallCardData: {
          Bonus: '',
          cardnoformat: '',
        },
        //会员卡数据
        consumeConfigData: {
          nomorlDes: '',
          lightDes: '',
          url: '',
        },
        //扫码积分配置数据
        urldata: {},
        //页面跳转地址
        mybonusUrl: '',
        //我的积分url
        applyRecordUrl: '',
        //拍照记录
        isNotMember: true,
        //判断是否开卡
        mpdata: {
          IsOpenInvoiceDiscern: false,
        },
        //是否支持小票ai识别
        isInvoiceAutomaticPass: false,
        //是否自动审核通过
        regeneratorRuntime: require('../../../libs/utils/extra_library/runtime.js'),
        jifen: '积分',
        canvasWidth: '',
        canvasHeight: '',
        isOpenCamera: false,
        imageMessage: null,

        currentPageBtnType: 1, // 新版拍照积分按钮 1 拍照 2 扫码
        applyRecordUrlOcr: '',
        selfintegralGuideUrlOcr: '',
        pageLoading: true,
        version: '',
        maxnum: 1,
        resFiles: [],
        MallName: '',
        Photo: '',
        pluginUrl: '',
        ischeckAct: false,
        enablePointsDisplay: false,
        enableScanPoints: false,
        scanPointsRule: '',
        minAppId: '',
        minPath: '',
        whiteBills: [],
        enableDoubleConfirm: false,
        enableBonusRule: false,
        customerService: {},
        showConfigRules: false,
        ericConfig: {
          enableElectronicBill: false,
          enableElectronicBillIntercept: false,
          electronicBillInterceptSubmitContent: '',
          electronicBillInterceptOnlyRemindContent: '',
          electronicBillRule: ''
        },
        checkLoading: false
      }
    },
    components: {
      mcCamera,
      mcOcr,
    },
    onLoad() {
      this.jifen = this.$store.getters.ext.jifen
      if (!this.token) {
        this.goAuthPage()
        return
      }
      this.getdata()
      this.getVersion()
      this.initBonusData()
      this.getMallRule()
      // const { titleBarHeight, statusBarHeight } = uni.getSystemInfoSync()
      // this.wrapStyle = `padding-top: ${titleBarHeight+statusBarHeight}px`
    },
    methods: {
      async getdata() {
        const self = this

        if (self.scanType <= 0) {
          const res = await self.$axios({
            url: 'api/user/User/GetSelfIntegralGuide',
            data: {
              MallID: self.$store.getters.mid,
            },
          })
          let scanType

          if (res.m == 1) {
            if (res.d.IsScanBonus && res.d.IsPhotoBonus) {
              scanType = 3
            } else if (res.d.IsScanBonus) {
              scanType = 2
            } else if (res.d.IsPhotoBonus) {
              scanType = 1
            }
          } else {
            scanType = 3
          }
          self.scanType = scanType
          self.mpdata = res.d
        }

        self.getMallCard() //扫码积分配置

        self.getConsumeConfig() //我的积分跳转到积分详情

        let mybonusUrl = 'v/user/point/list/index' //跳转到拍照申请记录

        let applyRecordUrl = 'v/user/applyrecord/index' //跳转到积分指南

        self.mybonusUrl = mybonusUrl
        self.applyRecordUrl = applyRecordUrl
        self.applyRecordUrlOcr = applyRecordUrl + '?ocr=1'
        self.selfintegralGuideUrlOcr = 'v/user/selfintegralguide/index?ocr=2'

        const res = await self.$axios({
          url: 'api/photobonus/config/mall',
          data: {
            mallId: self.$store.getters.mid,
          },
        })
        if(res?.d?.data) {
          const { 
            whiteBillTypeList, 
            enableDoubleConfirm, 
            enableBonusRule,
            customerServicePhoneCheck,
            customerServiceType,
            customerServicePhone,
            onlineCustomerService,
            enableElectronicBill,
            enableElectronicBillIntercept,
            electronicBillInterceptSubmitContent,
            electronicBillInterceptOnlyRemindContent,
            electronicBillRule,
          } = res.d.data
          const whiteBills = whiteBillTypeList?.length ? whiteBillTypeList.map(m => BillTypeEnum.find(n => n.value == m)?.label) : []
          self.whiteBills = whiteBills
          self.enableDoubleConfirm = enableDoubleConfirm
          self.enableBonusRule = enableBonusRule
          self.enableElectronicBillIntercept = enableElectronicBillIntercept
          self.customerService = {
            customerServicePhoneCheck,
            customerServiceType,
            customerServicePhone,
            onlineCustomerService
          },
          self.ericConfig = {
            enableElectronicBill,
            enableElectronicBillIntercept,
            electronicBillInterceptSubmitContent,
            electronicBillInterceptOnlyRemindContent,
            electronicBillRule,
          }
          setTimeout(() => {
            self.showConfigRules = true
          }, 200)
        }
      },
      scanCode() {
        const self = this
        if (this.isNotMember) {
          self.gotoOBC()
          return
        }

        self.$common.scanCode({
          scanType: ['barCode', 'qrCode'],
          success: (result) => {
            self.$common.checkIntegral(result, self.$common)
          },
        })
      },
      cameraBtnclick() {
        const self = this
        if (self.isNotMember) {
          self.gotoOBC()
          return
        }

        this.$common.chooseImage({
          count: self.maxnum,
          sourceType: ['album', 'camera'],
          success: async (res) => {
            if (self.mpdata.IsOpenInvoiceDiscern && self.isInvoiceAutomaticPass) {
              self.$refs['aiCamera'].setShow()
              self.imageMessage = res
              self.isOpenCamera = true
            } else {
              uni.showLoading({
                title: '上传中...',
              })
              let resFiles = []
              for (let i = 0, len = res.tempFiles.length; i < len; i++) {
                try {
                  const filePath = await self.$common.getUploadImgFilePath(res.tempFiles[i], true);
                  try{
                    const resFile = await self.$common.getUploadImageData(
                      {
                        path: filePath,
                        canvasId: 'selfintegralCanvasId',
                        width: 2000,
                        height: 2000,
                      },
                      self
                    )
                    if(resFile) {
                      resFiles.push(resFile)
                    }
                    uni.showLoading({
                      title: '上传中...'
                    })
                  }catch(e){}
                } catch (e) {
                  return;
                }
              }
              self.isUploadUserInfo(resFiles[0]);
              self.resFiles = resFiles
            }
          },
          fail: function (res) {},
        })
      },
      async isUploadUserInfo(res1) {
        const self = this
        let imageUrl = res1.filePath
        let bonusImgList = []
        bonusImgList.push(imageUrl)
        const res2 = await self.$axios({
          url: 'api/user/user/IsUploadUserInfo',
          data: {
            MallID: self.$store.getters.mid,
          },
        })
        uni.hideLoading()

        if (res2.m == 1) {
          if (res2.d) {
            // 跳转到用户资料页面
            uni.hideLoading()
            self.$common.goRoutePage({
              url: 'v/user/userinfosubmit/index?scanType=' + self.scanType + '&PosTicketPhoto=' + imageUrl + "&resFiles=" + encodeURIComponent(self.resFiles.map(m => m.filePath)),
            })
          } else {
            // 直接返回成功
            uni.showLoading()
            const res = await self.$axios({
              url: 'api/user/user/RegisterPosTicket',
              data: {
                MallID: self.$store.getters.mid,
                PosTicketPhotoList: bonusImgList,
              },
            })
            uni.hideLoading()

            if (res.m == 1) {
              self.$common.goRoutePage({
                url: 'v/user/selfintegralok/index?scanType=' + self.scanType,
              })
            } else {
              if (res.m == 403) {
                self.gotoOBC()
              } else {
                self.$common.showToast(self.$common.errMsg(res.e))
              }
            }
          }
        }
      },
      gotoOBC: function (message) {
        const self = this
        const localurl = 'v/user/selfintegral/index'
        const url = 'v/user/obc/index?redirectUrl=' + encodeURIComponent(localurl)
        self.$common.goRoutePage({ url })
      },
      //扫码积分配置
      async getConsumeConfig() {
        const self = this
        const res = await self.$axios({
          url: 'api/user/user/GetConsumeConfig',
          data: {
            MallID: self.$store.getters.mid,
          },
        })
        if (!self.$common.isNullOrEmpty(res.d)) {
          let data = res.d

          if (self.$common.isNullOrEmpty(res.d.ConsumeDesc)) {
            data.ConsumeDesc = ''
          }

          let selfintegralGuideUrl = 'v/user/selfintegralguide/index'
          let nomorlDes = '不知如何' + self.$store.getters.ext.jifen + '？看看'
          let lightDes = '自助' + self.$store.getters.ext.jifen + '指南'

          if (!self.$common.isNullOrEmpty(res.d.ConsumeCenterDesc)) {
            let desc = res.d.ConsumeCenterDesc
            let subDesc = desc.substring(desc.indexOf('{') + 1, desc.lastIndexOf('}'))

            if (self.$common.isNullOrEmpty(res.d.ConsumeCenterDescURL) || desc.indexOf('{') == -1 || desc.lastIndexOf('}') == -1 || subDesc == '' || subDesc.replace(/{/g, '').replace(/}/g, '') == '') {
              desc = desc.replace(/{/g, '').replace(/}/g, '')
              nomorlDes = desc
              lightDes = ''
              selfintegralGuideUrl = ''
            } else {
              let strDesc = subDesc.replace(/{/g, '').replace(/}/g, '')
              lightDes = strDesc
              nomorlDes = desc.substring(0, desc.indexOf('{'))
              selfintegralGuideUrl = res.d.ConsumeCenterDescURL
            }
          }

          data.nomorlDes = nomorlDes
          data.lightDes = lightDes
          data.url = selfintegralGuideUrl
          self.consumeConfigData = data
        }
      },
      async getMallCard() {
        const self = this
        uni.showLoading({
          title: '',
        })
        const res = await self.$axios({
          url: 'api/user/user/GetMallCardInfo',
          data: {
            MallID: self.$store.getters.mid,
          },
        })
        uni.hideLoading()
        if (res.m === 1) {
          self.isNotMember = false
          let data = res.d
          let cardnoArr = res.d.CardNo.split('')
          let cardnoformat = ''

          for (let i = 0; i < cardnoArr.length; i++) {
            if ((i + 1) % 4 != 0) {
              cardnoformat += cardnoArr[i]
            } else {
              cardnoformat += cardnoArr[i] + ' '
            }
          }

          data.cardnoformat = cardnoformat
          let img

          if (res.d.CardPhoto && res.d.CardPhoto.length > 0) {
            img = self.$common.formatImgUrl(res.d.CardPhoto, 710, 420)
          } else {
            img = 'https://i1.mallcoo.cn/sp_mall/6dx2pcdd-a8aa-4916-8210-248819253691.png'
          }

          data.img = img
          if(data.Bonus > 0) {
            data.Bonus = data.Bonus.toLocaleString()
          }
          self.mallCardData = data
        } else {
          if (res.m == 403) {
            self.gotoOBC()
          } else {
            self.$common.showToast(self.$common.errMsg(res.e))
          }
        }
      },
      initMallRule: function (e) {
        const res = e.detail.res

        if (res && res.m == 1 && res.d) {
          this.isInvoiceAutomaticPass = res.d.IsInvoiceAutomaticPass
        }
      },
      aiChooseImage: function () {},
      changeShow(val) {
        this.isOpenCamera = val
      },
      switchBtn() {
        this.currentPageBtnType = this.currentPageBtnType === 1 ? 2 : 1
      },
      checkAct() {
        const self = this
        return new Promise(async (resolve, reject) => {
          if(self.checkLoading) {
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
          if(res?.d) {
            if(res.d.bizCode === 6000) {
              self.$common.showToast('系统异常，紧急修复中', null, 3000)
              resolve(false)
            }else if(res.d.data) {
              resolve(true)
            }else {
              self.$refs['ocrComponent'].showNoAct()
              resolve(false)
            }
          }else {
            self.$common.showToast('系统异常，紧急修复中', null, 3000)
            resolve(false)
          }
        })
      },
      async openEric() {
        const self = this
        const c = await this.checkAct()
        if (!c) return
        self.$refs['ocrComponent'].openEric()
      },
      async openOcr() {
        const self = this
        self.$common.chooseImage({
          count: 1,
          sizeType: ['original'],
          sourceType: ['camera'],
          success: async (res1) => {
            const c = await self.checkAct()
            if (!c) return
            self.$refs['ocrComponent'].openOcr(res1)
          },
          fail() {
            self.$refs['ocrComponent'].closecamera()
          },
        })
      },
      async getVersion() {
        const self = this
        const res = await self.$axios({
          url: 'api/photobonus/Ticket/GetBonusVersion',
          data: {
            mallId: self.$store.getters.mid,
          },
        })
        uni.hideLoading()
        if(res?.d?.data) {
          if(res.d.bizCode === 6000) {
            self.version = 'V2'
          }else if(res.d.data) {
            self.version = res.d.data
          }
        }
        self.pageLoading = false
        setTimeout(() => {
          if(this.pageLoading) {
            uni.showLoading({
              title: '加载中',
            })
          }
        }, 500)
        if(self.version === 'V2') {
          self.checkAct()
          self.$nextTick(() => self.$refs['ocrComponent'].init())
        }
      },
      //初始化用户积分资料
      async initBonusData() {
        const self = this
        const res = await self.$axios({
          url: 'api/user/user/GetMallBonusConfig',
          data: {
            MallID: self.$store.getters.mid,
          },
        })
        if (res.m == 1 && res?.d) {
          if (res.d.IsManyPhoto) {
            if (res.d.ManyPhotoType === 1) {
              self.maxnum = res.d.ManyPhotoMaxNumber
            } else {
              self.maxnum = res.d.PhotoNumber
            }
          }
        }
      },
      async getMallRule() {
        let self = this
        const res = await self.$axios({
          url: 'api/home/Mall/Get',
          data: {
            ID: self.$store.getters.mid,
          },
        })
        if (res.m == 1 && res.d) {
            self.MallName = res.d.Name,
            self.Photo = res.d.Logo ? self.$common.formatImgUrl(res.d.Logo, 72, 72) : 'https://i1.mallcoo.cn/sp_mall/73u9qb93-f43e-4d74-8f15-5b86d36f5946.png'
        }
      },
    },
  }
</script>

<style lang="scss">
  @import './index.scss';
</style>
