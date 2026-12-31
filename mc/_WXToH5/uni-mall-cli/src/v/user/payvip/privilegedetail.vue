<template>
  <view>
    <mc-head title="会员权益" backgroundValue="transparent"></mc-head>
    <view class="padb60 gl_hd" :style="wrapStyle">
      <view class="storedinner">
        <!--tab滑动-->
        <view class="cservice_swiper">
          <swiper class="swiper-block" previous-margin="120px" next-margin="120px" :current="swiperIndex" @change="swiperChange">
            <swiper-item :class="['swiper-item', { active: swiperIndex == index }]" v-for="(item, index) in privilegeList" :key="index">
              <view class="inner">
                <view class="sitem">
                  <image mode="widthFix" :src="item.Photo" class="slide-image"></image>
                </view>
                <view class="name"> {{ item.Name }}</view>
              </view>
            </swiper-item>
          </swiper>
          <!--领取进度-->
          <view class="getprogress" v-if="detaildata.SubName != '' || (detaildata.IsShowCardLevelOnPrivilege && detaildata.SupportCardList.length > 0) || (detaildata.ProgressBarVisible && detaildata.MemberPlusStatus == 2)">
            <view v-if="detaildata.SubName != ''" class="taC font14">{{ detaildata.SubName }}</view>
            <view class="tprogress dis_flex" v-if="detaildata.ProgressBarVisible && detaildata.MemberPlusStatus == 2">
              <text class="label">领取进度 {{ detaildata.ReceiveCount }}/{{ detaildata.ProgressBarCount }}</text>
              <view class="progress">
                <view class="progress_num" :style="'width:' + detaildata.width + ';'"></view>
              </view>
            </view>
          </view>
        </view>
        <!--权益说明-->
        <view :class="['listitem', { padbtn: detaildata.showBottomBtn }]">
          <view class="mpboxes">
            <view class="tit">权益说明</view>
            <view class="configbox">
              <mc-richtext :text="detaildata.Content"></mc-richtext>
            </view>
          </view>
        </view>
      </view>
      <!--固底按钮-->
      <!--固底按钮 付费会员状态，1:从未；2:生效中；3:已过期；4:已冻结-->
      <view class="c_fixedbtn">
        <button v-if="detaildata.MemberPlusStatus == 2 && (detaildata.BottomMenuVisible || detaildata.PrivilegeType == 5)" @tap="gotoPage" :data-url="detaildata.BottomMenuUrl">{{ detaildata.BottomMenuName }}</button>
        <button v-if="detaildata.MemberPlusStatus == 1" @tap="gotoPage" :data-url="detaildata.confirmurl">立即开通{{ memberCardName }}</button>
        <button v-else-if="detaildata.MemberPlusStatus == 3" @tap="gotoPage" :data-url="detaildata.confirmurl">马上激活</button>
        <button v-if="detaildata.MemberPlusStatus == 5">{{ detaildata.CardLevelName }}于{{ detaildata.EnableTime }}生效</button>
      </view>
    </view>
  </view>
</template>

<script>
  import mcRichtext from '../../../components/mc-richtext/mc-richtext.vue'
  export default {
    components: { mcRichtext },
    data() {
      return {
        indicatorDots: false,
        autoplay: false,
        interval: 5000,
        duration: 1000,
        privilegeList: [],
        privilegeID: '',
        swiperIndex: 0,
        detaildata: {
          SubName: '',
          ProgressBarCount: '',
          ReceiveCount: '',
          ProgressBarVisible: false,
          MemberPlusStatus: 0,
          IsShowCardLevelOnPrivilege: false,
          SupportCardList: [],
          Content: '',
          showBottomBtn: '',
          BottomMenuName: '',
          BottomMenuUrl: '',
          BottomMenuVisible: false,
          PrivilegeType: 0,
          confirmurl: '',
          EnableTime: '',
        },
        memberCardName: '付费会员',
        cardLevelId: '',
        wrapStyle: '',
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.options = this.$Route.query
      this.privilegeID = this.$common.isNullOrEmpty(this.options.id) ? '' : this.options.id
      this.cardLevelId = this.options.cardlevelid || ''
      this.getdata()
    },
    methods: {
      //获取数据
      async getdata() {
        const postData = {
          MallID: this.$store.getters.mid,
        }
        //没有卡等级的时候获取所有权益 有的时候根据卡级别获取对应权益
        let url = `${process.env.VUE_APP_API_VIP}/MemberPlus/GetAll`
        if (!this.$common.isNullOrEmpty(this.cardLevelId)) {
          postData.CardLevelID = this.cardLevelId
          url = `${process.env.VUE_APP_API_VIP}/MemberPlus/GetByCardLevelID`
        }
        const res = await this.$axios({
          url: url,
          data: postData,
        })
        if (res.m === 1) {
          if (res?.d?.PrivilegeList) {
            const result = res.d
            result.PrivilegeList.sort((a, b) => {
              return a.Rank < b.Rank ? 1 : -1
            })
            const privilegeID = this.privilegeID == null || this.privilegeID <= 0 ? result.PrivilegeList[0].ID : this.privilegeID //获取选中得权益下表
            let index = 0
            result.PrivilegeList.forEach((item, indexs) => {
              if (item.ID == privilegeID) {
                index = indexs
              }
              item.Photo = this.$common.formatImgUrl(item.Photo, 40, 40, 3, 80, '_raw')
            })
            console.log(index + 'ddddddddggggg')
            this.swiperIndex = index
            this.privilegeID = privilegeID
            this.memberCardName = result.Title
            this.privilegeList = result.PrivilegeList
            this.getPrivilegeDetail()
          }
        }
      },
      //获取某权益信息
      async getPrivilegeDetail() {
        const postData = {
          MallID: this.$store.getters.mid,
          PrivilegeID: this.privilegeID,
        }
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_VIP}/MemberPlus/GetPrivilegeDetail`,
          data: postData,
        })
        if (res.m === 1) {
          if (res?.d) {
            const result = res.d
            result.SupportCardList = result.SupportCardList.split(',')
            let width = ''
            if (result.ProgressBarVisible && result.MemberPlusStatus == 2) {
              width = Math.round(((result.ReceiveCount / result.ProgressBarCount) * 10000) / 100.0 > 100 ? 100 : ((result.ReceiveCount / result.ProgressBarCount) * 10000) / 100.0) + '%'
            }

            result.width = width
            result.Content = this.$common.formatRichText(result.Content)
            let confirmurl = ''
            if (result.MemberPlusStatus == 1 || result.MemberPlusStatus == 3) {
              confirmurl = `/v/user/payvip/order`
            }
            if (result.MemberPlusStatus == 2 && result.PrivilegeType == 5 && result?.AutoMarketingRules?.length > 0) {
              result.BottomMenuUrl = result?.AutoMarketingRules[0].Url
              result.BottomMenuName = '立即查看'
            }

            if (this.$common.isNullOrEmpty(result.SubName)) {
              result.SubName = ''
            }
            if (result.MemberPlusStatus == 1 || result.MemberPlusStatus == 5 || result.MemberPlusStatus == 3 || (result.MemberPlusStatus == 2 && (result.BottomMenuVisible || result.PrivilegeType == 5))) {
              result.showBottomBtn = true
            }

            if (!this.$common.isNullOrEmpty(result.EnableTime)) {
              result.EnableTime = this.$common.dateFormat(result.EnableTime, 'yyyy-MM-dd')
            }
            result.confirmurl = confirmurl
            this.detaildata = result
          }
        }
      },
      swiperitembtn(e) {
        const index = e.currentTarget.dataset.index
        if (this.swiperIndex === index) {
          return false
        } else {
          this.swiperIndex = index
          this.privilegeID = this.privilegeList[index].ID
          this.getPrivilegeDetail()
        }
      },
      //swiper
      swiperChange(e) {
        const index = e.detail.current
        this.swiperIndex = e.detail.current
        this.privilegeID = this.privilegeList[index]?.ID
        this.getPrivilegeDetail()
      },
    },
  }
</script>

<style lang="scss">
  @import './assets/common';

  .gl_hd::before {
    height: 656rpx;
  }

  .swiper-block {
    width: 100%;
    display: flex;
    align-items: center;
    height: 180rpx;
  }

  .swiper-item {
    width: calc(100% / 3) rpx;
    height: 180rpx;
    opacity: 0.6;
    display: flex;
    align-items: center;
    justify-content: center;
    .inner {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      height: 180rpx;
      width: 200rpx;
    }

    .name {
      color: #cfab7d;
      text-align: center;
      line-height: 32rpx;
    }
  }

  .cservice_swiper {
    width: 100%;
    .sitem {
      background-color: #2d333e;
      border-radius: 60rpx;
      width: 120rpx;
      height: 120rpx;
      margin-bottom: 17rpx;
      display: flex;
      align-items: center;
      justify-content: center;
    }
  }

  .active {
    opacity: 1;
  }

  .slide-image {
    height: 120rpx;
    width: 120rpx;
    margin: 0 auto;
    z-index: 1;
    vertical-align: middle;
    border-radius: 60rpx;
  }

  .getprogress {
    color: #cfab7d;
    border-radius: 16rpx;
    padding: 32rpx;

    .font14 {
      margin-bottom: 14rpx;
    }

    .tabs {
      display: flex;
      align-items: center;
      justify-content: center;
      flex-wrap: wrap;

      text {
        border: 2rpx #c29d6d solid;
        border-radius: 10rpx;
        padding: 2rpx 10rpx;
        font-size: 20rpx;
        margin: 10rpx 6rpx;
        word-break: break-all;
      }
    }

    .tprogress {
      font-size: 20rpx;
      margin-top: 20rpx;
      justify-content: center;

      .label {
        margin-right: 16rpx;
        white-space: nowrap;
      }

      .progress {
        width: 378rpx;
        height: 17rpx;
        background: #555;
        border-radius: 8.5rpx;
        position: relative;
      }

      .progress_num {
        position: absolute;
        top: 0;
        left: 0;
        height: 16rpx;
        background-image: linear-gradient(-132deg, #ffcd8e 0%, #c29d6d 100%);
        border-radius: 20rpx;
      }
    }
  }

  .configbox {
    color: #444;
    line-height: 40rpx;
    text-align: justify;
    font-size: 28rpx;
    word-break: break-all;

    image {
      max-width: 100%;
    }
  }

  .c_fixedbtn {
    background: #fff;
    padding: 16rpx 32rpx;
    position: fixed;
    bottom: 0;
    left: 0;
    width: 100%;
    padding-bottom: calc(16rpx + var(--safe-bottom)) !important;
    box-shadow: 0px -2px 32px 0px rgba(0, 0, 0, 0.08);
    z-index: 1;

    button {
      background-image: linear-gradient(-44deg, #1d1a1b 0%, #2b2a2e 100%);
      border-radius: 44rpx;
      color: #e3c092;
      font-size: 32rpx;
      width: 100%;
      height: 80rpx;
      line-height: 80rpx;
      font-weight: 500;
    }
  }

  .listitem {
    position: relative;
    margin-top: 32rpx;
    padding: 32rpx;
    min-height: 755rpx;
    padding-bottom: calc(16rpx + var(--safe-bottom));

    &::before,
    &::after {
      content: '';
      width: 0;
      height: 0;
      left: calc((100% - 64rpx) / 2);
      top: -40rpx;
      border: 20rpx solid;
      position: absolute;
      border-color: transparent transparent white;
    }
  }

  .mpboxes {
    color: #999;
    font-size: 28rpx;
  }

  .padbtn {
    padding-bottom: calc(200rpx + var(--safe-bottom));
  }
</style>
