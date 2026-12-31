<template>
  <div class="pageitem">
    <div class="page-top dis_flex">
      <h2>异常数据诊断</h2>
    </div>
    <div class="page-main">
      <div v-if="showMallData.length > 0" class="page-search dis_flex">
        <label>商场名称:</label>
        <el-select
          v-model="mallName"
          filterable
          :filter-method="(val) => filtermethod(val, 'mall')"
          placeholder="请输入Mall ID或关键字"
          @change="onCriteriaChanged()"
        >
          <el-option v-for="item in showMallData" :key="item.id" :label="item.name" :value="item.id">
            <span v-if="item.id > 0">{{ item.id }}({{ item.name }})</span>
          </el-option>
        </el-select>
        <label>组合事件:</label>
        <el-select
          v-model="condEventVal"
          filterable
          :filter-method="(val) => filtermethod(val, 'condEvent')"
          placeholder="事件名称关键字"
          @change="onCriteriaChanged()"
        >
          <el-option v-for="item in showCondEvents" :key="item.id" :label="item.name" :value="item.id"
            ><span v-if="item.id > 0">{{ item.id }}({{ item.name }})</span>
          </el-option>
        </el-select>
        <label>时间范围:</label>
        <el-date-picker
          v-model="dateRange"
          type="daterange"
          range-separator="~"
          value-format="YYYY-MM-DD"
          start-placeholder="开始时间"
          end-placeholder="结束时间"
          @change="onCriteriaChanged()"
        >
        </el-date-picker>
      </div>
      <div class="page-search-btn dis_flex">
        <el-button @click="addTask">+新建诊断任务</el-button>
      </div>

      <div class="page-content">
        <Table
          :key="tablekey"
          v-if="tablekey > 0"
          :TableData="originData"
          :Paging="paging"
          :BaseEvents="baseEvents"
          :CondEvents="condEvents"
          :EventRelations="eventRelations"
          :MallData="mallList"
          @tableChange="tableChange"
        />
      </div>
    </div>
    <addTask
      v-if="addVisible"
      :MallData="mallList"
      :CondEvents="condEvents"
      :EventRelations="eventRelations"
      :addVisible="addVisible"
      @taskClose="addTaskClose"
    />
  </div>
</template>

<script lang="ts">
import { defineComponent, ref, toRefs, reactive, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useStore } from 'vuex'
import { ElMessage, ElMessageBox } from 'element-plus'
import _ from 'lodash'
import Table from './Table.vue'
import report from './report.vue'
import addTask from './addTask.vue'

import {
  getMallList,
  getTaskList,
  getBaseEventItems,
  getCondEventItems,
  getCondBaseEventRelations,
} from '@/api/dataQuality'

export default defineComponent({
  name: 'Diagnosis',
  components: { Table, report, addTask },
  setup() {
    const route = useRoute()
    const router = useRouter()
    const store = useStore()

    const state = reactive({
      mallName: -1,
      condEventVal: -1,
      dateRange: '',
      tablekey: 0,
      addVisible: false,
      mallList: [] as any[],
      showMallData: [] as any[],
      condEvents: [] as any[],
      showCondEvents: [] as any[],
    })

    // table
    let originData = ref([{}])
    let paging = ref({})
    const initpageing = {
      index: 1,
      size: 10,
    }

    const initGetList = async () => {
      if (
        store.state.baseEvent.length == 0 ||
        store.state.condEvent.length == 0 ||
        store.state.eventRelations.length == 0
      ) {
        await init()
        const params = {
          type: 3,
          paging: initpageing,
        }
        getList(params)
      } else {
        if (store.state.mallList.length == 0) {
          const malllist = await getMallList()
          store.commit('setMallList', malllist)
          initEvents()
          const params = {
            type: 3,
            paging: initpageing,
          }
          getList(params)
        } else {
          initEvents()
          const params = {
            type: 3,
            paging: initpageing,
          }
          getList(params)
        }
      }
    }
    const getList = async (params: any) => {
      originData.value = []
      let response = (await getTaskList(params)) as any
      let list = response.list
      originData.value = list
      paging.value = response.paging
      state.tablekey++
    }

    // 商场
    const tableChange = (tableobj: any) => {
      onCriteriaChanged(tableobj)
    }
    const onCriteriaChanged = (tableobj?: any) => {
      let params: any = {
        type: 3,
        paging: tableobj
          ? {
              index: tableobj.index,
              size: tableobj.size,
            }
          : initpageing,
      }
      // 商场名称
      if (state.mallName != -1) {
        params.mallId = state.mallName
      }
      // 如果选了组合事件 传基础事件
      if (state.condEventVal != -1) {
        params.condEventId = state.condEventVal
      }
      // 时间
      if (state.dateRange) {
        params.startDate = state.dateRange[0]
        params.endDate = state.dateRange[1]
      }
      getList(params)

      filterCondEvens()
    }
    const filtermethod = (val: string, type: string) => {
      if (type == 'mall') {
        const copydata = _.cloneDeep(state.mallList)
        state.showMallData = copydata.filter((x: any) => String(x.id).includes(val) || x.name.includes(val))
        state.showMallData.unshift({ id: -1, name: '全部' })
      }
      if (type == 'condEvent') {
        const copydata = _.cloneDeep(state.condEvents)
        state.showCondEvents = copydata.filter((x: any) => String(x.id).includes(val) || x.name.includes(val))
        state.showCondEvents.unshift({ id: -1, name: '全部' })
      }
    }

    const initEvents = () => {
      state.mallList = store.state.mallList
      let baseEventItems: any = store.state.baseEvent
      let condEventItems: any = store.state.condEvent
      let condBaseEventRelations: any = store.state.eventRelations

      state.condEvents = condEventItems.map((x: any) => {
        return { id: x.id, name: x.desc }
      })
      baseEvents.value = baseEventItems.map((x: any) => {
        return { id: x.id, name: x.desc }
      })
      eventRelations.value = condBaseEventRelations.map((x: any) => {
        let condEvent: any = state.condEvents.find((c: any) => c.id == x.condEventId)
        let baseEvent: any = baseEvents.value.find((c: any) => c.id == x.baseEventId)
        return {
          condEventId: x.condEventId,
          baseEventId: x.baseEventId,
          condEventName: condEvent && condEvent.name,
          baseEventName: baseEvent && baseEvent.name,
        }
      })
      filterCondEvens()
    }
    // 基础数据
    let baseEvents = ref([{}])
    let eventRelations = ref([{}])
    const init = async () => {
      await Promise.all([getMallList(), getBaseEventItems(), getCondEventItems(), getCondBaseEventRelations()]).then(
        (values: any) => {
          store.commit('setMallList', values[0])
          store.commit('setBaseEvent', values[1])
          store.commit('setCondEvent', values[2])
          store.commit('setEventRelations', values[3])
          initEvents()
        }
      )
    }
    const filterCondEvens = () => {
      state.showMallData = _.cloneDeep(state.mallList)
      state.showMallData.unshift({ id: -1, name: '全部' })
      state.showCondEvents = _.cloneDeep(state.condEvents)
      state.showCondEvents.unshift({ id: -1, name: '全部' })
    }

    const addTask = () => {
      state.addVisible = true
    }
    const addTaskClose = () => {
      state.addVisible = false
    }

    onMounted(() => {
      initGetList()
    })

    return {
      ...toRefs(state),
      originData,
      baseEvents,
      eventRelations,
      paging,
      tableChange,
      onCriteriaChanged,
      filtermethod,
      addTask,
      addTaskClose,
    }
  },
})
</script>

<style lang="scss" scoped>
.pageitem {
  .page-main {
    height: 100%;
    background: #fff;
    padding: 15px;
    .page-search {
      .el-input {
        width: 250px;
      }
    }
    :deep(.el-autocomplete) {
      margin-right: 10px;
      .el-input {
        width: 250px;
      }
    }
    .page-content {
      height: calc(100% - 140px);
    }
  }
}
:deep(.el-drawer) {
  .el-drawer__header {
    margin-bottom: 20px;
    > span {
      font-weight: bold;
    }
  }
  .drawer-main {
    &.drawer-main-event {
      .item {
        margin-bottom: 0;
      }
    }
    .item {
      margin-bottom: 20px;
      .label-r {
        line-height: 32px;
        position: relative;
        span {
          display: block;
        }
      }
    }
  }
}
</style>
