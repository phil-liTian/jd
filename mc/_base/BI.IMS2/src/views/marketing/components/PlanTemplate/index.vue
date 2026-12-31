<template>
  <el-dialog modal-class="template-dialog" title="选择模板" v-model="dialogVisible" width="1100" top="5vh" style="max-width: 90%">
    <div class="template-main">
      <div class="template-header">
        <div class="template-add-btn" @click="editPlan">
          <el-icon :size="25"><i-ep-Plus /></el-icon>
          <div class="name">新建空白营销计划</div>
        </div>
      </div>
      <div class="template-body">
        <h4 class="template-title">模板库</h4>
        <el-form :inline="true" :model="searchFormData" size="large" @submit.prevent>
          <el-form-item label="执行方式" prop="" style="margin-right: 20px">
            <el-select v-model="type" @change="handleChangeType" style="width: 120px">
              <el-option v-for="(item, index) in typeList" :key="index" :label="item.label" :value="item.value" />
            </el-select>
          </el-form-item>
          <el-form-item label="营销场景" prop="" style="margin-right: 20px">
            <el-select class="custome-select" v-model="searchFormData.categoryID" @change="getList" style="width: 140px" :teleported="false">
              <el-option v-for="(item, index) in categoryList" :key="index" :label="item.label" :value="item.value" />
            </el-select>
          </el-form-item>
          <el-form-item prop="">
            <el-input
              v-model.trim="searchFormData.name"
              :prefix-icon="Search"
              placeholder="请输入关键字"
              style="width: 245px"
              @blur="getList"
              clearable
            ></el-input>
          </el-form-item>
        </el-form>
        <div class="template-box-list" v-loading="isLoading">
          <div class="template-box-item" v-for="(item, index) in list" :key="index">
            <div class="tag tag-s1" v-if="item.type === 1">单次</div>
            <div class="tag tag-s2" v-if="item.type === 2">事件</div>
            <div class="tag tag-s3" v-if="item.type === 3">周期</div>
            <div class="title">{{ item.name }}</div>
            <div class="desc">{{ item.desc }}</div>
            <div class="footer">
              <div class="info">
                <template v-if="checkPermission(11)">
                  <div>{{ item.updator }}</div>
                  <div style="margin-top: 5px">{{ item.updateTime }}</div>
                </template>
              </div>
              <template v-if="checkPermission(11)">
                <el-dropdown
                  trigger="click"
                  :popper-options="{
                    modifiers: [
                      {
                        name: 'computeStyles',
                        options: { gpuAcceleration: false, adaptive: false },
                      },
                    ],
                  }"
                >
                  <div class="el-dropdown-link">
                    <el-button type="primary" link size="small">编辑</el-button>
                  </div>
                  <template #dropdown>
                    <el-dropdown-menu>
                      <el-dropdown-item @click="editPlanTpl(item, 1)">
                        <el-button type="primary" link size="small">基本信息</el-button>
                      </el-dropdown-item>
                      <el-dropdown-item @click="editPlanTpl(item, 2)">
                        <el-button type="primary" link size="small">节点配置信息</el-button>
                      </el-dropdown-item>
                    </el-dropdown-menu>
                  </template>
                </el-dropdown>
                <el-button type="primary" link size="small" @click="delPlanTpl(item.id)">移除</el-button>
              </template>
              <template v-if="checkPermission(9)">
                <el-button round plain size="small" @click="usePlanTpl(item)">使用</el-button>
              </template>
            </div>
          </div>
        </div>
      </div>
    </div>
  </el-dialog>

  <!-- 创建副本 -->
  <select-category ref="selectCategoryRef"></select-category>
  <!-- 保存为模板 -->
  <save-plan-template ref="savePlanTemplateRef"></save-plan-template>
</template>

<script setup lang="ts">
import SelectCategory from '../SelectCategory/index.vue'
import SavePlanTemplate from '../SavePlanTemplate/index.vue'
import { Search } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'

const emit = defineEmits<{
  (e: 'select', value: any): void
}>()

const instance = getCurrentInstance()
const { $commonJS } = instance?.appContext.config.globalProperties

const { defaultType_xk } = $commonJS.getPlanType()

// 默认营销数据
const typesData = defaultType_xk.map((item) => {
  return {
    label: item.label,
    value: item.value,
  }
})

const typeList = reactive([
  {
    label: '全部',
    value: 0,
  },
  ...typesData,
])

const categoryList = ref([])

const route = useRoute()
const router = useRouter()
const projectID = ref(route.query.projectID)
const categoryID = ref(Number(route.query.categoryID) || 0)
const subCategoryID = ref(Number(route.query.subCategoryID) || 0)
const dialogVisible = ref(false)
const list = ref([])
const selectCategoryRef = ref(null)
const savePlanTemplateRef = ref(null)
const isLoading = ref(false)
const type = ref(0)

// 自动营销
const searchFormData = reactive({
  name: '',
  projectID: projectID.value,
  categoryID: -1,
  types: defaultType_xk.map((item) => item.value),
})

const init = () => {
  dialogVisible.value = true
  getList()
  getCategoryList()
}

// 移除模板
const delPlanTpl = (id) => {
  ElMessageBox.confirm('确认移除当前营销计划模板？', '提示', {
    type: 'warning',
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    roundButton: true,
  })
    .then(async () => {
      const res: any = await deletePlanTemplate({
        id,
      })
      if (res.bizCode === 1) {
        ElMessage.success('删除成功!')
        getList()
      }
    })
    .catch((res) => {})
}

const editPlan = () => {
  const routeData = router.resolve({
    name: 'planEdit',
    query: {
      projectID: projectID.value,
      categoryID: categoryID.value,
      subCategoryID: subCategoryID.value,
    },
  })
  window.open(routeData.href, '_blank')
}

const editPlanTpl = (item, type) => {
  if (type === 1) {
    const row = JSON.parse(JSON.stringify(item))
    savePlanTemplateRef.value?.init({
      title: '编辑模板信息',
      data: {
        id: row.id,
        name: row.name,
        planID: row.planID,
        projectID: row.projectID,
        categoryID: row.categoryID,
        desc: row.desc,
        type: row.type,
        remark: row.remark,
        sortWeight: row.sortWeight || 0,
      },
      success: async ({ result, done }) => {
        const res: any = await savePlanTemplate({
          ...result,
        })
        if (res.bizCode === 1) {
          ElMessage.success('修改成功')
          done()
          getList()
        } else {
          ElMessage.error(res?.msg || '修改失败')
        }
      },
    })
  } else if (type === 2) {
    const routeData = router.resolve({
      name: 'planEdit',
      query: {
        projectID: projectID.value,
        tempID: item.id,
        scene: 2,
      },
    })
    window.open(routeData.href, '_blank')
  }
}

const usePlanTpl = (item) => {
  const routeData = router.resolve({
    name: 'planEdit',
    query: {
      projectID: projectID.value,
      tempID: item.id,
      categoryID: categoryID.value,
      subCategoryID: subCategoryID.value,
    },
  })
  window.open(routeData.href, '_blank')
}

const handleChangeType = (value) => {
  if (value === 0) {
    searchFormData.types = defaultType_xk.map((item) => item.value)
  } else {
    searchFormData.types = [value]
  }
  getList()
}

const getList = async () => {
  if (isLoading.vlaue || !searchFormData.types.length) return
  list.value = []
  isLoading.value = true
  try {
    const res: any = await getPlanTemplateList({
      ...searchFormData,
    })
    if (res.bizCode === 1 && res.data) {
      list.value = res.data
    }
  } catch (e) {}

  isLoading.value = false
}

const getCategoryList = async () => {
  const res: any = await getPlanTempCategories({})
  if (res?.bizCode === 1 && res.data) {
    let result = res.data.map((item) => {
      return {
        label: item.name,
        value: +item.id,
      }
    })
    result.unshift({ label: '全部', value: -1 })
    categoryList.value = result
  } else {
    categoryList.value = [{ label: '全部', value: -1 }]
  }
}

defineExpose({
  init,
})
</script>

<style>
.template-dialog .el-dialog__body {
  padding: 0 !important;
}
</style>
<style lang="scss" scoped>
:deep(.custome-select) {
  .el-select-dropdown__wrap {
    min-height: 320px;
  }
}
.template-main {
  height: 75vh;
  max-height: 1000px;
  padding: 0 15px;
  overflow-y: auto;
  .template-header {
    padding: 20px 0;
    .template-add-btn {
      display: flex;
      flex-direction: column;
      justify-content: center;
      align-items: center;
      width: 180px;
      height: 100px;
      background: #ffffff;
      box-shadow: 0px 2px 32px 0px rgba(0, 0, 0, 0.08);
      border-radius: 8px;
      font-size: 14px;
      color: var(--el-color-primary);
      cursor: pointer;
      .el-icon {
        margin-bottom: 10px;
      }
    }
  }
  .template-body {
    border-top: 1px solid #f2f2f2;
    .template-title {
      font-size: 15px;
      color: var(--el-color-primary);
      padding: 15px 0;
    }
    .template-box-list {
      min-height: 150px;
      .template-box-item {
        position: relative;
        display: inline-block;
        vertical-align: top;
        width: 32%;
        background: #ffffff;
        box-shadow: 0px 2px 32px 0px rgba(0, 0, 0, 0.08);
        border-radius: 8px;
        margin-bottom: 20px;
        padding: 0 14px;
        &:not(:nth-child(3n + 3)) {
          margin-right: 2%;
        }
        .tag {
          position: absolute;
          top: 0;
          right: 0;
          border-radius: 0px 8px 0px 8px;
          width: 40px;
          height: 20px;
          font-size: 12px;
          color: #fff;
          display: flex;
          align-items: center;
          justify-content: center;
          &.tag-s1 {
            background: #b2a9e9;
          }
          &.tag-s2 {
            background: #79a6e2;
          }
          &.tag-s3 {
            background: #6ec4b9;
          }
        }
        .title {
          font-size: 14px;
          color: var(--el-color-primary);
          font-weight: 600;
          padding-top: 10px;
        }
        .desc {
          font-size: 12px;
          color: #999999;
          overflow: hidden;
          display: -webkit-box;
          -webkit-box-orient: vertical;
          -webkit-line-clamp: 4;
          line-clamp: 4;
          text-overflow: ellipsis;
          white-space: normal;
          height: 68px;
          margin: 3px 0 13px;
          line-height: 17px;
          word-break: break-all;
          white-space: pre-wrap;
        }
        .footer {
          display: flex;
          align-items: center;
          border-top: 1px solid #f2f2f2;
          padding: 8px 0 12px;
          .info {
            font-size: 12px;
            color: #666666;
            font-weight: 400;
            line-height: 1.2;
            flex: 1;
            min-width: 0;
            white-space: nowrap;
            overflow: hidden;
            text-overflow: ellipsis;
          }
          .el-button.is-plain {
            background-color: var(--el-button-hover-bg-color);
            border-color: var(--el-button-hover-border-color);
            color: var(--el-button-hover-text-color);
            outline: none;
          }
        }
      }
    }
  }
}

// 平板
@media screen and (max-width: 640px) {
  .template-box-item {
    width: 100% !important;
    margin-right: 0;
  }
}
</style>
