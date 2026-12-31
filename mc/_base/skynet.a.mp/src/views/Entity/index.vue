<template>
  <div class="pageitem">
    <div class="pagebox">
      <div class="page-top-v2">
        <h2>实体管理</h2>
      </div>
      <div class="page-main">
        <div class="page-search dis_flex_between">
          <div class="page-top-r">
            <el-select v-model.trim="entitySelect" filterable @change="searchEntity" size="large" clearable placeholder="选择实体">
              <el-option v-for="item in allType" :key="item.value" :label="item.label" :value="item.value"> </el-option>
            </el-select>
            <el-select clearable v-model="isVisible" filterable @change="searchEntity" size="large" placeholder="是否可见">
              <el-option label="可见" value="1" key="1"> </el-option>
              <el-option label="不可见" value="2" key="2"> </el-option>
            </el-select>
            <el-input v-model="keyword" class="input_round" clearable autofocus placeholder="输入关键字" size="large" @input="searchEntity">
              <template #prefix>
                <el-icon class="el-input__icon">
                  <search />
                </el-icon>
              </template>
            </el-input>
          </div>
          <el-button type="primary" round v-if="$commJS._point('entity_manage')" size="large" @click="add">+ 新建实体</el-button>
        </div>
        <div class="page-content">
          <el-table :data="showTableData" :max-height="maxHeight" border style="width: 100%">
            <el-table-column prop="id" label="ID" width="180">
              <template #default="scope">
                <el-button type="text" @click="jump(scope.row)">{{ scope.row.id }}</el-button>
              </template>
            </el-table-column>
            <el-table-column prop="entity" label="实体名称" width="180">
              <template #default="scope">
                <el-icon class="el-icon-nocolor">
                  <i v-if="scope.row.isActor != null" class="iconfont icon-xianshi"></i>
                  <i v-else class="iconfont icon-yincang"></i>
                </el-icon>
                <span>{{ scope.row.entity }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="nameZh" label="中文描述"> </el-table-column>
            <el-table-column prop="distinctId" label="distinctId"> </el-table-column>
            <el-table-column prop="position" label="显示顺序"> </el-table-column>
            <el-table-column v-if="$commJS._point('entity_manage')" fixed="right" label="操作" width="120">
              <template #default="scope">
                <el-button type="text" @click="editEnum(scope.row)">编辑</el-button>
                <el-button type="text" v-if="!noDeletes.includes(scope.row.entity)" @click="del(scope.row)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
          <el-pagination
            small
            @size-change="handleSizeChange"
            @current-change="handleCurrentChange"
            :current-page="page.index"
            :page-sizes="page.sizes"
            :page-size="page.size"
            layout="total, sizes, prev, pager, next, jumper"
            :total="page.total">
          </el-pagination>
        </div>
      </div>

      <el-drawer :title="frommodel.id ? '编辑实体' : '新建实体'" v-model="drawer" direction="rtl" @close="cancel" :destroy-on-close="true">
        <template #header>
          <el-text class="drawer-title">{{ frommodel.id ? '编辑实体' : '新建实体' }}</el-text>
        </template>
        <div class="drawer-main">
          <el-form ref="formref" :model="frommodel" :rules="fromrules" label-width="95px" status-icon>
            <el-form-item label="ID" prop="id" v-if="frommodel.id">
              <el-input disabled v-model="frommodel.id" clearable autocomplete="off" />
            </el-form-item>
            <el-form-item label="实体名称" prop="entity">
              <el-input v-model="frommodel.entity" clearable autocomplete="off" />
            </el-form-item>
            <el-form-item label="中文描述" prop="nameZh">
              <el-input v-model="frommodel.nameZh" clearable autocomplete="off" />
            </el-form-item>
            <el-form-item label="英文描述" prop="nameEn">
              <el-input v-model="frommodel.nameEn" clearable autocomplete="off" />
            </el-form-item>
            <el-form-item label="数仓存储表" prop="tableName">
              <el-input v-model="frommodel.tableName" clearable autocomplete="off" />
            </el-form-item>
            <el-form-item label="distinctId" prop="distinctId">
              <el-input v-model="frommodel.distinctId" clearable autocomplete="off" />
            </el-form-item>
            <el-form-item label="mallcooId" prop="mallcooId">
              <el-input v-model="frommodel.mallcooId" clearable autocomplete="off" />
            </el-form-item>
            <el-form-item label="isActor" prop="isActor">
              <el-radio-group v-model="frommodel.isActor" @change="radioChange">
                <el-radio :label="true">是</el-radio>
                <el-radio :label="false">否</el-radio>
                <el-radio :label="null">隐藏</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="显示顺序" prop="position">
              <el-input v-model.trim="frommodel.position" maxlength="5" clearable @input="correctPosition" autocomplete="off" />
            </el-form-item>
            <el-form-item label="proxy" prop="proxy">
              <el-input v-model="frommodel.proxy" clearable autocomplete="off" />
            </el-form-item>
            <el-form-item label="适用项目" prop="usage">
              <div class="flexradio">
                <el-radio-group v-model="frommodel.usage">
                  <el-radio :label="'ALL_PROJECTS'">所有项目</el-radio>
                  <el-radio label="SPECIFIC_GROUP">指定BI集团</el-radio>
                  <el-radio label="SPECIFIC_PROJECT">指定BI项目</el-radio>
                </el-radio-group>
              </div>
              <div v-show="frommodel.usage == 'SPECIFIC_PROJECT'">
                <div>
                  <ul class="project_ul">
                    <li class="wordellipsis" :key="item" v-for="(item, index) in frommodel.projectIDs">
                      <i>{{ projectJson[item] }}</i>
                      <span @click="onRemoveProject(index)" class="del">删除</span>
                    </li>
                  </ul>
                  <el-select filterable @change="onAddProject" clearable v-model="selectedProjectId" placeholder="请输入关键字">
                    <el-option v-for="item in projectList.filter((x) => !x.disabled)" :key="item.id" :label="item.name" :value="item.id" />
                  </el-select>
                </div>
              </div>
              <div v-show="frommodel.usage == 'SPECIFIC_GROUP'">
                <div>
                  <ul class="project_ul">
                    <li class="wordellipsis" :key="item" v-for="(item, index) in frommodel.groupIDs">
                      <i>{{ groupJson[item] }}</i>
                      <span @click="onRemoveGroup(index)" class="del">删除</span>
                    </li>
                  </ul>
                  <el-select filterable @change="onAddGroup" clearable v-model="selectedProjectId" placeholder="请输入关键字">
                    <el-option v-for="item in groupList.filter((x) => !x.disabled)" :key="item.id" :label="item.name" :value="item.id" />
                  </el-select>
                </div>
              </div>
            </el-form-item>
            <el-form-item label="备注" prop="description">
              <el-input type="textarea" v-model="frommodel.description" :rows="3" maxlength="100" clearable autocomplete="off" />
            </el-form-item>
          </el-form>
        </div>
        <div class="footbtns">
          <el-button class="cancel" round @click="cancel">取消</el-button>
          <el-button type="primary" round @click="submit('formref')">保存</el-button>
        </div>
      </el-drawer>
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref, reactive, onMounted } from 'vue'
import _ from 'lodash'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useRouter, useRoute } from 'vue-router'
import { getEntityList, insertEntity, updateEntity, delEntity } from '@/api/entity'
import { getEventCategories, getCondEvent, updateCondEvent, addCondEvent, getProjects, getProjectgroups } from '@/api/eventfield'
import commJS from '@/scripts/common'

export default defineComponent({
  name: 'Entityclass',
  components: {},
  setup() {
    const route = useRoute()
    let source = route.params.source || 'bi'
    let isVisible = ref()
    //组合式API 按逻辑块 分开写
    //设置表格高度
    let maxHeight = ref(0)
    let getMaxHeight = () => {
      let height = document.documentElement.clientHeight
      maxHeight.value = commJS._point('entity_manage') ? height - 270 : height - 240
    }

    const defaultModel = {
      id: '',
      entity: '',
      nameZh: '',
      nameEn: '',
      tableName: '',
      distinctId: '',
      mallcooId: '',
      isActor: true,
      proxy: '',
      description: '',
      position: 0,
      usage: 'ALL_PROJECTS',
      projectIDs: [],
      groupIDs: [],
    }
    let originData = ref([] as any)
    let totalData = ref([] as any)
    let showTableData = ref([] as any)
    let allType = ref([] as any)
    let entitySelect = ref('')
    let keyword = ref('')
    let page = reactive({
      sizes: [10, 20, 30, 50, 100],
      size: 0,
      index: 1,
      total: 0,
    })

    const noDeletes = ref([
      'user',
      'userex',
      'shop',
      'mall',
      'mall_trig',
      'event_type',
      'usertag',
      'usertagex',
      'usertemptag',
      'userfeature',
      'shoptag',
      'shoptemptag',
    ])
    const getdata = async () => {
      let res = (await getEntityList()) as any
      res = res.filter((x: any) => x.isActor != null).concat(res.filter((x: any) => x.isActor == null))
      originData.value = res
      totalData.value = res
      const typelist = originData.value.map((x: any) => {
        return {
          label: x.nameZh,
          value: x.entity,
          proxy: x.proxy,
        }
      })
      allType.value = typelist
      page.total = totalData.value.length
      page.index = 1
      searchEntity()
    }

    const handlePaging = () => {
      showTableData.value = totalData.value.slice((page.index - 1) * page.size, page.index * page.size)
    }

    let frommodel: any = reactive(Object.assign({}, defaultModel))
    const fromrules = reactive({
      entity: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback('请输入实体名称')
              return
            }
            const res = hasName(frommodel, 'entity') as any
            if (res == false) {
              callback('实体名称已存在！')
            } else {
              callback()
            }
          },
          required: true,
          trigger: 'blur',
        },
      ],
      nameZh: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback('请输入中文描述')
              return
            }
            const res = hasName(frommodel, 'nameZh') as any
            if (res == false) {
              callback('中文描述已存在！')
            } else {
              callback()
            }
          },
          required: true,
          trigger: 'blur',
        },
      ],
      nameEn: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback('请输入英文描述')
              return
            }
            callback()
          },
          required: true,
          trigger: 'blur',
        },
      ],
      tableName: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback('请输入表名称')
              return
            }
            callback()
          },
          required: true,
          trigger: 'blur',
        },
      ],
      distinctId: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback('请输入distinctId')
              return
            }
            callback()
          },
          required: true,
          trigger: 'blur',
        },
      ],
      mallcooId: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback('请输入mallcooId')
              return
            }
            callback()
          },
          required: true,
          trigger: 'blur',
        },
      ],
      position: [{ required: true, message: '请输入显示顺序', trigger: 'blur' }],
      proxy: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback('请输入proxy')
              return
            }
            callback()
          },
          required: true,
          trigger: 'blur',
        },
      ],
    })

    let projectJson = ref({} as any)
    let projectList: any = reactive([])
    let selectedProjectId = ref('')
    let groupJson = ref({} as any)
    let groupList: any = reactive([])

    let getProjectList = async () => {
      if (source == 'bi') {
        let res = (await getProjects()) as []
        res.forEach((x: any) => {
          let name = `${x.name}(${x.projectID})`
          let disabled = frommodel.projectIDs.includes(x.projectID)
          projectJson.value[x.projectID] = name
          projectList.push({ id: x.projectID, name: name, disabled: disabled })
        })
      }
    }
    let onRemoveProject = (index: number) => {
      if (source == 'bi') {
        let id = frommodel.projectIDs[index]
        let item = projectList.find((x: any) => x.id == id)
        item.disabled = false
      }
      frommodel.projectIDs.splice(index, 1)
    }
    let onAddProject = () => {
      if (frommodel.projectIDs.includes(Number(selectedProjectId.value))) {
        selectedProjectId.value = ''
        return
      }
      if (source == 'bi') {
        let index = projectList.findIndex((x: any) => x.id == selectedProjectId.value)
        projectList[index].disabled = true
        frommodel.projectIDs.push(Number(selectedProjectId.value))
      }
      selectedProjectId.value = ''
    }
    let getGroupList = async () => {
      if (source == 'bi') {
        let res = (await getProjectgroups()) as []
        res.forEach((x: any) => {
          let name = `${x.name}(${x.id})`
          let disabled = frommodel.groupIDs.includes(x.id)
          groupJson.value[x.id] = name
          groupList.push({ id: x.id, name: name, disabled: disabled })
        })
      }
    }
    let onRemoveGroup = (index: number) => {
      if (source == 'bi') {
        let id = frommodel.groupIDs[index]
        let item = groupList.find((x: any) => x.id == id)
        item.disabled = false
      }
      frommodel.groupIDs.splice(index, 1)
    }
    let onAddGroup = () => {
      if (frommodel.groupIDs.includes(Number(selectedProjectId.value))) {
        selectedProjectId.value = ''
        return
      }
      if (source == 'bi') {
        let index = groupList.findIndex((x: any) => x.id == selectedProjectId.value)
        groupList[index].disabled = true
        frommodel.groupIDs.push(Number(selectedProjectId.value))
      }
      selectedProjectId.value = ''
    }

    onMounted(async () => {
      page.size = page.sizes[1]
      await getdata()
      await getProjectList()
      await getGroupList()
      getMaxHeight()
    })

    const handleSizeChange = (size: number) => {
      page.size = size
      page.index = 1
      handlePaging()
    }

    const handleCurrentChange = (index: number) => {
      page.index = index
      handlePaging()
    }

    const del = (item: any) => {
      ElMessageBox.confirm('删除该组合事件可能导致BI数据应用侧页面报错，是否继续？', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        roundButton: true,
      })
        .then(async () => {
          await delEntity(item.id)
          await getdata()
        })
        .catch(() => {})
    }

    const router = useRouter()

    const jump = (item: any) => {
      router.push({ path: `/${source}/entityField`, query: { entity: item.entity } })
    }

    //新建编辑
    let drawer = ref(false)
    let drawer2 = ref(false)
    let enumId = ref(0)
    let enumCode = ref('')

    const add = () => {
      Object.assign(frommodel, defaultModel)
      drawer.value = true
    }

    const editEnum = (item: any) => {
      Object.assign(frommodel, item)
      frommodel.usage = 'ALL_PROJECTS'
      if (frommodel.projectIDs && frommodel.projectIDs.length > 0) {
        frommodel.usage = 'SPECIFIC_PROJECT'
      }
      if (frommodel.groupIDs && frommodel.groupIDs.length > 0) {
        frommodel.usage = 'SPECIFIC_GROUP'
      }
      drawer.value = true
    }

    const editDetail = (item: any) => {
      drawer2.value = true
      enumId.value = item.id
      enumCode.value = item.code
    }

    const cancel = () => {
      Object.assign(frommodel, defaultModel)
      drawer.value = false
    }

    const cancel2 = () => {
      drawer2.value = false
    }

    const ok = async () => {
      try {
        if (frommodel.usage == 'ALL_PROJECTS') {
          frommodel.projectIDs = []
          frommodel.groupIDs = []
        }
        if (frommodel.usage == 'SPECIFIC_GROUP') {
          frommodel.projectIDs = []
          if (!frommodel.groupIDs || frommodel.groupIDs.length == 0) {
            ElMessage.warning('请选择适用BI集团')
            return
          }
        }
        if (frommodel.usage == 'SPECIFIC_PROJECT') {
          frommodel.groupIDs = []
          if (!frommodel.projectIDs || frommodel.projectIDs.length == 0) {
            ElMessage.warning('请选择适用BI项目')
            return
          }
        }
        if (frommodel.id) {
          await updateEntity(frommodel)
        } else {
          await insertEntity(frommodel)
        }
        ElMessage.success('保存成功')
        getdata()
        Object.assign(frommodel, defaultModel)
        drawer.value = false
      } catch (error) {}
    }

    // 判断是否已存在
    const hasName = (thisNameZh: any, code: string) => {
      const copylist = JSON.parse(JSON.stringify(totalData.value))
      for (var i = 0; i < copylist.length; i++) {
        if (copylist[i][code] == thisNameZh[code] && copylist[i].id != thisNameZh.id) {
          return false
        }
      }
      return true
    }

    //搜索
    const searchEntity = () => {
      let filterData = originData.value
      if (isVisible.value == '1') {
        filterData = filterData.filter((x: any) => x.isActor != null)
      }
      if (isVisible.value == '2') {
        filterData = filterData.filter((x: any) => x.isActor == null)
      }
      if (entitySelect.value.length > 0) {
        filterData = filterData.filter((x: any) => x.entity === entitySelect.value)
      }
      if (keyword.value.length > 0) {
        const keywords = keyword.value.toLowerCase()?.trim()
        filterData = filterData.filter(
          (x: any) =>
            x.id?.toString().includes(keyword.value) ||
            x.nameZh?.toLowerCase().includes(keywords) ||
            x.entity?.toLowerCase().includes(keywords) ||
            x.distinctId?.toLowerCase().includes(keywords)
        )
      }
      totalData.value = filterData
      page.total = totalData.value.length
      page.index = 1
      handlePaging()
    }

    let correctPosition = () => {
      if (frommodel.position) {
        frommodel.position = frommodel.position.toString().replace(/[^\d]/g, '')
      }
    }

    window.onresize = function () {
      getMaxHeight()
    }

    return {
      isVisible,
      maxHeight,
      totalData,
      showTableData,
      allType,
      keyword,
      entitySelect,
      page,
      drawer,
      drawer2,
      fromrules,
      frommodel,
      enumId,
      enumCode,
      noDeletes,
      handleSizeChange,
      handleCurrentChange,
      del,
      add,
      editEnum,
      editDetail,
      cancel,
      cancel2,
      ok,
      searchEntity,
      jump,
      correctPosition,
      projectJson,
      projectList,
      selectedProjectId,
      onAddProject,
      onRemoveProject,
      groupJson,
      groupList,
      onRemoveGroup,
      onAddGroup,
    }
  },
  methods: {
    async submit(formName: string) {
      let self = this
      let el = this.$refs[formName] as any
      el.validate((valid: boolean) => {
        if (!valid) {
          console.log('error submit!!')
          return
        }
        self.ok()
      })
    },
  },
})
</script>

<style scoped lang="scss">
.pageitem {
  padding: 32px 16px 16px 16px;
  .pagebox {
    background: #fff;
    border: 1px solid rgba(232, 236, 246, 1);
    border-radius: 10px;
  }
  .column_title {
    font-weight: normal;
    color: #244159;
  }
  .page-main {
    background: #fff;
    padding: 15px;
    border-radius: 0 0 10px 10px;
    .page-content {
      height: calc(100% - 140px);
    }
  }
  .el-icon {
    margin: 0 5px;
    cursor: pointer;
    color: #5f99ff;
  }
  .el-icon-nocolor {
    margin: 0 5px;
    cursor: text;
    color: #333;
  }
  .el-table {
    :deep(th.el-table__cell) {
      background-color: #f5f7fa !important;
    }
  }
}
.project_ul {
  display: flex;
  flex-wrap: wrap;
  li {
    position: relative;
    max-width: max-content;
    margin-right: 10px;
    background: #eee;
    border-radius: 9px;
    line-height: 25px;
    padding: 0px 3px;
    margin-bottom: 5px;
    display: flex;
    span {
      display: none;
      position: relative;
      border-radius: 9px;
      cursor: pointer;
    }
    i {
      text-overflow: ellipsis;
      max-width: max-content;
      overflow: hidden;
    }
    &:hover {
      .del {
        display: flex;
        align-items: center;
        justify-content: center;
        width: 100%;
        height: 100%;
        background: #aaaaaa;
        color: #f2f6fc;
        border-radius: 20px;
        position: absolute;
        left: 0;
        top: 0;
      }
    }
    .del {
      display: none;
    }
  }
}
</style>
