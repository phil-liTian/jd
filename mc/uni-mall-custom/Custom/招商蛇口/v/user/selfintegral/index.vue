<template>
  <view class="full-main">
    <canvas id="selfintegralCanvasId" class="canvasview" :style="{ width: canvasWidth + 'px', height: canvasHeight + 'px' }"></canvas>
    <mc-head title="自助积分"></mc-head>
    <block v-if="!pageLoading">
      <view class="wrap ocr-bg" :style="wrapStyle" v-if="version === 'V2'">
        <view class="ocr-mem">
          <view class="points">
            <view class="p-text2" @tap='gotoPage' :data-url='mybonusUrl'>{{mallCardData.Bonus}}</view>
            <view class="p-text1" @tap='gotoPage' :data-url='mybonusUrl'>我的{{jifen}}<view class="iconfont iconarrow-right-copy p_i"></view></view>
            <image class="p_image" src="https://i1.mallcoo.cn/sp_mall/78o7m710-2cfa-493e-b6b9-ba0151b34344.png"></image>
          </view>
        </view>
        <view class="ocr-ibtns">
          <view class="ocr-ibtn" v-if="currentPageBtnType === 1" @tap="openOcr">
            <image class="_image" src="https://i1.mallcoo.cn/sp_mall/70oamab3-a9c3-4f1c-86fe-7760945b539e.png"></image>
          </view>
          <view class="ocr-ibtn" v-if="currentPageBtnType === 2" @tap="scanCode">
            <image class="_image" src="https://i1.mallcoo.cn/sp_mall/71odm1a1-3854-47ab-a225-9cb830d6fa79.png"></image>
          </view>
          <view class="ocr-i-btn" @tap="switchBtn" v-if="scanType != 1">
            <image class="_image" src="https://i1.mallcoo.cn/sp_mall/71odmecc-562b-42a2-b26f-beb81f2ec1bd.png"></image>
            <text>{{currentPageBtnType === 1 ? '扫码积分' : '拍照积分'}}</text>
          </view>
        </view>
        <view class="ocr-tabs" v-if="currentPageBtnType === 1">
          <view class="ocr-tab-item" :data-url="selfintegralGuideUrlOcr" @tap='gotoPage'>
            <image class="_image" src="https://i1.mallcoo.cn/sp_mall/7an5dbb8-de9e-478c-8044-c88b6d7e5c55.png"></image>
            <text>积分规则</text>
          </view>
          <view class="ocr-tab-line"></view>
          <view class="ocr-tab-item" @tap='gotoPage' :data-url='applyRecordUrlOcr'>
            <image class="_image" src="https://i1.mallcoo.cn/sp_mall/7an5d717-3b28-4c05-82ec-03dd203c3418.png"></image>
            <text>申请记录</text>
          </view>
        </view>
        <view class="ocr-tabs" v-if="currentPageBtnType === 2">
          <view class="ocr-tab-item">
            <text>欢迎使用扫码积分</text>
          </view>
        </view>
        <view class="ocr-msg" v-if="currentPageBtnType === 1">
          <view class="ocr-msg-con">
            <view class="ocr-msg-ch"><text class="_text">拍照必要内容</text></view>
            <view class="ocr-msg-cb">
              <view class="ocr-msg-cb_item">商户名</view>
              <view class="ocr-msg-cb_item">金额</view>
              <view class="ocr-msg-cb_item">日期</view>
            </view>
          </view>
          <view class="ocr-msg-con">
            <view class="ocr-msg-ch"><text class="_text">拍摄方式</text></view>
            <view class="ocr-msg-cp">
              <image class="_image" src="https://i1.mallcoo.cn/sp_mall/76n2p957-bf0c-496a-b3a5-7312a65388ed.png"></image>
            </view>
            <view class="ocr-msg-cb">
              <view class="ocr-msg-cb_item _line">将小票拍摄完整清晰</view>
              <view class="ocr-msg-cb_item _line">建议拍摄时，票面平行于手机</view>
            </view>
          </view>
          <view class="ocr-msg-con">
            <view class="ocr-msg-ch"><text class="_text">支持票类</text></view>
            <view class="ocr-msg-cb">
              <view class="ocr-msg-cb_item">消费单</view>
              <view class="ocr-msg-cb_item">结账单</view>
            </view>
          </view>
        </view>
        <view class="ocr-msg" v-if="currentPageBtnType === 2">
          <view class="ocr-msg-con">
            <view class="ocr-msg-ch"><text class="_text">自助积分指南</text></view>
            <view class="ocr-msg-cb">
              <view class="ocr-msg-cb_text" v-if="consumeConfigData.lightDes">
                <view class="integral-tools-tip">
                  {{consumeConfigData.nomorlDes}}
                  <text v-if="consumeConfigData.lightDes != ''" @tap='gotoPage' :data-url="consumeConfigData.url" class="cur">
                    {{consumeConfigData.lightDes}}
                  </text>
                </view>
              </view>
              <view class="ocr-msg-cb_text" v-else-if="mpdata.BonusGuide">
                <mc-richtext class="xheditorReset" :text="mpdata.BonusGuide"></mc-richtext>
              </view>
            </view>
          </view>
        </view>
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
                <view class="uiconfont uicon-camera si"></view><text>拍照积分</text>
                <view v-if="mpdata.IsOpenInvoiceDiscern && isInvoiceAutomaticPass" class="san"> AI </view>
              </view>
              <view v-if="scanType != 1" class="item new-btn2" @click="scanCode">
                <view class="uiconfont uicon-scancode si"></view><text>扫码积分</text>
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
    <mc-ocr ref="ocrComponent"></mc-ocr>
    <mc-camera :imageMessage="imageMessage" :isOpenCamera="isOpenCamera" @changeShow="changeShow" @MallRule="initMallRule" :superData="mpdata" :ScanType="scanType" id="aiCamera" ref="aiCamera"></mc-camera>
  </view>
</template>

<script>
  import mcCamera from '../components/mc-camera/mc-camera.vue'
  import mcOcr from '../components/mc-ocr/index.vue'
  import mcRichtext from '@/components/mc-richtext/mc-richtext'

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

  export default {
    data() {
      return {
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
        jifen: '',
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
        resFiles: []
      }
    },
    components: {
      mcCamera,
      mcRichtext,
      mcOcr,
    },
    onLoad: function (options) {
      this.jifen = this.$store.getters.ext.jifen
      if (!this.token) {
        this.goAuthPage()
        return
      }
      this.getdata()
      //this.getVersion()
      this.initBonusData()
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
          var scanType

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

        var mybonusUrl = 'v/user/point/list/index' //跳转到拍照申请记录

        var applyRecordUrl = 'v/user/applyrecord/index' //跳转到积分指南

        self.mybonusUrl = mybonusUrl
        self.applyRecordUrl = applyRecordUrl
        self.applyRecordUrlOcr = applyRecordUrl + '?ocr=1'
        self.selfintegralGuideUrlOcr = 'v/user/selfintegralguide/index?ocr=2'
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
                    const resFile = await await self.$common.getUploadImageData(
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
        var imageUrl = res1.filePath
        var bonusImgList = []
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
                routeType: 'replace',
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
        var url = 'v/user/obc/index?redirectUrl=' + encodeURIComponent(localurl)
        self.$common.goRoutePage({ url, routeType: 'replace' })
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
          var data = res.d

          if (self.$common.isNullOrEmpty(res.d.ConsumeDesc)) {
            data.ConsumeDesc = ''
          }

          var selfintegralGuideUrl = 'v/user/selfintegralguide/index'
          var nomorlDes = '不知如何积分？看看'
          var lightDes = '自助积分指南'

          if (!self.$common.isNullOrEmpty(res.d.ConsumeCenterDesc)) {
            var desc = res.d.ConsumeCenterDesc
            var subDesc = desc.substring(desc.indexOf('{') + 1, desc.lastIndexOf('}'))

            if (self.$common.isNullOrEmpty(res.d.ConsumeCenterDescURL) || desc.indexOf('{') == -1 || desc.lastIndexOf('}') == -1 || subDesc == '' || subDesc.replace(/{/g, '').replace(/}/g, '') == '') {
              desc = desc.replace(/{/g, '').replace(/}/g, '')
              nomorlDes = desc
              lightDes = ''
              selfintegralGuideUrl = ''
            } else {
              var strDesc = subDesc.replace(/{/g, '').replace(/}/g, '')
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
          var data = res.d
          var cardnoArr = res.d.CardNo.split('')
          var cardnoformat = ''

          for (var i = 0; i < cardnoArr.length; i++) {
            if ((i + 1) % 4 != 0) {
              cardnoformat += cardnoArr[i]
            } else {
              cardnoformat += cardnoArr[i] + ' '
            }
          }

          data.cardnoformat = cardnoformat
          var img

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
      async checkAct() {
        const self = this
        const res = await self.$axios({
          url: 'api/photobonus/Ticket/GetCashPoolMoney',
          data: {
            mallId: self.$store.getters.mid,
          },
        })
        return new Promise((resolve, reject) => {
          if (res?.d?.data) {
            resolve(true)
          } else {
            self.$refs['ocrComponent'].showNoAct()
            resolve(false)
          }
        })
      },
      async openOcr() {
        await debounce()
        const self = this
        const c = await self.checkAct()
        if (!c) return
        self.$common.chooseImage({
          count: 1,
          sizeType: ['original'],
          sourceType: ['camera'],
          success: (res1) => {
            self.$refs['ocrComponent'].openOcr(res1)
          },
          fail() {
            self.$refs['ocrComponent'].openOcr(false)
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
        if(res?.d?.data) {
          self.version = res.d.data
        }
        self.pageLoading = false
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
    },
  }
</script>

<style lang="scss">
  @import './index.scss';
</style>
