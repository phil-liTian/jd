<template>
  <div class="config pg_hd">
    <div class="inner">
      <Tabs v-model="active" @click="handleTabs">
        <Tab :title="`个人常用(${pageObj.totalCount})`" name="per"></Tab>
        <Tab :title="`企业常用(${pageObj.totalCompanycount})`" name="qiye"></Tab>
      </Tabs>
    </div>
    <template v-if="pageObj.isEitor && active === 'per'">
      <draggable v-model="list" @end="handleDragble" handle=".rigicon">
        <div class="list" v-for="(item, index) in list" :key="index">
          <div v-if="pageObj.isEitor" class="lefticon iconfont icon-a-bianzu2" @click.stop="handleBnts('delete', item.id)"></div>
          <div class="list_item" :style="pageObj.isEitor ? '' : 'width:100%;'">
            <div class="list_item_con">{{ item.content }}</div>
            <div v-if="active === 'per'" class="iconfont icon-xiugai1" @click.stop="handleBnts('eidtorItem', item.id)"></div>
          </div>
          <div v-if="pageObj.isEitor && list.length > 1 && !isComponent" class="rigicon iconfont icon-jiangxu"></div>
        </div>
      </draggable>
    </template>
    <template v-else>
      <div v-if="list.length" class="list" v-for="(item, index) in list" :key="index">
        <template v-if="active === 'qiye'">
          <div :class="['list_item', componentSelectId == item.id && isComponent ? 'selectActive' : '']" style="width:100%;" @click="selectItem(item)">
            <div class="list_item_con">{{ item.content }}</div>
          </div>
        </template>
        <!-- 个人配置 -->
        <template v-else>
          <template v-if="!pageObj.isEitor">
            <div v-if="pageObj.isEitor" class="lefticon iconfont icon-a-bianzu2" @click="handleBnts('delete', item.id)"></div>
            <div
              :class="['list_item', componentSelectId == item.id && isComponent ? 'selectActive' : '']"
              :style="pageObj.isEitor ? '' : 'width:100%;'"
              @click="selectItem(item)"
            >
              <div class="list_item_con">{{ item.content }}</div>
              <div v-if="active === 'per' && !isComponent" class="iconfont icon-xiugai1" @click="handleBnts('eidtorItem', item.id)"></div>
            </div>
            <!-- <div v-if="pageObj.isEitor && list.length > 1" class="rigicon iconfont icon-jiangxu"></div> -->
          </template>
        </template>
      </div>
    </template>
    <div class="loading-text">
      {{ pageObj.isOver && !list.length ? "暂无数据" : pageObj.isOver ? "以上为全部" : pageObj.loading ? "加载中..." : "" }}
    </div>
    <!-- <div v-if="pageObj.showPage && list.length < 1" class="no-data-con">
      <div class="nodatapage">
        <div class="nodata">
          <i class="noneicon"></i>
          <div class="tipword">空空如也哦...</div>
        </div>
      </div>
    </div> -->
    <div class="bill-bottom-btns" v-if="active === 'per' && !isComponent">
      <template v-if="!pageObj.isEitor">
        <div class="bill-bottom-btn bill-bottom-btn--default" style="margin-right: 10px;" @click="handleBnts('eidtorPage', 0)">
          编辑
        </div>
        <div :class="['bill-bottom-btn', 'bill-bottom-btn--plain2', { 'bill-bottom-btn--disabled': pageObj.totalCount >= 20 }]" @click="handleBnts('add', 0)">
          +新增
        </div>
      </template>
      <div v-if="pageObj.isEitor" class="bill-bottom-btn bill-bottom-btn--plain2" @click="handleBnts('quit', 0)">
        退出编辑
      </div>
    </div>
    <div class="bill-bottom-btns" v-if="isComponent">
      <div class="bill-bottom-btn bill-bottom-btn--plain2" @click="selectBtn()">
        确认
      </div>
    </div>
    <div class="loading-container" v-if="isLoading">
      <Loading size="24px" color="#0094ff" vertical>加载中...</Loading>
    </div>
  </div>
</template>
<script>
import draggable from "vuedraggable"
import { Tab, Tabs, Toast, Loading } from "vant"
import { getAssistantConfigListAPI, getCompanyAssistantConfigListAPI, deleteKFQuickReplyAPI, uploadQuickReplySortAPI } from "@/api/assistant"
export default {
  props: {
    isComponent: {
      type: Boolean,
      default: false,
    },
  },
  data() {
    return {
      isLoading: false,
      active: "per",
      list: [],
      kfId: 36,
      mid: "",
      pageObj: {
        showPage: false,
        loading: false,
        isOver: false,
        num: 1,
        size: 20,
        lastId: 0,
        totalCount: 0,
        totalCompanycount: 0,
        isEitor: false,
      },
      componentSelectId: -1,
    }
  },
  mounted() {
    this.$nextTick(() => {
      window.addEventListener("scroll", this.handleScroll)
    })
  },
  beforeDestroy() {
    window.removeEventListener("scroll", this.handleScroll)
  },
  components: { Tab, Tabs, draggable, Loading },
  created() {
    this.mid = +this.$route.query.mallId
    this.kfId = +this.$route.query.kfId
    this.getList()
    this.getCompanyCount()
  },
  mounted() {},
  methods: {
    selectItem(item) {
      this.componentSelectId = item.id
      this.componentSelectItem = item
    },
    selectBtn() {
      if (this.componentSelectId === -1) {
        Toast.fail("请选择")
      } else {
        this.componentSelectId = -1
        this.$emit("selectClick", this.componentSelectItem)
      }
    },
    async handleDragble(e) {
      this.isLoading = true
      console.log(e, this.list)
      const listA = this.list.map((item, index) => {
        return { id: item.id, sortNumber: index + 1 }
      })
      const res = await uploadQuickReplySortAPI({ kfId: this.kfId, mallId: this.mid, kfQuickReplySortDTOList: listA })
      if (res?.d?.bizCode === 1) {
        Toast.success("修改成功")
      } else {
        Toast.fail(res?.d?.msg || "修改失败，请重试")
      }
      this.isLoading = false
    },
    handleScroll() {
      this.$common.scrollToBottom(() => {
        this.getList(false)
      })
    },
    handleTabs(e) {
      this.getList()
    },
    async getCompanyCount() {
      let postdata = {
        lastId: this.pageObj.lastId,
        mallId: this.mid,
        pageIndex: this.pageObj.num,
        pageSize: this.pageObj.size,
        prePageIndex: 0,
      }
      let res = await getCompanyAssistantConfigListAPI(postdata)
      if (res?.d?.bizCode === 1) {
        this.pageObj.totalCompanycount = res.d?.data.totalCount
      }
    },
    async getList(first = true) {
      this.pageObj.isLoading = true
      if (first) {
        this.pageObj.isOver = false
        this.pageObj.num = 1
        this.list = []
        // if (this.active === "qiye") {
        //   this.pageObj.totalCompanycount = 0
        // } else {
        //   this.pageObj.totalCount = 0
        // }
        window.scrollTo({
          top: 0,
        })
      }
      if (this.pageObj.loading || this.pageObj.isOver) return
      this.loading = true
      let postdata = {
        kfId: this.kfId,
        lastId: this.pageObj.lastId,
        mallId: this.mid,
        pageIndex: this.pageObj.num,
        pageSize: this.pageObj.size,
        prePageIndex: 0,
      }
      let res = await getAssistantConfigListAPI(postdata)
      if (this.active === "qiye") {
        postdata = {
          lastId: this.pageObj.lastId,
          mallId: this.mid,
          pageIndex: this.pageObj.num,
          pageSize: this.pageObj.size,
          prePageIndex: 0,
        }
        res = await getCompanyAssistantConfigListAPI(postdata)
      }
      if (res?.d?.bizCode === 1 && res?.d?.data?.data) {
        let result = res?.d?.data
        this.pageObj.num += 1
        if (this.active === "qiye") {
          this.pageObj.totalCompanycount = result.totalCount
        } else {
          this.pageObj.totalCount = result.totalCount
        }
        result.data.forEach(item => {
          this.pageObj.lastId = item.id
        })
        this.list = first ? result.data : this.list.concat(result.data)
        if (result.data.length < this.pageObj.size) {
          this.pageObj.isOver = true
        } else {
          this.pageObj.num++
        }
      } else {
        if (this.pageObj.num === 1) {
          this.pageObj.isOver = true
        }
      }
      this.pageObj.loading = false
    },
    async handleBnts(type, id) {
      if (type === "add") {
        //新增
        this.$common.goRoutePage({
          url: "/m/assistant/quickReplayEidtor",
          query: { mallId: this.mid, kfId: this.kfId },
        })
      } else if (type === "eidtorPage") {
        //编辑页面
        this.pageObj.isEitor = true
      } else if (type === "quit") {
        //推出编辑
        this.pageObj.isEitor = false
      } else if (type === "delete") {
        //删除某个会话
        const res = await deleteKFQuickReplyAPI({ kfQRId: id, kfId: this.kfId, mallId: this.mid })
        if (res?.d?.bizCode === 1) {
          Toast("删除成功")
          // this.pageObj.isEitor = false
          this.getList()
        } else {
          Toast(res?.d?.msg || "删除失败")
        }
      } else if (type === "eidtorItem") {
        this.$common.goRoutePage({
          url: "/m/assistant/quickReplayEidtor",
          query: { mallId: this.mid, kfId: this.kfId, id },
        })
      }
    },
  },
}
</script>
<style lang="scss" scoped>
@import "~@/assets/advertisement/css/variables";
.inner {
  position: relative;
  z-index: 1;
  background: none;
  margin-top: -45px;
}
.bill-bottom-btns {
  position: fixed;
  bottom: 0;
  left: 0;
  width: 100%;
}
.list {
  margin: 10px 16px;
  display: flex;
  align-items: center;
  justify-content: center;
  .lefticon {
    color: #f56c6c;
    margin-right: 9px;
  }
  .list_item {
    background: #fff;
    box-shadow: 0px 0px 20px 0px rgba(204, 204, 204, 0.3);
    border-radius: 8px;
    padding: 12px 12px 16px;
    display: flex;
    align-items: center;
    height: 68px;
    min-width: 80%;
    justify-content: space-between;
    &.selectActive {
      background: #f5f5f5;
    }
    &_con {
      font-size: 14px;
      color: #333;
      width: 90%;
      @include ellipsis(2);
    }
    .iconfont2 {
      color: #333;
      font-size: 20px;
    }
  }
  .rigicon {
    margin-left: 9px;
  }
}

::v-deep .van-tab,
::v-deep .van-tabs__nav {
  color: #fff;
  font-weight: 600;
  background: none;
}
::v-deep .van-tabs__line {
  background-color: #fff;
  border-radius: 2px;
  height: 4px;
}
.loading-container {
  position: fixed;
  top: 0;
  right: 0;
  bottom: 0;
  left: 0;
  display: flex;
  align-items: center;
  justify-content: center;
  background-color: rgba(0, 0, 0, 0.4);
  z-index: 9999; /* 确保加载层在最上面 */
}
</style>
