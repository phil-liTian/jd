<template>
  <div>
    <div class="bill-top-gradient"></div>
    <div id="inputbox" class="search-control">
      <div class="search-inner" :class="{ 'search-inner-disabled': searchVal == '' }">
        <div class="search-box">
          <input
            class="input"
            type="text"
            v-model.trim="searchVal"
            placeholder="输入商户名称进行查询"
            @input="handleInput"
            @blur="handleBlur"
            @focus="handleFocus"
          />
          <div class="search-clearbtn" :class="{ 'search-clearbtn--hide': !showClearBtn }" @click="handleClearInput">
            <span class="iconfont icon-clear"></span>
          </div>
        </div>
        <button class="search-btn" @click="handleSearch">搜索</button>
      </div>
    </div>

    <div class="scroll-view-body" @scroll="handleReachBottom" :style="pulldownStyle">
      <div class="shop-list">
        <div class="shop-item" :class="{ active: selectData.shopId === item.shopId }" v-for="(item, index) in list" :key="index" @click="handleClickItem(item)">
          <img class="logo" :src="item.shopLogo" />
          <div class="content">
            <div class="name">{{ item.shopName }}</div>
            <div class="floor">{{ item.shopAddress }}</div>
          </div>
          <span class="iconfont icon-duihao"></span>
        </div>
        <div class="loading-text">
          {{ isOver && !list.length ? '暂无数据' : isOver ? '以上为全部' : loading ? '加载中...' : '' }}
        </div>
      </div>
    </div>

    <div id="btnId" class="fixed-bottom">
      <div class="bill-bottom-btns">
        <button class="bill-bottom-btn font14" :class="{ 'bill-bottom-btn--disabled': selectData.shopId === '' }" @click="handleConfirm">
          确认
        </button>
      </div>
    </div>
  </div>
</template>

<script>
import { getConfigList } from '@/api/bill'

export default {
  data() {
    return {
      searchVal: '',
      searchData: '',
      showClearBtn: false,
      pulldownStyle: '',
      list: [],
      selectData: {
        id: 0,
        shopId: '',
        shopName: '',
      },
      queryData: {},
      loading: false,
      isOver: false,
      pageIndex: 1,
      pageSize: 10,
      haveSetConfig: false,
    }
  },
  created() {
    const { mallId, haveSetConfig } = this.$route.query
    this.queryData.mallId = mallId
    this.haveSetConfig = haveSetConfig == 'true'
    this.$nextTick(() => {
      this.getPullDownStyle()
    })
    this.getList()
  },
  methods: {
    handleReachBottom(event) {
      const { scrollTop, clientHeight, scrollHeight } = event.target
      if (scrollTop + clientHeight >= scrollHeight) {
        this.getList(false)
      }
    },
    handleSearch() {
      if (this.searchVal !== '') {
        this.searchData = this.searchVal
      }
      this.getList()
    },
    handleInput(e) {
      if (e.target.value === '') {
        this.showClearBtn = false
      } else {
        this.showClearBtn = true
      }
    },
    handleBlur() {
      if (this.searchVal === '') {
        this.showClearBtn = false
      }
    },
    handleFocus() {
      if (this.searchVal !== '') {
        this.showClearBtn = true
      }
    },
    handleClearInput() {
      this.searchVal = ''
      this.searchData = ''
      this.showClearBtn = false
      this.getList()
    },
    async getPullDownStyle() {
      const res = await this.$common.querySelector('#inputbox')
      const res1 = await this.$common.querySelector('#btnId')
      this.pulldownStyle = `max-height:${window.innerHeight - res.height - res1.height - 10}px;`
    },
    async getList(first = true) {
      if (first) {
        this.isOver = false
        this.pageIndex = 1
        this.list = []
      }
      if (this.loading || this.isOver) return
      this.loading = true

      const res = await await getConfigList({
        mallId: this.queryData.mallId,
        pageIndex: this.pageIndex,
        pageSize: this.pageSize,
        shopName: this.searchVal,
        billCheckStatus: 1,
        openAIIdentify: true,
      })
      if (res.m === 1 && res?.d?.bizCode === 1 && res?.d?.data?.data) {
        const result = res.d.data.data
        result.forEach(item => {
          item.shopLogo = this.$common.getShopLogoImage(item.shopLogo, 100, 100, 1, 100)
          if (item.shopFloorList) {
            item.shopAddress = item.shopFloorList.map(item => `${item.floorName} ${item.doorNo}`).join(';')
          } else {
            item.shopAddress = ''
          }
        })
        this.list = first ? result : this.list.concat(result)
        if (result.length < this.pageSize) {
          this.isOver = true
        } else {
          this.pageIndex++
        }
      }
      this.loading = false
    },
    handleConfirm() {
      if (!this.selectData.shopId) return
      this.$common.setLocalData('billSelectShopData', JSON.stringify(this.selectData))
      this.$common.goBack()
    },
    handleClickItem({ id, shopId, shopName }) {
      this.selectData = {
        id,
        shopId,
        shopName,
        haveSetConfig: this.haveSetConfig,
      }
    },
  },
}
</script>

<style lang="scss" scoped>
:deep(.app_bg) {
  background: #f4f4f4;
}

.bill-top-gradient {
  position: fixed;
  left: 0;
  top: 0;
  width: 100%;
  height: 100px;
  background: $bg_blue;
}

.scroll-view-body {
  overflow-y: auto;
  -webkit-overflow-scrolling: touch;
}

.search-control {
  position: relative;
  padding: 12px 16px;
  .search-inner {
    display: flex;
    align-items: center;
    border-radius: 18px;
    padding: 2px 3px;
    background: #fff;
    border: 1px solid transparent;
    .search-box {
      flex: 1;
      display: flex;
      align-items: center;
      .input {
        flex: 1;
        font-size: 13px;
        padding: 0 6px;
        border: none;
      }
      .search-clearbtn {
        padding: 2px 6px 2px 4px;
        &--hide {
          visibility: hidden;
        }
        .iconfont {
          font-size: 18px;
          color: rgba(#000, 0.2);
        }
      }
    }
    .search-btn {
      border-radius: 18px;
      width: 55px;
      height: 27px;
      line-height: 27px;
      text-align: center;
      font-size: 12px;
      color: #fff;
      background: $bg_blue;
    }
    &-disabled {
      .search-btn {
        background: #d8d8d8;
      }
    }
  }
}

.shop-list {
  position: relative;
  margin: 0 16px;
  background: #ffffff;
  box-shadow: 0px 0px 10px 0px rgba(204, 204, 204, 0.3);
  border-radius: 8px;
  .shop-item {
    display: flex;
    align-items: center;
    padding: 12px 0;
    margin: 0 12px;
    & + .shop-item {
      border-top: 1px solid #f4f4f4;
    }
    &.active {
      .iconfont {
        visibility: visible;
      }
    }
    .logo {
      width: 50px;
      height: 50px;
      margin-right: 12px;
      border-radius: 4px;
    }
    .content {
      flex: 1;
      min-width: 0;
      .name {
        font-size: 16px;
        color: #333333;
        font-weight: 500;
      }
      .floor {
        font-size: 12px;
        color: #999999;
        margin-top: 5px;
      }
    }
    .iconfont {
      font-size: 20px;
      color: #1aacff;
      visibility: hidden;
    }
  }
}
</style>
