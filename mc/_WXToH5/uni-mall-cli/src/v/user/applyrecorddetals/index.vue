<template>
  <view>
    <mc-head :title="jifen + '详情'"></mc-head>
    <block v-if="pageLoading">
      <view class="wrap" :style="wrapStyle" v-if="isOcr">
        <view class="ocr-detail">
          <block v-if="reviseInfoDto">
            <view class="od_main" v-if="reviseInfoDto.reviseType === 1">
              <view class="od_h">消费信息</view>
              <view class="od_b">
                <view class="od_b_item">
                  <view class="t">消费商户</view>
                  <view class="m">{{ shopName }}</view>
                </view>
                <view class="od_b_item">
                  <view class="t">消费时间</view>
                  <view class="m">{{ tradeTime }}</view>
                </view>
                <view class="od_b_item">
                  <view class="t">消费金额</view>
                  <view class="m">￥{{ amount || 0 }}</view>
                </view>
              </view>
            </view>
            <view class="od_main">
              <view class="od_h">复核信息</view>
              <view class="od_b">
                <view class="od_b_item" v-if="reviseInfoDto.reviseType === 1">
                  <view class="t">拍照提交时间</view>
                  <view class="m">{{ reviseInfoDto.orderSubmitTime }}</view>
                </view>
                <view class="od_b_item">
                  <view class="t">复核时间</view>
                  <view class="m">{{ reviseInfoDto.reviseTime }}</view>
                </view>
                <view class="od_b_item" v-if="reviseInfoDto.reviseType === 2">
                  <view class="t">复核结果</view>
                  <view class="m s1">复核驳回</view>
                </view>
                <view class="od_b_item">
                  <view class="t">撤销积分</view>
                  <view class="m s2">{{ reviseInfoDto.actualRefundPoints || '' }}</view>
                </view>
                <view class="od_b_item" v-if="reviseInfoDto.reviseType === 1">
                  <view class="t">增加积分</view>
                  <view class="m s2">{{ reviseInfoDto.consumeBonus || '' }}</view>
                </view>
                <view class="od_b_item" v-if="reviseInfoDto.reviseType === 1">
                  <view class="t">修订说明</view>
                  <view class="m">{{ reviseInfoDto.remark }}</view>
                </view>
                <view class="od_b_item" wx:else>
                  <view class="t">驳回原因</view>
                  <view class="m">{{ reviseInfoDto.rejectReason }}</view>
                </view>
              </view>
            </view>
          </block>
          <block wx:else>
            <view class="od_main" v-if="consumeStatus === 2">
              <view class="od_h">消费信息</view>
              <view class="od_b">
                <view class="od_b_item">
                  <view class="t">消费商户</view>
                  <view class="m">{{ shopName }}</view>
                </view>
                <view class="od_b_item">
                  <view class="t">消费时间</view>
                  <view class="m">{{ tradeTime }}</view>
                </view>
                <view class="od_b_item">
                  <view class="t">消费金额</view>
                  <view class="m">￥{{ amount || 0 }}</view>
                </view>
              </view>
            </view>
            <view class="od_main">
              <view class="od_h">申请信息</view>
              <view class="od_b">
                <view class="od_b_item">
                  <view class="t">提交时间</view>
                  <view class="m">{{ submitTime }}</view>
                </view>
                <view class="od_b_item">
                  <view class="t">审核完成时间</view>
                  <view class="m">{{ completeTime || '' }}</view>
                </view>
                <view class="od_b_item" v-if="mainProcessStatus === 8">
                  <view class="t">审核状态</view>
                  <view class="m s1">未通过审核</view>
                </view>
                <view class="od_b_item" wx:else>
                  <view class="t">审核状态</view>
                  <view class="m" :class="{ s1: consumeStatus === 3 }">
                    {{ consumeStatusStr }}
                  </view>
                </view>
                <view class="od_b_item" v-if="mainProcessStatus === 8">
                  <view class="t">驳回原因</view>
                  <view class="m">票据不可积分</view>
                </view>
                <view class="od_b_item" v-if="consumeStatus === 3">
                  <view class="t">驳回原因</view>
                  <view class="m">{{ consumeMessage }}</view>
                </view>
                <view class="od_b_item" v-if="consumeStatus === 2">
                  <view class="t">获得积分</view>
                  <view class="m s2">{{ consumeBonus || '' }}</view>
                </view>
              </view>
            </view>
            <view class="od_main" v-if="riskSiftInfoDto && riskSiftInfoDto.riskSiftStatus === 3">
              <view class="od_h">复核信息</view>
              <view class="od_b">
                <view class="od_b_item">
                  <view class="t">复核时间</view>
                  <view class="m">{{ riskSiftInfoDto.riskReviewTime }}</view>
                </view>
                <view class="od_b_item">
                  <view class="t">复核结果</view>
                  <view class="m s1">复核驳回</view>
                </view>
                <view class="od_b_item">
                  <view class="t">撤销积分</view>
                  <view class="m s2">{{ riskSiftInfoDto.returnBonus || '' }}</view>
                </view>
                <view class="od_b_item">
                  <view class="t">驳回原因</view>
                  <view class="m">{{ riskSiftInfoDto.rejectReason }}</view>
                </view>
              </view>
            </view>
          </block>
          <view class="od_main" v-if="billPhotoInfoList && billPhotoInfoList.length">
            <view class="od_h">票据详情</view>
            <view class="od_img" :style="{ height: billPhotoInfoList[0].boxHeight, paddingTop: billPhotoInfoList[0].topStyle }">
              <image
                :src="billPhotoInfoList[0].receiptImgUrl"
                @load="loadimage"
                mode="widthFix"
                :data-index="0"
                :data-rotate="billPhotoInfoList[0].rotate"
                :data-rotateRatioScale="billPhotoInfoList[0].rotateRatioScale"
                :data-picdata="billPhotoInfoList[0].receiptImgUrl"
                @tap="imgPreview"
                :style="{
                  width: '100%',
                  transform: 'rotate(' + billPhotoInfoList[0].rotate + 'deg) scale(' + billPhotoInfoList[0].rotateRatioScale + ')',
                }"
              ></image>
            </view>
          </view>
        </view>
      </view>
      <view class="wrap" :style="wrapStyle" v-else>
        <view class="photorecords-detail">
          <view class="set-pg">
            <view class="t0 dis_flex">
              <view class="name">上传时间</view>
              <view class="snum box_flex">{{ pagedata.CreateTime }}</view>
            </view>
            <view class="t0 dis_flex">
              <view class="name">审核状态</view>
              <view v-if="pagedata.Status == 2 || pagedata.Status == -2 || pagedata.Status == 0" class="snum box_flex f-graytip">审核中...</view>
              <view v-if="pagedata.Status == -1" class="snum box_flex f-redtip">审核未通过</view>
              <view v-if="pagedata.Status == 1" class="snum box_flex f-greentip">审核通过</view>
            </view>
            <view v-if="pagedata.Status == 1" class="t0 dis_flex">
              <view class="name">获得{{ jifen }}</view>
              <view class="snum box_flex f-greentip">{{ pagedata.Bonus }}</view>
            </view>
          </view>

          <view v-if="pagedata.Status == 2 || pagedata.Status == -2 || pagedata.Status == 0" class="reupload-prompt"> 上传错了？<text @tap="revoke" class="cur">撤销上传</text> </view>
          <block v-if="pagedata.Status == -1">
            <view class="r_title">驳回原因</view>
            <view class="reject-result font16">{{ pagedata.Reason }}</view>
          </block>
          <view class="r_title">上传图片</view>
          <block v-if="pagedata.PosTicketPhotoList.length > 0">
            <view :class="pagedata.PosTicketPhotoList.length > 1 ? 'uploadpics-list' : ''">
              <view v-for="(item, index) in pagedata.PosTicketPhotoList" :key="index" class="uploadpics-item">
                <image :src="item" mode="widthFix" :data-index="index" :data-rotate="0" :data-rotateRatioScale="1" :data-picdata="imgList[index]" @tap="imgPreview" style="width: 100%"></image>
              </view>
            </view>
          </block>
        </view>
      </view>
      <view class="oc_modal" v-if="showPreviewModal" @tap="handleModalTap">
        <image class="_image" :style="{'transform': 'rotate('+rotate+'deg) scale('+rotateRatioScale+')'}" :src="currentImage" mode="aspectFit"></image>
      </view>
    </block>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        id: '',
        pagedata: {
          CreateTime: '',
          Status: 0,
          Bonus: '',
          Reason: '',
          PosTicketPhotoList: [],
        },
        imgList: [],
        jifen: '积分',
        orderNo: '',
        isOcr: false,
        pageLoading: false,
        submitTime: '',
        billPhotoList: [],
        billPhotoInfoList: [],
        identifyStatusStr: '审核中',
        identifyStatus: null,
        consumeBonus: '',
        consumeStatus: null,
        consumeStatusStr: '',
        consumeMessage: '',
        requestTime: '',
        shopName: '',
        tradeTime: '',
        amount: '',
        completeTime: '',
        showPreviewModal: false,
        currentImage: '',
        rotate: 0,
        rotateRatioScale: 1,
        pixelRatio: 1,
        riskSiftInfoDto: null,
        mainProcessStatus: '',
        reviseInfoDto: null,
      }
    },
    onLoad: function (options) {
      this.id = options.id
      this.jifen = this.$store.getters.ext.jifen
      this.Sa = {
        ...this.Sa,
        id: this.id,
        tit: this.jifen + '详情',
      }
      this.isOcr = options.ocr == '1'
      this.pageLoading = true
      this.orderNo = options.orderNo
      if (options.ocr == '1') {
        this.getOcrData()
      } else {
        this.getdata()
      }
      this.pixelRatio = uni.getSystemInfoSync().pixelRatio
    },
    methods: {
      async getOcrData() {
        const self = this
        const res = await this.$axios({
          url: 'api/photobonus/Ticket/GetDetail',
          data: {
            mallId: self.$store.getters.mid,
            orderNo: self.orderNo,
          },
        })
        if (res?.d?.data) {
          const billPhotoInfoList = res.d.data.billPhotoInfoList?.length
            ? res.d.data.billPhotoInfoList.map((m) => {
                return {
                  manualRotateAngle: m.manualRotateAngle || 0,
                  rotateAngle: m.rotateAngle || 0,
                  receiptImgUrl: m.receiptImgUrl || '',
                  rotate: (Math.abs(360 + m.manualRotateAngle - m.rotateAngle) + 360) % 360,
                  rotateRatioScale: 1,
                  topStyle: 0,
                  boxHeight: 'auto',
                }
              })
            : []
          self.submitTime = res.d.data.submitTime
          self.requestTime = res.d.data.requestTime
          self.billPhotoInfoList = billPhotoInfoList
          self.identifyStatus = res.d.data.identifyStatus
          self.identifyStatusStr = {
            1: '审核通过',
            3: '未通过审核',
          }[res.d.data.identifyStatus]
          self.consumeBonus = res.d.data.consumeBonus
          self.consumeStatus = res.d.data.consumeStatus
          self.consumeStatusStr =
            {
              2: '审核通过',
              3: '未通过审核',
            }[res.d.data.consumeStatus] || '审核中'
          self.consumeMessage = res.d.data.consumeMessage
          self.completeTime = res.d.data.completeTime
          self.mainProcessStatus = res.d.data.mainProcessStatus
          if (res.d.data.receiptInfo) {
            self.shopName = res.d.data.receiptInfo.shopInfo?.length ? res.d.data.receiptInfo.shopInfo[0].shopName : ''
            self.tradeTime = res.d.data.receiptInfo.tradeTime
            self.amount = res.d.data.receiptInfo.amount
          }
          if (res.d.data.riskSiftInfoDto) {
            self.riskSiftInfoDto = res.d.data.riskSiftInfoDto
          }
          if (res.d.data.reviseInfoDto) {
            self.reviseInfoDto = res.d.data.reviseInfoDto
          }
        }
      },
      async getdata() {
        const self = this
        const res = await this.$axios({
          url: 'api/user/user/ApplyRecordDetals',
          data: {
            id: self.id,
          },
        })
        if (res.m != 1 || res.d == null) {
          self.$common.showToast('数据不存在!')
          self.$common.goBack()
        } else {
          var model = res.d
          model.CreateTime = self.$common.dateFormat(model.CreateTime, 'yyyy-MM-dd HH:mm:ss')

          if (model.PosTicketPhotoList != null && model.PosTicketPhotoList.length > 0) {
            var imgsrclist = []

            for (var i = 0, len = model.PosTicketPhotoList.length; i < len; i++) {
              var img = model.PosTicketPhotoList[i]
              var hrefimg = self.$common.formatImgUrl('sp_mall/' + img)
              let srcimg = ''
              if (len == 1) {
                srcimg = self.$common.formatImgUrl('sp_mall/' + img, 500, 0, 3)
              } else {
                srcimg = self.$common.formatImgUrl('sp_mall/' + img, 110, 110)
              }

              model.PosTicketPhotoList[i] = srcimg
              imgsrclist.push(hrefimg)
            }

            self.imgList = imgsrclist
          }

          self.pagedata = model
        }
      },
      //撤销上传
      async revoke() {
        const self = this
        uni.showModal({
          title: '',
          content: '确定要撤销上传吗?',
          showCancel: true,
          cancelText: '取消',
          cancelColor: '',
          confirmText: '确定',
          confirmColor: '',
          success: async function (res) {
            if (res.confirm) {
              //这里是点击了确定以后
              const res = await self.$axios({
                url: 'api/user/user/ApplyRecordRevoke',
                data: {
                  MallID: self.$store.getters.mid,
                  id: self.id,
                },
              })
              if (res.m == 1) {
                self.$common.showToast('撤销成功')
                setTimeout(function () {
                  self.$common.goBack()
                }, 1000)
              } else {
                self.$common.showToast(res.e)
              }
            }
          },
          fail: function (res) {},
          complete: function (res) {},
        })
      },
      loadimage(e) {
        if (e?.detail) {
          const { width, height } = e.detail
          const i = e.currentTarget.dataset.index
          const billPhotoInfoList = this.billPhotoInfoList
          const isRotate = billPhotoInfoList[i].rotate === 0 || billPhotoInfoList[i].rotate === 180
          const rotateRatioScale = isRotate ? 1 : width / height
          billPhotoInfoList[i].rotateRatioScale = rotateRatioScale
          // 实际宽高
          const w = 626
          const h = height * (626 / width)
          const bh = w * (626 / h)
          billPhotoInfoList[i].topStyle = isRotate ? 0 : bh / 2 - h / 2 + 'rpx'
          billPhotoInfoList[i].boxHeight = isRotate ? 'auto' : bh + 'rpx'
          this.billPhotoInfoList = billPhotoInfoList
        }
      },
      imgPreview: function (e) {
        const rotate = e.target.dataset.rotate
        const rotateRatioScale = e.target.dataset.rotateRatioScale
        const picdata = e.target.dataset.picdata
        this.showPreviewModal = true
        this.currentImage = picdata
        this.rotate = rotate
        this.rotateRatioScale = rotateRatioScale
      },
      handleModalTap() {
        this.showPreviewModal = false
      },
    },
  }
</script>

<style lang="scss">
  @import './index.scss';
</style>
