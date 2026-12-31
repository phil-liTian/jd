<template>
  <div class="main" @click="handleClickBody">
    <div class="user-info">
      <img class="user-avatar" :src="userData.Avatar" />
      <span class="user-name">{{ userData.Name }}</span>
      <div class="user-setting">
        <svg-icon iconClass="setting" className="icon-setting s-exclude" @click.stop="handleClickSetting"></svg-icon>
        <span v-if="showLoginOutBtn" class="user-loginout-btn s-exclude" @click.stop.prevent="loginOut">退出登录</span>
      </div>
    </div>
    <div class="search-box" v-if="isShowSearchBar">
      <div class="search-inner">
        <svg-icon iconClass="search2" className="icon-search2"></svg-icon>
        <el-input v-model="mobile" @clear="onClear" clearable placeholder="输入下单人手机号查找订单" />
        <span class="search-btn" @click="onSearch">查询</span>
      </div>
    </div>
    <div class="list_main" v-if="params.from == 'miniApp'">
      <div class="title">订单列表（{{ totalCount }}）</div>
      <div class="ul">
        <div class="li" v-for="(item, index) in list" :key="item.OrderNo">
          <div class="content_top">
            <div class="top">
              <div class="top_font1">订单编号</div>
              <div class="top_tips" v-if="item.OrderStatus != '待付款' && item.OrderStatus != '待发货'">{{ item.OrderStatus }}</div>
              <div class="top_tips color2" v-if="item.OrderStatus == '待付款'">待付款</div>
              <div class="top_tips color3" v-if="item.OrderStatus == '待发货'">待发货</div>
            </div>
            <span class="bottom" @click="setClipboardData(item.OrderNo)">{{ item.OrderNo }}</span>
          </div>
          <div class="content_list">
            <template v-for="(item2, index2) in item.OrderItem">
              <div class="content_li" :key="item2.COrderDetailID">
                <div class="left"><img :src="formatImgUrl(item2.Photo)" alt="" /></div>
                <div class="center">
                  <div class="content_f1">{{ item2.ProductName }}</div>
                  <div class="content_f2">单价：￥{{ item2.SalePrice }}</div>
                  <div class="content_f3">数量：{{ item2.Quantity }}</div>
                </div>
                <div class="right">
                  <div class="right_f1">价格</div>
                  <div class="right_f2">￥{{ item2.TotalPrice }}</div>
                </div>
              </div>
              <span v-if="item.CanUpdateCustomInfo" class="content_edit" :key="index2" @click="handlePopCard(index, index2)">修改定制信息</span>
            </template>
          </div>
          <div class="total_price">
            <div class="price_f1">订单总价</div>
            <div class="price_f2">￥{{ item.TotalPrice }}</div>
            <div class="price_f3">总优惠:{{ item.Promotion }}</div>
          </div>
          <!-- 物流信息 -->
          <div class="lo_main">
            <template v-if="item.DeliverType === 2">
              <!-- 存储单 -->
              <div class="lo">
                <div class="lo_left">寄送方式：</div>
                <div class="lo_right">
                  <span>{{ item.DeliverDesc }}</span>
                </div>
              </div>
            </template>

            <template v-else-if="item.DeliverType === 1">
              <!-- 邮寄单 -->
              <div class="lo" @click="toggleLogisticsDetail(index)">
                <div class="lo_left">寄送方式：</div>
                <div class="lo_right">
                  <span>{{ item.DeliverDesc }}</span>
                  <span v-if="item.CanUpdateReceiveAddress" class="lo_right_setting" @click.stop="handlePopLogistics(index)">修改物流信息</span>
                  <span v-if="item.Logistics && item.Logistics.ShowLogistics" class="lo_right_arrow" :class="{ in: item.showLogisticsDetail }"></span>
                </div>
              </div>
              <template v-if="item.showLogisticsDetail && item.Logistics && item.Logistics.ShowLogistics">
                <div class="lo">
                  <div class="lo_left">物流状态：</div>
                  <div class="lo_right">{{ item.Logistics.ExpressStatus || "--" }}</div>
                </div>
                <div class="lo">
                  <div class="lo_left">快递单号：</div>
                  <div class="lo_right">{{ item.Logistics.ExpressNumber || "--" }}</div>
                </div>
                <div class="lo">
                  <div class="lo_left">用户姓名：</div>
                  <div class="lo_right">{{ item.Logistics.Receiver || "--" }}</div>
                </div>
                <div class="lo">
                  <div class="lo_left">联系方式：</div>
                  <div class="lo_right">{{ item.Logistics.ReceiverPhone || "--" }}</div>
                </div>
                <div class="lo">
                  <div class="lo_left">联系地址：</div>
                  <div class="lo_right">{{ item.Logistics.SendAddress || "--" }}</div>
                </div>
              </template>
            </template>
          </div>
        </div>
      </div>
      <div class="nodata" v-if="isOver">以上为全部</div>
      <div class="nodata" v-if="noData">暂无数据</div>
      <div class="nodata" v-if="loading">加载中...</div>
    </div>
    <!-- 经销商自提 -->
    <div class="list_main" v-if="params.from == 'App'">
      <div class="title">订货单列表 - 经销商（{{ list.length }}）</div>
      <div class="ul">
        <div class="li" v-for="(item, index) in list" :key="index">
          <div class="content_top">
            <div class="top">
              <div class="top_font1">订单编号</div>
              <div class="top_tips">{{ item.orderStatusDesc }}</div>
            </div>
            <div class="bottom">{{ item.orderNbr }}</div>
          </div>
          <div class="content_list">
            <div class="content_li" v-for="(item2, index2) in item.productDtoList" :key="index2">
              <div class="list2_left"></div>
              <div class="center">
                <div class="content_f1">{{ item2.productName }}</div>
                <div class="content_f2">{{ item2.refSkuName }}</div>
                <div class="content_f3">库存：{{ item2.quantity }}</div>
              </div>
              <div class="right">
                <div class="right_f1">单价</div>
                <div class="right_f2">￥{{ item2.price }}</div>
              </div>
            </div>
          </div>
          <div class="total_price border_none">
            <div class="price_f1">订单总价</div>
            <div class="price_f2">￥{{ item.totalPrice }}</div>
            <div class="price_f3">总优惠: {{ item.discount }}</div>
          </div>
          <div class="total_price">
            <div class="price_f2 f12">
              实付：<span class="f16">{{ item.payAmt }}</span>
            </div>
          </div>
        </div>
      </div>
    </div>

    <pop-address v-if="isShowPopAddress" :logisticsData="logisticsData" :isShow.sync="isShowPopAddress" @confirm="handleConfirmAddress"></pop-address>
    <pop-card v-if="isShowPopCard" :wineData="wineData" :isShow.sync="isShowPopCard" @confirm="handleConfirmCard"></pop-card>
  </div>
</template>

<script>
import { getRecentList, getUserOrders, getUserInfo } from "@/api/yos"
import common from "@/utils/common_ad"
import PopAddress from "./components/pop-address.vue"
import PopCard from "./components/pop-card.vue"
import { removeToken } from "@/utils/auth"

export default {
  components: {
    PopAddress,
    PopCard,
  },
  data() {
    return {
      params: {
        code: "none",
        from: "miniApp",
      },
      list: [],
      appStatusList: [
        {
          orderStatus: 3,
          orderStatusDesc: "提交订单",
        },
        {
          orderStatus: 4,
          orderStatusDesc: "确认订单",
        },
        {
          orderStatus: 5,
          orderStatusDesc: "驳回订单",
        },
        {
          orderStatus: 6,
          orderStatusDesc: "确认支付",
        },
        {
          orderStatus: 7,
          orderStatusDesc: "订单完毕",
        },
      ],
      userData: {},
      mobile: "",
      showPopover: false,
      actions: [
        {
          text: "退出登录",
        },
      ],
      isShowPopAddress: false,
      isShowSearchBar: false,
      isShowPopCard: false,
      logisticsData: {},
      wineData: {},
      totalCount: 0,
      isOver: false,
      noData: false,
      loading: false,
      showLoginOutBtn: false,
    }
  },
  created() {
    this.init()
  },
  destroyed() {
    window.removeEventListener("scroll", this.onReachBottomFn)
  },
  methods: {
    formatImgUrl: common.formatImgUrl,
    setClipboardData: common.setClipboardData,
    init() {
      this.params = JSON.parse(this.$route.query.params)
      this.getData()
      this.getUserInfo()
      window.addEventListener("scroll", this.onReachBottomFn, false)
    },
    handleClickBody() {
      this.showLoginOutBtn = false
    },
    handleClickSetting() {
      this.showLoginOutBtn = !this.showLoginOutBtn
    },
    onReachBottomFn() {
      common.onReachBottom(() => {
        if (this.loading || this.isOver) return
        this.getList(false)
      })
    },
    onSelect() {
      this.loginOut()
    },
    onSearch: common.throttle(function() {
      this.getData()
    }, 2000),
    onClear() {
      this.getData()
    },
    getData() {
      if (this.params.from == "miniApp") {
        //获取订货单列表-经销商
        this.isShowSearchBar = true
        this.getList()
      } else if (this.params.from == "App") {
        //获取分销数据
        this.getAppList()
      }
    },
    toggleLogisticsDetail(index) {
      if (this.list[index].Logistics && this.list[index].Logistics.ShowLogistics) {
        this.list[index].showLogisticsDetail = !this.list[index].showLogisticsDetail
      }
    },
    handleConfirmAddress() {
      this.getList()
    },
    handlePopLogistics(index) {
      const { COrderID } = this.list[index]
      let { Receiver, ReceiverPhone, Province, ProvinceID, City, CityID, District, DistrictID, Town, TownID, ReceiveAddress } = this.list[index].Logistics
      this.logisticsData = {
        MallID: this.params.mallId,
        COrderID,
        Receiver,
        ReceiverPhone,
        Province,
        ProvinceID: ProvinceID || "",
        City,
        CityID: CityID || "",
        District,
        DistrictID: DistrictID || "",
        Town,
        TownID: TownID || "",
        ReceiveAddress,
      }
      this.isShowPopAddress = true
    },
    handlePopCard(index, index2) {
      const { COrderID, OrderItem, ActID } = this.list[index]
      const { COrderDetailID } = OrderItem[index2]
      this.wineData = {
        ActID, // 活动ID
        MallID: this.params.mallId,
        COrderID, // 定制单ID
        COrderDetailID: COrderDetailID, // 定制单明细ID
      }
      this.isShowPopCard = true
    },
    loginOut() {
      removeToken()
      location.href = `${process.env.VUE_APP_M2_LOGIN}/Login?callbackUrl=${encodeURIComponent(location.href)}`
    },
    async getUserInfo() {
      const res = await getUserInfo({})
      if (res.m === 1) {
        if (!common.isNullOrEmpty(res.d)) {
          if (!res.d.Avatar) {
            res.d.Avatar = "https://i1.mallcoo.cn/mc/56465fb0-7d5f-4940-bb9e-a09cb3002f0b_158x159_0_0_80.jpg"
          } else {
            res.d.Avatar = common.formatImgUrl(res.d.Avatar, 24, 24, 1, 100)
          }
          this.userData = res.d
        }
      }
    },
    async getAppList() {
      let loading = this.$toast.loading({
        message: "获取中...",
        forbidClick: true,
      })
      let res = await getRecentList({
        code: this.params.code,
        projectId: this.params.mallId,
      })

      if (!common.isNullOrEmpty(res.d)) {
        let list = res.d.data || []
        list.forEach(item => {
          const findItem = this.appStatusList.find(item2 => item2.orderStatus === item.orderStatus)
          item.orderStatusDesc = findItem ? findItem.orderStatusDesc : ""
          item.showLogisticsDetail = false
        })
        this.list = list
      }
      loading.clear()
    },
    async getList(first = true) {
      if (first) {
        this.list = []
        this.pageID = ""
        this.isOver = false
        this.noData = false
        this.loading = false
        this.totalCount = 0
      }
      let loading = this.$toast.loading({
        message: "获取中...",
        forbidClick: true,
      })
      this.loading = true
      try {
        let res = await getUserOrders({
          UserCode: this.params.code,
          MallID: this.params.mallId,
          Mobile: this.mobile,
          PageID: this.pageID,
        })
        if (res.Code === 1) {
          if (!common.isNullOrEmpty(res.Data)) {
            let result = res.Data.OrderModelList
            result.forEach(item => {
              item.showLogisticsDetail = false
            })
            this.totalCount = res.Data.TotalCount
            this.list = this.list.concat(result)
            if (this.list.length === res.Data.TotalCount) {
              this.isOver = true
            } else {
              this.pageID = this.list[this.list.length - 1].COrderID
            }
            this.loading = false
          } else {
            if (first) {
              this.noData = true
            } else {
              this.isOver = true
            }
            this.loading = false
          }
        }
      } catch (e) {
        this.loading = false
      }
      loading.clear()
    },
    handleConfirmCard() {
      this.getList()
    },
  },
}
</script>

<style lang="scss" scoped>
.main {
  width: 100%;
  min-height: 100vh;
  padding: 12px;
  background: #ecf2f5;
  .list_main {
    // width: 300px;
    margin: 0 auto;
    min-height: 300px;
    // display: flex;
    .title {
      font-size: 16px;
      color: #000000;
      letter-spacing: 0;
      line-height: 16px;
      font-weight: 600;
      margin-top: 20px;
      margin-bottom: 16px;
    }
    .ul {
      .li {
        padding: 14px 16px 12px 12px;
        background: #fff;
        border: 1px solid #e7ebf0;
        border-radius: 4px;
        margin-bottom: 10px;
        .content_top {
          .top {
            display: flex;
            justify-content: space-between;
            align-items: center;
            .top_font1 {
              font-size: 12px;
              color: #2f3542;
              letter-spacing: 0;
              line-height: 16px;
              font-weight: 600;
            }
            .top_tips {
              color: #8c939e;
            }
            .color2 {
              color: #096dd9;
            }
            .color3 {
              color: #38bdbf;
            }
          }
          .bottom {
            font-size: 12px;
            color: #2f3542;
            letter-spacing: 0;
            line-height: 16px;
            font-weight: 600;
            cursor: pointer;
          }
        }
        .content_list {
          .content_li {
            display: flex;
            margin-top: 16px;
          }
          .content_edit {
            display: inline-block;
            color: #1890ff;
            margin-top: 10px;
            cursor: pointer;
          }
          .left {
            width: 56px;
            height: 56px;
            margin-right: 8px;
            img {
              width: 100%;
              height: 100%;
            }
          }
          .list2_left {
            width: 4px;
            height: 56px;
            background: #8c939e;
            opacity: 0.2;
            margin-right: 8px;
          }
          .center {
            .content_f1 {
              font-size: 14px;
              color: #2f3542;
            }
            .content_f2 {
              font-size: 12px;
              color: #8c939e;
              margin-top: 6px;
            }
            .content_f3 {
              font-size: 12px;
              color: #8c939e;
              margin-top: 12px;
            }
          }
          .right {
            margin-right: 0;
            margin-left: auto;
            text-align: right;
            .right_f1 {
              font-size: 12px;
              color: #8c939e;
              line-height: 14px;
              margin-top: 2px;
            }
            .right_f2 {
              font-size: 16px;
              color: #2f3542;
              letter-spacing: 0;
              text-align: right;
              line-height: 16px;
              font-weight: 600;
              margin-top: 4px;
            }
          }
        }
        .total_price {
          padding-top: 8px;
          border-top: 1px solid #e7ebf0;
          margin-top: 16px;
          display: flex;
          flex-direction: column;
          text-align: right;
          .price_f1 {
            font-size: 12px;
            color: #8c939e;
          }
          .price_f2 {
            font-size: 16px;
            color: #2f3542;
            letter-spacing: 0;
            line-height: 16px;
            font-weight: 600;
            margin-top: 4px;
          }
          .price_f3 {
            font-size: 12px;
            color: #d4380d;
            margin-top: 10px;
          }
        }
        .border_none {
          border: none !important;
        }
        .lo_main {
          margin-top: 8px;
          padding: 10px 12px;
          background: #f6f7f7;
          border: 1px solid rgba(212, 219, 231, 0.3);
          border-radius: 4px;
          font-size: 12px;
          .lo {
            display: flex;
            // justify-content: space-between;
            // align-items: center;
            // margin-bottom: 8px;
            & + .lo {
              margin-top: 8px;
            }
            .lo_left {
              color: #8c939e;
            }
            .lo_right {
              display: flex;
              color: #2f3542;
              flex: 1;
              word-break: break-all;
            }
            .lo_right_setting {
              color: #1890ff;
              margin-left: 8px;
              cursor: pointer;
            }
            .lo_right_arrow {
              margin-left: auto;
              display: inline-block;
              margin-left: auto;
              width: 8px;
              height: 8px;
              margin-top: 6px;
              border: 4px solid transparent;
              border-top-color: rgba(#8c939e, 0.5);
              &.in {
                transform: rotate(180deg);
                margin-top: 2px;
              }
            }
          }
        }
      }
    }
  }
}
.f12 {
  font-size: 12px !important;
}
.f16 {
  font-size: 16px !important;
}

.user-info {
  display: flex;
  align-items: center;
  .user-avatar {
    width: 24px;
    height: 24px;
    border-radius: 50%;
    margin-right: 8px;
  }

  .user-name {
    flex: 1;
    min-width: 0;
    font-size: 14px;
    color: #8c939e;
    text-overflow: ellipsis;
    overflow: hidden;
    white-space: nowrap;
  }

  .user-setting {
    position: relative;
    text-align: right;
    cursor: pointer;
    .icon-setting {
      font-size: 14px;
      color: #8c939e;
    }
    .user-loginout-btn {
      position: absolute;
      z-index: 2;
      right: 0;
      top: 110%;
      width: 96px;
      height: 36px;
      line-height: 36px;
      font-size: 14px;
      color: #8c939e;
      background-color: #fff;
      box-shadow: 0 2px 32px 0 rgba(0, 0, 0, 0.05);
      text-align: center;
    }
  }
}

.search-box {
  margin-top: 16px;
  .search-inner {
    display: flex;
    align-items: center;
    padding: 5px 13px;
    height: 40px;
    background: #fff;
    .icon-search2 {
      font-size: 16px;
      color: #c3c3c3;
      margin-right: 10px;
    }
    .el-input {
      flex: 1;
      min-width: 0;
      border: 0;
      height: 100%;
      font-size: 14px;
      ::v-deep .el-input__inner {
        border: 0 !important;
        padding-left: 0;
      }
    }
    .search-btn {
      width: 50px;
      height: 24px;
      line-height: 24px;
      font-size: 12px;
      background: #000;
      color: #fff;
      border-radius: 12px;
      text-align: center;
      cursor: pointer;
    }
  }
}

.nodata {
  padding: 20px 0;
  font-size: 14px;
  color: #999;
  text-align: center;
}
</style>
