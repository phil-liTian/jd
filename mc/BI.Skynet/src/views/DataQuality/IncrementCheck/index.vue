<template>
  <div class="pageitem">
    <div class="page-top dis_flex">
      <h2 v-text="querytype == 1 ? '增量数据比对' : '全量数据巡检'"></h2>
    </div>
    <div class="page-main">
      <!-- <div class="page-set">
        <el-tooltip class="box-item" effect="dark" content="立即巡检" placement="bottom-end">
          <el-icon><VideoPlay @click="patrol" /></el-icon>
        </el-tooltip>
        <el-tooltip class="box-item" effect="dark" content="巡检机制设置" placement="bottom-end">
          <el-icon><Setting  @click="patrolSet" /></el-icon>
        </el-tooltip>
      </div> -->
      <div class="page-content">
        <!-- <div class="categories" v-if="categories">
          <el-tabs v-model="criteria.category" @tab-click="onTabChanged">
            <el-tab-pane
              v-for="category in categories"
              :key="category.code"
              :name="category.code"
              :label="category.name"
            >
              <template #table>{{ category.name }}</template>
            </el-tab-pane>
          </el-tabs>
        </div> -->

        <div class="conditions dis_flex">
          <div class="condition date-range">
            <span v-text="querytype == 1 ? '比对时间：' : '巡检时间：'"></span>
            <el-date-picker
              type="daterange"
              align="right"
              format="YYYY-MM-DD"
              :editable="false"
              value-format="YYYY-MM-DD"
              end-placeholder="结束时间"
              start-placeholder="开始时间"
              v-model="criteria.dateRange"
              @change="onCriteriaChanged()"></el-date-picker>
          </div>
          <div class="condition condition-event">
            <span>组合事件：</span>
            <el-select
              v-model="criteria.condEventId"
              filterable
              :filter-method="(val) => filtermethod(val, 'condEvent')"
              placeholder="组合事件"
              @change="condEvenChanged">
              <el-option v-for="item in showCondEvents" :key="item.id" :value="item.id" :label="item.name">
                <span v-if="item.id > 0">{{ item.id }}({{ item.name }})</span>
              </el-option>
            </el-select>
          </div>
          <div class="condition base-event">
            <span>基础事件：</span>
            <el-select
              v-model="criteria.baseEventId"
              filterable
              :filter-method="(val) => filtermethod(val, 'baseEvent')"
              placeholder="基础事件"
              @change="baseEventChanged">
              <el-option v-for="item in showBaseEvents" :key="item.id" :value="item.id" :label="item.name">
                <span v-if="item.id > 0">{{ item.id }}({{ item.name }})</span>
              </el-option>
            </el-select>
          </div>
          <div class="condition validation">
            <span v-text="querytype == 1 ? '比对结果：' : '巡检结果：'"></span>
            <el-select v-model="criteria.validation" placeholder="数据是否一致" @change="onCriteriaChanged()">
              <el-option v-for="item in validations" :key="item.value" :value="item.value" :label="item.name"> </el-option>
            </el-select>
          </div>
        </div>
        <Table
          :key="tablekey"
          v-if="tablekey > 0 && ishowtable"
          :TableData="originData"
          :Paging="paging"
          :BaseEvents="baseEvents"
          :EventRelations="eventRelations"
          @tableChange="tableChange" />
      </div>
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, onMounted, ref, reactive, computed, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useStore } from 'vuex'
import _ from 'lodash'
import Table from './Table.vue'
import { getIncrementCheckList, getBaseEventItems, getCondEventItems, getCondBaseEventRelations } from '@/api/dataQuality'

// TODO: main.ts
import dayjs from 'dayjs'
import WeekDay from 'dayjs/plugin/weekday'
dayjs.extend(WeekDay)
dayjs.locale('zh-cn')

export default defineComponent({
  name: 'IncrementCheck',
  components: { Table },
  setup() {
    // 初始化 定义初始参数 获取基础数据
    const route = useRoute()
    const router = useRouter()
    const store = useStore()
    let querytype = ref(1)

    const initpath = async () => {
      // 初始如果没有 query 参数 添加默认参数
      const pathCode: any = route.meta.code || ''
      if (['increment_check', 'total_check'].includes(pathCode) && (!route.query.type || !route.query.category)) {
        const type = route.meta.code == 'increment_check' ? 1 : 2
        querytype.value = type
        router.push({ path: route.path, query: { type, category: 'mp' } })
        setTimeout(() => {
          initGetList()
        })
      } else if (['increment_check', 'total_check'].includes(pathCode)) {
        const type = route.meta.code == 'increment_check' ? 1 : 2
        querytype.value = type
        setTimeout(() => {
          initGetList()
        })
      }
    }
    initpath()
    let categories = [
      { code: 'mp', name: 'MP数据' },
      { code: 'api', name: 'API数据' },
      { code: 'excel', name: 'Excel数据' },
      { code: 'group', name: '集团数据' },
      { code: 'kudu', name: '实时数据' },
    ]
    let validations = [
      { value: -1, name: '全部' },
      { value: true, name: '数据一致' },
      { value: false, name: '数据不一致' },
    ]
    let criteria = reactive({
      category: 'mp',
      dateRange: [],
      condEventId: -1,
      baseEventId: -1,
      validation: -1,
    })

    let condEvents = ref([{}])
    let showCondEvents = ref([{}])
    let baseEvents = ref([{}])
    let showBaseEvents = ref([{}])
    let eventRelations = ref([{}])
    condEvents.value = []
    showCondEvents.value = []
    baseEvents.value = []
    showBaseEvents.value = []
    eventRelations.value = []

    const initEvents = () => {
      let baseEventItems: any = store.state.baseEvent
      let condEventItems: any = store.state.condEvent
      let condBaseEventRelations: any = store.state.eventRelations

      condEvents.value = condEventItems.map((x: any) => {
        return { id: x.id, name: x.desc }
      })
      baseEvents.value = baseEventItems.map((x: any) => {
        return { id: x.id, name: x.desc }
      })
      eventRelations.value = condBaseEventRelations.map((x: any) => {
        let condEvent: any = condEvents.value.find((c: any) => c.id == x.condEventId)
        let baseEvent: any = baseEvents.value.find((c: any) => c.id == x.baseEventId)
        return {
          condEventId: x.condEventId,
          baseEventId: x.baseEventId,
          condEventName: condEvent && condEvent.name,
          baseEventName: baseEvent && baseEvent.name,
        }
      })
      filterCondEvens()
      filterBaseEvens()
    }
    const init = async () => {
      await Promise.all([getBaseEventItems(), getCondEventItems(), getCondBaseEventRelations()]).then((values: any) => {
        store.commit('setBaseEvent', values[0])
        store.commit('setCondEvent', values[1])
        store.commit('setEventRelations', values[2])
        initEvents()
      })
    }

    let originData = ref([])
    let tablekey = ref(0)
    let ishowtable = ref(false)

    let paging = ref({})
    const initpageing = {
      index: 1,
      size: 10,
    }
    const initGetList = async () => {
      if (store.state.baseEvent.length == 0 || store.state.condEvent.length == 0 || store.state.eventRelations.length == 0) {
        await init()
        const params = {
          type: Number(route.query.type),
          paging: initpageing,
        }
        getList(params)
      } else {
        initEvents()
        const params = {
          type: Number(route.query.type),
          paging: initpageing,
        }
        getList(params)
      }
    }
    const tableChange = (tableobj: any) => {
      onCriteriaChanged(tableobj)
    }
    const getList = async (params: any) => {
      originData.value = []
      let response = (await getIncrementCheckList(params)) as any
      let list = response.list
      originData.value = list
      paging.value = response.paging
      tablekey.value++
      ishowtable.value = true
    }

    const onTabChanged = () => {
      ishowtable.value = false
      router.push({ path: route.path, query: { type: route.query.type, category: criteria.category } })
      onCriteriaChanged()
    }
    const condEvenChanged = () => {
      filterBaseEvens()
      onCriteriaChanged()
      showCondEvents.value = _.cloneDeep(condEvents.value)
      showCondEvents.value.unshift({ id: -1, name: '全部' })
    }
    const baseEventChanged = () => {
      filterCondEvens()
      onCriteriaChanged()
      showBaseEvents.value = _.cloneDeep(baseEvents.value)
      showBaseEvents.value.unshift({ id: -1, name: '全部' })
    }
    const filtermethod = (val: string, type: string) => {
      if (type == 'condEvent') {
        const copydata = _.cloneDeep(condEvents.value)
        showCondEvents.value = copydata.filter((x: any) => String(x.id).includes(val) || x.name.includes(val))
        showCondEvents.value.unshift({ id: -1, name: '全部' })
      }
      if (type == 'baseEvent') {
        const copydata = _.cloneDeep(baseEvents.value)
        showBaseEvents.value = copydata.filter((x: any) => String(x.id).includes(val) || x.name.includes(val))
        showBaseEvents.value.unshift({ id: -1, name: '全部' })
      }
    }
    const onCriteriaChanged = (tableobj?: any) => {
      let params: any = {
        type: Number(route.query.type),
        paging: tableobj
          ? {
              index: tableobj.index,
              size: tableobj.size,
            }
          : initpageing,
      }
      // 对比时间
      if (criteria.dateRange && criteria.dateRange.length > 1) {
        params.startDate = criteria.dateRange[0]
        params.endDate = criteria.dateRange[1]
      }
      // 如果选了组合事件 基础事件
      let condIds: any = []
      let baseIds: any = []
      if (criteria.condEventId != -1) {
        const events = eventRelations.value.filter((x: any) => x.condEventId == criteria.condEventId)
        condIds = events.map((x: any) => x.baseEventId)
      }
      if (criteria.baseEventId != -1) {
        baseIds = [criteria.baseEventId]
      }
      if (condIds.length > 0 && baseIds.length > 0) {
        params.baseEventIds = condIds.filter((x: any) => baseIds.includes(x))
      } else if (condIds.length > 0 && baseIds.length == 0) {
        params.baseEventIds = condIds
      } else if (condIds.length == 0 && baseIds.length > 0) {
        params.baseEventIds = baseIds
      }

      // 是否一致
      if (criteria.validation != -1) {
        params['allValidation'] = criteria.validation
      }

      getList(params)
    }

    const filterCondEvens = () => {
      const copylist = _.cloneDeep(eventRelations.value)
      if (criteria.baseEventId != -1) {
        const filterlist = copylist.filter((x: any) => x.baseEventId == criteria.baseEventId)
        showCondEvents.value = filterlist.map((x: any) => {
          return {
            id: x.condEventId,
            name: x.condEventName,
          }
        })
      } else {
        showCondEvents.value = _.cloneDeep(condEvents.value)
      }
      showCondEvents.value.unshift({ id: -1, name: '全部' })
    }
    const filterBaseEvens = () => {
      const copylist = _.cloneDeep(eventRelations.value)
      if (criteria.condEventId != -1) {
        const filterlist = copylist.filter((x: any) => x.condEventId == criteria.condEventId)
        showBaseEvents.value = filterlist.map((x: any) => {
          return {
            id: x.baseEventId,
            name: x.baseEventName,
          }
        })
      } else {
        showBaseEvents.value = _.cloneDeep(baseEvents.value)
      }
      showBaseEvents.value.unshift({ id: -1, name: '全部' })
    }

    const patrol = () => {}
    const patrolSet = () => {}

    let routePath = computed(() => route.path)
    let routeQuery = computed(() => route.path)
    watch(routePath, (input, previnput) => {
      if (input) {
        criteria = Object.assign(criteria, {
          category: 'mp',
          dateRange: [],
          condEventId: -1,
          baseEventId: -1,
          validation: -1,
        })
        initpath()
      }
    })

    onMounted(async () => {})
    return {
      querytype,
      criteria,
      categories,
      validations,

      condEvents,
      showCondEvents,
      baseEvents,
      showBaseEvents,
      eventRelations,
      originData,
      paging,
      tablekey,
      ishowtable,

      onTabChanged,
      condEvenChanged,
      filtermethod,
      baseEventChanged,
      onCriteriaChanged,
      tableChange,
      patrol,
      patrolSet,
    }
  },
})
</script>

<style scoped lang="scss">
.pageitem {
  .page-main {
    height: 100%;
    background: #fff;
    padding: 15px;
    padding-top: 70px;
    position: relative;
    .page-set {
      position: absolute;
      top: 80px;
      right: 15px;
      z-index: 2;
      i {
        font-size: 18px;
        margin-left: 5px;
        cursor: pointer;
        color: #606266;
        &:hover {
          color: #5f99ff;
        }
      }
    }
    .page-content {
      height: calc(100% - 140px);
      .conditions {
        padding-bottom: 10px;
        flex-flow: wrap;
        .condition {
          padding-right: 20px;
          margin-bottom: 10px;
        }
      }
    }
  }
  .icon {
    margin: 0 5px;
    cursor: pointer;
    color: #5f99ff;
  }
}
</style>
<style lang="scss">
.table .cell {
  white-space: pre-line;
  .validation-true {
    i {
      font-weight: bold;
      color: #67c23a;
    }
  }
  .validation-false {
    i {
      font-weight: bold;
      color: #f56c6c;
    }
  }
  .no-data {
    i {
      color: #c0c4cc;
    }
  }
}
</style>
