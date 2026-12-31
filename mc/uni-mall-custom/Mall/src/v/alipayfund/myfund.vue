<template>
  <view>
    <mc-head backdelta="1" homeurl="123" :title="`我的${fundname}`" backgroundValue="transparent"></mc-head>
    <view class="storedlist gl_hd" :style="wrapStyle">
      <view class="storedinner">
        <!-- 卡类型选择 -->
        <view class="tabs" id="top">
          <view v-for="(item, index) in tabsData" :key="index" :class="'citem dis_flex ' + (item.cur ? 'cur' : '')" @click="HandletabsBtn" :data-index="index">
            <view class="tabs_btn">{{ item.Name }}</view>
          </view>
        </view>
        <!-- 卡列表 -->
        <scroll-view scroll-y class="list" v-if="showView" :style="'height:' + windowHeight + 'px;'">
          <block v-if="list.length > 0">
            <view v-for="(itemlist, itemlistidx) in list" :key="itemlistidx" class="item" v:for-index="itemlistidx">
              <image class="bgimg" :src="itemlist.bgImgUrl"></image>
              <image class="btnimg" src="https://i1.mallcoo.cn/sp_mall/73j0m643-aa35-470c-84e3-d69d37e4447b.png"></image>

              <view class="infor-box">
                <view class="inf_tit">{{ itemlist.templateName }}</view>
                <view class="inf_rig">
                  <template v-if="currentTabsIndex == 1">
                    <view class="inf_rig_invalid">已失效</view>
                  </template>
                  <template v-else>
                    <view class="num">可用余额（元）</view>
                    <view class="price">{{ itemlist.overAmount }}</view>
                  </template>
                </view>
              </view>
              <view class="invalid" v-if="currentTabsIndex == 1"></view>
              <view class="btm">
                <template v-if="currentTabsIndex == 1">
                  <view class="">已于{{ itemlist.expireTime }}失效</view>
                </template>
                <template v-else>
                  <view class="btn" :data-url="`v/alipayfund/fundDetails?id=${itemlist.id}&tpId=${itemlist.templateId}`" @click="gotoPage">查看详情</view>
                </template>
              </view>
            </view>
          </block>
          <!--暂无数据-->
          <view class="nodataimg item" v-else>
            <image class="imgs" src="https://i1.mallcoo.cn/sp_mall/68wa33b7-6231-4cf5-92de-711d6a7a4398.png"> </image>
            <view class="tit">空空如也哦~</view>
          </view>
        </scroll-view>
        <!-- <view class="fixb_btn storebtns" id="bottom">
          <button class="btn" @click="gotoPage" data-url="v/alipayfund/consumeRecord">消费记录</button>
          <button class="btn btn_cur" @click="gotoPage" data-url="v/alipayfund/mywallet">我的钱包</button>
        </view> -->
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        list: [],
        pageIndex: 1,
        pageSize: 10,
        tabsData: [],
        currentTabsIndex: 0,
        showView: false,
        fundname: '',
      }
    },
    components: {},
    props: {},
    computed: {
      ...mapGetters(['platform']),
    },
    onLoad: function (options) {
      this.fundname = this.$common.getCookie(`${this.$store.getters.mid}_fundname`) || '专用金'
      this.tabsData = [
        {
          Name: `可用${this.fundname}`,
          cur: true,
          type: 1,
        },
        {
          Name: '已失效',
          cur: false,
          type: 2,
        },
      ]
      if (!!options.index) {
        this.HandletabsBtn({
          currentTarget: {
            dataset: {
              index: 1,
            },
          },
        })
      } else {
        this.getList()
      }

      this.$common.setNavigationBarTitle({
        title: `我的${this.fundname}`,
      })
      this.getscrollHeight()
  },
    methods: {
      getscrollHeight() {
        setTimeout(async () => {
          const res1 = await this.$common.queryElementInfoSync('#top')
          const res2 = await this.$common.queryElementInfoSync('#bottom')
          this.windowHeight = this.windowHeight - res1.height + 50
        }, 1000)
      },

      HandletabsBtn(e) {
        let curindex = e.currentTarget.dataset.index
        this.tabsData.forEach((item, index) => {
          if (index == curindex) {
            item.cur = true
          } else {
            item.cur = false
          }
        })
        this.currentTabsIndex = curindex
        this.pageIndex = 1
        this.list = []
        this.showView = false
        this.getList()
      },
      async getList() {
        const res = await this.$axios({
          url: `api/alipaypvc//userFund/getList`,
          data: {
            mallId: this.$store.getters.mid,
            pageIndex: this.pageIndex,
            pageSize: this.pageSize,
            fundListStatus: this.tabsData[this.currentTabsIndex].type,
          },
        })
        uni.showLoading({
          title: '加载中...',
        })
        if (res.m === 1) {
          uni.hideLoading()
          if (res?.d?.data?.length > 0) {
            const result = res.d.data
            result.forEach((item) => {
              item.bgImgUrl = this.$common.isNullOrEmpty(item.bgImgUrl) ? 'https://i1.mallcoo.cn/sp_mall/77k60f18-39c1-4e3b-ad25-52b972bec9df.png' : this.$common.formatImgUrl(item.bgImgUrl, 638, 168, 0, 100, 'png')
            })
            this.list = this.list.concat(result)
            this.showView = true
            this.pageIndex += 1
          } else {
            if (this.pageIndex === 1) {
              this.list = []
            }
            this.showView = true
          }

          this.showView = true
          this.$forceUpdate()
        } else {
          uni.hideLoading()
          this.$common.showToast(res?.d?.msg)
          this.showView = true
        }
      },
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage(e) {},

    onReachBottom() {
      this.getList()
    },
    onPullDownRefresh() {
      uni.stopPullDownRefresh()
      this.pageIndex = 1
      this.list = []
      this.showView = false
      this.getList()
    },
  }
</script>
<style lang="scss" scoped>
  @import './assets/common';
  .gl_hd::before {
    height: 150rpx;
  }
  .storedlist {
    .tabs {
      display: flex;
      padding: 0 $padlr_normal;
      padding-bottom: 40rpx;
      &_flex {
        display: flex;
        flex-direction: column;
        z-index: 2;
        align-items: center;
      }
      .citem {
        position: relative;
        text-align: center;
        margin-right: 76rpx;
        &.cur {
          font-weight: 600;
          &:after {
            content: '';
            position: absolute;
            left: 50%;
            bottom: -10px;
            transform: translate(-50%, 0);
            width: 64rpx;
            height: 6rpx;
            background: #fff;
            border-radius: 3rpx;
          }
        }
      }
      &_btn {
        font-size: 28rpx;
        color: #fff;
      }
    }
    .list {
      border-radius: 16rpx;
      margin-bottom: 30rpx;
      padding-bottom: calc(112rpx + var(--safe-bottom));
      .item {
        position: relative;
        margin-bottom: 64rpx;
        .invalid {
          position: absolute;
          top: 0;
          border-radius: 16rpx;
          width: 638rpx;
          height: 168rpx;
          margin: 0 56rpx;
          background-image: linear-gradient(90deg, rgba(0, 0, 0, 0.59) 0%, rgba(0, 0, 0, 0.5) 96%);
        }
        .bgimg {
          border-radius: 16rpx;
          width: 638rpx;
          height: 168rpx;
          margin: 0 56rpx;
        }
        .btnimg {
          position: absolute;
          bottom: 0;
          left: 32rpx;
          right: 32rpx;
          width: 686rpx;
          height: 120rpx;
          top: 100rpx;
          z-index: 1;
        }
        .infor-box {
          // padding: 32rpx;
          position: absolute;
          width: calc(100% - 160rpx);
          left: 80rpx;
          top: 32rpx;
          display: flex;
          justify-content: space-between;
          .inf_tit {
            font-size: 30rpx;
            color: #fff;
            font-weight: 600;
          }
          .inf_rig {
            display: flex;
            align-items: center;
            justify-content: center;
            .inf_rig_invalid {
              background: rgba(255, 255, 255, 0.7);
              border-radius: 12rpx;
              width: 138rpx;
              height: 48rpx;
              line-height: 48rpx;
              text-align: center;
              font-size: 24rpx;
              color: #444;
              z-index: 3;
            }
          }
          .num {
            font-size: 22rpx;
            color: #fff;
          }
          .price {
            font-size: 30rpx;
            color: #fff;
            font-weight: 600;
          }
        }
        .btm {
          position: absolute;
          right: 56rpx;
          bottom: -32rpx;
          padding: 16rpx;
          display: flex;
          justify-content: space-between;
          z-index: 2;
          .btn {
            color: $theme-color;
            font-size: 24rpx;
            line-height: 56rpx;
            font-weight: 600;
            display: flex;
            justify-content: center;
            align-items: center;
            color: #444;
            border-radius: 28rpx;
            border: 1rpx solid rgba(5, 5, 5, 0.1);
            z-index: 1;
            padding: 0 24rpx;
            &_cur {
              border: 0;
              background-image: linear-gradient(135deg, rgba(245, 166, 35, 0.11) 0%, rgba(255, 114, 43, 0.11) 100%);
            }
            &:last-child() {
              margin-right: 0;
            }
            &_disable {
              background: #f9f9f9;
            }
            &_animation {
              border: none;
            }
          }
        }
      }
    }
  }
  .btn_cur {
    margin-right: 24rpx;
    height: 80rpx;
    line-height: 80rpx;
    border: 0 solid rgba(5, 5, 5, 0.1);
    border-radius: 48rpx;
    font-size: 28rpx;
    flex: 1;
    background-image: $btn-bg;
    color: #fff;
  }

  .nodataimg {
    padding: 220rpx 0;
  }

  .discolum {
    display: flex;
    flex-direction: column;
  }
  .codetext {
    width: 100%;
    word-wrap: break-word;
  }
</style>
