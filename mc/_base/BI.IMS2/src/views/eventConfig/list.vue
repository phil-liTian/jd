<template>
  <el-container>
    <el-main>
      <el-form :model="searchFormData" label-width="auto" size="large">
        <el-row :gutter="20">
          <el-col :span="6"
            ><el-form-item label="事件名称" prop="eventName"
              ><el-input v-model="searchFormData.eventName" placeholder="" clearable style="width: 100%" /></el-form-item
          ></el-col>
          <el-col :span="6"
            ><el-form-item label="事件Code" prop="eventCode"
              ><el-input v-model="searchFormData.eventCode" placeholder="" clearable style="width: 100%" /></el-form-item
          ></el-col>
          <el-col :span="6"
            ><el-form-item label="适用项目" prop="supportType">
              <el-select v-model="searchFormData.supportType" placeholder="请选择" style="width: 100%">
                <el-option label="全部" :value="-1" />
                <el-option label="所有项目" :value="0" />
                <el-option label="指定项目" :value="1" /> </el-select></el-form-item
          ></el-col>
          <el-col :span="6">
            <el-form-item label="状态" prop="status">
              <el-select v-model="searchFormData.status" placeholder="请选择" style="width: 100%">
                <el-option label="全部" :value="-1" />
                <el-option label="待发布" :value="0" />
                <el-option label="已发布" :value="3" />
                <el-option label="已上线" :value="1" />
                <el-option label="已下线" :value="2" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col v-if="testOnly == 1" :span="6">
            <el-form-item label="是否隐藏" prop="delete">
              <el-select v-model="searchFormData.delete" placeholder="请选择" style="width: 100%">
                <el-option label="是" :value="true" />
                <el-option label="否" :value="false" /> </el-select
            ></el-form-item>
          </el-col>
        </el-row>
        <el-form-item label=" ">
          <el-button round plain size="default" type="primary" @click="getList">查询</el-button>
        </el-form-item>
      </el-form>

      <el-row justify="space-between" style="margin-bottom: 10px">
        <el-button type="primary" plain @click="edit('')">新增</el-button>
        <el-button type="primary" link @click="handleUploadEventConfig">导入JSON</el-button>
      </el-row>

      <div class="page-table">
        <el-table :data="tableData.data" v-loading="tableData.isLoading" border stripe style="width: 100%">
          <el-table-column prop="id" label="ID" width="100" />
          <el-table-column prop="eventCode" label="事件Code" show-overflow-tooltip>
            <template #default="scope">
              <el-button type="primary" link @click="edit(scope.row.eventCode)">{{ scope.row.eventCode }}</el-button>
            </template>
          </el-table-column>
          <el-table-column prop="eventName" label="事件名称" />
          <el-table-column prop="supportType" label="适用项目" width="120">
            <template #default="scope">
              <div class="dis_flex">
                <span>{{ scope.row.supportType == 0 ? '所有项目' : '指定项目' }}</span>
              </div>
            </template>
          </el-table-column>
          <el-table-column prop="order" label="显示顺序" width="120" />
          <el-table-column prop="creator" label="更新人" width="160" />
          <el-table-column prop="updateTime" label="更新时间" width="160" />
          <el-table-column prop="status" label="状态" width="120">
            <template #default="scope">
              <span v-if="scope.row.status == 0">待发布</span>
              <span v-else-if="scope.row.status == 1">已上线</span>
              <span v-else-if="scope.row.status == 3">已发布</span>
              <span v-else>已下线</span>
            </template>
          </el-table-column>
          <el-table-column label="操作" fixed="right" width="260">
            <template #default="scope">
              <el-button type="primary" link @click="edit2(scope.row)">编辑</el-button>
              <el-button type="primary" link @click="editEventConfigJsonData(scope.row)" v-if="testOnly == 1">基础详情</el-button>
              <el-button type="primary" link @click="editEventConfigExtJsonData(scope.row)" v-if="testOnly == 1">累计详情</el-button>
              <el-button type="primary" link @click="pubEvent(scope.row.eventCode)" v-if="scope.row.status == 0 || scope.row.status == 2">发布</el-button>
              <el-button type="primary" link @click="onLineEvent(scope.row.eventCode)" v-if="scope.row.status == 3">上线</el-button>
              <el-button type="primary" link @click="offLineEvent(scope.row.eventCode)" v-if="scope.row.status == 1 && scope.row.isSimple">下线</el-button>
              <el-button type="primary" link @click="deleteOrRecover(scope.row.id, !searchFormData.delete)" v-if="testOnly == 1">{{
                searchFormData.delete ? '展示' : '隐藏'
              }}</el-button>
              <el-button type="primary" link @click="handleCopy(scope.row.eventCode)">复制</el-button>
            </template>
          </el-table-column>
        </el-table>

        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </div>
    </el-main>
  </el-container>

  <!--编辑事件基础配置 EventConfig-->
  <el-dialog :title="updateEventName" v-model="showEditAlert" :close-on-click-modal="false" width="700" top="0" style="max-width: 90%">
    <el-form-item label="json：">
      <el-input type="textarea" v-model="updateEventConfigJson" rows="25" style="width: 100%"></el-input>
    </el-form-item>
    <template #footer>
      <div class="dialog-footer">
        <el-button round @click="showEditAlert = false">取 消</el-button>
        <el-button round type="primary" @click="saveEventConfigData">确 定</el-button>
      </div>
    </template>
  </el-dialog>

  <!--编辑事件累计条件配置 EventConfigExtends-->
  <el-dialog :title="updateEventName" v-model="showEditExtAlert" :close-on-click-modal="false" width="700" top="0" style="max-width: 90%">
    <el-form-item label="json：">
      <el-input type="textarea" v-model="updateEventConfigExtendsJson" rows="25" style="width: 100%"></el-input>
    </el-form-item>
    <template #footer>
      <div class="dialog-footer">
        <el-button round v-on:click="showEditExtAlert = false">取 消</el-button>
        <el-button round type="primary" @click="saveEventConfigExt">确 定</el-button>
      </div>
    </template>
  </el-dialog>

  <!-- 基本信息 -->
  <el-dialog v-model="showModel" title="基本信息" width="700" :before-close="hanldeCloseModel" style="max-width: 90%">
    <div style="max-height: 500px; overflow: auto">
      <el-form ref="ruleformDataRef" :model="formData" :rules="rulesformData" label-width="auto">
        <el-form-item label="事件代码：" prop="eventCode">
          {{ formData.eventCode }}
        </el-form-item>
        <el-form-item label="事件名称：" prop="eventName">
          <el-input v-model="formData.eventName" clearable maxlength="30" show-word-limit style="width: 320px"></el-input>
        </el-form-item>
        <el-form-item label="事件类型：">
          <el-select v-model="formData.eventType" clearable style="width: 320px">
            <el-option v-for="(item, index) in eventList" :label="item.name" :value="item.id" :key="item.id"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="事件描述：" prop="eventDesc">
          <el-input type="textarea" v-model="formData.eventDesc" rows="5" placeholder="200字以内" maxlength="200" show-word-limit></el-input>
        </el-form-item>
        <el-form-item label="适用项目：" prop="supportType">
          <SelectProject v-model:supportType="formData.supportType" v-model:supportProjectIds="formData.supportProjectIds" @change="handleProjectChange" />
        </el-form-item>
        <el-form-item label="显示顺序：" prop="order">
          <el-input v-model.number="formData.order" v-input.int placeholder="请输入显示顺序" clearable maxlength="30" style="width: 320px"></el-input>
        </el-form-item>
      </el-form>
    </div>
    <template #footer>
      <div class="dialog-footer">
        <el-button round @click="showModel = false">取消</el-button>
        <el-button round type="primary" :loading="saveLoading" @click="handleConfirmConfig">{{ saveLoading ? '保存中...' : '保存' }}</el-button>
      </div>
    </template>
  </el-dialog>

  <!--导入JSON-->
  <el-dialog title="导入JSON" v-model="showUploadAlert" :close-on-click-modal="false" width="700" top="0" style="max-width: 90%">
    <el-form-item label="">
      <el-input type="textarea" v-model="copyEventConfigData" maxlength="-1" rows="25" style="width: 100%"></el-input>
    </el-form-item>
    <template #footer>
      <div class="dialog-footer">
        <el-button round @click="showUploadAlert = false">取 消</el-button>
        <el-button round type="primary" @click="uploadEventConfigData">确 定</el-button>
      </div>
    </template>
  </el-dialog>
</template>
<script setup lang="ts">
import SelectProject from '@/components/SelectProject/index.vue'
import useClipboard from 'vue-clipboard3'
import _ from 'lodash'
import { useRoute } from 'vue-router'
const { toClipboard } = useClipboard()
const route = useRoute()
const router = useRouter()
const projectID = ref(Number(route.query.projectID) || 0)
const testOnly = ref(route.query.testOnly || '')
const searchFormData = reactive({
  eventName: '',
  eventCode: '',
  supportType: -1,
  status: -1,
  delete: false,
})

//编辑事件配置jsonData
const updateEventName = ref('')
const showEditAlert = ref(false)
const showUploadAlert = ref(false)
const showEditExtAlert = ref(false)
const updateEventConfigJson = ref('')
const updateEventConfigExtendsJson = ref('')
const copyEventConfigData = ref('')

const tableData = reactive({
  data: [],
  totalCount: 0,
  pageIndex: 1,
  pageSize: 50,
  isLoading: false,
})

const formData = ref({})
const showModel = ref(false)
const saveLoading = ref(false)
const ruleformDataRef = ref(null)
const eventList = ref([])

watch(
  () => copyEventConfigData.value,
  (newValue) => {
    if (newValue && newValue.trim()) {
      try {
        const parsed = JSON.parse(newValue)
        const formatted = JSON.stringify(parsed, null, 2)
        if (formatted !== newValue) {
          copyEventConfigData.value = formatted
        }
      } catch (e) {}
    }
  },
  {
    immediate: true,
    deep: true,
  }
)

const rulesformData = reactive<FormRules<RuleForm>>({
  eventName: [{ required: true, message: '请输入事件名称', trigger: 'blur' }],
  order: [{ required: true, message: '请输入显示顺序', trigger: 'blur' }],
  supportProjectIds: [
    {
      type: 'array',
      required: true,
      message: '请选择项目',
      trigger: ['blur', 'change'],
      validator: (rule, value, callback) => {
        if (formData.value.supportType === 1 && !value?.length) {
          callback(new Error(rule.message))
        } else {
          callback()
        }
      },
    },
  ],
})

const resetForm = (formEl: FormInstance | undefined, callback) => {
  if (!formEl) return
  formEl.resetFields()
  callback && callback()
}

const submitForm = async (formEl: FormInstance | undefined, callback) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      console.log('submit!')
      callback && callback()
    } else {
      console.log('error submit!', fields)
    }
  })
}

//列表
const getList = async () => {
  if (tableData.isLoading) return
  tableData.isLoading = true
  try {
    const res: any = await getEventConfigPageList({
      ...searchFormData,
      pageIndex: tableData.pageIndex,
      pageSize: tableData.pageSize,
    })
    if (res?.bizCode === 1) {
      tableData.data = res.data?.data || []
      tableData.totalCount = res.data?.totalCount || 0
    } else {
      tableData.data = []
      tableData.totalCount = 0
    }
  } catch (e) {}
  tableData.isLoading = false
}

const edit = (eventCode: string) => {
  const searchCodeParams = {}
  if (eventCode !== '') {
    searchCodeParams.eventCode = eventCode
  }
  router.push({
    name: 'eventConfigEdit',
    query: {
      projectID: projectID.value,
      ...searchCodeParams,
    },
  })
}

const edit2 = async (row) => {
  if (!row.eventCode) return

  const res: any = await getEventConfig({
    eventCode: row.eventCode,
  })

  if (res.bizCode === 1 && res.data) {
    const result = res.data
    showModel.value = true
    formData.value = _.cloneDeep(result.eventConfig)
    getTypeList()
  }
}

//发布事件
const pubEvent = async (code) => {
  const res: any = await exeCRMEvent({
    eventCode: code,
    pub: 1,
  })
  if (res.bizCode === 1) {
    ElMessage.success('触发成功！')
    getList()
  }
}

//上线事件
const onLineEvent = async (code) => {
  let res: any = await exeCRMEvent({
    eventCode: code,
    pub: 2,
  })
  if (res.bizCode === 1) {
    ElMessage.success('触发成功！')
    getList()
  }
}

//下线事件
const offLineEvent = async (code) => {
  let res: any = await exeCRMEvent({
    eventCode: code,
    pub: -2,
  })
  if (res.bizCode === 1) {
    ElMessage.success('触发成功！')
    getList()
  }
}

//基础详情 编辑
const editEventConfigJsonData = async (row) => {
  updateEventName.value = row.eventName
  showEditAlert.value = true
  let res: any = await getEventConfig({
    eventCode: row.eventCode,
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data
    updateEventConfigJson.value = result.eventConfig ? JSON.stringify(result.eventConfig, null, 4) : ''
    updateEventConfigExtendsJson.value = ''
  }
}

// 复制
const handleCopy = async (code) => {
  let res: any = await getEventConfig({
    eventCode: code,
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data
    if (result.eventConfig) {
      // 重置复制的数据
      result.eventConfig.id = 0
      result.eventConfig.isSimple = true
      result.eventConfig.status = 0
      result.eventConfig.bizStatus = 0
      const str = JSON.stringify(result, null, 4)
      try {
        await toClipboard(str)
        ElMessage.success(`已复制到剪贴板`)
      } catch (e: any) {
        ElMessage.warning('您的浏览器不支持复制：', e)
      }
    }
  }
}

const handleUploadEventConfig = () => {
  copyEventConfigData.value = ''
  showUploadAlert.value = true
}

const uploadEventConfigData = async () => {
  if (copyEventConfigData.value === '') {
    ElMessage.error('导入数据不能为空')
    return
  }
  try {
    const result = JSON.parse(copyEventConfigData.value)
    localStorage.setItem('MA_COPY_EVENT_DATA', JSON.stringify(result))
    router.push({
      name: 'eventConfigEdit',
      query: {
        projectID: projectID.value,
        mode: 'copy',
      },
    })
    showUploadAlert.value = false
  } catch (e) {
    ElMessage.error('导入JSON数据格式错误')
  }
}

//累计详情 编辑
const editEventConfigExtJsonData = async (row) => {
  updateEventName.value = row.eventName
  showEditExtAlert.value = true
  let res: any = await getEventConfig({
    eventCode: row.eventCode,
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data
    updateEventConfigJson.value = ''
    updateEventConfigExtendsJson.value = result.eventConfigExtends ? JSON.stringify(result.eventConfigExtends, null, 4) : ''
  }
}

//基础详情 保存
const saveEventConfigData = () => {
  ElMessageBox.confirm('确定保存？', '提示', {
    confirmButtonText: '保存',
    cancelButtonText: '取消',
    roundButton: true,
    type: 'warning',
  })
    .then(async () => {
      const res: any = await saveEventConfigAndExtendsJsonData({
        eventConfigJsonData: updateEventConfigJson.value || null,
        eventConfigExtendsJsonData: '',
      })
      if (res.bizCode === 1) {
        ElMessage.success('保存成功！')
      } else {
        ElMessage.error('保存失败！')
      }
    })
    .catch(() => {})
}

const deleteOrRecover = (id, isDelete) => {
  ElMessageBox.confirm(`确认${isDelete ? '隐藏' : '显示'}当前营销事件？`, '提示', {
    confirmButtonText: '确认',
    cancelButtonText: '取消',
    roundButton: true,
    type: 'warning',
  })
    .then(async () => {
      const res: any = await deleteOrRecoverEventConfigs({
        delete: isDelete,
        ids: [id],
      })
      if (res.bizCode === 1) {
        ElMessage.success('保存成功！')
        getList()
      } else {
        ElMessage.error('保存失败！')
      }
    })
    .catch(() => {})
}

const getTypeList = async () => {
  const res: any = await getEventTypeList()
  if (res.bizCode === 1 && res.data) {
    eventList.value = res.data.map((item) => {
      return {
        id: item.id,
        name: item.name,
      }
    })
  }
}

//累计详情 保存
const saveEventConfigExt = () => {
  ElMessageBox.confirm('确定保存？', '提示', {
    confirmButtonText: '保存',
    cancelButtonText: '取消',
    roundButton: true,
    type: 'warning',
  })
    .then(async () => {
      const res: any = await saveEventConfigAndExtendsJsonData({
        eventConfigJsonData: '',
        eventConfigExtendsJsonData: updateEventConfigExtendsJson.value || null,
      })
      if (res.bizCode === 1) {
        ElMessage.success('保存成功！')
      } else {
        ElMessage.error('保存失败！')
      }
    })
    .catch(() => {})
}

const handleConfirmConfig = () => {
  if (saveLoading.value) return
  submitForm(ruleformDataRef.value, async () => {
    saveLoading.value = true
    try {
      const res: any = await saveEventConfig({ ...formData.value, operationCode: 'updateBasic' })
      if (res.bizCode === 1) {
        showModel.value = false
        ElMessage.success('保存成功！')
        getList()
      } else {
        ElMessage.error(res?.msg || '保存失败！')
      }
    } catch (e) {
      ElMessage.error('保存失败！')
    } finally {
      saveLoading.value = false
    }
  })
}

const hanldeCloseModel = (done: () => void) => {
  resetForm(ruleformDataRef.value)
  done()
}

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getList()
}

// 项目选择变化处理
const handleProjectChange = (e: any) => {
  setTimeout(() => {
    ruleformDataRef.value?.clearValidate(['supportProjectIds', 'supportType'])
  }, 50)
}

onMounted(() => {
  getList()
})
</script>

<style lang="scss" scoped></style>
