<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <el-tabs v-model="activeName" class="search-tabs">
        <el-tab-pane label="会员权益配置" name="first"></el-tab-pane>
        <el-tab-pane label="页面装修" name="second" v-if="false"></el-tab-pane>
        <el-tab-pane label="可见范围" name="third" v-if="false"></el-tab-pane>
        <el-tab-pane label="权益分类" name="category"></el-tab-pane>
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
            

            <el-form-item>
              <el-button size="default" :icon="search" @click="getList" round class="search-btn wd-80">搜索</el-button>
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <el-button
            size="default"
            :disabled="!checkPermission('MemberPrivilegeEdit', 5)"
            type="primary"
            @click="$router.push({ name: 'configuresedit', query: { mallID } })"
            >新增权益</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table :data="table.pageData" ref="multipleTable" stripe v-loading="table.listLoading">
            <el-table-column prop="id" label="权益ID" width="120"></el-table-column>
            <el-table-column prop="title" label="权益名称"></el-table-column>
            <el-table-column prop="privilegeCategory" label="权益分类" :formatter="categoryFormatter"></el-table-column>
            <el-table-column prop="privilegeType" label="权益类型">
              <template v-slot="{ row }">
                <span v-if="row.privilegeType == 3">展示类权益</span>
                <span v-else-if="row.privilegeType == 2">参与资格类权益</span>
                <span v-else-if="row.privilegeType == 1">自动发放类权益</span>
                <span v-else></span>
              </template>
            </el-table-column>
            <el-table-column prop="memberCardConfigs" label="可解锁卡级">
              <template v-slot="{ row }">
                <span v-if="row.includeAllCardConfig">全部会员等级</span>
                <span v-else-if="row.memberCardConfigs && row.memberCardConfigs.length" :title="row.memberCardConfigs.map((f) => f.title).join(',')">{{
                  filterString(row.memberCardConfigs.map((f :any) => f.title).join(','))
                }}</span>
                <span v-if="row.supportNormal">非会员</span>
              </template>
            </el-table-column>
            <el-table-column prop="" label="展示期限">
              <template #default="scope">
                <span v-if="scope.row.showForever">长期</span>
                <span v-else>{{ scope.row.showStartTime + '-' + scope.row.showEndTime }}</span>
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
                <el-button type="text" size="small" :disabled="!checkPermission('MemberPrivilegeEdit', 5)" @click="open(row)">{{ row.sortNo }}</el-button>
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
                  @click="$router.push({ name: 'configuresedit', query: { mallID, id: row.id } })"
                  :disabled="!checkPermission('MemberPrivilegeEdit', 5)"
                  >编辑</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="row.bizStatus === 1"
                  @click="$router.push({ name: 'configuresview', query: { mallID, id: row.id } })"
                  :disabled="!checkPermission('MemberPrivilege', 5)"
                  >查看</el-button
                >
                <el-button type="text" size="small" v-if="row.bizStatus === 2 && (row.showForever || (!row.showForever && new Date(row.showEndTime).getTime() > new Date().getTime()))" @click="statusHandle(row)" :disabled="!checkPermission('MemberPrivilegeEdit', 5)"
                  >启用</el-button
                >
                <el-button type="text" size="small" v-if="row.bizStatus === 1" @click="statusHandle(row)" :disabled="!checkPermission('MemberPrivilegeEdit', 5)"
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
  </div>
</template>
<script lang="ts">
import { onMounted, reactive, toRefs, markRaw, ref } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getMemberList, updateSortNo, updateBizStatus, EnablePlan, DisablePlans, GetPlanList, GetIMSProjectID } from '@/api/member'
import { getMemberCategoryList } from '@/api/memberCategory'
import { useStore } from 'vuex'
import { onBeforeRouteLeave } from 'vue-router'
import { Search } from '@element-plus/icons-vue'
import stylescontent from './stylescontent.vue'
import cardLevel from './cardLevel.vue'
import category from './category.vue'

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
  },
  setup(): any {
    const store = useStore()
    const mallId: number = store.getters.mallId
    const search: any = markRaw(Search)

    const state = reactive({
      activeName: 'first',
      form: {
        name: '',
        type: 0,
        status: 0,
        privilegeCategory: null,
        date: ['', ''],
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
      dialogStatus: false,
      statusChangeForm: {
        privilegeTypeTitle: '',
        content: '',
        title: '',
        id: null,
        bizStatus: 0,
        privilegeCategoryTitle: null
      },
    })

    const getList = async () => {
      state.table.listLoading = true
      const data = {
        bizStatus: state.form.status,
        mallId: mallId,
        pageIndex: state.table.pageIndex,
        pageSize: state.table.pageSize,
        prePageIndex: state.table.prePageIndex,
        privilegeType: state.form.type,
        showTimeBegin: state.form.date?.[0],
        showTimeEnd: state.form.date?.[1],
        title: state.form.name,
        privilegeCategory: state.form.privilegeCategory,
      }
      const res: any = await getMemberList(data)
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
          const msg: any = await updateSortNo({ id, sortNo, mallId })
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
      const msg: any = await updateBizStatus({ id, bizStatus, mallId })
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

    const categoryFormatter = (row :any) => {
      const value = state.categoryMap.get(row.privilegeCategory);
      return value ? value.label : row.privilegeCategory
    }
    const initMemberCategoryList = async () => {
      
      const res: any = await getMemberCategoryList({ mallId: mallId })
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

    onMounted(() => {
      getList()
      initMemberCategoryList()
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
      categoryFormatter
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
