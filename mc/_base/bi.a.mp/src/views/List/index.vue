<template>
  <div class="list" id="layoutid" :class="{ hasnews: news && news.isShow }">
    <div class="head">
      <div class="logo dis_flex_center"><img src="~@/assets/images/eyelogo2.png" alt="" /></div>
      <div class="head-r">
        <ul class="dis_flex">
          <li style="margin-bottom: 2px">
            <el-tooltip class="item" :effect="'light'" content="工作台" placement="bottom">
              <i @click="toWorkbench" class="iconfont iconshouye"></i>
            </el-tooltip>
          </li>
          <NewsIcon />
          <li>
            <el-dropdown>
              <span class="el-dropdown-link"><i class="iconfont iconguanli"></i> </span>
              <template #dropdown>
                <el-dropdown-menu class="listdropdown">
                  <el-dropdown-item><a :href="bigmanageurl1" target="_blank">用户管理</a> </el-dropdown-item>
                  <el-dropdown-item>
                    <a :href="bigmanageurl2" target="_blank">角色管理</a>
                  </el-dropdown-item>
                  <el-dropdown-item>
                    <a :href="bigmanageurl3" target="_blank">下载中心</a>
                  </el-dropdown-item>
                  <el-dropdown-item v-if="EnvIsMallcoo">
                    <a :href="bigmanageurl4" target="_blank">预警中心</a>
                  </el-dropdown-item>
                </el-dropdown-menu>
              </template>
            </el-dropdown>
          </li>
          <li class="user">
            <el-dropdown trigger="click">
              <div class="el-dropdown-link dis_flex">
                <span v-if="userInfo">{{ userInfo.name }}</span>
                <i class="el-icon-arrow-down el-icon--right"></i>
                <el-icon><ArrowDown /></el-icon>
              </div>
              <el-dropdown-menu class="listdropdown" slot="dropdown">
                <el-dropdown-item>
                  <a :href="changepwd" target="_blank">修改密码</a>
                </el-dropdown-item>
                <el-dropdown-item @click.native="signout"><a>退出登录</a></el-dropdown-item>
              </el-dropdown-menu>
            </el-dropdown>
          </li>
        </ul>
      </div>
    </div>
    <newsPrompt class="news_x" v-if="projectList" system="bi" />
    <div v-if="projectList" class="list-table" :class="{ hasnews: news && news.isShow && news.detailUrl }">
      <div class="table-box">
        <div class="table-top">
          <el-input class="filter" v-model="keywords" prefix-icon="el-icon-search" clearable @input="onInput" placeholder="请输入关键字"></el-input>
        </div>
        <el-table v-if="projectList" :data="projectList" @sort-change="onSort" border>
          <el-table-column prop="projectID" sortable label="项目ID" width="150"></el-table-column>
          <el-table-column sortable prop="name" label="项目名称">
            <template #default="scope">
              <a :href="scope.row.href" target="_blank">
                <el-text type="primary">{{ scope.row.name }}</el-text>
              </a>
            </template>
          </el-table-column>
          <el-table-column label="绑定项目ID" prop="malls" sortable />
          <el-table-column prop="createDate" sortable v-if="!EnvIsMallcoo" label="创建日期" width="200" />
          <el-table-column label="操作" width="100">
            <template #default="scope">
              <a :href="scope.row.href" target="_blank">
                <el-text type="primary">访问</el-text>
              </a>
            </template>
          </el-table-column>
        </el-table>
        <el-pagination
          :current-page="paging.index"
          :page-sizes="paging.sizes"
          :page-size="paging.size"
          layout="total, sizes, prev, pager, next, jumper"
          :total="paging.total"
          @size-change="handleSizeChange"
          @current-change="handleCurrentChange"
        />
      </div>
    </div>
  </div>
</template>
<script setup lang="ts">
import { ref, reactive, watch, computed, onMounted } from 'vue'
import { removeToken, getToken } from '@/utils/auth'
import { getProjects } from '@/api/bimApi'
import { getUserInfo } from '@/api/baseapi'
import newsPrompt from '@/components/newsPrompt.vue'
import NewsIcon from '@/components/newsIcon.vue'
import BI_config from '@/utils/config'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()

const EnvIsMallcoo = BI_config.tenantMode == 'Mallcoo'
const bigmanageurl1 = BI_config.bigmanage + BI_config.manageProxy + '/manage/permissions/users'
const bigmanageurl2 = BI_config.bigmanage + BI_config.manageProxy + '/manage/permissions/roles'
const bigmanageurl3 = BI_config.bigmanage + BI_config.manageProxy + '/manage/downCenter'
const bigmanageurl4 = BI_config.analysisUrl + BI_config.analysisProxy + '/earlywarn/1'
const changepwd = BI_config.changePwd

// 初始化信息
const userInfo = ref(null)
const init = () => {
  getUserInfo().then((v) => {
    userInfo.value = v.data
    globalStore.setBasicInfo({
      user: v.data,
    })
  })
  getProjectList()
}
const projectList = ref(null)
const keywords = ref('')
const paging = reactive({
  sizes: [20, 40, 60],
  size: 20,
  index: 1,
  total: 0,
})
let sorting = reactive({ name: 'projectID', hint: 'asc' })
const getProjectList = async () => {
  let param: any = {
    keyword: keywords.value && keywords.value.trim(),
    projectStatus: null,
    paging: {
      index: paging.index - 1,
      size: paging.size,
    },
  }
  if (EnvIsMallcoo) {
    param.projectStatus = null
  }
  if (sorting && sorting.hint && sorting.name) {
    let { hint, name } = sorting || {}
    param.sortings = [
      {
        hint: hint,
        name: initialToUpperCase(name),
      },
    ]
  }
  try {
    let res = await getProjects(param)
    let resList = res.data.list
    resList.forEach((x) => {
      if (x.malls) x.malls = x.malls.join('，')
      if (x.version == '2.0' || BI_config.tenantMode == 'TKL') {
        x.href = `${BI_config.dashboardUrl}${BI_config.dashboardProxy}/Index/${x.projectID}`
      } else {
        x.href = `/Lead/Visit/${x.projectID}`
      }
    })
    projectList.value = resList
    paging.total = res.data.paging.availCnt
  } catch (error) {}
}
const initialToUpperCase = (str) => {
  if (!str) return null
  let r = str.split('')
  r[0] = r[0].toUpperCase()
  return r.join('')
}

let timer = null
const onInput = () => {
  if (timer != null) clearTimeout(timer)
  timer = setTimeout(() => {
    onSearch()
  }, 1000)
}
const onSearch = () => {
  paging.index = 1
  getProjectList()
}
const onSort = (column: any) => {
  if (column.order) {
    sorting = { name: column.prop, hint: column.order == 'ascending' ? 'asc' : 'desc' }
  } else {
    sorting = null
  }
  onSearch()
}
const handleSizeChange = (size) => {
  paging.size = size
  paging.index = 1
  getProjectList()
}
const handleCurrentChange = (index) => {
  paging.index = index
  getProjectList()
}

const toWorkbench = () => {
  window.open(`${BI_config.mpUrl}`)
}
const signout = () => {
  //  云bi 且有mp_session cookie字段
  if (EnvIsMallcoo && getToken()) {
    location.href = `${BI_config.mpUrl}/a/passport/Logout?callbackUrl=${encodeURIComponent(location.href)}`
  } else {
    removeToken()
    location.reload()
  }
}

onMounted(() => {
  init()
})
</script>

<style lang="scss" scoped>
.list {
  min-height: 100%;
  background: #f1f4fa;
  padding-top: 74px;
  &.hasnews {
    padding-top: 127px;
  }
  .head {
    width: 100%;
    height: 60px;
    background: #fff;
    box-shadow: 0 0 11px 0 rgba(0, 0, 0, 0.12);
    position: fixed;
    z-index: 99;
    top: 0;
    .logo {
      float: left;
      width: 250px;
      height: 60px;
      img {
        width: 133px;
      }
    }
    .head-r {
      float: right;
      height: 60px;
      padding-right: 15px;
      ul {
        height: 100%;
        li {
          margin: 0 10px;
          font-size: 14px;
          cursor: pointer;
          &.user {
            img {
              width: 24px;
              height: 24px;
              border-radius: 12px;
              background: #a6dbff;
              margin-right: 5px;
            }
          }
          .el-dropdown {
          }
          > a {
            color: #333;
          }
          .iconfont {
            font-size: 18px;
          }
        }
      }
    }
  }
  .list-table {
    &.hasnews {
      top: 127px;
      position: absolute;
      height: calc(100% - 127px);

      transition: 0.3s ease-in-out;
    }
    width: calc(100% - 24px);
    top: 74px;
    position: absolute;
    height: calc(100% - 74px);
    overflow-y: auto;
    background: #ffff;
    margin: 0 15px;
    padding: 15px;
    .table-top {
      text-align: right;
      .el-select {
        margin-right: 15px;
      }
      .filter {
        width: 200px;
        margin-bottom: 10px;
      }
    }

    .table-box {
      overflow-y: auto;
      .el-table {
        color: #333;
        .el-button {
          padding: 0;
        }
        .el-table__header {
          tr {
            th {
              color: #333;
            }
          }
        }
        .allmallIds {
          span {
            white-space: nowrap;
          }
        }
      }
      .el-pagination {
        margin-top: 10px;
      }
    }
  }
  .news_x {
    width: calc(100% - 30px);
  }
}

.el-dropdown-menu.listdropdown {
  .el-dropdown-menu__item {
    background: none;
    color: #333;
    &:hover {
      background: none;
    }
    a {
      display: block;
      width: 100%;
      height: 100%;
      color: #333;
      &:hover,
      &:focus {
        color: #70b4fa;
      }
    }
  }
}
</style>
