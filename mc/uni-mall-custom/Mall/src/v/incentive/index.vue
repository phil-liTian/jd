<template>
  <view class="wrap">
    <!-- 顶部导航 -->
    <mc-head backdelta="1" homeurl="123123" title="满赠"></mc-head>
    <!-- 主体内容 -->
    <view class="main" :style="wrapStyle">
      <!-- 列表数据 -->
      <view class="list">
        <view v-for="(item, index) in dataTableObj.list" :key="index" class="list-item">
          <incentive-item :incentive-info="item"></incentive-item>
        </view>
        <view style="text-align: center">
          <mc-loading :show="listLoading"></mc-loading>
        </view>
        <mc-empty v-if="listFinished && !dataTableObj.list.length" text="哎呀，暂时还没有满赠活动哦~" src="https://i1.mallcoo.cn/sp_mall/781ai910-8604-43a8-bfd0-3a51b305a705.png" :marginTop="200"></mc-empty>
      </view>
    </view>
  </view>
</template>

<script>
  import incentiveItem from './components/incentive-item'
  export default {
    data() {
      return {
        // 表格对象
        dataTableObj: {
          pageNum: 1,
          pageSize: 10,
          total: 0,
          list: [],
        },
        // 列表滚动loading
        listLoading: false,
        // 列表是否加载完
        listFinished: false,
      }
    },
    components: {
      incentiveItem,
    },
    created() {
      this.searchList()
    },
    // 下拉刷新
    onPullDownRefresh() {
      this.dataTableObj = {
        pageNum: 1,
        list: [],
        total: 0,
      }
      this.listFinished = false
      this.searchList()
      // 停止下拉刷新
      uni.stopPullDownRefresh()
    },
    // 上拉加载
    onReachBottom() {
      if (!this.listFinished) {
        this.listLoading = true
        this.searchList()
      }
    },
    methods: {
      // 查询数据
      searchList() {
        const para = {
          MallID: this.$store.getters.mid,
          IncentiveType: 0, // 所有数据
          PageIndex: this.dataTableObj.pageNum++,
          PageSize: this.dataTableObj.pageSize,
        }
        this.$axios({ url: `a/incentive/API/IncentiveInfo/GetList?_type=3`, data: para })
          .then((res) => {
            this.listLoading = false
            if (res.d && res.d.length) {
              res.d = res.d.map((item) => {
                item.coverUrl = this.$common.formatImgUrl(item.PictureOne, 750, 340, 1, 100, '_raw')
                item.beginTime = this.$common.dateFormat(item.EnableBeginTime, 'yyyy.MM.dd HH:mm:ss')
                item.endTime = this.$common.dateFormat(item.EnableEndTime, 'yyyy.MM.dd HH:mm:ss')
                return item
              })
              let list = []
              if (this.dataTableObj.pageNum === 2) {
                list = res.d
              } else {
                list = this.dataTableObj.list.concat(res.d)
              }
              this.dataTableObj.list = list
              if (this.dataTableObj.list?.length === 1) {
                //如果只有一条数据需要跳转到对应的详情页
                this.$common.goRoutePage({ url: `v/incentive/detail?ibrID=${this.dataTableObj.list[0].ID}`, routeType: 'replace' })
              }
            } else {
              // 数据全部加载完成
              this.listFinished = true
            }
          })
          .catch((res) => {
            console.log(res)
            this.listLoading = false
          })
      },
    },
  }
</script>
<style></style>
<style lang="scss" scoped>
  .wrap {
    .main {
      .list {
        .list-item {
          margin-bottom: 20rpx;
          &:last-child {
            margin-bottom: 0;
          }
        }
      }
    }
  }
</style>
