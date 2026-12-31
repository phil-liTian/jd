<template>
  <div class="table">
    <el-table border style="width: 100%" :data="tableData" :max-height="maxHeight">
      <el-table-column prop="createTime" :label="querytype == 1 ? '比对时间' : '巡检时间'" width="100">
        <template #default="scope">{{ $moment(scope.row.createTime).format('YYYY-MM-DD') }}</template>
      </el-table-column>
      <el-table-column prop="condEventName" label="组合事件" min-width="240">
        <template #default="scope">{{ getConditionEvents(scope.row) }}</template>
      </el-table-column>
      <el-table-column prop="baseEventName" label="基础事件" min-width="240">
        <template #default="scope">{{ getBaseEvents(scope.row) }}</template>
      </el-table-column>

      <el-table-column prop="mpValidation" label="应用数据" width="85">
        <template #default="scope">
          <span class="no-data" v-if="scope.row.isNoDataMP"
            ><el-icon><Minus /></el-icon
          ></span>
          <span class="validation-true" v-else-if="scope.row.mpValidation"
            ><el-icon><Check /></el-icon
          ></span>
          <span class="validation-false" v-else-if="!scope.row.mpValidation"
            ><el-icon><Close /></el-icon
          ></span>
        </template>
      </el-table-column>
      <el-table-column prop="dpValidation" label="私有化CRM项目数据" width="160">
        <template #default="scope">
          <span class="no-data" v-if="scope.row.isNoDataDP"
            ><el-icon><Minus /></el-icon
          ></span>
          <span class="validation-true" v-else-if="scope.row.dpValidation"
            ><el-icon><Check /></el-icon
          ></span>
          <span class="validation-false" v-else-if="!scope.row.dpValidation"
            ><el-icon><Close /></el-icon
          ></span>
        </template>
      </el-table-column>
      <el-table-column prop="dp3Validation" label="私有化CRM3.0项目数据" width="180">
        <template #default="scope">
          <span class="no-data" v-if="scope.row.isNoDataDP3"
            ><el-icon><Minus /></el-icon
          ></span>
          <span class="validation-true" v-else-if="scope.row.dp3Validation"
            ><el-icon><Check /></el-icon
          ></span>
          <span class="validation-false" v-else-if="!scope.row.dp3Validation"
            ><el-icon><Close /></el-icon
          ></span>
        </template>
      </el-table-column>
      <el-table-column prop="apiValidation" label="API导入数据" width="110">
        <template #default="scope">
          <span class="no-data" v-if="scope.row.isNoDataApi"
            ><el-icon><Minus /></el-icon
          ></span>
          <span class="validation-true" v-else-if="scope.row.apiValidation"
            ><el-icon><Check /></el-icon
          ></span>
          <span class="validation-false" v-else-if="!scope.row.apiValidation"
            ><el-icon><Close /></el-icon
          ></span> </template
      ></el-table-column>
      <el-table-column prop="excelValidation" label="Excel导入数据" width="120">
        <template #default="scope">
          <span class="no-data" v-if="scope.row.isNoDataExcel"
            ><el-icon><Minus /></el-icon
          ></span>
          <span class="validation-true" v-else-if="scope.row.excelValidation"
            ><el-icon><Check /></el-icon
          ></span>
          <span class="validation-false" v-else-if="!scope.row.excelValidation"
            ><el-icon><Close /></el-icon
          ></span> </template
      ></el-table-column>
      <el-table-column prop="groupValidation" label="CRM集团数据" width="120">
        <template #default="scope">
          <span class="no-data" v-if="scope.row.isNoDataGroup"
            ><el-icon><Minus /></el-icon
          ></span>
          <span class="validation-true" v-else-if="scope.row.groupValidation"
            ><el-icon><Check /></el-icon
          ></span>
          <span class="validation-false" v-else-if="!scope.row.groupValidation"
            ><el-icon><Close /></el-icon
          ></span> </template
      ></el-table-column>
      <el-table-column prop="kuduValidation" label="实时更新数据" width="110">
        <template #default="scope">
          <span class="no-data" v-if="scope.row.isNoDataKudu"
            ><el-icon><Minus /></el-icon
          ></span>
          <span class="validation-true" v-else-if="scope.row.kuduValidation"
            ><el-icon><Check /></el-icon
          ></span>
          <span class="validation-false" v-else-if="!scope.row.kuduValidation"
            ><el-icon><Close /></el-icon
          ></span> </template
      ></el-table-column>
      <el-table-column fixed="right" label="操作" width="150">
        <template #default="scope">
          <el-button type="text" size="small" @click="toReport(scope.row)">诊断报告</el-button>
          <el-popover
            popper-class="remarkpopover"
            :visible="scope.row.remarkVisible"
            placement="bottom-end"
            :width="350"
            trigger="click"
          >
            <el-input v-model="scope.row.remark" type="textarea" placeholder="200字以内" />
            <div class="foot-btn">
              <el-button type="primary" @click="taskRemark(scope.row)">保存</el-button>
            </div>
            <template #reference>
              <el-button
                size="small"
                type="text"
                v-text="'编辑备注'"
                @click="scope.row.remarkVisible = !scope.row.remarkVisible"
              ></el-button>
            </template>
          </el-popover>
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

  <!-- 诊断报告 -->
  <el-drawer
    :title="'诊断报告'"
    v-if="reportVisible"
    v-model="reportVisible"
    direction="rtl"
    @close="reportVisible = false"
    :destroy-on-close="true"
    :size="1000"
  >
    <report
      :key="reportVisible"
      v-if="reportVisible && reportList.length > 0"
      :propReport="reportList"
      :BaseEvents="BaseEvents"
    />
    <div class="footbtns">
      <el-button class="cancel" type="primary" @click="reportVisible = false">关 闭</el-button>
    </div>
  </el-drawer>
</template>

<script lang="ts">
import { defineComponent, onMounted, ref, reactive, toRefs, getCurrentInstance } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import _ from 'lodash'
import report from '../Diagnosis/report.vue'
import { putTaskRemark } from '@/api/dataQuality'

export default defineComponent({
  props: ['TableData', 'BaseEvents', 'EventRelations', 'Paging'],
  components: { report },
  emits: ['tableChange'],
  setup(props, context) {
    const route = useRoute()
    const router = useRouter()
    const cns = getCurrentInstance()
    const globals = cns?.appContext.config.globalProperties
    const moment = globals?.$moment
    const querytype = route.query.type

    let maxHeight = ref(0)
    const getMaxHeight = () => {
      let height = document.documentElement.clientHeight
      maxHeight.value = height - 285
    }
    getMaxHeight()

    const category = route.query.category
    let tableData = ref([])
    let baseEvents = ref([{}])
    let eventRelations = ref([{}])
    let propPaging: any = {}
    const typeList = ['MP', 'DP', 'DP3', 'Api', 'Excel', 'Group', 'Kudu']
    const typeList2 = ['bi', 'ods', 'dw', 'pg']
    tableData.value = props.TableData.map((x: any) => {
      typeList.forEach((t) => {
        let isNoData = true
        typeList2.forEach((t2) => {
          if (x[t2 + t]) {
            isNoData = false
          }
        })
        x['isNoData' + t] = isNoData
      })
      return x
    })
    baseEvents.value = props.BaseEvents
    eventRelations.value = props.EventRelations
    propPaging = props.Paging

    let paging = reactive({
      availCnt: propPaging.availCnt,
      index: propPaging.index,
      sizes: [10, 20, 30, 50, 100],
      size: propPaging.size,
    })

    const getConditionEvents = (incrementCheckItem: any) =>
      eventRelations.value
        .filter((x: any) => x.baseEventId == incrementCheckItem.baseEventId)
        .map((x: any) => x.condEventId + '(' + x.condEventName + ')')
        .join('\n')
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

    let reportVisible = ref(false)
    let reportList = ref([{}])
    reportList.value = []
    // 诊断报告
    const toReport = (row: any) => {
      let copyrow = _.cloneDeep(row)

      let time = moment(row.createTime).subtract(1, 'day').format('YYYY-MM-DD')
      if (querytype == '2') {
        time = moment(row.createTime).subtract(1, 'day').format('YYYY-MM-DD') + ' 之前'
      }
      copyrow.diagCondition = [getBaseEvents(row), getConditionEvents(row), time]
      reportList.value = [copyrow]
      reportVisible.value = true
    }

    const taskRemark = (row: any) => {
      const remarkparam = {
        id: row.id,
        remark: row.remark,
      }
      putTaskRemark(remarkparam)
      row.remarkVisible = false
    }

    onMounted(() => {})
    window.onresize = function () {
      getMaxHeight()
    }

    return {
      maxHeight,
      querytype,
      category,
      tableData,
      paging,
      getConditionEvents,
      getBaseEvents,
      onSizeChanged,
      onPageChanged,

      reportList,
      toReport,
      taskRemark,
      reportVisible,
    }
  },
})
</script>

<style lang="scss">
.remarkpopover {
  .el-textarea {
    textarea {
      min-height: 100px !important;
    }
  }
  .foot-btn {
    text-align: right;
    margin-top: 10px;
  }
}
</style>
