<template>
  <view></view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import parkDefaultMixin from '../utils/mixin'

  export default {
    mixins: [parkDefaultMixin],
    data() {
      return {
        fromurl: '',
        mFwsName: 'MCOpendID',
        from_env: '',
      }
    },
    computed: {
      ...mapGetters(['isWxMPH5', 'isInsideWechat']),
    },
    onShow() {
      const { code, fromurl, from_env, state } = this.$Route.query
      this.from_env = from_env || ''
      this.fromurl = decodeURIComponent(fromurl)
      let mCOpendID = this.$common.getCookie(this.mFwsName)
      if (mCOpendID?.includes('invaild')) {
        mCOpendID = ''
        this.$common.removeCookie(this.mFwsName)
      }
      if (mCOpendID) {
        this.redirectToFromPage(mCOpendID)
      } else {
        if (code && state === 'park') {
          this.getOpenId(code)
        } else {
          this.goAuthPage()
        }
      }
    },
    methods: {
      async getOpenId(code) {
        let mCOpendID = ''
        try {
          const res = await this.$axios({
            url: 'api/park/Config/GetOpenId',
            data: {
              Code: code,
            },
          })
          if (res.m === 1) {
            mCOpendID = res.d || ''
          }
        } catch (e) {
          console.error(e)
        }
        this.redirectToFromPage(mCOpendID)
      },
      redirectToFromPage(mcOpendID) {
        let fromurl = this.fromurl
        if (mcOpendID) {
          fromurl = `${this.fromurl}${this.fromurl.indexOf('?') !== -1 ? '&' : '?'}MCOpendID=${mcOpendID}`
        }

        if (this.isWxMPH5) {
          this.$nextTick(() => {
            if (this.from_env === 'old_miniProgram') {
              jWeixin.miniProgram.reLaunch({
                url: `/pages/index/index?url=${encodeURIComponent(fromurl)}`,
              })
            } else {
              jWeixin.miniProgram.reLaunch({
                url: `/v/index/index?url=${encodeURIComponent(fromurl)}`,
              })
            }
          })
        } else if (this.isInsideWechat) {
          this.$common.goRoutePage({
            url: fromurl,
            routeType: 'replace',
            isH5: true,
          })
        }
      },
      goAuthPage() {
        const appId = 'wx322404ef0719893d' // 服务商公众号appId
        const url = `https://open.weixin.qq.com/connect/oauth2/authorize?appid=${appId}&redirect_uri=${encodeURIComponent(location.href)}&response_type=code&scope=snsapi_base&state=park#wechat_redirect`
        this.$common.goRoutePage({
          url,
          routeType: 'replace',
          isH5: true,
        })
      },
    },
  }
</script>

<style scoped lang="scss"></style>
