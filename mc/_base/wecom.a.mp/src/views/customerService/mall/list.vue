<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="170px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="客服ID：" prop="id">
                <el-input class="wd-320" v-model="searchForm.id" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="客服名称：" prop="name">
                <el-input class="wd-320" v-model="searchForm.name" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="接待员：" prop="receptionIds">
                <el-select v-model="searchForm.receptionIds" class="wd-320" style="max-width: 100%" clearable filterable multiple placeholder="请选择">
                  <el-option v-for="(item, index) in optionsReception" :key="item.id" :value="item.id" :label="item.name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="应用场景：" prop="scene">
                <el-select v-model="searchForm.scene" class="wd-320" style="max-width: 100%" placeholder="请选择">
                  <el-option v-for="(item, index) in optionsScene" :key="item.id" :value="item.id" :label="item.name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="客服类型：" prop="kfType">
                <el-select v-model="searchForm.kfType" class="wd-320" style="max-width: 100%" placeholder="请选择">
                  <el-option v-for="(item, index) in optionsType" :key="item.id" :value="item.id" :label="item.name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="所属商户：" prop="shopName">
                <el-input class="wd-320" v-model="searchForm.shopName" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="default" plain type="primary" @click="submitForm" :icon="Search">查询</el-button>
            <el-button size="default" plain type="default" @click="resetForm(searchFormRef)">重置</el-button>
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box">
        <template v-if="checkPermission(qyPermisstion.CorpKfEdit)">
          <el-button plain type="primary" @click="editData('')">新增客服账号</el-button>
          <el-button style="margin-left: 10px" v-if="loading" type="primary" plain loading>导出中</el-button>
          <el-button style="margin-left: 10px" v-else type="primary" plain @click="handleExport">客服导出</el-button>
        </template>
      </div>
      <div class="mg-result-box">
        <el-table :data="tableData.data" ref="multipleTable" stripe style="width: 1600px; max-width: 100%">
          <el-table-column label="客服ID" width="180" prop="id"></el-table-column>
          <el-table-column label="客服名称" width="180" prop="name"></el-table-column>
          <el-table-column label="接待员" min-width="180">
            <template v-slot="scope">
              <div v-if="scope.row.receptionistNames">{{ scope.row.receptionistNames.join(';') }}</div>
            </template>
          </el-table-column>
          <el-table-column label="应用场景" width="200">
            <template v-slot="scope">
              {{ scope.row.sceneNames }}
            </template>
          </el-table-column>
          <el-table-column label="客服类型" width="180">
            <template v-slot="scope">
              <span v-if="scope.row.kfType === 1">项目客服</span>
              <span v-if="scope.row.kfType === 2">商户客服</span>
            </template>
          </el-table-column>
          <el-table-column label="所属商户" width="180" prop="shopName"></el-table-column>
          <el-table-column label="备注" width="180" prop="remark"></el-table-column>
          <el-table-column fixed="right" label="操作" min-width="350">
            <template v-slot="scope">
              <template v-if="checkPermission(qyPermisstion.CorpKfEdit)">
                <el-button link type="primary" size="small" @click="editData(scope.row.id)">客服配置</el-button>
                <el-button link type="primary" size="small" @click="deleteData(scope.row.id)">删除客服</el-button>
              </template>
              <el-button link type="primary" size="small" @click="handleCopy(scope.row.id)">客服地址获取</el-button>
              <el-button link type="primary" size="small" @click="handleDownload(scope.row)">客服二维码下载</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </div>
    </div>
  </div>

  <el-dialog v-model="showModel" title="提示" width="600px">
    <div>是否确认删除?</div>
    <template #footer>
      <div class="dialog-footer">
        <el-button type="primary" plain @click="showModel = !showModel">取消</el-button>
        <el-button type="primary" @click="handleConfirmDelete">确定</el-button>
      </div>
    </template>
  </el-dialog>

  <el-dialog v-model="showModel1" title="客服二维码下载提示" width="600px">
    <div>
      <div style="width: 254px; margin: 0 auto">
        <vue-qr v-if="kfData.kfUrl" :text="kfData.kfUrl" :size="254" :callback="getKfCode"></vue-qr>
        <div style="margin-top: 10px; text-align: center; font-size: 14px; color: #000; max-width: 254px; word-break: break-all">{{ kfData.name }}</div>
      </div>
    </div>
    <template #footer>
      <div class="dialog-footer">
        <el-button v-if="loading1" type="primary" loading>下载中</el-button>
        <el-button v-else type="primary" @click="confirmDownload">下载</el-button>
      </div>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import Pagination from '@/components/Pagination/index.vue'
import { Search } from '@element-plus/icons-vue'
import useClipboard from 'vue-clipboard3'
import vueQr from 'vue-qr/src/packages/vue-qr.vue'
import { getKfListApi, getKfAddressApi, getReceptionListApi, downloadKfListApi, deleteKfApi } from '@/api/wecom/customerService'
import { downLoadFile } from '@/utils'

const route = useRoute()
const use_Router = useRouter()
const { toClipboard } = useClipboard()
const searchFormRef = ref<FormInstance>()
const mallID = ref(route.query.mallID || 0)

let optionsReception: any = reactive([])

// 下载客服码信息
const kfData = reactive({
  mallID: mallID.value,
  name: '',
  kfUrl: '',
  downloadUrl: '',
  kfTypeName: '',
})

const showModel1 = ref(false)
const loading = ref(false)
const loading1 = ref(false)

const optionsScene = reactive([
  {
    id: 0,
    name: '全部',
  },
  {
    id: 1,
    name: '项目小程序客服',
  },
  {
    id: 2,
    name: '电商客服',
  },
])

const optionsType = reactive([
  {
    id: 0,
    name: '全部',
  },
  {
    id: 1,
    name: '项目客服',
  },
  {
    id: 2,
    name: '商户客服',
  },
])

const searchForm = reactive({
  id: '',
  name: '',
  receptionIds: [],
  kfType: 0,
  scene: 0,
  shopName: '',
})
const showModel = ref(false)
const rowId: any = ref('')

let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  // listLoading: true,
})

const getData = async () => {
  const res: any = await getKfListApi({
    mallId: mallID.value,
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
    ...searchForm,
  })
  if (res.bizCode === 1) {
    const result = res.data?.data ? res.data.data : []
    result.forEach((item: any) => {
      item.sceneNames = optionsScene
        .filter((item2: any) => item.scene && item.scene.includes(item2.id))
        .map((item: any) => item.name)
        .join(';')
      if (item.receptionist) {
        item.receptionistNames = item.receptionist.map((item: any) => item.name)
      } else {
        item.receptionistNames = []
      }
    })
    Object.assign(tableData, {
      data: result,
      totalCount: res.data?.totalCount ? res.data.totalCount : 0,
    })
  } else {
    Object.assign(tableData, {
      data: [],
      totalCount: 0,
    })
  }
}

const submitForm = () => {
  tableData.pageIndex = 1
  getData()
}

const resetForm = (formEl: FormInstance | undefined) => {
  if (!formEl) return
  formEl.resetFields()
  submitForm()
}

const editData = (id: any) => {
  let obj: any = {}
  if (id !== '') {
    obj.id = id
  }
  use_Router.push({
    path: '/a/wecom/customerService/mall/detail',
    query: {
      mallID: mallID.value,
      ...obj,
    },
  })
}

const handleConfirmDelete = async () => {
  const res: any = await deleteKfApi({
    id: rowId.value,
  })
  if (res.bizCode === 1) {
    ElMessage.success('删除成功！')
    showModel.value = false
    submitForm()
  }
}

const deleteData = async (id: any) => {
  rowId.value = id
  showModel.value = true
}

const handleCopy = async (id: number) => {
  if (!id) {
    ElMessage({
      message: '客服id为null',
      type: 'error',
    })
    return
  }
  const res: any = await getKfAddressApi({
    id,
  })
  if (res.bizCode === 1) {
    if (!res.data || typeof res.data !== 'string') return
    try {
      await toClipboard(res.data)
      ElMessage.success(`复制成功！`)
    } catch (e: any) {
      ElMessage.warning('您的浏览器不支持复制：', e)
    }
  }
}

const getReceptionList = async () => {
  const res: any = await getReceptionListApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1) {
    Object.assign(optionsReception, res.data || [])
  }
}

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getData()
}

const handleExport = async () => {
  loading.value = true

  const res: any = await downloadKfListApi({
    mallId: mallID.value,
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
    ...searchForm,
  })

  if (res) {
    downLoadFile({
      blobData: res,
      fileName: `${mallID.value}项目客服数据`,
    })
    loading.value = false
  } else {
    loading.value = false
  }
}

const handleDownload = async (row: any) => {
  // 重置
  kfData.name = ''
  kfData.kfUrl = ''
  kfData.downloadUrl = ''
  kfData.kfTypeName = ''

  if (!row.id) {
    ElMessage({
      message: '客服id为null',
      type: 'error',
    })
    return
  }
  const res: any = await getKfAddressApi({
    id: row.id,
  })
  if (res.bizCode === 1) {
    if (!res.data || typeof res.data !== 'string') return
    Object.assign(kfData, {
      kfUrl: res.data,
      name: row.name,
      kfTypeName: row.kfType === 1 ? '项目客服' : row.kfType === 2 ? '商户客服' : '',
    })
    showModel1.value = true
  }
}

// 下载二维码
const getDownload = (url: string, fileName: string) => {
  const xhr = new XMLHttpRequest()
  xhr.open('GET', url, true)
  xhr.responseType = 'blob'
  xhr.onload = function () {
    if (this.status === 200) {
      var blob = this.response
      if (navigator.msSaveBlob == null) {
        var a = document.createElement('a')
        // var headerName = xhr.getResponseHeader('Content-disposition')
        // var fileName = decodeURIComponent(headerName).substring(20)
        a.download = fileName
        a.href = URL.createObjectURL(blob)
        document.body.appendChild(a)
        a.click()
        URL.revokeObjectURL(a.href)
        document.body.removeChild(a)
      } else {
        navigator.msSaveBlob(blob, fileName)
      }
    }
    setTimeout(() => {
      loading1.value = false
    }, 500)
  }
  xhr.onerror = function () {
    loading1.value = false
    ElMessage.error('下载失败')
  }
  xhr.send()
}

const confirmDownload = () => {
  getDownload(kfData.downloadUrl, `${kfData.mallID}-${kfData.kfTypeName}-${kfData.name}`)
}

const getKfCode = (base64: any) => {
  kfData.downloadUrl = base64
}

onMounted(() => {
  getData()
  getReceptionList()
})
</script>

<style lang="scss" scoped></style>
