<template>
  <div class="rightitem">
    <div class="tablemain">
      <div class="item-top">
        <span class="refresh">
          <label>表结构</label>
          <el-tooltip class="box-item" effect="dark" content="加载ODS表结构" placement="top-start">
            <el-icon :size="12"><i class="iconfont icon-zhongxinhuoqu" @click="getdescriber"></i></el-icon>
          </el-tooltip>
        </span>
        <span v-if="showTableData && showTableData.length > 0" class="edit">
          <el-tooltip class="box-item" effect="dark" content="批量编辑字段" placement="top-start">
            <el-icon>
              <Edit @click="batchEditClick" />
            </el-icon>
          </el-tooltip>
        </span>
        <span class="search">
          <el-input v-model="searchval" size="small" placeholder="请输入内容" suffix-icon="Search" clearable @input="filterTable" />
        </span>
      </div>
      <div class="tablebox">
        <el-table :data="showTableData" :max-height="maxHeight" border style="width: 100%">
          <el-table-column type="index" label="序号" width="70" />
          <el-table-column prop="fieldNameEn" label="字段名称" min-width="150">
            <template #default="scope">
              {{ scope.row.fieldNameEn }}
              <span class="dict_tag" v-if="scope.row.dict"> ({{ scope.row.dict }}) </span>
            </template>
          </el-table-column>
          <el-table-column prop="fieldNameZh" label="中文描述" min-width="150" />
          <el-table-column prop="partitionType" label="字段分区" min-width="100">
            <template #default="scope">
              {{ getpartitionTypedesc(scope.row.partitionType) }}
            </template>
          </el-table-column>
          <el-table-column prop="remark" label="备注" min-width="150" />
          <el-table-column label="操作" fixed="right" width="120">
            <template #default="scope">
              <el-button type="text" @click="edit(scope.row)">编辑</el-button>
              <el-button type="text" @click="deleteField(scope.row)">删除</el-button>
              <!-- <el-icon class="icon_i" @click="edit(scope.row)">
                <EditPen />
              </el-icon>
              <el-icon class="icon_i" @click="deleteField(scope.row)">
                <Delete />
              </el-icon> -->
              <!-- <el-button type="text" v-if="scope.row.dict" @click="delFieldEnum(scope.row)">删除枚举</el-button>
              <el-popover popper-class="enumpopper" trigger="click" :width="250" :hide-after="0">
                <div class="listtop">
                  <el-input v-model="enumKeyword" @input="filterEnumList"></el-input>
                  <el-icon class="color_333" @click="redirect"><Plus /></el-icon>
                  <el-icon class="color_333" @click="getEnumsList"><RefreshRight /></el-icon>
                </div>
                <div v-if="showEnumList && showEnumList.length > 0" class="enumlist">
                  <div v-for="item in showEnumList" :key="item.id" class="enumitem" @click="setFieldEnum(item)">
                    {{ item.code }} ({{ item.name }})
                  </div>
                </div>
                <template #reference>
                  <el-button type="text" v-if="!scope.row.dict" @click="configEnum(scope.row)"> 配置枚举 </el-button>
                </template>
              </el-popover> -->
            </template>
          </el-table-column>
        </el-table>
      </div>
    </div>
    <div class="tableinfo">
      <div class="item-top">
        <span class="refresh">基本信息</span>
        <span class="edit">
          <el-icon>
            <EditPen @click="editinfo" />
          </el-icon>
        </span>
      </div>
      <div v-if="tabInfos" class="infos">
        <ul>
          <li><label>所属实例：</label><span v-text="tabInfos.instance"></span></li>
          <li><label>数据库：</label><span v-text="tabInfos.database"></span></li>
          <li><label>业务表：</label><span v-text="tabInfos.tableNameEn"></span></li>
          <li><label>中文名：</label><span v-text="tabInfos.tableNameZh"></span></li>
          <li><label>ODS表名：</label><span v-text="tabInfos.odsTable"></span></li>
          <li><label>产品负责人：</label><span v-text="tabInfos.productManager"></span></li>
          <li><label>研发负责人：</label><span v-text="tabInfos.developer"></span></li>
          <li><label>创建人：</label><span v-text="tabInfos.createrName"></span></li>
          <li>
            <label>创建时间：</label><span>{{ dayjs(tabInfos.createTime).format('YYYY-MM-DD HH:mm:ss') }}</span>
          </li>
          <li><label>更新人：</label><span v-text="tabInfos.updaterName"></span></li>
          <li>
            <label>更新时间：</label><span>{{ dayjs(tabInfos.updateTime).format('YYYY-MM-DD HH:mm:ss') }}</span>
          </li>
          <li><label>备注说明：</label><span class="color999" v-text="tabInfos.remark"></span></li>
        </ul>
      </div>
    </div>
  </div>

  <!-- 添加/编辑业务表 -->
  <businessDrawer v-if="adddrawer" :adddrawer="adddrawer" :formdata="tabInfos" @cancle="cancle" @submit="submitBusiness" />

  <!-- 编辑字段信息 -->
  <editDrawer v-if="editdrawer" :editdrawer="editdrawer" :editdata="editdata" @cancle="cancle" @submit="submitField" />

  <!-- 批量编辑字段信息 -->
  <batchEditDrawer v-if="batchEditdrawer" :editdrawer="batchEditdrawer" :editdata="batchEditdata" @cancle="cancle" @submit="submitField" />
  <loadFieldDialog v-if="showFieldDialog" :tableId="tableId" @cancle="showFieldDialog = false" @submit="submitField"></loadFieldDialog>
</template>
<script lang="ts" setup>
import { ref, unref, computed, watch, onMounted, reactive } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ClickOutside as vClickOutside, ElMessage, ElMessageBox } from 'element-plus'
import _ from 'lodash'
import dayjs from 'dayjs'
import businessDrawer from './businessDrawer'
import editDrawer from './editDrawer'
import batchEditDrawer from './batchEditDrawer'
import loadFieldDialog from './loadFieldDialog'
import { getEnums } from '@/api/eventfield'
import { getDatasetTableFields, postTableFieldEnum, deleteDatasetTableField } from '@/api/dataGather'

const router = useRouter()
const route = useRoute()

const props = defineProps<{
  checkTableInfo: object
}>()
const emit = defineEmits(['changebusiness'])

let tabInfos: any = props.checkTableInfo
const tbinfokey: any = ref()
const searchval = ref('')
//表字段信息
let tableData: any = ref([])
let showTableData: any = ref([])
let showFieldDialog = ref(false)
// 获取表字段信息
const getTableFields = async () => {
  if (!tableId.value) return
  const tableFieldRes: any = await getDatasetTableFields({ tableId: tableId.value })
  tableData.value = tableFieldRes.map((x: any) => {
    const newfield = reactive(x)
    return newfield
  })
  filterTableData()
}
//ods原始表字段信息
const tableDescribers: any = ref([])
// 获取ods原始表字段信息
const getdescriber = () => {
  showFieldDialog.value = true
}
const filterTableData = () => {
  const copyTableData = _.cloneDeep(tableData.value)
  showTableData.value = copyTableData.filter((x: any) => {
    return x.fieldNameEn.includes(searchval.value) || x.fieldNameZh.includes(searchval.value)
  })
}
const filterTable = () => {
  filterTableData()
}

const getpartitionTypedesc = (partitionType: any) => {
  if (!partitionType) {
    return '非分区字段'
  } else if (partitionType == 1) {
    return '项目分区'
  } else if (partitionType == 2) {
    return 'Mall分区'
  } else if (partitionType == 3) {
    return '集团分区'
  }
}
const adddrawer = ref(false)
const editinfo = () => {
  adddrawer.value = true
}
const cancle = () => {
  adddrawer.value = false
  editdrawer.value = false
  batchEditdrawer.value = false
}
const submitBusiness = () => {
  adddrawer.value = false
  emit('changebusiness')
}
const submitField = () => {
  editdrawer.value = false
  batchEditdrawer.value = false
  showFieldDialog.value = false
  getTableFields()
}

const editdrawer = ref(false)
let editdata = ref()
const edit = (row: any) => {
  editdrawer.value = true
  editdata.value = row
}
let enumKeyword = ref('')
let enumList: any = ref([])
let showEnumList: any = ref([])
let curfieldrow = ref()
const redirect = () => {
  let source = route.params.source || 'bi'
  let { href } = router.resolve({
    path: `/${source}/Enumeration`,
    query: {},
  })
  window.open(href, '_blank')
}
const configEnum = (row: any) => {
  curfieldrow.value = row
}
const getEnumsList = async () => {
  const enumres: any = await getEnums(enumKeyword.value)
  enumList.value = enumres
  showEnumList.value = enumres
}
const setFieldEnum = (item: any, isdel?: string) => {
  const enumParam = {
    dict: isdel ? '' : item.code,
    fieldId: curfieldrow.value.fieldId,
  }
  postTableFieldEnum(enumParam).then(() => {
    curfieldrow.value.dict = item.code
  })
}
const delFieldEnum = (item: any) => {
  const enumParam = {
    dict: '',
    fieldId: item.fieldId,
  }
  ElMessageBox.confirm('是否删除枚举？')
    .then(async () => {
      postTableFieldEnum(enumParam).then((v: any) => {
        ElMessage.success('删除成功')
        item.dict = ''
      })
    })
    .catch(() => {})
}
const deleteField = (row: any) => {
  let info =
    row.partitionType > 0
      ? `该字段是分区字段，确认要删除：${row.fieldNameZh || row.fieldNameEn}？`
      : `确认删除该业务字段：${row.fieldNameZh || row.fieldNameEn}？`
  ElMessageBox.confirm(info, {
    roundButton: true,
  })
    .then(async () => {
      let id = row.fieldId
      await deleteDatasetTableField(id)
      if (row.partitionType > 0) {
        ElMessage.success('删除成功,请即时设置分区字段')
      } else {
        ElMessage.success('删除成功')
      }
      getTableFields()
    })
    .catch(() => {})
}
const filterEnumList = () => {
  const copyList = _.cloneDeep(enumList.value)
  showEnumList.value = copyList.filter((x: any) => {
    return x.name.includes(enumKeyword.value) || x.code.includes(enumKeyword.value) || String(x.id).includes(enumKeyword.value)
  })
}

const batchEditdrawer = ref(false)
let batchEditdata = ref()
const batchEditClick = () => {
  batchEditdrawer.value = true
  // batchEditdata.value = tableDescribers.value
  batchEditdata.value = showTableData.value
}

let maxHeight = ref(0)
const getMaxHeight = () => {
  let height = document.documentElement.clientHeight
  maxHeight.value = height - 223
}
getMaxHeight()

let tableId = computed(() => route.query.tableId)
watch(tableId, (input, previnput) => {
  // 表id改变
  getTableFields()
})
window.onresize = function () {
  getMaxHeight()
}

onMounted(() => {
  if (tableId.value) {
    getTableFields()
  }
  getEnumsList()
})
</script>

<style lang="scss" scoped>
.icon_i {
  color: #5f99ff;
  cursor: pointer;
  margin-right: 15px;
}
.dict_tag {
  margin-left: 5px;
  color: #5f99ff;
}
.rightitem {
  display: flex;
  height: 100%;
  width: 100%;
  .tablemain {
    width: calc(100% - 320px);
    .tablebox {
      margin-top: 5px;
      .rowname {
        position: relative;
        display: inline-block;
        min-width: 140px;
      }
    }
  }
  .tableinfo {
    flex-shrink: 0;
    width: 300px;
    margin-left: 20px;
    height: 100%;
    .infos {
      border: 1px solid #ebeef5;
      padding: 10px;
      margin-top: 6px;
      height: calc(100% - 39px);
      ul {
        height: 100%;
        overflow-y: auto;
        li {
          line-height: 20px;
          display: flex;
          margin-bottom: 12px;
          label {
            flex-shrink: 0;
            display: inline-block;
            width: 100px;
            text-align: right;
          }
          span {
            color: #7b829e;
            display: inline-block;
            word-break: break-all;
            &.color999 {
              color: #7b829e;
            }
          }
        }
      }
    }
    .item-top {
      .refresh {
        flex: inherit;
      }
      .edit {
        margin: 0 10px;
      }
    }
  }
  .item-top {
    display: flex;
    align-items: center;
    line-height: 32px;
    .refresh {
      flex: 1;
      display: flex;
      align-items: center;
      .el-icon {
        margin-left: 10px;
        i {
          font-size: 14px;
          margin-top: 2px;
        }
      }
    }
    .edit {
      margin: 0 10px;
      display: flex;
      align-items: center;
    }
    i {
      color: #5f99ff;
      cursor: pointer;
    }
  }
}

.enumpopper {
  .listtop {
    display: flex;
    align-items: center;
    .el-icon {
      margin-left: 7px;
      cursor: pointer;
      &:hover {
        color: #5f99ff;
      }
    }
  }
  .enumlist {
    margin-top: 10px;
    max-height: 300px;
    overflow-y: auto;
    .enumitem {
      line-height: 30px;
      cursor: pointer;
      &:hover {
        color: #5f99ff;
      }
    }
  }
}
.el-table {
  :deep(th.el-table__cell) {
    background-color: #f5f7fa !important;
  }
}
</style>
