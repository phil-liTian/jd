<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <el-tabs v-model="activeName" class="search-tabs">
        <el-tab-pane label="会员权益配置" name="first"></el-tab-pane>
        <el-tab-pane label="权益分类" name="category"></el-tab-pane>
        <el-tab-pane label="页面装修" name="second" v-if="false"></el-tab-pane>
        <el-tab-pane label="可见范围" name="third" v-if="false"></el-tab-pane>
        <el-tab-pane label="权益发放计划" name="schedule"></el-tab-pane>
        <el-tab-pane label="权益发放任务" name="task"></el-tab-pane>
        <el-tab-pane label="权益发放记录" name="record"></el-tab-pane>
      </el-tabs>
      <div v-show="activeName === 'first'">
        <div class="mg-search-box">
          <el-form ref="sform" label-width="170px" size="large" :model="form">
            <el-row :gutter="24">
              <el-col :span="6">
                <el-form-item label="权益名称">
                  <el-input v-model="form.name" placeholder="请输入权益名称" clearable maxlength="10"> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="权益分类">
                  <el-select v-model="form.privilegeCategory" style="width: 100%" clearable filterable placeholder="请选择权益分类">
                    <el-option v-for="item in memberCategoryList" :value="item.value" :label="item.label" :key="item.label"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="权益类型">
                  <el-select v-model="form.type" style="width: 100%" clearable filterable placeholder="请选择权益类型">
                    <el-option v-for="item in typeOptions" :value="item.value" :label="item.name" :key="item.value"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="状态">
                  <el-select v-model="form.status" style="width: 100%" clearable placeholder="请选择状态">
                    <el-option v-for="item in statusOptions" :value="item.value" :label="item.name" :key="item.value"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24" v-show="searchExpanded">
              <el-col :span="6">
                <el-form-item label="权益ID">
                  <el-input v-model="form.id" placeholder="请输入权益ID" clearable maxlength="20" @keyup.enter="getList"> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="可解锁卡级">
                  <el-select v-model="form.memberCardConfigId" style="width: 100%" clearable filterable placeholder="请选择可解锁卡级">
                    <el-option v-for="item in memberCardConfigList" :value="item.value" :label="item.label" :key="item.value"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="参与分摊">
                  <el-select v-model="form.joinPartInSettlement" style="width: 100%" clearable placeholder="请选择参与分摊">
                    <el-option label="是" :value="true"></el-option>
                    <el-option label="否" :value="false"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="发放规则">
                  <el-select v-model="form.scheduleType" style="width: 100%" clearable placeholder="请选择发放规则">
                    <el-option label="单次" :value="1"></el-option>
                    <el-option label="循环" :value="2"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="展示期限">
                  <el-date-picker
                    v-model="form.date"
                    type="daterange"
                    range-separator="至"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    value-format="YYYY-MM-DD"
                    style="width: 100%"
                  />
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item>
              <el-button size="default" :icon="search" @click="getList" round class="search-btn wd-80">搜索</el-button>
              <el-button size="default" @click="handleReset" round class="search-btn wd-80">重置</el-button>
              <el-button type="text" @click="searchExpanded = !searchExpanded">
                {{ searchExpanded ? '收起' : '展开' }}
                <el-icon style="margin-left:2px"><component :is="searchExpanded ? 'ArrowUp' : 'ArrowDown'" /></el-icon>
              </el-button>
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <el-button
            size="default"
            :disabled="!checkPermission('MemberPrivilegeEditPlus', 5)"
            type="primary"
            @click="$router.push({ name: 'memberplusconfiguresedit', query: { mallID } })"
            >新增权益</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table :data="table.pageData" ref="multipleTable" v-loading="table.listLoading">
            <el-table-column prop="id" label="权益ID" width="80"></el-table-column>
            <el-table-column prop="title" label="权益名称" width="150"></el-table-column>
            <el-table-column prop="privilegeCategory" label="权益分类" :formatter="categoryFormatter" width="100"></el-table-column>
            <el-table-column prop="privilegeType" label="权益类型" width="100">
              <template v-slot="{ row }">
                <span v-if="row.privilegeType == 3">展示类</span>
                <span v-else-if="row.privilegeType == 2">参与资格</span>
                <span v-else-if="row.privilegeType == 1">自动发放</span>
                <span v-else></span>
              </template>
            </el-table-column>
            <el-table-column prop="memberCardConfigs" label="可解锁卡级" width="120">
              <template v-slot="{ row }">
                <span v-if="row.includeAllCardConfig">全部</span>
                <span v-else-if="row.memberCardConfigs && row.memberCardConfigs.length" :title="row.memberCardConfigs.map((f) => f.title).join(',')">{{
                  filterString(row.memberCardConfigs.map((f :any) => f.title).join(','))
                }}</span>
                <span v-if="row.supportNormal">非会员</span>
              </template>
            </el-table-column>
            <el-table-column prop="" label="展示期限" width="100">
              <template #default="scope">
                <span v-if="scope.row.showForever">长期</span>
                <span v-else>{{ scope.row.showStartTime + '-' + scope.row.showEndTime }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="JoinPartInSettlement" label="参与分摊" width="100">
              <template #default="scope">
                <el-tag type="success" size="small" v-if="scope.row.JoinPartInSettlement">是</el-tag>
                <el-tag type="info" size="small" v-else>否</el-tag>
              </template>
            </el-table-column>
            <el-table-column prop="ScheduleType" label="发放规则" width="80">
              <template #default="scope">
                <span v-if="scope.row.ScheduleType == 1">单次</span>
                <span v-else-if="scope.row.ScheduleType == 2">循环</span>
                <span v-else>-</span>
              </template>
            </el-table-column>
            <el-table-column prop="FirstActiveTime" label="发放时效" width="160">
              <template #default="scope">
                <span v-if="scope.row.FirstActiveTime">{{ scope.row.FirstActiveTime }}</span>
                <span v-else>-</span>
              </template>
            </el-table-column>
            <el-table-column label="劵" width="80">
              <template #default="scope">
                <el-button type="text" size="small" @click="showCouponDialog(scope.row)" v-if="(scope.row.SendCoupons && scope.row.SendCoupons.length) || (scope.row.sendCoupons && scope.row.sendCoupons.length)">查看</el-button>
                <span v-else>-</span>
              </template>
            </el-table-column>
            <el-table-column prop="bizStatus" label="状态" width="120">
              <template v-slot="{ row }">
                <el-tag type="info" v-if="row.bizStatus == 3">删除</el-tag>
                <el-tag type="danger" v-else-if="row.bizStatus == 2">禁用</el-tag>
                <el-tag type="success" v-else-if="row.bizStatus == 1">启用</el-tag>
                <span v-else></span>
              </template>
            </el-table-column>
            <el-table-column prop="sortNo" label="排序权重" width="120">
              <template v-slot="{ row }">
                <el-button type="text" size="small" :disabled="!checkPermission('MemberPrivilegeEditPlus', 5)" @click="open(row)">{{ row.sortNo }}</el-button>
              </template>
            </el-table-column>
            <el-table-column prop="createTime" label="创建时间"></el-table-column>
            <el-table-column prop="updator" label="最后更新人"></el-table-column>
            <el-table-column prop="updateTime" label="最后修改时间"></el-table-column>
            <el-table-column label="操作" width="160" fixed="right">
              <template v-slot="{ row }">
                <el-button
                  type="text"
                  size="small"
                  v-if="row.bizStatus === 2"
                  @click="$router.push({ name: 'memberplusconfiguresedit', query: { mallID, id: row.id } })"
                  :disabled="!checkPermission('MemberPrivilegeEditPlus', 5)"
                  >编辑</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="row.bizStatus === 1"
                  @click="$router.push({ name: 'memberplusconfiguresview', query: { mallID, id: row.id } })"
                  :disabled="!checkPermission('MemberPrivilegePlus', 5)"
                  >查看</el-button
                >
                <el-button type="text" size="small" v-if="row.bizStatus === 2 && (row.showForever || (!row.showForever && new Date(row.showEndTime).getTime() > new Date().getTime()))" @click="statusHandle(row)" :disabled="!checkPermission('MemberPrivilegeEditPlus', 5)"
                  >启用</el-button
                >
                <el-button type="text" size="small" v-if="row.bizStatus === 1" @click="statusHandle(row)" :disabled="!checkPermission('MemberPrivilegeEditPlus', 5)"
                  >禁用</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <el-pagination
            v-show="table.total > 0"
            :total="table.total"
            v-model:page="table.pageIndex"
            v-model:limit="table.pageSize"
            layout="total, prev, pager, next, jumper"
            @current-change="changePage"
          />
        </div>
      </div>
      <div v-show="activeName === 'second'">
        <stylescontent />
      </div>
      <div v-show="activeName === 'third'">
        <cardLevel />
      </div>
      <div v-show="activeName === 'category'">
        <category />
      </div>
      <div v-show="activeName === 'schedule'">
        <reward-send-schedule />
      </div>
      <div v-show="activeName === 'task'">
        <reward-send-task />
      </div>
      <div v-show="activeName === 'record'">
        <reward-send-record />
      </div>
    </div>
    <el-dialog v-model="dialogVisible" title="启用营销计划" width="500px" :before-close="handleClose">
      <el-form :model="selectForm" ref="selectFormRef" :rules="selectRules" label-width="0px" :inline="false" size="default">
        <el-form-item label="">
          <span>启用权益时，必须“启用”一个配置的营销计划</span>
        </el-form-item>
        <el-form-item label="" prop="planId">
          <el-select v-model="selectForm.planId" placeholder="请选择" clearable style="width: 300px" :disabled="true">
            <el-option v-for="item in options" :key="item.value" :label="item.label" :value="item.value"> </el-option>
          </el-select>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="handleClose">取消</el-button>
          <el-button type="primary" @click="selectHandle(selectFormRef)">确认</el-button>
        </span>
      </template>
    </el-dialog>
    <!--启用/禁用分类弹窗-->
    <el-dialog v-model="dialogStatus" width="500px" :title="启用权益" >
      <el-form :model="statusChangeForm" label-width="120px" size="default">
        <el-form-item label="权益分类：" prop="privilegeCategoryTitle" :is-required="true">
          <span>{{ statusChangeForm.privilegeCategoryTitle }}</span>
        </el-form-item>
        <el-form-item label="权益ID：" prop="id">
          <span>{{ statusChangeForm.id }}</span>
        </el-form-item>
        <el-form-item label="权益名称：" prop="title">
          <span>{{ statusChangeForm.title }}</span>
        </el-form-item>
        <el-form-item label="权益简介：" prop="content">
          <span>{{ statusChangeForm.content }}</span>
        </el-form-item>
        <el-form-item label="权益类型：" prop="privilegeTypeTitle">
          <span>{{ statusChangeForm.privilegeTypeTitle }}</span>
        </el-form-item>
        <div v-if="statusChangeForm.bizStatus == 1">
          <div style="color: red;text-align: center;">
            <div style="">该权益所属权益分类已禁用</div>
            <div>请重新分配权益分类或先启用关联权益分类后重置权益状态</div>
          </div>
        </div>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button type="primary" @click="dialogStatus = false">知道了</el-button>
        </span>
      </template>
    </el-dialog>
    <!-- 券信息弹窗 -->
    <el-dialog v-model="couponDialogVisible" title="券信息" width="900px">
      <el-table :data="currentCoupons" stripe>
          <el-table-column label="种类" width="120">
            <template #default="scope">
              {{ scope.row.typeDesc || getCouponTypeName(scope.row.type) }}
            </template>
          </el-table-column>
          <el-table-column prop="ruleId" label="券ID" width="100"></el-table-column>
          <el-table-column prop="ruleNo" label="券模板编号" width="200"></el-table-column>
          <el-table-column prop="name" label="券名称" width="150"></el-table-column>
          <el-table-column label="总库存" width="100">
            <template #default="scope">
              {{ scope.row.pimCount || scope.row.stock || 0 }}
            </template>
          </el-table-column>
          <el-table-column label="可用库存" width="100">
            <template #default="scope">
              {{ scope.row.available || scope.row.storeOverCount || 0 }}
            </template>
          </el-table-column>
          <el-table-column label="剩余量" width="100">
            <template #default="scope">
              {{ scope.row.remaining || 0 }}
            </template>
          </el-table-column>
          <el-table-column label="每人限领" width="100">
            <template #default="scope">
              {{ scope.row.sendCount || 1 }}
            </template>
          </el-table-column>
      </el-table>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="couponDialogVisible = false">关闭</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>
<script lang="ts">
import { onMounted, reactive, toRefs, markRaw, ref } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getMemberListPlus, updateSortNoPlus, updateBizStatusPlus, EnablePlan, DisablePlans, GetPlanList, GetIMSProjectID, getMemberCards } from '@/api/member'
import { getMemberCategoryList, getMemberCategoryPlusList } from '@/api/memberCategory'
import { useStore } from 'vuex'
import { onBeforeRouteLeave } from 'vue-router'
import { Search } from '@element-plus/icons-vue'
import stylescontent from './stylescontent.vue'
import cardLevel from './cardLevel.vue'
import category from './category.vue'
import rewardSendSchedule from './rewardSendSchedule.vue'
import rewardSendTask from './rewardSendTask.vue'
import rewardSendRecord from './rewardSendRecord.vue'

export default {
  name: 'configures',
  data(): any {
    return {
      defaultTime: [new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 1, 1, 23, 59, 59)],
      typeOptions: [
        { value: 0, name: '全部' },
        { value: 1, name: '自动发放类权益' },
        // { value: 2, name: '参与资格类权益' },
        { value: 3, name: '展示类权益' },
      ],
      statusOptions: [
        { value: 0, name: '全部' },
        { value: 1, name: '启用' },
        { value: 2, name: '禁用' },
      ],
    }
  },
  components: {
    stylescontent,
    cardLevel,
    category,
    rewardSendSchedule,
    rewardSendTask,
    rewardSendRecord,
  },
  setup(): any {
    const store = useStore()
    const mallId: number = store.getters.mallId
    const search: any = markRaw(Search)
    const searchExpanded = ref(false)

    const state = reactive({
      activeName: 'first',
      form: {
        name: '',
        type: 0,
        status: 0,
        privilegeCategory: null,
        date: ['', ''],
        id: '',
        memberCardConfigId: null,
        joinPartInSettlement: null,
        scheduleType: null,
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        prePageIndex: 1,
        listLoading: false,
        pageData: [],
        total: 0,
      },
      mallID: store.getters.mallId,
      dialogVisible: false,
      selectForm: {
        acid: '',
        planId: '',
        acstatus: 0,
        memberPrivilegeNo: 0,
      },
      options: [],
      selectRules: {
        id: [],
      },
      selectFormRef: ref(''),
      memberCategoryList: [],
      categoryMap: new Map(),
      memberCardConfigList: [],
      dialogStatus: false,
      statusChangeForm: {
        privilegeTypeTitle: '',
        content: '',
        title: '',
        id: null,
        bizStatus: 0,
        privilegeCategoryTitle: null
      },
      couponDialogVisible: false,
      currentCoupons: []
    })

    const getList = async () => {
      state.table.listLoading = true
      const data: any = {
        bizStatus: state.form.status,
        mallId: mallId,
        pageIndex: state.table.pageIndex,
        pageSize: state.table.pageSize,
        prePageIndex: state.table.prePageIndex,
        privilegeType: state.form.type,
        showTimeBegin: state.form.date?.[0] ? state.form.date[0] + ' 00:00:00' : '',
        showTimeEnd: state.form.date?.[1] ? state.form.date[1] + ' 23:59:59' : '',
        title: state.form.name,
        privilegeCategory: state.form.privilegeCategory,
        id: state.form.id ? Number(state.form.id) : null,
        memberCardConfigId: state.form.memberCardConfigId,
        joinPartInSettlement: state.form.joinPartInSettlement,
        scheduleType: state.form.scheduleType,
      }
      const res: any = await getMemberListPlus(data)
      state.table.listLoading = false
      state.table.pageData = res?.d?.data?.data
      state.table.total = res.d.data.totalCount
    }

    const open = (row: any) => {
      ElMessageBox.prompt('排序权重:', '修改排序权重', {
        confirmButtonText: '确认',
        cancelButtonText: '取消',
        inputPattern: /^[0-9]{0,1}[0-9]{0,1}[0-9]{0,1}[0-9]{0,1}$/,
        inputErrorMessage: '请输入0-9999之间的整数',
        inputValue: row.sortNo,
      })
        .then(async (res: any) => {
          ElMessage({
            type: 'success',
            message: `修改成功！`,
          })
          const { id } = row
          const sortNo = res.value
          const msg: any = await updateSortNoPlus({ id, sortNo, mallId })
          getList()
        })
        .catch(() => {
          //
        })
    }

    const statusHandle = async (row: any) => {
      const categoryMap: any = await initMemberCategoryList();
      const category = categoryMap.get(row.privilegeCategory)
      if(row.bizStatus === 2 && category.disabled){
        state.statusChangeForm.bizStatus = row.bizStatus === 1 ? 2 : 1
        state.statusChangeForm.content = row.content
        state.statusChangeForm.title = row.title
        state.statusChangeForm.id = row.id
        state.statusChangeForm.privilegeCategoryTitle = categoryFormatter(row)
        state.statusChangeForm.privilegeTypeTitle = row.privilegeType === 1 ? "自动发放类权益" : "展示类权益"
        state.dialogStatus = true
      }else{
        ElMessageBox.confirm(`是否${row.bizStatus === 1 ? '禁用' : '启用'}`, '提示', {
          confirmButtonText: '确认',
          cancelButtonText: '取消',
        })
        .then(async () => {
          const { id } = row
          const bizStatus = row.bizStatus === 1 ? 2 : 1
          if (row.privilegeType == 1) {
            // 禁用
            if (row.bizStatus === 1) {
              let projectId = ''
              const res1: any = await GetIMSProjectID({
                mallID: row.mallId,
              })
              if (res1.m === 1 && res1.d?.bizCode === 1) {
                projectId = res1.d.data
              }
              const res: any = await DisablePlans(
                {
                  businessActivityID: row.memberPrivilegeNo,
                  planID: row.thirdPrivilegeId,
                  status: 2,
                },
                { projectID: projectId }
              )
              if (!(res.m === 1 && res.d?.bizCode === 1)) {
                ElMessage.error(res.e || res.d?.msg)
                return
              }
              updateStatus(id, bizStatus, mallId)
            } else if (row.bizStatus === 2) {
              // 如果分类已经是启用状态（bizStatus == 1），直接调用启用接口
              if (category && !category.disabled) {
                updateStatus(id, bizStatus, mallId)
                return
              }
              let projectId = ''
              const res1: any = await GetIMSProjectID({
                mallID: row.mallId,
              })
              if (res1.m === 1 && res1.d?.bizCode === 1) {
                projectId = res1.d.data
              }
              const plist: any = await GetPlanList(
                {
                  projectID: projectId,
                  businessActivityID: row.memberPrivilegeNo,
                  atype: 5,
                  pageIndex: 1,
                  pageSize: 50,
                },
                { projectID: projectId }
              )
              if (plist.m === 1 && plist.d?.bizCode === 1) {
                state.options =
                  plist.d.data?.data && plist.d.data.data?.length
                    ? plist.d.data.data.map((m: any) => {
                        return {
                          value: `${m.planID}`,
                          label: m.name,
                        }
                      })
                    : []
                state.dialogVisible = true
                state.selectForm.acid = id
                state.selectForm.planId = row.thirdPrivilegeId
                state.selectForm.memberPrivilegeNo = row.memberPrivilegeNo
                state.selectForm.acstatus = bizStatus
              } else {
                ElMessage.error(plist.e || plist.d?.Msg)
              }
            } else {
              updateStatus(id, bizStatus, mallId)
            }
          } else {
            updateStatus(id, bizStatus, mallId)
          }
        })
        .catch(() => {
          //
        })
      }
    }

    const selectHandle = (selectFormRef: any) => {
      selectFormRef.validate(async (val: boolean) => {
        if (val) {
          let projectId = ''
          const res1: any = await GetIMSProjectID({
            mallID: mallId,
          })
          if (res1.m === 1 && res1.d?.bizCode === 1) {
            projectId = res1.d.data
          }
          const res: any = await EnablePlan(
            {
              planID: state.selectForm.planId,
              status: 1,
            },
            { projectID: projectId }
          )
          if (res.m === 1 && res.d?.bizCode === 1) {
            state.dialogVisible = false
            updateStatus(state.selectForm.acid, state.selectForm.acstatus, mallId)
          } else {
            ElMessage.error(res.e || res.d?.msg)
          }
        }
      })
    }

    const updateStatus = async (id: any, bizStatus: any, mallId: any) => {
      const msg: any = await updateBizStatusPlus({ id, bizStatus, mallId })
      if (msg.m === 1) {
        if (msg.d.bizCode === 1) {
          state.selectForm.planId = ''
          state.options = []
          getList()
        } else {
          ElMessage.error(msg.d.msg)
        }
      }
    }

    const changePage = (val: any) => {
      state.table.pageIndex = val
      state.table.prePageIndex = val
      getList()
    }

    const handleReset = () => {
      state.form.name = ''
      state.form.type = 0
      state.form.status = 0
      state.form.privilegeCategory = null
      state.form.date = ['', '']
      state.form.id = ''
      state.form.memberCardConfigId = null
      state.form.joinPartInSettlement = null
      state.form.scheduleType = null
      state.table.pageIndex = 1
      getList()
    }

    const handleClose = () => {
      state.dialogVisible = false
      state.selectForm.planId = ''
      state.options = []
    }

    const showCouponDialog = (row: any) => {
      // 处理后端可能返回的不同券列表字段名
      state.currentCoupons = row.SendCoupons || row.sendCoupons || []
      state.couponDialogVisible = true
    }

    // 券类型转换
    const getCouponTypeName = (type: number) => {
      const typeMap: any = {
        1: '兑换券',
        2: '满减券',
        3: '折扣券',
        4: '停车券',
        5: '礼品券'
      }
      return typeMap[type] || type || '-'
    }

    const filterString = (val: string) => {
      if (!val) return ''
      if (val.length > 20) {
        return val.slice(0, 19) + '...'
      }
      return val
    }

    const categoryFormatter = (row :any) => {
      const value = state.categoryMap.get(row.privilegeCategory);
      return value ? value.label : row.privilegeCategory
    }
    const initMemberCategoryList = async () => {
      
      const res: any = await getMemberCategoryPlusList({ mallId: mallId })
      if (res.m === 1) {
        state.memberCategoryList = res.d.data?.map((m: any) => {
                        return {
                          value: +m.id,
                          label: m.title,
                          disabled: m.bizStatus != 1 
                        }
                      })
        state.categoryMap = new Map()
        state.memberCategoryList.forEach((item:any) => {
          state.categoryMap.set(item.value, item);
        });
        return state.categoryMap;
      }
    }

    const initMemberCardConfigList = async () => {
      const res: any = await getMemberCards({ mallId: mallId })
      if (res.m === 1) {
        const data = res.d?.data || []
        state.memberCardConfigList = data.map((m: any) => {
          return {
            value: m.cardConfigId,
            label: m.title,
          }
        })
      }
    }

    onMounted(() => {
      getList()
      initMemberCategoryList()
      initMemberCardConfigList()
    })

    onBeforeRouteLeave((to, from, next) => {
      if (to.name == 'configuresview' && to.query.id) {
        store.dispatch('app/cacheComponent', [from.name])
      } else {
        store.dispatch('app/cacheComponent', [])
      }
      next()
    })

    return {
      search,
      searchExpanded,
      ...toRefs(state),
      getList,
      open,
      statusHandle,
      handleClose,
      handleReset,
      selectHandle,
      changePage,
      filterString,
      categoryFormatter,
      showCouponDialog,
      getCouponTypeName
    }
  },
}
</script>
<style lang="scss">
.mg-tit-bar {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}

.mg-tit-buttons {
  display: flex;
  gap: 10px;
}

.email-containter {
  max-height: 600px;
  overflow-y: auto;
}
</style>
