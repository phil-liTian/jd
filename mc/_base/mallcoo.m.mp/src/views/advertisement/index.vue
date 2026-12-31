<template>
  <div class="adverindex pg_hd">
    <div class="inner">
      <!--tab切换-->
      <div class="top mart10">
        <div class="switch_box">
          <div class="switch_btn switch_btn_left" :class="{ switch_btn_cur: !btnTypeCur }" @click="HandAdTypeClick(1)">广告位</div>
          <div class="switch_btn switch_btn_right" :class="{ switch_btn_cur: btnTypeCur }" @click="HandAdTypeClick(2)">活动场地</div>
        </div>
      </div>

      <!--筛选条件-->
      <div class="category">
        <div
          class="citem dis_flex"
          :class="{ cur: item.Selected }"
          @click="HandleCagetoryBtn"
          :data-index="categoryindex"
          v-for="(item, categoryindex) in categoryListData"
          :key="categoryindex"
        >
          <div class="category_btn">{{ item.Name }}</div>
          <div :class="item.icon"></div>
        </div>
      </div>

      <!--列表-->

      <template v-if="adList.length > 0">
        <van-list v-model="loading" :finished="finished" finished-text="到底了" @load="getListData">
          <div class="list">
            <router-link class="item" v-for="(item, index) in adList" :key="index" :to="{ path: '/m/advertisement/details', query: { id: item.Id } }">
              <img class="img" :src="item.Photo" alt="" />
              <div class="title">{{ item.Title }}</div>
              <div class="price">{{ item.SubTitle }}</div>
            </router-link>
          </div>
        </van-list>
      </template>

      <template v-else>
        <div class="nodatapage">
          <div class="nodata">
            <i class="noneicon"></i>
            <div class="tipword">空空如也哦...</div>
          </div>
        </div>
      </template>
    </div>
    <div class="fixed_b_menu dis_spaceevenly" v-if="adList.length > 0">
      <div class="box_flex fb-menu-item" v-for="(item, indexs) in tabbarList" :key="indexs">
        <router-link :to="{ path: item.route, query: { id: item.id } }">
          <div class="iconfont2 " :class="item.icon"></div>
          <div :class="{ cur: indexs === 0 }" class="tit">{{ item.name }}</div>
        </router-link>
      </div>
    </div>

    <Dialog :isShow="showDialog" :dialogContent="dialogContent" @cancle="HandleDialogCancel" @confirm="HandleDialogConfirm">
      <div class="category-box">
        <div v-for="(items, indexs) in listData" class="tag" :class="{ tag__cur: items.selected }" :key="indexs" @click="selectTag(indexs)">
          {{ items.Name }}
        </div>
      </div>
    </Dialog>
  </div>
</template>

<script>
import common from '@/utils/common'
import common_ad from '@/utils/common_ad'
import { getAdList, getAdCagegory } from '@/api/advertisement'
import Dialog from '@/components/Advertisement/Dialog'

export default {
  name: 'Management',
  components: {
    Dialog: Dialog,
  },
  data() {
    Dialog
    return {
      adList: [],
      categoryData: {},
      btnTypeCur: true,
      btnType: 1,
      tabbarList: [
        {
          name: '首页',
          icon: 'icon2-wobeifen2 cur',
          route: '',
        },
        {
          name: '我的订单',
          icon: 'icon2-wobeifen',
          route: '/m/advertisement/order/myOrder',
        },
      ],
      dialogContent: {
        title: '分类筛选',
        subTit: '',
        showCancel: true,
        comfirmText: '确定',
      },
      categoryListData: [
        { Name: '推荐', icon: '', Selected: true },
        { Name: '销量', icon: '', Selected: false },
        { Name: '价格', icon: 'triangle-bottom', Selected: false },
        { Name: '全部分类', icon: 'iconfont2 icon2-shaixuan', Selected: false },
      ],
      listData: [],
      finished: false,
      loading: false,
      PageIndex: 1,
      PageSize: 10,
      showDialog: false,
      SortType: 1, // 1推荐 2 销量
      priceSort: 1, //1 升序 2 降序
      categoryID: '', //分类id
    }
  },
  created() {
    this.getListData()
    this.getCategoryData()
  },
  destroyed() {
    window.removeEventListener('scroll', this.onReachBottom)
  },
  mounted() {
    window.addEventListener('scroll', this.onReachBottom, false)
  },
  methods: {
    selectTag(e) {
      this.listData.forEach((item, index) => {
        if (index == e) {
          item.selected = true
          this.categoryID = item.Id
          this.categoryListData[3].Name = item.Name
        } else {
          item.selected = false
        }
      })
    },
    HandAdTypeClick(e) {
      this.btnType = e
      this.btnTypeCur = !this.btnTypeCur
      this.loadlist()
    },
    loadlist() {
      this.PageIndex = 1
      this.adList = []
      this.finished = false
      this.loading = false
      this.getListData()
    },
    HandleDialogCancel() {
      this.showDialog = false
    },
    HandleDialogConfirm() {
      this.showDialog = false
      this.loadlist()
    },
    HandleCagetoryBtn(e) {
      let indexs = parseInt(e.currentTarget.dataset.index)
      this.categoryListData.forEach((item, index) => {
        if (index == indexs) {
          item.Selected = true
        } else {
          item.Selected = false
        }
        if (indexs == 2) {
          if (index == 2) {
            if (item.icon == 'triangle-top') {
              item.icon = 'triangle-bottom'
              this.priceSort = 2
            } else {
              item.icon = 'triangle-top'
              this.priceSort = 1
            }
          }
        } else if (indexs == 3) {
          this.showDialog = true
        } else {
          this.SortType = indexs + 1
        }
      })
      if (indexs != 3) {
        this.loadlist()
      }
    },
    async getListData() {
      if (this.finished || this.Loading) {
        return
      }
      this.Loading = true

      let res = await getAdList({
        AdType: this.btnType,
        PageIndex: this.PageIndex,
        PageSize: this.PageSize,
        SortType: this.SortType,
        PriceSort: this.priceSort,
        CategoryId: this.categoryID,
      })
      this.Loading = false
      if (res?.m == 1) {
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
        if (result.length > 0) {
          this.adList = this.adList.concat(result)
        }
        this.PageIndex++
        this.loading = false
      } else {
        this.loading = false
      }
    },
    async getCategoryData() {
      let res = await getAdCagegory({
        AdType: this.btnType,
      })
      if (res?.m == 1) {
        let result = res.d
        this.listData = [{ Name: '全部分类', Id: '', selected: true }]
        this.listData.push(...result)
      }
    },
  },
}
</script>

<style lang="scss" scoped>
@import '~@/assets/advertisement/css/variables';
.pg_hd {
  &:before {
    height: 130px;
  }
}

.adverindex {
  padding-bottom: 70px;
  .inner {
    position: relative;
    z-index: 1;
    margin-top: -120px;
    .top {
      width: 100%;
      display: flex;
      justify-content: center;
      .switch_box {
        display: flex;
        font-size: 14px;
        .switch_btn {
          width: 80px;
          height: 30px;
          border: 1px solid #ffffff;
          z-index: 2;
          display: flex;
          justify-content: center;
          align-items: center;
          background: $bg_white;
          color: $theme-color;
          font-weight: $font-weight-bold;
          &_right {
            border-radius: 0 35px 35px 0;
          }
          &_left {
            border-radius: 35px 0 0 35px;
          }
          &_cur {
            background: $bg_blue;
            color: $bg_white;
          }
        }
      }
    }
    .category {
      display: flex;
      justify-content: space-between;
      padding: 16px;
      &_flex {
        display: flex;
        flex-direction: column;
        z-index: 2;
        align-items: center;
      }
      .citem {
        position: relative;
        text-align: center;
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
      &_btn {
        font-size: 14px;
        color: #ffffff;
        font-weight: 500;
      }
      .iconfont2 {
        font-size: 12px;
        color: $bg_white;
        font-weight: 500;
        margin: 4px 0 0 5px;
      }
      [class^='triangle'] {
        border-style: solid;
        border-width: 6px 5px;
        vertical-align: top;
        position: absolute;

        right: -15px;
      }
      .triangle-top {
        top: 0;
        border-color: transparent transparent #fff transparent;
      }
      .triangle-bottom {
        top: 6px;
        border-color: #fff transparent transparent transparent;
      }
    }
    .nodatapage {
      background: #fff;
      padding: 0 16px;
      flex-wrap: wrap;
      display: flex;
      justify-content: center;
      width: 100%;
    }

    .list {
      padding: 0 16px;
      flex-wrap: wrap;
      display: flex;
      justify-content: space-between;
      .item {
        width: calc(100% / 2 - 7px);
        background: #ffffff;
        box-shadow: 0px 0px 10px 0px rgba(204, 204, 204, 0.3);
        border-radius: 8px;
        padding: 12px;
        margin: 0 13px 10px 0;
        &:nth-child(2n) {
          margin-right: 0;
        }
        z-index: 2;
        .img {
          width: 100%;
          height: calc(100% - 69px);
        }
        .title {
          font-size: 14px;
          color: $color_666;
          font-weight: 400;
          @include ellipsis(2);
          height: 33px;
          margin: 10px 0;
        }
        .price {
          font-size: 12px;
          color: $theme_color;
          line-height: 16px;
          font-weight: 400;
        }
      }
    }
  }
}

.category-box {
  margin-top: 20px;
  height: 280px;
  overflow: scroll;
  .tag {
    display: inline-block;
    font-size: 14px;
    color: #606266;
    background: rgba(96, 98, 102, 0.1);
    text-align: center;
    border-radius: 4px;
    margin-bottom: 10px;
    margin-right: 10px;
    padding: 11px 0px;
    width: calc((100% - 20px) / 3);
    &:nth-child(3n) {
      margin-right: 0;
    }
    &__cur {
      color: #fff;
      background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
    }
  }
}
</style>
