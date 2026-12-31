<template>
  <view class="wrap">
    <!-- 顶部导航 -->
    <mc-head :backdelta="1" homeurl="123123" title="满赠参与记录"></mc-head>
    <!-- 主体内容 -->
    <view class="main" :style="wrapStyle">
      <!-- 列表数据 -->
      <view class="list">
        <view v-for="(item, index) in dataTableObj.list" :key="index" class="list-item">
          <receiveRecord-item :receive-record-info="item"></receiveRecord-item>
        </view>
        <view style="text-align: center">
          <mc-loading :show="listLoading"></mc-loading>
        </view>
        <mc-empty v-if="listFinished && !dataTableObj.list.length" text="哎呀，暂时还没有参与记录哦~" src="https://i1.mallcoo.cn/sp_mall/781ai910-8604-43a8-bfd0-3a51b305a705.png" :margin-top="120"></mc-empty>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import receiveRecordItem from './components/receiveRecord-item'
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
        // 包装样式
        wrapStyle: '',
      }
    },
    components: {
      receiveRecordItem,
    },
    computed: {
      ...mapGetters(['domain', 'mid']),
    },

    async mounted() {
      this.searchList()
    },

    onShow() {
      // 每次页面显示时刷新数据
      this.resetList()
      this.searchList()
    },

    onReachBottom() {
      if (!this.listFinished) {
        this.listLoading = true
        this.searchList()
      }
    },

    methods: {
      // 重置列表
      resetList() {
        this.dataTableObj.pageNum = 1
        this.dataTableObj.list = []
        this.listFinished = false
      },

      // 查询数据
      searchList() {
        const para = {
          MallID: this.mid,
          PageIndex: this.dataTableObj.pageNum++,
          PageSize: this.dataTableObj.pageSize,
        }

        this.$axios({ url: `a/incentive/API/order/GetOrderList?_type=3`, data: para })
          .then((res) => {
            this.listLoading = false
            if (res.d && res.d.length) {
              const newList = res.d.map((item) => {
                item.createTime = this.$common.dateFormat(item.CreateTime, 'yyyy.MM.dd HH:mm:ss')
                return item
              })
              this.dataTableObj.list = this.dataTableObj.pageNum === 2 ? newList : [...this.dataTableObj.list, ...newList]
            } else {
              // 数据全部加载完成
              this.listFinished = true
            }
          })
          .catch((err) => {
            console.error(err)
            this.listLoading = false
          })
      },
    },
  }
</script>
<style>
  page {
    min-height: 100vh;
    background-color: #eee;
  }
</style>
<style lang="scss">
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
