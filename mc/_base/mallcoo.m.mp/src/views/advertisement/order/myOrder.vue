<template>
  <div class="orderlist pg_hd">
    <div class="inner">
      <!--tab-->
      <div class="category">
        <div
          class="citem dis_flex"
          :class="{ cur: StateId == categoryindex }"
          @click="HandleCagetoryBtn"
          :data-index="categoryindex"
          v-for="(item, categoryindex) in categoryListData"
          :key="categoryindex"
        >
          <div class="category_btn">{{ item.Name }}</div>
        </div>
      </div>

      <!--list-->
      <div class="list">
        <template v-if="orderlist.length > 0">
          <van-list v-model="loading" :finished="finished" finished-text="到底了" @load="getMyOrders">
            <div class="item" v-for="(item, index) in orderlist" :key="index" @click="linkdetail(item.OrderId)">
              <div class="info">
                <img :src="item.Photo" class="pic" />
                <div class="con">
                  <div class="name">{{ item.Title }}</div>
                  <div class="price">{{ item.SubTitle }}</div>
                  <div class="tag tag1" v-if="item.AdType == 1">广告位</div>
                  <div class="tag tag2" v-else-if="item.AdType == 2">活动场地</div>
                </div>
              </div>
              <div class="state">
                <div class="kind">
                  <div :class="item.kstypeClass">{{ item.StateName }}</div>
                  <div class="ksubmit" v-if="item.State == 2 || item.State == 6 || item.State == 11" @click.stop="reSubmit(item.State,item.OrderId)">重新提交</div>
                </div>
                <!-- <countDown class="time time1" v-if="item.State == 4" :order="item" :type="1" /> -->
                <div class="time">{{ item.Otime }}</div>
              </div>
            </div>
          </van-list>
        </template>
        <!--暂无数据-->
        <template v-else>
          <div class="item">
            <div class="nodata">
              <i class="noneicon"></i>
              <div class="tipword">空空如也哦...</div>
            </div>
          </div>
        </template>
      </div>

      <!--fixed bottom-->
      <div class="fixed_b_menu dis_spaceevenly">
        <div class="box_flex fb-menu-item" v-for="(item, indexs) in tabbarList" :key="indexs">
          <router-link :to="{ path: item.route, query: { id: item.id } }">
            <div class="iconfont2 " :class="item.icon"></div>
            <div :class="{ cur: indexs === 1 }" class="tit">{{ item.name }}</div>
          </router-link>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import { getMyOrder, CancelSubmit } from '@/api/advertisement'
import countDown from './countDown'
export default {
  name: 'myOrder',
  data() {
    return {
      finished: false,
      loading: false,
      PageIndex: 1,
      PageSize: 10,
      categoryindex: 0, //默认广告分类为全部
      StateId: 0, //选择的分类id用于获取列表
      categoryListData: [
        { Name: '全部', Id: 0 },
        { Name: '待审核', Id: 1 },
        { Name: '待汇款', Id: 2 },
        { Name: '待资料上传', Id: 3 },
        { Name: '展示中', Id: 4 },
      ],
      orderlist: [],
      tabbarList: [
        {
          name: '首页',
          icon: 'icon2-wobeifen2',
          route: '/m/advertisement/index',
        },
        {
          name: '我的订单',
          icon: 'icon2-wobeifen cur',
          route: '',
        },
      ],
    }
  },
  components: { countDown },
  created() {
    this.getMyOrders(this.StateId)
  },
  methods: {
    //tab切换
    HandleCagetoryBtn(e) {
      let indexs = e.currentTarget.dataset.index
      this.categoryListData.forEach((item, index) => {
        if (index == indexs) {
          item.Selected = true
          this.StateId = item.Id
        } else {
          item.Selected = false
        }
      })
      this.categoryindex = Number(indexs)
      this.loadlist()
    },

    //获取订单列表
    loadlist() {
      this.orderlist = []
      this.finished = false
      this.loading = false
      this.PageIndex = 1
      this.getMyOrders()
    },

    async getMyOrders() {
      if (this.finished || this.Loading) {
        return
      }
      this.Loading = true

      let param = {
        PageIndex: this.PageIndex,
        PageSize: this.PageSize,
        StateId: this.categoryindex,
      }
      let res = await getMyOrder(param)
      this.Loading = false

      if (res.m == 1) {
        let result = res.d

        //如果数据小于一屏显示则直接加载完成
        if (result.length < this.PageSize) {
          this.finished = true
          this.loading = false
        }

        //如果数据在第一页就为0则不用加载，直接结束
        if (result.length == 0 && this.PageIndex == 1) {
          this.loading = false
          return
        }

        //如果数据条数大于0则把数据追加到当前列表里
        if (result.length > 0) {
          this.orderlist = this.orderlist.concat(result)
          this.orderlist.forEach(item => {
            // 1:申请待审核 2:申请驳回 3:订单取消 4:待汇款 5:汇款待审核 6:汇款审核驳回 7:超时未支付 8:放弃汇款 9:待资料上传 10:资料待审核 11:资料审核驳回 12:已到期 13:已下架 14:展示中
            if (item.State == 1 || item.State == 5 || item.State == 10 || item.State == 9) {
              //蓝色
              item.kstypeClass = 'kstype1'
            } else if (item.State == 2 || item.State == 6 || item.State == 11) {
              //驳回 红色
              item.kstypeClass = 'kstype2'
            } else if (item.State == 4 || item.State == 14) {
              //绿色
              item.kstypeClass = 'kstype4'
            } else if (item.State == 3 || item.State == 7 || item.State == 8 || item.State == 12 || item.State == 13) {
              //关闭 灰
              item.kstypeClass = 'kstype3'
            }
          })
        }

        this.PageIndex++
        this.loading = false
      } else {
        this.loading = false
      }
    },
    
    //重新提交
    reSubmit(state,id) {
      if(state==2){
        //申请驳回 跳到 详情页
        this.$router.push({
          path: '/m/advertisement/order/orderDetail',
          query: { OrderId: id },
        })
      }else if (state==6){
        //汇款审核驳回 跳到汇款上传页
        this.$router.push({
          path: '/m/advertisement/order/swiftUpload',
          query: { OrderId: id },
        })
      }else{
        //11 资料审核驳回 跳到资料上传页  
        this.$router.push({
          path: '/m/advertisement/order/dataUpload',
          query: { OrderId: id },
        })
      }
    },

    //跳转到详情页
    linkdetail(b) {
      this.$router.push({
        path: '/m/advertisement/order/orderDetail',
        query: { OrderId: b },
      })
    },
  },
}
</script>

<style lang="scss" scoped>
@import '~@/assets/advertisement/css/variables';
.pg_hd:before {
  height: 80px;
}
.orderlist {
  padding-bottom: 70px;
  .inner {
    position: relative;
    z-index: 1;
    margin-top: -80px;
    padding: 0 16px;
  }

  .category {
    display: flex;
    justify-content: space-between;
    padding: 16px;
    .citem {
      position: relative;
      text-align: center;
      color: #fff;
      &.cur:after {
        content: '';
        position: absolute;
        left: 50%;
        bottom: -6px;
        transform: translate(-50%, 0);
        width: 15px;
        height: 3px;
        background: #ffffff;
        border-radius: 18px;
      }
    }
  }

  .list {
    padding: 5px 0;
    .item {
      background: #fff;
      box-shadow: 0px 0px 10px 0px rgba(204, 204, 204, 0.3);
      border-radius: 8px;
      padding: 0 10px;
      margin-bottom: 10px;
      position: relative;
      .info {
        display: flex;
        align-items: center;
        border-bottom: 1px #f4f4f4 solid;
        padding: 10px 0;
        .pic {
          width: 50px;
          height: 50px;
          border-radius: 8px;
          margin-right: 8px;
        }
        .con {
          .name {
            font-size: 14px;
            color: #333;
            font-weight: 500;
          }
          .price {
            color: $theme-color;
            margin-top: 5px;
          }
          .tag {
            position: absolute;
            right: 0;
            top: 0;
            font-size: 10px;
            padding: 2px 5px;
            text-align: center;
            color: #fff;
            border-radius: 0 6px 0 6px;
            &.tag1 {
              background: #f56c6c;
            }
            &.tag2 {
              background: $theme-color;
            }
          }
        }
      }
      .state {
        display: flex;
        align-items: center;
        justify-content: space-between;
        padding: 10px 0 15px;
        @each $i, $cdcolor in (1, $theme-color), (2, $color_error), (3, $color_999), (4, $color_suc) {
          .kstype#{$i} {
            color: $cdcolor;
          }
        }
        .kind {
          display: flex;
          align-items: center;
          .ksubmit {
            background-image: $bg_blue;
            font-size: 10px;
            color: #fff;
            border-radius: 21px;
            padding: 4px 5px;
            margin-left: 4px;
          }
        }
        .time {
          color: $color_999;
          &.time1 {
            color: $color_suc;
          }
        }
      }
    }
  }
}
//确认提示弹框
.ad_dialog {
  text-align: center;
  .d-txt {
    padding: 50px 0 40px;
    font-size: 16px;
  }
}

::v-deep {
  .van-dialog__confirm {
    color: $theme-color;
  }
}
</style>
