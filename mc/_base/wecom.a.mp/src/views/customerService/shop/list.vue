<template>
  <div class="">
    <div class="mg-search-box">
      <el-form ref="searchFormRef" :model="searchForm" label-width="170px" size="large">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="客服账号：" prop="id">
              <el-input class="wd-320" v-model="searchForm.id" clearable placeholder="请输入" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="接待员：" prop="receptionIds">
              <el-select v-model="searchForm.receptionIds" class="wd-320" style="max-width: 100%" clearable filterable multiple placeholder="请选择">
                <el-option v-for="(item, index) in optionsReception" :key="item.id" :value="item.id" :label="item.name"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="所属商户：" prop="shopName">
              <el-input class="wd-320" v-model="searchForm.shopName" clearable placeholder="请输入" />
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
        </el-row>
        <el-form-item>
          <el-button size="default" plain type="primary" @click="submitForm" :icon="Search">查询</el-button>
          <el-button size="default" plain type="default" @click="resetForm(searchFormRef)">重置</el-button>
        </el-form-item>
      </el-form>
    </div>
    <div class="mg-operation-box"></div>
    <div class="mg-result-box">
      <el-table :data="tableData.data" ref="multipleTable" stripe style="width: 1500px; max-width: 100%">
        <el-table-column label="客服ID" width="180" prop="id"></el-table-column>
        <el-table-column label="客服账号名称" width="180" prop="name"></el-table-column>
        <el-table-column label="接待员" min-width="180">
          <template v-slot="scope">
            <div v-if="scope.row.receptionistNames">{{ scope.row.receptionistNames.join(';') }}</div>
          </template>
        </el-table-column>
        <el-table-column label="所属商户" min-width="180" prop="shopName"></el-table-column>
        <el-table-column label="应用场景" width="200">
          <template v-slot="scope">
            {{ scope.row.sceneNames }}
          </template>
        </el-table-column>
        <el-table-column label="备注" width="180" prop="remark"></el-table-column>
        <el-table-column label="状态" width="180">
          <template v-slot="scope">
            <span v-if="scope.row.kfStatus === 0">未激活</span>
            <span v-if="scope.row.kfStatus === 1">已激活</span>
          </template>
        </el-table-column>
        <el-table-column fixed="right" label="操作" min-width="200">
          <template v-slot="scope">
            <el-button link type="primary" size="small" @click="handleCopy(scope.row.id)">客服地址获取</el-button>
          </template>
        </el-table-column>
      </el-table>
    </div>
    <div class="mg-pagination-box">
      <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
    </div>
  </div>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import Pagination from '@/components/Pagination/index.vue'
import { Search } from '@element-plus/icons-vue'
import useClipboard from 'vue-clipboard3'
import { getKfAddressApi, getKfChainListApi, getReceptionListApi } from '@/api/wecom/customerService'

const route = useRoute()
const use_Router = useRouter()
const searchFormRef = ref<FormInstance>()
const mallID = ref(route.query.mallID || 0)
const { toClipboard } = useClipboard()

// const optionsShop: any = reactive([])
const optionsReception: any = reactive([])
const optionsScene: any = reactive([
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

let searchForm = reactive({
  id: '',
  receptionIds: [],
  shopName: '',
  scene: 0,
})

let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  // listLoading: true,
})

const getData = async () => {
  const res: any = await getKfChainListApi({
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

const submitForm = () => {
  tableData.pageIndex = 1
  getData()
}

const resetForm = (formEl: FormInstance | undefined) => {
  if (!formEl) return
  formEl.resetFields()
  submitForm()
}

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getData()
}

onMounted(() => {
  getData()
  getReceptionList()
})
</script>

<style lang="scss" scoped></style>
