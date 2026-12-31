<template>
  <el-dialog :title="modalType === 1 ? '在职继承' : modalType === 2 ? '离职继承' : ''" v-model="showModel" width="1000px">
    <div style="max-height: 70vh; overflow-y: auto">
      <el-form ref="formDataRef" :model="formData" :rules="formDataRules" label-width="140px">
        <h3>转出方</h3>
        <el-form-item label="需要转出客户/客户群的客户联系人：" prop="handoverUserid" label-width="250px">
          <el-select class="wd-320" v-model="formData.handoverUserid" clearable filterable disabled placeholder="请选择">
            <el-option v-for="item in optionsUser" :key="item.id" :label="item.name" :value="item.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="需要转出的客户：">
          <el-button size="default" plain type="primary" @click="showWecomIframe(1)">请选择</el-button>
        </el-form-item>
        <el-table :data="tableData1.data" ref="multipleTable" stripe style="width: 100%; margin-bottom: 20px">
          <el-table-column label="企微用户ID" width="300" prop="externalUserId"></el-table-column>
          <el-table-column label="用户昵称" width="200" prop="wxName"></el-table-column>
          <el-table-column label="性别" width="100">
            <template v-slot="scope">
              <span v-if="scope.row.gender === 1">男</span>
              <span v-if="scope.row.gender === 2">女</span>
            </template>
          </el-table-column>
          <el-table-column label="客户联系人" min-width="180" prop="followUsersText"></el-table-column>
          <el-table-column label="添加时间" width="100" prop="createTime"> </el-table-column>
          <el-table-column fixed="right" label="操作" width="80">
            <template v-slot="scope">
              <el-button link type="primary" size="small" @click="deleteRow(scope.row.externalUserId, 1)">移除</el-button>
            </template>
          </el-table-column>
        </el-table>
        <div class="mg-pagination-box">
          <pagination v-model:page="tableData1.pageIndex" v-model:limit="tableData1.pageSize" :total="tableData1.totalCount" @pagination="doPagination1" />
        </div>
        <el-form-item label="需要转出的客户群：">
          <el-button size="default" plain type="primary" @click="showWecomIframe(2)">请选择</el-button>
        </el-form-item>
        <el-table :data="tableData2.data" ref="multipleTable" stripe style="width: 100%; margin-bottom: 20px">
          <el-table-column label="企微群ID" width="300" prop="chatId"></el-table-column>
          <el-table-column label="企微群名称" width="200" prop="name"></el-table-column>
          <el-table-column label="群主" width="100" prop="ownerName"></el-table-column>
          <el-table-column label="群人数" min-width="180">
            <template v-slot="scope">
              <span>{{ scope.row.currCustomerNum }}</span>
            </template>
          </el-table-column>
          <el-table-column label="客户备注" width="180" prop="remark"></el-table-column>
          <el-table-column fixed="right" label="操作" width="80">
            <template v-slot="scope">
              <el-button link type="primary" size="small" @click="deleteRow(scope.row.chatId, 2)">移除</el-button>
            </template>
          </el-table-column>
        </el-table>
        <div class="mg-pagination-box">
          <pagination v-model:page="tableData2.pageIndex" v-model:limit="tableData2.pageSize" :total="tableData2.totalCount" @pagination="doPagination2" />
        </div>
        <h3>接收方</h3>
        <el-form-item label="接收客户/客户群的客户联系人：" prop="takeoverUserid" label-width="250px">
          <el-select class="wd-320" v-model="formData.takeoverUserid" clearable filterable placeholder="请选择">
            <el-option v-for="item in optionsUser2" :key="item.id" :label="item.name" :value="item.id" />
          </el-select>
        </el-form-item>
      </el-form>
    </div>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="showModel = false">取消</el-button>
        <el-button type="primary" @click="submitFormData(formDataRef)">提交</el-button>
      </span>
    </template>
  </el-dialog>

  <el-dialog title="提示" v-model="showModel1" width="500px">
    <div>
      是否确定将客户/客户群分配给<span style="color: var(--el-color-primary)">{{ takeoverUserName }}</span>
    </div>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="showModel1 = false">取消</el-button>
        <el-button type="primary" :disabled="isSubmit" @click="handleSubmitData">提交</el-button>
      </span>
    </template>
  </el-dialog>

  <welcome-iframe :config-data="welcomeIframeData" @confirm="handleWelcomeIframeConfirm" @cancel="handleWelcomeIframeCancel"></welcome-iframe>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import Pagination from '@/components/Pagination/index.vue'
import welcomeIframe from '@/components/WelcomeIframe/index.vue'

import {
  transferCustomerApi,
  resignedTransferCustomerApi,
  getConcatDownListApi,
  getConcatDownList2Api,
  getCustomerFilterCustomerApi,
  getCustomerFilterGroupApi,
  checkTransferStatusApi,
} from '@/api/wecom/community'

const route = useRoute()
const formDataRef = ref<FormInstance>()
const mallID = ref(route.query.mallID || 0)
const showModel = ref(false)
const showModel1 = ref(false)
const isSubmit = ref(false)

const emit = defineEmits<{
  (e: 'confirm'): void
}>()

let welcomeIframeData = reactive({})
let welcomeIframeValue = ref(0)
let optionsUser: any = reactive([])
let optionsUser2: any = reactive([])
let modalType = ref(0)

let tableData1 = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  // listLoading: true,
})

let tableData2 = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  // listLoading: true,
})

// 在职,离职继承
let formData: any = reactive({
  mallId: 0,
  customerFilterConfigId: 0,
  groupFilterConfigId: 0,
  handoverUserid: '',
  removeChatIdList: [],
  removeUserid: [],
  takeoverUserid: '',
})

let takeoverUserName = ref('')

const formDataRules = reactive<FormRules>({
  handoverUserid: [{ required: true, message: '请输入需要转出客户/客户群的客户联系人', trigger: 'blur' }],
  takeoverUserid: [{ required: true, message: '请输入接收客户/客户群的客户联系人', trigger: 'blur' }],
})

const doPagination1 = (e: any) => {
  tableData1.pageIndex = e.page
  tableData1.pageSize = e.limit
  getData1()
}

const doPagination2 = (e: any) => {
  tableData2.pageIndex = e.page
  tableData2.pageSize = e.limit
  getData2()
}

const showData = async (id: number, value: number) => {
  const res: any = await checkTransferStatusApi({
    handoverUserid: id,
    mallId: mallID.value,
  })
  if (res.bizCode === 1) {
    if (value === 1) {
      modalType.value = 1
    } else if (value === 2) {
      modalType.value = 2
    }

    //数据重置
    formData.mallId = mallID.value
    formData.customerFilterConfigId = 0
    formData.groupFilterConfigId = 0
    formData.handoverUserid = id
    formData.removeChatIdList = []
    formData.removeUserid = []
    formData.takeoverUserid = ''

    tableData1.data = []
    tableData1.pageIndex = 1
    tableData1.pageSize = 10
    tableData1.totalCount = 0

    tableData2.data = []
    tableData2.pageIndex = 1
    tableData2.pageSize = 10
    tableData2.totalCount = 0

    showModel.value = true
  }
}

// 在职继承
const transferCustomerData = async () => {
  const res: any = await transferCustomerApi({
    ...formData,
  })
  if (res.bizCode === 1) {
    ElMessage({
      message: '保存成功',
      type: 'success',
    })
    showModel.value = false
    showModel1.value = false
    emit('confirm')
  }
  isSubmit.value = false
}

// 离职继承
const resignedTransferCustomerData = async () => {
  const res: any = await resignedTransferCustomerApi({
    ...formData,
  })
  if (res.bizCode === 1) {
    ElMessage({
      message: '保存成功',
      type: 'success',
    })
    showModel.value = false
    showModel1.value = false
    emit('confirm')
  }
  isSubmit.value = false
}

const validateValue = () => {
  if (formData.handoverUserid === formData.takeoverUserid) {
    ElMessage({
      message: '转出方客户联系人和转入方客户联系人不能相同',
      type: 'error',
    })
    return false
  }
  if (tableData1.totalCount === 0 && tableData2.totalCount === 0) {
    ElMessage({
      message: '转出客户和转出的客户群数据不能都为空',
      type: 'error',
    })
    return false
  }
  if (formData.customerFilterConfigId != 0 && tableData1.totalCount === 0) {
    if (formData.removeUserid.length) {
      ElMessage({
        message: '转出的客户不能全部移除，请重新配置',
        type: 'error',
      })
    } else {
      ElMessage({
        message: '转出的客户不能为空',
        type: 'error',
      })
    }
    return false
  }
  if (formData.groupFilterConfigId != 0 && tableData2.totalCount === 0) {
    if (formData.removeChatIdList.length) {
      ElMessage({
        message: '转出的客户群不能全部移除，请重新配置',
        type: 'error',
      })
    } else {
      ElMessage({
        message: '转出的客户群不能为空',
        type: 'error',
      })
    }
    return false
  }
  return true
}

const submitFormData = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      if (validateValue()) {
        showConfirmModal()
      }
    } else {
      console.log('error submit!', fields)
    }
  })
}

const showConfirmModal = () => {
  showModel1.value = true
  const item = optionsUser2.find((item: any) => item.id === formData.takeoverUserid)
  if (item) {
    takeoverUserName.value = item.name
  } else {
    takeoverUserName.value = ''
  }
}

const handleSubmitData = () => {
  if (isSubmit.value) return
  isSubmit.value = true
  if (modalType.value === 1) {
    transferCustomerData()
  } else if (modalType.value === 2) {
    resignedTransferCustomerData()
  }
}

// 获取客户联系人下拉列表
const getConcatDownListData = async () => {
  const res: any = await getConcatDownListApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data.map((item: any) => {
      return {
        id: item.qywxUserId,
        name: item.name,
      }
    })
    Object.assign(optionsUser, result)
  }
}

// 获取客户联系人下拉列表
const getConcatDownList2Data = async () => {
  const res: any = await getConcatDownList2Api({
    mallId: mallID.value,
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data.map((item: any) => {
      return {
        id: item.qywxUserId,
        name: item.name,
      }
    })
    Object.assign(optionsUser2, result)
  }
}

const showWecomIframe = (type: number) => {
  let id = 0
  if (type === 1) {
    id = formData.customerFilterConfigId
  } else if (type === 2) {
    id = formData.groupFilterConfigId
  }
  Object.assign(welcomeIframeData, {
    id,
    qywxUserIds: [formData.handoverUserid],
    businessCode: 'enterprisewx',
    businessName: '企业微信',
    iframeType: type,
  })
  welcomeIframeValue.value = type
}

const deleteRow = (id: number, type: number) => {
  if (type === 1) {
    formData.removeUserid = [...new Set([...formData.removeUserid, id])]
    tableData1.data = tableData1.data.filter((item: any) => item.externalUserId !== id)
    tableData1.totalCount -= 1
  } else if (type === 2) {
    formData.removeChatIdList = [...new Set([...formData.removeChatIdList, id])]
    tableData2.data = tableData2.data.filter((item: any) => item.chatId !== id)
    tableData2.totalCount -= 1
  }
}

// 查询联系人
const getData1 = async () => {
  const res: any = await getCustomerFilterCustomerApi({
    customerFilterConfigId: formData.customerFilterConfigId,
    pageIndex: tableData1.pageIndex,
    pageSize: tableData1.pageSize,
  })
  if (res.bizCode === 1) {
    const result = res.data?.data ? res.data.data : []
    const totalCount = res.data?.totalCount ? res.data.totalCount : 0
    result.forEach((item: any) => {
      if (item.followUsers) {
        item.followUsersText = item.followUsers.map((item: any) => item.corpUserName).join('；')
      } else {
        item.followUsersText = ''
      }
    })
    tableData1.data = result.filter((item: any) => !formData.removeUserid.includes(item.externalUserId))
    tableData1.totalCount = totalCount - formData.removeUserid.length
  } else {
    tableData1.data = []
    tableData1.totalCount = 0
  }
}

// 查询群
const getData2 = async () => {
  const res: any = await getCustomerFilterGroupApi({
    customerFilterConfigId: formData.groupFilterConfigId,
    pageIndex: tableData2.pageIndex,
    pageSize: tableData2.pageSize,
  })

  if (res.bizCode === 1) {
    const result = res.data?.data ? res.data.data : []
    const totalCount = res.data?.totalCount ? res.data.totalCount : 0
    result.forEach((item: any) => {
      if (item.followUsers) {
        item.followUsersText = item.followUsers.map((item: any) => item.corpUserName).join('；')
      } else {
        item.followUsersText = ''
      }
      if (!item.currCustomerNum) {
        item.currCustomerNum = 0
      }
      if (!item.maxCustomerNum) {
        item.maxCustomerNum = 500
      }
    })
    tableData2.data = result.filter((item: any) => !formData.removeChatIdList.includes(item.chatId))
    tableData2.totalCount = totalCount - formData.removeChatIdList.length
  } else {
    tableData2.data = []
    tableData2.totalCount = 0
  }
}

const handleWelcomeIframeConfirm = (id: any) => {
  if (welcomeIframeValue.value === 1) {
    formData.customerFilterConfigId = id
    formData.removeUserid = []
    getData1()
  } else if (welcomeIframeValue.value === 2) {
    formData.groupFilterConfigId = id
    formData.removeChatIdList = []
    getData2()
  }
}

const handleWelcomeIframeCancel = () => {
  for (let i in welcomeIframeData) {
    delete welcomeIframeData[i]
  }
  welcomeIframe.value = 0
}

onMounted(() => {
  getConcatDownListData()
  getConcatDownList2Data()
})

defineExpose({
  showData,
})
</script>

<style lang="scss"></style>
