<template>
  <div class="expire-config">
    <!-- 搜索区域 -->
    <div class="page-search">
      <div class="search-l">
        <el-input v-model="searchForm.tucTitle" placeholder="请输入规则名称搜索" clearable />
        <el-select v-model="searchForm.tucBusinessTriggerId" placeholder="请选择时机" clearable>
          <el-option v-for="item in triggerList" :label="item.triggerName[getLocalesKey()]" :value="item.id" />
        </el-select>
        <el-select v-model="searchForm.versionStatus" placeholder="请选择规则状态" clearable>
          <el-option v-for="item in STATUS_OPTIONS1" :key="item.value" :label="item.label" :value="item.value" />
        </el-select>
      </div>
      <div class="search-r">
        <el-button type="primary" @click="getList" icon="Search">查询</el-button>
        <el-button @click="handleReset" icon="Refresh">重置</el-button>
      </div>
    </div>

    <!-- 操作区域 -->
    <div class="action-section" style="margin-left: 0; justify-content: end" v-if="checkPermission('TierUpgraderuleCreate')">
      <el-button type="primary" @click="addRule" icon="Plus">新建规则</el-button>
    </div>
    <!-- 表格区域 -->
    <div class="table-section" style="padding: 10px 0">
      <div class="table-container">
        <el-table :data="tableData" stripe border>
          <el-table-column label="规则名称/ID" width="250">
            <template v-slot="scope">
              <div>{{ scope.row.tucTitle }}</div>
              <div>{{ scope.row.tucId }}</div>
            </template>
          </el-table-column>
          <el-table-column prop="tucBusinessTriggerId" label="时机" min-width="200">
            <template v-slot="scope">
              <div>{{ triggerList.find((x) => x.id == scope.row.tucBusinessTriggerId)?.triggerName[getLocalesKey()] }}</div>
            </template>
          </el-table-column>
          <el-table-column prop="tucActionList" label="升级目标等级" min-width="200">
            <template v-slot="scope">
              <div>{{ scope.row.tucActionList && scope.row.tucActionList.join('，') }}</div>
            </template>
          </el-table-column>
          <el-table-column prop="tucEffectiveTime" label="规则生效日期" width="250">
            <template #default="{ row }"> {{ row.tucEffectiveTime }} </template>
          </el-table-column>
          <el-table-column prop="versionStatus" label="草稿状态" width="100">
            <template v-slot="scope">
              <el-tag size="small" :type="STATUS_TYPES[scope.row.versionStatus]">
                {{ STATUS_OPTIONS1.find((item) => item.value === scope.row.versionStatus)?.label }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="enableStatus" label="启用状态" width="100">
            <template #default="{ row }">
              <el-tag v-if="row.enableStatus === 0" size="small" type="success"> 启用 </el-tag>
              <el-tag v-if="row.enableStatus === 1" size="small" type="info"> 禁用 </el-tag>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="280" fixed="right">
            <template #default="{ row }">
              <el-button type="primary" link @click="handleView(row)" icon="View" v-if="checkPermission('TierUpgraderuleQuery')">查看</el-button>
              <el-button type="primary" link @click="handleEdit(row)" icon="Edit" v-if="checkPermission('TierUpgraderuleEdit')">编辑</el-button>
              <el-button v-if="row.enableStatus === 0 && checkPermission('TierUpgraderuleStatus')" type="warning" link @click="handleEnable(row, 1)" icon="Lock">禁用</el-button>
              <el-button v-if="row.enableStatus === 1 && checkPermission('TierUpgraderuleStatus')" type="primary" link @click="handleEnable(row, 0)" icon="Unlock">启用</el-button>
              <el-button type="primary" v-if="row.versionStatus == '0' && checkPermission('TierUpgraderulePublish')" link @click="handlePublish(row)" icon="Upload">上线</el-button>
              <el-button type="warning" link @click="handleDelete(row)" icon="Delete">删除</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
    </div>

    <!-- 分页区域 -->
    <div class="pagination-section">
      <el-pagination v-model:page-size="pagging.pageSize" :total="pagging.totalCount" :page-sizes="[5, 10, 15, 20, 30, 50]" @size-change="handleSizeChange" @current-change="handleCurrentChange" />
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getLocalesKey } from '@/i18n'
import { postTierUpgradeConfigList, postTierUpgradeConfigPublish, postTierUpgradeConfigDelete, postTierUpgradeConfigEnable } from '@/api/operation/level'
import storGlobal from '@/stores'
const globalStore = storGlobal()
import { STATUS_OPTIONS1, STATUS_TYPES } from '@/scripts/staticData'
import checkPermission from '@/utils/permission'

const router = useRouter()

const accountTreeList = globalStore.loyaltyProgramValueAccountTree

let props = defineProps<{
  accountInfo: object
}>()

// 响应式数据
const loading = ref(false)
const pagging = ref({
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0
})
const tableData = ref([])

// 搜索表单
const searchForm = ref({
  tucBusinessTriggerId: '',
  progId: props.accountInfo.parentId || props.accountInfo.id,
  tierSettingId: props.accountInfo.id,
  tucTitle: '',
  versionStatus: ''
})

const triggerList = ref([])
const tierLevelList = ref([]) // 时机列表
const init = async () => {
  const param = {
    progId: props.accountInfo.parentId || props.accountInfo.id,
    accountId: props.accountInfo.id,
    accountType: 2,
    bizRuleCode: 'bizrule.offl_cly.loyalty.tier_account_upgrade'
  }

  triggerList.value = await globalStore.getTriggerInfoByAccountList(param)
}

const getList = async () => {
  const param = { pageIndex: pagging.value.pageIndex, pageSize: pagging.value.pageSize, ...searchForm.value, bizStatus: 1, langCode: getLocalesKey() }
  const res = await postTierUpgradeConfigList(param)
  tableData.value = res.data?.data || []
  tableData.value.forEach((x) => {
    x.tucActionList =
      x.tucAction &&
      x.tucAction.filters[0].rules[0].rule.map((c) => {
        const targetItem = c.actions.find((m) => m.field == 'target')
        const findLevel = tierLevelList.value.find((m) => m.levelId == targetItem.value)
        return findLevel && findLevel.tlcTitleMap[getLocalesKey()]
      })
  })
  pagging.value.totalCount = res.data?.totalCount || 0
}

// 分页大小变化
const handleSizeChange = (item) => {
  pagging.value.pageSize = item
  getList()
}
const handleCurrentChange = (item) => {
  pagging.value.pageIndex = item
  getList()
}

const handleReset = () => {
  searchForm.value.tucTitle = ''
  searchForm.value.versionStatus = ''
  getList()
}

const addRule = () => {
  router.push({
    path: '/operation/level/rule/add',
    query: {
      accountId: props.accountInfo.id
    }
  })
}
const handleView = (row) => {
  router.push({
    path: '/operation/level/rule/edit',
    query: {
      id: row.id,
      accountId: row.tierSettingId,
      type: 'view'
    }
  })
}
const handleEdit = (row) => {
  router.push({
    path: '/operation/level/rule/edit',
    query: {
      id: row.id,
      accountId: row.tierSettingId,
      type: 'edit'
    }
  })
}
const handlePublish = (row) => {
  postTierUpgradeConfigPublish({ id: row.id, tierSettingId: props.accountInfo.id }).then((res) => {
    ElMessage.success('上线成功')
    getList()
  })
}
const handleDelete = (row) => {
  ElMessageBox.confirm(`确定要删除该规则 ${row.tucTitle}？`, '确认')
    .then(() => {
      postTierUpgradeConfigDelete({ id: row.id, tierSettingId: props.accountInfo.id }).then((res) => {
        ElMessage.success('删除成功')
        getList()
      })
    })
    .catch(() => {
      // 取消删除
    })
}
const handleEnable = (row, enable) => {
  const text = enable === 0 ? '启用' : '禁用'
  ElMessageBox.confirm(`确定要${text}该规则 ${row.tucTitle}？`, '确认')
    .then(() => {
      postTierUpgradeConfigEnable({ id: row.id, tierSettingId: row.tierSettingId, enableStatus: enable }).then((res) => {
        ElMessage.success(`${text}成功`)
        getList()
      })
    })
    .catch(() => {})
}

// 初始化
onMounted(async () => {
  init()

  const param = {
    pageIndex: 1,
    pageSize: 1000,
    progId: props.accountInfo.parentId || props.accountInfo.id,
    tierSettingId: props.accountInfo.id
  }
  const response: any = await globalStore.getQueryTierLevelList(param)
  tierLevelList.value = response?.data.filter((x) => x.bizStatus == 1) || []
  getList()
})
</script>

<style lang="scss" scoped>
.page-search {
  display: flex;
  justify-content: space-between;
  border: 1px solid #e5e7ed;
  padding: 15px;
  margin-bottom: 10px;
  border-radius: 5px;
  .search-l {
    display: flex;
    .el-input {
      width: 200px;
      margin-right: 10px;
    }
    .el-select {
      width: 200px;
      display: inline-block;
      margin-right: 10px;
    }
  }
}
.action-section {
  display: flex;
  justify-content: space-between;
  span {
    color: orange;
    line-height: 30px;
  }
}
</style>
