<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="130px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="客户联系人：" prop="followUserIds">
                <el-select
                  class="wd-320"
                  v-model="searchForm.followUserIds"
                  clearable
                  filterable
                  multiple
                  default-first-option
                  :reserve-keyword="false"
                  placeholder="请选择"
                >
                  <el-option v-for="item in optionsUser" :key="item.id" :label="item.name" :value="item.id" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="用户标签：" prop="tagIds">
                <el-cascader
                  v-model="customerTagsValue"
                  class="wd-320"
                  :options="optionsCustomerTags"
                  :props="props"
                  filterable
                  clearable
                  :show-all-levels="false"
                />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="所处企微群：" prop="chatIds">
                <el-select
                  class="wd-320"
                  v-model="searchForm.chatIds"
                  clearable
                  filterable
                  multiple
                  default-first-option
                  :reserve-keyword="false"
                  placeholder="请选择"
                >
                  <el-option v-for="item in optionsGroup" :key="item.id" :label="item.name" :value="item.id" />
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="会员卡号：" prop="memberCardId">
                <el-input class="wd-320" v-model="searchForm.memberCardId" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="用户ID：" prop="mcUserId">
                <el-input class="wd-320" v-model="searchForm.mcUserId" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="手机号码：" prop="mobile">
                <el-input class="wd-320" v-model="searchForm.mobile" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="添加时间：" prop="">
                <div class="wd-320">
                  <el-date-picker
                    class="custom-el-date-picker"
                    style="width: 100%"
                    v-model="addTimeData"
                    type="datetimerange"
                    format="YYYY-MM-DD HH:mm:ss"
                    value-format="YYYY-MM-DD HH:mm:ss"
                    range-separator="-"
                    start-placeholder="开始时间"
                    end-placeholder="结束时间"
                    clearable
                  />
                </div>
              </el-form-item>
              <el-form-item prop="startTime" style="display: none"> </el-form-item>
              <el-form-item prop="endTime" style="display: none"> </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="付费会员状态：" prop="mcMemberPlusStatus">
                <el-select class="wd-320" v-model="searchForm.mcMemberPlusStatus" clearable multiple placeholder="请选择">
                  <el-option v-for="(item, index) in optionsMcMemberPlusStatus" :value="item.id" :key="item.id" :label="item.name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="入群时间：" prop="">
                <div class="wd-320">
                  <el-date-picker
                    class="custom-el-date-picker"
                    style="width: 100%"
                    v-model="joinTimeData"
                    type="datetimerange"
                    format="YYYY-MM-DD HH:mm:ss"
                    value-format="YYYY-MM-DD HH:mm:ss"
                    range-separator="-"
                    start-placeholder="开始时间"
                    end-placeholder="结束时间"
                    clearable
                  />
                </div>
              </el-form-item>
              <el-form-item prop="joinTimeStart" style="display: none"> </el-form-item>
              <el-form-item prop="joinTimeEnd" style="display: none"> </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="default" plain type="primary" @click="submitForm" :icon="Search">查询</el-button>
            <el-button size="default" plain type="default" @click="resetForm(searchFormRef)">重置</el-button>
          </el-form-item>
        </el-form>
      </div>

      <div class="mg-operation-box">
        <async-button type="1"></async-button>
        <el-button style="margin-left: 10px" v-if="loading" type="primary" plain loading>导出中</el-button>
        <el-button style="margin-left: 10px" v-else type="primary" plain @click="handleExport">用户导出</el-button>
        <el-button style="margin-left: 10px" type="primary" plain @click="handleGoURL()">流失客户列表</el-button>
      </div>

      <div class="mg-result-box">
        <el-table :data="tableData.data" ref="multipleTable" stripe style="width: 100%">
          <el-table-column header-align="center" label="企微信息" label-class-name="el-table-column-custom">
            <el-table-column align="center" label="企微用户ID" width="300" prop="externalUserId"></el-table-column>
            <el-table-column align="center" label="用户昵称" width="180" prop="wxName"></el-table-column>
            <el-table-column align="center" label="性别" width="180">
              <template v-slot="scope">
                <span v-if="scope.row.gender === 1">男</span>
                <span v-else-if="scope.row.gender === 2">女</span>
              </template>
            </el-table-column>
            <el-table-column align="center" label="用户类型" width="180">
              <template v-slot="scope">
                <span v-if="scope.row.customerType === 1">微信用户</span>
                <span v-else-if="scope.row.customerType === 2">企微用户</span>
              </template>
            </el-table-column>
            <el-table-column align="center" label="客户联系人" width="180">
              <template v-slot="scope">
                <div v-if="scope.row.followUsers">
                  <el-link
                    type="primary"
                    v-for="(item, index) in corpUserData(scope.row.followUsers)"
                    @click="gotoFollowUrl(item)"
                    :key="index"
                    style="margin-right: 10px"
                  >
                    {{ item.name }}
                  </el-link>
                </div>
              </template>
            </el-table-column>
            <el-table-column align="center" label="添加时间" width="165">
              <template v-slot="scope">
                <span v-if="scope.row.followUsers">{{ createTimeData(scope.row.followUsers) }}</span>
              </template>
            </el-table-column>
            <el-table-column align="center" label="用户标签" width="180">
              <template v-slot="scope">
                <span v-if="scope.row.followUsers">{{ userTagsData(scope.row.followUsers) }}</span>
              </template>
            </el-table-column>
            <el-table-column align="center" label="用户来源" width="180" prop="addWay">
              <template v-slot="scope">
                <span v-if="scope.row.followUsers">{{ addWayDescData(scope.row.followUsers) }}</span>
              </template>
            </el-table-column>
            <el-table-column align="center" label="用户来源说明" width="180" prop="addWayDesc"></el-table-column>
            <el-table-column align="center" label="入群时间" width="165">
              <template v-slot="scope">
                <span v-if="scope.row.chartGroup">{{ createJoinTimeData(scope.row.chartGroup) }}</span>
              </template>
            </el-table-column>
            <el-table-column align="center" label="所处企微群" width="180">
              <template v-slot="scope">
                <div v-if="scope.row.chartGroup">
                  <template v-for="(item, index) in scope.row.chartGroup" :key="index">
                    <el-link type="primary" @click="gotoChartGroupUrl(item)"> {{ item.groupName }} </el-link>&nbsp;&nbsp;
                  </template>
                </div>
              </template>
            </el-table-column>
            <el-table-column align="center" label="客户备注" width="180">
              <template v-slot="scope">
                <span v-if="scope.row.followUsers">{{ remarkData(scope.row.followUsers) }}</span>
              </template>
            </el-table-column>
            <el-table-column align="center" label="客户描述" width="180">
              <template v-slot="scope">
                <span v-if="scope.row.followUsers">{{ descriptionData(scope.row.followUsers) }}</span>
              </template>
            </el-table-column>
            <el-table-column align="center" label="是否流失客户" width="180">
              <template v-slot="scope">
                <span v-if="scope.row.isLoss === 1">是</span>
                <span v-else>否</span>
              </template>
            </el-table-column>
          </el-table-column>

          <el-table-column header-align="center" label="用户信息" label-class-name="el-table-column-custom">
            <el-table-column align="center" label="姓名" width="180" prop="mcUserName"></el-table-column>
            <el-table-column align="center" label="用户ID" width="180">
              <template v-slot="scope">
                <el-link type="primary" :href="userListUrl + scope.row.mcUserId" target="_blank">{{ scope.row.mcUserId }}</el-link>
              </template>
            </el-table-column>
            <el-table-column align="center" label="会员卡号" width="180" prop="memberCardId"> </el-table-column>
            <el-table-column align="center" label="会员等级" width="180">
              <template v-slot="scope">
                {{ getMemberCardNameTypeID(scope.row.memberCardTypeID) }}
              </template>
            </el-table-column>
            <el-table-column align="center" label="手机号" width="180" prop="mobile"></el-table-column>
            <!-- <el-table-column align="center" label="openid" width="180">
              <template v-slot="scope">
                {{ scope.row.openId || scope.row.miniOpenId }}
              </template>
            </el-table-column> -->
            <el-table-column align="center" label="付费会员状态" width="220">
              <template v-slot="scope">
                {{ getMcMemberPlusStatus(scope.row.mcMemberPlusStatus) }}
              </template>
            </el-table-column>
          </el-table-column>
          <el-table-column align="center" fixed="right" label="操作" min-width="300">
            <template v-slot="scope">
              <template v-if="checkPermission(qyPermisstion.CorpCustomerTagManage)">
                <el-button link type="primary" size="small" @click="editTags(scope.row)">标签管理</el-button>
              </template>
              <template v-if="checkPermission(qyPermisstion.CorpCustomerRemarkManage)">
                <el-button link type="primary" size="small" @click="editRemarks(scope.row)">修改备注</el-button>
              </template>
              <el-button link type="primary" size="small" @click="editPortrait(scope.row)">查看客户画像</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>

      <div class="mg-pagination-box">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </div>

      <el-dialog v-model="showModel" title="备注修改" width="600px">
        <el-form :model="remarkForm" label-width="100px" hide-required-asterisk>
          <el-tabs v-model="remarkType">
            <el-tab-pane :label="remarkForm.followUserDTOList[index].corpUserName" :name="index" v-for="(item, index) in remarkForm.followUserDTOList">
              <el-form-item label="客户备注：" prop="remark">
                <el-input
                  maxlength="20"
                  v-model="remarkForm.followUserDTOList[index].remark"
                  show-limit-text
                  clearable
                  placeholder="不超过20个汉字"
                  :rows="10"
                  style="width: 400px; max-width: 100%"
                />
              </el-form-item>
              <el-form-item label="客户描述：" prop="description">
                <el-input
                  type="textarea"
                  v-model="remarkForm.followUserDTOList[index].description"
                  maxlength="150"
                  show-limit-text
                  clearable
                  placeholder="不超过150个汉字"
                  :rows="10"
                  style="width: 400px; max-width: 100%"
                />
              </el-form-item>
            </el-tab-pane>
          </el-tabs>
        </el-form>
        <template #footer>
          <span class="dialog-footer">
            <el-button type="primary" @click="submitRemarkForm">确定</el-button>
          </span>
        </template>
      </el-dialog>

      <el-dialog v-model="showModel1" title="标签管理" width="600px">
        <div style="min-height: 300px">
          <el-form :model="tagForm" label-width="100px" hide-required-asterisk>
            <el-tabs v-model="tagType">
              <el-tab-pane :label="tagForm.followUserDTOListCopy[index].corpUserName" :name="index" v-for="(item, index) in tagForm.followUserDTOListCopy">
                <el-form-item label="用户标签：">
                  <el-cascader
                    v-model="tagForm.followUserDTOListCopy[index].customerTagValue"
                    style="width: 360px"
                    :options="optionsTags"
                    :props="props"
                    filterable
                    clearable
                    :show-all-levels="false"
                    @change="handleChangeTag($event, index)"
                  />
                </el-form-item>
              </el-tab-pane>
            </el-tabs>
          </el-form>
        </div>

        <template #footer>
          <span class="dialog-footer">
            <el-button type="default" @click="showModel1 = false">取消</el-button>
            <el-button type="primary" @click="submitTagForm">确定</el-button>
          </span>
        </template>
      </el-dialog>
    </div>
  </div>

  <portrait-modal ref="portraitModalRef" @edit-tag="handleEditTags"></portrait-modal>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import AsyncButton from '@/components/AsyncButton/index.vue'
import Pagination from '@/components/Pagination/index.vue'
import PortraitModal from './components/PortraitModal.vue'
import { Search } from '@element-plus/icons-vue'
import store from '@/store'
import config from '@/utils/config'

import {
  getCorpCustomerListApi,
  updateCorpCustomerRemarkApi,
  getCorpTagListApi,
  getCorpGroupDownListApi,
  updateCorpCustomerTagsApi,
  getConcatDownListApi,
  downloadCorpCustomerListApi,
} from '@/api/wecom/community'

import { getUserCardTypeListApi } from '@/api/wecom/service'

const route = useRoute()
const use_Router = useRouter()
const searchFormRef = ref<FormInstance>()
const portraitModalRef = ref<InstanceType<typeof PortraitModal> | null>(null)
const cbId = ref(route.query.cbId || 0) // 品牌Id
const mallID = ref(route.query.mallID || route.query.cbId || 0)
const showModel = ref(false)
const showModel1 = ref(false)
const loading = ref(false)
const rowData: any = ref({})
const isPortrait = ref(false)

const optionsUser: any = reactive([])
const optionsCustomerTags: any = reactive([])
const optionsMcMemberPlusStatus: any = reactive([
  {
    id: 1,
    name: '未开通',
  },
  {
    id: 2,
    name: '生效中',
  },
  {
    id: 3,
    name: '已过期',
  },
  {
    id: 4,
    name: '已冻结',
  },
  {
    id: 5,
    name: '未生效',
  },
  {
    id: 6,
    name: '已失效',
  },
])
const optionsMemberCardIDs: any = reactive([])

const addTimeData = computed({
  get() {
    if (searchForm.startTime && searchForm.endTime) {
      return [searchForm.startTime, searchForm.endTime]
    } else {
      return []
    }
  },
  set(value: any) {
    if (value?.length) {
      searchForm.startTime = value[0]
      searchForm.endTime = value[1]
    } else {
      searchForm.startTime = ''
      searchForm.endTime = ''
    }
  },
})

const joinTimeData: any = computed({
  get() {
    if (searchForm.joinTimeStart && searchForm.joinTimeEnd) {
      return [searchForm.joinTimeStart, searchForm.joinTimeEnd]
    } else {
      return []
    }
  },
  set(value: any) {
    if (value?.length) {
      searchForm.joinTimeStart = value[0]
      searchForm.joinTimeEnd = value[1]
    } else {
      searchForm.joinTimeStart = ''
      searchForm.joinTimeEnd = ''
    }
  },
})

const customerTagsValue = computed({
  get() {
    let value: any = []
    if (searchForm.tagIds) {
      searchForm.tagIds.forEach((item: any) => {
        optionsCustomerTags.forEach((item2: any) => {
          if (item2.children.some((item3: any) => item3.value === item)) {
            value.push([item2.value, item])
          }
        })
      })
    }
    return value
  },
  set(value: any) {
    if (value?.length) {
      searchForm.tagIds = value.map((item: any) => item[1])
    } else {
      searchForm.tagIds = []
    }
  },
})

const props = {
  expandTrigger: 'hover',
  multiple: true,
}
//客户流失列表
function handleGoURL() {
  use_Router.push({
    name: 'CustomeChurnList',
    query: cbId.value
      ? {
          cbId: mallID.value,
        }
      : { mallID: mallID.value },
  })
}
// 会员管理-用户列表
const userListUrl = ref(
  `${config.userDomain}/Member/UserList?mallID=${cbId.value ? process.env.VUE_APP_BRAND_MALL : mallID.value}&groupID=5&uid=`
)

const optionsTags = reactive([])

let searchForm: any = reactive({
  customerTagName: '',
  mcUserId: route.query.mcUserId || '',
  followUserIds: route.query.followUserId ? [route.query.followUserId] : [],
  memberCardId: route.query.memberCardId || '',
  chatIds: route.query.chatId ? [route.query.chatId] : [],
  tagIds: [],
  mobile: '',
  startTime: '',
  endTime: '',
  joinTimeStart: '',
  joinTimeEnd: '',
  mcMemberPlusStatus: [],
})

let remarkForm: any = reactive({
  id: 0,
  followUserDTOList: [],
})

let tagForm: any = reactive({
  id: 0,
  followUserDTOList: [],
  followUserDTOListCopy: [],
})
let tagType = ref(0)
let remarkType = ref(0)
let optionsGroup: any = reactive([])
let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  // listLoading: true,
})

const getData = async () => {
  const res: any = await getCorpCustomerListApi({
    mallId: mallID.value,
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
    ...searchForm,
  })
  if (res.bizCode === 1) {
    Object.assign(tableData, {
      data: res.data?.data || [],
      totalCount: res.data?.totalCount || 0,
    })
  } else {
    Object.assign(tableData, {
      data: [],
      totalCount: 0,
    })
  }
}

const corpUserData = (followUsers: any) => {
  return followUsers.map((item: any) => {
    return {
      followUserId: item.followUserId,
      name: item.corpUserName,
    }
  })
}

const createTimeData = (followUsers: any) => {
  return followUsers.map((item: any) => item.createTime).join(';')
}

const createJoinTimeData = (chartGroup: any) => {
  return chartGroup.map((item: any) => item.joinTime).join(';')
}

const userTagsData = (followUsers: any) => {
  const tagsList: any = followUsers.reduce((prev: any, cur: any) => {
    if (cur.customerTagList) {
      const tags = cur.customerTagList.map((item: any) => item.childTagList)
      return tags.length ? prev.concat(...tags) : prev
    } else {
      return prev
    }
  }, [])
  return tagsList.map((item: any) => item.name).join(';')
}

const addWayDescData = (followUsers: any) => {
  return followUsers.map((item: any) => item.addWayDesc).join(';')
}

const remarkData = (followUsers: any) => {
  return followUsers.map((item: any) => item.remark).join(';')
}

const descriptionData = (followUsers: any) => {
  return followUsers
    .map((item: any) => item.description)
    .filter((item: any) => item != '')
    .join(';')
}

const submitForm = () => {
  tableData.pageIndex = 1
  getData()
}

const resetForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  formEl.resetFields()
  submitForm()
}

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getData()
}

const updateRemark = async () => {
  const res: any = await updateCorpCustomerRemarkApi(remarkForm)
  if (res.bizCode === 1) {
    ElMessage({
      message: '修改成功',
      type: 'success',
    })
    showModel.value = false
    submitForm()
  }
}

const submitRemarkForm = async (formEl: FormInstance | undefined) => {
  updateRemark()
}

const updateTag = async () => {
  const res: any = await updateCorpCustomerTagsApi({
    id: tagForm.id,
    followUserDTOList: tagForm.followUserDTOList,
  })
  if (res.bizCode === 1) {
    ElMessage({
      message: '修改成功',
      type: 'success',
    })
    showModel1.value = false
    if (isPortrait.value) {
      editPortrait(rowData.value) // 更新弹窗标签
    }
    submitForm()
  }
}

const submitTagForm = () => {
  updateTag()
  // showModel1.value = false
}

const editRemarks = (row: any) => {
  if (row.followUsers?.length) {
    Object.assign(remarkForm, {
      id: row.id,
      followUserDTOList: JSON.parse(JSON.stringify(row.followUsers)),
    })
    showModel.value = true
  } else {
    ElMessage.error('此用户暂不支持修改备注')
  }
}

const getTagData = async () => {
  const res: any = await getCorpTagListApi({
    mallId: mallID.value,
    type: 1,
    corpTagType: [1, 2, 3],
  })
  if (res.bizCode === 1) {
    const tagList = res.data || []
    const result = tagList
      .filter((item: any) => item.tagList?.length)
      .map((item: any) => {
        return {
          value: item.id,
          label: item.name,
          children: item.tagList.map((item: any) => {
            return {
              value: item.id,
              label: item.name,
              weiXinId: item.weiXinId,
            }
          }),
        }
      })
    Object.assign(optionsTags, result)
  }
}

// 获取客户群下拉列表
const getCorpGroupDownListData = async () => {
  const res: any = await getCorpGroupDownListApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data.map((item: any) => {
      return {
        id: item.chatId,
        name: item.name,
      }
    })
    Object.assign(optionsGroup, result)
  }
}

const editTags = (row: any, is_portrait: boolean = false) => {
  rowData.value = row
  isPortrait.value = is_portrait
  if (row.followUsers?.length) {
    let followUserDTOListCopy: any = JSON.parse(JSON.stringify(row.followUsers))
    followUserDTOListCopy.forEach((item: any) => {
      if (item.customerTagList) {
        item.customerTagValue = getTagValue(item.customerTagList) // 给每一项赋值
      } else {
        item.customerTagList = []
        item.customerTagValue = []
      }
    })
    Object.assign(tagForm, {
      id: row.id,
      followUserDTOList: JSON.parse(JSON.stringify(row.followUsers)),
      followUserDTOListCopy,
    })
    getTagData()
    showModel1.value = true
  } else {
    ElMessage.error('此用户暂不支持修改标签')
  }
}

const handleChangeTag = (val: any, index: number) => {
  tagForm.followUserDTOListCopy[index].customerTagValue = val
  tagForm.followUserDTOListCopy[index].customerTagList = getTagIds(val, optionsTags)
  tagForm.followUserDTOList[index].customerTagList = getTagIds(val, optionsTags)
}

const getTagIds = (val: any, optionsTag: any) => {
  let obj: any = []
  val.forEach((item: any) => {
    const obj_item = obj.find((item2: any) => item2.parentId === item[0])
    const level1 = optionsTag.find((item2: any) => item2.value === item[0])
    const level2 = level1.children.find((item2: any) => item2.value === item[1])

    if (obj_item) {
      obj_item.childTagList.push({
        id: item[1],
        name: level2.label,
        weiXinId: level2.weiXinId,
      })
    } else {
      obj.push({
        parentId: item[0],
        parentName: level1.label,
        childTagList: [
          {
            id: item[1],
            name: level2.label,
            weiXinId: level2.weiXinId,
          },
        ],
      })
    }
  })
  return obj
}

const getTagValue = (tagList: any) => {
  let value: any = []
  if (tagList) {
    tagList.forEach((item: any) => {
      item.childTagList.forEach((item2: any) => {
        value.push([item.parentId, item2.id])
      })
    })
  }
  return value
}

// 获取客户联系人下拉列表
const getConcatDownListData = async () => {
  const res: any = await getConcatDownListApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data.map((item: any) => {
      return {
        id: item.qywxUserId,
        name: item.name,
      }
    })
    Object.assign(optionsUser, result)
  }
}

// 获取标签下拉列表
const getCorpTagListData = async (type: number) => {
  const res: any = await getCorpTagListApi({
    mallId: mallID.value,
    type,
    corpTagType: [1, 2, 3],
  })
  if (res.bizCode === 1) {
    const tagList = res.data || []
    const result = tagList
      .filter((item: any) => item.tagList?.length)
      .map((item: any) => {
        return {
          value: item.weiXinGroupId,
          label: item.name,
          children: item.tagList.map((item: any) => {
            return {
              value: item.weiXinId,
              label: item.name,
            }
          }),
        }
      })
    Object.assign(optionsCustomerTags, result)
  }
}

const handleExport = async () => {
  if (!tableData.data?.length) {
    ElMessage.error('暂无数据')
    return
  }
  if (loading.value) return
  loading.value = true
  const res: any = await downloadCorpCustomerListApi({
    mallId: mallID.value,
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
    ...searchForm,
  })
  if (res?.bizCode === 1) {
    setTimeout(() => {
      if (cbId.value) {
        const groupIDList = store.getters.userInfo.GroupIDList
        window.open(`${config.mpBase}/a/home/export/list${groupIDList?.length ? '?mgroupID=' + groupIDList[0] : ''}`)
      } else if (mallID.value) {
        window.open(`${config.mpBase}/a/home/export/mlist?mallID=${mallID.value}&groupID=6`)
      }
      loading.value = false
    }, 2000)
  } else {
    loading.value = false
  }
}

const getMcMemberPlusStatus = (id: any) => {
  id = id || 1
  return optionsMcMemberPlusStatus.find((item: any) => item.id === id)?.name
}

const editPortrait = (row: any) => {
  portraitModalRef.value?.showData({
    row,
  })
}

const handleEditTags = (value: any) => {
  editTags(value, true)
}

const gotoFollowUrl = (item: any) => {
  use_Router.push({
    path: '/a/wecom/baseConfig/customerContact/list',
    query: cbId.value
      ? {
          cbId: mallID.value,
          followUserId: item.followUserId,
        }
      : {
          mallID: mallID.value,
          followUserId: item.followUserId,
        },
  })
}

const gotoChartGroupUrl = (item: any) => {
  use_Router.push({
    path: '/a/wecom/community/customerBase/list',
    query: cbId.value
      ? {
          cbId: mallID.value,
          chatId: item.chatId,
        }
      : {
          mallID: mallID.value,
          chatId: item.chatId,
        },
  })
}

const getMemberCardNameTypeID = (value: any) => {
  return optionsMemberCardIDs.find((item: any) => item.value === value)?.label || ''
}

const getUserCardType = async () => {
  const res: any = await getUserCardTypeListApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1) {
    const result = res.data || []
    const list = result.map((item: any) => {
      return {
        label: item.Title,
        value: item.ID,
      }
    })
    Object.assign(optionsMemberCardIDs, list)
  }
}

onMounted(() => {
  getData()
  getCorpGroupDownListData()
  getConcatDownListData()
  getCorpTagListData(1)
  getUserCardType()
})
</script>

<style lang="scss" scoped>
:deep(.el-table-column-custom) {
  background: #d7d7d7 !important;
}

:deep(.custom-el-date-picker) {
  &.el-date-editor .el-range__icon {
    display: none;
  }
}
</style>
