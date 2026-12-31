<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="130px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="商户名称：" prop="shopName">
                <el-input class="wd-320" v-model="searchForm.shopName" clearable placeholder="请输入商户名称" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="是否绑定上下游：" prop="hasBind">
                <el-select v-model="searchForm.hasBind" class="wd-320" style="max-width: 100%" clearable placeholder="请选择">
                  <el-option :value="true" label="是"></el-option>
                  <el-option :value="false" label="否"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <!-- <el-col :span="8">
              <el-form-item label="是否绑定小程序：" prop="C">
                <el-select v-model="searchForm.hasBindApplets" class="wd-320" style="max-width: 100%" clearable placeholder="请选择">
                  <el-option :value="true" label="是"></el-option>
                  <el-option :value="false" label="否"></el-option>
                </el-select>
              </el-form-item>
            </el-col> -->
          </el-row>
          <el-form-item>
            <el-button size="default" plain type="primary" style="margin-right: 15px" @click="submitForm" :icon="Search">查询</el-button>
            <el-button size="default" plain type="default" @click="resetForm(searchFormRef)">重置</el-button>
          </el-form-item>
        </el-form>
      </div>

      <div class="mg-operation-box">
        <el-button plain type="primary" style="margin-right: 15px" @click="editContent(-1, null)">绑定上下游关系</el-button>
        <el-button plain type="default" @click="editContent(3, null)">批量客服账号下发</el-button>
        <!-- <el-button plain type="default" @click="editContent(4, null)">更新下游通信录</el-button> -->
      </div>

      <div class="mg-result-box">
        <el-table :data="tableData.data" ref="multipleTable" stripe style="width: 1200px; max-width: 100%">
          <el-table-column label="编号" width="100" prop="id"></el-table-column>
          <el-table-column label="商户ID" width="180" prop="shopId"></el-table-column>
          <el-table-column label="商户名称" width="180" prop="shopName"> </el-table-column>
          <el-table-column label="企微公司名称" width="180" prop="corpName"> </el-table-column>
          <el-table-column label="是否绑定上下游" width="180">
            <template v-slot="scope">
              {{ scope.row.hasBind ? '绑定' : '未绑定' }}
            </template>
          </el-table-column>
          <el-table-column label="客服账号使用情况" width="150" prop="serviceUseage">
            <template v-slot="scope">
              <el-button link type="primary" size="small">{{ scope.row.serviceUseage }}</el-button>
            </template>
          </el-table-column>
          <el-table-column fixed="right" label="操作" min-width="200">
            <template v-slot="scope">
              <template v-if="checkPermission(qyPermisstion.CorpChainBind)">
                <template v-if="scope.row.hasBind">
                  <el-popconfirm title="是否解绑关联关系？" confirm-button-text="解绑" cancel-button-text="取消" @confirm="editContent(0, scope)">
                    <template #reference>
                      <el-button link type="primary" size="small">解绑关联关系</el-button>
                    </template>
                  </el-popconfirm>
                  <el-button link type="primary" size="small" @click="editContent(2, scope)">分配客服账号</el-button>
                </template>
                <template v-else>
                  <el-button link type="primary" size="small" @click="editContent(1, scope)">关联上下游</el-button>
                </template>
              </template>
            </template>
          </el-table-column>
        </el-table>
      </div>

      <div class="mg-pagination-box">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </div>

      <el-dialog width="800px" title="选择上下游企业" v-model="showModel" @close="singleClose">
        <el-radio-group v-model="singleValue" style="width: 100%">
          <el-table ref="singleTableRef" :data="tableData2.data" style="width: 100%" @row-click="rowClick" stripe>
            <el-table-column label="编号" width="100">
              <template v-slot="scope">
                <el-radio :label="scope.row.corpId">{{ '' }}</el-radio>
              </template>
            </el-table-column>
            <el-table-column label="企微公司ID" prop="corpId"></el-table-column>
            <el-table-column label="企微名称" prop="corpName"></el-table-column>
          </el-table>
        </el-radio-group>
        <template #footer>
          <span class="dialog-footer">
            <el-button @click="showModel = false">取消</el-button>
            <el-button type="primary" :disabled="isSubmit" @click="saveData">提交</el-button>
          </span>
        </template>
      </el-dialog>

      <el-dialog width="800px" title="分配客服账号" v-model="showModel2" @close="beforeClose(formDataRef)">
        <el-form ref="formDataRef" :model="formData" :rules="formDataRules" label-width="170px" hide-required-asterisk>
          <el-form-item label="商户名称：" prop="shopName"> {{ formData.shopName }} </el-form-item>
          <el-form-item label="已有客服账号数：" prop="kfAccountNum"> {{ formData.kfAccountNum || 0 }} </el-form-item>
          <el-form-item label="已激活客服账号数：" prop="kfActiveAccountNum"> {{ formData.kfActiveAccountNum || 0 }} </el-form-item>
          <el-form-item class="el-form-item--custom" label="分配客服账号数：" prop="kfAccountNum1">
            <el-input class="wd-320" v-model="formData.kfAccountNum1" clearable placeholder="请输入基础账号数量" />
          </el-form-item>
          <el-form-item label="">
            <template v-if="formData.remainderExternalAccount > 5">
              <div class="el-form-item--help">剩余可分配客服账号数：{{ formData.remainderExternalAccount }}个</div>
            </template>
            <div v-else>
              <div class="el-form-item--help">剩余可分配客服账号数：{{ formData.remainderExternalAccount }}个</div>
              <div style="color: var(--el-color-danger)">客服账号即将耗尽，请联系运营经理购买</div>
            </div>
          </el-form-item>
        </el-form>
        <template #footer>
          <span class="dialog-footer">
            <el-button @click="showModel2 = false">取消</el-button>
            <el-button type="primary" :disabled="isSubmit2" @click="saveData2(formDataRef)">提交</el-button>
          </span>
        </template>
      </el-dialog>

      <el-dialog width="800px" title="批量分配客服账号" v-model="showModel3" @close="beforeClose3(formData1Ref)">
        <div>
          <el-table :data="tableData3.data" ref="multipleTableRef" @selection-change="handleSelectionChange" style="width: 100%">
            <el-table-column type="selection" label="全选" width="100"></el-table-column>
            <el-table-column label="企微公司ID" prop="corpId"></el-table-column>
            <el-table-column label="企微名称" prop="corpName"> </el-table-column>
            <el-table-column label="商户名称" prop="shopName"> </el-table-column>
          </el-table>
          <div class="mg-pagination-box">
            <pagination v-model:page="tableData3.pageIndex" v-model:limit="tableData3.pageSize" :total="tableData3.totalCount" @pagination="doPagination3" />
          </div>
        </div>
        <div style="margin-top: 20px">
          <el-form ref="formData1Ref" label-position="top" :model="formData1" :rules="formData1Rules" label-width="0" hide-required-asterisk>
            <el-form-item label="下发客服账号数：" prop="kfAccountNum1">
              <el-input class="wd-320" v-model="formData1.kfAccountNum1" clearable placeholder="请输入下发客服账号数" />
            </el-form-item>
            <!-- <el-form-item label=""> 剩余可分配客服账号数：{{ formData1.remainderExternalAccount }}个 </el-form-item> -->
            <el-form-item label="">
              <template v-if="formData.remainderExternalAccount > 5">
                <div class="el-form-item--help">剩余可分配客服账号数：{{ formData1.remainderExternalAccount }}个</div>
              </template>
              <div v-else>
                <div class="el-form-item--help">剩余可分配客服账号数：{{ formData1.remainderExternalAccount }}个</div>
                <div style="color: var(--el-color-danger)">客服账号即将耗尽，请联系运营经理购买</div>
              </div>
            </el-form-item>
          </el-form>
        </div>
        <template #footer>
          <span class="dialog-footer">
            <el-button @click="showModel3 = false">取消</el-button>
            <el-button type="primary" :disabled="isSubmit3" @click="saveData3(formData1Ref)">提交</el-button>
          </span>
        </template>
      </el-dialog>

      <el-dialog width="800px" title="邀请上下游" v-model="showModel4">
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
            <p>2.创建企微上下游</p>
            <img src="/@pic/sp_mall/73bci221-616c-4907-bb2b-43c2dfd78dc7.png" alt="" style="max-width: 100%; margin-top: 10px" />
          </div>
          <div style="margin-top: 30px">
            <p>3.邀请商户成为下游企业</p>
            <img src="/@pic/sp_mall/7abdia90-56be-44d7-b4bb-7476ed011f4a.png" alt="" style="max-width: 100%; margin-top: 10px" />
          </div>
          <div style="margin-top: 30px">
            <p>4.向商户分配企微管家应用</p>
          </div>
        </div>
        <template #footer>
          <span class="dialog-footer">
            <el-button type="primary" @click="showModel4 = false">确定</el-button>
          </span>
        </template>
      </el-dialog>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive, nextTick } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElTable, ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import Pagination from '@/components/Pagination/index.vue'
import { Search } from '@element-plus/icons-vue'
import {
  CorpChainList,
  CorpChainGetDownstreamList,
  CorpChainBind,
  CorpChainUnbind,
  shareCorpKfAccountApi,
  getCorpChainInfoApi,
  updateCorpChainPersonListApi,
} from '@/api/wecom/base'

const route = useRoute()
const use_Router = useRouter()

const mallID = ref(route.query.mallID || 0)
const showModel = ref(false)
const showModel2 = ref(false)
const showModel3 = ref(false)
const showModel4 = ref(false)
const searchFormRef = ref<FormInstance>()
const formDataRef = ref<FormInstance>()
const formData1Ref = ref<FormInstance>()
const multipleTableRef = ref<InstanceType<typeof ElTable>>()
const singleValue: any = ref('')
const singleTableRef = ref<InstanceType<typeof ElTable>>()
const isSubmit = ref(false)
const isSubmit2 = ref(false)
const isSubmit3 = ref(false)

let formData: any = reactive({})

let formData1 = reactive({
  ids: [],
  kfAccountNum1: '',
  remainderExternalAccount: 0,
})

let searchForm = reactive({
  shopName: '',
  hasBind: '',
  // hasBindApplets: '',
})

let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  listLoading: true,
})

let tableData2 = reactive({
  data: [],
})

let tableData3 = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  // listLoading: true,
})

const formDataRules = reactive<FormRules>({
  kfAccountNum1: [{ required: true, message: '请输入基础账号数量', trigger: 'change' }],
})

const formData1Rules = reactive<FormRules>({
  kfAccountNum1: [{ required: true, message: '请输入基础账号数量', trigger: 'change' }],
})

const getData = async () => {
  const res: any = await CorpChainList({
    mallId: mallID.value,
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
    ...searchForm,
  })

  if (res.bizCode === 1) {
    if (res.data) {
      let list = res.data.data
      list.forEach((element: any) => {
        if (element.customerServiceNum > 0 && element.activeCusServiceNum >= 0) {
          element.serviceUseage = element.activeCusServiceNum + '/' + element.customerServiceNum
        }
      })
      Object.assign(tableData, {
        data: list || [],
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

const getCorpData = async (cb: any) => {
  const res: any = await CorpChainList({
    mallId: mallID.value,
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
    hasBind: true,
  })

  if (res.bizCode === 1) {
    if (res.data?.data?.length) {
      Object.assign(tableData3, {
        data: res.data.data,
        totalCount: res.data.totalCount,
      })
      cb && cb()
    } else {
      ElMessage({
        message: '暂无数据',
        type: 'warning',
      })
    }
  } else {
    Object.assign(tableData3, {
      data: [],
      totalCount: 0,
    })
    cb && cb()
  }
}

const getDownstreamList = async (rowData: any, cb: any) => {
  const res: any = await CorpChainGetDownstreamList({
    mallId: mallID.value,
  })
  if (res.bizCode === 1) {
    if (res.data) {
      const result: any = res.data.map((item: any) => {
        return {
          id: rowData.id,
          shopId: rowData.shopId,
          agentId: item.agentId,
          corpId: item.corpId,
          corpName: item.corpName,
        }
      })
      Object.assign(tableData2, {
        data: result,
      })
      cb && cb()
    } else {
      ElMessage({
        message: '暂无数据',
        type: 'warning',
      })
    }
  }
}

const corpChainUnbind = async (id: any) => {
  const res: any = await CorpChainUnbind({
    id,
  })
  if (res.bizCode === 1) {
    ElMessage({
      message: '解绑成功',
      type: 'success',
    })
    submitForm()
  }
}

// 分配账号
const shareCorpKfAccount = async ({ ids = 0, kfAccountNum = '' }: { ids: any; kfAccountNum: any }, cb: any, cb2: any) => {
  if (!ids.length) {
    ElMessage({
      message: '请选择上下游企业',
      type: 'error',
    })
    return
  }
  const res: any = await shareCorpKfAccountApi({
    ids,
    kfAccountNum,
  })
  if (res.bizCode === 1) {
    cb && cb()
  }
  cb2 && cb2()
}

// 绑定上下游账号
const bindCorp = async (value: any) => {
  if (isSubmit.value) return
  isSubmit.value = true
  const { id, agentId, shopId, corpId, corpName } = value
  const res: any = await CorpChainBind({
    mallId: mallID.value,
    id,
    agentId,
    shopId,
    corpId,
    corpName,
  })
  if (res.bizCode === 1) {
    ElMessage({
      message: '关联成功',
      type: 'success',
    })
    submitForm()
    showModel.value = false
  }
  isSubmit.value = false
}

// 标记选中行
const markSelectRow = async () => {
  if (tableData3.data.length) {
    await nextTick()
    const markData = tableData3.data.filter((item2: any) => formData1.ids.find((item: any) => item === item2.id))
    if (markData) {
      toggleSelection(markData)
    }
  }
}

const submitForm = () => {
  tableData.pageIndex = 1
  getData()
}

const resetForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  formEl.resetFields()
  submitForm()
}

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getData()
}

const doPagination3 = (e: any) => {
  tableData3.pageIndex = e.page
  tableData3.pageSize = e.limit
  getCorpData(() => {
    markSelectRow()
  })
}

const saveData = async () => {
  if (!singleValue.value) {
    ElMessage({
      message: '请选择上下游企业',
      type: 'error',
    })
  } else {
    const selectItem = tableData2.data.find((item: any) => item.corpId === singleValue.value)
    bindCorp(selectItem)
  }
}

const saveData2 = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      if (isSubmit2.value) return
      isSubmit2.value = true
      shareCorpKfAccount(
        {
          ids: [formData.id],
          kfAccountNum: formData.kfAccountNum1,
        },
        () => {
          // ElMessage({
          //   message: '分配成功',
          //   type: 'success',
          // })
          submitForm()
          ElMessage({
            message: `客服账号（互通账号）${formData.kfAccountNum1}个，可用于向商户进行客服账号分配`,
            type: 'success',
            showClose: true,
            duration: 0,
            'custom-class': 'custom-message-class',
          })
        },
        () => {
          isSubmit2.value = false
        }
      )
      console.log('submit!')
    } else {
      console.log('error submit!', fields)
    }
  })
}

const saveData3 = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      if (isSubmit3.value) return
      isSubmit3.value = true
      shareCorpKfAccount(
        {
          ids: formData1.ids,
          kfAccountNum: formData1.kfAccountNum1,
        },
        () => {
          submitForm()
          ElMessage({
            message: `客服账号（互通账号）${formData1.kfAccountNum1}个，可用于向商户进行客服账号分配`,
            type: 'success',
            showClose: true,
            duration: 0,
            'custom-class': 'custom-message-class',
          })
        },
        () => {
          isSubmit3.value = false
        }
      )
      console.log('submit!')
    } else {
      console.log('error submit!', fields)
    }
  })
}

const handleSelectionChange = (val: any) => {
  formData1.ids = val.map((item: any) => item.id)
}

// 更新上下游通信录
const updateCorpChainPersonList = async () => {
  const res: any = await updateCorpChainPersonListApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1) {
    ElMessage({
      message: '更新成功',
      type: 'success',
    })
  }
}

// 获取企业信息
const getCorpChainInfo = async (id: number, cb: any) => {
  const res: any = await getCorpChainInfoApi({
    id,
  })
  if (res.bizCode === 1 && res.data) {
    cb && cb(res)
  }
}

const editContent = (type: number, scope: any) => {
  if (type === -1) {
    // 绑定上下游
    showModel4.value = true
  } else if (type === 0) {
    // 解绑关联关系
    corpChainUnbind(scope.row.id)
  } else if (type === 1) {
    // 关联上下游
    getDownstreamList({ id: scope.row.id, shopId: scope.row.shopId }, () => {
      showModel.value = true
    })
  } else if (type === 2) {
    // 分配客服账号
    if (!scope.row.id) {
      ElMessage({
        message: '商户id为null',
        type: 'error',
      })
      return
    }
    getCorpChainInfo(scope.row.id, (res: any) => {
      Object.assign(formData, { ...res.data, kfAccountNum1: '' })
      showModel2.value = true
    })
  } else if (type === 3) {
    // 批量分配客服账号
    getCorpData(() => {
      if (tableData3.data.length) {
        getCorpChainInfo(tableData3.data[0].id, (res: any) => {
          Object.assign(formData1, {
            ids: [],
            kfAccountNum1: '',
            remainderExternalAccount: res.data.remainderExternalAccount,
          })
          showModel3.value = true
        })
      }
    })
  } else if (type === 4) {
    // 更新下游通信录
    updateCorpChainPersonList()
  }
}

const rowClick = (row: any) => {
  singleValue.value = row.corpId
}

const singleClose = () => {
  singleValue.value = ''
}

const beforeClose = (formEl: FormInstance | undefined) => {
  if (!formEl) return
  formEl.resetFields()
}

const beforeClose3 = (formEl: FormInstance | undefined) => {
  if (!formEl) return
  formEl.resetFields()
}

const toggleSelection = (rows?: any) => {
  if (rows) {
    rows.forEach((row: any) => {
      multipleTableRef.value!.toggleRowSelection(row, undefined)
    })
  } else {
    multipleTableRef.value!.clearSelection()
  }
}

onMounted(() => {
  getData()
})
</script>

<style lang="scss">
.custom-message-class {
  z-index: 20000 !important;
}
</style>
