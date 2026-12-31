<template>
  <view>
    <mc-head title="我的抽奖" :showHome="false"></mc-head>
    <!-- <view style='padding-top:{{navigationBarHeight}}px;'> -->
    <view :style="wrapStyle">
      <view class="normal-header" id="normal-header">
        <view class="info-tab">
          <ul>
            <li>
              <view :class="'tab ' + (tabCurrentList[0] ? 'current' : '')" @tap="getTabList" data-index="0">
                <text class="word">未开奖</text>
                <text class="border"></text>
              </view>
            </li>
            <li>
              <view :class="'tab ' + (tabCurrentList[1] ? 'current' : '')" @tap="getTabList" data-index="1">
                <text class="word">已开奖</text>
                <text class="border"></text>
              </view>
            </li>
            <li>
              <view :class="'tab ' + (tabCurrentList[2] ? 'current' : '')" @tap="getTabList" data-index="2">
                <text class="word">我的中奖</text>
                <text class="border"></text>
              </view>
            </li>
          </ul>
        </view>
        <view class="tips"> <text class="iconfont iconmessage"></text><text>温馨提示： 请留意微信通知信息，避免错过中奖信息</text> </view>
      </view>
      <scroll-view scroll-y :style="'height:' + (windowHeight - headerHeight) + 'px;'" @scrolltolower="loadMore">
        <view class="content-layout">
          <view class="lottery-list">
            <block v-for="(item, index) in listData" :key="index">
              <view class="lottery-item">
                <view class="time" v-if="item.Status == 1 && item.ConditionType != 1">
                  距开奖开始还剩：<lottery-countdown :startDate="item.CurrentTime" :endDate="item.EndTime" :data-index="index" @end="handleCountDownEnd"></lottery-countdown>
                </view>
                <view v-if="item.LotteryStatus == 1">
                  <view class="mark">未开奖</view>
                </view>
                <view v-if="item.LotteryStatus == 2">
                  <view class="mark">未中奖</view>
                </view>
                <view v-if="item.LotteryStatus == 3">
                  <view class="mark" v-if="item.ReceiveStatus == null || item.ReceiveStatus == 1 || item.ReceiveStatus == 0">中奖</view>
                  <view class="mark" v-if="item.ReceiveStatus == 2">已发货</view>
                  <view class="mark" v-if="item.ReceiveStatus == 3">已取消</view>
                  <view class="mark" v-if="item.ReceiveStatus == 4">已收货</view>
                  <view class="mark" v-if="item.ReceiveStatus == 5">已过期</view>
                </view>
                <view class="describe">
                  <view class="pic">
                    <image :src="item.Photo"></image>
                  </view>
                  <view class="info">
                    <view class="info-title">{{ item.Name }}</view>
                    <view class="info-time">参加时间：{{ item.JoinTime }}</view>
                    <view class="info-num">
                      <text>参与人数：{{ item.CurrentCount }}</text
                      ><text>奖品数量：{{ item.PrizeCount }}</text>
                    </view>
                  </view>
                  <view class="score">
                    <text class="score-num">{{ item.Bonus }}</text
                    ><text class="score-text">{{ jifen }}</text>
                  </view>
                </view>
                <!-- 奖品名称 -->
                <view class="prize-name-main">
                  <view class="prize-name-pa">
                    <view class="prize-name-m">奖品</view>
                    <view class="prize-name-text">{{ item.PrizeName }}</view>
                  </view>
                </view>
                <view class="get-status" v-if="item.ReceiveStatus == 0">
                  <view class="statu-des">
                    <text class="highcolor" v-if="item.ExpiredTime">领取奖品截止时间：{{ item.ExpiredTime }}</text>
                  </view>
                  <view class="status-btns" @tap="getPrize" :data-item="item" v-if="item.PrizeType == 1">
                    <view class="btn highlight-btn">领取奖品</view>
                  </view>
                  <view class="status-btns" @tap="goToExchange" :data-item="item" v-if="item.PrizeType == 2">
                    <view class="btn highlight-btn">去兑换</view>
                  </view>
                </view>
                <view class="get-status single-btn" v-if="item.ReceiveStatus == 1 && item.PrizeType == 1">
                  <view class="status-btns">
                    <view class="btn normal-btn">待发货</view>
                  </view>
                </view>
                <view class="get-status logistics-btn single-btn" v-if="item.ReceiveStatus == 2 && item.PrizeType == 1">
                  <view class="statu-des">
                    <view class="smallword graycolor"> <lottery-countdown :startDate="item.CurrentTime" :endDate="item.ConfirmCountdown" :data-index="index" @end="handleCountDownEnd"> </lottery-countdown>后自动确认收货</view>
                  </view>
                  <view class="status-btns">
                    <view class="btn normal-btn" @tap="getExp" :data-item="item">查看物流</view>
                    <view class="btn primary-btn" @tap="btnConfirm" :data-item="item">确认收货</view>
                  </view>
                </view>

                <view class="get-status single-btn" v-if="item.ReceiveStatus == 3 && item.PrizeType == 1">
                  <view class="status-btns" @tap="remarkBack" :data-remarkback="item.RemarkBack">
                    <view class="btn normal-btn">已取消</view>
                  </view>
                </view>
                <view class="get-status single-btn" v-if="item.ReceiveStatus == 4 && item.PrizeType == 1">
                  <view class="status-btns">
                    <view class="btn normal-btn" @tap="getExp" :data-item="item">查看</view>
                  </view>
                </view>
                <view class="get-status single-btn" v-if="item.ReceiveStatus == 4 && item.PrizeType == 3">
                  <view class="status-btns">
                    <view class="btn normal-btn" @tap="gotoPage" :data-url="quanUrl">查看</view>
                  </view>
                </view>
                <view class="get-status" v-if="item.ReceiveStatus == 5 && item.PrizeType == 1">
                  <view class="statu-des">
                    <text v-if="item.ExpiredTime">领取奖品截止时间：{{ item.ExpiredTime }}</text>
                  </view>
                </view>
                <view class="get-status single-btn" v-if="!listDataType && item.PrizeType == 2 && item.ReceiveStatus != 0 && item.ReceiveStatus != 5">
                  <view class="status-btns">
                    <view class="btn normal-btn" @tap="getDetail" :data-item="item">查看详情</view>
                  </view>
                </view>
              </view>
            </block>
          </view>

          <!-- 加载中，加载完毕，暂无数据 -->
          <view class="loadnew loadMargin" id="loadmsg">{{ loadText }}</view>
        </view>
      </scroll-view>
    </view>
    <mc-alert class="confirm-modal" modalType="customQuan" :isShow="showExp" :isShowTitle="false" :hasBtn="false">
      <view class="content">
        <view class="company">
          <view class="left">快递公司:</view>
          <view class="right">{{ExpCompany}}</view>
        </view>
        <view class='company'>
          <view class="left">快递单号:</view>
          <view class="right">{{ExpNo}}</view>
        </view>
        <view class="expList">
          <view class="cancel" @tap='btnCancelExp'>关闭</view>
          <view class='btn' @tap='btnConfirmExp'>复制</view>
        </view>
      </view>
    </mc-alert>
    <mc-confirm class="confirm-modal" modalType="customQuan" :isShow="showConfirm" :isShowTitle="false" :hasBtn="false">
      <view class="confirm-modal">
        <view class="content">
          <view>确认已收到奖品了？</view>
        </view>
        <view class="modal-custom-btns">
          <view class="modal-btn modal-btn-cancel" @tap="btnCancel">没有收到</view>
          <view class="modal-btn modal-btn-confirm" @tap="btnConfirm">收到奖品</view>
        </view>
      </view>
    </mc-confirm>
  </view>
</template>

<script>
  import mcHead from '../../../components/mc-head/mc-head'
  import mcConfirm from '../../../components/mc-confirm/mc-confirm'
  import mcAlert from '../../../components/mc-alert/mc-alert'
  import lotteryCountdown from '../components/lottery-countdown/lottery-countdown'

  export default {
    data() {
      return {
        windowHeight: '',
        listDataType: 1,
        listPageSize: 5,
        listPageIndex: 1,
        listData: [],
        loading: false,
        //加载状态   true表示加载中
        loadText: '',
        over: false,
        tabCurrentList: [true, false, false],
        tabIndex: 0,
        showExp: false,
        ExpCompany: '',
        ExpNo: '',
        headerHeight: '',
        showConfirm: false,
        itemInfo: '',
        jifen: this.$store.state.base.ext.jifen,
        quanUrl: '/v/coupon/mycoupon/index',
      }
    },

    components: {
      mcHead,
      mcConfirm,
      lotteryCountdown,
      mcAlert
    },
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      const that = this
      //获取页面高度用于scroll分页加载

      uni.getSystemInfo({
        success: function (res) {
          that.windowHeight = res.windowHeight - that.navigationBarHeight
        },
      })
      uni
        .createSelectorQuery()
        .select('#normal-header')
        .boundingClientRect((rect) => {
          if (rect && rect.height) {
            that.headerHeight = rect.height
          }
        })
        .exec()
      this.getDrawList(true)
      options = this.$Route.query
      if (options.tabIndex && options.tabIndex == '2') {
        const e = {
          currentTarget: {
            dataset: {
              index: '2',
            },
          },
        }
        that.getTabList(e)
      }
    },
    onShow: function () {
      if (this.tabIndex == 2) {
        this.getWinList(true)
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},
    methods: {
      getTabList: function (e) {
        const index = e.currentTarget.dataset.index
        const tabCurrentList = [false, false, false]
        tabCurrentList[index] = true
        this.tabCurrentList = tabCurrentList
        this.listPageIndex = 1
        this.listData = []
        this.loading = false
        this.loadText = ''
        this.over = false

        if (index == 0) {
          this.listDataType = 1
          this.getDrawList(true)
        } else if (index == 1) {
          this.listDataType = 2
          this.getDrawList(true)
        } else {
          this.listDataType = ''
          this.getWinList(true)
        }
      },
      loadMore: function (e) {
        const listPageIndex = this.listPageIndex
        this.listPageIndex = listPageIndex + 1

        if (this.listDataType === 1) {
          this.getDrawList(false)
        } else if (this.listDataType === 2) {
          this.getDrawList(false)
        } else {
          this.getWinList(false)
        }
      },
      getDrawList: function (first) {
        const _this = this

        if (_this.loading) {
          //加载中
          return
        }

        if (_this.over) {
          //加载完成
          return
        }

        _this.loading = true
        _this.loadText = '正在加载中...'

        if (!first) {
          uni.showLoading({
            title: '加载中',
            mask: true,
          })
        }

        const postData = {
          MallID: this.$store.state.base.mid,
          DataType: this.listDataType,
          UserID: this.$common.getUid(),
          PageSize: this.listPageSize,
          PageIndex: this.listPageIndex,
        }

        this.$axios({
          url: 'api/fun/Lottery/V1/Fortune/User/GetDrawList',
          data: postData,
        })
          .then((res) => {
            uni.hideLoading()

            if (res.d) {
              const resData = res.d.DataList

              if (resData == null || resData.length === 0) {
                if (first) {
                  _this.loading = false
                  _this.loadText = '暂无数据'
                } else {
                  _this.loading = false
                  _this.loadText = '以上为全部'
                }

                _this.over = true
              } else {
                for (var i in resData) {
                  resData[i].Photo = _this.$common.formatImgUrl(resData[i].Photo)
                }

                if (first) {
                  _this.listData = resData
                  _this.loading = false
                  _this.loadText = ''
                } else {
                  const listData = _this.listData.concat(resData)
                  _this.listData = listData
                  _this.loading = false
                  _this.loadText = ''
                }
              }
            }
          })
          .catch((res) => {
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
            _this.loading = false
            _this.loadText = ''
          })
      },

      //处理结束
      handleCountDownEnd(e) {},

      getWinList: function (first) {
        const _this = this

        if (_this.loading) {
          //加载中
          return
        }

        if (_this.over) {
          //加载完成
          return
        }
        _this.loading = true
        _this.loadText = '正在加载中...'
        if (!first) {
          uni.showLoading({
            title: '加载中',
            mask: true,
          })
        }

        const postData = {
          MallID: this.$store.state.base.mid,
          UserID: this.$common.getUid(),
          PageSize: this.listPageSize,
          PageIndex: this.listPageIndex,
        }

        this.$axios({
          url: 'api/fun/Lottery/V1/Fortune/User/GetWinList',
          data: postData,
        })
          .then((res) => {
            uni.hideLoading()

            if (res.d) {
              const resData = res.d.DataList

              if (resData == null || resData.length === 0) {
                if (first) {
                  _this.loading = false
                  _this.loadText = '暂无数据'
                } else {
                  _this.loading = false
                  _this.loadText = '以上为全部'
                }

                _this.over = true
              } else {
                for (var i in resData) {
                  resData[i].Photo = _this.$common.formatImgUrl(resData[i].Photo)
                }

                if (first) {
                  _this.listData = resData
                  _this.loading = false
                  _this.loadText = ''
                } else {
                  const listData = _this.listData.concat(resData)
                  _this.listData = listData
                  _this.loadText = ''
                  _this.loading = false
                }
              }
            }
          })
          .catch((res) => {
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
            _this.loading = false
            _this.loadText = ''
          })
      },
      receive: function (WinRecordID) {
        const _this = this

        const postData = {
          WinRecordID,
          UserID: this.$common.getUid(),
        }

        this.$axios({
          url: 'api/fun/Lottery/V1/Record/User/Receive',
          data: postData,
        })
          .then((res) => {
            if (res.m === 1) {
              uni.showToast({
                icon: 'none',
                duration: 2000,
                title: '领取成功',
                success: function (res) {},
              })
              _this.listData = []
              _this.loadText = ''
              _this.loading = false
              _this.listPageIndex = 1
              _this.listDataType = ''
              _this.over = false

              _this.getWinList(true)
            }
          })
          .catch((res) => {
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
          })
      },
      getPrize: function (e) {
        // const FortuneID = e.currentTarget.dataset.item.ID
        const WinRecordID = e.currentTarget.dataset.item.WinRecordId
        // const PrizeID = e.currentTarget.dataset.item.PrizeID
        const PrizeType = e.currentTarget.dataset.item.PrizeType

        if (PrizeType == 1) {
          this.addAdress(e.currentTarget.dataset.item)
        } else {
          this.receive(WinRecordID)
        }
      },
      addAdress(item) {
        var that = this
        uni.chooseAddress({
          success(res) {
            that.exchangeGift(res, item)
          },

          fail(res) {
            uni.getSetting({
              success(res) {
                if (!res.authSetting['scope.address']) {
                  that.openConfirm()
                }
              },
            })
          },
        })
      },

      openConfirm: function () {
        uni.showModal({
          content: '检测到您没打开地址权限，是否去设置打开？',
          confirmText: '确认',
          cancelText: '取消',
          success: function (res) {
            if (res.confirm) {
              uni.openSetting({
                success: (res) => {}, //打开设置面板
              })
            }
          },
        })
      },
      exchangeGift(address, item) {
        var _this = this
        uni.showLoading()
        const obj = item
        const data = {
          WinRecordID: obj.WinRecordId,
          UserID: _this.$store.getters.uid,
          Receiver: address.userName,
          Phone: address.telNumber,
          Address: address.provinceName + address.cityName + address.countyName + address.detailInfo,
          AddressRemark: '',
        }
        this.$axios({
          url: 'api/fun/Lottery/V1/Record/User/Receive',
          data,
        })
          .then((res) => {
            uni.hideLoading()

            if (res.m === 1) {
              uni.showToast({
                icon: 'success',
                title: '兑换成功',
              })
              _this.listData = []
              _this.loadText = ''
              _this.loading = false
              _this.listPageIndex = 1
              _this.listDataType = ''
              _this.over = false

              _this.getWinList(true)
            }
          })
          .catch(() => {
            uni.hideLoading()
            uni.showToast({
              title: '兑换失败',
              icon: 'none',
              duration: 2000,
            })
          })
      },

      goToExchange(e) {
        var obj = e.currentTarget.dataset.item
        Object.keys(obj).forEach((item) => {
          obj[item] = obj[item] ? obj[item] : ''
        })
        obj.from = 1
        this.$common.goRoutePage({
          url: '/v/lipstickmachine/winningrecord/index',
          query: obj,
        })
      },

      getDetail(e) {
        const WinRecordID = e.currentTarget.dataset.item.WinRecordId
        this.$common.goRoutePage({
          url: '/v/lottery/rechargeInfo/index',
          query: {
            WinRecordID,
          },
        })
      },

      getExp(e) {
        const { item } = e.currentTarget.dataset
        this.showExp = true
        this.ExpNo = item.ExpNo
        this.ExpCompany=  item.ExpComany
        // const { item } = e.currentTarget.dataset
        // this.$common.goRoutePage({
        //   url: '/v/lipstickmachine/logistics/index',
        //   query: {
        //     num: item.ExpNo,
        //     company: item.ExpComany,
        //     companyCode: item.CompanyCode,
        //     type: 10,
        //   },
        // })
      },

      remarkBack(e) {
        const content = e.currentTarget.dataset.remarkback ? e.currentTarget.dataset.remarkback : '暂无备注信息'
        uni.showModal({
          title: '备注信息',
          content: content,
          showCancel: false,
          confirmColor: '#f5a623',

          success(res) {},
        })
      },

      confirmGoods() {
        const _this = this

        const postData = {
          WinRecordID: this.itemInfo.currentTarget.dataset.item.WinRecordId,
          UserID: this.$common.getUid(),
        }
        this.$axios({
          url: 'api/fun/Lottery/V1/Record/User/Confirm',
          data: postData,
        })
          .then((res) => {
            if (res.m === 1) {
              uni.showToast({
                icon: 'none',
                duration: 2000,
                title: '收货成功',
              })
              _this.showConfirm = false
              _this.listPageIndex = 1
              _this.listData = []
              _this.loading = false
              _this.loadText = ''
              _this.over = false

              _this.getWinList(true)
            }
          })
          .catch((res) => {
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })

            _this.showConfirm = false
          })
      },

      confirm(e) {
        this.showConfirm = true
        this.itemInfo = e
      },

      btnCancel() {
        this.showConfirm = false
      },

      btnConfirm(e) {
        this.itemInfo = e
        this.confirmGoods()
      },

      btnCancelExp() {
        this.showExp = false
      },

      btnConfirmExp(e) {
        var text = this.ExpNo
        uni.setClipboardData({
          data: text,
          success: function (res) {
            uni.getClipboardData({
              success: function (res) {
                uni.showToast({
                  icon: 'none',
                  duration: 2000,
                  title: '复制成功',
                })
              },
              fail: function (res) {
                uni.showToast({
                  icon: 'none',
                  duration: 2000,
                  title: '复制失败',
                })
              },
            })
          },
        })
      },
    },
  }
</script>
<style>
  @charset "UTF-8";
  /* views/activity/list/index.wxss */
  .lottery-list .lottery-item .describe .info .info-title,
  .prize-name-main .prize-name-pa .prize-name-text {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
  }
  .info-tab{
    list-style: none;
  }
  ul, li{
    list-style: none;
    padding-left: 0;
  }

  page {
    background-color: #f5f5f5;
  }

  .scan-login-body {
    height: 100vh;
  }

  .highcolor {
    color: #f5a623;
  }

  .graycolor {
    color: #999;
  }

  .smallword {
    font-size: 22rpx;
  }

  .normal-header {
    padding: 0 24rpx;
    padding-bottom: 16rpx;
  }

  /****************定义弹框按钮******************/
  .modal-btn {
    border-radius: 40rpx;
    text-align: center;
    width: 252rpx;
    height: 80rpx;
    line-height: 80rpx;
  }

  .modal-btn-confirm {
    background: linear-gradient(90deg, #f5a623 0%, #ff722b 100%);
    color: #fff;
  }

  .modal-btn-cancel {
    background: #f8f8f8;
    color: #444;
    border: 1rpx solid rgba(5, 5, 5, 0.1);
  }

  .confirm-modal {
    padding: 64rpx 32rpx 48rpx 32rpx;
    text-align: center;
  }
  .confirm-modal .content {
    margin-bottom: 50rpx;
    font-size: 36rpx;
  }
  .confirm-modal .content .num {
    color: #999;
    font-size: 30rpx;
    margin-top: 24rpx;
  }
  .confirm-modal .modal-custom-btns {
    font-size: 32rpx;
    display: flex;
    align-items: center;
    justify-content: space-between;
  }

  /****************定义弹框按钮end******************/
  .info-tab {
    margin-bottom: 16rpx;
  }
  .info-tab ul {
    display: flex;
    justify-content: space-around;
  }
  .info-tab ul li .tab {
    display: inline-block;
    height: 86rpx;
    position: relative;
  }
  .info-tab ul li .tab .word {
    display: inline-block;
    height: 82rpx;
    line-height: 82rpx;
    font-size: 28rpx;
  }
  .info-tab ul li .tab .border {
    display: none;
    height: 6rpx;
    width: 40rpx;
    background-color: #f5a623;
    border-radius: 4rpx;
    position: absolute;
    bottom: 0;
    left: 50%;
    margin-left: -20rpx;
  }
  .info-tab ul li .current {
    color: #f5a623;
    font-weight: bold;
  }
  .info-tab ul li .current .border {
    display: inline-block;
  }

  .content-layout {
    padding: 0 24rpx;
  }

  .tips {
    background: #d4f3d4;
    border-radius: 16rpx;
    padding: 20rpx 25rpx;
    font-size: 24rpx;
    color: #45bb44;
    letter-spacing: 0;
    line-height: 24rpx;
  }
  .tips .iconmessage {
    display: inline-block;
    line-height: 30rpx;
    font-size: 22rpx;
    margin-right: 7rpx;
  }

  .lottery-list .lottery-item {
    padding: 40rpx 24rpx;
    background-color: #fff;
    border-radius: 16rpx;
    margin-bottom: 16rpx;
    position: relative;
  }
  .lottery-list .lottery-item .mark {
    position: absolute;
    color: #999;
    right: 24rpx;
    top: 40rpx;
  }
  .lottery-list .lottery-item .time {
    font-size: 28rpx;
    color: #ff722b;
    letter-spacing: 0;
    line-height: 28rpx;
    margin-bottom: 32rpx;
  }
  .lottery-list .lottery-item .describe {
    display: flex;
    justify-content: space-between;
    align-items: center;
  }
  .lottery-list .lottery-item .describe .pic {
    width: 160rpx;
    height: 160rpx;
    overflow: hidden;
    border-radius: 20rpx;
  }
  .lottery-list .lottery-item .describe .pic image {
    max-width: 160rpx;
    max-height: 160rpx;
  }
  .lottery-list .lottery-item .describe .info .info-title {
    font-size: 30rpx;
    width: 320rpx;
  }
  .lottery-list .lottery-item .describe .info .info-time {
    font-size: 20rpx;
    color: #999;
    margin: 12rpx 0 24rpx 0;
  }
  .lottery-list .lottery-item .describe .info .info-num {
    display: flex;
    justify-content: space-between;
    padding: 9rpx 12rpx;
    font-size: 22rpx;
    color: #444;
    background-color: #eee;
    border-radius: 8rpx;
  }
  .lottery-list .lottery-item .describe .score {
    display: flex;
    align-items: flex-end;
  }
  .lottery-list .lottery-item .describe .score .score-num {
    display: inline-block;
    font-size: 34rpx;
    color: #444;
    line-height: 22px;
    font-weight: bold;
  }
  .lottery-list .lottery-item .describe .score .score-text {
    display: inline-block;
    font-size: 22rpx;
    color: #444;
    line-height: 36rpx;
    font-weight: bold;
    margin-left: 2rpx;
  }
  .lottery-list .lottery-item .get-status {
    margin-top: 10rpx;
    display: flex;
    justify-content: space-between;
    align-items: center;
  }
  .lottery-list .lottery-item .get-status .statu-des {
    font-size: 24rpx;
  }
  .lottery-list .lottery-item .get-status .status-btns {
    display: flex;
    justify-content: flex-end;
  }
  .lottery-list .lottery-item .get-status .status-btns .btn {
    min-width: 160rpx;
    height: 56rpx;
    line-height: 56rpx;
    border-radius: 56rpx;
    text-align: center;
    font-size: 24rpx;
    border: 1px solid #ccc;
    color: #444;
    margin-left: 16rpx;
  }
  .lottery-list .lottery-item .get-status .status-btns .normal-btn {
    border: 1px solid #ccc;
    color: #444;
  }
  .lottery-list .lottery-item .get-status .status-btns .primary-btn {
    border: 1px solid #f5a623;
    color: #f5a623;
  }
  .lottery-list .lottery-item .get-status .status-btns .highlight-btn {
    border: none;
    background-image: linear-gradient(132deg, #f5a623 0%, #ff722b 100%);
    color: #fff;
  }
  .lottery-list .lottery-item .single-btn {
    display: flex;
    justify-content: flex-end;
    align-items: center;
  }
  .lottery-list .lottery-item .single-btn .smallword {
    font-size: 18rpx;
  }

  .prize-name-main {
    margin-top: 32rpx;
  }
  .prize-name-main .prize-name-pa {
    display: flex;
    align-items: center;
  }
  .prize-name-main .prize-name-pa .prize-name-m {
    background-image: linear-gradient(90deg, #ffe751 0%, #fec104 100%);
    border-radius: 4rpx;
    border-radius: 4rpx;
    font-family: PingFangSC-Regular;
    font-size: 20rpx;
    color: #462403;
    letter-spacing: 0;
    padding: 5rpx 10rpx;
  }
  .prize-name-main .prize-name-pa .prize-name-text {
    opacity: 0.96;
    font-family: PingFangSC-Semibold;
    font-size: 24rpx;
    color: #444444;
    letter-spacing: 0;
    line-height: 26rpx;
    margin-left: 8rpx;
    width: 563rpx;
  }

  .logistics-btn {
    justify-content: space-between !important;
  }
  .content {
    background: #fff;
    width: 590rpx;
    border-radius: 28rpx;
    padding: 30rpx;
  }
  .content .company {
    text-align: center;
    font-family: PingFangSC-Semibold;
    font-size: 32rpx;
    margin-top: 10rpx;
    display: flex;
    justify-content: center;
    align-items: center;
  }
  .content .company .left {
    width: 150rpx;
  }
  .content .num {
    text-align: center;
    font-family: PingFangSC-Semibold;
    font-size: 32rpx;
    margin-top: 10rpx;
  }
  .content .btn {
    width: 242rpx;
    background-image: linear-gradient(90deg, #f5a623 0%, #ff722b 100%);
    border-radius: 40rpx;
    font-family: PingFangSC-Semibold;
    font-size: 32rpx;
    height: 80rpx;
    line-height: 80rpx;
    color: #ffffff;
    letter-spacing: 0;
    text-align: center;
    margin: 20rpx auto;
  }
  .expList {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-top: 40rpx;
  }
  .expList .cancel {
    background: #f9f9f9;
    border: 2rpx solid rgba(5, 5, 5, 0.1);
    border-radius: 40rpx;
    width: 252rpx;
    height: 80rpx;
    line-height: 80rpx;
    font-family: PingFangSC-Regular;
    font-size: 32rpx;
    color: #444444;
    letter-spacing: 0;
    text-align: center;
  }
  /*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIiUzQ2lucHV0JTIwY3NzJTIwRjlnX3VfJTNFIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLGdCQUFnQjtBQUNoQixtQ0FBbUM7QUFDbkM7RUFDRSxnQkFBZ0I7RUFDaEIsdUJBQXVCO0VBQ3ZCLG1CQUFtQixFQUFFOztBQUV2QjtFQUNFLHlCQUF5QixFQUFFOztBQUU3QjtFQUNFLGFBQWEsRUFBRTs7QUFFakI7RUFDRSxjQUFjLEVBQUU7O0FBRWxCO0VBQ0UsV0FBVyxFQUFFOztBQUVmO0VBQ0UsZ0JBQWdCLEVBQUU7O0FBRXBCO0VBQ0UsZ0JBQWdCO0VBQ2hCLHFCQUFxQixFQUFFOztBQUV6Qix5Q0FBeUM7QUFDekM7RUFDRSxvQkFBb0I7RUFDcEIsa0JBQWtCO0VBQ2xCLGFBQWE7RUFDYixhQUFhO0VBQ2Isa0JBQWtCLEVBQUU7O0FBRXRCO0VBQ0UsNERBQTREO0VBQzVELFdBQVcsRUFBRTs7QUFFZjtFQUNFLG1CQUFtQjtFQUNuQixXQUFXO0VBQ1gscUNBQXFDLEVBQUU7O0FBRXpDO0VBQ0UsZ0NBQWdDO0VBQ2hDLGtCQUFrQixFQUFFO0VBQ3BCO0lBQ0Usb0JBQW9CO0lBQ3BCLGdCQUFnQixFQUFFO0lBQ2xCO01BQ0UsV0FBVztNQUNYLGdCQUFnQjtNQUNoQixpQkFBaUIsRUFBRTtFQUN2QjtJQUNFLGdCQUFnQjtJQUNoQixhQUFhO0lBQ2IsbUJBQW1CO0lBQ25CLDhCQUE4QixFQUFFOztBQUVwQyw0Q0FBNEM7QUFDNUM7RUFDRSxvQkFBb0IsRUFBRTtFQUN0QjtJQUNFLGFBQWE7SUFDYiw2QkFBNkIsRUFBRTtJQUMvQjtNQUNFLHFCQUFxQjtNQUNyQixhQUFhO01BQ2Isa0JBQWtCLEVBQUU7TUFDcEI7UUFDRSxxQkFBcUI7UUFDckIsYUFBYTtRQUNiLGtCQUFrQjtRQUNsQixnQkFBZ0IsRUFBRTtNQUNwQjtRQUNFLGFBQWE7UUFDYixZQUFZO1FBQ1osWUFBWTtRQUNaLHlCQUF5QjtRQUN6QixtQkFBbUI7UUFDbkIsa0JBQWtCO1FBQ2xCLFNBQVM7UUFDVCxTQUFTO1FBQ1QsbUJBQW1CLEVBQUU7SUFDekI7TUFDRSxjQUFjO01BQ2QsaUJBQWlCLEVBQUU7TUFDbkI7UUFDRSxxQkFBcUIsRUFBRTs7QUFFL0I7RUFDRSxnQkFBZ0IsRUFBRTs7QUFFcEI7RUFDRSxtQkFBbUI7RUFDbkIsb0JBQW9CO0VBQ3BCLG9CQUFvQjtFQUNwQixnQkFBZ0I7RUFDaEIsY0FBYztFQUNkLGlCQUFpQjtFQUNqQixrQkFBa0IsRUFBRTtFQUNwQjtJQUNFLHFCQUFxQjtJQUNyQixrQkFBa0I7SUFDbEIsZ0JBQWdCO0lBQ2hCLGtCQUFrQixFQUFFOztBQUV4QjtFQUNFLG9CQUFvQjtFQUNwQixzQkFBc0I7RUFDdEIsb0JBQW9CO0VBQ3BCLG9CQUFvQjtFQUNwQixrQkFBa0IsRUFBRTtFQUNwQjtJQUNFLGtCQUFrQjtJQUNsQixXQUFXO0lBQ1gsWUFBWTtJQUNaLFVBQVUsRUFBRTtFQUNkO0lBQ0UsZ0JBQWdCO0lBQ2hCLGNBQWM7SUFDZCxpQkFBaUI7SUFDakIsa0JBQWtCO0lBQ2xCLG9CQUFvQixFQUFFO0VBQ3hCO0lBQ0UsYUFBYTtJQUNiLDhCQUE4QjtJQUM5QixtQkFBbUIsRUFBRTtJQUNyQjtNQUNFLGFBQWE7TUFDYixjQUFjO01BQ2QsZ0JBQWdCO01BQ2hCLG9CQUFvQixFQUFFO01BQ3RCO1FBQ0UsaUJBQWlCO1FBQ2pCLGtCQUFrQixFQUFFO0lBQ3hCO01BQ0UsZ0JBQWdCO01BQ2hCLGFBQWEsRUFBRTtJQUNqQjtNQUNFLGdCQUFnQjtNQUNoQixXQUFXO01BQ1gsdUJBQXVCLEVBQUU7SUFDM0I7TUFDRSxhQUFhO01BQ2IsOEJBQThCO01BQzlCLG1CQUFtQjtNQUNuQixnQkFBZ0I7TUFDaEIsV0FBVztNQUNYLHNCQUFzQjtNQUN0QixtQkFBbUIsRUFBRTtJQUN2QjtNQUNFLGFBQWE7TUFDYixxQkFBcUIsRUFBRTtNQUN2QjtRQUNFLHFCQUFxQjtRQUNyQixnQkFBZ0I7UUFDaEIsV0FBVztRQUNYLGlCQUFpQjtRQUNqQixpQkFBaUIsRUFBRTtNQUNyQjtRQUNFLHFCQUFxQjtRQUNyQixnQkFBZ0I7UUFDaEIsV0FBVztRQUNYLGtCQUFrQjtRQUNsQixpQkFBaUI7UUFDakIsaUJBQWlCLEVBQUU7RUFDekI7SUFDRSxpQkFBaUI7SUFDakIsYUFBYTtJQUNiLDhCQUE4QjtJQUM5QixtQkFBbUIsRUFBRTtJQUNyQjtNQUNFLGdCQUFnQixFQUFFO0lBQ3BCO01BQ0UsYUFBYTtNQUNiLHlCQUF5QixFQUFFO01BQzNCO1FBQ0UsaUJBQWlCO1FBQ2pCLGFBQWE7UUFDYixrQkFBa0I7UUFDbEIsb0JBQW9CO1FBQ3BCLGtCQUFrQjtRQUNsQixnQkFBZ0I7UUFDaEIsc0JBQXNCO1FBQ3RCLFdBQVc7UUFDWCxrQkFBa0IsRUFBRTtNQUN0QjtRQUNFLHNCQUFzQjtRQUN0QixXQUFXLEVBQUU7TUFDZjtRQUNFLHlCQUF5QjtRQUN6QixjQUFjLEVBQUU7TUFDbEI7UUFDRSxZQUFZO1FBQ1osbUVBQW1FO1FBQ25FLFdBQVcsRUFBRTtFQUNuQjtJQUNFLGFBQWE7SUFDYix5QkFBeUI7SUFDekIsbUJBQW1CLEVBQUU7SUFDckI7TUFDRSxnQkFBZ0IsRUFBRTs7QUFFeEI7RUFDRSxpQkFBaUIsRUFBRTtFQUNuQjtJQUNFLGFBQWE7SUFDYixtQkFBbUIsRUFBRTtJQUNyQjtNQUNFLGtFQUFrRTtNQUNsRSxtQkFBbUI7TUFDbkIsbUJBQW1CO01BQ25CLCtCQUErQjtNQUMvQixnQkFBZ0I7TUFDaEIsY0FBYztNQUNkLGlCQUFpQjtNQUNqQixtQkFBbUIsRUFBRTtJQUN2QjtNQUNFLGFBQWE7TUFDYixnQ0FBZ0M7TUFDaEMsZ0JBQWdCO01BQ2hCLGNBQWM7TUFDZCxpQkFBaUI7TUFDakIsa0JBQWtCO01BQ2xCLGlCQUFpQjtNQUNqQixhQUFhLEVBQUU7O0FBRXJCO0VBQ0UseUNBQXlDLEVBQUUiLCJmaWxlIjoidG8uY3NzIiwic291cmNlc0NvbnRlbnQiOlsiQGNoYXJzZXQgXCJVVEYtOFwiO1xuLyogdmlld3MvYWN0aXZpdHkvbGlzdC9pbmRleC53eHNzICovXG4ubG90dGVyeS1saXN0IC5sb3R0ZXJ5LWl0ZW0gLmRlc2NyaWJlIC5pbmZvIC5pbmZvLXRpdGxlLCAucHJpemUtbmFtZS1tYWluIC5wcml6ZS1uYW1lLXBhIC5wcml6ZS1uYW1lLXRleHQge1xuICBvdmVyZmxvdzogaGlkZGVuO1xuICB0ZXh0LW92ZXJmbG93OiBlbGxpcHNpcztcbiAgd2hpdGUtc3BhY2U6IG5vd3JhcDsgfVxuXG5wYWdlIHtcbiAgYmFja2dyb3VuZC1jb2xvcjogI2Y1ZjVmNTsgfVxuXG4uc2Nhbi1sb2dpbi1ib2R5IHtcbiAgaGVpZ2h0OiAxMDB2aDsgfVxuXG4uaGlnaGNvbG9yIHtcbiAgY29sb3I6ICNmNWE2MjM7IH1cblxuLmdyYXljb2xvciB7XG4gIGNvbG9yOiAjOTk5OyB9XG5cbi5zbWFsbHdvcmQge1xuICBmb250LXNpemU6IDIycnB4OyB9XG5cbi5ub3JtYWwtaGVhZGVyIHtcbiAgcGFkZGluZzogMCAyNHJweDtcbiAgcGFkZGluZy1ib3R0b206IDE2cnB4OyB9XG5cbi8qKioqKioqKioqKioqKioq5a6a5LmJ5by55qGG5oyJ6ZKuKioqKioqKioqKioqKioqKioqL1xuLm1vZGFsLWJ0biB7XG4gIGJvcmRlci1yYWRpdXM6IDQwcnB4O1xuICB0ZXh0LWFsaWduOiBjZW50ZXI7XG4gIHdpZHRoOiAyNTJycHg7XG4gIGhlaWdodDogODBycHg7XG4gIGxpbmUtaGVpZ2h0OiA4MHJweDsgfVxuXG4ubW9kYWwtYnRuLWNvbmZpcm0ge1xuICBiYWNrZ3JvdW5kOiBsaW5lYXItZ3JhZGllbnQoOTBkZWcsICNmNWE2MjMgMCUsICNmZjcyMmIgMTAwJSk7XG4gIGNvbG9yOiAjZmZmOyB9XG5cbi5tb2RhbC1idG4tY2FuY2VsIHtcbiAgYmFja2dyb3VuZDogI2Y4ZjhmODtcbiAgY29sb3I6ICM0NDQ7XG4gIGJvcmRlcjogMXJweCBzb2xpZCByZ2JhKDUsIDUsIDUsIDAuMSk7IH1cblxuLmNvbmZpcm0tbW9kYWwge1xuICBwYWRkaW5nOiA2NHJweCAzMnJweCA0OHJweCAzMnJweDtcbiAgdGV4dC1hbGlnbjogY2VudGVyOyB9XG4gIC5jb25maXJtLW1vZGFsIC5jb250ZW50IHtcbiAgICBtYXJnaW4tYm90dG9tOiA1MHJweDtcbiAgICBmb250LXNpemU6IDM2cnB4OyB9XG4gICAgLmNvbmZpcm0tbW9kYWwgLmNvbnRlbnQgLm51bSB7XG4gICAgICBjb2xvcjogIzk5OTtcbiAgICAgIGZvbnQtc2l6ZTogMzBycHg7XG4gICAgICBtYXJnaW4tdG9wOiAyNHJweDsgfVxuICAuY29uZmlybS1tb2RhbCAubW9kYWwtY3VzdG9tLWJ0bnMge1xuICAgIGZvbnQtc2l6ZTogMzJycHg7XG4gICAgZGlzcGxheTogZmxleDtcbiAgICBhbGlnbi1pdGVtczogY2VudGVyO1xuICAgIGp1c3RpZnktY29udGVudDogc3BhY2UtYmV0d2VlbjsgfVxuXG4vKioqKioqKioqKioqKioqKuWumuS5ieW8ueahhuaMiemSrmVuZCoqKioqKioqKioqKioqKioqKi9cbi5pbmZvLXRhYiB7XG4gIG1hcmdpbi1ib3R0b206IDE2cnB4OyB9XG4gIC5pbmZvLXRhYiB1bCB7XG4gICAgZGlzcGxheTogZmxleDtcbiAgICBqdXN0aWZ5LWNvbnRlbnQ6IHNwYWNlLWFyb3VuZDsgfVxuICAgIC5pbmZvLXRhYiB1bCBsaSAudGFiIHtcbiAgICAgIGRpc3BsYXk6IGlubGluZS1ibG9jaztcbiAgICAgIGhlaWdodDogODZycHg7XG4gICAgICBwb3NpdGlvbjogcmVsYXRpdmU7IH1cbiAgICAgIC5pbmZvLXRhYiB1bCBsaSAudGFiIC53b3JkIHtcbiAgICAgICAgZGlzcGxheTogaW5saW5lLWJsb2NrO1xuICAgICAgICBoZWlnaHQ6IDgycnB4O1xuICAgICAgICBsaW5lLWhlaWdodDogODJycHg7XG4gICAgICAgIGZvbnQtc2l6ZTogMjhycHg7IH1cbiAgICAgIC5pbmZvLXRhYiB1bCBsaSAudGFiIC5ib3JkZXIge1xuICAgICAgICBkaXNwbGF5OiBub25lO1xuICAgICAgICBoZWlnaHQ6IDZycHg7XG4gICAgICAgIHdpZHRoOiA0MHJweDtcbiAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogI2Y1YTYyMztcbiAgICAgICAgYm9yZGVyLXJhZGl1czogNHJweDtcbiAgICAgICAgcG9zaXRpb246IGFic29sdXRlO1xuICAgICAgICBib3R0b206IDA7XG4gICAgICAgIGxlZnQ6IDUwJTtcbiAgICAgICAgbWFyZ2luLWxlZnQ6IC0yMHJweDsgfVxuICAgIC5pbmZvLXRhYiB1bCBsaSAuY3VycmVudCB7XG4gICAgICBjb2xvcjogI2Y1YTYyMztcbiAgICAgIGZvbnQtd2VpZ2h0OiBib2xkOyB9XG4gICAgICAuaW5mby10YWIgdWwgbGkgLmN1cnJlbnQgLmJvcmRlciB7XG4gICAgICAgIGRpc3BsYXk6IGlubGluZS1ibG9jazsgfVxuXG4uY29udGVudC1sYXlvdXQge1xuICBwYWRkaW5nOiAwIDI0cnB4OyB9XG5cbi50aXBzIHtcbiAgYmFja2dyb3VuZDogI2Q0ZjNkNDtcbiAgYm9yZGVyLXJhZGl1czogMTZycHg7XG4gIHBhZGRpbmc6IDIwcnB4IDI1cnB4O1xuICBmb250LXNpemU6IDI0cnB4O1xuICBjb2xvcjogIzQ1YmI0NDtcbiAgbGV0dGVyLXNwYWNpbmc6IDA7XG4gIGxpbmUtaGVpZ2h0OiAyNHJweDsgfVxuICAudGlwcyAuaWNvbm1lc3NhZ2Uge1xuICAgIGRpc3BsYXk6IGlubGluZS1ibG9jaztcbiAgICBsaW5lLWhlaWdodDogMzBycHg7XG4gICAgZm9udC1zaXplOiAyMnJweDtcbiAgICBtYXJnaW4tcmlnaHQ6IDdycHg7IH1cblxuLmxvdHRlcnktbGlzdCAubG90dGVyeS1pdGVtIHtcbiAgcGFkZGluZzogNDBycHggMjRycHg7XG4gIGJhY2tncm91bmQtY29sb3I6ICNmZmY7XG4gIGJvcmRlci1yYWRpdXM6IDE2cnB4O1xuICBtYXJnaW4tYm90dG9tOiAxNnJweDtcbiAgcG9zaXRpb246IHJlbGF0aXZlOyB9XG4gIC5sb3R0ZXJ5LWxpc3QgLmxvdHRlcnktaXRlbSAubWFyayB7XG4gICAgcG9zaXRpb246IGFic29sdXRlO1xuICAgIGNvbG9yOiAjOTk5O1xuICAgIHJpZ2h0OiAyNHJweDtcbiAgICB0b3A6IDQwcnB4OyB9XG4gIC5sb3R0ZXJ5LWxpc3QgLmxvdHRlcnktaXRlbSAudGltZSB7XG4gICAgZm9udC1zaXplOiAyOHJweDtcbiAgICBjb2xvcjogI2ZmNzIyYjtcbiAgICBsZXR0ZXItc3BhY2luZzogMDtcbiAgICBsaW5lLWhlaWdodDogMjhycHg7XG4gICAgbWFyZ2luLWJvdHRvbTogMzJycHg7IH1cbiAgLmxvdHRlcnktbGlzdCAubG90dGVyeS1pdGVtIC5kZXNjcmliZSB7XG4gICAgZGlzcGxheTogZmxleDtcbiAgICBqdXN0aWZ5LWNvbnRlbnQ6IHNwYWNlLWJldHdlZW47XG4gICAgYWxpZ24taXRlbXM6IGNlbnRlcjsgfVxuICAgIC5sb3R0ZXJ5LWxpc3QgLmxvdHRlcnktaXRlbSAuZGVzY3JpYmUgLnBpYyB7XG4gICAgICB3aWR0aDogMTYwcnB4O1xuICAgICAgaGVpZ2h0OiAxNjBycHg7XG4gICAgICBvdmVyZmxvdzogaGlkZGVuO1xuICAgICAgYm9yZGVyLXJhZGl1czogMjBycHg7IH1cbiAgICAgIC5sb3R0ZXJ5LWxpc3QgLmxvdHRlcnktaXRlbSAuZGVzY3JpYmUgLnBpYyBpbWFnZSB7XG4gICAgICAgIG1heC13aWR0aDogMTYwcnB4O1xuICAgICAgICBtYXgtaGVpZ2h0OiAxNjBycHg7IH1cbiAgICAubG90dGVyeS1saXN0IC5sb3R0ZXJ5LWl0ZW0gLmRlc2NyaWJlIC5pbmZvIC5pbmZvLXRpdGxlIHtcbiAgICAgIGZvbnQtc2l6ZTogMzBycHg7XG4gICAgICB3aWR0aDogMzIwcnB4OyB9XG4gICAgLmxvdHRlcnktbGlzdCAubG90dGVyeS1pdGVtIC5kZXNjcmliZSAuaW5mbyAuaW5mby10aW1lIHtcbiAgICAgIGZvbnQtc2l6ZTogMjBycHg7XG4gICAgICBjb2xvcjogIzk5OTtcbiAgICAgIG1hcmdpbjogMTJycHggMCAyNHJweCAwOyB9XG4gICAgLmxvdHRlcnktbGlzdCAubG90dGVyeS1pdGVtIC5kZXNjcmliZSAuaW5mbyAuaW5mby1udW0ge1xuICAgICAgZGlzcGxheTogZmxleDtcbiAgICAgIGp1c3RpZnktY29udGVudDogc3BhY2UtYmV0d2VlbjtcbiAgICAgIHBhZGRpbmc6IDlycHggMTJycHg7XG4gICAgICBmb250LXNpemU6IDIycnB4O1xuICAgICAgY29sb3I6ICM0NDQ7XG4gICAgICBiYWNrZ3JvdW5kLWNvbG9yOiAjZWVlO1xuICAgICAgYm9yZGVyLXJhZGl1czogOHJweDsgfVxuICAgIC5sb3R0ZXJ5LWxpc3QgLmxvdHRlcnktaXRlbSAuZGVzY3JpYmUgLnNjb3JlIHtcbiAgICAgIGRpc3BsYXk6IGZsZXg7XG4gICAgICBhbGlnbi1pdGVtczogZmxleC1lbmQ7IH1cbiAgICAgIC5sb3R0ZXJ5LWxpc3QgLmxvdHRlcnktaXRlbSAuZGVzY3JpYmUgLnNjb3JlIC5zY29yZS1udW0ge1xuICAgICAgICBkaXNwbGF5OiBpbmxpbmUtYmxvY2s7XG4gICAgICAgIGZvbnQtc2l6ZTogMzRycHg7XG4gICAgICAgIGNvbG9yOiAjNDQ0O1xuICAgICAgICBsaW5lLWhlaWdodDogMjJweDtcbiAgICAgICAgZm9udC13ZWlnaHQ6IGJvbGQ7IH1cbiAgICAgIC5sb3R0ZXJ5LWxpc3QgLmxvdHRlcnktaXRlbSAuZGVzY3JpYmUgLnNjb3JlIC5zY29yZS10ZXh0IHtcbiAgICAgICAgZGlzcGxheTogaW5saW5lLWJsb2NrO1xuICAgICAgICBmb250LXNpemU6IDIycnB4O1xuICAgICAgICBjb2xvcjogIzQ0NDtcbiAgICAgICAgbGluZS1oZWlnaHQ6IDM2cnB4O1xuICAgICAgICBmb250LXdlaWdodDogYm9sZDtcbiAgICAgICAgbWFyZ2luLWxlZnQ6IDJycHg7IH1cbiAgLmxvdHRlcnktbGlzdCAubG90dGVyeS1pdGVtIC5nZXQtc3RhdHVzIHtcbiAgICBtYXJnaW4tdG9wOiAxMHJweDtcbiAgICBkaXNwbGF5OiBmbGV4O1xuICAgIGp1c3RpZnktY29udGVudDogc3BhY2UtYmV0d2VlbjtcbiAgICBhbGlnbi1pdGVtczogY2VudGVyOyB9XG4gICAgLmxvdHRlcnktbGlzdCAubG90dGVyeS1pdGVtIC5nZXQtc3RhdHVzIC5zdGF0dS1kZXMge1xuICAgICAgZm9udC1zaXplOiAyNHJweDsgfVxuICAgIC5sb3R0ZXJ5LWxpc3QgLmxvdHRlcnktaXRlbSAuZ2V0LXN0YXR1cyAuc3RhdHVzLWJ0bnMge1xuICAgICAgZGlzcGxheTogZmxleDtcbiAgICAgIGp1c3RpZnktY29udGVudDogZmxleC1lbmQ7IH1cbiAgICAgIC5sb3R0ZXJ5LWxpc3QgLmxvdHRlcnktaXRlbSAuZ2V0LXN0YXR1cyAuc3RhdHVzLWJ0bnMgLmJ0biB7XG4gICAgICAgIG1pbi13aWR0aDogMTYwcnB4O1xuICAgICAgICBoZWlnaHQ6IDU2cnB4O1xuICAgICAgICBsaW5lLWhlaWdodDogNTZycHg7XG4gICAgICAgIGJvcmRlci1yYWRpdXM6IDU2cnB4O1xuICAgICAgICB0ZXh0LWFsaWduOiBjZW50ZXI7XG4gICAgICAgIGZvbnQtc2l6ZTogMjRycHg7XG4gICAgICAgIGJvcmRlcjogMXB4IHNvbGlkICNjY2M7XG4gICAgICAgIGNvbG9yOiAjNDQ0O1xuICAgICAgICBtYXJnaW4tbGVmdDogMTZycHg7IH1cbiAgICAgIC5sb3R0ZXJ5LWxpc3QgLmxvdHRlcnktaXRlbSAuZ2V0LXN0YXR1cyAuc3RhdHVzLWJ0bnMgLm5vcm1hbC1idG4ge1xuICAgICAgICBib3JkZXI6IDFweCBzb2xpZCAjY2NjO1xuICAgICAgICBjb2xvcjogIzQ0NDsgfVxuICAgICAgLmxvdHRlcnktbGlzdCAubG90dGVyeS1pdGVtIC5nZXQtc3RhdHVzIC5zdGF0dXMtYnRucyAucHJpbWFyeS1idG4ge1xuICAgICAgICBib3JkZXI6IDFweCBzb2xpZCAjZjVhNjIzO1xuICAgICAgICBjb2xvcjogI2Y1YTYyMzsgfVxuICAgICAgLmxvdHRlcnktbGlzdCAubG90dGVyeS1pdGVtIC5nZXQtc3RhdHVzIC5zdGF0dXMtYnRucyAuaGlnaGxpZ2h0LWJ0biB7XG4gICAgICAgIGJvcmRlcjogbm9uZTtcbiAgICAgICAgYmFja2dyb3VuZC1pbWFnZTogbGluZWFyLWdyYWRpZW50KDEzMmRlZywgI2Y1YTYyMyAwJSwgI2ZmNzIyYiAxMDAlKTtcbiAgICAgICAgY29sb3I6ICNmZmY7IH1cbiAgLmxvdHRlcnktbGlzdCAubG90dGVyeS1pdGVtIC5zaW5nbGUtYnRuIHtcbiAgICBkaXNwbGF5OiBmbGV4O1xuICAgIGp1c3RpZnktY29udGVudDogZmxleC1lbmQ7XG4gICAgYWxpZ24taXRlbXM6IGNlbnRlcjsgfVxuICAgIC5sb3R0ZXJ5LWxpc3QgLmxvdHRlcnktaXRlbSAuc2luZ2xlLWJ0biAuc21hbGx3b3JkIHtcbiAgICAgIGZvbnQtc2l6ZTogMThycHg7IH1cblxuLnByaXplLW5hbWUtbWFpbiB7XG4gIG1hcmdpbi10b3A6IDMycnB4OyB9XG4gIC5wcml6ZS1uYW1lLW1haW4gLnByaXplLW5hbWUtcGEge1xuICAgIGRpc3BsYXk6IGZsZXg7XG4gICAgYWxpZ24taXRlbXM6IGNlbnRlcjsgfVxuICAgIC5wcml6ZS1uYW1lLW1haW4gLnByaXplLW5hbWUtcGEgLnByaXplLW5hbWUtbSB7XG4gICAgICBiYWNrZ3JvdW5kLWltYWdlOiBsaW5lYXItZ3JhZGllbnQoOTBkZWcsICNGRkU3NTEgMCUsICNGRUMxMDQgMTAwJSk7XG4gICAgICBib3JkZXItcmFkaXVzOiA0cnB4O1xuICAgICAgYm9yZGVyLXJhZGl1czogNHJweDtcbiAgICAgIGZvbnQtZmFtaWx5OiBQaW5nRmFuZ1NDLVJlZ3VsYXI7XG4gICAgICBmb250LXNpemU6IDIwcnB4O1xuICAgICAgY29sb3I6ICM0NjI0MDM7XG4gICAgICBsZXR0ZXItc3BhY2luZzogMDtcbiAgICAgIHBhZGRpbmc6IDVycHggMTBycHg7IH1cbiAgICAucHJpemUtbmFtZS1tYWluIC5wcml6ZS1uYW1lLXBhIC5wcml6ZS1uYW1lLXRleHQge1xuICAgICAgb3BhY2l0eTogMC45NjtcbiAgICAgIGZvbnQtZmFtaWx5OiBQaW5nRmFuZ1NDLVNlbWlib2xkO1xuICAgICAgZm9udC1zaXplOiAyNHJweDtcbiAgICAgIGNvbG9yOiAjNDQ0NDQ0O1xuICAgICAgbGV0dGVyLXNwYWNpbmc6IDA7XG4gICAgICBsaW5lLWhlaWdodDogMjZycHg7XG4gICAgICBtYXJnaW4tbGVmdDogOHJweDtcbiAgICAgIHdpZHRoOiA1NjNycHg7IH1cblxuLmxvZ2lzdGljcy1idG4ge1xuICBqdXN0aWZ5LWNvbnRlbnQ6IHNwYWNlLWJldHdlZW4gIWltcG9ydGFudDsgfVxuIl19 */
</style>
