<template>
  <div class="serviceList">
    <leftnav :key="menukey" class="leftnav" />
    <div class="listdetail">
      <div class="table-head">
        <el-button v-if="!serviceid" type="primary" size="small" @click="add">新增文件夹</el-button>
        <el-button v-if="serviceid" type="primary" size="small" @click="add">新增</el-button>
      </div>
      <servicetable :key="tablekey" @deploydocs="deploydocs" @delrow="delrow" />
    </div>
  </div>
  <el-dialog custom-class="servicedialog" v-model="dialogService" :title="serviceid ? '新增业务' : '新增业务文件夹'" width="650px">
    <ul>
      <li v-if="formService.id"><label>id：</label><el-input v-model="formService.id" disabled size="small"></el-input></li>
      <li>
        <label><i class="redicon">*</i>名称：</label><el-input v-model="formService.name" size="small"></el-input>
      </li>
      <li v-if="serviceid">
        <label><i class="redicon">*</i>链接地址：</label>
        <div class="urls">
          <el-input type="textarea" v-model="formService.url" size="small" :autosize="{minRows: 2, maxRows: 10}"></el-input>
          <p>1，链接地址为域名到参数之间的值 <br />（例如：https://coupon.mp-t.mallcoo.cn/Export/List?mallID=123 链接地址取 coupon.mp-t.mallcoo.cn/Export/List）</p>
          <p>2，业务对应多个页面链接时，换行添加，一行一个</p>
        </div>
      </li>
    </ul>
    <template #footer>
      <span class="dialog-footer">
        <el-button size="small" @click="cancel">取消</el-button>
        <el-button type="primary" size="small" @click="save">确定</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts">
import { defineComponent, reactive, ref, toRefs, onMounted, computed, watch } from 'vue'
import { ElMessageBox, ElMessage } from 'element-plus'
import { useRoute, useRouter } from 'vue-router'
import _ from 'lodash'
import leftnav from '@/views/Oper/Doc/DocsServiceList/leftnav.vue'
import servicetable from '@/views/Oper/Doc/DocsServiceList/servicetable.vue'
import { GetServiceList, PostService, PutService, DeleteService } from '@/api/docapi'

export default defineComponent({
  name: 'serviceList',
  components: { leftnav, servicetable },
  setup() {
    const route = useRoute()
    const router = useRouter()
    let state = reactive({
      menukey: 0,
      tablekey: 0,
      serviceid: route.query.serviceID,
      dialogService: false,
      isEdit: false,
      formService: {
        id: 0,
        name: '',
        url: '',
      },
      showtable: [],
      pagination: {
        pagesize: 10,
        currentPageidx: 1,
      },
      keyword: '',
      maxHeight: 0,
    })

    const add = () => {
      state.dialogService = true
    }
    const save = async () => {
      if (!state.formService.name || (route.query.serviceID && !state.formService.url)) {
        ElMessage({
          type: 'error',
          message: '不能为空',
        })
        return
      }
      const pid = route.query.serviceID ? Number(route.query.serviceID) : Number(route.query.docType)
      const urls = state.formService.url.replace(/ /g, '').split('\n')
      const param = {
        name: state.formService.name,
        url: urls,
        pid,
        type: state.serviceid ? 'file' : 'folder',
      }
      if (state.isEdit) {
        await PutService(state.formService.id, param)
      } else {
        await PostService(param)
      }
      state.isEdit = false
      state.dialogService = false
      state.formService = {
        id: 0,
        name: '',
        url: '',
      }
      state.menukey++
      state.tablekey++
    }
    const cancel = () => {
      state.formService = {
        id: 0,
        name: '',
        url: '',
      }
      state.dialogService = false
    }

    const editdoc = async (item: any) => {
      const copyitem = _.cloneDeep(item)
      copyitem.url = copyitem.url.toString().replace(/,/g, '\n')
      state.formService = copyitem
      state.isEdit = true
      state.dialogService = true
    }

    const deploydocs = (item: any) => {
      const copyitem = _.cloneDeep(item)
      copyitem.url = copyitem.url.toString().replace(/,/g, '\n')
      state.formService = copyitem
      state.isEdit = true
      state.dialogService = true
    }
    const delrow = () => {
      state.menukey++
    }

    let routeprojectID = computed(() => route.query.docType)
    let routedocID = computed(() => route.query.serviceID)
    watch(routeprojectID, (newValue, oldValue) => {
      state.menukey++
      state.tablekey++
    })
    watch(routedocID, (newValue, oldValue) => {
      state.serviceid = route.query.serviceID
      state.tablekey++
    })
    onMounted(async () => {
      if (!route.query.serviceID) {
        router.push({ path: '/a/mdocs/Oper/DocsServiceList', query: { docType: 1 } })
      }
    })

    return {
      ...toRefs(state),
      add,
      save,
      cancel,
      editdoc,
      deploydocs,
      delrow,
    }
  },
})
</script>

<style lang="scss" scoped>
.serviceList {
  height: calc(100% - 10px);
  position: relative;
  display: flex;
  margin: 0 10px 10px;
  padding-top: 10px;
  background: #fff;
  .listdetail {
    width: calc(100% - 410px);
    min-height: 100%;
    margin-left: 10px;
    height: 100%;
    background: #fff;
    box-shadow: 0px 2px 32px 0px rgba(0, 0, 0, 0.06);
    .table-head {
      margin-bottom: 10px;
      padding-top: 10px;
      padding-left: 20px;
      .el-button {
      }
    }
  }
}

.servicedialog {
  ul {
    li {
      display: flex;
      margin-bottom: 15px;
      label {
        flex-shrink: 0;
        width: 80px;
        line-height: 32px;
        text-align: right;
        .redicon {
          color: red;
          margin-right: 2px;
        }
      }
      .urls {
        flex: 1;
        p {
          margin-top: 5px;
          color: red;
          font-size: 12px;
        }
      }
    }
  }
}
</style>
