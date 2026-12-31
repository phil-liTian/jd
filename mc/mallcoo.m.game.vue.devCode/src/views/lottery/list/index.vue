<template>
  <div>
    <div>
      <div class="normal-header" id="normal-header">
        <div class="my-lottery-icon" @click="gotoMylottery">
          <span class="iconfont icon uicon-jiangli">&#xe605;</span>
          <span>我的抽奖</span>
        </div>
        <div class="tab">
          <div :class="'item item_l ' + (checked ? 'current_l' : '')" @click="tabCheck" data-tab="left">最新活动</div>
          <div :class="'item item_r ' + (!checked ? 'current_r' : '')" @click="tabCheck" data-tab="right">已开奖活动</div>
        </div>
      </div>
      <div>
        <div class="lottery-list">
          <div v-for="(item, index) in listData" :key="index">
            <div class="lottery-item" :data-id="item.ID" @click="gotoDetail">
              <div class="count-down" v-if="item.PrizeCountDown">
                距开奖开始还剩
                <lottery-countdown :startDate="item.CurrentTime" :endDate="item.EndTime" :data-index="index" @end="handleCountDownEnd"></lottery-countdown>
              </div>
              <div class="angle" v-if="item.PrizeCountDown"></div>
              <div class="pic" :style="'background-image: url(' + item.Photo + ');'"></div>
              <div class="info">
                <div class="title">
                  <img v-if="item.Rank > 0" src="https://i1.mallcoo.cn/sp_mall/6blef560-b16a-4be1-b22c-8e0567c21032.png">
                  <span>{{ item.Name }} </span></div
                >
                <div class="num">当前参与人数：{{ item.CurrentCount }}/{{ item.LimitCount }}</div>
                <div class="price">
                  <span class="score">{{ item.Bonus }}</span>
                  <span class="text">{{ jifen }}</span>
                  <span class="money" v-if="item.Price > 0">{{ item.Price }}元</span>
                </div>
                <div class="btn-layout">
                  <span class="btn" v-if="item.Status == 1 && !item.StartCountDown && item.CurrentCount < item.LimitCount">
                    <span class="text">立即抽</span>
                    <span class="round"></span>
                    <span class="arrow"></span>
                  </span>
                  <div class="gray-btn" v-if="item.Status == 1 && !item.StartCountDown && item.CurrentCount >= item.LimitCount">
                    <span class="text">人数已满</span>
                  </div>
                  <div class="green-btn" v-if="item.StartCountDown">
                    <div class="descirbe">活动开始倒计时</div>
                    <div class="down-time"><lottery-countdown :startDate="item.CurrentTime" :endDate="item.StartTime" :data-index="index" @end="handleCountDownEnd"></lottery-countdown></div>
                  </div>
                  <div class="gray-btn" v-if="item.Status == 2">
                    <span class="text">已开奖</span>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- 加载中，加载完毕，暂无数据 -->
        <div class="loadnew loadMargin" id="loadmsg">{{ loadText }}</div>
      </div>
    </div>
  </div>
</template>

<script>
  import lotteryCountdown from '../components/lottery-countdown/lottery-countdown'

  export default {
    data() {
      return {
        windowHeight: '',
        listDataType: 1,
        listPageSize: 3,
        listPageIndex: 1,
        listData: [],
        loading: false,
        //加载状态   true表示加载中
        loadText: '',
        over: false,
        APIDomain: '/api/fun/',
        //api域名
        WebDomain: 'a/fun/',
        //web域名
        backgroundValue: 'rgba(255, 255, 255, 0)',
        checked: true,
        headerHeight: '',
        isLogin: false,
        jifen: this.$store.state.jifenText,
        mid: this.$route.query.mallId
      }
    },

    components: {
      lotteryCountdown,
    },
    props: {},
    created() {
      this.listPageIndex = 1
      this.listData = []
      this.loading = false
      this.loadText = ''
      this.over = false
      this.getList(true)
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},
    methods: {
      getList: function (first) {
        const _this = this

        if (_this.loading) {
          //加载中
          return
        }

        if (_this.over) {
          //加载完成
          return
        }

        this.loading = true
        this.loadText = '正在加载中...'
        var loading = {}

        if (!first) {
          loading = this.$loading()
        }

        const postData = {
          MallID: this.mid,
          DataType: this.listDataType,
          PageSize: this.listPageSize,
          PageIndex: this.listPageIndex,
        }
        this.$http({
          url: '/api/fun/Lottery/V1/Fortune/GetList',
          data: postData,
        })
          .then((res) => {
            loading.hideLoading?.()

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
                  resData[i].Photo = this.img(resData[i].Photo, 750, 750)
                }

                const listData = _this.listData.concat(resData)
                _this.listData = listData
                _this.loading = false
                _this.loadText = ''
                if (resData.length < this.listPageSize) {
                   _this.loadText = '以上为全部'
                }
              }
            }
          })
          .catch((res) => {
            this.$toast(res.e ? res.e : res.errMsg)

            _this.loading = false
            _this.loadText = ''
          })
      },
      gotoDetail: function (e) {
        const ID = e.currentTarget.dataset.id
        // this.$common.goRoutePage({
        //   url: '/v/lottery/detail/index',
        //   query: {
        //     ID,
        //   },
        // })
        var obj = this.$route.query
        this.$router.push({
          path: "/lotterydetail",
          query: { mallId: obj.mallId, ID: ID, gameName: 'lotterydetial', isLogin: obj.isLogin ? obj.isLogin : '2' }
        })
      },
      loadMore: function () {
        const listPageIndex = this.listPageIndex
        this.listPageIndex = listPageIndex + 1
        this.getList(false)
      },
      tabCheck: function (e) {
        const tab = e.currentTarget.dataset.tab

        if (tab === 'left') {
          this.checked = true
          this.listDataType = 1
          this.listPageIndex = 1
          this.listData = []
          this.loadText = ''
          this.loading = false
          this.over = false
          this.getList(true)
        } else {
          this.checked = false
          this.listDataType = 2
          this.listPageIndex = 1
          this.listData = []
          this.loadText = ''
          this.loading = false
          this.over = false
          this.getList(true)
        }
      },
      gotoMylottery: function () {
        // this.$common.goRoutePage({
        //   url: '/v/lottery/mylottery/index',
        // })
      },

      handleCountDownEnd() {
        this.listPageIndex = 1
        this.listData = []
        this.loading = false
        this.loadText = ''
        this.over = false
        this.getList(true)
      }
    },
  }
</script>
<style lang="scss" scoped>
  /* views/activity/list/index.wxss */

  .scan-login-body {
    height: 100vh;
  }

  .normal-header {
    width: 7.50rem;
    height: 3.43rem;
    background: transparent url('https://i1.mallcoo.cn/sp_mall/63l7fe00-b1d9-4553-8e06-8fd7c4d5bf75.png') no-repeat;
    background-size: contain;
    position: relative;
  }
  .normal-header .my-lottery-icon {
    width: 1.82rem;
    height: .56rem;
    line-height: .56rem;
    background-color: #fff;
    border-radius: .30rem 0 0 .30rem;
    position: absolute;
    right: 0;
    top: 50%;
    margin-top: -.28rem;
    color: #ff0e49;
    font-size: .24rem;
  }
  .normal-header .my-lottery-icon .icon {
    font-size: .24rem;
    margin-left: .20rem;
    margin-right: .14rem;
  }
  .normal-header .tab {
    position: absolute;
    width: 100%;
    height: .96rem;
    bottom: 0;
    left: 0;
    display: flex;
  }
  .normal-header .tab .item {
    background-image: linear-gradient(90deg, #ff4c01 0%, #ff0e49 100%);
    box-shadow: 0 2px 8px 0 rgba(255, 44, 39, 0.11);
    background-color: #fff;
    color: #fff;
    width: 50%;
    height: .96rem;
    line-height: .96rem;
    text-align: center;
    border-radius: .20rem .20rem 0 .20rem;
    font-size: .32rem;
  }
  .normal-header .tab .item_l {
    border-radius: .20rem .20rem .20rem 0;
  }
  .normal-header .tab .current_l {
    color: #ff0e49;
    background-image: none;
    background-color: #fff;
    box-shadow: none;
    border-radius: .20rem .20rem 0 0;
  }
  .normal-header .tab .current_r {
    color: #ff0e49;
    background-image: none;
    background-color: #fff;
    box-shadow: none;
    border-radius: .20rem .20rem 0 0;
  }

  .lottery-item {
    width: 6.86rem;
    margin: .32rem;
    background: #ffffff;
    box-shadow: 0 0 .32rem 0 rgba(0, 0, 0, 0.06);
    border-radius: .16rem;
    position: relative;
  }
  .lottery-item .count-down {
    padding: 0 .16rem;
    background-image: linear-gradient(90deg, #ff0e49 0%, #ff4609 100%);
    box-shadow: 0 2px 8px 0 rgba(255, 44, 39, 0.11);
    border-radius: 0 .30rem .30rem 0;
    font-size: .28rem;
    height: .56rem;
    line-height: .56rem;
    color: #fff;
    position: absolute;
    top: 0;
    left: -6px;
  }
  .lottery-item .angle {
    width: 6px;
    height: 6px;
    border-top: 3px solid #ba002d;
    border-right: 3px solid #ba002d;
    border-bottom: 3px solid #fff;
    border-left: 3px solid #fff;
    position: absolute;
    top: .56rem;
    left: -6px;
  }
  .lottery-item .pic {
    width: 100%;
    height: 0;
    padding-bottom: 100%;
    overflow: hidden;
    background-position: center center;
    background-repeat: no-repeat;
    -webkit-background-size: cover;
    -moz-background-size: cover;
    background-size: cover;
    border-radius: .16rem;
  }
  .lottery-item .info {
    padding: .34rem .24rem;
    position: relative;
  }
  .lottery-item .info .title {
    margin-bottom: .18rem;
  }
  .lottery-item .info .title image {
    width: 1.17rem;
    height: .38rem;
    margin-right: .235rem;
    vertical-align: middle;
  }
  .lottery-item .info .title text {
    font-size: .34rem;
    color: #333333;
    vertical-align: middle;
  }
  .lottery-item .info .num {
    color: #999;
    margin-bottom: .24rem;
  }
  .lottery-item .info .price {
    display: flex;
    align-items: flex-end;
  }
  .lottery-item .info .price .score {
    font-size: .48rem;
    color: #ff0e49;
    display: inline-block;
  }
  .lottery-item .info .price .text {
    color: #ff0e49;
    font-size: .28rem;
    display: inline-block;
    margin-left: .05rem;
    margin-right: .10rem;
    line-height: .46rem;
  }
  .lottery-item .info .price .money {
    color: #999;
    font-size: .28rem;
    text-decoration: line-through;
    display: inline-block;
    line-height: .43rem;
  }
  .lottery-item .info .btn-layout {
    position: absolute;
    right: .24rem;
    bottom: .32rem;
  }
  .lottery-item .info .btn-layout .btn {
    display: inline-block;
    width: 2.00rem;
    height: .80rem;
    line-height: .80rem;
    background-image: linear-gradient(90deg, #ff0e49 0%, #ff4609 100%);
    border-radius: .44rem;
    font-size: .32rem;
    color: #fff;
    position: relative;
  }
  .lottery-item .info .btn-layout .text {
    display: inline-block;
    margin-left: .40rem;
  }
  .lottery-item .info .btn-layout .round {
    display: inline-block;
    width: .32rem;
    height: .32rem;
    border-radius: .32rem;
    background-image: linear-gradient(90deg, #ff2a05 0%, #f2003b 100%);
    position: absolute;
    top: 50%;
    margin-top: -.15rem;
    right: .24rem;
  }
  .lottery-item .info .btn-layout .arrow {
    width: .14rem;
    height: .14rem;
    display: inline-block;
    border: 2px solid #fff;
    border-top: 0;
    border-left: 0;
    transform: rotate(-45deg);
    position: absolute;
    right: .36rem;
    top: 50%;
    margin-top: -.06rem;
    opacity: 0.88;
  }
  .lottery-item .info .btn-layout {
    position: absolute;
    right: .24rem;
    bottom: .32rem;
  }
  .lottery-item .info .btn-layout .green-btn {
    width: 2.50rem;
    display: inline-block;
    padding: 0 .10rem;
    height: .80rem;
    background-image: linear-gradient(-51deg, #00ab68 0%, #00a547 100%);
    box-shadow: 0 2px 8px 0 rgba(255, 44, 39, 0.11);
    border-radius: 8px;
    color: #fff;
    text-align: center;
  }
  .lottery-item .info .btn-layout .green-btn .descirbe {
    font-size: .22rem;
    margin-top: .13rem;
  }
  .lottery-item .info .btn-layout .green-btn .down-time {
    font-size: .24rem;
    margin-top: .06rem;
  }
  .lottery-item .info .btn-layout .gray-btn {
    background: #f0f1f3;
    border-radius: .44rem;
    width: 2.00rem;
    height: .80rem;
    line-height: .80rem;
    text-align: center;
  }
  .lottery-item .info .btn-layout .gray-btn .text {
    color: #999;
    font-size: .32rem;
    margin-left: 0;
  }
  .loadMargin{
    text-align: center;
    font-size: .28rem;
  }

  /*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIiUzQ2lucHV0JTIwY3NzJTIwblJocG1yJTNFIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLG1DQUFtQztBQUNuQztFQUNFLHNCQUFzQixFQUFFOztBQUUxQjtFQUNFLGFBQWEsRUFBRTs7QUFFakI7RUFDRSxhQUFhO0VBQ2IsY0FBYztFQUNkLCtHQUErRztFQUMvRyx3QkFBd0I7RUFDeEIsa0JBQWtCLEVBQUU7RUFDcEI7SUFDRSxhQUFhO0lBQ2IsYUFBYTtJQUNiLGtCQUFrQjtJQUNsQixzQkFBc0I7SUFDdEIsOEJBQThCO0lBQzlCLGtCQUFrQjtJQUNsQixRQUFRO0lBQ1IsUUFBUTtJQUNSLGtCQUFrQjtJQUNsQixjQUFjO0lBQ2QsZ0JBQWdCLEVBQUU7SUFDbEI7TUFDRSxnQkFBZ0I7TUFDaEIsa0JBQWtCO01BQ2xCLGtCQUFrQixFQUFFO0VBQ3hCO0lBQ0Usa0JBQWtCO0lBQ2xCLFdBQVc7SUFDWCxhQUFhO0lBQ2IsU0FBUztJQUNULE9BQU87SUFDUCxhQUFhLEVBQUU7SUFDZjtNQUNFLGtFQUFrRTtNQUNsRSwrQ0FBK0M7TUFDL0Msc0JBQXNCO01BQ3RCLFdBQVc7TUFDWCxVQUFVO01BQ1YsYUFBYTtNQUNiLGtCQUFrQjtNQUNsQixrQkFBa0I7TUFDbEIsa0NBQWtDO01BQ2xDLGdCQUFnQixFQUFFO0lBQ3BCO01BQ0Usa0NBQWtDLEVBQUU7SUFDdEM7TUFDRSxjQUFjO01BQ2Qsc0JBQXNCO01BQ3RCLHNCQUFzQjtNQUN0QixnQkFBZ0I7TUFDaEIsOEJBQThCLEVBQUU7SUFDbEM7TUFDRSxjQUFjO01BQ2Qsc0JBQXNCO01BQ3RCLHNCQUFzQjtNQUN0QixnQkFBZ0I7TUFDaEIsOEJBQThCLEVBQUU7O0FBRXRDO0VBQ0UsYUFBYTtFQUNiLGFBQWE7RUFDYixtQkFBbUI7RUFDbkIsMkNBQTJDO0VBQzNDLG9CQUFvQjtFQUNwQixrQkFBa0IsRUFBRTtFQUNwQjtJQUNFLGdCQUFnQjtJQUNoQixrRUFBa0U7SUFDbEUsK0NBQStDO0lBQy9DLDhCQUE4QjtJQUM5QixnQkFBZ0I7SUFDaEIsYUFBYTtJQUNiLGtCQUFrQjtJQUNsQixXQUFXO0lBQ1gsa0JBQWtCO0lBQ2xCLE1BQU07SUFDTixVQUFVLEVBQUU7RUFDZDtJQUNFLFVBQVU7SUFDVixXQUFXO0lBQ1gsNkJBQTZCO0lBQzdCLCtCQUErQjtJQUMvQiw2QkFBNkI7SUFDN0IsMkJBQTJCO0lBQzNCLGtCQUFrQjtJQUNsQixVQUFVO0lBQ1YsVUFBVSxFQUFFO0VBQ2Q7SUFDRSxXQUFXO0lBQ1gsU0FBUztJQUNULG9CQUFvQjtJQUNwQixnQkFBZ0I7SUFDaEIsa0NBQWtDO0lBQ2xDLDRCQUE0QjtJQUM1Qiw4QkFBOEI7SUFDOUIsMkJBQTJCO0lBQzNCLHNCQUFzQjtJQUN0QixvQkFBb0IsRUFBRTtFQUN4QjtJQUNFLG9CQUFvQjtJQUNwQixrQkFBa0IsRUFBRTtJQUNwQjtNQUNFLG9CQUFvQixFQUFFO01BQ3RCO1FBQ0UsYUFBYTtRQUNiLGFBQWE7UUFDYixxQkFBcUI7UUFDckIsc0JBQXNCLEVBQUU7TUFDMUI7UUFDRSxnQkFBZ0I7UUFDaEIsY0FBYztRQUNkLHNCQUFzQixFQUFFO0lBQzVCO01BQ0UsV0FBVztNQUNYLG9CQUFvQixFQUFFO0lBQ3hCO01BQ0UsYUFBYTtNQUNiLHFCQUFxQixFQUFFO01BQ3ZCO1FBQ0UsZ0JBQWdCO1FBQ2hCLGNBQWM7UUFDZCxxQkFBcUIsRUFBRTtNQUN6QjtRQUNFLGNBQWM7UUFDZCxnQkFBZ0I7UUFDaEIscUJBQXFCO1FBQ3JCLGlCQUFpQjtRQUNqQixtQkFBbUI7UUFDbkIsa0JBQWtCLEVBQUU7TUFDdEI7UUFDRSxXQUFXO1FBQ1gsZ0JBQWdCO1FBQ2hCLDZCQUE2QjtRQUM3QixxQkFBcUI7UUFDckIsa0JBQWtCLEVBQUU7SUFDeEI7TUFDRSxrQkFBa0I7TUFDbEIsWUFBWTtNQUNaLGFBQWEsRUFBRTtNQUNmO1FBQ0UscUJBQXFCO1FBQ3JCLGFBQWE7UUFDYixhQUFhO1FBQ2Isa0JBQWtCO1FBQ2xCLGtFQUFrRTtRQUNsRSxtQkFBbUI7UUFDbkIsZ0JBQWdCO1FBQ2hCLFdBQVc7UUFDWCxrQkFBa0IsRUFBRTtNQUN0QjtRQUNFLHFCQUFxQjtRQUNyQixrQkFBa0IsRUFBRTtNQUN0QjtRQUNFLHFCQUFxQjtRQUNyQixZQUFZO1FBQ1osYUFBYTtRQUNiLG9CQUFvQjtRQUNwQixrRUFBa0U7UUFDbEUsa0JBQWtCO1FBQ2xCLFFBQVE7UUFDUixrQkFBa0I7UUFDbEIsWUFBWSxFQUFFO01BQ2hCO1FBQ0UsWUFBWTtRQUNaLGFBQWE7UUFDYixxQkFBcUI7UUFDckIsc0JBQXNCO1FBQ3RCLGFBQWE7UUFDYixjQUFjO1FBQ2QseUJBQXlCO1FBQ3pCLGtCQUFrQjtRQUNsQixZQUFZO1FBQ1osUUFBUTtRQUNSLGlCQUFpQjtRQUNqQixhQUFhLEVBQUU7SUFDbkI7TUFDRSxrQkFBa0I7TUFDbEIsWUFBWTtNQUNaLGFBQWEsRUFBRTtNQUNmO1FBQ0UsYUFBYTtRQUNiLHFCQUFxQjtRQUNyQixnQkFBZ0I7UUFDaEIsYUFBYTtRQUNiLG1FQUFtRTtRQUNuRSwrQ0FBK0M7UUFDL0Msa0JBQWtCO1FBQ2xCLFdBQVc7UUFDWCxrQkFBa0IsRUFBRTtRQUNwQjtVQUNFLGdCQUFnQjtVQUNoQixpQkFBaUIsRUFBRTtRQUNyQjtVQUNFLGdCQUFnQjtVQUNoQixnQkFBZ0IsRUFBRTtNQUN0QjtRQUNFLG1CQUFtQjtRQUNuQixvQkFBb0I7UUFDcEIsYUFBYTtRQUNiLGFBQWE7UUFDYixrQkFBa0I7UUFDbEIsa0JBQWtCLEVBQUU7UUFDcEI7VUFDRSxXQUFXO1VBQ1gsZ0JBQWdCO1VBQ2hCLGNBQWMsRUFBRSIsImZpbGUiOiJ0by5jc3MiLCJzb3VyY2VzQ29udGVudCI6WyIvKiB2aWV3cy9hY3Rpdml0eS9saXN0L2luZGV4Lnd4c3MgKi9cbnBhZ2Uge1xuICBiYWNrZ3JvdW5kLWNvbG9yOiAjZmZmOyB9XG5cbi5zY2FuLWxvZ2luLWJvZHkge1xuICBoZWlnaHQ6IDEwMHZoOyB9XG5cbi5ub3JtYWwtaGVhZGVyIHtcbiAgd2lkdGg6IDc1MHJweDtcbiAgaGVpZ2h0OiAzNDNycHg7XG4gIGJhY2tncm91bmQ6IHRyYW5zcGFyZW50IHVybChcImh0dHBzOi8vaTEubWFsbGNvby5jbi9zcF9tYWxsLzYzbDdmZTAwLWIxZDktNDU1My04ZTA2LThmZDdjNGQ1YmY3NS5wbmdcIikgbm8tcmVwZWF0O1xuICBiYWNrZ3JvdW5kLXNpemU6IGNvbnRhaW47XG4gIHBvc2l0aW9uOiByZWxhdGl2ZTsgfVxuICAubm9ybWFsLWhlYWRlciAubXktbG90dGVyeS1pY29uIHtcbiAgICB3aWR0aDogMTUycnB4O1xuICAgIGhlaWdodDogNTZycHg7XG4gICAgbGluZS1oZWlnaHQ6IDU2cnB4O1xuICAgIGJhY2tncm91bmQtY29sb3I6ICNmZmY7XG4gICAgYm9yZGVyLXJhZGl1czogMzBycHggMCAwIDMwcnB4O1xuICAgIHBvc2l0aW9uOiBhYnNvbHV0ZTtcbiAgICByaWdodDogMDtcbiAgICB0b3A6IDUwJTtcbiAgICBtYXJnaW4tdG9wOiAtMjhycHg7XG4gICAgY29sb3I6ICNmZjBlNDk7XG4gICAgZm9udC1zaXplOiAyNHJweDsgfVxuICAgIC5ub3JtYWwtaGVhZGVyIC5teS1sb3R0ZXJ5LWljb24gLmljb24ge1xuICAgICAgZm9udC1zaXplOiAyNHJweDtcbiAgICAgIG1hcmdpbi1sZWZ0OiAyMHJweDtcbiAgICAgIG1hcmdpbi1yaWdodDogNHJweDsgfVxuICAubm9ybWFsLWhlYWRlciAudGFiIHtcbiAgICBwb3NpdGlvbjogYWJzb2x1dGU7XG4gICAgd2lkdGg6IDEwMCU7XG4gICAgaGVpZ2h0OiA5NnJweDtcbiAgICBib3R0b206IDA7XG4gICAgbGVmdDogMDtcbiAgICBkaXNwbGF5OiBmbGV4OyB9XG4gICAgLm5vcm1hbC1oZWFkZXIgLnRhYiAuaXRlbSB7XG4gICAgICBiYWNrZ3JvdW5kLWltYWdlOiBsaW5lYXItZ3JhZGllbnQoOTBkZWcsICNmZjRjMDEgMCUsICNmZjBlNDkgMTAwJSk7XG4gICAgICBib3gtc2hhZG93OiAwIDJweCA4cHggMCByZ2JhKDI1NSwgNDQsIDM5LCAwLjExKTtcbiAgICAgIGJhY2tncm91bmQtY29sb3I6ICNmZmY7XG4gICAgICBjb2xvcjogI2ZmZjtcbiAgICAgIHdpZHRoOiA1MCU7XG4gICAgICBoZWlnaHQ6IDk2cnB4O1xuICAgICAgbGluZS1oZWlnaHQ6IDk2cnB4O1xuICAgICAgdGV4dC1hbGlnbjogY2VudGVyO1xuICAgICAgYm9yZGVyLXJhZGl1czogMjBycHggMjBycHggMCAyMHJweDtcbiAgICAgIGZvbnQtc2l6ZTogMzJycHg7IH1cbiAgICAubm9ybWFsLWhlYWRlciAudGFiIC5pdGVtX2wge1xuICAgICAgYm9yZGVyLXJhZGl1czogMjBycHggMjBycHggMjBycHggMDsgfVxuICAgIC5ub3JtYWwtaGVhZGVyIC50YWIgLmN1cnJlbnRfbCB7XG4gICAgICBjb2xvcjogI2ZmMGU0OTtcbiAgICAgIGJhY2tncm91bmQtaW1hZ2U6IG5vbmU7XG4gICAgICBiYWNrZ3JvdW5kLWNvbG9yOiAjZmZmO1xuICAgICAgYm94LXNoYWRvdzogbm9uZTtcbiAgICAgIGJvcmRlci1yYWRpdXM6IDIwcnB4IDIwcnB4IDAgMDsgfVxuICAgIC5ub3JtYWwtaGVhZGVyIC50YWIgLmN1cnJlbnRfciB7XG4gICAgICBjb2xvcjogI2ZmMGU0OTtcbiAgICAgIGJhY2tncm91bmQtaW1hZ2U6IG5vbmU7XG4gICAgICBiYWNrZ3JvdW5kLWNvbG9yOiAjZmZmO1xuICAgICAgYm94LXNoYWRvdzogbm9uZTtcbiAgICAgIGJvcmRlci1yYWRpdXM6IDIwcnB4IDIwcnB4IDAgMDsgfVxuXG4ubG90dGVyeS1pdGVtIHtcbiAgd2lkdGg6IDY4NnJweDtcbiAgbWFyZ2luOiAzMnJweDtcbiAgYmFja2dyb3VuZDogI2ZmZmZmZjtcbiAgYm94LXNoYWRvdzogMCAwIDMycnB4IDAgcmdiYSgwLCAwLCAwLCAwLjA2KTtcbiAgYm9yZGVyLXJhZGl1czogMTZycHg7XG4gIHBvc2l0aW9uOiByZWxhdGl2ZTsgfVxuICAubG90dGVyeS1pdGVtIC5jb3VudC1kb3duIHtcbiAgICBwYWRkaW5nOiAwIDE2cnB4O1xuICAgIGJhY2tncm91bmQtaW1hZ2U6IGxpbmVhci1ncmFkaWVudCg5MGRlZywgI2ZmMGU0OSAwJSwgI2ZmNDYwOSAxMDAlKTtcbiAgICBib3gtc2hhZG93OiAwIDJweCA4cHggMCByZ2JhKDI1NSwgNDQsIDM5LCAwLjExKTtcbiAgICBib3JkZXItcmFkaXVzOiAwIDMwcnB4IDMwcnB4IDA7XG4gICAgZm9udC1zaXplOiAyOHJweDtcbiAgICBoZWlnaHQ6IDU2cnB4O1xuICAgIGxpbmUtaGVpZ2h0OiA1NnJweDtcbiAgICBjb2xvcjogI2ZmZjtcbiAgICBwb3NpdGlvbjogYWJzb2x1dGU7XG4gICAgdG9wOiAwO1xuICAgIGxlZnQ6IC02cHg7IH1cbiAgLmxvdHRlcnktaXRlbSAuYW5nbGUge1xuICAgIHdpZHRoOiA2cHg7XG4gICAgaGVpZ2h0OiA2cHg7XG4gICAgYm9yZGVyLXRvcDogM3B4IHNvbGlkICNiYTAwMmQ7XG4gICAgYm9yZGVyLXJpZ2h0OiAzcHggc29saWQgI2JhMDAyZDtcbiAgICBib3JkZXItYm90dG9tOiAzcHggc29saWQgI2ZmZjtcbiAgICBib3JkZXItbGVmdDogM3B4IHNvbGlkICNmZmY7XG4gICAgcG9zaXRpb246IGFic29sdXRlO1xuICAgIHRvcDogNTZycHg7XG4gICAgbGVmdDogLTZweDsgfVxuICAubG90dGVyeS1pdGVtIC5waWMge1xuICAgIHdpZHRoOiAxMDAlO1xuICAgIGhlaWdodDogMDtcbiAgICBwYWRkaW5nLWJvdHRvbTogMTAwJTtcbiAgICBvdmVyZmxvdzogaGlkZGVuO1xuICAgIGJhY2tncm91bmQtcG9zaXRpb246IGNlbnRlciBjZW50ZXI7XG4gICAgYmFja2dyb3VuZC1yZXBlYXQ6IG5vLXJlcGVhdDtcbiAgICAtd2Via2l0LWJhY2tncm91bmQtc2l6ZTogY292ZXI7XG4gICAgLW1vei1iYWNrZ3JvdW5kLXNpemU6IGNvdmVyO1xuICAgIGJhY2tncm91bmQtc2l6ZTogY292ZXI7XG4gICAgYm9yZGVyLXJhZGl1czogMTZycHg7IH1cbiAgLmxvdHRlcnktaXRlbSAuaW5mbyB7XG4gICAgcGFkZGluZzogMzRycHggMjRycHg7XG4gICAgcG9zaXRpb246IHJlbGF0aXZlOyB9XG4gICAgLmxvdHRlcnktaXRlbSAuaW5mbyAudGl0bGUge1xuICAgICAgbWFyZ2luLWJvdHRvbTogMThycHg7IH1cbiAgICAgIC5sb3R0ZXJ5LWl0ZW0gLmluZm8gLnRpdGxlIGltYWdlIHtcbiAgICAgICAgd2lkdGg6IDExN3JweDtcbiAgICAgICAgaGVpZ2h0OiAzOHJweDtcbiAgICAgICAgbWFyZ2luLXJpZ2h0OiAyMy41cnB4O1xuICAgICAgICB2ZXJ0aWNhbC1hbGlnbjogbWlkZGxlOyB9XG4gICAgICAubG90dGVyeS1pdGVtIC5pbmZvIC50aXRsZSB0ZXh0IHtcbiAgICAgICAgZm9udC1zaXplOiAzNHJweDtcbiAgICAgICAgY29sb3I6ICMzMzMzMzM7XG4gICAgICAgIHZlcnRpY2FsLWFsaWduOiBtaWRkbGU7IH1cbiAgICAubG90dGVyeS1pdGVtIC5pbmZvIC5udW0ge1xuICAgICAgY29sb3I6ICM5OTk7XG4gICAgICBtYXJnaW4tYm90dG9tOiAyNHJweDsgfVxuICAgIC5sb3R0ZXJ5LWl0ZW0gLmluZm8gLnByaWNlIHtcbiAgICAgIGRpc3BsYXk6IGZsZXg7XG4gICAgICBhbGlnbi1pdGVtczogZmxleC1lbmQ7IH1cbiAgICAgIC5sb3R0ZXJ5LWl0ZW0gLmluZm8gLnByaWNlIC5zY29yZSB7XG4gICAgICAgIGZvbnQtc2l6ZTogNDhycHg7XG4gICAgICAgIGNvbG9yOiAjZmYwZTQ5O1xuICAgICAgICBkaXNwbGF5OiBpbmxpbmUtYmxvY2s7IH1cbiAgICAgIC5sb3R0ZXJ5LWl0ZW0gLmluZm8gLnByaWNlIC50ZXh0IHtcbiAgICAgICAgY29sb3I6ICNmZjBlNDk7XG4gICAgICAgIGZvbnQtc2l6ZTogMjhycHg7XG4gICAgICAgIGRpc3BsYXk6IGlubGluZS1ibG9jaztcbiAgICAgICAgbWFyZ2luLWxlZnQ6IDVycHg7XG4gICAgICAgIG1hcmdpbi1yaWdodDogMTBycHg7XG4gICAgICAgIGxpbmUtaGVpZ2h0OiA0NnJweDsgfVxuICAgICAgLmxvdHRlcnktaXRlbSAuaW5mbyAucHJpY2UgLm1vbmV5IHtcbiAgICAgICAgY29sb3I6ICM5OTk7XG4gICAgICAgIGZvbnQtc2l6ZTogMjhycHg7XG4gICAgICAgIHRleHQtZGVjb3JhdGlvbjogbGluZS10aHJvdWdoO1xuICAgICAgICBkaXNwbGF5OiBpbmxpbmUtYmxvY2s7XG4gICAgICAgIGxpbmUtaGVpZ2h0OiA0M3JweDsgfVxuICAgIC5sb3R0ZXJ5LWl0ZW0gLmluZm8gLmJ0bi1sYXlvdXQge1xuICAgICAgcG9zaXRpb246IGFic29sdXRlO1xuICAgICAgcmlnaHQ6IDI0cnB4O1xuICAgICAgYm90dG9tOiAzMnJweDsgfVxuICAgICAgLmxvdHRlcnktaXRlbSAuaW5mbyAuYnRuLWxheW91dCAuYnRuIHtcbiAgICAgICAgZGlzcGxheTogaW5saW5lLWJsb2NrO1xuICAgICAgICB3aWR0aDogMjAwcnB4O1xuICAgICAgICBoZWlnaHQ6IDgwcnB4O1xuICAgICAgICBsaW5lLWhlaWdodDogODBycHg7XG4gICAgICAgIGJhY2tncm91bmQtaW1hZ2U6IGxpbmVhci1ncmFkaWVudCg5MGRlZywgI2ZmMGU0OSAwJSwgI2ZmNDYwOSAxMDAlKTtcbiAgICAgICAgYm9yZGVyLXJhZGl1czogNDRweDtcbiAgICAgICAgZm9udC1zaXplOiAzMnJweDtcbiAgICAgICAgY29sb3I6ICNmZmY7XG4gICAgICAgIHBvc2l0aW9uOiByZWxhdGl2ZTsgfVxuICAgICAgLmxvdHRlcnktaXRlbSAuaW5mbyAuYnRuLWxheW91dCAudGV4dCB7XG4gICAgICAgIGRpc3BsYXk6IGlubGluZS1ibG9jaztcbiAgICAgICAgbWFyZ2luLWxlZnQ6IDQwcnB4OyB9XG4gICAgICAubG90dGVyeS1pdGVtIC5pbmZvIC5idG4tbGF5b3V0IC5yb3VuZCB7XG4gICAgICAgIGRpc3BsYXk6IGlubGluZS1ibG9jaztcbiAgICAgICAgd2lkdGg6IDMycnB4O1xuICAgICAgICBoZWlnaHQ6IDMycnB4O1xuICAgICAgICBib3JkZXItcmFkaXVzOiAzMnJweDtcbiAgICAgICAgYmFja2dyb3VuZC1pbWFnZTogbGluZWFyLWdyYWRpZW50KDkwZGVnLCAjZmYyYTA1IDAlLCAjZjIwMDNiIDEwMCUpO1xuICAgICAgICBwb3NpdGlvbjogYWJzb2x1dGU7XG4gICAgICAgIHRvcDogNTAlO1xuICAgICAgICBtYXJnaW4tdG9wOiAtMTVycHg7XG4gICAgICAgIHJpZ2h0OiAyNHJweDsgfVxuICAgICAgLmxvdHRlcnktaXRlbSAuaW5mbyAuYnRuLWxheW91dCAuYXJyb3cge1xuICAgICAgICB3aWR0aDogMTRycHg7XG4gICAgICAgIGhlaWdodDogMTRycHg7XG4gICAgICAgIGRpc3BsYXk6IGlubGluZS1ibG9jaztcbiAgICAgICAgYm9yZGVyOiAycHggc29saWQgI2ZmZjtcbiAgICAgICAgYm9yZGVyLXRvcDogMDtcbiAgICAgICAgYm9yZGVyLWxlZnQ6IDA7XG4gICAgICAgIHRyYW5zZm9ybTogcm90YXRlKC00NWRlZyk7XG4gICAgICAgIHBvc2l0aW9uOiBhYnNvbHV0ZTtcbiAgICAgICAgcmlnaHQ6IDM2cnB4O1xuICAgICAgICB0b3A6IDUwJTtcbiAgICAgICAgbWFyZ2luLXRvcDogLTZycHg7XG4gICAgICAgIG9wYWNpdHk6IDAuODg7IH1cbiAgICAubG90dGVyeS1pdGVtIC5pbmZvIC5idG4tbGF5b3V0IHtcbiAgICAgIHBvc2l0aW9uOiBhYnNvbHV0ZTtcbiAgICAgIHJpZ2h0OiAyNHJweDtcbiAgICAgIGJvdHRvbTogMzJycHg7IH1cbiAgICAgIC5sb3R0ZXJ5LWl0ZW0gLmluZm8gLmJ0bi1sYXlvdXQgLmdyZWVuLWJ0biB7XG4gICAgICAgIHdpZHRoOiAyNTBycHg7XG4gICAgICAgIGRpc3BsYXk6IGlubGluZS1ibG9jaztcbiAgICAgICAgcGFkZGluZzogMCAxMHJweDtcbiAgICAgICAgaGVpZ2h0OiA4MHJweDtcbiAgICAgICAgYmFja2dyb3VuZC1pbWFnZTogbGluZWFyLWdyYWRpZW50KC01MWRlZywgIzAwYWI2OCAwJSwgIzAwYTU0NyAxMDAlKTtcbiAgICAgICAgYm94LXNoYWRvdzogMCAycHggOHB4IDAgcmdiYSgyNTUsIDQ0LCAzOSwgMC4xMSk7XG4gICAgICAgIGJvcmRlci1yYWRpdXM6IDhweDtcbiAgICAgICAgY29sb3I6ICNmZmY7XG4gICAgICAgIHRleHQtYWxpZ246IGNlbnRlcjsgfVxuICAgICAgICAubG90dGVyeS1pdGVtIC5pbmZvIC5idG4tbGF5b3V0IC5ncmVlbi1idG4gLmRlc2NpcmJlIHtcbiAgICAgICAgICBmb250LXNpemU6IDIycnB4O1xuICAgICAgICAgIG1hcmdpbi10b3A6IDEzcnB4OyB9XG4gICAgICAgIC5sb3R0ZXJ5LWl0ZW0gLmluZm8gLmJ0bi1sYXlvdXQgLmdyZWVuLWJ0biAuZG93bi10aW1lIHtcbiAgICAgICAgICBmb250LXNpemU6IDI0cnB4O1xuICAgICAgICAgIG1hcmdpbi10b3A6IDZycHg7IH1cbiAgICAgIC5sb3R0ZXJ5LWl0ZW0gLmluZm8gLmJ0bi1sYXlvdXQgLmdyYXktYnRuIHtcbiAgICAgICAgYmFja2dyb3VuZDogI2YwZjFmMztcbiAgICAgICAgYm9yZGVyLXJhZGl1czogNDRycHg7XG4gICAgICAgIHdpZHRoOiAyMDBycHg7XG4gICAgICAgIGhlaWdodDogODBycHg7XG4gICAgICAgIGxpbmUtaGVpZ2h0OiA4MHJweDtcbiAgICAgICAgdGV4dC1hbGlnbjogY2VudGVyOyB9XG4gICAgICAgIC5sb3R0ZXJ5LWl0ZW0gLmluZm8gLmJ0bi1sYXlvdXQgLmdyYXktYnRuIC50ZXh0IHtcbiAgICAgICAgICBjb2xvcjogIzk5OTtcbiAgICAgICAgICBmb250LXNpemU6IDMycnB4O1xuICAgICAgICAgIG1hcmdpbi1sZWZ0OiAwOyB9XG4iXX0= */
</style>
