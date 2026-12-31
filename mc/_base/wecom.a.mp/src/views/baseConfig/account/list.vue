<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="130px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="账号ID：" prop="qywxUserIds">
                <el-select
                  class="wd-320"
                  v-model="searchForm.qywxUserIds"
                  clearable
                  multiple
                  filterable
                  default-first-option
                  :reserve-keyword="false"
                  placeholder="请选择"
                >
                  <el-option v-for="item in optionsCorpUser" :key="item.id" :label="item.name" :value="item.id" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="姓名：" prop="name">
                <el-input class="wd-320" v-model="searchForm.name" clearable placeholder="请输入姓名" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="在职状态：" prop="positionStatus">
                <el-select v-model="searchForm.positionStatus" class="wd-320" style="max-width: 100%" placeholder="请选择在职状态">
                  <el-option v-for="(item, index) in statusList" :key="item.ID" :value="item.ID" :label="item.Name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="角色类型：" prop="roleId">
                <el-select v-model="searchForm.roleId" class="wd-320" style="max-width: 100%" placeholder="请选择角色类型">
                  <el-option v-for="(item, index) in typeList" :key="item.ID" :value="item.ID" :label="item.Name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="关联后台账号：" prop="bindUserName">
                <el-input class="wd-320" v-model="searchForm.bindUserName" clearable placeholder="请输入关联后台账号" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="账号状态：" prop="activeStatus">
                <el-select v-model="searchForm.activeStatus" class="wd-320" style="max-width: 100%" placeholder="请选择">
                  <el-option v-for="(item, index) in accountStatusList" :key="item.ID" :value="item.ID" :label="item.Name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="default" plain type="primary" @click="submitSearchForm" :icon="Search">查询</el-button>
            <el-button size="default" plain type="default" @click="resetForm(searchFormRef)">重置</el-button>
          </el-form-item>
        </el-form>
      </div>

      <div class="mg-operation-box">
        <el-button plain type="primary" @click="showModel4 = true">配置外部联系人权限</el-button>
        <async-button type="4"></async-button>
      </div>

      <div class="mg-result-box">
        <el-table :data="tableData.data" ref="multipleTable" stripe>
          <el-table-column label="账号ID" width="300" prop="qywxUserId"></el-table-column>
          <el-table-column label="姓名" width="180" prop="name"></el-table-column>
          <el-table-column label="部门" width="250" prop="department"></el-table-column>
          <el-table-column label="职务" width="180" prop="position"></el-table-column>
          <el-table-column label="负责客户数" width="180" prop="customerCount"></el-table-column>
          <el-table-column label="负责客户群数" width="180" prop="customerGroupCount"></el-table-column>
          <el-table-column label="在职状态" width="100">
            <template v-slot="scope">
              {{ getPositionStatusStr(scope.row.positionStatus) }}
            </template>
          </el-table-column>
          <el-table-column label="角色类型" width="180" prop="roleName"></el-table-column>
          <el-table-column label="绑定后台账号" width="180" prop="bindUserName"></el-table-column>
          <el-table-column label="账号到期时间" width="180" prop="expireTime"></el-table-column>
          <el-table-column label="账号状态" width="180">
            <template v-slot="scope">
              {{ getActiveStatusStr(scope.row.activeStatus) }}
            </template>
          </el-table-column>
          <el-table-column fixed="right" label="操作" min-width="200">
            <template v-slot="scope">
              <el-button link type="primary" size="small" v-if="scope.row.activeStatus == 5" @click="updateStatus(0, scope.row.id)">激活</el-button>
              <template v-if="checkPermission(qyPermisstion.UpdateUserStatus)">
                <el-button link type="primary" size="small" v-if="scope.row.activeStatus == 2" @click="updateStatus(1, scope.row.id)">启用</el-button>
                <el-button link type="primary" size="small" v-if="scope.row.activeStatus == 4" @click="updateStatus(2, scope.row.id)">停用</el-button>
              </template>
              <template v-if="checkPermission(qyPermisstion.UpdateUserRole)">
                <el-button link type="primary" size="small" v-if="scope.row.activeStatus != 3" @click="roleConfig(scope.row)">角色配置</el-button>
              </template>
              <!-- 大悦城隐藏 -->
              <!-- <el-button
                link
                type="primary"
                size="small"
                v-if="scope.row.activeStatus == 3 || scope.row.activeStatus == 4"
                @click="accountHandover(scope.row.qywxUserId)"
                >账号移交</el-button
              > -->
            </template>
          </el-table-column>
        </el-table>
      </div>

      <div class="mg-pagination-box">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </div>

      <el-dialog title="角色配置" v-model="showModel" width="500px" @close="saveCancel">
        <el-checkbox-group v-model="checkList" text-color="#000">
          <el-checkbox v-for="(item, index) in userRoleList" :key="item.id" class="custom-checkbox" :label="item"
            >{{ item.name }}：{{ item.desc }}
            <el-button v-if="false" link type="warning" size="small">{{ item.tip }}</el-button>
          </el-checkbox>
        </el-checkbox-group>
        <div style="margin-top: 15px" v-if="false">
          注意：分配角色会消耗互通账号额度，选择多个角色仅消耗一个账号额度
          <el-button link type="primary" size="small"
            >剩余可激活基础账号额度{{ accountConfig.accountOne }}；剩余互通账号额度{{ accountConfig.accountTwo }}</el-button
          >
        </div>
        <template #footer>
          <span class="dialog-footer">
            <el-button @click="saveCancel">取消</el-button>
            <el-button type="primary" :disabled="isSubmit" @click="saveData">提交</el-button>
          </span>
        </template>
      </el-dialog>

      <el-dialog title="账号管理" v-model="showModel2" width="500px">
        <div>
          激活账号后，将扣减互通/基础账号额度
          <el-button link type="primary" size="small"
            >剩余可激活基础账号额度{{ accountConfig.accountOne }}；剩余互通账号额度{{ accountConfig.accountTwo }}</el-button
          >
        </div>
        <template #footer>
          <span class="dialog-footer">
            <el-button @click="showModel2 = false">取消</el-button>
            <el-button type="primary" :disabled="isSubmit2" @click="saveData2">提交</el-button>
          </span>
        </template>
      </el-dialog>

      <el-dialog title="账号管理" v-model="showModel3" width="500px">
        <div>{{ modalType == 1 ? '确认是否启用账号' : '确认是否停用账号' }}</div>
        <template #footer>
          <span class="dialog-footer">
            <el-button @click="showModel3 = false">取消</el-button>
            <el-button type="primary" :disabled="isSubmit3" @click="saveData3">提交</el-button>
          </span>
        </template>
      </el-dialog>

      <el-dialog title="配置外部联系人权限" v-model="showModel4" width="800px">
        <div style="max-height: 60vh; overflow-y: auto">
          <div>
            <p>
              1.登录<el-link
                style="vertical-align: text-bottom"
                type="primary"
                href="https://work.weixin.qq.com/wework_admin/loginpage_wx?from=myhome"
                target="blank"
                >企业微信后台</el-link
              >
            </p>
          </div>
          <div style="margin-top: 30px">
            <p>2.添加客户联系人</p>
            <span>手机端：</span>
            <span>【工作台->客户联系->配置->使用范围和管理规则】</span>
            <img src="/@pic/sp_mall/76f309e5-cfb3-4c15-b3c8-e27d06cb5d6e.png" alt="" style="max-width: 100%; margin: 10px 0" />
            <span style="margin-top: 20px">web端：</span>
            <span>【客户与上下游->客户联系->权限配置->客户联系和客户群】</span>
            <img src="/@pic/sp_mall/71f80395-da6d-4e7f-a198-46326167eccf.png" alt="" style="max-width: 100%; margin-top: 10px" />
          </div>
        </div>
        <template #footer>
          <span class="dialog-footer">
            <el-button type="primary" @click="showModel4 = false">确定</el-button>
          </span>
        </template>
      </el-dialog>

      <el-dialog title="账号移交功能" v-model="showModel5" width="700px">
        <el-form ref="formDataRef" :model="formData" :rules="formDataRules" label-width="250px" size="large">
          <h2>转出方</h2>
          <el-form-item label="需要移交账号许可的客户联系人：" prop="transferOutUserId">
            <el-select class="wd-320" v-model="formData.transferOutUserId" clearable filterable disabled placeholder="请选择">
              <el-option v-for="item in optionsCorpUser" :key="item.id" :label="item.name" :value="item.id" />
            </el-select>
          </el-form-item>
          <h2>接收方</h2>
          <el-form-item label="接收账号许可的客户联系人：" prop="receiveUserId">
            <el-select class="wd-320" v-model="formData.receiveUserId" clearable filterable placeholder="请选择">
              <el-option v-for="item in optionsCorpUser" :key="item.id" :label="item.name" :value="item.id" />
            </el-select>
          </el-form-item>
        </el-form>
        <template #footer>
          <span class="dialog-footer">
            <el-button type="primary" :disabled="isSubmit4" @click="submitForm(formDataRef)">确定</el-button>
          </span>
        </template>
      </el-dialog>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import type { FormInstance, FormRules } from 'element-plus'
import Pagination from '@/components/Pagination/index.vue'
import AsyncButton from '@/components/AsyncButton/index.vue'
import { Search } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import { getCorpUserList, CorpUserUpdateRole, GetCorpUserRole, CorpUserActive, CorpUserUpdateStatus, TransferCorpUser } from '@/api/wecom/base'
import { getCorpUserDownListApi } from '@/api/wecom/community'
import { configGetByMallId } from '@/api/wecom/account'

const route = useRoute()
const searchFormRef = ref<FormInstance>()
const formDataRef = ref<FormInstance>()
const mallID = ref(route.query.mallID || route.query.cbId || 0)
const showModel = ref(false)
const showModel2 = ref(false)
const showModel3 = ref(false)
const showModel4 = ref(false)
const showModel5 = ref(false)
const checkList = ref([])
const userRoleList: any = ref([])
const isSubmit = ref(false)
const isSubmit2 = ref(false)
const isSubmit3 = ref(false)
const isSubmit4 = ref(false)
const accountConfig = ref({
  accountOne: '',
  accountTwo: '',
})
let optionsCorpUser: any = reactive([])

const statusList = ref([
  {
    Name: '全部',
    ID: 0,
  },
  {
    Name: '在职',
    ID: 1,
  },
  {
    Name: '离职',
    ID: 2,
  },
])

const accountStatusList = ref([
  {
    Name: '全部',
    ID: 0,
  },
  {
    Name: '未配置',
    ID: 1,
  },
  {
    Name: '未启用',
    ID: 2,
  },
  {
    Name: '激活中',
    ID: 3,
  },
  {
    Name: '已启用',
    ID: 4,
  },
  {
    Name: '已到期',
    ID: 5,
  },
])

const typeList = ref([
  {
    Name: '全部',
    ID: 0,
  },
])

let searchForm = reactive({
  qywxUserIds: [],
  name: '',
  positionStatus: '',
  roleId: '',
  bindUserName: '',
  activeStatus: '',
})

let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  listLoading: true,
})

let formData = reactive({
  mallId: mallID.value,
  transferOutUserId: '',
  receiveUserId: '',
})

const formDataRules = reactive<FormRules>({
  receiveUserId: [{ required: true, message: '请选择接收账号许可的客户联系人', trigger: 'change' }],
})

let modalType = ref(-1)
let rowId = ref('')

const getActiveStatusStr = (activeStatus: any) => {
  switch (activeStatus) {
    case 1:
      return '未配置'
    case 2:
      return '未启用'
    case 3:
      return '激活中'
    case 4:
      return '已启用'
    case 5:
      return '已到期'
    default:
      return ''
  }
}

const getPositionStatusStr = (activeStatus: any) => {
  switch (activeStatus) {
    case 1:
      return '在职'
    case 2:
      return '离职'
    default:
      return ''
  }
}

const getData = async () => {
  const res: any = await getCorpUserList({
    mallId: mallID.value,
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
    ...searchForm,
  })

  if (res.bizCode === 1) {
    if (res.data) {
      const list = res.data.data || []
      Object.assign(tableData, {
        data: list,
        totalCount: res.data.totalCount,
      })
    }
  } else {
    Object.assign(tableData, {
      data: [],
      totalCount: 0,
    })
  }
}

const submitSearchForm = () => {
  getData()
}

const resetForm = (formEl: FormInstance | undefined) => {
  if (!formEl) return
  formEl.resetFields()
}

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getData()
}

const updateStatus = (type: number, id: string) => {
  rowId.value = id
  modalType.value = type
  if (type === 0) {
    // 激活
    showModel2.value = true
  } else if (type === 1) {
    // 启用
    showModel3.value = true
  } else if (type === 2) {
    // 停用
    showModel3.value = true
  }
}

const roleConfig = (row: any) => {
  rowId.value = row.id
  const roleNames = row.roleName ? (row.roleName.search(',') != -1 ? row.roleName.split(',') : [row.roleName]) : []
  if (roleNames.length > 0) {
    userRoleList.value.forEach((element: any) => {
      roleNames.forEach((ele: any) => {
        if (ele == element.name) {
          checkList.value.push(element)
        }
      })
    })
  }
  showModel.value = true
}

const saveCancel = () => {
  checkList.value = []
  showModel.value = false
}

const saveData = async () => {
  if (isSubmit.value) return
  isSubmit.value = true

  let roleIdList: any[] = []
  let roleName = ''
  checkList.value.forEach((element) => {
    roleIdList.push(element.id)
    roleName += element.name + ','
  })
  roleName = roleName.substring(0, roleName.lastIndexOf(','))
  const res: any = await CorpUserUpdateRole({
    id: rowId.value,
    roleIdList: roleIdList,
    roleName: roleName,
  })

  if (res.bizCode === 1) {
    getData()
  }
  checkList.value = []
  showModel.value = false

  isSubmit.value = false
}
const saveData2 = async () => {
  if (isSubmit2.value) return
  isSubmit2.value = true

  const res: any = await CorpUserActive({
    mallId: mallID.value,
    userId: rowId.value,
  })
  if (res.bizCode === 1) {
    showModel2.value = false
    showModel3.value = false
    getData()
  }

  isSubmit2.value = false
}
const saveData3 = async () => {
  if (modalType.value == 1) {
    saveData2()
    return
  }

  if (isSubmit3.value) return
  isSubmit3.value = true

  const res: any = await CorpUserUpdateStatus({
    id: rowId.value,
    status: 2,
  })
  if (res.bizCode === 1) {
    showModel3.value = false
    getData()
  }

  isSubmit3.value = false
}

const getCorpUserRole = async () => {
  const res: any = await GetCorpUserRole({})
  if (res.bizCode === 1) {
    if (res.data) {
      userRoleList.value = res.data
      userRoleList.value.forEach((ele: { name: any; id: any }) => {
        ele.tip = ele.name == '活动策划' ? '（需激活基础账号）' : '（需开通互通账号）'
        typeList.value.push({
          Name: ele.name,
          ID: ele.id,
        })
      })
    }
  }
}

const getConfigGetByMallId = async () => {
  const res: any = await configGetByMallId({
    mallId: mallID.value,
  })
  if (res.bizCode === 1 && res.data) {
    const remainderBaseAccount = res.data.remainderBaseAccount ? res.data.remainderBaseAccount : 0
    const remainderExternalAccount = res.data.remainderExternalAccount ? res.data.remainderExternalAccount : 0
    const usedBaseAccount = res.data.usedBaseAccount ? res.data.usedBaseAccount : 0
    const usedExternalAccount = res.data.usedExternalAccount ? res.data.usedExternalAccount : 0
    const accountOne = remainderBaseAccount + '/' + (remainderBaseAccount + usedBaseAccount)
    const accountTwo = remainderExternalAccount + '/' + (remainderExternalAccount + usedExternalAccount)
    accountConfig.value.accountOne = accountOne
    accountConfig.value.accountTwo = accountTwo
  }
}

// 获取企微客户下拉列表
const getCorpUserDownList = async () => {
  const res: any = await getCorpUserDownListApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data.map((item: any) => {
      return {
        id: item.qywxUserId,
        name: item.name,
      }
    })
    Object.assign(optionsCorpUser, result)
  }
}

// 账号移交
const accountHandover = (qywxUserId: any) => {
  formData.transferOutUserId = qywxUserId
  formData.receiveUserId = ''
  showModel5.value = true
}

// 提交表单
const submitForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      console.log('submit!')
      saveTransfer()
    } else {
      console.log('error submit!', fields)
    }
  })
}

// 保存账号移交数据
const saveTransfer = async () => {
  if (isSubmit4.value) return
  isSubmit4.value = true

  const res: any = await TransferCorpUser({
    ...formData,
  })

  if (res.bizCode === 1) {
    showModel5.value = false
    ElMessage.success({ message: '提交成功' })
    getData()
  }

  isSubmit4.value = false
}

onMounted(() => {
  getData()
  getCorpUserRole()
  getConfigGetByMallId()
  getCorpUserDownList()
})
</script>

<style></style>
