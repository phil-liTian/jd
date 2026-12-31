<template>
  <div class="tablebox">
    <el-table :data="tableData" :max-height="maxHeight" border style="width: 100%">
      <el-table-column prop="mallId" label="Mall ID" width="120"> </el-table-column>
      <el-table-column label="项目名称">
        <template #default="scope">
          {{ mallObjs[scope.row.mallId] && mallObjs[scope.row.mallId].name }}
        </template>
      </el-table-column>
      <el-table-column label="组合事件">
        <template #default="scope">
          <span
            >{{ scope.row.condEventId }}({{
              relationObjs[scope.row.condEventId] && relationObjs[scope.row.condEventId].condEventName
            }})</span
          >
        </template>
      </el-table-column>
      <el-table-column label="诊断时间" width="200">
        <template #default="scope">
          {{ $moment(scope.row.startDate).format('YYYY-MM-DD') }} 至
          {{ $moment(scope.row.endDate).format('YYYY-MM-DD') }}
        </template></el-table-column
      >
      <el-table-column label="状态" width="100">
        <template #default="scope">
          <span v-if="scope.row.status == 1">待诊断</span>
          <span v-if="scope.row.status == 2">诊断中</span>
          <span class="success" v-if="scope.row.status == 10">诊断完成</span>
        </template>
      </el-table-column>
      <el-table-column prop="updaterName" label="更新人" width="150"> </el-table-column>
      <el-table-column label="更新时间" width="160">
        <template #default="scope">
          {{ $moment(scope.row.latestTime).format('YYYY-MM-DD HH:mm:ss') }}
        </template></el-table-column
      >
      <el-table-column fixed="right" label="操作" width="250">
        <template #default="scope">
          <el-button type="text" size="small" @click="toEventInfo(scope.row)">事件信息</el-button>
          <el-button v-if="scope.row.status == 10" type="text" size="small" @click="toReport(scope.row)">诊断报告</el-button>
          <el-button v-if="scope.row.status == 10" type="text" size="small" @click="reviewTask(scope.row)">重新诊断</el-button>
          <el-button v-if="scope.row.status !== 2" type="text" size="small" @click="delTask(scope.row)">删除</el-button>
        </template>
      </el-table-column>
    </el-table>
    <el-pagination
      layout="total, sizes, prev, pager, next"
      :total="paging.availCnt"
      :page-size="paging.size"
      :page-sizes="paging.sizes"
      :current-page="paging.index"
      @size-change="onSizeChanged"
      @current-change="onPageChanged"
    ></el-pagination>
  </div>
  <el-drawer
    :title="'事件信息'"
    v-model="drawerevent"
    direction="rtl"
    @close="drawerevent = false"
    :destroy-on-close="true"
    :size="500"
  >
    <div class="drawer-main drawer-main-event">
      <div class="item">
        <label>项目名称:</label>
        <div class="label-r">
          <span>{{ curEventInfo.mallName }}</span>
        </div>
      </div>
      <div class="item">
        <label>组合事件:</label>
        <div class="label-r">
          <span>{{ curEventInfo.condEventName }}</span>
        </div>
      </div>
      <div v-for="(evt, index) in curEventInfo.baseEvents" :key="index" class="item">
        <label>基础事件{{ index + 1 }}:</label>
        <div class="label-r">
          <span>{{ `${evt.baseEventId}（${evt.baseEventName}）` }}</span>
        </div>
      </div>
    </div>
    <div class="footbtns">
      <el-button class="cancel" type="primary" @click="drawerevent = false">关 闭</el-button>
    </div>
  </el-drawer>
  <!-- 诊断报告 -->
  <el-drawer
    :title="'诊断报告'"
    v-model="reportVisible"
    direction="rtl"
    @close="reportVisible = false"
    :destroy-on-close="true"
    :size="1000"
  >
    <report :propReport="reportList" :BaseEvents="BaseEvents" />
    <div class="footbtns">
      <el-button class="cancel" type="primary" @click="reportVisible = false">关 闭</el-button>
    </div>
  </el-drawer>
</template>

<script lang="ts">
import { defineComponent, onMounted, ref, reactive, toRefs } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import _ from 'lodash'
import { ElMessage, ElMessageBox } from 'element-plus'
import report from '../Diagnosis/report.vue'
import { delTaskGenerate, putReviewTask, getIncrementCheckList } from '@/api/dataQuality'

export default defineComponent({
  props: ['TableData', 'BaseEvents', 'CondEvents', 'EventRelations', 'MallData', 'Paging'],
  components: { report },
  emits: ['tableChange'],
  setup(props, context) {
    const route = useRoute()
    const router = useRouter()

    let maxHeight = ref(0)
    const getMaxHeight = () => {
      let height = document.documentElement.clientHeight
      maxHeight.value = height - 320
    }
    getMaxHeight()

    const state = reactive({
      drawerevent: false,
      curEventInfo: {},
      mallObjs: {} as any,
      relationObjs: {} as any,
      reportList: [] as any[],
    })

    const category = route.query.category
    let tableData = ref([{}])
    tableData.value = props.TableData
    let baseEvents = ref([{}])
    baseEvents.value = props.BaseEvents
    let condEvents = ref([{}])
    condEvents.value = props.CondEvents
    let eventRelations = ref([{}])
    eventRelations.value = props.EventRelations
    let mallData = ref([{}])
    mallData.value = props.MallData
    let propPaging: any = {}
    propPaging = props.Paging
    let paging = reactive({
      availCnt: propPaging.availCnt,
      index: propPaging.index,
      sizes: [10, 20, 30,50,100],
      size: propPaging.size,
    })

    // 处理项目 事件数据
    mallData.value.forEach((x: any) => {
      state.mallObjs[x.id] = x
    })
    eventRelations.value.forEach((x: any) => {
      state.relationObjs[x.condEventId] = x
    })

    const getBaseEvents = (incrementCheckItem: any) =>
      baseEvents.value
        .filter((x: any) => x.id == incrementCheckItem.baseEventId)
        .map((x: any) => x.id + '(' + x.name + ')')
        .join('\n')

    const onSizeChanged = (size: number) => {
      paging.size = size
      context.emit('tableChange', paging)
    }
    const onPageChanged = (page: number) => {
      paging.index = page
      context.emit('tableChange', paging)
    }

    const toEventInfo = (row: any) => {
      const curMall: any = mallData.value.find((x: any) => x.id == row.mallId)
      const condEvent: any = condEvents.value.find((x: any) => x.id == row.condEventId)
      const baseEvents = eventRelations.value.filter((x: any) => x.condEventId == row.condEventId)
      state.curEventInfo = {
        mallName: `${row.mallId}（${curMall.name}）`,
        condEventName: `${row.condEventId}（${condEvent.name}）`,
        baseEvents,
      }
      state.drawerevent = true
    }
    let reportVisible = ref(false)
    // 诊断报告
    const toReport = async (row: any) => {
      const params = {
        type: 3,
        taskId: row.id,
      }
      const res: any = await getIncrementCheckList(params)
      const copylist = _.cloneDeep(res.list)
      const name =
        row.mallId && state.mallObjs[row.mallId] ? row.mallId + '(' + state.mallObjs[row.mallId].name + ')' : ''
      const baseEventName = row.condEventId + '(' + state.relationObjs[row.condEventId].condEventName + ')'

      let diagCondition = [name, baseEventName, row.startDate + '至' + row.endDate]
      copylist[0].diagCondition = diagCondition
      state.reportList = copylist
      reportVisible.value = true
    }
    const reviewTask = (row: any) => {
      ElMessageBox.confirm('是否重新诊断？')
        .then(async () => {
          putReviewTask(row.id).then((v: any) => {
            context.emit('tableChange')
          })
        })
        .catch(() => {})
    }
    const delTask = (row: any) => {
      ElMessageBox.confirm('是否删除当前诊断任务？')
        .then(async () => {
          delTaskGenerate(row.id).then((v: any) => {
            tableData.value = tableData.value.filter((x: any) => x.id != row.id)
          })
        })
        .catch(() => {})
    }

    onMounted(() => {})
    window.onresize = function () {
      getMaxHeight()
    }

    return {
      ...toRefs(state),
      maxHeight,
      category,
      tableData,
      paging,
      getBaseEvents,
      onSizeChanged,
      onPageChanged,

      reportVisible,
      toEventInfo,
      toReport,
      reviewTask,
      delTask,
    }
  },
})
</script>

<style lang="scss" scoped>
.tablebox {
  .success {
    color: #67c23a;
  }
}
</style>
