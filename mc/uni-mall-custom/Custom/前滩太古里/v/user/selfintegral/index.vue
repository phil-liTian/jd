<template>
  <view class="full-main">
    <canvas id="selfintegralCanvasId" class="canvasview" :style="{ width: canvasWidth + 'px', height: canvasHeight + 'px' }"></canvas>
    <mc-head :title="'自助' + jifen"></mc-head>
    <view class="wrap" :style="wrapStyle">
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
            <view class="clear-point-tips">
              <clearPointBar></clearPointBar>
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
    <mc-camera :imageMessage="imageMessage" :isOpenCamera="isOpenCamera" @changeShow="changeShow" @MallRule="initMallRule" :superData="mpdata" :ScanType="scanType" id="aiCamera" ref="aiCamera"></mc-camera>
  </view>
</template>

<script>
  const common = require('@/libs/utils/common.js')
  import mcCamera from '../components/mc-camera/mc-camera.vue'
  import clearPointBar from '@/components/c-mc-clearPointBar'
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
      }
    },
    components: {
      mcCamera,
      clearPointBar
    },
    onLoad: function (options) {
      this.jifen = this.$store.getters.ext.jifen
    },
    onShow: function () {
      if (!this.token) {
        this.goAuthPage()
        return
      }
      this.getdata()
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
          count: 1,
          sizeType: ['original'],
          sourceType: ['album', 'camera'],
          success: async (res) => {
            if (self.mpdata.IsOpenInvoiceDiscern && self.isInvoiceAutomaticPass) {
              self.$refs['aiCamera'].setShow()
              self.imageMessage = res
              self.isOpenCamera = true
            } else {
              uni.showLoading({
                title: '',
                mask: true,
              })
              const needCompress = true // 微信环境是否开启压缩
              const tempFilesItem = res.tempFiles[0]
              try {
                const filePath = await self.$common.getUploadImgFilePath(tempFilesItem, needCompress)
                try {
                  const resFile = await self.$common.getUploadImageData(
                    {
                      path: filePath,
                      canvasId: 'selfintegralCanvasId',
                    },
                    self
                  )
                  self.isUploadUserInfo(resFile)
                } catch (e) {
                  //
                }
              } catch (e) {
                //
              }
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
              url: 'v/user/userinfosubmit/index?scanType=' + self.scanType + '&PosTicketPhoto=' + imageUrl,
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
          var nomorlDes = '不知如何' + self.$store.getters.ext.jifen + '？看看'
          var lightDes = '自助' + self.$store.getters.ext.jifen + '指南'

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
          self.mallCardData = data
        } else {
          if (res.m == 403) {
            self.gotoOBC()
          } else {
            self.$common.showToast(common.errMsg(res.e))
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
    },
  }
</script>

<style lang="scss">
  @import './index.scss';
  .clear-point-tips{
    background:#D3714F;
    ::v-deep.moving-container{
      .moving-bar{
        -webkit-animation: 10s rowupNew linear infinite normal;
        animation: 10s rowupNew linear infinite normal;
      }
    }
  }

  @keyframes rowupNew {
    0% {
      -webkit-transform: translate3d(690rpx, 0, 0);
      transform: translate3d(690rpx, 0, 0);
    }
    100% {
      -webkit-transform: translate3d(-100%, 0, 0);
      transform: translate3d(-100%, 0, 0);
    }
  }

</style>
