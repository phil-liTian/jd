<template>
  <view>
    <mc-head backdelta="1" homeurl="123" :title="`${fundname}订单`" backgroundValue="transparent"></mc-head>
    <view class="storedlist gl_hd" :style="wrapStyle">
      <view class="storedinner">
        <!--tab切换-->
        <view class="top" id="top">
          <view class="switch_box">
            <view :class="'switch_btn switch_btn_left ' + (btnType == '' ? 'switch_btn_cur' : '')" @click="HandTypeClick('')">全部 </view>
            <view :class="'switch_btn switch_btn_mid  ' + (btnType == 2 ? 'switch_btn_cur' : '')" @click="HandTypeClick(2)">待支付 </view>
            <view :class="'switch_btn switch_btn_right  ' + (btnType == 1 ? 'switch_btn_cur' : '')" @click="HandTypeClick(1)"> 已支付</view>
          </view>
        </view>
        <view class="list" :style="'height:' + windowHeight + 'px;'" v-if="showView">
          <block v-if="list.length > 0">
            <view v-for="(itemlist, itemlistidx) in list" :key="itemlistidx" class="item">
              <view class="m-box">
                <view class="m_tit">{{ itemlist.createTime }}</view>
                <view :class="'ritext ' + itemlist.statusCalss"
                  >{{ itemlist.status }}
                  <!-- <text v-if="itemlist.hasRefunded == 6 || itemlist.hasRefunding || itemlist.refundFail" :class="'marl10 ' + (itemlist.hasRefunded ? 'ritext_green' : itemlist.hasRefunding ? 'ritext_ye' : 'ritext_gray')">
                    {{ itemlist.hasRefunded ? '已退款' : itemlist.hasRefunding ? ' 退款中' : '退款失败' }}
                  </text> -->
                </view>
              </view>
              <view class="con">
                <view class="m-box m-box_normal">
                  <view class="rinormal">订单编号</view>
                  <view class="rinormal">{{ itemlist.orderNo }}</view>
                </view>
                <view class="m-box m-box_normal">
                  <view class="rinormal">{{ fundname }}账号名称</view>
                  <view class="rinormal">{{ itemlist.templateName }}</view>
                </view>
                <view class="m-box m-box_normal" v-if="itemlist.accountNo != ''">
                  <view class="rinormal">{{ fundname }}账号</view>
                  <view class="rinormal">{{ itemlist.accountNo }}</view>
                </view>
                <view class="m-box m-box_normal">
                  <view class="rinormal">转入金额</view>
                  <view class="rinormal">￥{{ itemlist.amount }}</view>
                </view>
              </view>
              <view class="storebtns" v-if="itemlist.orderStatus == 1">
                <view class="countimes">转入剩余时间{{ itemlist.countdownTime }}</view>
                <view class="btms_time">
                  <view class="btn" @click="cancleOrder(itemlist.id)">取消订单</view>
                  <view class="btn btn_cur" @click="buyagain(itemlist)">立即支付</view>
                </view>
              </view>
              <!-- <view class="b-use" data-url="v/storedCard/storedlist/index" @click="gotoPage" v-if="itemlist.orderDetailStatus == 8 && btnType == 1">去使用</view> -->
            </view>
          </block>
          <!--暂无数据-->
          <view class="item nodataimg" v-if="list.length < 1">
            <image class="imgs" src="https://i1.mallcoo.cn/sp_mall/68wa33b7-6231-4cf5-92de-711d6a7a4398.png"> </image>
            <view class="tit">暂无订单哦~</view>
          </view>
        </view>
      </view>
    </view>

    <!-- 授权弹窗 -->
    <mc-modal ref="authDialog">
      <view class="authcontent">
        <view class="closeico" @click="closepop"></view>
        <view class="t1"
          >感谢您选择储值卡服务，我们非常注重您的个人信息安全和隐私保护。依据最新法律要求，使用我们产品前，请仔细阅读并同意<text class="fc_default" @click="gotoPage" data-url="v/general/customeagreement?agreementType=alipayfund"
            >《服务协议和隐私政策》</text
          >，以便我们向您提供更优质的服务！ 为保障产品正常使用，需点击下方接受并授权按钮，我们承诺将尽全力保护您的个人信息及合法权益，再次感谢您的信任！</view
        >
        <view class="t2">*根据法律规定，您若不同意将无法使用储值卡相关功能</view>
      </view>
    </mc-modal>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        pageIndex: 1,
        pageSize: 10,
        list: [],
        btnType: '',
        //1已支付 2 待支付
        intervalStarted: false,
        setTimeInterval: '',
        dateNow: 0,
        //服务器当前时间
        timeDiff: 0,
        //服务器当前时间与手机当前时间差
        showView: false,
        authdata: '',
        baseInfo: {},
        //基础信息
        fundname: '',
      }
    },

    props: {},
    onLoad(options) {
      this.fundname = this.$common.getCookie(`${this.$store.getters.mid}_fundname`) || '专用金'
      this.$common.setNavigationBarTitle({
        title: `${this.fundname}订单`,
      })
      this.btnType = options?.orderType || ''
      // this.getbaseinfo()
      this.getList()
      // this.getAuthState()
      this.getscrollHeight()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {
      this.pullDownComponent?.pullDownScrollTop()

      if (this.list != null && this.list.length > 0) {
        this.dateNow = Date.now() - this.timeDiff
        this.handleInterval()
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide() {
      this.intervalStarted = false
      clearInterval(this.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.intervalStarted = false
      clearInterval(this.setTimeInterval)
    },

    onReachBottom() {
      this.getList()
    },
    methods: {
      buyagain(item) {
        my.tradePay({
          // 调用统一收单交易创建接口（alipay.trade.create），获得返回字段支付宝交易号 trade_no
          orderStr: item.orderStr,
          success: (res1) => {
            if (res1?.resultCode == 6001) {
              this.$common.goRoutePage({ url: `v/alipayfund/orderList`, routeType: 'replace' })
            } else {
              this.$common.goRoutePage({ url: `v/alipayfund/payresult?id=${item.id}&orderno=${item.orderNo}`, routeType: 'replaceAll' })
            }
          },
          fail: (error) => {
            console.error('调用 my.tradePay 失败: ', JSON.stringify(error))
          },
        })
      },

      //取消订单
      async cancleOrder(id) {
        const res = await this.$axios({
          url: `api/alipaypvc/order/cancel`,
          data: {
            mallId: this.$store.getters.mid,
            id: id,
          },
        })
        uni.showLoading({
          title: '加载中...',
        })
        if (res.m === 1) {
          clearInterval(this.setTimeInterval)
          uni.hideLoading()

          if (res?.d?.bizCode == 1) {
            this.$common.showToast('取消成功')
            this.pageIndex = 1
            this.list = []
            this.timeDiff = 0
            this.dateNow = 0
            this.intervalStarted = false
            this.showView = false
            this.getList()
          } else {
            this.$common.showToast(res?.d?.msg ? res?.d?.msg : '取消失败请重试')
          }
        } else {
          uni.hideLoading()
          this.$common.showToast(res?.d?.e ? res.d.e : '取消失败请重试')
        }
      },

      HandTypeClick(e) {
        clearInterval(this.setTimeInterval)
        this.btnType = e
        this.pageIndex = 1
        this.list = []
        this.timeDiff = 0
        this.dateNow = 0
        this.setTimeInterval = false
        this.intervalStarted = ''
        this.showView = false
        this.getList()
      },

      getscrollHeight() {
        setTimeout(async () => {
          const res = await this.$common.queryElementInfoSync('#top')
          if (res != null && res?.height) {
            this.windowHeight = this.windowHeight - res.height - res.top
          }
        }, 300)
      },

      checkauth() {
        const baseInfo = this.baseInfo
        const authdata = this.authdata

        if (baseInfo.grantNeed && !authdata?.grant) {
          //出授权弹框
          this.$showModal({
            name: 'authDialog',
            title: '服务协议和隐私政策',
            confirmText: '接受并授权',
            cancelText: '不同意',
            success: (res) => {
              if (res.confirm) {
                this.confirmAuth()
              } else {
                this.cancelAuth()
              }
            },
          })
        }
      },

      //获取海报
      async getbaseinfo() {
        const res = await this.$axios({
          url: `api/alipaypvc/baseConfig/get`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d.data)) {
          let result = res.d.data

          result.cardStorePostPic = this.$common.formatImgUrl(result.cardStorePostPic, 686, 320)

          this.baseInfo = result
          this.checkauth()
        }
      },

      //判断是否授权 一次性授权当点击授权后再进入就不会再弹框
      async getAuthState() {
        const res = await this.$axios({
          url: `api/alipaypvc/grantRecord/getByUser`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        if (res.m === 1) {
          this.authdata = res.d.data
          this.checkauth()
        }
      },

      //关闭授权弹框
      closepop() {
        this.$hideModal({ name: 'authDialog' }) //强制返回
        this.cancelAuth()
      },

      //不同意授权
      cancelAuth() {
        if (getCurrentPages().length === 1) {
          //说明当前是第一页
          this.$common.goHomePage()
        } else {
          //返回上一页
          uni.navigateBack({
            delta: 1,
          })
        }
      },

      //同意授权
      async confirmAuth() {
        const res = await this.$axios({
          url: `api/alipaypvc/GrantRecord/Confirm`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        if (!(res.m === 1 && res.d.bizCode === 1)) {
          this.cancelAuth()
        }
      },

      async getList() {
        //first:是否初次加载
        uni.showLoading({
          title: '加载中...',
        })
        const res = await this.$axios({
          url: `api/alipaypvc//order/getList`,
          data: {
            mallId: this.$store.getters.mid,
            pageIndex: this.pageIndex,
            pageSize: this.pageSize,
            orderStatus: this.btnType,
          },
        })

        if (res?.d?.bizCode === 1) {
          uni.hideLoading()

          if (res?.d?.data?.length > 0) {
            const result = res.d.data
            this.handelResult(result)
            this.showView = true
            this.pageIndex += 1
          } else {
            if (this.pageIndex === 1) {
              this.list = []
            }

            this.showView = true
          }
        } else {
          uni.hideLoading()
          this.showView = true
          this.$common.showToast(res?.msg || '请求失败')
        }
      },

      handelResult(listdata) {
        listdata.forEach((item) => {
          item.createTime = item?.createTime ? this.$common.dateFormat(item.createTime, 'yyyy/MM/dd HH:mm:ss') : ''
          item.serverTime = this.$common.dateFormat(item.serverTime ? item.serverTime : new Date(), 'yyyy/MM/dd HH:mm:ss')
          item.exprieTime = new Date(item.createTime).getTime() + 15 * 60 * 1000
          item.serverTime1 = new Date(item.serverTime).getTime()
          item.cardNo = this.$common.isNullOrEmpty(item.cardNo) ? '' : item.cardNo

          switch (item.orderStatus) {
            case 1: //待支付
              item.status = '待支付'
              item.statusCalss = 'ritext_ye border'
              break
            case 3:
              //已取消
              item.status = '已取消'
              item.statusCalss = 'ritext_gray border'
              break
            case 4:
              //已支付
              item.status = '转入中'
              item.statusCalss = 'ritext_ye border'
              break
            case 5:
              //交易成功
              item.status = '已转入'
              item.statusCalss = 'ritext_green border'
              break

            case 6:
              item.hasRefunding = true
              //交易失败
              item.status = '退款中'
              item.statusCalss = 'ritext_ye border'
              break
            case 7:
              item.hasRefunded = true
              //交易失败
              item.status = '已退款'
              item.statusCalss = 'ritext_green border'
              break
            case 8:
              item.refundFail = true
              //交易失败
              item.status = '退款失败'
              item.statusCalss = 'ritext_gray border'
              break
          }
        })
        this.list = this.list.concat(listdata) //只要有一个未支付的就去调用
        const hasNeedPay = this.list.some((item) => {
          return item.orderStatus == 1
        })

        if (hasNeedPay) {
          this.dateNow = this.list[0].serverTime1
          this.timeDiff = Date.now() - this.dateNow
          this.handleInterval()
        }
      },

      handleInterval() {
        if (this.list == null || this.list.length == 0) {
          return
        }

        if (this.intervalStarted) {
          return
        }

        this.intervalStarted = true //todo 开启定时器

        this.timeInterval()
      },

      timeInterval() {
        this.setTimeInterval = setInterval(() => {
          this.countDown()
        }, 1000)
      },
      countDown() {
        let list = this.list
        let dateNow = this.dateNow
        if (list.length == 0) return
        list.forEach((item) => {
          if (item.orderStatus == 1) {
            if (item.exprieTime > dateNow) {
              item.countdownTime = `${this.wen(parseInt((item.exprieTime - dateNow) / 1000))}`
            } else {
              item.orderDetailStatus = 10
              item.orderStatus = 10
              item.status = '已取消'
              item.statusCalss = 'ritext_gray border'
            }
          }
        })

        dateNow += 1000
        this.list = list
        this.$forceUpdate()
        this.dateNow = dateNow
      },
      wen(leftTime) {
        let s = leftTime % 60
        let m = parseInt((leftTime / 60) % 60)
        let h = parseInt((leftTime / 3600) % 24)
        let ss = s < 10 ? '0' + s : s
        let mm = m < 10 ? '0' + m : m
        let hh = h < 10 ? '0' + h : h
        return `${mm}分${ss}秒`
      },
    },
  }
</script>
<style>
  page {
    background: #fff;
  }
</style>
<style lang="scss" scoped>
  @import './assets/common';
  .gl_hd::before {
    height: 320rpx;
  }
  .storedlist {
    .top {
      width: 100%;
      display: flex;
      justify-content: center;
      margin: 20rpx 0;
      position: relative;
      padding: 0 $padlr_normal;
      .switch_box {
        display: flex;
        font-size: 28rpx;
        width: 100%;
        .switch_btn {
          width: 100%;
          height: 60rpx;
          border: 2rpx solid #ffffff;
          z-index: 2;
          display: flex;
          justify-content: center;
          align-items: center;
          background: #fff;
          color: #fff;
          font-weight: $font-weight-bold;
          &_right {
            border-radius: 0 30rpx 30rpx 0;
            background: rgba(216, 216, 216, 0);
            border-width: 2rpx 2rpx 2rpx 0;
          }
          &_left {
            border-radius: 30rpx 0 0 30rpx;
            background: rgba(216, 216, 216, 0);
            border-width: 2rpx 0 2rpx 2rpx;
          }
          &_mid {
            background: rgba(216, 216, 216, 0);
            border-width: 2rpx;
          }

          &_cur {
            background: #fff;
            color: $theme-color;
          }
        }
      }
    }
    .list {
      border-radius: 16rpx;
      margin-top: 20rpx;
      .item {
        box-shadow: 0 0 16rpx 0 rgba(0, 0, 0, 0.08);
        background: $white;
        border-radius: 16rpx;
        margin: 0 $padlr_normal 20rpx;
        padding: 0 24rpx 24rpx;
        .m-box {
          display: flex;
          justify-content: space-between;
          align-items: center;
          padding: 28rpx 0;
          border-bottom: 1rpx solid $border-gray-color;
          &_normal {
            padding: 0 0 22rpx 0;
            border-bottom: 0;
            &:last-child {
              padding: 0;
            }
          }
          .m_tit {
            font-size: 24rpx;
            color: #606266;
            font-weight: $font-weight-bold;
          }
          .ritext {
            font-size: 20rpx;
            padding: 6rpx 10rpx;
            display: flex;
            align-items: center;
            justify-content: center;
            &_green {
              color: #67c23a;
              &.border {
                border: 1rpx solid #67c23a;
                border-radius: 6rpx;
                background: rgba(103, 194, 58, 0.1);
              }
            }
            &_gray {
              color: #c0c4cc;
              &.border {
                border: 1rpx solid #c0c4cc;
                border-radius: 6rpx;
                background: rgba(192, 196, 204, 0.1);
              }
            }
            &_ye {
              color: $theme-color;
              &.border {
                border: 1rpx solid $theme-color;
                border-radius: 6rpx;
                background: rgba(230, 162, 60, 0.1);
              }
            }
          }
          .rinormal {
            font-size: 24rpx;
            color: #606267;
            text-align: right;
            line-height: 28rpx;
          }
        }
        .con {
          padding: 28rpx 0;
        }
        .b-use {
          font-size: 28rpx;
          color: $theme-color;
          border-top: 1rpx solid $border-gray-color;
          padding-top: 28rpx;
          display: flex;
          align-items: center;
          justify-content: center;
        }
        .storebtns {
          display: flex;
          align-items: center;
          justify-content: center;
          .countimes {
            font-size: 24rpx;
            color: #999;
          }
          .btms_time {
            margin-left: auto;
            display: flex;
            .btn {
              width: 180rpx;
              height: 56rpx;
              line-height: 56rpx;
              text-align: center;
              border: 1px solid rgba(5, 5, 5, 0.1);
            }
          }
        }
      }

      .nodataimg {
        padding: 220rpx 0;
      }
      .marl10 {
        margin-left: 10rpx;
      }
    }
    .cancleorderbtn {
      border: 0;
      background: #fff;
      font-size: 24rpx;
      color: $level2-font-color;
    }
  }
</style>
