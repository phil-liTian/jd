<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="rform" label-width="120px" size="large" :model="formData" class="search-form">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="业态级别">
                  <el-select style="width: 80%" v-model="formData.level" clearable placeholder="全部">
                    <el-option v-for="item in categoryLevel" :value="item.id" :label="item.name" :key="item.id"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="父业态">
                  <el-select style="width: 80%" v-model="formData.parentId" clearable placeholder="全部">
                    <el-option v-for="item in categoryList" :value="item.code" :label="item.name" :key="item.id"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="业态名称">
                  <el-input style="width: 80%" v-model.trim="formData.name" placeholder="请输入业态名称" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select v-model="formData.bizStatus" style="width: 80%" clearable placeholder="全部">
                    <el-option v-for="item in bizStatusList" :value="item.id" :label="item.name" :key="item.id"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item>
              <el-button size="default" :icon="Search" round @click="handleSearch">搜索</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button plain type="primary" :icon="Download">下载模板</el-button>
          <el-button plain type="primary" :icon="Download" @click="handleExport">Excel导出业态列表</el-button>
          <el-button plain type="primary" :icon="Upload" class="import-button"
            >批量导入业态
            <input
              type="file"
              class="uploads-input"
              accept="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet,application/vnd.ms-excel"
              @change="handleUpload($event)"
            />
          </el-button>

          <el-button plain type="primary" :icon="Setting" @click="handleAddAllIcon">配置【全部】图标</el-button>
          <el-button plain type="primary" :icon="Plus" @click="handleAddMallCategory">新增</el-button>
          <el-button plain type="primary" :icon="Refresh" @click="handleUpdateList">刷新</el-button>
        </div>

        <div class="mg-result-box">
          <el-table :data="tableData.list" ref="multipleTable" stripe v-loading="tableData.listLoading">
            <el-table-column prop="id" label="ID" width="60"></el-table-column>
            <el-table-column prop="parentName" label="【父业态代码】父业态名称" width="200"></el-table-column>
            <el-table-column prop="name" label="【业态代码】名称" width="160"></el-table-column>
            <el-table-column prop="icon" label="图标" width="100">
              <template v-slot="{ row }">
                <img :src="row.icon" />
              </template>
            </el-table-column>
            <el-table-column prop="weight" label="排序权重" width="120">
              <template v-slot="{ row }">
                <el-button type="text" size="small" @click="handleUpdateWeight(row.id, row.weight)">{{ row.weight }}</el-button>
              </template>
            </el-table-column>
            <el-table-column prop="categoryType" label="业态类型" width="120">
              <template v-slot="{ row }">
                {{ row.categoryType == 1 ? '餐饮' : '无' }}
              </template>
            </el-table-column>
            <el-table-column prop="createTime" label="创建时间" width="120">
              <template v-slot="{ row }"> {{ row.createTime }} </template>
            </el-table-column>
            <el-table-column prop="updateTime" label="最后修改" width="120"> </el-table-column>
            <el-table-column prop="bizStatus" label="状态" width="120">
              <template v-slot="{ row }">
                <el-tag type="success" effect="light" round v-if="row.bizStatus == 1">启用</el-tag>
                <el-tag type="info" effect="light" round v-if="row.bizStatus == 2">禁用</el-tag>
                <el-tag type="warn" effect="danger" round v-if="row.bizStatus == 3">已删除</el-tag>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="200">
              <template v-slot="{ row }">
                <el-button type="text" size="small" :icon="Edit" @click="handleEidt(row.id)">编辑</el-button>
                <el-button type="text" color="#F56C6C" size="small" :icon="Delete" @click="handleDeleteById(row.id)">删除</el-button>
                <el-button type="text" color="#909399" size="small" :icon="Lock" @click="handledUpdateStatus(row.id, row.bizStatus)" v-if="row.bizStatus == 1">
                  禁用
                </el-button>
                <el-button type="text" color="#909399" size="small" :icon="Lock" @click="handledUpdateStatus(row.id, row.bizStatus)" v-if="row.bizStatus == 2">
                  启用
                </el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <el-pagination
            v-show="tableData.totalCount > 0"
            :total="tableData.totalCount"
            :current-page="formData.pageIndex"
            :page-size="formData.pageSize"
            layout="total, prev, pager, next, jumper"
            @current-change="paginationFunc"
          />
        </div>
      </div>
    </div>
  </div>
  <el-dialog title="配置【全部】图标" v-model="isShowIconDialog" width="40%" :before-close="closeHandle">
    <el-form label-width="100px" :model="formDataIcon">
      <el-form-item label="图标" prop="icon">
        <mcCropper :options="options" @submit="submit" ref="iconCropperRef" />
      </el-form-item>
      <el-form-item label="示例" prop="">
        <a href="/assets/img/u397.png" target="_blank">下载</a>
      </el-form-item>
    </el-form>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="isShowIconDialog = false">取 消</el-button>
        <el-button type="primary" @click="handleConfirmIcon" :disabled="isDisabled">确 定</el-button>
      </span>
    </template>
  </el-dialog>
  <el-dialog title="修改排序权重" v-model="isShowWeightDialog" width="30%" :before-close="closeHandle">
    <el-form ref="weightForm" label-width="100px" :model="formDataWeight" :rules="rulesWeight">
      <el-form-item label="排序权重" prop="weight">
        <el-input style="width: 80%" v-model.trim="formDataWeight.weight" clearable></el-input>
      </el-form-item>
    </el-form>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="isShowWeightDialog = false">取 消</el-button>
        <el-button type="primary" @click="handleConfirmWeight" :disabled="isDisabled">确 定</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts">
import { defineComponent, reactive, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import { useStore } from 'vuex'
import { activityInfoStatusUpdate } from '@/api/market'
import { getCategoryList, getPageList, upload, updateStatus, exportList, deleteCategory, updateWeight, updateMainIcon } from '@/api/configure'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Search, Download, Upload, Setting, Plus, Refresh, Edit, Delete, Lock } from '@element-plus/icons-vue'
import _ from 'lodash'
import { mcCropper } from 'mc_cropper_v3'

export default defineComponent({
  name: 'mallCategory',
  components: {
    mcCropper,
  },
  setup() {
    const options = reactive({
      //上传图片展示的样式
      uploadType: 'leftRight',
      //说明
      content: '1.请上传 60PX*60PX，大小在 4MB 以内的图片。仅支持png/jpg/jpeg/gif格式。2.此图标用于用户端商户列表页分类中的“全部”筛选项。',
      // autoCrop: true,
      fixed: true,
      autoCropWidth: 60,
      autoCropHeight: 60,
    })
    let iconCropperRef = ref()
    const router = useRouter()
    const store = useStore()
    let formData = reactive({
      bizStatus: '',
      lastId: '',
      level: '',
      name: '',
      pageIndex: 1,
      pageSize: 2,
      parentId: '',
      prePageIndex: '',
      projectId: 1,
    })
    let formDataIcon = reactive({
      icon: '',
      projectId: store.getters.projectId,
    })
    let formDataWeight = reactive({
      id: '',
      weight: '',
    })
    let rulesWeight = reactive({
      weight: [
        { required: true, message: '请输入权重', trigger: 'blur' },
        { pattern: /(^[0-9]*[1-9][0-9]*$)/, message: '请填写正确的权重', trigger: 'blur' },
      ],
    })
    let weightForm = ref(null)
    let categoryLevel = ref([
      { id: 1, name: '一级' },
      { id: 2, name: '二级' },
    ])
    let categoryList = ref([])
    let bizStatusList = ref([
      { id: 1, name: '启用' },
      { id: 2, name: '禁用' },
      { id: 3, name: '已删除' },
    ])

    let tableData = reactive({
      list: [],
      totalCount: 0,
      totalPage: 0,
      listLoading: false,
    })
    let isShowIconDialog = ref(false)
    let isShowWeightDialog = ref(false)
    let msg = ref('')
    let statedata = reactive({
      id: '',
      isDelete: 0,
      activityStatus: 1,
    })
    let isDisabled = ref(false)

    let paginationFunc = async (cur: number) => {
      formData.pageIndex = cur
      await getPageListData()
    }

    let getCategoryListData = async () => {
      let res: any = await getCategoryList({ projectId: 1 })
      if (res.m == 1) {
        categoryList.value = res.d.data
      }
    }
    let getPageListData = async () => {
      tableData.listLoading = true
      let res: any = await getPageList({ ...formData })
      if (res.m == 1) {
        tableData.listLoading = false
        let { list, totalCount, totalPage, pageIndex, pageSize } = res.d.data
        tableData.list = list
        tableData.totalCount = totalCount
        tableData.totalPage = totalPage
        formData.pageIndex = pageIndex
        formData.pageSize = pageSize
      }
    }
    let handleExport = async () => {
      let res: any = await exportList({ ...formData })
      if (res.m == 1) {
        //pageList.value = res.d.data
      }
    }
    let handleUpload = async (e: any) => {
      let file = e.target.files[0]
      console.log(file)
      let postData = {
        projectId: 1,
        file,
      }
      let res: any = await upload({ ...postData })
      if (res.m == 1) {
        //pageList.value = res.d.data
      }
    }
    let handleUpdateList = async () => {
      formData.pageIndex = 1
      getPageListData()
    }
    let handleEidt = async (id: number) => {
      router.push({
        name: 'mallCategoryAdd',
        query: { projectId: store.getters.projectId, id },
      })
    }
    let handleDeleteById = async (id: number) => {
      ElMessageBox.confirm('确定删除该业态吗？', '删除业态', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      }).then(async () => {
        let res: any = await deleteCategory({ id })
        if (res.m == 1) {
          let { bizCode, msg } = res.d
          if (bizCode == 1) {
            ElMessage({
              message: '删除成功',
              type: 'success',
              offset: 70,
              duration: 1300,
              onClose: async () => {
                await getPageListData()
              },
            })
          } else {
            ElMessage({
              message: msg,
              type: 'error',
              offset: 70,
              duration: 1300,
              onClose: async () => {
                await getPageListData()
              },
            })
          }
        } else {
          ElMessage({
            message: '删除失败',
            type: 'error',
            offset: 70,
            duration: 1300,
            onClose: async () => {
              await getPageListData()
            },
          })
        }
      })
    }
    let handledUpdateStatus = async (id: number, status: number) => {
      let title = status == 1 ? '禁用' : '启用'
      ElMessageBox.confirm(`确定${title}该业态吗？`, `${title}业态`, {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      }).then(async () => {
        let postData = {
          id,
          bizStatus: status == 1 ? 2 : 1,
        }
        let res: any = await updateStatus({ ...postData })
        if (res.m == 1) {
          let { bizCode, msg } = res.d
          if (bizCode == 1) {
            ElMessage({
              message: `已${title}`,
              type: 'success',
              offset: 70,
              duration: 1300,
              onClose: async () => {
                await getPageListData()
              },
            })
          } else {
            ElMessage({
              message: msg,
              type: 'error',
              offset: 70,
              duration: 1300,
              onClose: async () => {
                await getPageListData()
              },
            })
          }
        } else {
          ElMessage({
            message: `${title}失败`,
            type: 'error',
            offset: 70,
            duration: 1300,
            onClose: async () => {
              await getPageListData()
            },
          })
        }
      })
    }
    let handleSearch = async () => {
      formData.pageIndex = 1
      await getPageListData()
    }
    let handleUpdateWeight = (id: any, weight: any) => {
      isShowWeightDialog.value = true
      formDataWeight.id = id
      formDataWeight.weight = weight
    }
    let handleConfirmWeight = async () => {
      ;(weightForm as any).value.validate(async (valid: boolean) => {
        if (valid) {
          isDisabled.value = true
          let id = formDataWeight.id
          let weight = formDataWeight.weight
          let res: any = await updateWeight({ id, weight })
          if (res.m == 1) {
            ElMessage({
              message: '修改成功',
              type: 'success',
              offset: 70,
              duration: 1300,
              onClose: async () => {
                isShowWeightDialog.value = false
                await getPageListData()
              },
            })
          }
          isDisabled.value = false
        }
      })
    }
    let closeHandle = () => {}
    const submit = (item: any) => {
      formDataIcon.icon = item.fullPath
      iconCropperRef.value.showImg(item.fullPath)
      console.log(formDataIcon.icon, 'imagePath')
    }
    let handleConfirmIcon = async () => {
      isDisabled.value = true
      let res: any = await updateMainIcon(formDataIcon)
      if (res.m == 1) {
        ElMessage.success({
          message: '操作成功',
          type: 'success',
          offset: 70,
          duration: 1300,
          onClose: () => {
            isShowIconDialog.value = false
          },
        })
      }
      isDisabled.value = false
    }
    let confirmHandleLast = _.throttle(handleConfirmIcon, 5000)

    let editActivityHandle = (row: any, isedit: number) => {
      let { id, activityRuleId: ruleid } = row
      router.push({
        name: 'mallCategoryAdd',
        query: { mallID: store.getters.mallId, id, ruleid, isedit },
      })
    }
    let handleAddMallCategory = () => {
      router.push({
        name: 'mallCategoryAdd',
        // query: { mallID: store.getters.mallId },
      })
    }
    let handleAddAllIcon = () => {
      isShowIconDialog.value = true
    }
    onMounted(async () => {
      getCategoryListData()
      getPageListData()
    })
    return {
      options,
      iconCropperRef,
      categoryLevel,
      categoryList,
      bizStatusList,
      weightForm,
      formData,
      formDataIcon,
      formDataWeight,
      rulesWeight,
      statedata,
      tableData,
      handleSearch,
      handleExport,
      handleUpload,
      handleEidt,
      handleUpdateList,
      handleDeleteById,
      handledUpdateStatus,
      handleUpdateWeight,
      paginationFunc,
      msg,
      isShowIconDialog,
      isShowWeightDialog,
      closeHandle,
      submit,
      handleConfirmIcon,
      handleConfirmWeight,
      isDisabled,
      confirmHandleLast,
      editActivityHandle,
      handleAddAllIcon,
      handleAddMallCategory,
      Search,
      Download,
      Upload,
      Setting,
      Plus,
      Refresh,
      Edit,
      Delete,
      Lock,
    }
  },
})
</script>
<style lang="scss">
.import-button {
  position: relative;
  .uploads-input {
    position: absolute;
    width: 100%;
    height: 100%;
    top: 0;
    left: 0;
    z-index: 2;
    opacity: 0;
  }
}
</style>
