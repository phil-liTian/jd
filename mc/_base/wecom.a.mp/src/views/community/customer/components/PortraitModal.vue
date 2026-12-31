<template>
  <el-drawer class="el-drawer-portrait" :show-close="false" v-model="drawer" :direction="direction" size="40%" :before-close="handleClose">
    <template #header="{ close, titleId, titleClass }">
      <h4 :id="titleId" :class="titleClass">客户详情</h4>
      <div class="portrait-slot-right">
        <!-- <span class="portrait-prev-btn">&lt;上一个</span>
        <span class="portrait-next-btn">下一个&gt;</span>
        <span style="margin: 0 20px; font-size: 20px">|</span> -->
        <el-icon :size="24" class="el-icon--close" @click="close"><Close /></el-icon>
      </div>
    </template>

    <div class="el-tabs-portrait-header">
      <div class="title">
        <span class="name">{{ formData.wxName }}</span>
        <span v-if="formData.isLoss === 1" class="status status-0">已流失</span>
        <span v-else class="status status-1">正常</span>
      </div>
      <div class="id">企微用户ID：{{ formData.id }}</div>
    </div>

    <el-tabs v-model="tabId" class="el-tabs-portrait-wrapper" @tab-click="handleClickTab">
      <el-tab-pane label="基础信息" :name="1">
        <div class="el-tabs-portrait">
          <el-form label-position="top" label-width="100px">
            <el-form-item label="用户姓名"> {{ formData.name || '无' }}</el-form-item>
            <el-form-item label="用户ID"> {{ formData.mcUserId || '无' }}</el-form-item>
            <el-form-item label="会员卡号"> {{ formData.memberCardId || '无' }}</el-form-item>
            <el-form-item label="手机号"> {{ formData.mobile || '无' }}</el-form-item>
            <el-form-item label="会员卡级">{{ getMemberCardTypeID(formData.memberCardTypeID) || '无' }}</el-form-item>
            <el-form-item label="付费会员状态"> {{ getMcMemberPlusStatus(formData.mcMemberPlusStatus) }}</el-form-item>
            <el-form-item label="积分余额"> {{ formData.bonus }}</el-form-item>
          </el-form>
        </div>
      </el-tab-pane>
      <el-tab-pane label="社群信息" :name="2">
        <div class="el-tabs-portrait">
          <div class="e-tabs-section">
            <div class="title">
              添加联系人（{{ formData.followUsers?.length || 0 }}）<el-link type="primary" class="title-link" @click="handleShowRecord(formData.transferList)"
                >变更记录</el-link
              >
            </div>
            <el-tabs v-if="formData.followUsers?.length" v-model="tab1Id" class="portrait-tabs" @tab-click="handleClickTab1">
              <el-tab-pane v-for="(item, index) in formData.followUsers" :label="item.corpUserName + (item.isLoss === 1 ? '(已流失)' : '')" :name="index + 1">
                <el-form label-width="100px">
                  <el-form-item v-if="item.isLoss === 1" label="客户状态：">已流失</el-form-item>
                  <el-form-item v-if="item.isLoss === 1" label="流失时间：">{{ item.lossTime }}</el-form-item>
                  <el-form-item label="添加时间：">{{ item.createTime }}</el-form-item>
                  <el-form-item label="用户来源：">{{ item.addWayDesc }}</el-form-item>
                  <el-form-item label="客户备注：">{{ item.remark }}</el-form-item>
                </el-form>
              </el-tab-pane>
            </el-tabs>
          </div>
          <div class="e-tabs-section">
            <div class="title">添加企微群（{{ formData.chartGroups?.length || 0 }}）</div>
            <el-table :data="formData.chartGroups || []">
              <el-table-column label="企微群名称" prop="groupName"></el-table-column>
              <el-table-column label="入群时间" prop="joinTime"></el-table-column>
              <el-table-column label="入群方式">
                <template v-slot="scope">
                  <span v-if="scope.row.joinScene === 1">由群成员邀请入群（直接邀请入群）</span>
                  <span v-if="scope.row.joinScene === 2">由群成员邀请入群（通过邀请链接入群）</span>
                  <span v-if="scope.row.joinScene === 3">通过扫描群二维码入群</span>
                </template>
              </el-table-column>
              <el-table-column label="邀请人" prop="invitor"></el-table-column>
            </el-table>
          </div>
        </div>
      </el-tab-pane>
      <el-tab-pane label="客户标签" :name="3">
        <div class="el-tabs-portrait">
          <div class="e-tabs-section">
            <div class="title">
              客户标签（{{ formData.followUsers?.length || 0 }}）<el-link type="primary" class="title-link" @click="handleEditTag">编辑标签</el-link>
            </div>
            <el-tabs v-if="formData.followUsers?.length" v-model="tab2Id" class="portrait-tabs" @tab-click="handleClickTab2">
              <el-tab-pane v-for="(item, index) in formData.followUsers" :label="item.corpUserName" :name="index + 1">
                <el-form label-width="100px" label-position="top">
                  <el-form-item :label="item2.parentName + '：'" v-for="(item2, index2) in item.customerTagList" :key="index2">
                    <span v-for="(item3, index3) in item2.childTagList" :key="index3">{{ item3.name }}</span>
                  </el-form-item>
                </el-form>
              </el-tab-pane>
            </el-tabs>
          </div>
        </div>
      </el-tab-pane>
      <el-tab-pane label="CDP标签" :name="4">
        <div v-if="formData.mallTags?.length">
          <el-tag v-for="(item, index) in formData.mallTags" :key="index" type="primary" style="margin-right: 10px; margin-bottom: 10px">{{ item }}</el-tag>
        </div>
      </el-tab-pane>
    </el-tabs>

    <template #footer>
      <span class="dialog-footer">
        <el-button type="primary" @click="drawer = false">关闭</el-button>
      </span>
    </template>
  </el-drawer>

  <el-dialog v-model="showModel" title="变更记录" width="700px">
    <el-table :data="transferList">
      <el-table-column label="变更时间" prop="transferTime"></el-table-column>
      <el-table-column label="客户联系人" prop="handoverUserName"></el-table-column>
      <el-table-column label="变更类型" prop="">
        <template v-slot="scope">
          <span v-if="scope.row.transferType === 1">在职继承</span>
          <span v-if="scope.row.transferType === 2">离职继承</span>
        </template>
      </el-table-column>
      <el-table-column label="接替人" prop="takeoverUserName"></el-table-column>
    </el-table>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { Close } from '@element-plus/icons-vue'
import { getUserCardTypeListApi } from '@/api/wecom/service'
import { getCorpCustomerDetailApi } from '@/api/wecom/community'

const emit = defineEmits<{
  (e: 'edit-tag', data: any): void
}>()

const direction = ref('rtl')

const route = useRoute()
const drawer = ref(false)
const showModel = ref(false)
const mallID = ref(route.query.mallID || route.query.cbId || 0)
const transferList = ref([])

const tabId = ref(1)
const tab1Id = ref(1)
const tab2Id = ref(1)

const rowData: any = ref({})

const formData = reactive({})

const optionsMcMemberPlusStatus: any = reactive([
  {
    id: 1,
    name: '未开通',
  },
  {
    id: 2,
    name: '生效中',
  },
  {
    id: 3,
    name: '已过期',
  },
  {
    id: 4,
    name: '已冻结',
  },
  {
    id: 5,
    name: '未生效',
  },
  {
    id: 6,
    name: '已失效',
  },
])

// 卡等级
const optionsCardType: any = reactive([])

const handleClose = () => {
  drawer.value = false
}

const handleClickTab = (tab: TabsPaneContext, event: Event) => {
  console.log(tab, event)
  tabId.value = tab.props.name
}

const handleClickTab1 = (tab: TabsPaneContext, event: Event) => {
  console.log(tab, event)
  tab1Id.value = tab.props.name
}

const handleClickTab2 = (tab: TabsPaneContext, event: Event) => {
  console.log(tab, event)
  tab2Id.value = tab.props.name
}

const handleShowRecord = (value: any) => {
  if (value?.length) {
    transferList.value = value
  } else {
    transferList.value = []
  }
  showModel.value = true
}

const showData = (options: any) => {
  const { row } = options
  rowData.value = row
  getCorpUser(row.id)
}

const getCorpUser = async (id: any) => {
  const res: any = await getCorpCustomerDetailApi({
    id,
  })
  if (res.bizCode === 1 && res.data) {
    Object.assign(formData, res.data)
    drawer.value = true
  }
}

const handleEditTag = () => {
  emit('edit-tag', rowData.value)
}

const getMemberCardTypeID = (id: any) => {
  return optionsCardType.find((item: any) => item.id === id)?.name
}

const getMcMemberPlusStatus = (id: any) => {
  id = id || 1
  return optionsMcMemberPlusStatus.find((item: any) => item.id === id)?.name
}

// 获取卡等级下拉列表
const getUserCardTypeData = async () => {
  const res: any = await getUserCardTypeListApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data.map((item: any) => {
      return {
        id: item.ID,
        name: item.Title,
      }
    })
    Object.assign(optionsCardType, result)
  }
}

onMounted(() => {
  getUserCardTypeData()
})

defineExpose({
  showData,
})
</script>

<style lang="scss" scoped>
:deep(.el-drawer-portrait) {
  height: 100vh;
}

.portrait-prev-btn,
.portrait-next-btn {
  display: inline-block;
  padding: 12px 0;
  font-size: 16px;
  margin-left: 20px;
  cursor: pointer;
  &--disabled {
    color: #ddd;
    cursor: not-allowed;
  }
}

.portrait-slot-right {
  display: flex;
  align-items: center;
}

.el-tabs-portrait-header {
  padding: 20px;
  background: #f2f2f2;
  .title {
    display: flex;
    align-items: center;
    .name {
      font-size: 20px;
      font-weight: bold;
    }
    .status {
      padding: 5px 10px;
      font-size: 12px;
      margin-left: 20px;
      line-height: 1;
      &.status-0 {
        color: #8400ff;
        background: #debaff;
      }
      &.status-1 {
        color: #008080;
        background: #dcf6b5;
      }
    }
  }
  .id {
    font-size: 12px;
    color: #666;
    margin-top: 20px;
  }
}

.el-tabs-portrait-wrapper {
  .el-tabs-portrait {
    .e-tabs-section {
      .title {
        display: flex;
        margin-bottom: 20px;
        .title-link {
          margin-left: auto;
        }
      }
    }
  }
}
</style>
