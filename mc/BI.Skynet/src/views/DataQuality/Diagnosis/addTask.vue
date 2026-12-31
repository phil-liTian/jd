<template>
  <el-drawer
    :title="'新建诊断任务'"
    v-model="addTaskVisible"
    direction="rtl"
    @close="drawerclose"
    :destroy-on-close="true"
    :size="500"
  >
    <div class="drawer-main">
      <div class="item">
        <label><i>*</i>商场名称:</label>
        <div class="label-r">
          <el-select
            v-model="tastModel.mallname"
            filterable
            :filter-method="(val) => filtermallmethod(val)"
            placeholder="请输入Mall ID或关键字"
          >
            <el-option v-for="item in tastModel.showMallData" :key="item.id" :label="item.name" :value="item.id">
              <span v-if="item.id > 0">{{ item.id }}({{ item.name }})</span>
            </el-option>
          </el-select>
          <p v-if="tastModel.mallnameErr" class="error">{{ tastModel.mallnameErr }}</p>
        </div>
      </div>
      <div class="item">
        <label><i>*</i>事件组合:</label>
        <div class="label-r">
          <el-select
            v-model="tastModel.eventcombine"
            filterable
            :filter-method="(val) => filtermethod(val)"
            placeholder="事件名称关键字"
          >
            <el-option v-for="item in tastModel.showEventCombineL" :key="item.id" :label="item.name" :value="item.id"
              ><span v-if="item.id > 0">{{ item.id }}({{ item.name }})</span>
            </el-option>
          </el-select>
          <p v-if="tastModel.eventcombineErr" class="error">{{ tastModel.eventcombineErr }}</p>
        </div>
      </div>
      <div class="item">
        <label><i>*</i>时间范围:</label>
        <div class="label-r">
          <el-date-picker
            v-model="tastModel.datetime"
            type="daterange"
            value-format="YYYY-MM-DD"
            range-separator="~"
            start-placeholder="开始时间"
            end-placeholder="结束时间"
            @change="changeDatePicker"
          >
          </el-date-picker>
          <p v-if="tastModel.datetimeErr" class="error">{{ tastModel.datetimeErr }}</p>
        </div>
      </div>
    </div>
    <div class="footbtns">
      <el-button class="cancel" @click="addTaskVisible = false">取 消</el-button>
      <el-button type="primary" @click="submitTask">保 存</el-button>
    </div>
  </el-drawer>
</template>

<script lang="ts">
import { defineComponent, ref, toRefs, reactive } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import _ from 'lodash'
import { postTaskGenerate } from '@/api/dataQuality'

export default defineComponent({
  props: ['MallData', 'CondEvents', 'EventRelations', 'addVisible'],
  emits: ['taskClose'],
  setup(props, context) {
    const route = useRoute()
    let mallData: any = ref([])
    mallData.value = props.MallData
    let condEvents: any = ref([])
    condEvents.value = props.CondEvents
    let eventRelations: any = ref([])
    eventRelations.value = props.EventRelations
    let addTaskVisible = ref(false)
    addTaskVisible.value = props.addVisible

    const tastModel = reactive({
      showMallData: [] as any[],
      mallname: '',
      showEventCombineL: [] as any[],
      eventcombine: '',
      datetime: '',
      mallnameErr: '',
      eventcombineErr: '',
      datetimeErr: '',
    })
    const submitTask = () => {
      if (!tastModel.mallname) {
        tastModel.mallnameErr = '商场名称不能为空！'
      }
      if (!tastModel.eventcombine) {
        tastModel.eventcombineErr = '时间组合不能为空！'
      }
      if (!tastModel.datetime) {
        tastModel.datetimeErr = '时间范围不能为空！'
      }
      if (tastModel.mallnameErr || tastModel.eventcombineErr || tastModel.datetimeErr) {
        return
      }
      let condIds: any = []
      const events = eventRelations.value.filter((x: any) => x.condEventId == tastModel.eventcombine)
      condIds = events.map((x: any) => x.baseEventId)
      const params = {
        type: 3,
        mallId: tastModel.mallname,
        condEventId: tastModel.eventcombine,
        baseEventIds: condIds,
        startDate: tastModel.datetime[0],
        endDate: tastModel.datetime[1],
      }
      postTaskGenerate(params).then(() => {
        addTaskVisible.value = false
        ElMessage.success('保存成功')
      })
    }
    // 商场

    const changeDatePicker = () => {}

    const drawerclose = () => {
      context.emit('taskClose', addTaskVisible.value)
    }

    const filtermallmethod = (val?: string, type?: string) => {
      const copydata = _.cloneDeep(mallData.value)
      if (val) {
        tastModel.showMallData = copydata.filter((x: any) => String(x.id).includes(val) || x.name.includes(val))
      } else {
        tastModel.showMallData = copydata
      }
    }
    filtermallmethod()

    const filtermethod = (val?: string, type?: string) => {
      const copydata = _.cloneDeep(condEvents.value)
      if (val) {
        tastModel.showEventCombineL = copydata.filter((x: any) => String(x.id).includes(val) || x.name.includes(val))
      } else {
        tastModel.showEventCombineL = copydata
      }
    }
    filtermethod()

    return {
      // ...toRefs(state),
      addTaskVisible,
      mallData,
      condEvents,

      tastModel,
      submitTask,
      changeDatePicker,
      drawerclose,
      filtermallmethod,
      filtermethod,
    }
  },
})
</script>

<style lang="scss" scoped>
.addtask {
}
.drawer-main {
  .item {
    > lable {
      i {
        color: red;
        margin-right: 3px;
      }
    }
    .label-r {
      :deep(.el-select) {
        width: 350px;
      }
      .error {
        position: absolute;
        left: 5px;
        top: 26px;
        font-size: 12px;
        color: red;
      }
    }
  }
}
</style>
