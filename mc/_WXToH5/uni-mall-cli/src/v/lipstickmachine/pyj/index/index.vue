<template>
  <view>
    <mc-head backdelta="1" homeurl="123123" :title="details.machineChannel.title || details.machineChannel.specialName"></mc-head>
    <view class="main" :style="'margin-top:' + navigationBarHeight + 'px; background-image: url(' + (details.machineChannel.pic ? details.machineChannel.pic : 'https://i1.mallcoo.cn/sp_mall/7309d9ec-10ce-47a0-9d20-f3b3848e9cf1.png') + ')'">
      <view class="list-main">
        <view v-for="(item, index) in list" :key="index" class="list-li">
          <view class="left"><image :src="item.pic"></image></view>
          <view class="right">
            <view class="title">{{ item.activityName }}</view>
            <view class="sub-title">{{ item.desc }}</view>
            <view class="bottom">
              <view class="bottom-left">
                <view class="point" v-if="item.point != 0"
                  ><text class="f1">{{ item.point }}</text
                  >积分</view
                >
                <view class="price" v-if="item.productAmount">{{ item.productAmount }}元</view>
              </view>
              <view class="btn" data-tap="join" @tap="join" data-eventarg="pyjzyhdlbclickljlq" data-ua_type="2" data-iconname="点击活动卡片" v-if="!item.hasJoined && item.surplusCount > 0 && !item.supportExpiration" :data-index="item.id"
                >立即领码</view
              >
              <view class="btn" data-tap="join" @tap="join" data-eventarg="pyjzyhdlbclickljlq" data-ua_type="2" data-iconname="点击活动卡片" v-if="item.hasJoined && item.supportExpiration" :data-index="item.id">重新领取</view>
              <view class="btn btn-unactive" data-tap="join" v-if="!item.hasJoined && item.surplusCount < 1 && !item.supportExpiration" :data-index="item.id">已领完</view>
              <view class="btn btn-unactive" v-if="item.hasJoined && !item.supportExpiration" @tap="gotoDetail" :data-index="item.id">查看领取</view>
            </view>
          </view>
        </view>
        <view class="no-data" v-if="list.length == 0">
          <view class="img">
            <image src="https://i1.mallcoo.cn/sp_mall/79u7ld73-1b2d-4fda-907c-fbce0a34d41c.png"></image>
          </view>
          <view class="text">空空如也哦…</view>
        </view>
      </view>
      <!-- 按钮列表 -->
      <view class="right-btn-list">
        <view class="rule" @tap="showRule">规则</view>
        <view class="record" @tap="gotoJD">领取记录</view>
      </view>
    </view>

    <mc-alert :isShow="ruleStatus">
      <view class="rule-content">
        <view class="rule-title">规则</view>
        <view class="rule-text">
          <mc-richtext class="xheditorReset" :text="details.machineChannel.desc"></mc-richtext>
        </view>
        <view class="rule-btn" @tap="showRule">知道了</view>
      </view>
    </mc-alert>

    <mc-confirm modalType="customCon" :isShow="isShowModal" :isShowTitle="true" title="提示" @cancelCallBack="cancel" @confirmCallBack="joinActivity">
      <view class="font1"
        >本次兑换需要<span class="color1">{{ currentObj.point }}</span
        >积分</view
      >
      <!-- <view class="font1">兑换成功后将跳转至林清轩小程序</view> -->
    </mc-confirm>
  </view>
</template>

<script>
  import mcHead from '../../../../components/mc-head/mc-head'
  import mcConfirm from '../../../../components/mc-confirm/mc-confirm'
  import mcRichtext from '../../../../components/mc-richtext/mc-richtext'

  export default {
    data() {
      return {
        navigationBarHeight: getApp().globalData.statusBarHeight + 44,
        title: '派样机列表',
        domain: this.$store.state.base.envConfig.domain,
        ruleStatus: false,
        details: {
          desc: '',
          machineChannel: '',
        },
        isShowModal: false,
        isDis: false,
        machineChannelId: '',
        dis: '0',
        la: '',
        noclick: false,
        list: [],
        currentObj: {
          point: '',
        },
        dis: '',
        currentStatus: 1,
      }
    },

    components: {
      mcHead,
      mcConfirm,
      mcRichtext,
    },
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.machineChannelId = options.machineChannelId
      this.specialId = options.specialId
      this.userCode = options.userCode
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.pageIndex = 1
      this.list = []
      this.getList()
    },

    onShareAppMessage() {
      return {
        title: this.details.machineChannel.shareTitle,
        imageUrl: this.details.machineChannel.sharePic,
      }
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      this.pageIndex++
      this.getList()
    },
    methods: {
      showRule() {
        this.ruleStatus = !this.ruleStatus
      },

      changeSelect({
        target: {
          dataset: { index },
        },
      }) {
        this.currentStatus = index
      },

      joinActivity() {
        uni.showLoading({
          title: '加载中',
        })
        var that = this //参与积分兑换

        const postData = {
          mallId: this.$store.state.base.mid,
          activityId: this.currentObj.id,
          channelType: 3,
          specialId: this.specialId,
          userRefId: this.userCode,
        }
        this.$axios({
          url: 'api/smartvend/machine/join',
          data: postData,
        }).then((res) => {
          uni.hideLoading()
          this.cancel()

          if (res.m == 1 && res.d.bizCode == 1) {
            uni.showToast({
              title: '兑换成功',
              duration: 1500,
            })
            that.noclick = true
            var timer = setTimeout(function () {
              //跳转
              clearTimeout(timer)
              that.gotoJD(1)
              that[`list[${that.currentObj.index}].hasJoined`] = true
            }, 1500)
          } else if (res.d.bizCode == 6000) {
            uni.showModal({
              title: '提示',
              content: res.d.msg,
              confirmText: '去更新',
              success: (res) => {
                if (res.confirm) {
                  this.$common.goRoutePage({
                    url: `/v/user/cardinfo/index`,
                  })
                }
              },
            })
          } else if (res.d.bizCode == 403) {
            uni.showModal({
              title: '提示',
              content: res.d.msg,
              confirmText: '去开卡',
              success: (res) => {
                if (res.confirm) {
                  this.$common.goRoutePage({
                    url: `/v/user/obc/index`,
                  })
                }
              },
            })
          } else {
            uni.showModal({
              title: '提示',
              content: res.d.msg,
              showCancel: false,
              confirmText: '知道了',
            })
          }
        })
      },

      cancel() {
        //取消积分兑换
        this.isShowModal = false
      },

      getList() {
        uni.showLoading({
          title: '加载中',
        })
        var that = this
        const postData = {
          mallId: this.$store.state.base.mid,
          machineChannelId: this.machineChannelId,
          pageIndex: this.pageIndex,
          specialId: this.specialId,
          pageSize: 10,
        }
        this.$axios({
          url: 'api/smartvend/activity/getList',
          data: postData,
        })
          .then((res) => {
            if (res.m == 1 && res.d && res.d.data) {
              that.details = res.d.data
              that.list = [...that.list, ...res.d.data.activityList]
              // #ifdef MP-ALIPAY
              my.setNavigationBar({ title: that.details.machineChannel.title })
              my.hideShareMenu()
              // #endif
              uni.hideLoading()
            } else {
              uni.hideLoading() // wx.showToast({
              //   title: res.d.msg,
              //   icon: 'none'
              // })
            }
          })
          .catch((err) => {
            uni.hideLoading()
          })
      },

      computedDis() {},

      gotoDetail({
        currentTarget: {
          dataset: { index },
        },
      }) {
        this.$common.goRoutePage({
          url: '/v/lipstickmachine/pyj/detail/index',
          query: {
            id: index,
            type: 2,
          },
        })
      },

      //拿到当前点击数据，
      join({
        currentTarget: {
          dataset: { index },
        },
      }) {
        let index1 = -1
        const obj = this.list.find((res, index2) => {
          index1 = index2
          return res.id == index
        })
        obj.index = index1
        const that = this
        this.currentObj = obj
        if (this.noclick) return
        if (getApp().globalData.location && getApp().globalData.location.latitude) {
          that.joinEnd(obj)
        } else {
          uni.getLocation({
            success(res) {
              getApp().globalData.location = res
              that.joinEnd(obj)
            },
            fail(res) {
              console.log(res)
              uni.showModal({
                title: '提示',
                content: '请您打开地理位置授权',
                success(res) {
                  if (res.confirm) {
                    uni.openSetting({
                      success(res) {
                        if (res['scope.userLocation']) {
                          // Array.isArray(getApp().globalData.locationCallback) ? '' : getApp().globalData.locationCallback = []
                          // getApp().globalData.locationCallback.push(this.computedDis.bind(that))
                        }
                      },
                    })
                  }
                },
              })
            },
            complete(res) {
              console.log(res, 'complete')
            },
          })
        }
      },

      joinEnd(obj) {
        //判断是否登录
        if (!this.$common.isLogin()) {
          this.$common.goAuthPage({ url: this.pageUrl })
          return
        }

        if (obj.hasJoined) {
          this.gotoJD(1)
          return
        }

        const lo = getApp().globalData.location
        const data = this.details.machine
        const dis = this.$common.getDistance(lo.latitude, lo.longitude, data.lat ? data.lat : data.latitude, data.lon ? data.lon : data.longitude)
        this.dis = dis
        console.log(dis, '设备距离1')

        if (dis > data.scopeLimit) {
          uni.showToast({
            title: '超出设备领码区',
            icon: 'none',
            duration: 2000,
          })
        } else if (obj.point == 0) {
          this.joinActivity()
        } else {
          this.isShowModal = true
        }
      },

      gotoJD(status) {
        this.noclick = false
        let url = ''
        if (status == 1) {
          url = `${this.$store.state.base.envConfig.domain}a/sample/${this.$store.state.base.mid}/detail/index?id=${this.currentObj.id}&type=2`
        } else {
          url = `${this.$store.state.base.envConfig.domain}a/sample/${this.$store.state.base.mid}/record/index?machineChannelId=${this.machineChannelId}`
        }

        this.$common.goRoutePage({
          url,
        })
      },
    },
  }
</script>
<style>
  @charset "UTF-8";
  /* @import "../../../../static/asset/smcfont_v2"; */
  .main {
    width: 750rpx;
    background: url('https://i1.mallcoo.cn/sp_mall/7309d9ec-10ce-47a0-9d20-f3b3848e9cf1.png');
    background-size: 100% auto;
    background-repeat: no-repeat;
    overflow: hidden;
    background-color: #fff;
  }

  .right-btn-list .rule {
    position: fixed;
    right: 0;
    top: 302rpx;
    width: 95rpx;
    height: 43rpx;
    background: rgba(0, 0, 0, 0.5);
    border-radius: 32rpx 0 0 32rpx;
    color: #fff;
    text-align: center;
    line-height: 43rpx;
    font-size: 24rpx;
  }

  .right-btn-list .record {
    position: fixed;
    right: 0;
    bottom: 213rpx;
    height: 43rpx;
    background: rgba(0, 0, 0, 0.5);
    border-radius: 32rpx 0 0 32rpx;
    color: #fff;
    text-align: center;
    line-height: 43rpx;
    font-size: 24rpx;
    letter-spacing: 0;
    padding: 5rpx 10rpx 5rpx 21rpx;
    display: flex;
    align-items: center;
    justify-content: center;
  }

  .list-main {
    width: 702rpx;
    background: #ffffff;
    border-radius: 30rpx;
    min-height: 781px;
    margin: 20px auto;
    padding: 34rpx 24rpx 40rpx 24rpx;
    margin-top: 503rpx;
  }
  .list-main .list-li {
    display: flex;
    flex: 180rpx 1;
    align-items: flex-end;
    justify-content: space-between;
    border-bottom: 1px solid #eeeeee;
    padding: 40rpx 0;
  }
  .list-main .list-li:last-child {
    border: none;
  }
  .list-main .list-li:first-child {
    padding-top: 0;
  }
  .list-main .list-li .left {
    width: 180rpx;
    margin-right: 25rpx;
  }
  .list-main .list-li .left image {
    width: 180rpx;
    height: 180rpx;
    border-radius: 10rpx;
  }
  .list-main .list-li .right {
    flex: 1;
  }
  .list-main .list-li .right .title {
    font-size: 30rpx;
    width: 450rpx;
    color: #444444;
    letter-spacing: 0;
    line-height: 30rpx;
    overflow: hidden;
    /*溢出隐藏*/
    text-overflow: ellipsis;
    /*以省略号...显示*/
    white-space: nowrap;
    /*强制不换行*/
  }
  .list-main .list-li .right .sub-title {
    width: 318rpx;
    height: 60rpx;
    font-family: PingFangSC-Regular;
    font-size: 20rpx;
    color: #909399;
    letter-spacing: 0;
    font-weight: 400;
    line-height: 30rpx;
    margin-top: 5rpx;
    overflow: hidden;
    /*溢出隐藏*/
    text-overflow: ellipsis;
    /*以省略号...显示*/
    line-clamp: 2;
    /*规定超过两行的部分截断*/
    box-orient: vertical;
    overflow: hidden;
    word-break: break-all;
    /*在任何地方换行*/
  }
  .list-main .list-li .right .point {
    color: #f5a623;
    font-size: 24rpx;
    line-height: 24rpx;
    display: flex;
    align-items: center;
  }
  .list-main .list-li .right .point .f1 {
    font-size: 40rpx;
    line-height: 40rpx;
    letter-spacing: 0;
    line-height: 40rpx;
    font-weight: 700;
    margin-right: 5rpx;
  }
  .list-main .list-li .bottom {
    display: flex;
    align-items: center;
    margin-top: 13rpx;
    justify-content: space-between;
  }
  .list-main .list-li .bottom .bottom-left {
    display: flex;
    align-items: center;
  }
  .list-main .list-li .price {
    text-decoration: line-through;
    opacity: 0.8;
    font-family: DINAlternate-Bold;
    font-size: 24rpx;
    color: #999999;
    letter-spacing: 0;
    line-height: 24rpx;
    font-weight: 700;
    margin-left: 10rpx;
  }
  .list-main .list-li .btn {
    width: 146rpx;
    height: 56rpx;
    background-image: linear-gradient(135deg, #f5a623 0%, #ff722b 100%);
    border-radius: 28rpx;
    line-height: 56rpx;
    text-align: center;
    color: #fff;
  }
  .list-main .list-li .btn-unactive {
    background: #eee;
    color: #444444;
  }

  .rule-content {
    width: 654rpx;
    min-height: 400rpx;
    background: #ffffff;
    border-radius: 32rpx;
    padding: 47rpx;
  }
  .rule-content .rule-title {
    font-family: PingFangSC-Medium;
    font-size: 32rpx;
    color: #444444;
    text-align: center;
  }
  .rule-content .rule-btn {
    background-image: linear-gradient(90deg, #f5a623 0%, #ff722b 100%);
    border-radius: 40rpx;
    width: 588rpx;
    height: 80rpx;
    font-family: PingFangSC-Regular;
    font-size: 32rpx;
    color: #ffffff;
    letter-spacing: 0;
    text-align: center;
    margin: 32rpx auto;
    margin-bottom: 0;
    line-height: 80rpx;
  }
  .rule-content .rule-text {
    min-height: 200rpx;
  }

  .font1 {
    text-align: center;
    font-size: 32rpx;
    color: #999999;
    line-height: 40rpx;
  }

  .color1 {
    color: #f5a623;
  }

  .no-data {
    display: flex;
    flex-direction: column;
    justify-content: center;
    align-items: center;
    padding-top: 194rpx;
  }
  .no-data .img {
    width: 213rpx;
    height: 163rpx;
  }
  .no-data .img image {
    width: 100%;
    height: 100%;
  }
  .no-data .text {
    font-family: PingFangSC-Regular;
    font-size: 27rpx;
    color: #999999;
    letter-spacing: 0;
    text-align: center;
    font-weight: 400;
    line-height: 38rpx;
    margin-top: 45rpx;
  }

  /*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIiUzQ2lucHV0JTIwY3NzJTIwdmtnaWphJTNFIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLGdCQUFnQjtBQUNoQiw2Q0FBNkM7QUFDN0M7RUFDRSxhQUFhO0VBQ2IseUZBQXlGO0VBQ3pGLDBCQUEwQjtFQUMxQiw0QkFBNEI7RUFDNUIsZ0JBQWdCO0VBQ2hCLHNCQUFzQixFQUFFOztBQUUxQjtFQUNFLGVBQWU7RUFDZixRQUFRO0VBQ1IsV0FBVztFQUNYLFlBQVk7RUFDWixhQUFhO0VBQ2IsOEJBQThCO0VBQzlCLDhCQUE4QjtFQUM5QixXQUFXO0VBQ1gsa0JBQWtCO0VBQ2xCLGtCQUFrQjtFQUNsQixnQkFBZ0IsRUFBRTs7QUFFcEI7RUFDRSxlQUFlO0VBQ2YsUUFBUTtFQUNSLGNBQWM7RUFDZCxhQUFhO0VBQ2IsOEJBQThCO0VBQzlCLDhCQUE4QjtFQUM5QixXQUFXO0VBQ1gsa0JBQWtCO0VBQ2xCLGtCQUFrQjtFQUNsQixnQkFBZ0I7RUFDaEIsaUJBQWlCO0VBQ2pCLDhCQUE4QjtFQUM5QixhQUFhO0VBQ2IsbUJBQW1CO0VBQ25CLHVCQUF1QixFQUFFOztBQUUzQjtFQUNFLGFBQWE7RUFDYixtQkFBbUI7RUFDbkIsb0JBQW9CO0VBQ3BCLGFBQWE7RUFDYixpQkFBaUI7RUFDakIsZ0NBQWdDO0VBQ2hDLGtCQUFrQixFQUFFO0VBQ3BCO0lBQ0UsYUFBYTtJQUNiLGNBQWM7SUFDZCxxQkFBcUI7SUFDckIsOEJBQThCO0lBQzlCLGdDQUFnQztJQUNoQyxnQkFBZ0IsRUFBRTtJQUNsQjtNQUNFLFlBQVksRUFBRTtJQUNoQjtNQUNFLGNBQWMsRUFBRTtJQUNsQjtNQUNFLGFBQWE7TUFDYixtQkFBbUIsRUFBRTtNQUNyQjtRQUNFLGFBQWE7UUFDYixjQUFjO1FBQ2Qsb0JBQW9CLEVBQUU7SUFDMUI7TUFDRSxPQUFPLEVBQUU7TUFDVDtRQUNFLGdCQUFnQjtRQUNoQixhQUFhO1FBQ2IsY0FBYztRQUNkLGlCQUFpQjtRQUNqQixrQkFBa0I7UUFDbEIsZ0JBQWdCO1FBQ2hCLE9BQU87UUFDUCx1QkFBdUI7UUFDdkIsWUFBWTtRQUNaLG1CQUFtQjtRQUNuQixRQUFRLEVBQUU7TUFDWjtRQUNFLGFBQWE7UUFDYixhQUFhO1FBQ2IsK0JBQStCO1FBQy9CLGdCQUFnQjtRQUNoQixjQUFjO1FBQ2QsaUJBQWlCO1FBQ2pCLGdCQUFnQjtRQUNoQixrQkFBa0I7UUFDbEIsZ0JBQWdCO1FBQ2hCLGdCQUFnQjtRQUNoQixPQUFPO1FBQ1AsdUJBQXVCO1FBQ3ZCLFlBQVk7UUFDWixhQUFhO1FBQ2IsY0FBYztRQUNkLG9CQUFvQjtRQUNwQixnQkFBZ0I7UUFDaEIscUJBQXFCO1FBQ3JCLFVBQVUsRUFBRTtNQUNkO1FBQ0UsY0FBYztRQUNkLGdCQUFnQjtRQUNoQixrQkFBa0I7UUFDbEIsYUFBYTtRQUNiLG1CQUFtQixFQUFFO1FBQ3JCO1VBQ0UsZ0JBQWdCO1VBQ2hCLGtCQUFrQjtVQUNsQixpQkFBaUI7VUFDakIsa0JBQWtCO1VBQ2xCLGdCQUFnQjtVQUNoQixrQkFBa0IsRUFBRTtJQUMxQjtNQUNFLGFBQWE7TUFDYixtQkFBbUI7TUFDbkIsaUJBQWlCO01BQ2pCLDhCQUE4QixFQUFFO01BQ2hDO1FBQ0UsYUFBYTtRQUNiLG1CQUFtQixFQUFFO0lBQ3pCO01BQ0UsNkJBQTZCO01BQzdCLFlBQVk7TUFDWiw4QkFBOEI7TUFDOUIsZ0JBQWdCO01BQ2hCLGNBQWM7TUFDZCxpQkFBaUI7TUFDakIsa0JBQWtCO01BQ2xCLGdCQUFnQjtNQUNoQixrQkFBa0IsRUFBRTtJQUN0QjtNQUNFLGFBQWE7TUFDYixhQUFhO01BQ2IsbUVBQW1FO01BQ25FLG9CQUFvQjtNQUNwQixrQkFBa0I7TUFDbEIsa0JBQWtCO01BQ2xCLFdBQVcsRUFBRTtJQUNmO01BQ0UsZ0JBQWdCO01BQ2hCLGNBQWMsRUFBRTs7QUFFdEI7RUFDRSxhQUFhO0VBQ2Isa0JBQWtCO0VBQ2xCLG1CQUFtQjtFQUNuQixvQkFBb0I7RUFDcEIsY0FBYyxFQUFFO0VBQ2hCO0lBQ0UsOEJBQThCO0lBQzlCLGdCQUFnQjtJQUNoQixjQUFjO0lBQ2Qsa0JBQWtCLEVBQUU7RUFDdEI7SUFDRSxrRUFBa0U7SUFDbEUsb0JBQW9CO0lBQ3BCLGFBQWE7SUFDYixhQUFhO0lBQ2IsK0JBQStCO0lBQy9CLGdCQUFnQjtJQUNoQixjQUFjO0lBQ2QsaUJBQWlCO0lBQ2pCLGtCQUFrQjtJQUNsQixrQkFBa0I7SUFDbEIsZ0JBQWdCO0lBQ2hCLGtCQUFrQixFQUFFO0VBQ3RCO0lBQ0Usa0JBQWtCLEVBQUU7O0FBRXhCO0VBQ0Usa0JBQWtCO0VBQ2xCLGdCQUFnQjtFQUNoQixjQUFjO0VBQ2Qsa0JBQWtCLEVBQUU7O0FBRXRCO0VBQ0UsY0FBYyxFQUFFOztBQUVsQjtFQUNFLGFBQWE7RUFDYixzQkFBc0I7RUFDdEIsdUJBQXVCO0VBQ3ZCLG1CQUFtQjtFQUNuQixtQkFBbUIsRUFBRTtFQUNyQjtJQUNFLGFBQWE7SUFDYixjQUFjLEVBQUU7SUFDaEI7TUFDRSxXQUFXO01BQ1gsWUFBWSxFQUFFO0VBQ2xCO0lBQ0UsK0JBQStCO0lBQy9CLGdCQUFnQjtJQUNoQixjQUFjO0lBQ2QsaUJBQWlCO0lBQ2pCLGtCQUFrQjtJQUNsQixnQkFBZ0I7SUFDaEIsa0JBQWtCO0lBQ2xCLGlCQUFpQixFQUFFIiwiZmlsZSI6InRvLmNzcyIsInNvdXJjZXNDb250ZW50IjpbIkBjaGFyc2V0IFwiVVRGLThcIjtcbkBpbXBvcnQgXCIuLi8uLi8uLi8uLi9zdGF0aWMvYXNzZXQvc21jZm9udF92MlwiO1xuLm1haW4ge1xuICB3aWR0aDogNzUwcnB4O1xuICBiYWNrZ3JvdW5kOiB1cmwoXCJodHRwczovL2kxLm1hbGxjb28uY24vc3BfbWFsbC83MzA5ZDllYy0xMGNlLTQ3YTAtOWQyMC1mM2IzODQ4ZTljZjEucG5nXCIpO1xuICBiYWNrZ3JvdW5kLXNpemU6IDEwMCUgYXV0bztcbiAgYmFja2dyb3VuZC1yZXBlYXQ6IG5vLXJlcGVhdDtcbiAgb3ZlcmZsb3c6IGhpZGRlbjtcbiAgYmFja2dyb3VuZC1jb2xvcjogI2ZmZjsgfVxuXG4ucmlnaHQtYnRuLWxpc3QgLnJ1bGUge1xuICBwb3NpdGlvbjogZml4ZWQ7XG4gIHJpZ2h0OiAwO1xuICB0b3A6IDMwMnJweDtcbiAgd2lkdGg6IDk1cnB4O1xuICBoZWlnaHQ6IDQzcnB4O1xuICBiYWNrZ3JvdW5kOiByZ2JhKDAsIDAsIDAsIDAuNSk7XG4gIGJvcmRlci1yYWRpdXM6IDMycnB4IDAgMCAzMnJweDtcbiAgY29sb3I6ICNmZmY7XG4gIHRleHQtYWxpZ246IGNlbnRlcjtcbiAgbGluZS1oZWlnaHQ6IDQzcnB4O1xuICBmb250LXNpemU6IDI0cnB4OyB9XG5cbi5yaWdodC1idG4tbGlzdCAucmVjb3JkIHtcbiAgcG9zaXRpb246IGZpeGVkO1xuICByaWdodDogMDtcbiAgYm90dG9tOiAyMTNycHg7XG4gIGhlaWdodDogNDNycHg7XG4gIGJhY2tncm91bmQ6IHJnYmEoMCwgMCwgMCwgMC41KTtcbiAgYm9yZGVyLXJhZGl1czogMzJycHggMCAwIDMycnB4O1xuICBjb2xvcjogI2ZmZjtcbiAgdGV4dC1hbGlnbjogY2VudGVyO1xuICBsaW5lLWhlaWdodDogNDNycHg7XG4gIGZvbnQtc2l6ZTogMjRycHg7XG4gIGxldHRlci1zcGFjaW5nOiAwO1xuICBwYWRkaW5nOiA1cnB4IDEwcnB4IDVycHggMjFycHg7XG4gIGRpc3BsYXk6IGZsZXg7XG4gIGFsaWduLWl0ZW1zOiBjZW50ZXI7XG4gIGp1c3RpZnktY29udGVudDogY2VudGVyOyB9XG5cbi5saXN0LW1haW4ge1xuICB3aWR0aDogNzAycnB4O1xuICBiYWNrZ3JvdW5kOiAjRkZGRkZGO1xuICBib3JkZXItcmFkaXVzOiAzMHJweDtcbiAgaGVpZ2h0OiA3ODFweDtcbiAgbWFyZ2luOiAyMHB4IGF1dG87XG4gIHBhZGRpbmc6IDM0cnB4IDI0cnB4IDQwcnB4IDI0cnB4O1xuICBtYXJnaW4tdG9wOiA1MDNycHg7IH1cbiAgLmxpc3QtbWFpbiAubGlzdC1saSB7XG4gICAgZGlzcGxheTogZmxleDtcbiAgICBmbGV4OiAxODBycHggMTtcbiAgICBhbGlnbi1pdGVtczogZmxleC1lbmQ7XG4gICAganVzdGlmeS1jb250ZW50OiBzcGFjZS1iZXR3ZWVuO1xuICAgIGJvcmRlci1ib3R0b206IDFweCBzb2xpZCAjZWVlZWVlO1xuICAgIHBhZGRpbmc6IDQwcnB4IDA7IH1cbiAgICAubGlzdC1tYWluIC5saXN0LWxpOmxhc3QtY2hpbGQge1xuICAgICAgYm9yZGVyOiBub25lOyB9XG4gICAgLmxpc3QtbWFpbiAubGlzdC1saTpmaXJzdC1jaGlsZCB7XG4gICAgICBwYWRkaW5nLXRvcDogMDsgfVxuICAgIC5saXN0LW1haW4gLmxpc3QtbGkgLmxlZnQge1xuICAgICAgd2lkdGg6IDE4MHJweDtcbiAgICAgIG1hcmdpbi1yaWdodDogMjVycHg7IH1cbiAgICAgIC5saXN0LW1haW4gLmxpc3QtbGkgLmxlZnQgaW1hZ2Uge1xuICAgICAgICB3aWR0aDogMTgwcnB4O1xuICAgICAgICBoZWlnaHQ6IDE4MHJweDtcbiAgICAgICAgYm9yZGVyLXJhZGl1czogMTBycHg7IH1cbiAgICAubGlzdC1tYWluIC5saXN0LWxpIC5yaWdodCB7XG4gICAgICBmbGV4OiAxOyB9XG4gICAgICAubGlzdC1tYWluIC5saXN0LWxpIC5yaWdodCAudGl0bGUge1xuICAgICAgICBmb250LXNpemU6IDMwcnB4O1xuICAgICAgICB3aWR0aDogNDUwcnB4O1xuICAgICAgICBjb2xvcjogIzQ0NDQ0NDtcbiAgICAgICAgbGV0dGVyLXNwYWNpbmc6IDA7XG4gICAgICAgIGxpbmUtaGVpZ2h0OiAzMHJweDtcbiAgICAgICAgb3ZlcmZsb3c6IGhpZGRlbjtcbiAgICAgICAgLyrmuqLlh7rpmpDol48qL1xuICAgICAgICB0ZXh0LW92ZXJmbG93OiBlbGxpcHNpcztcbiAgICAgICAgLyrku6XnnIHnlaXlj7cuLi7mmL7npLoqL1xuICAgICAgICB3aGl0ZS1zcGFjZTogbm93cmFwO1xuICAgICAgICAvKuW8uuWItuS4jeaNouihjCovIH1cbiAgICAgIC5saXN0LW1haW4gLmxpc3QtbGkgLnJpZ2h0IC5zdWItdGl0bGUge1xuICAgICAgICB3aWR0aDogMzE4cnB4O1xuICAgICAgICBoZWlnaHQ6IDYwcnB4O1xuICAgICAgICBmb250LWZhbWlseTogUGluZ0ZhbmdTQy1SZWd1bGFyO1xuICAgICAgICBmb250LXNpemU6IDIwcnB4O1xuICAgICAgICBjb2xvcjogIzkwOTM5OTtcbiAgICAgICAgbGV0dGVyLXNwYWNpbmc6IDA7XG4gICAgICAgIGZvbnQtd2VpZ2h0OiA0MDA7XG4gICAgICAgIGxpbmUtaGVpZ2h0OiAzMHJweDtcbiAgICAgICAgbWFyZ2luLXRvcDogNXJweDtcbiAgICAgICAgb3ZlcmZsb3c6IGhpZGRlbjtcbiAgICAgICAgLyrmuqLlh7rpmpDol48qL1xuICAgICAgICB0ZXh0LW92ZXJmbG93OiBlbGxpcHNpcztcbiAgICAgICAgLyrku6XnnIHnlaXlj7cuLi7mmL7npLoqL1xuICAgICAgICBsaW5lLWNsYW1wOiAyO1xuICAgICAgICAvKuinhOWumui2hei/h+S4pOihjOeahOmDqOWIhuaIquaWrSovXG4gICAgICAgIGJveC1vcmllbnQ6IHZlcnRpY2FsO1xuICAgICAgICBvdmVyZmxvdzogaGlkZGVuO1xuICAgICAgICB3b3JkLWJyZWFrOiBicmVhay1hbGw7XG4gICAgICAgIC8q5Zyo5Lu75L2V5Zyw5pa55o2i6KGMKi8gfVxuICAgICAgLmxpc3QtbWFpbiAubGlzdC1saSAucmlnaHQgLnBvaW50IHtcbiAgICAgICAgY29sb3I6ICNGNUE2MjM7XG4gICAgICAgIGZvbnQtc2l6ZTogMjRycHg7XG4gICAgICAgIGxpbmUtaGVpZ2h0OiAyNHJweDtcbiAgICAgICAgZGlzcGxheTogZmxleDtcbiAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjsgfVxuICAgICAgICAubGlzdC1tYWluIC5saXN0LWxpIC5yaWdodCAucG9pbnQgLmYxIHtcbiAgICAgICAgICBmb250LXNpemU6IDQwcnB4O1xuICAgICAgICAgIGxpbmUtaGVpZ2h0OiA0MHJweDtcbiAgICAgICAgICBsZXR0ZXItc3BhY2luZzogMDtcbiAgICAgICAgICBsaW5lLWhlaWdodDogNDBycHg7XG4gICAgICAgICAgZm9udC13ZWlnaHQ6IDcwMDtcbiAgICAgICAgICBtYXJnaW4tcmlnaHQ6IDVycHg7IH1cbiAgICAubGlzdC1tYWluIC5saXN0LWxpIC5ib3R0b20ge1xuICAgICAgZGlzcGxheTogZmxleDtcbiAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XG4gICAgICBtYXJnaW4tdG9wOiAxM3JweDtcbiAgICAgIGp1c3RpZnktY29udGVudDogc3BhY2UtYmV0d2VlbjsgfVxuICAgICAgLmxpc3QtbWFpbiAubGlzdC1saSAuYm90dG9tIC5ib3R0b20tbGVmdCB7XG4gICAgICAgIGRpc3BsYXk6IGZsZXg7XG4gICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7IH1cbiAgICAubGlzdC1tYWluIC5saXN0LWxpIC5wcmljZSB7XG4gICAgICB0ZXh0LWRlY29yYXRpb246IGxpbmUtdGhyb3VnaDtcbiAgICAgIG9wYWNpdHk6IDAuODtcbiAgICAgIGZvbnQtZmFtaWx5OiBESU5BbHRlcm5hdGUtQm9sZDtcbiAgICAgIGZvbnQtc2l6ZTogMjRycHg7XG4gICAgICBjb2xvcjogIzk5OTk5OTtcbiAgICAgIGxldHRlci1zcGFjaW5nOiAwO1xuICAgICAgbGluZS1oZWlnaHQ6IDI0cnB4O1xuICAgICAgZm9udC13ZWlnaHQ6IDcwMDtcbiAgICAgIG1hcmdpbi1sZWZ0OiAxMHJweDsgfVxuICAgIC5saXN0LW1haW4gLmxpc3QtbGkgLmJ0biB7XG4gICAgICB3aWR0aDogMTQ2cnB4O1xuICAgICAgaGVpZ2h0OiA1NnJweDtcbiAgICAgIGJhY2tncm91bmQtaW1hZ2U6IGxpbmVhci1ncmFkaWVudCgxMzVkZWcsICNGNUE2MjMgMCUsICNGRjcyMkIgMTAwJSk7XG4gICAgICBib3JkZXItcmFkaXVzOiAyOHJweDtcbiAgICAgIGxpbmUtaGVpZ2h0OiA1NnJweDtcbiAgICAgIHRleHQtYWxpZ246IGNlbnRlcjtcbiAgICAgIGNvbG9yOiAjZmZmOyB9XG4gICAgLmxpc3QtbWFpbiAubGlzdC1saSAuYnRuLXVuYWN0aXZlIHtcbiAgICAgIGJhY2tncm91bmQ6ICNlZWU7XG4gICAgICBjb2xvcjogIzQ0NDQ0NDsgfVxuXG4ucnVsZS1jb250ZW50IHtcbiAgd2lkdGg6IDY1NHJweDtcbiAgbWluLWhlaWdodDogNDAwcnB4O1xuICBiYWNrZ3JvdW5kOiAjRkZGRkZGO1xuICBib3JkZXItcmFkaXVzOiAzMnJweDtcbiAgcGFkZGluZzogNDdycHg7IH1cbiAgLnJ1bGUtY29udGVudCAucnVsZS10aXRsZSB7XG4gICAgZm9udC1mYW1pbHk6IFBpbmdGYW5nU0MtTWVkaXVtO1xuICAgIGZvbnQtc2l6ZTogMzJycHg7XG4gICAgY29sb3I6ICM0NDQ0NDQ7XG4gICAgdGV4dC1hbGlnbjogY2VudGVyOyB9XG4gIC5ydWxlLWNvbnRlbnQgLnJ1bGUtYnRuIHtcbiAgICBiYWNrZ3JvdW5kLWltYWdlOiBsaW5lYXItZ3JhZGllbnQoOTBkZWcsICNGNUE2MjMgMCUsICNGRjcyMkIgMTAwJSk7XG4gICAgYm9yZGVyLXJhZGl1czogNDBycHg7XG4gICAgd2lkdGg6IDU4OHJweDtcbiAgICBoZWlnaHQ6IDgwcnB4O1xuICAgIGZvbnQtZmFtaWx5OiBQaW5nRmFuZ1NDLVJlZ3VsYXI7XG4gICAgZm9udC1zaXplOiAzMnJweDtcbiAgICBjb2xvcjogI0ZGRkZGRjtcbiAgICBsZXR0ZXItc3BhY2luZzogMDtcbiAgICB0ZXh0LWFsaWduOiBjZW50ZXI7XG4gICAgbWFyZ2luOiAzMnJweCBhdXRvO1xuICAgIG1hcmdpbi1ib3R0b206IDA7XG4gICAgbGluZS1oZWlnaHQ6IDgwcnB4OyB9XG4gIC5ydWxlLWNvbnRlbnQgLnJ1bGUtdGV4dCB7XG4gICAgbWluLWhlaWdodDogMjAwcnB4OyB9XG5cbi5mb250MSB7XG4gIHRleHQtYWxpZ246IGNlbnRlcjtcbiAgZm9udC1zaXplOiAzMnJweDtcbiAgY29sb3I6ICM5OTk5OTk7XG4gIGxpbmUtaGVpZ2h0OiA0MHJweDsgfVxuXG4uY29sb3IxIHtcbiAgY29sb3I6ICNGNUE2MjM7IH1cblxuLm5vLWRhdGEge1xuICBkaXNwbGF5OiBmbGV4O1xuICBmbGV4LWRpcmVjdGlvbjogY29sdW1uO1xuICBqdXN0aWZ5LWNvbnRlbnQ6IGNlbnRlcjtcbiAgYWxpZ24taXRlbXM6IGNlbnRlcjtcbiAgcGFkZGluZy10b3A6IDE5NHJweDsgfVxuICAubm8tZGF0YSAuaW1nIHtcbiAgICB3aWR0aDogMjEzcnB4O1xuICAgIGhlaWdodDogMTYzcnB4OyB9XG4gICAgLm5vLWRhdGEgLmltZyBpbWFnZSB7XG4gICAgICB3aWR0aDogMTAwJTtcbiAgICAgIGhlaWdodDogMTAwJTsgfVxuICAubm8tZGF0YSAudGV4dCB7XG4gICAgZm9udC1mYW1pbHk6IFBpbmdGYW5nU0MtUmVndWxhcjtcbiAgICBmb250LXNpemU6IDI3cnB4O1xuICAgIGNvbG9yOiAjOTk5OTk5O1xuICAgIGxldHRlci1zcGFjaW5nOiAwO1xuICAgIHRleHQtYWxpZ246IGNlbnRlcjtcbiAgICBmb250LXdlaWdodDogNDAwO1xuICAgIGxpbmUtaGVpZ2h0OiAzOHJweDtcbiAgICBtYXJnaW4tdG9wOiA0NXJweDsgfVxuIl19 */
</style>
