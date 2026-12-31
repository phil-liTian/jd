<template>
  <view>
    <mc-head :title="jifen + '领取'"></mc-head>
    <view :style="wrapStyle">
      <mc-resulttip
        :statusText="resultData.statusText"
        :defaultBtnText="resultData.defaultBtnText"
        :primaryBtnText="resultData.primaryBtnText"
        @primaryevent="handlebtn(resultData.bindprimaryevent)"
        :iconType="resultData.iconType"
        :isCustomSlot="resultData.isCustomSlot"
        :btnCount="resultData.btnCount"
        :describeText="resultData.describeText"
        :iconColor="resultData.iconColor"
      ></mc-resulttip>
    </view>
    <!-- 推荐位 -->
    <mc-featured :linkUrl="recommendData.ResUrl" :customStyle="'padding: 46rpx 0 24rpx;'" :imgUrl="recommendData.Photo"></mc-featured>
    <mc-official-account></mc-official-account>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        resultData: {
          iconColor: '',
          describeText: '',
          btnCount: '',
          isCustomSlot: '',
          iconType: '',
          bindprimaryevent: '',
          binddefaultevent: '',
          primaryBtnText: '',
          defaultBtnText: '',
          statusText: '',
        },
        isShow: false,
        recommendData: {
          Photo: '',
          ResUrl: '',
        },
        errMsg: '',
        id: '',
        jifen: '',
      }
    },

    props: {},
    onLoad: function (options) {
      this.options = this.$Route.query
      const state = this.options.state
      const id = this.options.id

      if (!this.$common.isNullOrEmpty(this.options.errMsg)) {
        this.errMsg = this.options.errMsg
      }

      this.id = id
      this.jifen = this.$store.getters.ext.jifen
      this.getStates(state)
      this.getrecommend()
      this.Sa = {
        ...this.Sa,
        id: this.options.opsdata,
      }
    },
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    methods: {
      /**
       * 生命周期函数--监听页面加载
       */
      //获取商场推荐位
      async getrecommend() {
        const res = await this.$axios({
          url: 'api/content/Recommend/GetRecommend',
          data: {
            MallID: this.$store.getters.mid,
            ModuleID: 6,
            RefID: '',
            SubModuleID: 61,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          var imgUrl = this.$common.formatImgUrl(res.d.Photo)
          res.d.Photo = imgUrl

          if (this.$common.isNullOrEmpty(res.d.ResUrl)) {
            res.d.ResUrl = ''
          }

          this.recommendData = res.d
        }
      },
      handlebtn(btntype) {
        if (btntype === 'checkPoint') {
          this.checkPoint()
        } else {
          this.getBonus()
        }
      },
      getStates(state) {
        const resultData = {}
        switch (state) {
          case '3':
          case '4':
            resultData.statusText = '二维码有误请到服务台进行人工' + this.jifen + '！'
            resultData.btnCount = '0'
            resultData.iconType = 'warn'
            resultData.iconColor = '#fd6a5f'
            break

          case '5':
          case '6':
            resultData.statusText = '该小票已被领取'
            resultData.isCustomSlot = true
            resultData.iconType = 'warn'
            resultData.iconColor = '#fd6a5f'
            break

          case '7':
            resultData.statusText = this.jifen + '领取成功'
            resultData.btnCount = '1'
            resultData.iconType = 'success'
            resultData.iconColor = '$redtip-color'
            resultData.primaryBtnText = '查看' + this.jifen + '详情'
            resultData.bindprimaryevent = 'checkPoint'
            break

          case '8':
            resultData.statusText = this.jifen + '领取失败'
            resultData.describeText = '很抱歉，服务器开小差了，请稍后再试！'
            resultData.btnCount = '1'
            resultData.iconType = 'warn'
            resultData.iconColor = '#fd6a5f'
            resultData.primaryBtnText = '立即重试'
            resultData.bindprimaryevent = 'getBonus'
            break

          case '9':
            resultData.statusText = '已过有效期，下次请尽早领取！'
            resultData.isCustomSlot = true
            resultData.iconType = 'warn'
            resultData.iconColor = '#fd6a5f'
            break

          case '10':
            resultData.statusText = '您的' + this.jifen + '申请已提交，系统正在处理中，您可以稍后在' + this.jifen + '详情中查看结果。请保留您的二维码小票直至确认' + this.jifen + '成功'
            resultData.btnCount = '1'
            resultData.iconType = 'success'
            resultData.iconColor = '$redtip-color'
            resultData.primaryBtnText = '查看' + this.jifen + '详情'
            resultData.bindprimaryevent = 'checkPoint'
            break

          case '-100':
            resultData.statusText = this.errMsg
            resultData.btnCount = '0'
            resultData.iconType = 'warn'
            resultData.iconColor = '#fd6a5f'
            break
        }

        this.resultData = resultData
      },
      checkPoint() {
        const mybonusUrl = `/v/user/point/list/index`
        this.$common.goRoutePage({ url: mybonusUrl })
      },
      async getBonus() {
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_P}/Consume/GetBonus`,
          data: {
            MallID: this.$store.getters.mid,
            PprID: this.id,
          },
        })
        uni.showLoading({
          title: '加载中',
          mask: true,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          uni.hideLoading()
          const state = res.d.State
          this.getStates(state)
        }
      },
    },
  }
</script>
<style>
  page {
    background-color: #fff;
    height: 100vh;
  }
</style>
<style lang="scss" scoped>
  .pay-stat {
    margin-top: 140rpx;
    text-align: center;
    .pay-stat-fail {
      display: block;
      margin: 0 auto;
      width: 128rpx;
      height: 128rpx;
      background: url('https://i1.mallcoo.cn/sp_mall/6eyfyc07-eaa6-46a4-b284-75120b9a8d6c.png') no-repeat;
      background-size: 100% auto;
    }
    .pay-txt {
      margin-top: 32rpx;
      color: #45bb44;
    }
  }
</style>
