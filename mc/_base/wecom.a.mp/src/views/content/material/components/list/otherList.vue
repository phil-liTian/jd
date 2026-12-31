<template>
  <div>
    <!-- 查询条件 -->
    <div class="mg-search-box">
      <el-form ref="searchFormRef" label-width="120px" size="large" :model="form" class="search-form" @submit.stop.prevent>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="素材名称" prop="name">
              <el-input v-model="form.name" placeholder="" clearable></el-input>
            </el-form-item>
          </el-col>
        </el-row>
        <el-form-item>
          <el-button size="default" plain type="primary" @click="handleSearch()" :icon="Search">查询</el-button>
          <el-button size="default" plain type="default" @click="resetForm(searchFormRef)">重置</el-button>
        </el-form-item>
      </el-form>
    </div>
    <!-- 操作按钮 -->
    <div class="mg-operation-box">
      <el-button plain type="primary" @click="handleAdd" v-if="checkPermission(qyPermisstion.MaterialEdit)">添加素材</el-button>
    </div>
    <!-- 数据表格 -->
    <div class="mg-result-box">
      <el-table :data="table.pageData" ref="multipleTable" stripe v-loading="table.listLoading">
        <el-table-column prop="id" label="素材编号" min-width="100"></el-table-column>
        <el-table-column prop="name" label="素材名称" min-width="120"></el-table-column>
        <el-table-column label="素材内容" min-width="100">
          <template v-slot="scope">
            <el-button type="primary" text size="small" @click="handleLook(scope.row)">查看</el-button>
          </template>
        </el-table-column>
        <el-table-column prop="updator" label="最近修改人" min-width="120"></el-table-column>
        <el-table-column prop="updateTime" label="最近修改时间" min-width="120"></el-table-column>
        <el-table-column fixed="right" label="操作" width="150">
          <template v-slot="scope">
            <template v-if="checkPermission(qyPermisstion.MaterialEdit)">
              <el-button type="primary" text size="small" @click="handleEdit(scope.row)">编辑</el-button>
              <el-button type="primary" text size="small" @click="handleDel(scope.row)">删除</el-button>
            </template>
          </template>
        </el-table-column>
      </el-table>
    </div>
    <div class="mg-pagination-box">
      <el-pagination
        v-show="table.total > 0"
        :total="table.total"
        :current-page="table.pageIndex"
        :page-size="table.pageSize"
        layout="total, prev, pager, next, jumper"
        @current-change="handleSearch"
      />
    </div>

    <!-- 素材编辑组件 -->
    <materialEdit ref="materialEditRef" :mallId="mallId" :type="props.type" @ok="handleSearch()" />
  </div>
</template>

<script lang="ts" setup>
import { reactive, onMounted, ref } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useStore } from 'vuex'
import { ElMessage, ElMessageBox, FormInstance } from 'element-plus'
import { Search } from '@element-plus/icons-vue'
import { getMaterialListApi, delMaterialApi } from '@/api/wecom/content'
import materialEdit from '../materialEdit.vue'
import config from '@/utils/config'

interface Props {
  type: number
}
const props = withDefaults(defineProps<Props>(), {})

const router = useRouter()
const route = useRoute()
const store = useStore()

// 项目ID
const mallId = route.query.mallID ? parseInt(route.query.mallID as string) : undefined
const searchFormRef = ref<FormInstance>()
// 查询条件
const form = reactive({
  name: '',
})
// 表格对象
const table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  listLoading: false,
})
// 模板编辑弹窗组件ref
const materialEditRef = ref<InstanceType<typeof materialEdit>>()

/**
 * 查询列表数据
 */
const handleSearch = async (pageIndex = 1) => {
  table.listLoading = true

  const para: any = {}
  para.mallId = mallId
  para.type = props.type
  para.pageIndex = table.pageIndex = pageIndex
  para.pageSize = table.pageSize
  // 查询表单数据
  const { name } = form
  para.name = name
  const res: any = await getMaterialListApi(para)

  table.listLoading = false
  if (res.bizCode === 1) {
    table.pageData = res.data?.data || []
    table.total = res.data?.totalCount || 0
  }
}

/**
 * 重置
 */
const resetForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  formEl.resetFields()
  handleSearch()
}

/**
 * 新增
 */
const handleAdd = () => {
  if (materialEditRef.value) {
    materialEditRef.value.title = '添加素材'
    materialEditRef.value.handleOpen()
  }
}

/**
 * 编辑
 */
const handleEdit = (row: any) => {
  if (materialEditRef.value) {
    materialEditRef.value.title = '编辑素材'
    materialEditRef.value.form.id = row.id
    materialEditRef.value.form.name = row.name
    materialEditRef.value.form.content = row.content
    materialEditRef.value.fileList = [
      {
        name: row.content,
        url: row.content,
      },
    ]
    materialEditRef.value.handleOpen()
  }
}

/**
 * 删除
 */
const handleDel = (row: any) => {
  const { id } = row
  ElMessageBox.confirm(`删除该素材后不可恢复`, '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  }).then(async () => {
    const para: any = {}
    para.mallId = mallId
    para.id = id
    para.status = 0
    const res: any = await delMaterialApi(para)
    if (res.bizCode === 1) {
      handleSearch()
      ElMessage({
        type: 'success',
        message: '删除成功',
      })
    } else {
      ElMessage({
        type: 'error',
        message: res.msg,
      })
    }
  })
}

/**
 * 查看
 */
const handleLook = (row: any) => {
  const { type, name, content } = row
  switch (type) {
    // 文字
    case 2:
      ElMessageBox.alert(content, name)
      break
    // 语音
    case 3:
      window.open(`${config.audioRoot}/public/${content.replace('public', '').replace(/\//g, '')}`)
      break
    // 视频
    case 4:
      window.open(`${process.env.VUE_APP_VIDEO_ROOT}/sp_mall/${content.replace('sp_mall', '').replace(/\//g, '')}`)
      break
    // 文件
    case 5:
      window.open(`${config.audioRoot}/public/${content.replace('public', '').replace(/\//g, '')}`)
      break
  }
}

onMounted(() => {
  handleSearch()
})
</script>
<style scoped lang="scss">
.list {
  overflow: hidden;
  .list-item {
    box-sizing: border-box;
    width: 256px;
    padding: 12px 12px 18px;
    margin: 0 16px 16px 0;
    float: left;
    position: relative;
    background: #FFFFFF;
    border: 1px solid rgba(220,223,230,0.50);
    border-radius: 4px;
    overflow: hidden;
    &:hover {
      .item-mask {
        display: block;
      }
    }
    .item-pic {
      box-sizing: border-box;
      display: flex;
      height: 144px;
      padding: 12px;
      justify-content: center;
      align-items: center;
      background: #F5F5F5;
      border-radius: 3px;
      margin-bottom: 12px;
      .el-image {
        display: block;
        width: 100%;
        height: 100%;
      }
    }
    .item-text {
      display: block;
      text-align: center;
      line-height: 18px;
      font-size: 14px;
      color: #303133;
    }
    .item-brage {
      padding: 4px;
      font-size: 12px;
      color: #606266;
      background: #FFFFFF;
      border: 1px solid rgba(151,151,151,0.08);
      border-radius: 3px;
      position: absolute;
      left: 20px;
      top: 20px;
    }
    .item-mask {
      display: none;
      width: 100%;
      height: 100%;
      position: absolute;
      left: 0;
      top: 0;
      .mask-main {
        box-sizing: border-box;
        width: 100%;
        padding: 12px;
        background: #FFFFFF;
        box-shadow: 0 -4px 4px 0 rgba(0,0,0,0.04);
        position: absolute;
        left: 0;
        bottom: 0;
        .main-title {
          text-align: center;
          line-height: 18px;
          font-size: 14px;
          color: #303133;
          margin-bottom: 12px;
        }
        .main-btn {
          display: flex;
          justify-content: space-between;
          align-items: center;
          .btn-confirm {
            width: 142px;
          }
          .btn-cancel {
            width: 80px;
          }
        }
      }
      .mask-del {
        display: flex;
        width: 16px;
        height: 16px;
        justify-content: center;
        align-items: center;
        background: rgba(0,0,0,0.60);
        cursor: pointer;
        position: absolute;
        right: 0;
        top: 0;
        .el-icon {
          font-size: 10px;
          color: #FFFFFF;
        }
      }
    }
  }
}
</style>
