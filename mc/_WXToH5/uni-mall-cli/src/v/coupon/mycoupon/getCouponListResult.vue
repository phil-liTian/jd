<template>
  <view>
    <!-- 顶部导航 -->
    <mc-head title="领取结果"></mc-head>
    <!-- 主体内容 -->
    <view class="padb60 pagebottom190" :style="wrapStyle + ';'">
      <view v-if="refCouponRecordListSuc.length > 0 || refCouponRecordListFail.length > 0">
        <image v-if="isShowRec" :data-url="imgHeadUrl" @click="gotoPage" :src="imgHeadSrc" mode="widthFix" class="apic"></image>
        <view style="padding: 24rpx 32rpx">
          <view v-for="(item, index) in refCouponRecordListSuc" :key="index" class="event_bar">
            <view :class="'ptag ' + item.icon">{{ item.typeName }}</view>
            <view class="cinner">
              <view class="cinner-con">
                <view class="pics">
                  <template v-for="(imgItem, imgIndex) in item.LogoList">
                    <view v-if="imgIndex < 3" :key="imgIndex" :class="'img ' + (imgItem.isDefaultPics ? 'pics-default' : '') + ' ' + (item.LogoList.length == 1 ? 'pics-only' : '')">
                      <image :src="imgItem.url"></image>
                    </view>
                  </template>
                </view>
                <view class="inner">
                  <view class="event_title" v-if="item.CVRName">{{ item.CVRName }}</view>
                  <view class="event_sub" v-if="item.SubTitle">{{ item.SubTitle }}</view>
                  <view class="event_time" v-if="item.TermOfValidity">{{ item.TermOfValidity }}</view>
                </view>
                <view class="f-green">{{ item.StateText }}</view>
              </view>
            </view>
          </view>
          <view v-for="(item, index) in refCouponRecordListFail" :key="index" class="event_bar">
            <view :class="'ptag disabled ' + item.icon">{{ item.typeName }}</view>
            <view class="cinner">
              <view class="cinner-con">
                <view class="pics">
                  <template v-for="(imgItem, imgIndex) in item.LogoList">
                    <view v-if="imgIndex < 3" :key="imgIndex" :class="'disabled img ' + (imgItem.isDefaultPics ? 'pics-default' : '') + ' ' + (item.LogoList.length == 1 ? 'pics-only' : '')">
                      <image :src="imgItem.url"></image>
                    </view>
                  </template>
                </view>
                <view class="inner">
                  <view class="event_title" v-if="item.CVRName">{{ item.CVRName }}</view>
                  <view class="event_sub" v-if="item.SubTitle">{{ item.SubTitle }}</view>
                  <view class="event_time" v-if="item.TermOfValidity">{{ item.TermOfValidity }}</view>
                </view>
                <view class="f_color999">{{ item.StateText }}</view>
              </view>
            </view>
          </view>
        </view>
        <view class="fixb_btn">
          <button class="btn2" @click="gotoPage" data-url="v/coupon/mycoupon/index">去券包查看</button>
        </view>
      </view>
      <view class="result" v-if="isShowNodata">
        <view class="infoendMain">
          <view class="infoend-top infoend-fail">
            <view class="infoend-top-img"></view>
            <view class="infoend-statu">{{ msg }}</view>
            <view class="infoend-tips">请联系商场工作人员</view>
          </view>
          <view class="result-foot">
            <button class="s_btn_lg font16" data-url="v/coupon/mycoupon/index" @click="gotoPage">去券包查看</button>
          </view>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  const CUtil = require('../utils/index.js')
  export default {
    components: {},
    data() {
      return {
        // 查询参数
        frozenID: '',
        guid: '',

        // 会员卡号
        cardNumber: '',
        // 会员昵称
        nickName: '',
        // 会员手机号
        phoneNumber: '',
        // 会员ID
        userId: '',

        // 券领取成功列表
        refCouponRecordListSuc: [],
        // 券领取失败列表
        refCouponRecordListFail: [],
        // 无数据UI显示隐藏控制
        isShowNodata: false,
        // 无数据提示文案
        msg: '',
        // 推荐信息是否显示
        isShowRec: false,
        // 推荐信息图片地址
        imgHeadSrc: '',
        // 推荐信息跳转地址
        imgHeadUrl: '',
      }
    },
    computed: {
      ...mapGetters(['mid']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad() {
      const options = this.$Route.query
      this.frozenID = decodeURIComponent(options.id || 4204)
      this.guid = decodeURIComponent(options.guid || '524eac9e7d75d1e0')

      // 判断用户是否登录
      if (!this.$common.isLogin()) {
        const url = `v/coupon/mycoupon/getCouponListResult?id=${this.frozenID}&guid=${this.guid}`
        this.$common.goAuthPage({ url })
        return
      }

      this.getUserForOpen()
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {},
    methods: {
      // 获取用户会员信息
      async getUserForOpen() {
        const [err, res] = await this.$axios({
          url: `${process.env.VUE_APP_API_COUPON}/MyCoupon/GetUserForOpen`,
          data: {
            MallID: this.mid,
          },
        })
          .then((res) => [null, res])
          .catch((err) => [err, null])
        if (res) {
          if (res.m === 1 && res.d != null) {
            this.cardNumber = res.d.CardNo
            this.nickName = res.d.NickName
            this.phoneNumber = res.d.Mobile
            this.userId = res.d.UID
            this.getListData()
            this.Sa = {
              ...this.Sa,
              id: this.frozenID,
            }
          } else {
            this.isShowNodata = true
            this.msg = res.e || ''
          }
        }
        if (err) {
          this.isShowNodata = true
          this.msg = err.e || ''
        }
      },

      // 获取领取券列表
      async getListData() {
        const [err, res] = await this.$axios({
          url: 'a/catcoupon/API/MyCoupon/ReceiveAllCouponResult',
          data: {
            MallID: this.mid,
            ID: this.frozenID,
            GUID: this.guid,
            CardNumber: this.cardNumber,
            NickName: this.nickName,
            PhoneNumber: this.phoneNumber,
            UserID: this.userId,
          },
        })
          .then((res) => [null, res])
          .catch((err) => [err, null])
        if (res) {
          if (res.m === 1 && res.d != null) {
            const result = res.d
            let refCouponRecordListSuc = []
            let refCouponRecordListFail = []
            this.recommend()

            //领取成功列表
            if (result.SuccessList.length > 0) {
              result.SuccessList.forEach(function (item, index) {
                result.SuccessList[index].typeName = CUtil.GetCouponTypeName(item.Type)
                result.SuccessList[index].icon = CUtil.GetCouponTypeIcon(item.Type)
                result.SuccessList[index].StateText = CUtil.GetCouponResult(item.DescID)

                if (item.Type != 5) {
                  result.SuccessList[index].LogoList = result.SuccessList[index].LogoList || []

                  if (result.SuccessList[index].LogoList.length == 0) {
                    result.SuccessList[index].LogoList.push({
                      url: item.Type == 5 ? 'https://i1.mallcoo.cn/sp_mall/6cxbp8fd-8404-44dc-993e-83c21e4b38f0.png' : 'https://i1.mallcoo.cn/sp_mall/65x4peed-320f-4bb3-9bf2-4b01b7bd3ec2.png',
                      isDefaultPics: true,
                    })
                  } else {
                    const w = result.SuccessList[index].LogoList.length == 1 ? 80 : 72
                    const h = w
                    result.SuccessList[index].LogoList.forEach((m, j) => {
                      result.SuccessList[index].LogoList[j] = {
                        url: this.$common.formatImgUrl(m, w, h),
                        isDefaultPics: false,
                      }
                    })
                  }
                } else {
                  result.SuccessList[index].LogoList = []
                  result.SuccessList[index].LogoList.push({
                    url: item.Type == 5 ? 'https://i1.mallcoo.cn/sp_mall/6cxbp8fd-8404-44dc-993e-83c21e4b38f0.png' : 'https://i1.mallcoo.cn/sp_mall/65x4peed-320f-4bb3-9bf2-4b01b7bd3ec2.png',
                    isDefaultPics: true,
                  })
                }
              })
              refCouponRecordListSuc = refCouponRecordListSuc.concat(result.SuccessList)
            }

            //领取失败列表
            if (result.FaileList.length > 0) {
              result.FaileList.forEach(function (item, index) {
                result.FaileList[index].typeName = CUtil.GetCouponTypeName(item.Type)
                result.FaileList[index].icon = CUtil.GetCouponTypeIcon(item.Type)
                result.FaileList[index].StateText = CUtil.GetCouponResult(item.DescID)

                if (item.Type !== 5) {
                  result.FaileList[index].LogoList = result.FaileList[index].LogoList || []

                  if (result.FaileList[index].LogoList.length == 0) {
                    result.FaileList[index].LogoList.push({
                      url: item.Type == 5 ? 'https://i1.mallcoo.cn/sp_mall/6cxbp8fd-8404-44dc-993e-83c21e4b38f0.png' : 'https://i1.mallcoo.cn/sp_mall/65x4peed-320f-4bb3-9bf2-4b01b7bd3ec2.png',
                      isDefaultPics: true,
                    })
                  } else {
                    const w = result.FaileList[index].LogoList.length == 1 ? 80 : 72
                    const h = w
                    result.FaileList[index].LogoList.forEach((m, j) => {
                      result.FaileList[index].LogoList[j] = {
                        url: this.$common.formatImgUrl(m, w, h),
                        isDefaultPics: false,
                      }
                    })
                  }
                } else {
                  result.FaileList[index].LogoList = []
                  result.FaileList[index].LogoList.push({
                    url: item.Type == 5 ? 'https://i1.mallcoo.cn/sp_mall/6cxbp8fd-8404-44dc-993e-83c21e4b38f0.png' : 'https://i1.mallcoo.cn/sp_mall/65x4peed-320f-4bb3-9bf2-4b01b7bd3ec2.png',
                    isDefaultPics: true,
                  })
                }
              })
              refCouponRecordListFail = refCouponRecordListFail.concat(result.FaileList)
            }

            this.refCouponRecordListSuc = refCouponRecordListSuc
            this.refCouponRecordListFail = refCouponRecordListFail
          } else {
            this.errorHandle(res)
          }
        }
        if (err) {
          this.errorHandle(err)
        }
      },

      // 错误处理
      errorHandle(err) {
        let msg = ''

        switch (err.m) {
          case 3:
            msg = '服务器错误(01)'
            break

          case 613:
            msg = '服务器错误(02)'
            break

          case 669:
            msg = '优惠券已被领取'
            break

          case 625:
            msg = '优惠券已发完'
            break

          default:
            msg = err.e
        }

        this.isShowNodata = true
        this.msg = msg
      },

      // 获取推荐信息
      async recommend() {
        const res = await this.$axios({
          url: 'api/content/Recommend/GetRecommend',
          data: {
            RefID: this.frozenID,
            MallID: this.mid,
            ModuleID: 4,
            SubModuleID: 41,
          },
        })
        if (res.d != null && res.d.Photo != '') {
          this.isShowRec = true
          this.imgHeadSrc = this.$common.formatImgUrl(res.d.Photo, 710, 360, 3, 80, '_raw')
          this.imgHeadUrl = res.d.ResUrl
        }
      },
    },
  }
</script>

<style lang="scss">
  page {
    min-height: 100vh;
  }
</style>
<style lang="scss" scoped>
  @import '/assets/coupon.scss';
  .apic {
    width: 100%;
  }
  .infoendMain {
    .infoend-top {
      padding-top: 150rpx;
      text-align: center;
      &.infoend-fail {
        .infoend-top-img {
          background: url('https://i1.mallcoo.cn/sp_mall/72scj671-1c54-4c3b-98d9-fac6dc5c5393.png');
          background-size: 100% 100%;
        }
        .infoend-statu {
          color: $redtip-color;
        }
      }
      .infoend-top-img {
        width: 128rpx;
        height: 128rpx;
        border-radius: 70rpx;
        background: url('https://i1.mallcoo.cn/sp_mall/7fs7jc28-12e8-4481-9cd6-805f08c861f4.png');
        background-size: 100% 100%;
        margin: 0 auto;
        font-size: 100rpx;
      }
      .infoend-statu,
      .infoend-tips {
        text-align: center;
        width: 80%;
        margin: 30rpx auto 0;
      }
      .infoend-statu {
        font-size: $h3-font-size;
        color: $common-color;
      }
      .infoend-tips {
        margin-top: 20rpx;
        font-size: $h4-font-size;
        color: $gray-300;
        line-height: 40rpx;
      }
    }
  }
  .result-foot {
    .s_btn_lg {
      width: 310rpx;
      margin-top: 104rpx;
    }
  }
</style>
