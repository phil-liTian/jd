<template>
  <div class="main">
    <div class="ipt">
      <el-input v-model="SearchKey" type="text"><el-button @click="search" slot="append" icon="el-icon-search"></el-button></el-input>
    </div>
    <ul class="list-ul" :loading="loading" v-if="arr.length > 0">
      <li v-for="item in arr" :key="item.ID">
        <div class="order_no">订单号：{{ item.OrderNo }}</div>
        <div class="shop_list" v-for="(item2, index2) in item.SkuList" :key="index2">
          <div class="left">
            <div class="img"><img :src="item2.Photo" alt="" /></div>
            <div class="left_center">
              <div class="title">{{ item2.ProductName }}</div>
              <div class="sutitle">{{ item2.Property1ValueName }} | {{ item2.Property2ValueName }}</div>
            </div>
          </div>
          <div class="right">X {{ item2.Quantity }}</div>
        </div>
        <div class="price">
          共计{{ item.Quantity }}件 实付金额：{{ item.TotalPrice ? item.TotalPrice + '元' : '' }}{{ item.TotalPoints ? item.TotalPoints + '积分' : '' }}
        </div>
        <div class="btn" @click="goto(item.ID)"><img src="https://i1.mallcoo.cn/sp_mall/7c509513-1263-422d-8bfd-96d90ed431d8.png" alt="" /> 商品定制</div>
      </li>
    </ul>
    <div v-if="arr.length == 0">
      <div class="nodatapage">
        <div class="nodata">
          <i class="noneicon"></i>
          <div class="tipword">空空如也哦...</div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { getCustomOrderList } from '@/api/adminmall'
export default {
  data() {
    return {
      arr: [],
      SearchKey: '',
      loading: false,
      PageIndex: 1,
      PageSize: 10,
      isAll: false,
    }
  },
  created() {
    this.getList()
  },
  destroyed() {
    window.removeEventListener('scroll', this.onReachBottomFn)
  },
  mounted() {
    window.addEventListener('scroll', this.onReachBottomFn, false)
  },
  methods: {
    onReachBottomFn() {
      this.onReachBottom(this.getList.bind(this))
    },
    onReachBottom(callback) {
      var clientHeight = document.documentElement.clientHeight || document.body.clientHeight // 设备/屏幕高度
      var scrollTop = window.pageYOffset || document.documentElement.scrollTop || document.body.scrollTop
      var scrollHeight = document.body.scrollHeight == 0 ? document.documentElement.scrollHeight : document.body.scrollHeight
      if (scrollTop + clientHeight + 1 >= scrollHeight) {
        // div 到头部的距离 + 屏幕高度 = 可滚动的总高度
        if (typeof callback == 'function') {
          this.PageIndex++
          callback()
        }
      }
    },
    search() {
      this.PageIndex = 1
      this.arr = []
      this.getList()
    },
    async getList() {
      let queryData = this.$route.query
      this.loading = this.$loading()
      let data = {
        MallID: queryData.mallId,
        ShopID: queryData.id,
        SearchKey: this.SearchKey,
        PageIndex: this.PageIndex,
        PageSize: this.PageSize,
      }
      let res = await getCustomOrderList(data)
      if (res.Code == 1) {
        this.arr = [...this.arr, ...res.Data.CustomOrderList]
      }
      this.loading.close()
    },
    goto(id) {
      this.$router.push({
        path: '/m/adminmall/index',
        query: {
          id,
          mallId: this.$route.query.mallId,
        },
      })
    },
  },
}
</script>

<style lang="scss" scoped>
.main {
  background: #edeff7;
}
.list-ul {
  li {
    padding: 10px;
    background: #fff;
    margin-bottom: 8px;
    padding-bottom: 0;
    .order_no {
      padding: 12px 0;
      border-bottom: 1px solid #edeff7;
      font-size: 12px;
    }
    .shop_list {
      display: flex;
      align-items: center;
      justify-content: space-between;
      padding: 10px 0;
      .right {
        font-size: 18px;
      }
      .left {
        display: flex;
        align-items: center;
        .img {
          width: 80px;
          height: 80px;
          margin-right: 10px;
          img {
            width: 100%;
            height: 100%;
            border-radius: 8px;
          }
        }
        .left_center {
          .title {
            margin-bottom: 10px;
            font-size: 16px;
            color: #333;
          }
          .sutitle {
            font-size: 14px;
            color: #999;
          }
        }
      }
    }
    .price {
      display: flex;
      justify-content: right;
      padding: 10px 0;
      border: 1px solid #edeff7;
      border-left: none;
      border-right: none;
      font-size: 12px;
    }
    .btn {
      height: 52px;
      line-height: 52px;
      color: #5aace2;
      text-align: center;
      display: flex;
      align-items: center;
      justify-content: center;
      img {
        width: 14px;
        height: 14px;
        margin-right: 3px;
      }
    }
  }
}
.ipt {
  padding: 10px;
  padding-bottom: 20px;
  background: #fff;
}
</style>
