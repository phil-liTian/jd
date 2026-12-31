<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="searchFormRef" label-width="170px" size="large" @submit.stop.prevent>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="应用名称 " prop="prodName">
                  <el-input v-model.trim="searchData.prodName" placeholder="请输入应用名称" clearable autocomplete="off" style="width: 100%" @clear="searchHandle" />
                </el-form-item>
              </el-col>
              <!-- <el-col :span="8">
                <el-form-item label="应用状态 ">
                  <el-select v-model="searchData.prodStatus" style="width: 100%" clearable placeholder="请选择应用状态" filterable>
                    <el-option label="全部" value="" />
                    <el-option label="未开始" :value="0" />
                    <el-option label="已启用" :value="1" />
                    <el-option label="已过期" :value="2" />
                    <el-option label="已停用" :value="3" />
                  </el-select>
                </el-form-item>
              </el-col> -->
            </el-row>

            <el-form-item>
              <el-button size="default" plain type="primary" :icon="Search" click="searchHandle">查询</el-button>
              <!-- <el-button size="default" plain type="primary" @click="resetForm(searchFormRef)">重置</el-button> -->
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box"></div>
        <div class="mg-result-box mp-newapplist">
          <div v-for="(item, index) in pageData" :key="index" class="appline-item">
            <div class="appline-title mg-b-20">
              <span class="line-title">{{ item.categoryName }}</span>
            </div>
            <div class="appline-con">
              <div class="app-item mg-b-30" v-for="(childItem, childIndex) in item.appList" :key="childIndex">
                <el-row>
                  <el-col :span="4">
                    <img class="app-img" :src="childItem.imgSrc" />
                  </el-col>
                  <el-col :span="20">
                    <div class="app-con pd-l-10">
                      <div :title="childItem.prodName" class="app-title mg-b-10">
                        {{ childItem.prodName }}
                      </div>
                      <el-link type="primary" @click="goto(childItem.backUrl)"
                        >去配置<el-icon><ArrowRight /></el-icon
                      ></el-link>
                    </div>
                  </el-col>
                </el-row>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { ref, reactive } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { Search, ArrowRight } from '@element-plus/icons-vue'
import { FormInstance } from 'element-plus'
import config from '@/utils/config'
const route = useRoute()
const use_Router = useRouter()
const mallID = ref(route.query.mallID || 0)
const searchFormRef = ref<FormInstance>()
const searchData = reactive({
  prodName: '',
  prodStatus: 0,
})

const defaultData = [
  {
    categoryName: '加粉工具',
    appList: [
      {
        imgSrc: '/@pic/sp_mall/6fz9r65e-7a07-4570-b368-ef348216c649.png',
        prodName: '邀请有礼',
        backUrl: `${config.invite}/inviteActivity/list?mallID=${mallID.value}&groupID=1`,      },
    ],
  },
  {
    categoryName: '游戏插件',
    appList: [
      {
        imgSrc: '/@pic/sp_mall/64z0r820-4145-4d0a-bd88-2314630c1a30.png',
        prodName: '幸运大转盘',
        backUrl: `${config.mpBase}/a/fun/Lottery/Game/Index?mallID=${mallID.value}&lotteryType=5`,
      },
      {
        imgSrc: '/@pic/sp_mall/61z6r7f3-1956-4f9f-96bb-a3611ac067e7.png',
        prodName: '幸运摇一摇',
        backUrl: `${config.mpBase}/a/fun/Lottery/Game/Index?mallID=${mallID.value}&lotteryType=7`,
      },
      {
        imgSrc: '/@pic/sp_mall/60z3r878-bf0d-4374-b7b8-1e5092a11dcd.png',
        prodName: '幸运滚滚乐',
        backUrl: `${config.mpBase}/a/fun/Lottery/Game/Index?mallID=${mallID.value}&lotteryType=9`,
      },
      {
        imgSrc: '/@pic/sp_mall/6bz1r57e-a638-43b7-bccd-b319a17f9de5.png',
        prodName: '幸运刮刮乐',
        backUrl: `${config.mpBase}/a/fun/Lottery/Game/Index?mallID=${mallID.value}&lotteryType=8`,
      },
    ],
  },
]

const pageData = ref(JSON.parse(JSON.stringify(defaultData)))

function goto(url: string) {
  window.open(url, '_blank')
}

function searchHandle() {
  if (searchData.prodName === '') {
    pageData.value = JSON.parse(JSON.stringify(defaultData))
  } else {
    let list: any = []
    defaultData.forEach((item: any) => {
      const filterList = item.appList.filter((item1: any) => new RegExp(searchData.prodName, 'i').test(item1.prodName))
      if (filterList.length) {
        list.push({
          categoryName: item.categoryName,
          appList: filterList,
        })
      }
    })
    pageData.value = list
  }
}

//重置
async function resetForm(formEl: FormInstance | undefined) {
  if (!formEl) return
  formEl.resetFields()
}
</script>
<style lang="scss" scoped>
.status-orange {
  color: #e6a23b;
}
.status-blue {
  color: #409eff;
}
.status-green {
  color: #67c239;
}
.status-red {
  color: #f56c6c;
}
.status-gray {
  color: #909399;
}
.status-black {
  color: #303133;
}
.status-grey {
  color: #bcc3d3;
}
.mp-newapplist {
  .line-title {
    font-size: 18px;
    color: #303133;
  }
  .line-tip {
    color: #999;
    font-size: 14px;
  }
  .appline-con {
    display: flex;
    flex-wrap: wrap;
  }
  .app-item {
    width: 490px;
    margin-right: 20px;
    background: #ffffff;
    box-shadow: 0px 2px 14px 0px rgba(0, 0, 0, 0.05);
    border-radius: 8px;
    padding: 14px;
    font-size: 0px;
    .app-img {
      border-radius: 6px;
      width: 100%;
    }

    .app-middle {
      display: flex;
      justify-content: space-between;
    }
    .app-title {
      font-size: 18px;
      color: #303133;
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
    }
    .app-time {
      font-size: 14px;
      color: #909399;
    }
    .app-con {
      display: flex;
      align-items: center;
      justify-content: space-between;
      margin-top: 30px;
    }
  }
  .status-text {
    font-size: 14px;
  }
}
</style>
