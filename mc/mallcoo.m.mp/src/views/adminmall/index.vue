<template>
  <div>
    <div class="part">
      <div></div>
      <div class="top-li">
        <div>定制商品名称：</div>
        <div>{{ orderData.ProductName }}</div>
      </div>
      <div class="top-li">
        <div>订单总价：</div>
        <div>{{ orderData.TotalPrice }}元</div>
      </div>
      <div class="top-li">
        <div>订单状态：</div>
        <div class="active" v-if="orderData.COrderStatus == 2">待定制</div>
        <div class="activing" v-if="orderData.COrderStatus == 4 || orderData.COrderStatus == 3">定制中...</div>
        <div class="actived" v-if="orderData.COrderStatus == 5">定制完成，待发货</div>
        <div class="actived" v-if="orderData.COrderStatus == 6">定制完成，待寄存</div>
        <div class="activeend" v-if="orderData.COrderStatus == 10">已发货</div>
        <div class="activeend" v-if="orderData.COrderStatus == 20">寄存中</div>
        <div class="activeend" v-if="orderData.COrderStatus == 40">交易完成</div>
      </div>
    </div>
    <div class="part2">
      <div class="title1">商品拣货</div>
      <!-- 商品拣货 -->
      <div v-for="(item, index) in orderData.SkuList" :key="item.ID">
        <div class="title2">
          <div class="title2-left">SKU{{ index + 1 }}编号：</div>
          <div class="title-right">{{ item.SkuCode }}</div>
        </div>
        <!-- 商品状态 -->
        <div class="part2-1">
          <div class="top-li2">
            <div>酒体：</div>
            <div>{{ item.Property1ValueName }}</div>
          </div>
          <div class="top-li2">
            <div>风味：</div>
            <div>{{ item.Property2ValueName }}</div>
          </div>
          <div class="top-li2">
            <div class="font1">商品数量（瓶）：</div>
            <div class="font1">{{ item.Quantity }}</div>
          </div>
        </div>
      </div>
      <div></div>
    </div>
    <div class="part3">
      <div class="part3-li">
        <div>待拣货商品总数量（瓶）：</div>
        <div>{{ orderData.Quantity }}</div>
      </div>
      <div class="part3-li">
        <div>进度完成情况：</div>
        <div>
          <el-switch disabled v-model="orderData.IsPickUp" :active-text="orderData.IsPickUp ? '已完成' : '未完成'" inactive-text=""> </el-switch>
        </div>
      </div>
      <div class="part3-li">
        <div>备注：</div>
        <div>无</div>
      </div>
    </div>
    <!-- 定制单 -->
    <div class="part4">
      <div class="title1">商品定制</div>
      <div class="part4-2" v-for="(item, index) in orderData.CustomList" :key="item.COrderID">
        <div class="title2 text_center">定制单 {{ index + 1 }}</div>
        <div class="part4-ul">
          <div class="part4-li">
            <div>SKU编号：</div>
            <div>{{ item.SkuCode }}</div>
          </div>
          <div class="part4-li">
            <div>酒体：</div>
            <div>{{ item.Property1ValueName }}</div>
          </div>
          <div class="part4-li">
            <div>风味：</div>
            <div>{{ item.Property2ValueName }}</div>
          </div>
          <div class="part4-li part4-color1">
            <div>酒标：</div>
            <div>{{ item.WineLabel }}</div>
          </div>
          <div class="part4-li part4-color1">
            <div>寄语主标题：</div>
            <div>{{ item.WishsTitle ? item.WishsTitle : '' }}</div>
          </div>
          <div class="part4-li part4-color1">
            <div>寄语副标题：</div>
            <div>{{ item.WishsContent ? item.WishsContent : '' }}</div>
          </div>
          <div class="part4-li part4-color1">
            <div>主标题字体：</div>
            <div>{{ item.WTTypeface }}</div>
          </div>
          <div class="part4-li part4-color1">
            <div>副标题字体：</div>
            <div>{{ item.WCTypeface }}</div>
          </div>
          <div class="part4-li part4-color1">
            <div>商品数量（瓶）：</div>
            <div>{{ item.Quantity }}</div>
          </div>
        </div>
        <!-- 酒体寄语定制进度 -->
        <div class="part4-1">
          <div class="part4-li">
            <div>酒标定制进度：</div>
            <div>
              <el-switch
                @change="changeStatus(1, item.COrderDetailID)"
                :disabled="orderData.COrderStatus != 4"
                v-model="item.IsWineLabelOver"
                :active-text="item.IsWineLabelOver ? '已完成' : '未完成'"
                inactive-text=""
              >
              </el-switch>
            </div>
          </div>
          <div class="part4-li">
            <div>寄语定制进度：</div>
            <div>
              <el-switch
                @change="changeStatus(2, item.COrderDetailID)"
                :disabled="orderData.COrderStatus != 4"
                v-model="item.IsWishsOver"
                :active-text="item.IsWishsOver ? '已完成' : '未完成'"
                inactive-text=""
              >
              </el-switch>
            </div>
          </div>
          <div class="part4-li">
            <div>备注：</div>
            <div>无</div>
          </div>
        </div>
      </div>
      <!-- 商品发货 -->
      <div class="part5">
        <div class="title1">商品发货</div>
        <div class="send-title">收件人信息</div>
        <div class="part5-li">
          <div class="part5-li-font1">姓名：</div>
          <div class="part5-li-font2">{{ orderData.CustomInfo.UserName }}</div>
        </div>
        <div class="part5-li">
          <div class="part5-li-font1">联系方式：</div>
          <div class="part5-li-font2">{{ orderData.CustomInfo.Mobile }}</div>
        </div>
        <div class="part5-li" v-if="orderData.DeliverType == 1">
          <div class="part5-li-font1">收货地址：</div>
          <div class="part5-li-font2">{{ orderData.CustomInfo.Address }}</div>
        </div>
        <div class="part5-li" v-if="orderData.DeliverType == 2">
          <div class="part5-li-font1">寄存方式：</div>
          <div class="part5-li-font2">{{ orderData.CustomInfo.Deposit }}</div>
        </div>
        <div class="part5-li" v-if="orderData.DeliverType == 2">
          <div class="part5-li-font1">寄存有效期：</div>
          <div class="part5-li-font2">{{ orderData.CustomInfo.DepositValidity }}</div>
        </div>
      </div>
      <div class="part6" v-if="orderData.COrderStatus == 2 || orderData.COrderStatus == 3 || orderData.COrderStatus == 4">
        <div class="left-btn" @click="print">打印定制清单</div>
        <div class="right-btn" v-if="orderData.COrderStatus == 2 || orderData.COrderStatus == 3" @click="btnClick(orderData.COrderStatus)">
          {{ orderData.COrderStatus == 2 ? '开始拣货' : '开始定制' }}
        </div>
        <div class="right-btn" v-loading="loading1" v-if="orderData.COrderStatus == 4" @click="btnClick(orderData.COrderStatus)">完成定制</div>
      </div>
      <div class="part6 part6-btn" @click="btnClick(orderData.COrderStatus)" v-if="orderData.COrderStatus == 6">去寄存</div>
      <div class="part6 part6-btn" @click="btnClick(orderData.COrderStatus)" v-if="orderData.COrderStatus == 5">去发货</div>
      <div class="part6" v-if="orderData.ShowSendBtn == true">
        <div class="left-btn" @click="gotoDeposit">去寄存</div>
        <div class="right-btn" @click="gotoSendGoodList">去发货</div>
      </div>
    </div>
  </div>
</template>

<script>
import { getOrderDetail, startPickUp, finishPickUp, finishSingleCustom, finishAllCustom, startDeposit } from '@/api/adminmall'
import { Dialog } from 'vant'
export default {
  data() {
    return {
      value1: true,
      orderData: {
        SkuList: [],
        CustomList: [],
        CustomInfo: {},
      },
      loading1: false,
    }
  },
  created() {
    this.getList()
  },
  methods: {
    async getList() {
      let loading = this.$loading()
      let data = {
        MallID: this.$route.query.mallId,
        COrderID: this.$route.query.id,
      }
      let res = await getOrderDetail(data)
      if (res.Code == 1) {
        this.orderData = res.Data
        loading.close()
      } else {
        loading.close()
        this.$message.error(res.Message)
      }
    },
    print() {
      window.print()
    },
    async changeStatus(type, CustomOrderDetailId) {
      let data = {
        CustomOrderDetailId,
        type,
      }
      let res = await finishSingleCustom(data)
      if (res.Code == 1) {
        this.getList()
      }
    },
    btnClick(status) {
      if (status == 2) {
        this.startPickUp()
        return
      }

      if (status == 3) {
        this.finishPickUp()
        return
      }

      if (status == 4) {
        this.finishAllCustom()
        return
      }

      if (status == 6) {
        //去寄存
        // this.$router.push({
        //   path: '/m/adminmall/deposit',
        //   query: {
        //     mallId: this.$route.query.mallId,
        //     id: this.orderData.COrderID
        //   }
        // })
        this.startDeposit()
        return
      }

      if (status == 5) {
        this.gotoSendGood()
        //去发货
        return
      }
    },
    //去发货单页面
    gotoSendGoodList() {
      this.$router.push({
        path: '/m/adminmall/sendgood',
        query: {
          mallId: this.$route.query.mallId,
          id: this.orderData.COrderID,
        },
      })
    },
    //去发货页面
    gotoSendGood() {
      window.location.href = `https://m2.${process.env.VUE_APP_COOKIE_DOMAIN}/#shopping/order/deliveryCustom?deliveryType=2&orderid=100&COrderID=${this.orderData.COrderID}`
    },
    // 跳转寄存单页面
    gotoDeposit() {
      this.$router.push({
        path: '/m/adminmall/deposit',
        query: {
          mallId: this.$route.query.mallId,
          id: this.orderData.COrderID,
        },
      })
    },
    //变更寄存状态
    async startDeposit() {
      Dialog.confirm({
        title: '提示',
        message: '确定完成寄存？',
        confirmButtonColor: '#5aace2',
      })
        .then(async () => {
          let data = {
            MallID: this.$route.query.mallId,
            COrderID: this.$route.query.id,
          }
          let res = await startDeposit(data)
          if (res.Code == 1) {
            this.$message.success('寄存成功')
            this.getList()
          } else {
            this.$message.error(res.Message)
          }
        })
        .catch(() => {
          this.$message({
            type: 'info',
            message: '已取消',
          })
        })
    },
    //完城定制
    async finishAllCustom() {
      if (this.loading1) return
      this.loading1 = true
      Dialog.confirm({
        title: '提示',
        message: '确定完成定制？',
        confirmButtonColor: '#5aace2',
      })
        .then(async () => {
          let data = {
            CustomOrderId: this.$route.query.id,
          }
          let res = await finishAllCustom(data)
          if (res.Code == 1) {
            this.getList()
            this.$message.success('完成')
          } else {
            this.$message.error(res.Message)
          }
          this.loading1 = false
        })
        .catch(() => {
          this.$message({
            type: 'info',
            message: '已取消',
          })
          this.loading1 = false
        })
    },
    //完成拣货
    async finishPickUp() {
      Dialog.confirm({
        title: '提示',
        message: '确定开始定制？',
        confirmButtonColor: '#5aace2',
      })
        .then(async () => {
          let data = {
            CustomOrderId: this.$route.query.id,
          }
          let res = await finishPickUp(data)
          if (res.Code == 1) {
            this.getList()
            this.$message.success('完成')
          } else {
            this.$message.error(res.Message)
          }
        })
        .catch(() => {
          this.$message({
            type: 'info',
            message: '已取消',
          })
        })
    },
    // 开始拣货
    async startPickUp() {
      Dialog.confirm({
        title: '提示',
        message: '确定开始拣货？拣货开始后不再支持用户退款',
        confirmButtonColor: '#5aace2',
      })
        .then(async () => {
          let data = {
            CustomOrderId: this.$route.query.id,
          }
          let res = await startPickUp(data)
          if (res.Code == 1) {
            this.getList()
            this.$message.success('完成')
          } else {
            this.$message.error(res.Message)
          }
        })
        .catch(() => {
          this.$message({
            type: 'info',
            message: '已取消',
          })
        })
    },
  },
}
</script>

<style lang="scss" scoped>
.part {
  padding: 14px;
  margin-bottom: 20px;
  .top-li {
    display: flex;
    justify-content: space-between;
    align-content: center;
    margin-bottom: 10px;
    & > div:first-child {
      font-size: 14px;
      color: #999999;
      letter-spacing: 0;
    }
    & > div:nth-child(2) {
      font-size: 14px;
      color: #666666;
      letter-spacing: 0;
    }
    .active {
      color: #5aace2 !important;
    }
    .activing {
      color: #e6a23c !important;
    }
    .actived {
      color: #f56c6c !important;
    }
    .activeend {
      color: #67c23a !important;
    }
  }
}
.title1 {
  padding: 0 12px;
  height: 32px;
  background: #edeff7;
  font-size: 14px;
  color: #666666;
  line-height: 32px;
}
.title2 {
  width: 100%;
  height: 32px;
  background: rgba(90, 172, 226, 0.15);
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 0 14px;
  font-size: 14px;
  color: #5aace2;
}
.part2-1 {
  padding: 14px;
  background: #fff;
}
.top-li2 {
  display: flex;
  justify-content: space-between;
  align-content: center;
  margin-bottom: 10px;
  & > div:first-child {
    font-size: 14px;
    color: #999999;
    letter-spacing: 0;
  }
  & > div:nth-child(2) {
    font-size: 14px;
    color: #666666;
    letter-spacing: 0;
  }
  .font1 {
    color: #e6a23c !important;
  }
}
.part3 {
  padding: 0 14px;
  .part3-li {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 14px;
  }
}
.part4-ul {
  padding: 0 14px;
  padding-bottom: 14px;
  border-bottom: 1px solid rgba(244, 244, 244, 1);
  .part4-li {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-top: 14px;
  }
  .part4-color1 {
    color: #e6a23c;
  }
}
.part4-1 {
  padding: 0 14px;
  .part4-li {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-top: 14px;
  }
}
.part5 {
  .send-title {
    height: 32px;
    font-family: PingFangSC-Medium;
    font-size: 14px;
    color: #666666;
    line-height: 32px;
    font-weight: 500;
    padding: 0 14px;
  }
  .part5-li {
    padding: 0 14px;
    margin-top: 10px;
    display: flex;
    justify-content: space-between;
    .part5-li-font1 {
      font-size: 14px;
      color: #999999;
    }
    .part5-li-font2 {
      font-size: 14px;
      color: #666666;
    }
  }
}
.part6 {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-top: 18px;
  .left-btn {
    font-size: 16px;
    width: 50%;
    height: 50px;
    line-height: 50px;
    color: #5aace2;
    text-align: center;
    border: 1px solid rgba(244, 244, 244, 1);
  }
  .right-btn {
    font-size: 16px;
    text-align: center;
    line-height: 50px;
    background: #5aace2;
    width: 50%;
    color: #fff;
  }
}
.text_center {
  text-align: center !important;
  display: flex;
  justify-content: center;
}
.part4-2 {
  margin-bottom: 20px;
}
.part6-btn {
  width: 100%;
  height: 50px;
  display: flex;
  justify-content: center;
  align-items: center;
  background: #56b9f2;
  color: #fff;
  text-align: center;
  font-size: 16px;
}
</style>
