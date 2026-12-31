<template>
  <div class="pushlimit-tpl-item" v-for="(item, index) in templateList" :Key="index">
    <el-row justify="space-between" style="height: 40px; background: #f4f4f4; padding: 0 15px">
      <el-text>全局推送限制规则{{ index + 1 }}</el-text>
      <el-button v-if="!props.readonly" @click="templateList.splice(index, 1)" :disabled="props.readonly" link :icon="CloseBold"></el-button>
    </el-row>
    <el-form label-width="auto" :model="item" ref="templateFormRef" :rules="rules" :disabled="props.readonly" style="padding: 30px">
      <el-form-item label="限制范围：" prop="plans">
        <div style="width: 100%">
          <el-table :data="item.plans" stripe border style="max-width: 100%">
            <el-table-column prop="planID" label="计划ID" />
            <el-table-column prop="name" min-width="200" label="计划名称" />
            <el-table-column prop="times" min-width="200" label="有效期">
              <template #default="{ row }">
                <span v-if="row.endTime">{{ `${row.startTime} 至 ${row.endTime}` }}</span>
                <span v-else>{{ `自 ${row.startTime} 开始` }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="status" label="状态">
              <template #default="{ row }">
                <span>{{ statusOptions[row.status] }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="order" label="权重" width="120">
              <template #default="{ $index }">
                <el-input-number
                  :disabled="props.readonly"
                  v-model="item.plans[$index].order"
                  :step="1"
                  :min="0"
                  step-strictly
                  controls-position="right"
                  style="width: 90px"
                  :value-on-clear="0"
                ></el-input-number>
              </template>
              <template #header>
                权重<el-popover placement="bottom-start" :width="200" content="数字越大权重越高">
                  <template #reference>
                    <el-button size="default" :disabled="props.readonly" link circle> <Icon id="icon-info" :size="16"></Icon> </el-button>
                  </template>
                </el-popover>
              </template>
            </el-table-column>
            <el-table-column label="操作" fixed="right">
              <template v-slot="scope" v-if="!props.readonly">
                <el-button type="primary" :disabled="props.readonly" link @click="handleDeleteLimitArea(scope.row, index, scope.$index)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
          <el-button v-if="!props.readonly" type="primary" :disabled="props.readonly" link :icon="Plus" @click="addMarketinPlanHandler(index)"
            >营销计划</el-button
          >
        </div>
      </el-form-item>
      <el-form-item label="营销互斥：" prop="excludePlans">
        <el-switch v-model="item.excludePlans" />
        <el-popover
          placement="bottom-start"
          :width="300"
          content="开启营销互斥：用户行为事件若同时满足多个营销计划，则只会触发权重顺序最高的营销计划，直至营销触发次数达到上限（其它营销计划均不触发）；若多个营销计划的权重顺序配置一样，则只会触发营销计划 ID 数字最大的营销计划（其它营销计划均不触发）。关闭营销互斥：用户行为事件若同时满足多个营销计划，则会按照营销计划权重顺序依次推送，直到营销触发次数达到上限；若营销计划权重顺序一样，则会根据营销计划 ID 的数字由大到小依次推送，直至营销触发次数达到上限。"
        >
          <template #reference>
            <el-button size="default" link circle>
              <Icon id="icon-info" :size="16" />
            </el-button>
          </template>
        </el-popover>
      </el-form-item>
      <el-form-item label="限制内容：" prop="limitContent">
        <el-radio-group v-model="item.limitContent" @change="handleRadioGroupChange($event, item)">
          <el-radio :value="0"
            >发放权益
            <el-popover
              placement="bottom-start"
              :width="200"
              content="发放权益限制：指针对选中的营销计划“发放权益”的总次数限制。若营销计划配置了“发放权益+推送消息”，则发放权益总次数达到上限后，该营销计划配置的权益和消息均不会推送。"
            >
              <template #reference>
                <el-button size="default" link circle>
                  <Icon id="icon-info" :size="16" />
                </el-button>
              </template>
            </el-popover>
          </el-radio>
          <el-radio :value="1"
            >推送消息
            <el-popover
              placement="bottom-start"
              :width="200"
              content="推送消息限制：指针对选中的营销计划”推送消息“的总次数限制。若营销计划配置了“发放权益+推送消息”，则推送消息总次数达到上限后，该营销计划配置的消息不会推送，权益正常推送。"
            >
              <template #reference>
                <el-button size="default" link circle>
                  <Icon id="icon-info" :size="16" />
                </el-button>
              </template>
            </el-popover>
          </el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item label="限制张数：" prop="limitNumber">
        <div>
          <div class="text-color-regular">
            每人&nbsp;
            <el-select v-model="item.limitCycle" placeholder="请选择" style="width: 120px">
              <el-option v-for="item in limitCycleOptions" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>
            &nbsp;总共可推送&nbsp;
            <el-input style="width: 120px" v-model.number="item.limitNumber" v-input.int clearable></el-input>&nbsp;次<span style="color: #999"
              >（0表示不限制）</span
            >
          </div>
          <div v-if="item.limitContent === 0 && item.couponGlobalLimit" style="margin-top: 15px">
            <div class="dis_flex">
              <el-checkbox v-model="item.couponGlobalLimit.open">发券总张数限制</el-checkbox>
              <el-popover placement="bottom-start" :width="350" content="限制数据若同时配置”触发总次数“和”发券总张数“，则以先达到数量上限的限制规则为准。">
                <template #reference>
                  <el-button size="default" link circle>
                    <Icon id="icon-info" :size="16" />
                  </el-button>
                </template>
              </el-popover>
            </div>
            <div class="text-color-regular" v-if="item.couponGlobalLimit.open" style="margin-top: 15px">
              每人&nbsp;
              <el-select v-model="item.couponGlobalLimit.limitCycle" placeholder="请选择" style="width: 120px">
                <el-option v-for="item in limitCycleOptions" :key="item.value" :label="item.label" :value="item.value" />
              </el-select>
              &nbsp;总共可发券&nbsp;
              <el-input style="width: 120px" v-model.number="item.couponGlobalLimit.limitNumber" v-input.int clearable></el-input>&nbsp;张<span style="color: #999"
                >（0表示不限制）</span
              >
            </div>
          </div>
        </div>
      </el-form-item>
      <el-form-item label="有效期：" prop="times">
        <el-row :gutter="24">
          <el-col :sapn="24">
            <div style="max-width: 100%">
              <el-date-picker
                v-model="item.times"
                type="datetimerange"
                range-separator="~"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                unlink-panels
                :editable="false"
                style="width: 100%"
              />
            </div>
          </el-col>
        </el-row>
      </el-form-item>
      <el-form-item label="状态：">
        <el-radio-group v-model="item.limitStatus">
          <el-radio :value="1">启用</el-radio>
          <el-radio :value="0">禁用</el-radio>
        </el-radio-group>
      </el-form-item>
    </el-form>
  </div>
  <el-dialog v-model="marketinPlanListDialog.show" title="添加营销计划" width="800px" top="10vh" style="max-width: 90%">
    <el-form>
      <el-form-item style="margin-bottom: 20px">
        <el-row>
          <el-input v-model="marketinPlanListDialog.keywords" placeholder="计划ID或名称关键字" style="width: 200px"></el-input>
          &ensp;&ensp;<el-select v-model="marketinPlanListDialog.limitStatus" placeholder="Select" style="width: 200px">
            <el-option v-for="item in marketinPlanListDialog.statusArr" :key="item.value" :label="item.label" :value="item.value" />
          </el-select>
          &ensp;&ensp;&ensp;&ensp;<el-button type="primary" @click="filterMarketinList">查询</el-button>
        </el-row>
      </el-form-item>
    </el-form>
    <div style="max-height: 500px; overflow-y: auto">
      <el-table stripe :data="tableData.data" border style="width: 100%" @current-change="handleCurrentChange">
        <el-table-column type="index">
          <template v-slot="scope">
            <el-radio v-model="currentRow" :value="scope.$index"></el-radio>
          </template>
        </el-table-column>
        <el-table-column prop="planID" width="80" label="计划ID" />
        <el-table-column prop="name" min-width="150" label="计划名称" />
        <el-table-column prop="" minh-width="100" label="有效期">
          <template #default="{ row }">
            <span>{{ row.endTime ? `${row.startTime}至${row.endTime}` : row.startTime ? `自${row.startTime}开始` : '' }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="status" width="80" label="状态">
          <template #default="{ row }">
            <span>{{ statusOptions[row.status] }}</span>
          </template>
        </el-table-column>
      </el-table>
      <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
    </div>
    <template #footer>
      <span class="dialog-footer">
        <el-button round @click="marketinPlanListDialog.show = false">取消</el-button>
        <el-button round type="primary" @click="dialogSureHandle">确定</el-button>
      </span>
    </template>
  </el-dialog>
</template>
<script lang="ts" setup>
import Icon from '@/components/Icon.vue'
import type { FormInstance, FormRules } from 'element-plus'
import { CloseBold, Plus } from '@element-plus/icons-vue'
const templateFormRef = ref<FormInstance>()
const curRowStoreList = ref([])
const curTableIndex = ref(0)
const route = useRoute()
const statusOptions = ref<any>({
  1: '启用',
  2: '禁用',
})
interface Props {
  modelValue: any
  readonly: boolean
}
const emit = defineEmits<{
  (e: 'update:modelValue', data: any): void
}>()
const props = withDefaults(defineProps<Props>(), {
  modelValue: [],
  readonly: false,
})
const currentRow = ref()
const handleCurrentChange = (val: any) => {
  if (!!val) {
    currentRow.value = tableData.data.findIndex((item: any) => val.planID == item.planID)
  }
  // checkRowListIncludeDiaTabelRow()
}
const checkRowListIncludeDiaTabelRow = () => {
  const diaindex = currentRow.value
  const index = curRowStoreList.value.findIndex((item: any) => item.planID == tableData.data[diaindex].planID)
  if (index > -1) {
    //其他计划已选 则不能选择
    ElMessage({
      message: '该营销计划已经添加至其他组的全局推送限制中，不能重复添加！',
      type: 'error',
      plain: true,
    })
    return true
  }
  return false
}
const handleDeleteLimitArea = (item: any, formIndex: number, tableIndex: number) => {
  //删除后从整体的选中计划中删除
  curRowStoreList.value.filter((items: any) => item.planID != items.planID)
  //删除后删除当前数据的行
  templateList.value[formIndex].plans.splice(tableIndex, 1)
}
const addMarketinPlanHandler = (index: number) => {
  marketinPlanListDialog.value.show = true
  getListData()
  curTableIndex.value = index
  currentRow.value = -1
}
// 保存弹框选中数据
const dialogSureHandle = () => {
  //保存所有选中的计划
  if (checkRowListIncludeDiaTabelRow()) return
  marketinPlanListDialog.value.show = false
  templateList.value[curTableIndex.value].plans.push(tableData.data[currentRow.value])
  curRowStoreList.value.push(tableData.data[currentRow.value])
}
const templateList = computed({
  get() {
    return props.modelValue
  },
  set(value) {
    emit('update:modelValue', value)
  },
})
const validate = {
  validateIntNumber: (rule, value, callback) => {
    const reg = /^[0-9]*$/g
    if (value === '') {
      callback(new Error('请输入推送次数'))
    } else if (!reg.test(value)) {
      callback(new Error('输入格式错误, 支持输入正整数'))
    } else {
      callback()
    }
  },
}
const rules = reactive<FormRules>({
  plans: [{ required: true, trigger: 'change', message: '限制范围不能为空' }],
  limitNumber: [
    { required: true, trigger: 'blur', message: '请填写推送次数' },
    { trigger: 'change', validator: validate.validateIntNumber },
  ],
  times: [{ required: true, trigger: 'change', message: '请选择有效期' }],
})
const marketinPlanListDialog = ref({
  show: false,
  list: [],
  keywords: '',
  limitStatus: 0,
  statusArr: [
    { label: '全部状态', value: 0 },
    { label: '启用', value: 1 },
    { label: '禁用', value: 2 },
  ],
})
const tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
})
const limitCycleOptions = ref([
  { label: '每日', value: 'day' },
  { label: '每周', value: 'week' },
  { label: '每月', value: 'month' },
  { label: '每季度', value: 'season' },
  { label: '每年', value: 'year' },
  { label: '有效期内', value: 'range' },
])

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getListData()
}
const getListData = async () => {
  const res: any = await getGlobalLimitManagementPlanListAPI({
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
    keywords: marketinPlanListDialog.value.keywords,
    aplanStatus: marketinPlanListDialog.value.limitStatus,
    projectID: route.query.projectID,
  })
  if (res?.bizCode === 1) {
    let result = res.data?.data || []
    result = result.map((item) => {
      return {
        name: item.name,
        planID: item.planID,
        startTime: item.createTime,
        endTime: item.endTime,
        status: item.status,
        order: 0,
      }
    })
    tableData.data = result
    tableData.totalCount = res.data?.totalCount
  } else {
    tableData.data = []
    tableData.totalCount = 0
  }
}
const validateForm = () => {
  return new Promise(async (resolve, reject) => {
    let valid = await handleavalid()
    if (valid) {
      resolve()
    } else {
      reject()
    }
  })
}
const handleavalid = async () => {
  let valid = true
  for (let i = 0; i < templateFormRef.value?.length; i++) {
    let item = templateFormRef.value[i]
    let validitem = await item.validate((validall: boolean) => {
      return validall
    })
    valid = valid && validitem
  }
  return valid
}
const filterMarketinList = () => {
  getListData()
}
const handleRadioGroupChange = (e: any, item: any) => {
  if (e === 1) {
    if (item.couponGlobalLimit?.open) {
      item.couponGlobalLimit.open = false
    }
  }
}

defineExpose({ validateForm })
</script>
<style lang="scss" scoped>
.pushlimit-tpl-item {
  border: 1px solid var(--el-border-color-lighter);
  & + .pushlimit-tpl-item {
    margin-top: 20px;
  }
}
</style>
