<template>
  <div class="edittable">
    <el-table :data="showtable" :max-height="maxHeight" size="small" border>
      <el-table-column prop="id" label="ID" width="90"></el-table-column>
      <el-table-column prop="name" label="名称" width="160"></el-table-column>
      <el-table-column prop="url" label="链接地址">
        <template #default="scope">
          <ul>
            <li v-for="(u, index) in scope.row.url" :key="index">{{ u }}</li>
          </ul>
        </template>
      </el-table-column>
      <el-table-column prop="updateTime" label="最近修改时间" width="180">
        <template #default="scope">
          <span>{{ $dayjs(scope.row.updateTime).format('YYYY-MM-DD HH:mm:ss') }}</span>
        </template>
      </el-table-column>
      <el-table-column prop="updater" label="最近修改人" width="130" />
      <el-table-column fixed="right" label="操作" width="90">
        <template #default="scope">
          <el-button type="text" size="small" @click="deploy(scope.row)">编辑</el-button>
          <el-button type="text" size="small" @click="deletedoc(scope.row)">删除</el-button>
        </template>
      </el-table-column>
    </el-table>
    <el-pagination
      @size-change="paginationSizeChange"
      @current-change="paginationCurrentChange"
      :current-page="pagination.currentPageidx"
      :page-sizes="[10, 20, 30, 40]"
      :page-size="pagination.pagesize"
      layout="total, sizes, prev, pager, next, "
      :total="tableData.length"
    />
  </div>
</template>

<script lang="ts">
import { defineComponent, reactive, ref, toRefs, onMounted } from 'vue'
import { useStore } from 'vuex'
import _ from 'lodash'
import { useRoute, useRouter } from 'vue-router'
import { ElMessageBox, ElMessage } from 'element-plus'
import { GetServiceList, PostService, DeleteService } from '@/api/docapi'

export default defineComponent({
  name: 'edittable',
  components: {},
  setup(props, context) {
    const route = useRoute()
    const router = useRouter()
    let state = reactive({
      tableData: [],
      showtable: [],
      pagination: {
        pagesize: 10,
        currentPageidx: 1,
      },
      keyword: '',
      maxHeight: 0,
    })

    let getMaxHeight = () => {
      let height = document.documentElement.clientHeight
      state.maxHeight = height - 200
    }

    const getlist = async () => {
      const id = route.query.serviceID ? Number(route.query.serviceID) : Number(route.query.docType)
      const res: any = await GetServiceList(Number(id))
      state.tableData = res
      state.showtable = res
      filterList()
    }

    const deploy = (item: any) => {
      context.emit('deploydocs', item)
    }

    const deletedoc = (row: any) => {
      const id = row.id
      const tips = row.type === 'folder' ? '是否删除该文件夹以及文件夹下的所有业务?' : '是否删除该业务?'
      ElMessageBox.confirm(`${tips}`, '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(() => {
          DeleteService(id).then(() => {
            ElMessage({
              type: 'success',
              message: '已删除',
            })
            getlist()
            context.emit('delrow')
          })
        })
        .catch(() => {})
    }

    const filterList = () => {
      const copylist = _.cloneDeep(state.tableData)
      const keywordlist = copylist.filter((x: any) => x.name.includes(state.keyword))
      const listidx = state.pagination.pagesize * (state.pagination.currentPageidx - 1)
      state.showtable = keywordlist.splice(listidx, state.pagination.pagesize)
    }
    const paginationSizeChange = (val: number) => {
      state.pagination.pagesize = val
      filterList()
    }
    const paginationCurrentChange = (val: number) => {
      state.pagination.currentPageidx = val
      filterList()
    }

    onMounted(async () => {
      await getlist()
      getMaxHeight()
    })

    window.addEventListener('resize', () => {
      getMaxHeight()
    })

    return {
      ...toRefs(state),
      deploy,
      deletedoc,
      paginationSizeChange,
      paginationCurrentChange,
    }
  },
})
</script>

<style lang="scss" scoped>
.edittable {
  height: calc(100% - 135px);
  margin: 20px;
  :deep(.el-table) {
    .el-icon {
      margin-right: 5px;
    }
    .state {
      span {
        color: #303133;
      }
      i {
        display: inline-block;
        width: 6px;
        height: 6px;
        border-radius: 6px;
        background: #67c23a;
      }
      &.offline {
        i {
          border-radius: 6px;
          background: #f56c6c;
        }
      }
    }
    .el-button + .el-button {
      margin-left: 5px;
    }
  }
  .el-pagination {
    margin-top: 10px;
  }
}
</style>
