<template>
  <view>
    <mc-head backdelta="1" homeurl="123123" :title="`${fundname}附赠权益`"></mc-head>
    <view class="rewardlist" :style="wrapStyle">
      <view class="rewardtab">
        <!--二级tab-->
        <view class="secmenu">
          <view class="prokind">
            <!-- <view class="ptab" :class="isfirtab ? 'cur' : ''"  @click="clickFun('全部',-1)" data-type="全部">{{typeName  }}</view> -->
            <view class="ptab" :class="curnum != 0 ? 'cur' : ''" @click="clickFun('types')">{{ typeName }}<view class="solidarw"></view></view>
            <view v-if="curnum==2" class="ptab cur" @click="clickFun('use')">{{ typeName1 }}<view class="solidarw"></view></view>
          </view>
          <view :class="'hover ' + (isShowHover ? 'showhover' : '')">
            <view class="hover-content">
              <text v-for="(item, index) in archtypesArr" :key="index" :class="index == curnums ? 'cur' : ''" @click="clickFun('tab', index)">{{ item.name }}</text>
            </view>
          </view>
        </view>
      </view>
      <view :class="'mask ' + (isShowHover ? 'showmask' : '')" @click="clickShowHoverFun" data-index="0"></view>
      <!--list-->
      <view class="list">
        <view v-for="(item, index) in list" :key="index" class="item" @click="gotoPage" :data-url="item.url">
          <view :class="['picbox', { disabled: item.rewardState != 0 }]">
            <image :src="item.imgURl" class="pic"></image>
          </view>
          <view :class="['con', { disabled: item.rewardState != 0 }]">
            <view class="tit">{{ item.Name }}</view>
            <view class="sectit">
              <image src="http://i1.mallcoo.cn/sp_mall//6ahc02ab-364c-4079-ba72-53752d32b624.png"></image><text>{{ item.RewardTime }}</text>
            </view>
            <view class="date" v-if="item.rewardType === 2">{{ item.usefulLife }}</view>
          </view>
          <view class="btns" v-if="item.rewardType != 1 && item.rewardState == 0">去使用</view>
          <view class="btns btnsdis" v-if="item.rewardState != 0 && item.useStateDesc != ''">{{ item.useStateDesc }}</view>
        </view>
        <view v-if="hasLoadingText" class="loadnew">{{ loadText }}</view>
        <view v-if="hasNoDataText" class="nodatanew">
          <image src="https://i1.mallcoo.cn/sp_mall/79u7ld73-1b2d-4fda-907c-fbce0a34d41c.png" class="pic" mode="widthFix"> </image>
          <view class="text">暂无奖励哦...</view>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        jifen: this.$store.getters.ext.jifen,
        curnum: 2,
        curnum1: 0,
        archtypes: [
          { status: '', name: '全部' },
          { status: 1, name: this.$store.getters.ext.jifen },
          { status: 2, name: '券' },
          { status: 3, name: '抽奖机会' },
        ],
        archtypes1: [
          { status: 0, name: '当前可用' },
          { status: 1, name: '已使用' },
          { status: 2, name: '已过期' },
        ],
        archtypesArr: [],
        pageIndex: 1,
        pageSize: 10,
        over: false,
        hasLoadingText: false,
        hasNoDataText: false,
        loadText: '',
        isOver: false,
        list: [],
        isShow: false,
        isShowHover: false,
        typeName: ' 券',
        typeName1: '当前可用',
        fundname: '',
        tabsType: 'types', //use tabs
        curnums: 2,
      }
    },
    props: {},
    computed: {
      ...mapGetters(['mid', 'domain', 'appId']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.fundname = this.$common.getCookie(`${this.$store.getters.mid}_fundname`) || '专用金'
      this.$common.setNavigationBarTitle({
        title: `${this.fundname}附赠权益`,
      })
      this.options = this.$Route.query
      this.getRewardRecord(true)
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom() {
      this.loadMore()
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage(res) {},
    methods: {
      //二级菜单筛选
      clickFun(type, index) {
        if (type == 'use') {
          //已使用，过期作废
          if (this.curnum != 2) {
            //只有券有 作废 过期已经使用状态其他没有
            this.curnum1 = 0
            this.typeName1 = this.archtypes1[0].name
            return
          }
          this.tabsType = type
          this.curnums = this.curnum1
          this.archtypesArr = this.archtypes1
          this.isShowHover = true
        } else if (type === 'types') {
          //积分 抽奖，券
          this.tabsType = type
          this.curnums = this.curnum
          this.archtypesArr = this.archtypes
          this.isShowHover = true
        } else {
          this.isShowHover = false
          this.curnums = index
          if (this.tabsType === 'use') {
            this.curnum1 = index
            this.typeName1 = this.archtypes1[index].name
          } else {
            if (this.archtypes[index].status != 2) {
              // 选择了非券之类的选项后 use 重置为全部
              this.curnums1 = 0
              this.typeName1 = this.archtypes1[0].name
            }
            this.curnum = index
            this.typeName = this.archtypes[index].name
          }
        }

        this.getRewardRecord(true)
      },
      clickShowHoverFun(type) {
        this.isShowHover = !this.isShowHover
      },
      //邀请奖励
      async getRewardRecord(first) {
        if (first) {
          this.pageIndex = 1
          this.list = []
          this.isOver = false
        }

        if (this.isOver) {
          return
        }

        uni.showLoading({
          mask: true,
          title: '加载中...',
        })
        let over = false
        let tips = ''
        const res = await this.$axios({
          url: 'api/alipaypvc/rewardRecords/getList',
          data: {
            mallId: this.mid,
            orderId: '',
            pageIndex: this.pageIndex,
            pageSize: this.pageSize,
            rewardType: this.archtypes[this.curnum]?.status,
            rewardState: this.archtypes1[this.curnum1]?.status,
          },
        })
        if (res.d?.bizCode === 1) {
          const result = res.d?.data

          if (result?.length) {
            if (result.length < this.pageSize) {
              over = true
              tips = '以上为全部'
            } else {
              tips = '正在加载中...'
            }
            result?.forEach((item) => {
              item.RewardTime = this.$common.isNullOrEmpty(item.createTime) ? '' : this.$common.dateFormat(item.createTime, 'yyyy.MM.dd HH:mm')
              item.rewardState = this.$common.isNullOrEmpty(item.rewardState) ? 0 : item.rewardState
              item.useStateDesc = this.archtypes1.find((items) => items.status === item.rewardState)?.name || ''
              switch (item.rewardType) {
                case 1: //积分
                  item.Name = `获得${item.points}${this.jifen}`
                  item.imgURl = 'http://i1.mallcoo.cn/sp_mall//62h80acb-9619-40c4-88f8-27c9ee2bcf20.png'
                  item.url = ''
                  item.usefulLife = ''
                  break
                case 2: //券
                  item.Name = `${item.couponName}`
                  item.imgURl = 'http://i1.mallcoo.cn/sp_mall//67h1028d-0307-442b-8a3d-c0e42f2e5935.png'
                  item.url = `v/coupon/mycoupon/details?couponID=${item.couponId}`
                  item.usefulLife = `使用期限：${item.yxq || ''}`
                  break
                case 3: //抽奖
                  item.Name = item.biName
                  item.imgURl = 'http://i1.mallcoo.cn/sp_mall//61he0e75-bf69-4788-89bd-bcb22e7bad16.png'
                  item.url = !this.$common.isNullOrEmpty(item.gameUrl) ? item.gameUrl : `${this.domain}a/lottery/${this.mid}/?biid=${item.lotteryId}&_needLogin=1`
                  item.usefulLife =
                    this.$common.isNullOrEmpty(item.eStartTime) || this.$common.isNullOrEmpty(item.eEndTime) ? '' : this.$common.dateFormat(item.eStartTime, 'yyyy.MM.dd') + '-' + this.$common.dateFormat(item.eEndTime, 'yyyy.MM.dd')
                  break
              }
            })
            const list = this.list.concat(result)
            const pageIndex = ++this.pageIndex
            this.list = list
            this.pageIndex = pageIndex
            this.isOver = over
            this.hasLoadingText = true
            this.loadText = tips
            this.hasNoDataText = false
          } else {
            this.isOver = true
            this.hasLoadingText = this.pageIndex !== 1
            this.loadText = '以上为全部'
            this.hasNoDataText = this.pageIndex == 1
          }

          uni.hideLoading()
        } else {
          uni.hideLoading()
          uni.showToast({
            icon: 'none',
            image: 'https://i1.mallcoo.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png',
            title: '加载超时',
          })
        }
      },

      loadMore() {
        this.getRewardRecord(false)
      },

      onShareTimeline: function () {
        return {
          title: this.posterdata.title,
        }
      },
    },
  }
</script>
<style>
  page {
    background: #fff;
    height: 100vh;
  }
</style>
<style lang="scss" scoped>
  .rewardtab {
    position: relative;
    z-index: 10;
  }

  .retabbox {
    display: flex;
    padding: 30rpx 150rpx;
    background: #fff;

    text {
      text-align: center;
      color: $level2-font-color;
      font-size: $h4-font-size;
      flex: 1;
      position: relative;

      &.cur {
        font-weight: $font-weight-bold;
        color: $level1-font-color;

        &:after {
          content: '';
          position: absolute;
          bottom: -30rpx;
          left: 50%;
          transform: translate(-50%, 0);
          width: 40rpx;
          height: 6rpx;
          border-radius: 8rpx;
          background: $theme-color;
        }
      }
    }
  }

  .secmenu {
    position: relative;
    .prokind {
      display: flex;
      padding: 20rpx 32rpx;
      background: #fff;
      border-top: 1rpx $border-gray-color solid;

      .ptab {
        font-size: 28rpx;
        padding: 0 14rpx;
        height: 56rpx;
        line-height: 56rpx;
        display: block;
        flex: 1;
        max-width:320rpx;
        white-space: nowrap;
        background: $bg-gray-color;
        border-radius: 28rpx;
        text-align: center;
        margin-right: 30rpx;
        .solidarw {
          display: inline-block;
          border: transparent solid;
          border-top-color: #aaa;
          border-width: 12rpx 8rpx 12rpx 8rpx;
          margin: 8rpx 0 0 10rpx;
          vertical-align: middle;
        }
        &.cur {
          background: rgba(254, 242, 223, 0.8);
          color: $theme-color;
          .solidarw {
            border-top-color: $theme-color;
          }
        }
      }
    }

    .hover {
      position: absolute;
      width: 100%;
      background-color: #fff;
      top: 95rpx;
      display: none;
      padding: 15rpx 32rpx;
      border-radius: 0 0 16rpx 16rpx;
      .hover-content {
        display: flex;
        flex-wrap: wrap;
        width: 100%;
        text {
          font-size: 28rpx;
          padding: 0 14rpx;
          height: 56rpx;
          line-height: 56rpx;
          width: 208rpx;
          margin: 20rpx 0rpx;
          margin-right: 30rpx;
          white-space: nowrap;
          background: $bg-gray-color;
          border-radius: 28rpx;
          text-align: center;

          &.cur {
            background: rgba(254, 242, 223, 0.8);
            color: $theme-color;
          }
        }

        text:nth-child(3) {
          margin-right: 0;
        }
      }
    }
  }

  .mask {
    width: 100%;
    height: 100%;
    height: 100vh;
    position: fixed;
    top: 0;
    bottom: 0;
    left: 0;
    right: 0;
    background-color: rgba(0, 0, 0, 0.4);
    z-index: 1;
  }
  .showmask,
  .showhover {
    display: block !important;
  }
  .rewardlist .list {
    padding: 24rpx;

    .item {
      margin-bottom: 24rpx;
      background: #fff;
      border-radius: 32rpx;
      padding: 32rpx 40rpx 32rpx 20rpx;
      display: flex;
      align-items: center;
      height: 184rpx;
      box-shadow: 0 0 32px 0 rgba(0, 0, 0, 0.06);

      .picbox {
        margin-right: 24rpx;
        width: 120rpx;
      }

      .pic {
        display: block;
        width: 80rpx;
        height: 80rpx;
        margin: 0 auto;
      }

      .con {
        width: calc(100% - 280rpx);
        .tit {
          font-size: 34rpx;
          font-weight: bold;
          margin-bottom: 8rpx;
          @extend %ellipsis;
        }

        .sectit {
          color: $level2-font-color;
          image {
            width: 24rpx;
            height: 24rpx;
            vertical-align: middle;
            margin-right: 10rpx;
          }
        }

        .date {
          font-size: 24rpx;
          color: $level2-font-color;
          margin-top: 16rpx;
          @include ellipsis(2);
        }
      }
      .btns {
        height: 56rpx;
        width: 120rpx;
        line-height: 56rpx;
        text-align: center;
        border-radius: 28rpx;
        background-image: linear-gradient(135deg, #f5a623 0%, #ff722b 100%);
        color: #fff;
        font-size: 26rpx;
        font-weight: 500;
      }
      .btnsdis {
        background: #f2f2f2;
        font-size: 22rpx;
        color: #6b6b6b;
        border-radius: 8rpx;
      }
    }
    .disabled {
      opacity: 0.5;
    }
  }

  /*没数据*/
  .nodatanew {
    .pic {
      display: block;
      width: 250rpx;
      height: 250rpx;
      margin: 185rpx auto 45rpx;
    }

    .text {
      color: $level2-font-color;
      font-size: $h4-font-size;
      text-align: center;
    }

    .s_btn_lg {
      width: 65%;
      margin-top: 72rpx;
      font-weight: $font-weight-bold;
    }
  }
</style>
