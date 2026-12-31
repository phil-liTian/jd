<template>
  <div class="pageitem">
    <div class="pagebox">
      <div class="page-top-v2">
        <h2>实体属性管理</h2>
      </div>
      <div class="page-main">
        <div class="page-search dis_flex_between">
          <div class="page-top-r">
            <el-select filterable v-model.trim="entitySelect" size="large" @change="changeEntity" placeholder="请选择">
              <el-option v-for="item in entityList" :key="item.value" :label="item.label" :value="item.value"> </el-option>
            </el-select>
            <el-select clearable v-model="isVisible" filterable size="large" @change="searchEntity" placeholder="是否可见">
              <el-option label="可见" value="1" key="1"> </el-option>
              <el-option label="不可见" value="2" key="2"> </el-option>
            </el-select>
            <el-select clearable v-model="isCommon" filterable size="large" @change="searchEntity" placeholder="是否常用字段">
              <el-option label="是" value="1" key="1"> </el-option>
              <el-option label="否" value="2" key="2"> </el-option>
            </el-select>
            <el-input class="input_round" size="large" v-model="keyword" clearable autofocus placeholder="输入关键字" @input="searchEntity"
              ><template #prefix>
                <el-icon class="el-input__icon">
                  <search />
                </el-icon> </template
            ></el-input>
          </div>
          <el-button type="primary" round size="large" v-if="$commJS._point('entity_manage')" @click="add">+新建实体属性</el-button>
        </div>
        <div class="page-content">
          <el-table :data="showTableData" :max-height="maxHeight" border style="width: 100%">
            <el-table-column type="expand">
              <template #default="props">
                <el-form label-position="left" inline class="demo-table-expand">
                  <el-form-item label="分区类型：">
                    <span>{{ partitionDictionary[props.row.partitionType] }}</span>
                  </el-form-item>
                  <el-form-item label="英文描述：">
                    <span>{{ props.row.nameEn }}</span>
                  </el-form-item>
                  <el-form-item label="BI显示字段类型：">
                    <span>{{ typeDictionary[props.row.bizType] }}</span>
                  </el-form-item>
                  <el-form-item label="DB存储字段类型：">
                    <span>{{ typeDictionary[props.row.dbType] }}</span>
                  </el-form-item>
                  <el-form-item label="单位(中文)：">
                    <span>{{ props.row.unitZh }}</span>
                  </el-form-item>
                  <el-form-item label="单位(英文)：">
                    <span>{{ props.row.unitEn }}</span>
                  </el-form-item>
                  <el-form-item label="缺省值(中文)：">
                    <span>{{ props.row.defaultZh }}</span>
                  </el-form-item>
                  <el-form-item label="关联字段：">
                    <span>{{ props.row.joinKey }}</span>
                  </el-form-item>
                  <el-form-item label="显示百分比：">
                    <span v-text="props.row.displayType ? '是' : '否'"></span>
                  </el-form-item>
                  <el-form-item label="字段用途：">
                    <span v-if="props.row.usageList.includes(4)">指标 </span>
                    <span v-if="props.row.usageList.includes(2)">分组 </span>
                    <span v-if="props.row.usageList.includes(1)">筛选</span>
                  </el-form-item>
                  <el-form-item label="备注：">
                    <span>{{ props.row.description }}</span>
                  </el-form-item>
                  <el-form-item label="更新人：">
                    <span>{{ props.row.updaterName }}</span>
                  </el-form-item>
                  <el-form-item label="更新时间：">
                    <span>{{ $moment(props.row.updateTime).format('YYYY-MM-DD HH:mm:ss') }}</span>
                  </el-form-item>
                </el-form>
              </template>
            </el-table-column>
            <el-table-column prop="id" label="ID" width="80"> </el-table-column>
            <el-table-column prop="entity" label="所属实体" min-width="100">
              <template #default="scope">
                <div>
                  <span>{{ scope.row.entity }}</span>
                  <el-popover
                    v-if="['SPECIFIC_GROUP', 'SPECIFIC_PROJECT'].includes(scope.row.usage)"
                    placement="bottom-start"
                    :title="scope.row.usage == 'SPECIFIC_GROUP' ? '适用BI集团' : '适用BI项目'"
                    :width="450"
                    trigger="hover">
                    <template #reference>
                      <el-icon size="11" style="margin: 0 5px; cursor: pointer; color: #5f99ff; position: relative; top: 2px">
                        <Document />
                      </el-icon>
                    </template>
                    <template #default>
                      <div style="margin-top: 15px" v-if="scope.row.usage == 'SPECIFIC_GROUP'">
                        <div v-if="source == 'bi'">
                          <ul class="project_ul">
                            <li class="wordellipsis" :key="item" v-for="item in scope.row.groupIDs">
                              <i>{{ groupJson[item] }}</i>
                            </li>
                          </ul>
                        </div>
                        <div v-else>
                          <ul class="project_ul">
                            <li class="wordellipsis" :key="item" v-for="item in scope.row.groupIDs">
                              <i>{{ item }}</i>
                            </li>
                          </ul>
                        </div>
                      </div>
                      <div style="margin-top: 15px" v-if="scope.row.usage == 'SPECIFIC_PROJECT'">
                        <div v-if="source == 'bi'">
                          <ul class="project_ul">
                            <li class="wordellipsis" :key="item" v-for="item in scope.row.projectIDs">
                              <i>{{ projectJson[item] }}</i>
                            </li>
                          </ul>
                        </div>
                        <div v-else>
                          <ul class="project_ul">
                            <li class="wordellipsis" :key="item" v-for="item in scope.row.projectIDs">
                              <i>{{ item }}</i>
                            </li>
                          </ul>
                        </div>
                      </div>
                    </template>
                  </el-popover>
                </div>
              </template>
            </el-table-column>
            <el-table-column prop="bizField" label="BI显示字段" min-width="150">
              <template #default="scope">
                <el-icon class="el-icon-nocolor">
                  <i v-if="scope.row.isVisible" class="iconfont icon-xianshi"></i>
                  <i v-else class="iconfont icon-yincang"></i>
                </el-icon>
                <span>{{ scope.row.bizField }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="dbField" label="DB存储字段" min-width="150"> </el-table-column>
            <el-table-column prop="joinKey" label="关联字段" min-width="150"> </el-table-column>
            <el-table-column prop="nameZh" label="中文描述" min-width="120"> </el-table-column>
            <el-table-column prop="category" label="属性分类" min-width="120"> </el-table-column>
            <el-table-column prop="position" label="显示顺序" min-width="100"> </el-table-column>
            <el-table-column align="left" width="110">
              <template #header><span class="cond_title"> 是否可见字段</span></template>
              <template #default="scope">
                <span>{{ scope.row.isVisible ? '是' : '否' }}</span>
              </template>
            </el-table-column>
            <el-table-column align="left" width="110">
              <template #header><span class="cond_title"> 是否常用字段</span></template>
              <template #default="scope">
                <span>{{ scope.row.isCommon ? '是' : '否' }}</span>
              </template>
            </el-table-column>
            <el-table-column fixed="right" v-if="$commJS._point('entity_manage')" label="操作" width="140">
              <template #default="scope">
                <el-button type="text" @click="editEnum(scope.row)">编辑</el-button>
                <el-button type="text" @click="del(scope.row)">删除</el-button>
                <!-- <el-icon class="marr_10 color_hign" size="14">
                  <Edit @click="editEnum(scope.row)" />
                </el-icon>
                <el-icon class="color_hign" size="14">
                  <Delete @click="del(scope.row)" />
                </el-icon> -->
              </template>
            </el-table-column>
          </el-table>
          <el-pagination
            @size-change="handleSizeChange"
            @current-change="handleCurrentChange"
            :current-page="page.index"
            :page-sizes="page.sizes"
            :page-size="page.size"
            layout="total, sizes, prev, pager, next, "
            :total="page.total">
          </el-pagination>
        </div>
      </div>

      <el-drawer v-model="drawer" direction="rtl" @close="cancel" size="32%" :destroy-on-close="true">
        <template #header>
          <el-text class="drawer-title">{{ frommodel.id ? '编辑实体属性' : '新建实体属性' }}</el-text>
        </template>
        <div class="drawer-main">
          <el-form ref="formref" :model="frommodel" :rules="fromrules" label-width="130px" status-icon>
            <el-form-item label="ID" prop="id" v-if="frommodel.id">
              <el-input disabled v-model="frommodel.id" clearable autocomplete="off" />
            </el-form-item>
            <el-form-item label="所属实体" prop="entity">
              <el-input disabled v-model="frommodel.entity" clearable autocomplete="off" />
            </el-form-item>
            <el-form-item label="BI显示字段" prop="bizField">
              <el-input v-model="frommodel.bizField" autocomplete="off" />
            </el-form-item>
            <el-form-item label="DB存储字段" prop="dbField">
              <el-input v-model="frommodel.dbField" autocomplete="off" />
            </el-form-item>
            <el-form-item label="中文描述" prop="nameZh">
              <el-input v-model="frommodel.nameZh" clearable autocomplete="off" />
            </el-form-item>
            <el-form-item label="英文描述" prop="nameEn">
              <el-input v-model="frommodel.nameEn" clearable autocomplete="off" />
            </el-form-item>
            <el-form-item label="分区类型" prop="partitionType">
              <el-select v-model="frommodel.partitionType">
                <el-option label="不是分区字段" :value="0"></el-option>
                <el-option label="项目分区" :value="1"></el-option>
                <el-option label="Mall分区" :value="2"></el-option>
                <el-option label="集团分区" :value="3"> </el-option>
                <el-option label="组织架构分区" :value="4"> </el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="属性分类" prop="categoryId">
              <el-select clearable v-model="frommodel.categoryId">
                <el-option v-for="(item, index) in entityCategories" :key="index" :label="item.nameZh" :value="item.categoryId"> </el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="BI显示字段类型" prop="biType">
              <el-select v-model="frommodel.biType">
                <el-option v-for="(item, index) in typesList.filter((x) => x.usein.includes('biType'))" :key="index" :label="item.label" :value="item.value">
                </el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="BI业务字段类型" prop="bizType">
              <el-select v-model="frommodel.bizType">
                <el-option v-for="(item, index) in typesList.filter((x) => x.usein.includes('bizType'))" :key="index" :label="item.label" :value="item.value">
                </el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="DB存储字段类型" prop="dbType">
              <el-select v-model="frommodel.dbType">
                <el-option v-for="(item, index) in typesList.filter((x) => x.usein.includes('dbType'))" :key="index" :label="item.label" :value="item.value">
                </el-option>
              </el-select>
            </el-form-item>
            <el-form-item v-if="[0, 2].includes(frommodel.biType)" label="单位（中文）" prop="unitZh">
              <el-input v-model="frommodel.unitZh" clearable autocomplete="off" />
            </el-form-item>
            <el-form-item v-if="[0, 2].includes(frommodel.biType)" label="单位（英文）" prop="unitEn">
              <el-input v-model="frommodel.unitEn" clearable autocomplete="off" />
            </el-form-item>
            <el-form-item label="百分比" v-if="[0, 2].includes(frommodel.biType)" prop="isPercent">
              <el-radio v-model="frommodel.isPercent" :label="true">开启</el-radio>
              <el-radio v-model="frommodel.isPercent" :label="false">关闭</el-radio>
            </el-form-item>
            <el-form-item label="保留小数" v-if="[0, 2].includes(frommodel.biType)" prop="displayType">
              <el-select v-model="frommodel.displayType" style="width: 100%">
                <el-option key="0" :value="0" label="不保留" />
                <el-option key="1" :value="1" label="两位小数" />
                <el-option key="2" :value="2" label="两位小数 有则显示 无则不显示" />
              </el-select>
            </el-form-item>
            <el-form-item label="缺省值(中文)" prop="defaultZh">
              <el-input v-model="frommodel.defaultZh" autocomplete="off" />
            </el-form-item>
            <el-form-item label="关联字段" prop="joinKey">
              <el-input v-model="frommodel.joinKey" clearable autocomplete="off" />
            </el-form-item>
            <el-form-item label="显示顺序" prop="position">
              <el-input v-model.trim="frommodel.position" @input="correctPosition" clearable maxlength="5" autocomplete="off" />
            </el-form-item>
            <el-form-item label="字段用途" prop="usageList">
              <el-checkbox-group v-model="frommodel.usageList">
                <el-checkbox :label="4">指标</el-checkbox>
                <el-checkbox :label="2">分组</el-checkbox>
                <el-checkbox :label="1">筛选</el-checkbox>
              </el-checkbox-group>
            </el-form-item>
            <el-form-item label="是否可见" prop="isVisible">
              <el-radio v-model="frommodel.isVisible" :label="true">是</el-radio>
              <el-radio v-model="frommodel.isVisible" :label="false">否</el-radio>
            </el-form-item>
            <el-form-item label="是否常用字段" prop="isCommon">
              <el-radio v-model="frommodel.isCommon" :label="true">是</el-radio>
              <el-radio v-model="frommodel.isCommon" :label="false">否</el-radio>
            </el-form-item>
            <el-form-item label="适用项目" v-if="frommodel.condEvent != 1 && source != 'ob'" prop="usage">
              <div class="flexradio">
                <el-radio-group v-model="frommodel.usage">
                  <el-radio :label="'ALL_PROJECTS'">所有项目</el-radio>
                  <el-radio label="SPECIFIC_GROUP">指定BI集团</el-radio>
                  <el-radio label="SPECIFIC_PROJECT">指定BI项目</el-radio>
                </el-radio-group>
              </div>
              <div v-show="frommodel.usage == 'SPECIFIC_PROJECT'">
                <div v-if="source == 'bi'">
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
                <div v-else>
                  <ul class="project_ul">
                    <li class="wordellipsis" :key="item" v-for="(item, index) in frommodel.projectIDs">
                      <i>{{ item }}</i>
                      <span @click="onRemoveProject(index)" class="del">删除</span>
                    </li>
                  </ul>
                  <el-input
                    v-model="selectedProjectId"
                    maxlength="50"
                    clearable
                    @input="correctProjectId"
                    @keyup.enter="onAddProject"
                    placeholder="请输入BI项目ID"
                    autocomplete="off" />
                </div>
              </div>
              <div v-show="frommodel.usage == 'SPECIFIC_GROUP'">
                <div v-if="source == 'bi'">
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
                <div v-else>
                  <ul class="project_ul">
                    <li class="wordellipsis" :key="item" v-for="(item, index) in frommodel.groupIDs">
                      <i>{{ item }}</i>
                      <span @click="onRemoveGroup(index)" class="del">删除</span>
                    </li>
                  </ul>
                  <el-input
                    v-model="selectedProjectId"
                    maxlength="50"
                    clearable
                    @input="correctProjectId"
                    @keyup.enter="onAddGroup"
                    placeholder="请输入BI集团ID"
                    autocomplete="off" />
                </div>
              </div>
            </el-form-item>
            <el-form-item label="备注" prop="description">
              <el-input type="textarea" v-model="frommodel.description" :rows="3" maxlength="100" placeholder="100字以内" clearable autocomplete="off" />
            </el-form-item>
            <el-form-item label="AI补充信息" v-if="[1].includes(frommodel.biType)" prop="aiAddonType">
              <aiAddon :fieldId="frommodel.id" fieldType="entity" ref="aiAddonRef" />
            </el-form-item>
          </el-form>
        </div>
        <div class="footbtns">
          <el-button class="cancel" round @click="cancel">取消</el-button>
          <el-button type="primary" round @click="submit()">保存</el-button>
        </div>
      </el-drawer>
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useRoute, useRouter } from 'vue-router'
import _ from 'lodash'
import dataType from '@/scripts/dataType'
import entity from './enntity'
import aiAddon from '../Event/components/aiAddon.vue'
import { SelectItem } from '../Event/class'
import { selectEtifidByEntity, insertEtifid, updateEtifid, delEntifid, getEntityList, getEntityCategoriesByEntity } from '@/api/entity'
import { getProjects, getProjectgroups } from '@/api/eventfield'
import commJS from '@/scripts/common'

export default defineComponent({
  name: 'EntityField',
  components: { aiAddon },
  setup() {
    const route = useRoute()
    let router = useRouter()
    let source = route.params.source || 'bi'
    let isVisible = ref('')
    let isCommon = ref('')
    //组合式API 按逻辑块 分开写
    //设置表格高度
    //初始化 获取属性列表 和新建属性需要的数据
    let entitySelect = ref()
    let aiAddonRef = ref(null) as any
    let formref = ref(null) as any
    let maxHeight = ref(0)
    let getMaxHeight = () => {
      let height = document.documentElement.clientHeight
      maxHeight.value = height - 280
    }

    let defaultModel: any = {
      id: '',
      entity: '',
      bizField: '',
      dbField: '',
      nameZh: '',
      nameEn: '',
      partitionType: '',
      categoryId: '',
      biType: '',
      bizType: '',
      dbType: '',
      unitZh: '',
      unitEn: '',
      displayType: 0,
      defaultZh: '',
      joinKey: '',
      usageList: [4, 2, 1],
      isVisible: true,
      isCommon: true,
      description: '',
      position: 0,
      isPercent: false,
      projectIDs: [],
      groupIDs: [],
      usage: 'ALL_PROJECTS',
    }
    defaultModel.entity = route.query.entity

    //所属实体 BI显示字段 DB存储字段
    let entityList = ref([{}])
    const getEntities = async () => {
      let res: any = await getEntityList()
      entityList.value = res.map((x: any) => {
        return {
          label: x.nameZh,
          value: x.entity,
          proxy: x.proxy,
        }
      })
    }

    let originData = ref([{}]) as any
    let totalData = ref([{}]) as any
    let showTableData = ref([{}])
    let keyword = ref('')
    let page = reactive({
      sizes: [10, 20, 30, 50, 100],
      size: 0,
      index: 1,
      total: 0,
    })
    const getdata = async () => {
      defaultModel.entity = route.query.entity
      let thisEntity = route.query.entity
      if (thisEntity != null) {
        let res: any = await selectEtifidByEntity(thisEntity)
        res.forEach((field: any) => {
          field.category = ''
          let finded = entityCategories.value.find((x: any) => x.categoryId == field.categoryId)
          if (finded) {
            field.category = finded.nameZh
          } else {
            field.categoryId = ''
          }
          field.projectIDs = field.projectIDs || []
          field.groupIDs = field.groupIDs || []
          field.usage = 'ALL_PROJECTS'

          if (field.projectIDs.length > 0) {
            field.usage = 'SPECIFIC_PROJECT'
          }
          if (field.groupIDs.length > 0) {
            field.usage = 'SPECIFIC_GROUP'
          }
        })
        res = res
          .filter((x: any) => x.isVisible && x.joinKey)
          .concat(res.filter((x: any) => x.isVisible && !x.joinKey))
          .concat(res.filter((x: any) => !x.isVisible && x.joinKey))
          .concat(res.filter((x: any) => !x.isVisible && !x.joinKey))
        originData.value = res
        totalData.value = res
        page.total = totalData.value.length
        page.index = 1
        searchEntity()
      }
    }

    const handlePaging = () => {
      showTableData.value = totalData.value.slice((page.index - 1) * page.size, page.index * page.size)
    }

    let frommodel: any = ref({})
    frommodel.value = _.cloneDeep(defaultModel)
    const fromrules = reactive({
      bizField: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback('请输入BI显示字段')
              return
            }
            callback()
          },
          required: true,
          trigger: 'blur',
        },
      ],
      dbField: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback('请输入DB存储字段')
              return
            }
            callback()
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
            const res = hasName(frommodel.value, 'nameZh') as any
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
      partitionType: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (value !== 0 && (!value || String(value).trim().length == 0)) {
              callback('请输入分区类型')
              return
            }
            callback()
          },
          required: true,
          trigger: 'blur',
        },
      ],
      position: [{ required: true, message: '请输入显示顺序', trigger: 'blur' }],
      biType: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (value !== 0 && (!value || String(value).trim().length == 0)) {
              callback('请选择BI显示字段类型')
              return
            }
            callback()
          },
          required: true,
          trigger: 'blur',
        },
      ],
      bizType: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (value !== 0 && (!value || String(value).trim().length == 0)) {
              callback('请选择BI业务字段类型')
              return
            }
            callback()
          },
          required: true,
          trigger: 'blur',
        },
      ],
      dbType: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (value !== 0 && (!value || String(value).trim().length == 0)) {
              callback('请选择DB存储字段类型')
              return
            }
            callback()
          },
          required: true,
          trigger: 'blur',
        },
      ],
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
      ElMessageBox.confirm('确认要删除吗？', { roundButton: true })
        .then(async () => {
          await delEntifid(item.id)
          await getdata()
        })
        .catch(() => {})
    }

    //新建编辑
    let drawer = ref(false)
    let drawer2 = ref(false)
    let enumId = ref(0)
    let enumCode = ref('')
    let showentityattr = ref([{}])
    const add = () => {
      let entityattrdata = _.cloneDeep(entity.entityattrdata)
      entityattrdata = entityattrdata.filter((x: any) => {
        if (x.code === 'entity') {
          x.options = entityList.value
        }
        return x.code !== 'id'
      })
      showentityattr.value = commJS.initList(entityattrdata, entityattrdata, '')
      projectList.value = _.cloneDeep(copyProjectList)
      drawer.value = true
    }

    const valuechange = () => {
      showentityattr.value = commJS.initList(entity.entityattrdata, showentityattr.value, '')
    }

    const editEnum = (edititem: any) => {
      const item = _.cloneDeep(edititem)
      showentityattr.value = commJS.initList(entity.entityattrdata, showentityattr.value, item)
      showentityattr.value.forEach((x: any) => {
        frommodel.value[x.code] = x.default
      })
      frommodel.value.projectIDs = item.projectIDs || []
      frommodel.value.groupIDs = item.groupIDs || []
      frommodel.value.usage = 'ALL_PROJECTS'
      if (frommodel.value.projectIDs.length > 0) {
        frommodel.value.usage = 'SPECIFIC_PROJECT'
      }
      if (frommodel.value.groupIDs.length > 0) {
        frommodel.value.usage = 'SPECIFIC_GROUP'
      }
      frommodel.value.categoryId = item.categoryId
      frommodel.value.isPercent = item.isPercent
      if ([0, 2].includes(frommodel.value.biType)) {
        frommodel.value.displayType = frommodel.value.displayType == 0 ? frommodel.value.displayType : frommodel.value.displayType || 2
      }
      projectList.value = _.cloneDeep(copyProjectList)
      drawer.value = true
    }

    const editDetail = (item: any) => {
      drawer2.value = true
      enumId.value = item.id
      enumCode.value = item.code
    }

    const cancel = () => {
      Object.assign(frommodel.value, defaultModel)
      drawer.value = false
    }

    const cancel2 = () => {
      drawer2.value = false
    }

    const ok = async () => {
      try {
        let ref = aiAddonRef.value as any
        frommodel.value.categoryId = frommodel.value.categoryId || 0
        if (![0, 2].includes(frommodel.value.biType)) {
          frommodel.value.displayType = null
          frommodel.value.isPercent = false
        }
        if (frommodel.value.usage == 'ALL_PROJECTS') {
          frommodel.value.projectIDs = []
          frommodel.value.groupIDs = []
        }
        if (frommodel.value.usage == 'SPECIFIC_GROUP') {
          frommodel.value.projectIDs = []
          if (!frommodel.value.groupIDs || frommodel.value.groupIDs.length == 0) {
            ElMessage.warning('请选择适用BI集团')
            return
          }
        }
        if (frommodel.value.usage == 'SPECIFIC_PROJECT') {
          frommodel.value.groupIDs = []
          if (!frommodel.value.projectIDs || frommodel.value.projectIDs.length == 0) {
            ElMessage.warning('请选择适用BI项目')
            return
          }
        }
        if (frommodel.value.id) {
          let res = await updateEtifid(frommodel.value)
          await ref?.save(frommodel.value.id)
        } else {
          delete frommodel.value.id
          let res = await insertEtifid(frommodel.value)
          if (res == 0) {
            ElMessage.error('BI显示字段已存在')
            return
          }
          await ref?.save(res)
        }

        ElMessage.success('保存成功')
        getdata()
        Object.assign(frommodel.value, defaultModel)
        drawer.value = false
      } catch (error) {}
    }

    // 判断是否已存在
    const hasName = (thisNameZh: any, code: string) => {
      const copylist = JSON.parse(JSON.stringify(originData.value))
      for (var i = 0; i < copylist.length; i++) {
        if (copylist[i][code] == thisNameZh[code] && copylist[i].id != thisNameZh.id) {
          return false
        }
      }
      return true
    }
    // 切换实体
    const changeEntity = () => {
      router.push(`/${source}/entityField/?entity=` + entitySelect.value)
      setTimeout(async () => {
        await getCategories()
        await getdata()
        searchEntity()
      }, 100)
    }
    // 关键字搜索
    const searchEntity = () => {
      let filterData = originData.value
      if (isVisible.value || isCommon.value) {
        filterData = filterData.filter(
          (x: any) => (isVisible.value === '' || x.isVisible === (isVisible.value == '1')) && (isCommon.value === '' || x.isCommon === (isCommon.value == '1')),
        )
      }
      if (keyword.value.length > 0) {
        const keywords = keyword.value.toLowerCase().trim()
        filterData = filterData.filter(
          (x: any) =>
            x.id?.toString().includes(keyword.value) ||
            x.nameZh?.toLowerCase().includes(keywords) ||
            x.entity?.toLowerCase().includes(keywords) ||
            x.bizField?.toLowerCase().includes(keywords) ||
            x.dbField?.toLowerCase().includes(keywords),
        )
      }
      totalData.value = filterData
      page.total = totalData.value.length
      page.index = 1
      handlePaging()
    }

    // 字段类型
    let typesList = ref([{}])
    typesList.value = dataType.typesList
    // 字段类型字段字典
    let typeDictionary = ref({})
    typeDictionary.value = dataType.typeDictionary
    // 分区类型字典
    let partitionDictionary = ref({})
    partitionDictionary.value = entity.partitionDictionary

    let correctPosition = () => {
      if (frommodel.value.position) {
        frommodel.value.position = frommodel.value.position.toString().replace(/[^\d]/g, '')
      }
    }

    let entityCategories = ref([] as any)
    let getCategories = async () => {
      let finded: any = entityList.value.find((x: any) => x.value == route.query.entity)
      let res = await getEntityCategoriesByEntity(finded.proxy)
      entityCategories.value = res
    }
    let selectedProjectId = ref('')
    let projectList: any = ref([])
    let copyProjectList = reactive<SelectItem[]>([])

    let projectJson = ref({} as any)
    let groupList = reactive<SelectItem[]>([])
    let groupJson = ref({} as any)
    let getProjectList = async () => {
      if (source == 'bi') {
        let res = (await getProjects()) as []
        res.forEach((x: any) => {
          let name = `${x.name}(${x.projectID})`
          let disabled = frommodel.value.projectIDs.includes(x.projectID)
          projectJson.value[x.projectID] = name
          copyProjectList.push({ id: x.projectID, name: name, disabled: disabled })
        })
        projectList.value = _.cloneDeep(copyProjectList)
      }
    }

    let getGroupList = async () => {
      if (source == 'bi') {
        let res = (await getProjectgroups()) as []
        res.forEach((x: any) => {
          let name = `${x.name}(${x.id})`
          let disabled = frommodel.value.groupIDs.includes(x.id)
          groupJson.value[x.id] = name
          groupList.push({ id: x.id, name: name, disabled: disabled })
        })
      }
    }

    let onRemoveProject = (index: number) => {
      if (source == 'bi') {
        let id = frommodel.value.projectIDs[index]
        let item = projectList.value.find((x: any) => x.id == id) as SelectItem
        item.disabled = false
      }
      frommodel.value.projectIDs.splice(index, 1)
    }

    let onRemoveGroup = (index: number) => {
      if (source == 'bi') {
        let id = frommodel.value.groupIDs[index]
        let item = groupList.find((x) => x.id == id) as SelectItem
        item.disabled = false
      }
      frommodel.value.groupIDs.splice(index, 1)
    }

    let onAddProject = () => {
      if (frommodel.value.projectIDs.includes(Number(selectedProjectId.value))) {
        selectedProjectId.value = ''
        return
      }
      if (source == 'bi') {
        let index = projectList.value.findIndex((x: any) => x.id == selectedProjectId.value)
        projectList.value[index].disabled = true
        frommodel.value.projectIDs.push(Number(selectedProjectId.value))
      } else {
        if (selectedProjectId.value && selectedProjectId.value.toString().trim().length > 0) {
          if (!frommodel.value.projectIDs.includes(Number(selectedProjectId.value))) {
            frommodel.value.projectIDs.push(Number(selectedProjectId.value))
          }
        }
      }
      selectedProjectId.value = ''
    }

    let onAddGroup = () => {
      if (frommodel.value.groupIDs.includes(Number(selectedProjectId.value))) {
        selectedProjectId.value = ''
        return
      }
      if (source == 'bi') {
        let index = groupList.findIndex((x: any) => x.id == selectedProjectId.value)
        groupList[index].disabled = true
        frommodel.value.groupIDs.push(Number(selectedProjectId.value))
      } else {
        if (selectedProjectId.value && selectedProjectId.value.toString().trim().length > 0) {
          if (!frommodel.value.groupIDs.includes(Number(selectedProjectId.value))) {
            frommodel.value.groupIDs.push(Number(selectedProjectId.value))
          }
        }
      }
      selectedProjectId.value = ''
    }

    let correctProjectId = () => {
      if (selectedProjectId.value) {
        selectedProjectId.value = selectedProjectId.value.toString().replace(/[^\d]/g, '')
      }
    }

    onMounted(async () => {
      entitySelect.value = route.query.entity
      page.size = page.sizes[1]
      await getProjectList()
      await getGroupList()
      await getEntities()
      await getCategories()
      await getdata()
      getMaxHeight()
    })

    window.onresize = function () {
      getMaxHeight()
    }
    let submit = () => {
      let noError = aiAddonRef.value == null || aiAddonRef.value.validate()
      formref.value.validate(async (valid: boolean) => {
        if (!valid) {
          console.log('error submit!!')
          return
        }
        if (!noError) return
        await ok()
      })
    }
    return {
      source,
      maxHeight,
      totalData,
      showTableData,
      keyword,
      entitySelect,
      page,
      drawer,
      drawer2,
      isVisible,
      isCommon,
      showentityattr,
      entityList,
      formref,
      fromrules,
      frommodel,
      enumId,
      enumCode,
      handleSizeChange,
      handleCurrentChange,
      del,
      add,
      submit,
      valuechange,
      editEnum,
      editDetail,
      cancel,
      cancel2,
      ok,
      searchEntity,
      changeEntity,
      entityCategories,
      typesList,
      typeDictionary,
      partitionDictionary,
      correctPosition,
      aiAddonRef,
      projectJson,
      groupList,
      groupJson,
      onAddGroup,
      onRemoveGroup,
      selectedProjectId,
      projectList,
      correctProjectId,
      onAddProject,
      onRemoveProject,
    }
  },
})
</script>

<style lang="scss" scoped>
.pageitem {
  .page-main {
    padding: 15px;
    .page-content {
      height: calc(100% - 140px);
    }
  }
  .icon {
    margin: 0 5px;
    cursor: pointer;
    color: #5f99ff;
  }
  .el-icon-nocolor {
    margin: 0 5px;
    cursor: text;
    color: #909399;
  }
}

.demo-table-expand {
  font-size: 0;
}
.demo-table-expand label {
  width: 90px;
  color: #99a9bf;
}
.demo-table-expand .el-form-item {
  margin-right: 0;
  margin-bottom: 0;
  width: 50%;
}
</style>
<style scoped lang="scss">
.project_ul {
  display: flex;
  flex-wrap: wrap;
  max-height: 300px;
  overflow-y: scroll;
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
.el-table {
  :deep(th.el-table__cell) {
    background-color: #f5f7fa !important;
  }
}
</style>
