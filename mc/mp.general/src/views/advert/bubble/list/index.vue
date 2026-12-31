<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-search-box">
        <el-form :model="searchForm" label-width="130px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="所属商场：" prop="mallID">
                <el-select class="wd-320" placeholder="请选择" v-model="searchForm.mallID" @change="handleMallChange"
                  filterable clearable>
                  <el-option v-for="(item, index) in optionsMall" :key="item.id" :label="item.name2" :value="item.id" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="停车场ID：" prop="parkID">
                <el-select class="wd-320" placeholder="请选择" v-model="searchForm.parkID" filterable clearable>
                  <el-option v-for="(item, index) in optionsPark" :key="item.id" :label="item.name" :value="item.id" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="状态：" prop="bizStatus">
                <el-select v-model="searchForm.bizStatus" class="wd-320" style="max-width: 100%" placeholder="请选择">
                  <el-option v-for="(item, index) in optionsStatus" :key="item.id" :value="item.id"
                    :label="item.name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="default" plain type="primary" @click="submitForm" :icon="Search">查询</el-button>
          </el-form-item>
        </el-form>
      </div>

      <div class="mg-operation-box dis_flex dis_ai_center">
        <span>配置查询</span>
        <el-button v-if="checkPermission('AdvertBubbleEdit')" style="margin-left: 10px" plain type="primary"
          @click="handleEdit('')">新增</el-button>
      </div>

      <div class="mg-result-box">
        <el-table :data="tableData.data" ref="multipleTable" stripe style="width: 1400px; max-width: 100%">
          <el-table-column label="ID" width="140" prop="id"></el-table-column>
          <el-table-column label="所属商场ID" width="160" prop="mallID"> </el-table-column>
          <el-table-column label="所属商场名称" width="180" prop="mallName"> </el-table-column>
          <el-table-column label="停车场ID" width="180" prop="parkID"> </el-table-column>
          <el-table-column label="停车场名称" width="180" prop="parkName"> </el-table-column>
          <el-table-column label="备注" min-width="150" prop="remark"> </el-table-column>
          <el-table-column label="状态" width="120">
            <template v-slot="scope">
              <span v-if="scope.row.bizStatus == 1">已启用</span>
              <span v-if="scope.row.bizStatus == 2">已停用</span>
            </template>
          </el-table-column>
          <el-table-column fixed="right" label="操作" width="150">
            <template v-slot="scope">
              <el-button v-if="checkPermission('AdvertBubbleEdit')" link type="primary" size="small"
                @click="handleToggle(scope.row.id, scope.row.bizStatus)">{{ scope.row.bizStatus == 1 ? '停用' : '启用'
                }}</el-button>
              <el-button v-if="checkPermission('AdvertBubbleEdit')" link type="primary" size="small"
                @click="handleEdit(scope.row.id)">编辑</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>

      <div class="mg-pagination-box">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount"
          @pagination="doPagination" />
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import type { FormInstance } from 'element-plus'
import { Search } from '@element-plus/icons-vue'
import { getListApi, updateStatusByIdApi, getMallListApi, getParkListByMallIdApi } from '@/api/advert'

const route = useRoute()
const use_Router = useRouter()

const optionsMall = reactive([])
const optionsPark = ref([])

const optionsStatus = reactive([
  {
    id: 0,
    name: '全部类型',
  },
  {
    id: 1,
    name: '已启用',
  },
  {
    id: 2,
    name: '已停用',
  },
])

const searchForm = reactive({
  mallID: '',
  parkID: '',
  bizStatus: 0,
})

const tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  // listLoading: true,
})

const getData = async () => {
  const res: any = await getListApi({
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
    ...searchForm,
  })
  if (res?.bizCode === 1) {
    Object.assign(tableData, {
      data: res.data?.data || [],
      totalCount: res.data?.totalCount || 0,
    })
  } else {
    Object.assign(tableData, {
      data: [],
      totalCount: 0,
    })
  }
}

// 停用，启用
const handleToggle = async (id: any, bizStatus: any) => {
  const res: any = await updateStatusByIdApi({
    id,
    bizStatus: bizStatus === 1 ? 2 : 1,
  })
  if (res?.bizCode === 1) {
    ElMessage.success('操作成功')
    getData()
  }
}

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getData()
}

const submitForm = () => {
  getData()
}

const handleEdit = (id: any) => {
  let obj: any = {}
  if (id !== '') {
    obj.id = id
  }
  use_Router.push({
    name: `advert-bubble-detail`,
    query: {
      ...obj,
    },
  })
}

const handleMallChange = (value: any) => {
  // 重置park信息
  searchForm.parkID = ''
  if (value) {
    getParkData()
  } else {
    optionsPark.value = []
  }
}

const getParkData = async () => {
  const res: any = await getParkListByMallIdApi({
    mallID: searchForm.mallID,
  })
  if (res?.bizCode === 1 && res.data) {
    const result = res.data.map((item) => {
      return {
        id: item.ID,
        name: item.ParkName,
      }
    })
    optionsPark.value = result
  } else {
    optionsPark.value = []
  }
}

const getMallData = async () => {
  const res: any = await getMallListApi({})
  if (res?.bizCode === 1 && res.data) {
    const result = res.data.map((item) => {
      return {
        id: item.id,
        name: item.name,
        name2: `${item.name}[${item.id}]`,
      }
    })
    Object.assign(optionsMall, result)
  }
}

onMounted(() => {
  getData()
  getMallData()
})
</script>

<style lang="scss" scope></style>
