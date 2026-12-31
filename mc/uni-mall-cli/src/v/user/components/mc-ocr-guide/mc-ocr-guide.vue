<template>
  <view class="ocr_g_main">
    <view class="ocr-g">
      <view class="ocr-g-con">
        <view class="ocr-g-ch" :class="{'act': !guidetitle1}" @tap="selectGuide" :data-guidetitle="1"><text class="_text">拍照示例</text><view class="iconfont iconjiantou-copy-copy _icon"></view></view>
        <view class="h_box" :class="{'act': !guidetitle1}">
          <view class="ocr-g-cb">
            <view class="ocr-g-cb_item _line">您在拍照的时候，至少要拍完整如下红框内的内容，否则将无法识别通过</view>
          </view>
          <view class="ocr-g-cp">
            <image class="_image" mode="widthFix" src="/@sources_i1/sp_mall/76n2p957-bf0c-496a-b3a5-7312a65388ed.png"></image>
          </view>
          <view class="ocr-g-cb">
            <view class="ocr-g-cb_item _line">将小票拍摄完整清晰并上传</view>
            <view class="ocr-g-cb_item _line">建议拍照姿势，票面平行于手机</view>
          </view>
          <view class="ocr-g-cp">
            <image class="_image" mode="widthFix" src="/@sources_i1/sp_mall/7ao06768-3a22-4d82-a43a-1383dcff8a31.png"></image>
          </view>
          <view class="ocr-g-cb">
            <view class="ocr-g-cb_item _line">小票上传获取积分仅限会员本人真实消费小票，POS刷卡单据/发票/储值卡充值/停车费票据等无法进行积分</view>
            <view class="ocr-g-cb_item _line">票据识别审核通过后，积分将在1-3个工作日到账</view>
          </view>
        </view>
      </view>
      <view class="ocr-g-con">
        <view class="ocr-g-ch" :class="{'act': !guidetitle2}" @tap="selectGuide" :data-guidetitle="2"><text class="_text">错误示范</text><view class="iconfont iconjiantou-copy-copy _icon"></view></view>
        <view class="h_box" :class="{'act': !guidetitle2}">
          <view class="ocr-g-cb">
            <view class="ocr-g-cb_item _line">识别结果有误？请将票据保持平整，拍摄时保证小票拍摄完整</view>
          </view>
          <view class="ocr-g-cp">
            <view class="dis_box">
              <view class="dis_item" v-for="(item, index) in errImgList" :key="index">
                <image class="_image" mode="widthFix" :src="item.url"></image>
                <view class="dis_t">{{ item.name }}</view>
              </view>
            </view>
          </view>
          <view class="ocr-g-cb">
            <view class="_line">请按照上述指引重新拍摄，若依然存在识别问题，请联系客户经理</view>
          </view>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        guidetitle1: true,
        guidetitle2: true,
        errImgList: [
          {
            name: '信息遮挡',
            url: '/@sources_i1/sp_mall/71o962a9-8631-4c86-a61e-df12ac328460.png',
          },
          {
            name: '票据太小',
            url: '/@sources_i1/sp_mall/7dod670f-afc1-4832-ac65-208be75396a7.png',
          },
          {
            name: '多张票据',
            url: '/@sources_i1/sp_mall/7eof6982-230f-49c3-bbd6-ad52ccadf782.png',
          },
          {
            name: '模糊不清',
            url: '/@sources_i1/sp_mall/73od610e-06f1-49d3-95b2-8589fa4409da.png',
          },
          {
            name: '票据褶皱',
            url: '/@sources_i1/sp_mall/79o069ff-410c-4774-9366-c3f54c27a229.png',
          },
          {
            name: '票据不平',
            url: '/@sources_i1/sp_mall/7foc66d6-9f55-41e6-909f-6d4e6b854ac3.png',
          },
        ],
      }
    },
    methods: {
      selectGuide(e) {
        const self = this
        const { guidetitle } = e.currentTarget.dataset
        if (guidetitle == '1') {
          this.guidetitle1 = !self.guidetitle1
        }
        if (guidetitle == '2') {
          this.guidetitle2 = !self.guidetitle2
        }
      },
    },
  }
</script>

<style lang="scss" scoped>
  @import './mc-ocr-guide.scss';
</style>
