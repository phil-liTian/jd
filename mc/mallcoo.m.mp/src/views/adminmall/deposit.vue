<template>
  <div>
    <ul class="list-ul">
      <li class="list-li" v-for="(item, index) in arr" :key="item.ID">
        <div class="title">寄存单{{ index + 1 }}</div>
        <div class="list-li-main">
          <div class="top">
            <div class="left"><img :src="formatImgUrl(item.Photo)" alt="" /></div>
            <div class="right">
              <div class="right-title">{{ item.ProductName }}</div>
              <div class="right-font1">{{ item.Property1ValueName }} | {{ item.Property2ValueName }} |{{ item.WineLabel }}</div>
              <div class="right-price">
                <div class="price-font">¥{{ item.SalePrice }}</div>
                <div class="num-font">x {{ item.Quantity }}</div>
              </div>
            </div>
          </div>
          <div class="bottom">
            <div class="bottom-li">
              <div class="bt-li-font1">姓名：</div>
              <div class="bt-li-font2">{{ item.UserName }}</div>
            </div>
            <div class="bottom-li">
              <div class="bt-li-font1">联系方式：</div>
              <div class="bt-li-font2">{{ item.Mobile }}</div>
            </div>
            <div class="bottom-li">
              <div class="bt-li-font1">寄存方式：</div>
              <div class="bt-li-font2">{{ item.DepositName }}</div>
            </div>
            <div class="bottom-li">
              <div class="bt-li-font1">寄存有效期：</div>
              <div class="bt-li-font2">{{ item.DepositPeriod }}</div>
            </div>
          </div>
          <div class="btn nobtn" v-if="item.IsDeposit">已寄存</div>
          <div class="btn" @click="gotoDeposit(item.ID)" v-if="!item.IsDeposit">去转库</div>
        </div>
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
import { getRenewOrder, rennewOrderDeposit } from '@/api/adminmall'
import { formatImgUrl } from '@/utils/img'
export default {
  data() {
    return {
      arr: [],
    }
  },
  created() {
    this.getList()
  },
  methods: {
    async gotoDeposit(id) {
      let queryData = this.$route.query
      let data = {
        MallID: queryData.mallId,
        ID: id,
      }
      let res = await rennewOrderDeposit(data)
      if (res.Code == 1) {
        this.getList()
        this.$message.success('转库成功')
      } else {
        this.$message.error(res.Message)
      }
    },
    formatImgUrl,
    async getList() {
      this.loading = this.$loading()
      let queryData = this.$route.query
      let data = {
        MallID: queryData.mallId,
        COrderID: queryData.id,
      }
      let res = await getRenewOrder(data)
      if (res.Code == 1) {
        this.arr = res.Data
      }
      this.loading.close()
    },
  },
}
</script>

<style lang="scss" scoped>
.list-ul {
  .list-li {
    margin-bottom: 10px;
    .title {
      width: 100%;
      height: 32px;
      background: rgba(90, 172, 226, 0.15);
      font-family: PingFangSC-Regular;
      font-size: 14px;
      color: #5aace2;
      letter-spacing: 0;
      text-align: center;
      line-height: 32px;
      font-weight: 400;
    }
    .list-li-main {
      padding: 14px;
      background: #fff;
      border-bottom: 1px solid rgba(244, 244, 244, 1);
      .top {
        display: flex;
        padding-bottom: 15px;

        .left {
          width: 80px;
          flex: 0 0 80px;
          height: 80px;
          img {
            width: 100%;
            height: 100%;
            border-radius: 8px;
          }
        }
        .right {
          margin-left: 16px;
          flex: 1;
          .right-title {
            font-size: 16px;
            color: #333333;
            letter-spacing: 0;
            line-height: 20px;
            margin-bottom: 6px;
          }
          .right-font1 {
            font-family: PingFangSC-Regular;
            font-size: 12px;
            color: #666666;
            letter-spacing: 0;
            line-height: 16px;
            margin-bottom: 10px;
          }
          .right-price {
            display: flex;
            align-items: center;
            justify-content: space-between;
            .price-font {
              font-size: 18px;
              color: #5aace2;
              letter-spacing: 0;
            }
            .num-font {
              font-size: 18px;
              color: #000000;
              letter-spacing: 0;
            }
          }
        }
      }
      .bottom {
        .bottom-li {
          display: flex;
          align-content: center;
          justify-content: space-between;
          margin-bottom: 10px;
          .bt-li-font1 {
            font-size: 14px;
            color: #999999;
          }
          .bt-li-font2 {
            font-size: 14px;
            color: #666666;
          }
        }
      }
      .btn {
        width: 349px;
        height: 40px;
        background: #56b9f2;
        border-radius: 25px;
        text-align: center;
        line-height: 40px;
        color: #fff;
        margin-top: 14px;
      }
      .nobtn {
        background: #ccc;
      }
    }
  }
}
</style>
