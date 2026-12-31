<template>
  <view>
    <!-- 顶部导航 -->
    <mc-head title="领取券"></mc-head>
    <!-- 主体内容 -->
    <view class="padb60 pagebottom190" :style="wrapStyle + ';'">
      <view v-if="quanListLength > 0">
        <image src="https://i1.mallcoo.cn/sp_mall/7046tf4a-80c1-45f1-b7c3-07c8db8697b6.png" mode="widthFix" class="apic"></image>
        <view class="quan-body">
          <mc-quan ref="mcquan" :customQuanData="customQuanData"></mc-quan>
        </view>
        <view class="fixb_btn">
          <button class="btn2" @click="handleReceiveAll">全部领取</button>
        </view>
      </view>
      <view class="result" v-if="isShowNodata">
        <view class="infoendMain">
          <view class="infoend-top infoend-fail">
            <view class="infoend-top-img"></view>
            <view class="infoend-statu">{{ nodataText }}</view>
            <view class="infoend-tips">请联系商场工作人员</view>
          </view>
          <view class="result-foot">
            <button class="s_btn_lg font16" data-url="v/coupon/mycoupon/index" @click="gotoPage">去券包查看</button>
          </view>
        </view>
      </view>
    </view>
    <!-- 弹窗组件 -->
    <mc-modal ref="mcModal"></mc-modal>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    components: {},
    data() {
      return {
        // 查询参数
        frozenID: '',
        guid: '',
        shopId: 0,

        // 领取结果页面路径
        allHerf: '',

        // 券组件数据对象
        customQuanData: {},
        // 券组件数据数量
        quanListLength: 0,
        // 无数据UI显示隐藏控制
        isShowNodata: false,
        // 无数据UI文案
        nodataText: '',

        // 按钮节流防重
        btnDisabled: false,
        // 弹窗配置
        popObj: {
          show: false,
          type: 0,
          btnType: 2,
          cancelText: '',
          confirmText: '',
          content: '',
        },
      }
    },
    computed: {
      ...mapGetters(['mid', 'domain']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad() {
      const options = this.$Route.query
      this.frozenID = decodeURIComponent(options.id || 4208)
      this.guid = decodeURIComponent(options.guid || '951981e8f42a6f3c')
      this.shopId = this.$common.isNullOrEmpty(options.shopId) ? 0 : options.shopId
      this.allHerf = `v/coupon/mycoupon/getCouponListResult?id=${encodeURIComponent(this.frozenID)}&guid=${encodeURIComponent(this.guid)}&shopId=${this.shopId}`

      this.getListData()
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {},
    /**
     * 生命周期函数--监听页面初次渲染完成
     * 在此处对 handleReceiveAll 做节流包装，保证节流闭包只创建一次
     */
    created() {
      this.handleReceiveAll = this.$common.throttle(function () {
        if (this.btnDisabled) return
        this.btnDisabled = true
        this.checkReceiveAll()
      }, 500)
    },
    methods: {
      // 获取领取券列表
      async getListData() {
        const res = await this.$axios({
          url: 'a/catcoupon/API/mycoupon/ReceiveCouponList',
          data: {
            MallID: this.mid,
            ID: this.frozenID,
            GUID: this.guid,
          },
        })
        if (res.d) {
          var result = res.d
          if (result != null && result.RefCouponRecordList.length > 0) {
            const quanList = []
            const arr = []
            const curArr = result.RefCouponRecordList
            for (let j = 0, len = curArr.length; j < len; j++) {
              if (!arr.includes(curArr[j].PICMID)) {
                const TotalPutCount = curArr.filter((item) => item.PICMID === curArr[j].PICMID).reduce((accumulator, currentValue) => accumulator + currentValue.PutCount, 0)
                quanList.push({
                  ID: curArr[j].PICMID,
                  quanText: 'X' + TotalPutCount,
                  showCustomText: true,
                  quanExtData: {
                    text: curArr[j].WXReceiveStateDesc,
                    disabled: curArr[j].IsReceivedSuccess,
                    id: curArr[j].PICMID,
                    openHighVerify: false,
                  },
                })
                arr.push(curArr[j].PICMID)
              } else {
                continue
              }
            }

            this.quanListLength = result.RefCouponRecordList.length
            this.customQuanData = {
              quanList,
            }
          } else {
            this.isShowNodata = true
            this.nodataText = '优惠券已被领取！'
          }
        } else {
          this.isShowNodata = true
          this.nodataText = '哎呀，暂时没有可以领取的的券哦！'
        }
      },

      // 调用全部领取校验接口
      async checkReceiveAll() {
        const [err, res] = await this.$axios({
          url: 'a/catcoupon/API/MyCoupon/CheckRecieveALLCatCoupon',
          data: {
            MallID: this.mid,
            ID: this.frozenID,
            GUID: this.guid,
          },
        })
          .then((res) => [null, res])
          .catch((err) => [err, null])
        // 网络错误
        if (err) {
          this.$common.showToast('请求失败')
          this.getNormalCoupon()
          return
        }
        if (res.m == 1 && res.d) {
          const code = res.d.CodeType
          switch (code) {
            case 1:
              // 正常跳转
              this.getNormalCoupon()
              break
            case 2:
              this.popObj = {
                tit: '温馨提示',
                show: true,
                btnType: 2,
                cancelText: '领取其他',
                confirmText: '开通会员',
                content: res.d.CodeMsg || '部分会员限制',
                type: code,
              }
              this.showPop()
              break
            case 3:
              this.popObj = {
                tit: '温馨提示',
                show: true,
                btnType: 2,
                cancelText: '取消',
                confirmText: '开通会员',
                content: res.d.CodeMsg || '会员限制，是否开通会员',
                type: code,
              }
              this.showPop()
              break
            case 4:
              this.popObj = {
                tit: '温馨提示',
                show: true,
                btnType: 1,
                cancelText: '',
                confirmText: '取消',
                content: res.d.CodeMsg || '',
                type: code,
              }
              this.showPop()
              break
            case 5:
              this.popObj = {
                tit: '温馨提示',
                show: true,
                btnType: 2,
                cancelText: '取消',
                confirmText: '领取其他',
                content: res.d.CodeMsg || '',
                type: code,
              }
              this.showPop()
              break
          }
        } else {
          this.$common.showToast(res.e || '请求失败')
          this.getNormalCoupon()
        }
      },

      // 弹出确认弹窗
      showPop() {
        this.$showModal({
          title: this.popObj.tit,
          content: this.popObj.content,
          showCancel: this.popObj.btnType == 2,
          showConfirm: true,
          cancelText: this.popObj.cancelText,
          confirmText: this.popObj.confirmText,
          success: this.handlePopCallback,
        })
      },

      // 弹窗回调（单一 success 回调，按 confirm/cancel + type 路由）
      handlePopCallback(res) {
        if (res.confirm) {
          this.handlePopConfirm()
        } else if (res.cancel) {
          this.handlePopCandel()
        }
        this.btnDisabled = false
      },

      // 弹窗 - 取消/左按钮
      handlePopCandel() {
        if (this.popObj.type == 2) {
          this.getNormalCoupon()
        } else {
          this.popObj.show = false
          this.$hideModal()
        }
      },

      // 弹窗 - 确认/右按钮
      handlePopConfirm() {
        if (this.popObj.type == 2 || this.popObj.type == 3) {
          // 开通会员
          const url = this.domain + 'a/user/' + this.mid + '/OBC?redirectUrl=' + encodeURIComponent(this.pageUrl)
          this.$common.goRoutePage({ url })
          this.popObj.show = false
          this.$hideModal()
        } else if (this.popObj.type == 5) {
          // 正常领取
          this.getNormalCoupon()
        } else {
          this.popObj.show = false
          this.$hideModal()
        }
      },

      // 正常领取 - 关闭弹窗并跳转领取结果页
      getNormalCoupon() {
        this.popObj.show = false
        this.$hideModal()
        this.$common.goRoutePage({ url: this.allHerf })
        setTimeout(() => {
          this.btnDisabled = false
        }, 300)
      },
    },
  }
</script>

<style lang="scss" scoped>
  .apic {
    width: 750rpx;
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

  .quan-body {
    padding: 24rpx $padlr_normal;
  }
</style>
