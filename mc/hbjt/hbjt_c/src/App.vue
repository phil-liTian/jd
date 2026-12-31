<script>
import {HOSTURL} from 'common/requestUtil/request.js'

export default {
  onLaunch: function () {
    uni.hideTabBar({})
    console.log('------App Launch------');
    let that = this
    uni.login({
      provider: 'weixin',
      success: res => {
        let data = {
          code: res.code
        }
        let header = {'content-type': 'application/json'};
        uni.request({
          url: HOSTURL + 'auth/login_by_weixin',
          data: data,
          method: 'POST',
          header: header,
          success: ((res) => {
            if (res.statusCode === 200) {
              if (res.data.errno === 0) {
                uni.setStorageSync('userId', res.data.data.userId);
                uni.setStorageSync('token', res.data.data.token);
                this.$store.commit('setLogin', true)
                uni.setStorageSync('ifVip', res.data.data.user.userLevel == 1 ? true : false);
              } else if (res.data.errno === 404) {
                console.log('-------未注册-------')
                wx.removeStorageSync('userId');
                wx.removeStorageSync('token');
                this.$store.commit('setLogin', false)
                uni.showToast({
                  title: res.data.errmsg,
                  icon: "none"
                })
              } else {
                uni.showToast({
                  title: res.data.errmsg,
                  icon: "none"
                })
              }

            }
          }),
          fail: ((err) => {
          })
        })


      }
    })


  },
  onShow: function () {
    console.log('------App Show------')
  },
  onHide: function () {
    console.log('------App Hide------')
  },
  globalData: {
    KEY: 'JGIBZ-SO2RQ-HY75K-BQDQJ-FNVL6-KIFAW',
    SK: 'svSzQm3wASJ6KvtusuJzPYJ60VSITZ6',
    couponList: [],
    couponInfo: {}
  },
  methods: {}
}
</script>

<style lang="scss">
@import 'static/colorui/main.css';
@import 'static/vue-quill/vue-quill.snow.prod.css';

page {
  background-color: #f2f2f2;
  color: #131313;
  height: 100%;
  font-size: 26rpx;
  font-family: PingFang SC;
}

</style>
