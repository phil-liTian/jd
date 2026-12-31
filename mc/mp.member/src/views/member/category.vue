<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-search-box">
        <el-form ref="sform" label-width="170px" size="large" :model="form">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="权益分类">
                <el-input v-model="form.name" placeholder="请输入权益名称" clearable maxlength="10"> </el-input>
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
          @click="addForm()"
          >新增分类</el-button
        >
      </div>

      <div class="mg-result-box">
        <el-table :data="table.pageData" ref="multipleTable" stripe v-loading="table.listLoading">
          <el-table-column prop="id" label="分类ID" width="120"></el-table-column>
          <el-table-column prop="title" label="权益分类"></el-table-column>
          <el-table-column prop="descContent" label="简介"></el-table-column>
          <el-table-column prop="bizStatus" label="状态" width="120">
            <template v-slot="{ row }">
              <el-tag type="info" v-if="row.bizStatus == 3">删除</el-tag>
              <el-tag type="danger" v-else-if="row.bizStatus == 2">禁用</el-tag>
              <el-tag type="success" v-else-if="row.bizStatus == 1">启用</el-tag>
              <span v-else></span>
            </template>
          </el-table-column>
          <el-table-column prop="sortNo" label="排序权重"  width="120">
              <template v-slot="{ row }">
                <el-button type="text" size="small" :disabled="!checkPermission('MemberPrivilegeEdit', 5)" @click="open(row)">{{ row.sortNo }}</el-button>
              </template>
          </el-table-column>
          <el-table-column prop="createTime" label="创建时间"></el-table-column>
          <el-table-column prop="updator" label="最后更新人"></el-table-column>
          <el-table-column prop="updateTime" label="最后修改时间"></el-table-column>
          <el-table-column label="操作" width="160" fixed="right">
            <template v-slot="{ row }">
              <el-button type="text" size="small" v-if="row.bizStatus === 2" @click="statusHandle(row, row.bizStatus)" :disabled="!checkPermission('MemberPrivilegeEdit', 5)"
                >启用</el-button>
              <el-button type="text" size="small" v-if="row.bizStatus === 1" @click="statusHandle(row, row.bizStatus)" :disabled="!checkPermission('MemberPrivilegeEdit', 5)"
                >禁用</el-button>
              <el-button
                type="text"
                size="small"
                @click="editForm(row)"
                :disabled="!checkPermission('MemberPrivilegeEdit', 5)"
                >编辑</el-button>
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

    <!--新增/编辑分类弹窗-->
    <el-dialog v-model="dialogAdd" width="500px" :title="dialogAddTitle">
      <el-form ref="AddFormRef" :rules="addRules" :model="addOrEditForm" label-width="80px" size="default">
        <el-form-item label="分类名称" prop="title">
          <el-input v-model="addOrEditForm.title" placeholder="请输入分类名称" clearable maxlength="10" > </el-input>
        </el-form-item>
        <el-form-item label="排序权重" prop="sortNo">
          <el-input-number v-model="addOrEditForm.sortNo" :precision="0" :step="1" :max="9999" :min="0" />
        </el-form-item>
        <el-form-item label="简介" prop="descContent">
          <el-input
              placeholder="请输入" clearable
              type="textarea" v-model="addOrEditForm.descContent"
              :rows="5" maxlength="1024"
            >
            </el-input>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="handleClose">取消</el-button>
          <el-button type="primary" @click="addOrEdit(AddFormRef)">确认</el-button>
        </span>
      </template>
    </el-dialog>

    <!--启用/禁用分类弹窗-->
    <el-dialog v-model="dialogStatus" width="500px" :title="dialogStatusTitle" >
      <el-form :model="statusChangeForm" label-width="80px" size="default">
        <el-form-item label="分类名称" prop="title">
          <el-input v-model="statusChangeForm.title" placeholder="请输入分类名称"  readonly="true" clearable maxlength="10" > </el-input>
        </el-form-item>
        <el-form-item label="排序权重" prop="sortNo">
          <el-input-number v-model="statusChangeForm.sortNo" disabled="true" :precision="0" :step="1" :max="9999" :min="0" />
        </el-form-item>
        <el-form-item label="简介" prop="descContent">
          <el-input
              placeholder="请输入" clearable readonly="true"
              type="textarea" v-model="statusChangeForm.descContent"
              :rows="5" maxlength="1024"
            >
            </el-input>
        </el-form-item>
        <el-form-item v-if="statusChangeForm.bizStatus == 2">
          <div style="color: red;">
            <div>该分类下当前有{{statusChangeForm.effectiveRightsNumber}}个有效权益，</div>
            <div>如禁用此分类，关联权益将同步禁用，是否确定禁用？</div>
          </div>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="dialogStatus = false">取消</el-button>
          <el-button type="primary" @click="statusChange">确认</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>
<script lang="ts">
import { onMounted, reactive, toRefs, markRaw, ref } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getMemberCategoryPage, updateBizStatus, savePrivilegeCategory, updateSortNo } from '@/api/memberCategory'
import { getBindPrivilegeCategoryNumber } from '@/api/member'
import { useStore } from 'vuex'
import { onBeforeRouteLeave } from 'vue-router'
import { Search } from '@element-plus/icons-vue'

export default {
  name: 'configures',
  data(): any {
    return {
      statusOptions: [
        { value: 0, name: '全部' },
        { value: 1, name: '启用' },
        { value: 2, name: '禁用' },
      ],
    }
  },
  setup(): any {
    const store = useStore()
    const mallId: number = store.getters.mallId
    const search: any = markRaw(Search)

    const state = reactive({
      loading: false,
      activeName: 'first',
      mallId: useStore().getters.mallId,
      form: {
        name: '',
        type: 0,
        status: 0,
      },
      addOrEditForm: {
        title: '',
        sortNo: 0,
        descContent: '',
        id: null
      },
      statusChangeForm: {
        title: '',
        sortNo: 0,
        descContent: '',
        id: null,
        bizStatus: 0,
        effectiveRightsNumber: 0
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
      dialogAdd: false,
      dialogStatus: false,
      options: [],
      addRules: {
        title: [{ required: true, message: '请输入分类名称', trigger: 'blur' }],
        sortNo: [{ required: false, message: '请输入排序权重', trigger: 'blur' }],
        descContent: [{ required: false, message: '请输入分类描述', trigger: 'blur' }],
      },
      AddFormRef: ref('AddFormRef'),
      dialogAddTitle:"",
      dialogStatusTitle:"",
    })
    const getList = async () => {
      state.table.listLoading = true
      const data = {
        bizStatus: state.form.status,
        title: state.form.name,
        mallId: mallId,
        pageIndex: state.table.pageIndex,
        pageSize: state.table.pageSize,
        prePageIndex: state.table.prePageIndex
      }
      const res: any = await getMemberCategoryPage(data)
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

    const changePage = (val: any) => {
      state.table.pageIndex = val
      state.table.prePageIndex = val
      getList()
    }

    const handleClose = () => {
      state.dialogAdd = false
      state.options = []
    }

    const filterString = (val: string) => {
      if (!val) return ''
      if (val.length > 20) {
        return val.slice(0, 19) + '...'
      }
      return val
    }
    const addForm = () => {
      state.dialogAdd = true
      state.dialogAddTitle = "新增分类"
      state.addOrEditForm.title =  ''
      state.addOrEditForm.sortNo =  0
      state.addOrEditForm.descContent =  ''
      state.addOrEditForm.id = null
    }
    const editForm = (row: any) => {
      state.dialogAdd = true
      state.dialogAddTitle = "修改分类"
      state.addOrEditForm.title =  row.title
      state.addOrEditForm.sortNo =  row.sortNo
      state.addOrEditForm.descContent =  row.descContent
      state.addOrEditForm.id = row.id
    }
    const addOrEdit = (AddFormRef: any) => {
      AddFormRef.validate(async (valid: boolean) => {
        if (valid) {
          state.loading = true
          const _data = {
            title: state.addOrEditForm.title,
            sortNo: state.addOrEditForm.sortNo,
            descContent: state.addOrEditForm.descContent,
            id: state.addOrEditForm.id,
            mallId: state.mallId,
          }
          // 这里应该调用新增或编辑分类的API
          // 由于原代码中没有对应的API方法，我添加一个模拟的实现
          try {
            
            const res: any = await savePrivilegeCategory({ ..._data})
            state.loading = false
            if (res.m === 1) {
              if (res.d.bizCode === 1) {
                ElMessage.success('提交成功')
                getList() // 刷新列表
              } else {
                ElMessage.error(res.d.msg)
              }
            }
          } catch (error) {
            ElMessage.error('操作失败，请重试')
          } finally {
            state.dialogAdd = false
          }
        }
      })
    }

    const statusHandle = async (row: any,bizStatus: number) => {
      state.dialogStatus = true
      state.dialogStatusTitle = bizStatus === 1 ? "禁用分类" : "启用分类";
      state.statusChangeForm.bizStatus =  row.bizStatus === 1 ? 2 : 1
      state.statusChangeForm.title =  row.title
      state.statusChangeForm.sortNo =  row.sortNo
      state.statusChangeForm.descContent =  row.descContent
      state.statusChangeForm.id = row.id
      if(bizStatus === 1){
        const msg: any = await getBindPrivilegeCategoryNumber({ privilegeCategory: row.id })
        if (msg.m === 1) {
          if (msg.d.bizCode === 1) {
            state.statusChangeForm.effectiveRightsNumber = msg.d.data
          }
        }
      }
    }

    const statusChange = () => {
      // if(state.statusChangeForm.bizStatus === 2 && state.statusChangeForm.effectiveRightsNumber > 0){
      //   ElMessageBox.confirm(`该分类下当前有${state.statusChangeForm.effectiveRightsNumber}个有效权益，是否确定禁用？`, '提示', {
      //     confirmButtonText: '确认',
      //     cancelButtonText: '取消',
      //   })
      //   .then(async () => {
      //     updateStatus(state.statusChangeForm.id, state.statusChangeForm.bizStatus, state.mallId)
      //   }).catch(() => {
      //     //
      //   })
      // }else{
        updateStatus(state.statusChangeForm.id, state.statusChangeForm.bizStatus, state.mallId)
      // }
    }

    const updateStatus = async (id: any, bizStatus: any, mallId: any) => {
      const msg: any = await updateBizStatus({ id, bizStatus, mallId })
      if (msg.m === 1) {
        state.dialogStatus = false
        if (msg.d.bizCode === 1) {
          state.options = []
          getList()
        } else {
          ElMessage.error(msg.d.msg)
        }
      }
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
      changePage,
      filterString,
      addForm,
      editForm,
      addOrEdit,
      statusChange,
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
