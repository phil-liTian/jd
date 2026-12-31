<template>
  <web-view v-if="webViewUrl" :src="webViewUrl" @message="onmessage"></web-view>
</template>

<script>
  import { mapGetters } from 'vuex'

  export default {
    data() {
      return {
        webViewUrl: '',
        pageUrl: '',
        CardNo: '',
        openCardUrl: 'v/user/obc/index',
      }
    },

    components: {},
    props: {},
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad() {
      const mid = this.$store.getters.mid
      const { query } = this.$Route
      this.options = query
      console.log('url====>')
      console.log(query.url)
      if (!query.url) {
        my.navigateBack()
        return
      }

      if (+query.isH5 === 1) {
        let decodeUrl = decodeURIComponent(decodeURIComponent(query.url))?.replace('{mallId}', mid)
        if (!decodeUrl.includes('?')) {
          decodeUrl += '?'
        }
        decodeUrl = this.queryAddParam(decodeUrl, 'mallId', mid)

        console.log('%c ===>decodeUrl===>', 'font-size:20px;color:#5c5c;', decodeUrl)
        /* 拼接卡号 */
        this.$axios({
          url: 'api/user/MallCard/Get',
          data: { MallId: this.$store.getters.mid },
        }).then((res) => {
          if (!res.d) {
            // this.$common.goRoutePage({
            //   url: `${this.openCardUrl}`,
            //   query: {
            //     redirectUrl: encodeURIComponent(`c-v/redirect/game/index?isH5=1&url=${encodeURIComponent(decodeUrl)}`)
            //   },
            //   routeType: 'replace',
            // })
            return
          }
          const CardNo = res.d.CardNo
          this.CardNo = CardNo
          this.webViewUrl = this.queryAddParam(decodeUrl, 'cardNo', CardNo)
        })
      } else {
        this.$common.goRoutePage({
          url: decodeURIComponent(decodeURIComponent(query.url)),
          routeType: 'replace',
        })
      }
    },
    onShow() {
      const { query } = this.$Route
      const mid = this.$store.getters.mid
      console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', this.shareData)
      this.shareData.path = `/c-v/redirect/game/index?url=${encodeURIComponent(decodeURIComponent(decodeURIComponent(query.url))?.replace('{mallId}', mid)) + '&isH5=' + query.isH5}`
    },
    onShareAppMessage() {
      console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', this.shareData)
      return this.shareData
    },
    //关闭窗口,重置数据
    onHide: function () {},
    computed: {
      ...mapGetters(['urlJson']),
    },
    methods: {
      queryAddParam(url, key, value) {
        if (!url.includes(`${key}=`)) {
          return url.substring(-1) === '&' ? `${url}${key}=${value}` : `${url}&${key}=${value}`
        }else {
          url = url.replace(new RegExp(`${key}=([^=^&]*)&?`), `${key}=${value}&`)
        }
        return url
      },
      onmessage(e) {
        const { type } = e.detail
        // const type = 'navigate'
        this[`${type}Handler`] && this[`${type}Handler`](e.detail)
      },
      shareHandler({ url, shareData, immediate }) {
        console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', url)
        const mid = this.$store.getters.mid
        this.shareData = {
          ...this.shareData,
          ...shareData,
          path: `/c-v/redirect/game/index?mid=${mid}&isH5=1&url=${encodeURIComponent(url?.replace('{mallId}', mid))}`,
        }
        if (+immediate === 1) {
          my.showSharePanel()
        }
      },
      navigateHandler({ url, newWebView, mallId }) {
        if(mallId) {
          this.$store.commit('base/setMid', mallId)
        }
        const mid = mallId || this.$store.getters.mid
        if (+newWebView === 1) {
          this.$common.goRoutePage({ url: url.replace('{mallId}', mid) })
        } else {
          this.webViewUrl = url?.replace('{mallId}', mid)
        }
      },
    },
    onReachBottom() {},
  }
</script>
<style></style>
<style lang="scss" scoped></style>
