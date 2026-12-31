<template>
  <el-container>
    <el-main>
      <el-row justify="space-between">
        <el-form :inline="true" :model="searchFormData" size="large" @submit.prevent>
          <el-form-item>
            <el-radio-group v-model="searchFormData.aplanStatus" @change="handleGetList">
              <el-radio-button v-for="(item, index) in radio3List" :key="index" :label="item.label" :value="item.value" />
            </el-radio-group>
          </el-form-item>
          <el-form-item>
            <el-input
              v-model.trim="searchFormData.keywords"
              :prefix-icon="Search"
              placeholder="请输入关键字"
              style="width: 245px"
              @input="handleInput"
              clearable
            ></el-input>
          </el-form-item>
        </el-form>
        <el-form-item>
          <template v-if="checkPermission(10)">
            <el-button type="primary" link @click="batchOperations">批量操作</el-button>
          </template>
          <template v-if="checkPermission(9)">
            <el-button type="primary" round @click="createPlan">{{ buttonName }}</el-button>
          </template>
        </el-form-item>
      </el-row>

      <!-- 表格组件 -->
      <noticeListTable
        ref="noticeListTableRef"
        :data="{
          queryData: planListQueryData,
          showMutiple: true,
        }"
        @select="handleMutiSelect"
      ></noticeListTable>
    </el-main>
  </el-container>

  <!-- 选择营销模板 -->
  <planTemplate ref="planTemplateRef"></planTemplate>
  <!-- 选择分类 -->
  <select-category ref="selectCategoryRef"></select-category>
</template>

<script setup lang="ts">
import { emitter } from '@/utils/eventBus'
import _ from 'lodash'
import noticeListTable from '../components/noticeListTable/index.vue'
import planTemplate from '../components/PlanTemplate/index.vue'
import SelectCategory from '../components/SelectCategory/index.vue'

import { Search } from '@element-plus/icons-vue'

const route = useRoute()
const router = useRouter()

const atype = ref(route.query.atype)
const projectID = ref(route.query.projectID)
const categoryID = ref(Number(route.query.categoryID) || 0)
const subCategoryID = ref(Number(route.query.subCategoryID) || 0)
const queryData = atype.value ? { atype: atype.value } : {}

const selectCategoryRef = ref(null)
const noticeListTableRef = ref(null)

// 选中的项目
const multipleSelection = ref([])

const planTemplateRef = ref(null)

// 自动营销
const searchFormData = reactive({
  projectID: projectID.value,
  aplanStatus: 0,
  atype: atype.value,
  keywords: '',
})

const buttonName = computed(() => {
  return '+创建运营计划'
})

const radio3List = reactive([
  {
    label: '全部',
    value: 0,
  },
  {
    label: '已启用',
    value: 1,
  },
  {
    label: '已禁用',
    value: 2,
  },
])

// 计划列表查询参数
const planListQueryData = computed(() => {
  let otherSearchData: any = {}

  // 一级分类
  if (categoryID.value) {
    otherSearchData.categoryID = categoryID.value
  }

  // 二级分类
  if (subCategoryID.value) {
    otherSearchData.subCategoryID = subCategoryID.value
  }

  return {
    ...searchFormData,
    ...otherSearchData,
  }
})

const handleMutiSelect = (value) => {
  multipleSelection.value = value
}

// 批量操作
const batchOperations = () => {
  if (!multipleSelection.value.length) {
    ElMessage.error('请选择运营计划')
    return
  }
  selectCategoryRef.value?.init({
    title: '批量操作',
    desc: '将当前所选运营计划移动到：',
    success: async ({ result, done }) => {
      const res: any = await updatePlanCategory({
        categoryID: result.categoryID,
        subCategoryID: result.subCategoryID,
        planIds: multipleSelection.value,
      })
      if (res.bizCode === 1) {
        done()
        ElMessage.success('操作成功')
        planListTableRef.value?.getData()
        emitter.emit('update-category')
      }
    },
  })
}

// 创建营销计划
const createPlan = () => {
  if (!categoryID.value) {
    ElMessage.error('请先选择或添加分类')
    return
  }
  const routeData = router.resolve({
    name: 'noticeEdit',
    query: {
      projectID: projectID.value,
      categoryID: categoryID.value,
      subCategoryID: subCategoryID.value,
      ...queryData,
    },
  })
  window.open(routeData.href, '_blank')
}

const handleGetList = () => {
  if (!categoryID.value) return
  nextTick(() => {
    noticeListTableRef.value?.getData()
  })
}

const handleInput = _.debounce(() => {
  handleGetList()
}, 2000)

onMounted(() => {
  handleGetList()
})
</script>

<style lang="scss" scoped>
.status--success {
  color: #40c13f;
}
.status--fail {
  color: #ff6054;
}
</style>
