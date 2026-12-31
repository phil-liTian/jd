<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div v-show="activeName === 'first'">
        <div class="mg-search-box">
          <el-form ref="sform" label-width="170px" size="large" :model="form">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="权益名称">
                  <el-input v-model="form.name" placeholder="请输入权益名称" clearable maxlength="10"> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="权益类型">
                  <el-select v-model="form.privilegeType" style="width: 100%" clearable filterable placeholder="请选择权益类型">
                    <el-option v-for="item in typeOptions" :value="item.value" :label="item.name" :key="item.value"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select v-model="form.status" style="width: 100%" clearable placeholder="请选择状态">
                    <el-option v-for="item in statusOptions" :value="item.value" :label="item.name" :key="item.value"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="展示期限">
                  <el-date-picker
                    :default-time="defaultTime"
                    value-format="YYYY-MM-DD HH:mm:ss"
                    v-model="form.date"
                    type="datetimerange"
                    range-separator="-"
                    start-placeholder="开始时间"
                    end-placeholder="结束时间"
                    style="width: 100%"
                  >
                  </el-date-picker>
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item>
              <el-button size="default" :icon="search" @click="getList" round class="search-btn wd-80">搜索</el-button>
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <el-button
            size="default"
            :disabled="!checkPermission('MemberPlusPrivilegeEdit', siteID)"
            type="primary"
            @click="$router.push({ name: 'privilegeedit', query: { mallID } })"
            >新增权益</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table :data="table.pageData" ref="multipleTable" stripe v-loading="table.listLoading">
            <el-table-column prop="ID" label="权益ID" width="120"></el-table-column>
            <el-table-column prop="Name" label="权益名称"></el-table-column>
            <el-table-column prop="PrivilegeType" label="权益类型">
              <template v-slot="{ row }">
                <span v-if="row.PrivilegeType == 3">自动发放类权益</span>
                <span v-else-if="row.PrivilegeType == 2">第三方权益</span>
                <span v-else-if="row.PrivilegeType == 1">展示类权益</span>
                <span v-else-if="row.PrivilegeType == 5">参与资格类权益</span>
                <span v-else></span>
              </template>
            </el-table-column>
            <el-table-column prop="SupportCardList" label="适用范围">
              <template v-slot="{ row }">
                <span v-if="row.IncludeAllCardConfig">全部付费会员</span>
                <span v-else-if="row.SupportCardList && row.SupportCardList.length">{{ row.SupportCardList }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="" label="展示期限">
              <template #default="scope">
                <span v-if="scope.row.ShowForever">长期</span>
                <span v-else>{{ scope.row.ShowStartTime + '-' + scope.row.ShowEndTime }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="status" label="状态" width="120">
              <template v-slot="{ row }">
                <el-tag type="info" v-if="row.Del">已删除</el-tag>
                <el-tag type="danger" v-else-if="row.Status != 1">禁用</el-tag>
                <el-tag type="success" v-else-if="row.Status == 1">启用</el-tag>
                <span v-else></span>
              </template>
            </el-table-column>
            <el-table-column prop="rank" label="排序权重" width="120">
              <template v-slot="{ row }">
                <el-button type="text" size="small" :disabled="!checkPermission('MemberPlusPrivilegeEdit', siteID)" @click="open(row)">{{ row.Rank }}</el-button>
              </template>
            </el-table-column>
            <el-table-column prop="CreateTime" label="创建时间"></el-table-column>
            <el-table-column prop="Updator" label="最后更新人"></el-table-column>
            <el-table-column prop="UpdateTime" label="最后修改时间"></el-table-column>
            <el-table-column label="操作" width="160">
              <template v-slot="{ row }">
                <el-button
                  type="text"
                  size="small"
                  v-if="row.Status != 1 && row.Del === false"
                  @click="$router.push({ name: 'privilegeedit', query: { mallID, id: row.ID } })"
                  :disabled="!checkPermission('MemberPlusPrivilegeEdit', siteID)"
                  >编辑</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="row.Status == 1 || row.Del"
                  @click="$router.push({ name: 'privilegeedit', query: { mallID, id: row.ID }, params: { readOnly: true } })"
                  :disabled="!checkPermission('MemberPlusPrivilegeList', siteID)"
                  >查看</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="row.Status != 1 && row.Del === false"
                  @click="statusHandle(row)"
                  :disabled="!checkPermission('MemberPlusPrivilegeEdit', siteID)"
                  >启用</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="row.Status === 1 && row.Del === false"
                  @click="statusHandle(row)"
                  :disabled="!checkPermission('MemberPlusPrivilegeEdit', siteID)"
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
            v-model:page="table.PageIndex"
            v-model:limit="table.PageSize"
            layout="total, prev, pager, next, jumper"
            @current-change="changePage"
          />
        </div>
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
  </div>
</template>
<script lang="ts">
import { onMounted, reactive, toRefs, markRaw, defineAsyncComponent, ref } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { EnablePlan, DisablePlans, GetPlanList, GetIMSProjectID } from '@/api/member'
import { getListPrivilege, changePrivilegeStatus, changePrivilegeRank } from '@/api/vip'
import { useStore } from 'vuex'
import { onBeforeRouteLeave } from 'vue-router'
import { Search } from '@element-plus/icons-vue'

export default {
  name: 'configures',
  data(): any {
    return {
      siteID:Number(process.env.VUE_APP_SITE_ID_MEMBERPRO),
      defaultTime: [new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 1, 1, 23, 59, 59)],
      typeOptions: [
        { value: 0, name: '全部' },
        { value: 1, name: '只展示' },
        { value: 2, name: '第三方权益' },
        { value: 3, name: '自动发放类权益' },
        { value: 5, name: '参与资格类权益' },
      ],
      statusOptions: [
        { value: 0, name: '全部' },
        { value: 1, name: '启用' },
        { value: 2, name: '禁用' },
      ],
    }
  },
  components: {},
  setup(): any {
    const store = useStore()
    const mallId: number = store.getters.mallId
    const search: any = markRaw(Search)

    const state = reactive({
      activeName: 'first',
      form: {
        name: '',
        privilegeType: 0,
        status: 0,
        date: ['', ''],
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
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
        thirdPrivilegeId: '',
      },
      options: [],
      selectRules: {
        id: [],
      },
      selectFormRef: ref(''),
    })

    const getList = async () => {
      state.table.listLoading = true
      const data = {
        Status: state.form.status == 0 ? -1 : state.form.status == 2 ? 0 : 1,
        MallID: mallId,
        PageIndex: state.table.pageIndex,
        PageSize: state.table.pageSize,
        PrivilegeType: state.form.privilegeType,
        ShowStartTime: state.form.date?.[0],
        ShowEndTime: state.form.date?.[1],
        Name: state.form.name,
      }
      const res: any = await getListPrivilege(data)
      state.table.listLoading = false
      state.table.pageData = res?.d?.List
      state.table.total = res.d.Count
    }

    const open = (row: any) => {
      ElMessageBox.prompt('排序权重:', '修改排序权重', {
        confirmButtonText: '确认',
        cancelButtonText: '取消',
        inputPattern: /^[0-9]{0,1}[0-9]{0,1}[0-9]{0,1}[0-9]{0,1}$/,
        inputErrorMessage: '请输入0-9999之间的整数',
        inputValue: row.rank,
      })
        .then(async (res: any) => {
          ElMessage({
            type: 'success',
            message: `修改成功！`,
          })
          const dataRank = {
            MallID: mallId,
            ID: row.ID,
            Rank: res.value,
          }
          const msg: any = await changePrivilegeRank(dataRank)
          getList()
        })
        .catch(() => {
          //
        })
    }

    const statusHandle = (row: any) => {
      ElMessageBox.confirm(`是否${row.Status === 1 ? '禁用' : '启用'}`, '提示', {
        confirmButtonText: '确认',
        cancelButtonText: '取消',
      })
        .then(async () => {
          const id = row.ID
          const status = row.Status === 1 ? 0 : 1

          if (row.PrivilegeType == 3) {
            // 禁用
            if (row.Status === 1) {
              let projectId = ''
              const res1: any = await GetIMSProjectID({
                mallID: row.MallID,
              })
              if (res1.m === 1 && res1.d?.bizCode === 1) {
                projectId = res1.d.data
              }
              const res: any = await DisablePlans(
                {
                  businessActivityID: id,
                  planID: row.AutoMarketingRules[0]?.RuleID,
                  status: 2,
                },
                { projectID: projectId }
              )
              if (!(res.m === 1 && res.d?.bizCode === 1)) {
                ElMessage.error(res.e || res.d?.msg)
                return
              }
              updateStatus(id, status, mallId)
            } else if (row.Status === 0) {
              // 启用
              let projectId = ''
              const res1: any = await GetIMSProjectID({
                mallID: row.MallID,
              })
              if (res1.m === 1 && res1.d?.bizCode === 1) {
                projectId = res1.d.data
              }
              const plist: any = await GetPlanList(
                {
                  projectID: projectId,
                  businessActivityID: id,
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
                if (row.AutoMarketingRules != null) {
                  var autoMarketingRule = row.AutoMarketingRules[0]
                  state.selectForm.planId = autoMarketingRule.RuleID
                }
                state.selectForm.acstatus = status
              } else {
                ElMessage.error(plist.e || plist.d?.Msg)
              }
            } else {
              updateStatus(id, status, mallId)
            }
          } else {
            updateStatus(id, status, mallId)
          }
        })
        .catch(() => {
          //
        })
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

    const updateStatus = async (id: any, status: any, mallId: any) => {
      const data = {
        MallID: mallId,
        ID: id,
        Status: status,
      }
      const msg: any = await changePrivilegeStatus(data)
      if (msg.m === 1) {
        state.selectForm.planId = ''
        state.options = []
        getList()
      } else {
        ElMessage.error(msg.d.msg)
      }
    }

    const changePage = (val: any) => {
      state.table.pageIndex = val
      getList()
    }

    const handleClose = () => {
      state.dialogVisible = false
      state.selectForm.planId = ''
      state.options = []
    }

    const filterString = (val: string) => {
      if (!val) return ''
      if (val.length > 20) {
        return val.slice(0, 19) + '...'
      }
      return val
    }

    onMounted(() => {
      getList()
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
      ...toRefs(state),
      getList,
      open,
      statusHandle,
      handleClose,
      selectHandle,
      changePage,
      filterString,
    }
  },
}
</script>
<style lang="scss">
.email-containter {
  max-height: 600px;
  overflow-y: auto;
}
</style>
