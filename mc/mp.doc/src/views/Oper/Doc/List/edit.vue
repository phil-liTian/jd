<template>
  <div class="edittable">
    <el-table :data="showtable" border :max-height="maxHeight" @sort-change="sortChange" size="small">
      <el-table-column prop="title" label="标题" />
      <el-table-column label="类型" width="100"
        ><template #default="scope">
          <span class="dis_flex" v-if="scope.row.category === 'folder'" type="text" size="small"
            ><el-icon :size="18">
              <folder />
            </el-icon>
            类目</span
          >
          <span class="dis_flex" v-if="scope.row.category === 'article'" type="text" size="small"
            ><el-icon :size="18">
              <document />
            </el-icon>
            文章</span
          >
        </template></el-table-column
      >
      <el-table-column prop="relateds" label="关联业务">
        <template #default="scope">
          <span v-text="scope.row.relateds && getrelatedLabels(scope.row.relateds)"></span>
        </template>
      </el-table-column>
      <el-table-column prop="state" sortable label="状态" width="90"
        ><template #default="scope">
          <span class="state draft" v-if="scope.row.state === 'draft'" type="text" size="small"><i></i> 草稿</span>
          <span class="state online" v-if="scope.row.state === 'online'" type="text" size="small"><i></i> 上线</span>
          <span class="state offline" v-if="scope.row.state === 'offline'" type="text" size="small"><i></i> 下线</span>
        </template></el-table-column
      >
      <el-table-column prop="updateTime" label="最近修改时间" width="180">
        <template #default="scope">
          <span>{{ scope.row.updateTime && $dayjs(scope.row.updateTime).format('YYYY-MM-DD HH:mm:ss') }}</span>
        </template>
      </el-table-column>
      <el-table-column prop="updater" label="最近修改人" width="130" />
      <el-table-column fixed="right" label="操作" width="150">
        <template #default="scope">
          <el-button v-if="scope.row.category === 'article'" type="text" size="small" @click="editdoc(scope.row.id)">编辑</el-button>
          <el-button type="text" size="small" @click="deploy(scope.row)">配置</el-button>
          <el-button v-if="scope.row.state !== 'online'" type="text" size="small" @click="onlinedoc(scope.row)">上线</el-button>
          <el-button v-if="scope.row.state === 'online'" type="text" size="small" @click="onlinedoc(scope.row)">下线</el-button>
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
import commonJS from '@/script/common'
import { Getdoclist, Putdoclist, Deletedoclist, GetServiceGroup } from '@/api/docapi'

export default defineComponent({
  name: 'edittable',
  components: {},
  setup(props, context) {
    const route = useRoute()
    const router = useRouter()
    const store = useStore()
    let state = reactive({
      serviceGroups: [],
      tableData: [],
      showtable: [],
      pagination: {
        pagesize: 10,
        currentPageidx: 1,
      },
      maxHeight: 0,
    })

    let getMaxHeight = () => {
      let height = document.documentElement.clientHeight
      state.maxHeight = height - 270
    }

    const onlinedoc = (item: any) => {
      ElMessageBox.confirm(`是否将此文章${item.category === 'folder' ? '类型' : ''}${item.state === 'online' ? '下线' : '上线'}?`, '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(() => {
          item.state = item.state === 'online' ? 'offline' : 'online'
          const param = {
            state: item.state,
          }
          Putdoclist(item.id, param).then(() => {
            ElMessage({
              type: 'success',
              message: `已${item.state === 'online' ? '上线' : '下线'}`,
            })
            let changeitem: any = state.tableData.find((x: any) => x.id === item.id)
            changeitem.state = item.state
            setTimeout(() => {
              context.emit('editrow')
            }, 10)
          })
        })
        .catch(() => {})
    }
    const getlist = async () => {
      const id = route.query.docID ? Number(route.query.docID) : Number(route.query.docType)
      const res: any = await Getdoclist(Number(id))
      state.tableData = res
      store.commit('setdocinfos', state.tableData[0])
      filterList()
    }

    const editdoc = (id: number) => {
      router.push({ path: '/a/mdocs/Oper/Markdown', query: { docType: route.query.docType, docID: id } })
    }
    const deploy = (item: any) => {
      context.emit('deploydocs', item)
    }

    const deletedoc = (item: any) => {
      ElMessageBox.confirm('是否删除文档内容，确认后逻辑删除?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(() => {
          Deletedoclist(item.id).then(() => {
            ElMessage({
              type: 'success',
              message: '已删除',
            })
            if (item.id == route.query.docID && item.pid) {
              if (item.pid > 100) {
                router.push({ path: '/a/mdocs/Oper/doclist', query: { docType: route.query.docType, docID: item.pid } })
              } else {
                router.push({ path: '/a/mdocs/Oper/doclist', query: { docType: route.query.docType } })
              }
            } else {
              getlist()
            }
            setTimeout(() => {
              context.emit('editrow')
            }, 10)
          })
        })
        .catch(() => {})
    }

    const filterList = () => {
      const id = route.query.docID ? Number(route.query.docID) : Number(route.query.docType)
      let copylist = _.cloneDeep(state.tableData)
      const curidx: number = commonJS.getArrIndex(copylist, { id: id })
      const splicelist = copylist.splice(curidx, 1)[0]
      copylist.unshift(splicelist)
      const listidx = state.pagination.pagesize * (state.pagination.currentPageidx - 1)
      state.showtable = copylist.splice(listidx, state.pagination.pagesize)
    }
    const paginationSizeChange = (val: number) => {
      state.pagination.pagesize = val
      filterList()
    }
    const paginationCurrentChange = (val: number) => {
      state.pagination.currentPageidx = val
      filterList()
    }

    const getrelatedLabels = (ids: any) => {
      let labels = ''
      state.serviceGroups.forEach((x: any) => {
        if (x.type === 'folder') {
          x.children.forEach((c: any) => {
            if (ids.includes(c.id)) {
              labels += c.name + '、'
            }
          })
        } else {
          if (ids.includes(x.id)) {
            labels += x.name + '、'
          }
        }
      })
      labels = labels ? labels.slice(0, labels.length - 1) : labels
      return labels
    }
    const sortChange = (column: any) => {
      const { prop, order } = column
      let copydata = JSON.parse(JSON.stringify(state.showtable))
      if (order !== null) {
        copydata.sort((a: any, b: any) => {
          let p1 = a[prop]
          let p2 = b[prop]

          if (order === 'ascending') {
            if (p1 > p2) {
              return 1
            } else {
              return -1
            }
          } else if (order === 'descending') {
            if (p1 < p2) {
              return 1
            } else {
              return -1
            }
          }
        })
      }
    }

    onMounted(async () => {
      const res: any = await GetServiceGroup(1)
      state.serviceGroups = res
      await getlist()
      getMaxHeight()
    })

    window.addEventListener('resize', () => {
      getMaxHeight()
    })

    return {
      ...toRefs(state),
      onlinedoc,
      editdoc,
      deploy,
      deletedoc,
      paginationSizeChange,
      paginationCurrentChange,
      getrelatedLabels,
      sortChange,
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
