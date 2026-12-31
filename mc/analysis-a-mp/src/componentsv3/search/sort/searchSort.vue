<template>
  <!--  排序  -->
  <div class="searchItem search-sort">
    <div class="search-title">
      <h3>排序</h3>
      <i v-if="paging && paging.orders && paging.orders.length" class="highcolor1 curpointer iconfont iconshezhi" @click="handleSet" />
    </div>
    <div v-if="paging && paging.orders && paging.orders.length" class="searchItem-data" @click="handleSet">
      <div class="data-list">
        <div v-for="(order, index) in paging.orders" :key="index" class="list-item">
          <template v-if="order.usage === 'Measure' && measuresList && measuresList.length">
            <i
              class="item-icon highcolor1 iconfont"
              :class="sortTypeIconDicts[measuresList[order.index].dataType + '_' + order.direction] || 'icon-number-' + order.direction"
            />
            <span
              class="item-name wordellipsis"
              :style="{
                'max-width': `calc(100% - ${
                  measuresList[order.index].operateObj.aggname && measuresList[order.index].operateObj.aggname.includes('(')
                    ? (measuresList[order.index].operateObj.aggname.length - 2) * 12 + 34
                    : measuresList[order.index].operateObj.aggname.length * 12 + 16
                }px`,
              }"
              >{{ measuresList[order.index].name }}</span
            >
            <span v-if="measuresList[order.index].operateObj.aggname" class="item-sub">{{ measuresList[order.index].operateObj.aggname }}</span>
          </template>
          <template v-if="order.usage === 'Group' && groupsList && groupsList.length">
            <i
              class="item-icon highcolor1 iconfont"
              :class="sortTypeIconDicts[groupsList[order.index].dataType + '_' + order.direction] || 'icon-number-' + order.direction"
            />
            <span class="item-name wordellipsis">{{ groupsList[order.index].name }}</span>
            <span class="item-sub" v-if="groupsList[order.index].operateObj.aggname">{{ groupsList[order.index].operateObj.aggname }}</span>
          </template>
        </div>
      </div>
      <div v-if="paging.mode" class="data-top mg-t-20">
        <span class="top-label">{{ topDicts.find(item => item.value === paging.mode).label }}</span>
        <span v-if="paging.mode === 'TOP'" class="wordellipsis">{{ paging.top }}</span>
        <span v-if="paging.mode === 'TOP_RANGE'" class="wordellipsis">{{ paging.value[0] }} ~ {{ paging.value[1] }}</span>
        <span v-if="paging.mode === 'PERCENT'" class="wordellipsis">{{ paging.value[0] }}%</span>
        <span v-if="paging.mode === 'PERCENT_RANGE'" class="wordellipsis">{{ paging.value[0] }}% ~ {{ paging.value[1] }}%</span>
      </div>
    </div>
    <div v-else class="searchItem-nodata" @click="handleSet">
      <i class="iconfont iconshezhi1"></i>
      <span>设置排序</span>
    </div>

    <!-- 排序弹窗 -->
    <sortDialog ref="sortDialogRef" :measuresList="measuresList" :groupsList="groupsList" @ok="handleOk" />
  </div>
</template>

<script>
import { mapState } from 'vuex'
import sortDialog from './sortDialog.vue'
import datajs from '@/jsondatas/staticdata.js'

export default {
  components: {
    sortDialog,
  },
  props: {
    // 已选指标列表
    measuresList: {
      type: Array,
      required: true,
    },
    // 已选分组列表
    groupsList: {
      type: Array,
      required: true,
    },
    // 排序规则
    proppaging: {
      required: true,
    },
  },
  data() {
    return {
      sortTypeIconDicts: datajs.sortTypeIconDicts,
      topDicts: datajs.topDicts,
      paging: {
        mode: null,
        top: undefined,
        value: [],
        orders: [],
      },
    }
  },
  computed: {
    ...mapState({}),
  },
  watch: {
    proppaging: {
      handler(val) {
        if (val) {
          this.paging = val
        }
      },
      immediate: true,
      deep: true,
    },
    // 指标 分组改动时
    measuresList: {
      handler(val) {
        if (val) {
          this.measureGroupChange()
        }
      },
      immediate: true,
      deep: true,
    }, // 指标 分组改动时
    groupsList: {
      handler(val) {
        if (val) {
          this.measureGroupChange()
        }
      },
      immediate: true,
      deep: true,
    },
  },
  async created() {
    if (this.proppaging) {
      this.initpaging()
    }
  },
  methods: {
    initpaging() {},
    // 设置排序
    handleSet() {
      const paging = JSON.parse(JSON.stringify(this.paging))
      paging.orders = paging.orders.map(item => {
        let dataType = ''
        if (item.usage === 'Measure') {
          dataType = this.measuresList[item.index].dataType
        } else {
          dataType = this.groupsList[item.index].dataType
        }
        item.alias = `${item.usage}_${item.index}_${dataType}`
        item.key = item.alias
        return item
      })
      console.log(paging)
      this.$refs.sortDialogRef.paging = paging
      this.$refs.sortDialogRef.handleOpen()
    },
    // 排序弹窗选择完回调
    handleOk(data) {
      this.paging = data
    },
    measureGroupChange() {
      // paging 的index 要根据 指标 分组动态改动
      const measureCodes = this.measuresList.map(x => x.code)
      const groupsCodes = this.groupsList.map(x => x.code)
      this.paging.orders = this.paging.orders.filter(x => {
        if (x.usage == 'Measure') {
          return measureCodes.includes(x.code)
        }
        if (x.usage == 'Group') {
          return groupsCodes.includes(x.code)
        }
      })
      this.paging.orders.forEach(x => {
        if (x.usage == 'Measure') {
          const findidx = this.measuresList.findIndex(m => m.code == x.code)
          if (findidx !== x.index) {
            x.index = findidx
          }
        }
        if (x.usage == 'Group') {
          const findidx = this.groupsList.findIndex(m => m.code == x.code)
          if (findidx !== x.index) {
            x.index = findidx
          }
        }
      })
      this.$emit('ordersChange', this.paging.orders)
    },

    // 导出参数
    exportParam() {
      return this.paging.orders.length ? _.cloneDeep(this.paging) : null
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.searchItem-data {
  padding: 10px 0 10px 0;
  .data-list {
    .list-item {
      display: flex;
      align-items: center;
      font-size: 14px;
      margin-bottom: 12px;
      &:last-child {
        margin-bottom: 0;
      }
      .item-icon {
        flex: none;
        margin-right: 6px;
        font-size: 12px;
      }
      .item-name {
        flex: none;
      }
      .item-sub {
        flex: 1;
        margin-left: 2px;
        color: #aaaaaa;
        white-space: nowrap;
      }
    }
  }
  .data-top {
    display: flex;
    align-items: center;
    color: #666;
    margin-left: 20px;
    .top-label {
      flex: none;
      margin-right: 5px;
    }
  }
}
</style>
