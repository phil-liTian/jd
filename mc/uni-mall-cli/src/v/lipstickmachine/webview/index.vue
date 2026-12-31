<template>
  <view>
    <!-- 嵌入固定的h5前端的页面地址 -->
    <web-view :src="url" @error="loadError" @load="bindload" @message="bindmessage"></web-view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        title: '奖品结果',
        url: '',
        options: {},
        shareStr: '',
      }
    },

    components: {
      // mcStatistics
    },
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      // 小程序环境中特有的埋点参数传递给H5（场景值）
      const trackOpts = encodeURIComponent(
        JSON.stringify({
          sc: this.$store.getters.scene || '',
        })
      )

      options = this.$Route.query
      options.mallId = options.mallId ? options.mallId : this.$store.state.base.mid
      const { app } = uni.getSystemInfoSync()
      if (options.gameName) {
        let str = ''
        for (const [k, v] of Object.entries(options)) {
          if (k !== 'pageUrl' && k !== 'isShare' && k !== 'isLogin' && k !== 'trackOpts') {
            str += `${k}=${v}&`
          }
          if (k === 'mallId' || k === 'gameName' || k === 'id') {
            this.shareStr += `${k}=${v}&`
          }
        }
        this.options = options
        this.url = `${this.$store.state.base.envConfig.domain}a/game/${options.gameName}?${str}isLogin=${this.$common.isLogin() ? 1 : 2}&isShare=${options.isShare}&app=${app || 'uniH5'}&trackOpts=${trackOpts}`
      } else {
        this.options = options
        this.url = `${this.$store.state.base.envConfig.domain}a/game/play.html?ID=${options.ID}&points=${options.points}&mallId=${this.$store.state.base.mid}&isShare=${options.isShare}&app=${app || 'uniH5'}&trackOpts=${trackOpts}`
      }
      // #ifdef H5
      window.location.replace(this.url)
      // #endif
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      //设置页面栈
      // var pages = getCurrentPages() // 当前页面
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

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
    onReachBottom: function () {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function (options) {
      let str = this.$store.state.base.envConfig.domain + 'a/lipstickmachine/' + this.$store.state.base.mid + '/webview/index?'
      var obj = {}
      // #ifdef MP-WEIXIN
      if (options.webViewUrl && options.webViewUrl.indexOf('wheel') > 0) {
        str = this.$store.state.base.envConfig.domain + 'a/game?'
      }

      if (options.webViewUrl) {
        str += options.webViewUrl.split('?')[1] + '&isShare=share'
      }

      let index = this.options.detail.data.findIndex((item) => {
        return typeof item === 'object'
      })
      this.options.detail.data.map((item, index2) => {
        if (options.webViewUrl.indexOf(item.gameName) > -1) {
          index = index2
        }
      })

      if (this.options.detail.data[index].uid) {
        str += `&uid=${this.options.detail.data[index].uid}`
      }

      obj = {
        title: this.options.detail.data[index].title,
        // title: this.data.options.detail.data[index].uid,
        bgImgUrl: this.options.detail.data[index].photo,
        path: '/v/index/index?url=' + encodeURIComponent(str),
      }
      // #endif

      //  #ifdef MP-ALIPAY
      var { detail } = this.options
      str += this.shareStr + '&isShare=share'
      if (detail.uid) {
        str += `&uid=${detail.uid}`
      }
      //判断是否带有helpGameName
      if (detail.helpGameName !== 'noHelp') {
        str += `&helpGameName=${detail.helpGameName}`
      }
      obj = {
        title: detail.title,
        bgImgUrl: detail.photo,
        path: '/v/index/index?url=' + encodeURIComponent(str),
      }
      // #endif
      return obj
    },
    methods: {
      bindmessage(options) {
        this.options = options
      },

      loadError() {},

      bindload() {},
    },
  }
</script>
<style>
  page {
    background-color: #f4f4f4;
  }

  .top-img {
    display: flex;
    flex-direction: column;
    align-items: center;
    margin-top: 95rpx;
  }
  .top-img .textf1 {
    display: flex;
    font-family: PingFangSC-Semibold;
    font-size: 32rpx;
    color: #444444;
    line-height: 32rpx;
    margin-top: 24rpx;
  }
  .top-img .img {
    width: 80rpx;
    height: 80rpx;
    border-radius: 50%;
  }

  .content {
    width: 702rpx;
    margin: 48rpx auto;
    padding: 80rpx 72rpx;
    background: #ffffff;
    border-radius: 16rpx;
  }
  .content .title1 {
    font-family: PingFangSC-Semibold;
    font-size: 40rpx;
    color: #444444;
    letter-spacing: 0;
    line-height: 40rpx;
    margin-bottom: 48rpx;
  }
  .content .text-li {
    margin-top: 32rpx;
  }
  .content .text-li .f1 {
    font-family: PingFangSC-Regular;
    font-size: 28rpx;
    color: #999999;
    letter-spacing: 0;
    line-height: 28rpx;
  }
  .content .text-li .f2 {
    font-family: PingFangSC-Semibold;
    font-size: 28rpx;
    color: #444444;
    letter-spacing: 0;
    line-height: 28rpx;
  }

  /*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIiUzQ2lucHV0JTIwY3NzJTIwQU9oVDgyJTNFIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLDBDQUEwQztBQUMxQztFQUNFLHlCQUF5QixFQUFFOztBQUU3QjtFQUNFLGFBQWE7RUFDYixzQkFBc0I7RUFDdEIsbUJBQW1CO0VBQ25CLGlCQUFpQixFQUFFO0VBQ25CO0lBQ0UsYUFBYTtJQUNiLGdDQUFnQztJQUNoQyxnQkFBZ0I7SUFDaEIsY0FBYztJQUNkLGtCQUFrQjtJQUNsQixpQkFBaUIsRUFBRTtFQUNyQjtJQUNFLFlBQVk7SUFDWixhQUFhO0lBQ2Isa0JBQWtCLEVBQUU7O0FBRXhCO0VBQ0UsYUFBYTtFQUNiLGtCQUFrQjtFQUNsQixvQkFBb0I7RUFDcEIsbUJBQW1CO0VBQ25CLG9CQUFvQixFQUFFO0VBQ3RCO0lBQ0UsZ0NBQWdDO0lBQ2hDLGdCQUFnQjtJQUNoQixjQUFjO0lBQ2QsaUJBQWlCO0lBQ2pCLGtCQUFrQjtJQUNsQixvQkFBb0IsRUFBRTtFQUN4QjtJQUNFLGlCQUFpQixFQUFFO0lBQ25CO01BQ0UsK0JBQStCO01BQy9CLGdCQUFnQjtNQUNoQixjQUFjO01BQ2QsaUJBQWlCO01BQ2pCLGtCQUFrQixFQUFFO0lBQ3RCO01BQ0UsZ0NBQWdDO01BQ2hDLGdCQUFnQjtNQUNoQixjQUFjO01BQ2QsaUJBQWlCO01BQ2pCLGtCQUFrQixFQUFFIiwiZmlsZSI6InRvLmNzcyIsInNvdXJjZXNDb250ZW50IjpbIkBpbXBvcnQgXCIuLi8uLi8uLi9zdGF0aWMvYXNzZXQvc21jZm9udF92MlwiO1xucGFnZSB7XG4gIGJhY2tncm91bmQtY29sb3I6ICNmNGY0ZjQ7IH1cblxuLnRvcC1pbWcge1xuICBkaXNwbGF5OiBmbGV4O1xuICBmbGV4LWRpcmVjdGlvbjogY29sdW1uO1xuICBhbGlnbi1pdGVtczogY2VudGVyO1xuICBtYXJnaW4tdG9wOiA5NXJweDsgfVxuICAudG9wLWltZyAudGV4dGYxIHtcbiAgICBkaXNwbGF5OiBmbGV4O1xuICAgIGZvbnQtZmFtaWx5OiBQaW5nRmFuZ1NDLVNlbWlib2xkO1xuICAgIGZvbnQtc2l6ZTogMzJycHg7XG4gICAgY29sb3I6ICM0NDQ0NDQ7XG4gICAgbGluZS1oZWlnaHQ6IDMycnB4O1xuICAgIG1hcmdpbi10b3A6IDI0cnB4OyB9XG4gIC50b3AtaW1nIC5pbWcge1xuICAgIHdpZHRoOiA4MHJweDtcbiAgICBoZWlnaHQ6IDgwcnB4O1xuICAgIGJvcmRlci1yYWRpdXM6IDUwJTsgfVxuXG4uY29udGVudCB7XG4gIHdpZHRoOiA3MDJycHg7XG4gIG1hcmdpbjogNDhycHggYXV0bztcbiAgcGFkZGluZzogODBycHggNzJycHg7XG4gIGJhY2tncm91bmQ6ICNGRkZGRkY7XG4gIGJvcmRlci1yYWRpdXM6IDE2cnB4OyB9XG4gIC5jb250ZW50IC50aXRsZTEge1xuICAgIGZvbnQtZmFtaWx5OiBQaW5nRmFuZ1NDLVNlbWlib2xkO1xuICAgIGZvbnQtc2l6ZTogNDBycHg7XG4gICAgY29sb3I6ICM0NDQ0NDQ7XG4gICAgbGV0dGVyLXNwYWNpbmc6IDA7XG4gICAgbGluZS1oZWlnaHQ6IDQwcnB4O1xuICAgIG1hcmdpbi1ib3R0b206IDQ4cnB4OyB9XG4gIC5jb250ZW50IC50ZXh0LWxpIHtcbiAgICBtYXJnaW4tdG9wOiAzMnJweDsgfVxuICAgIC5jb250ZW50IC50ZXh0LWxpIC5mMSB7XG4gICAgICBmb250LWZhbWlseTogUGluZ0ZhbmdTQy1SZWd1bGFyO1xuICAgICAgZm9udC1zaXplOiAyOHJweDtcbiAgICAgIGNvbG9yOiAjOTk5OTk5O1xuICAgICAgbGV0dGVyLXNwYWNpbmc6IDA7XG4gICAgICBsaW5lLWhlaWdodDogMjhycHg7IH1cbiAgICAuY29udGVudCAudGV4dC1saSAuZjIge1xuICAgICAgZm9udC1mYW1pbHk6IFBpbmdGYW5nU0MtU2VtaWJvbGQ7XG4gICAgICBmb250LXNpemU6IDI4cnB4O1xuICAgICAgY29sb3I6ICM0NDQ0NDQ7XG4gICAgICBsZXR0ZXItc3BhY2luZzogMDtcbiAgICAgIGxpbmUtaGVpZ2h0OiAyOHJweDsgfVxuIl19 */
</style>
