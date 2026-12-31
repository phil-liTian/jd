<!--坐席列表-->
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">坐席列表</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="170px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="坐席名称：" prop="name">
                <el-input v-model="searchForm.name" clearable placeholder="请输入坐席名称" class="wd-320" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="关联账号：" prop="mpName">
                <el-select v-model="searchForm.mpName" class="wd-320" style="max-width: 100%" clearable filterable placeholder="请选择">
                  <el-option v-for="(item, index) in optionsReception" :key="item.id" :value="item.name" :label="item.name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="应用场景：" prop="scene">
                <el-select v-model="searchForm.scene" class="wd-320" style="max-width: 100%" clearable placeholder="请选择">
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
      <div class="mg-operation-box">
        <el-button plain type="primary" @click="editData('')">新增坐席</el-button>
      </div>
      <div class="mg-result-box">
        <el-table :data="tableData.data" ref="multipleTable" stripe style="width: 1600px; max-width: 100%">
          <el-table-column label="坐席ID" width="180" prop="userId"></el-table-column>
          <el-table-column label="坐席名称" width="180" prop="name"></el-table-column>
          <el-table-column label="接待员" min-width="180">
            <template v-slot="scope">
              <div v-if="scope.row.receptionistNames">{{ scope.row.receptionistNames }}</div>
            </template>
          </el-table-column>
          <el-table-column label="应用场景" width="200">
            <template v-slot="scope">
              {{ scope.row.sceneNames }}
            </template>
          </el-table-column>
          <el-table-column label="备注" width="180" prop="memo"></el-table-column>
          <el-table-column fixed="right" label="操作" min-width="350">
            <template v-slot="scope">
              <el-button link type="primary" size="small" @click="editData(scope.row.id)">配置</el-button>
              <el-button link type="primary" size="small" @click="deleteData(scope.row.id)">删除</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </div>

      <!--删除坐席-->
      <el-dialog v-model="showModel" title="提示" width="600px">
        <div>是否确认删除?</div>
        <template #footer>
          <div class="dialog-footer">
            <el-button type="primary" plain @click="showModel = !showModel">取消</el-button>
            <el-button type="primary" @click="handleConfirmDelete">确定</el-button>
          </div>
        </template>
      </el-dialog>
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
const route = useRoute()
const use_Router = useRouter()
const searchFormRef = ref<FormInstance>()
const mallID = ref(route.query.mallID || 0)
const showModel1 = ref(false)
const optionsReception = ref([])

//应用场景
const optionsScene = reactive([
  {
    id: 0,
    name: '全部',
  },
  {
    id: 1,
    name: '消费助手',
  },
  {
    id: 2,
    name: '客服助理',
  },
])

const searchForm = reactive({
  id: '',
  name: '',
  mpName: '',
  waiterList: [],
  seenList: [],
  scene: 0,
})
const showModel = ref(false)
const rowId: any = ref('')

let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
})

//获取关联账号/接待员
const getUserListByMid = async () => {
  const res: any = await getUserListByMidApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1) {
    const result = res?.data ? res.data : []
    optionsReception.value = result
  }
}

//获取坐席列表
const getData = async () => {
  const res: any = await getSeatListApi({
    mallId: mallID.value,
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
    name: searchForm.name,
    mpName: searchForm.mpName,
    prePageIndex: 0,
    lastId: 0,
    scene: searchForm.scene,
  })
  if (res.bizCode === 1) {
    const result = res.data?.data ? res.data.data : []
    result.forEach((item: any) => {
      item.sceneNames = optionsScene
        .filter((item2: any) => item.scene && item.scene.includes(item2.id))
        .map((item: any) => item.name)
        .join(';')
      if (item.mpUserName) {
        item.receptionistNames = item.mpUserName
      } else {
        item.receptionistNames = ''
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

//点击查询
const submitForm = () => {
  getData()
}

// 点击重置
const resetForm = (formEl: FormInstance | undefined) => {
  if (!formEl) return
  formEl.resetFields()
}

//点击新增坐席跳转到坐席配置页
const editData = (id: any) => {
  let obj: any = {}
  if (id !== '') {
    obj.id = id
  }
  use_Router.push({
    path: '/a/console/assistant/seatconfig',
    query: {
      mallID: mallID.value,
      ...obj,
    },
  })
}

// 翻页
const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getData()
}

//点击删除
const deleteData = async (id: any) => {
  rowId.value = id
  showModel.value = true
}

//确认删除
const handleConfirmDelete = async () => {
  const res: any = await seatDeleteApi({
    id: rowId.value,
  })
  if (res.bizCode === 1) {
    ElMessage.success('删除成功！')
    showModel.value = false
    getData()
  }
}

onMounted(() => {
  getUserListByMid()
  getData()
})
</script>
<style lang="scss" scoped></style>
