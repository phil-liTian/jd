<template>
  <view>
    <mc-head backdelta="1" homeurl="123123" title="权益详情"></mc-head>
    <view class="privdetail" :style="wrapStyle">
      <!--tab滑动-->
      <view class="pswiper">
        <swiper class="swiper-block" previous-margin="140px" next-margin="140px" :current="privilegeData.curRight" @change="swiperChange">
          <block v-for="(item, index) in privilegeData.MemberPrivilegeList" :key="index">
            <swiper-item :class="'swiper-item ' + (privilegeData.curRight == index ? 'active' : '')">
              <view class="inner">
                <view class="pic">
                  <image mode="aspectFill" :src="item.IconUrl" class="slide-image"></image>
                </view>
                <view class="tit">{{ item.Title }}</view>
              </view>
            </swiper-item>
          </block>
        </swiper>
        <view class="cursectit">{{ privilegeData.curRightName }}</view>
      </view>

      <!--权益说明-->
      <view :class="'pcontent ' + (privilegeData.PrivilegeType == 1 ? 'pcHgt1' : 'pcHgt2')">
        <view class="tit">权益说明</view>
        <view class="word">
          <mc-richtext :text="privilegeData.Content" class="xheditorReset"></mc-richtext>
        </view>
      </view>
      <!--权益类型为1时不显示查看按钮-->
      <view class="flm-footer" v-if="privilegeData.PrivilegeType != 1 && privilegeData.LinkUrl">
        <view class="s_btn_lg" @click="gotoPage" :data-url="privilegeData.LinkUrl">去查看</view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        privilegeData: {
          //权益列表数据
          MemberPrivilegeList: [],
          //当前权益副标题
          curRightName: '',
          //当前权益索引
          curRight: '',
          //当前权益详情字段
          Content: '',
          //权益类型
          PrivilegeType: '',
          //跳转地址
          LinkUrl: '',
        },
        //用户信息
        userData: {},
      }
    },

    computed: {
      ...mapGetters(['mid', 'domain']),
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      const { id, MemberCardConfigID } = options
      this.userData.ID = id
      this.userData.MemberCardConfigID = MemberCardConfigID
      this.getUserPrivilege(MemberCardConfigID)
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {},

    methods: {
      //权益swiper
      swiperChange(e) {
        const curidx = e.detail.current
        const privilegeData = this.privilegeData
        privilegeData.curRight = curidx
        privilegeData.curRightName = privilegeData.MemberPrivilegeList[curidx].SubTitle
        privilegeData.Content = privilegeData.MemberPrivilegeList[curidx].Content
        privilegeData.PrivilegeType = privilegeData.MemberPrivilegeList[curidx].PrivilegeType
        privilegeData.LinkUrl = privilegeData.MemberPrivilegeList[curidx].ThirdPrivilegeUrl
        this.privilegeData = privilegeData
      },

      //获取会员权益列表
      async getUserPrivilege(MemberCardConfigID) {
        const res = await this.$axios({
          url: 'api/memberight/user/getAvailablePrivileges',
          data: {
            MallId: this.mid,
            MemberCardConfigID: MemberCardConfigID,
          },
        })
        if (res.m === 1 && res.d.bizCode === 1) {
          const result = res.d.data
          const privilegeData = this.privilegeData
          const userData = this.userData
          result.map((item) => {
            item.IconUrl = item.IconUrl ? this.$common.formatImgUrl(item.IconUrl, 200, 200, 1, 100, '_raw') : 'https://i1.mallcoo.cn/sp_mall/7727s390-febe-4648-b597-e2f09b3c9f96.png'
          })

          //自动跳转至相应的权益
          const idx = result.findIndex((item) => {
            return item.ID == userData.ID
          })
          privilegeData.curRightName = result[idx].SubTitle
          privilegeData.curRight = idx
          privilegeData.Content = result[idx].Content
          privilegeData.LinkUrl = result[idx].ThirdPrivilegeUrl
          privilegeData.PrivilegeType = result[idx].PrivilegeType
          privilegeData.MemberPrivilegeList = result

          this.privilegeData = privilegeData
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  .privdetail {
    height: 100vh;
    .pswiper {
      .swiper-block {
        width: 100%;
        height: 260rpx !important;
        padding-top: 32rpx;
        .swiper-item {
          display: flex;
          justify-content: center;
          align-items: center;
          transition: all 0.3s ease-in-out;
          text-align: center;
          opacity: 0.7;
          .pic {
            background: rgba(#fff, 0.7);
            border-radius: 16rpx;
            width: 130rpx;
            height: 130rpx;
            display: flex;
            justify-content: center;
            align-items: center;
            margin: 0 auto 20rpx;
            image {
              width: 60rpx;
              height: 60rpx;
              margin: 0 auto;
              vertical-align: middle;
            }
          }
          .tit {
            font-weight: $font-weight-medium;
            color: $level1-font-color;
            margin-top: 16rpx;
          }
          &.active {
            opacity: 1;
            .pic {
              transform: scale(1.2);
            }
            .tit {
              font-size: 32rpx;
              margin-top: 40rpx;
              max-width: 6em;
              @extend %ellipsis;
              padding: 0 12rpx;
            }
          }
        }
      }
      .cursectit {
        text-align: center;
        color: $level1-font-color;
        padding: 0 $padlr_normal;
      }
    }

    .pcontent {
      box-shadow: 0 2rpx 32rpx 0 rgba(0, 0, 0, 0.06);
      background: #fff;
      border-radius: 16rpx;
      margin: 50rpx 32rpx 0;
      padding: 40rpx 32rpx;
      position: relative;
      &.pcHgt1 {
        height: calc(100% - 400rpx);
      }
      &.pcHgt2 {
        height: calc(100% - 480rpx - var(--safe-bottom));
      }
      &:before {
        content: '';
        position: absolute;
        top: -46rpx;
        left: 50%;
        transform: translate(-50%, 0);
        border: transparent solid;
        border-bottom-color: #fff;
        border-width: 24rpx 20rpx;
      }
      .tit {
        color: $level2-font-color;
        font-size: 28rpx;
        margin-bottom: 20rpx;
      }
      .word {
        font-size: 28rpx;
        overflow-y: scroll;
        height: calc(100% - 50rpx);
      }
    }
    .flm-footer {
      position: fixed;
      width: 100%;
      bottom: 0;
      left: 0;
      padding: 0 $padlr_normal calc(18rpx + var(--safe-bottom));
      .s_btn_lg {
        height: 80rpx;
        line-height: 80rpx;
        font-size: 32rpx;
      }
    }
  }
</style>
