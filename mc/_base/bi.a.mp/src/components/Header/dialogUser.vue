<template>
  <el-tooltip class="item" content="一键搜索" placement="bottom">
    <i @click="searchUser" class="iconfont iconchaxun"></i>
  </el-tooltip>
  <el-dialog class="dialogSearchUser" v-model="dialogUser" title="" width="600px" @close="userClose" :append-to-body="true">
    <div class="dialog-body">
      <el-select v-model="modelUser" placeholder="请选择" @change="userSelectChange" class="modelUserValue">
        <el-option v-for="item in userSelects" :key="item.value" :label="item.label" :value="item.value" />
      </el-select>
      <div class="dialogitem">
        <el-input v-model="modelUserVal" @input="onInput" @keyup.enter.native="onEnter" :prefix-icon="Search" placeholder="请输入关键字"></el-input>
        <ul v-if="modelUserVal" v-loading="userFilterLoading">
          <li v-for="(l, lidx) in showList" :key="lidx">
            <a :href="BI_config.analysisUrl + BI_config.analysisProxy + '/user/' + route.query.projectID + '?userID=' + l['_user_mid']" target="_blank">
              {{ l.splits[0] }}<b>{{ modelUserVal }}</b>
              {{ l.splits[1] }}
            </a>
          </li>
        </ul>
      </div>
    </div>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { Search } from '@element-plus/icons-vue'
import BI_config from '@/utils/config'
import { getUserRetrieval } from '@/api/baseapi'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()
const route = useRoute()

// 一键搜索
const dialogUser = ref(false)
const timer = ref(0)
const modelUser = ref('_mobile')
const modelUserVal = ref('')
const showList = ref([])
const userFilterLoading = ref(false)
const userSelects = [
  {
    label: '手机号',
    value: '_mobile',
  },
  {
    label: '会员卡号',
    value: '_membercard_id',
  },
  {
    label: '用户ID',
    value: '_uid',
  },
]
const searchUser = () => {
  dialogUser.value = true
}
const userClose = () => {
  clearTimeout(timer.value)
  modelUser.value = '_mobile'
  modelUserVal.value = ''
  showList.value = []
  userFilterLoading.value = false
}
const userSelectChange = () => {
  clearTimeout(timer.value)
  modelUserVal.value = ''
  showList.value = []
  userFilterLoading.value = false
}
const onInput = () => {
  let that = this
  userFilterLoading.value = false
  clearTimeout(timer.value)
  timer.value = setTimeout(function () {
    getUserList()
  }, 1000)
}
const onEnter = () => {
  clearTimeout(timer.value)
}
const getUserList = async () => {
  let param = {
    code: modelUser.value,
    fuzzy: modelUserVal.value,
  }
  let retrievalRes: any = await getUserRetrieval(param)
  let wordsMode = modelUser.value
  showList.value = retrievalRes.data.map((x) => {
    let keyValIndex = x[wordsMode].indexOf(modelUserVal.value)
    x.splits = []
    x.splits[0] = x[wordsMode].substring(0, keyValIndex)
    x.splits[1] = x[wordsMode].substring(keyValIndex + modelUserVal.value.length)
    return x
  })

  userFilterLoading.value = false
}
</script>

<style lang="scss">
.el-dialog.dialogSearchUser {
  .el-dialog__header {
    display: none;
  }
  .el-dialog__body {
    padding: 40px 0 10px;
    border: none !important;
  }
  .dialog-body {
    overflow: hidden;
    padding: 0 60px;
    margin-bottom: 30px;
    .el-select {
      float: left;
      width: 120px;
      margin-right: 10px;
      :deep(.el-input) {
        .el-input__wrapper {
          box-shadow: none !important;
          .el-input__inner {
            font-weight: bold;
            text-align: right;
          }
        }
      }
    }
    .dialogitem {
      float: left;
      width: calc(100% - 130px);
      flex-direction: column;
      ul {
        min-height: 80px;
        max-height: 200px;
        overflow: auto;
        border: 1px solid #e9ecef;
        border-top: 0 !important;
        li {
          line-height: 24px;
          a {
            display: block;
            color: #333;
            padding-left: 30px;
          }
          &:hover {
            background: #ccc;
          }
          b {
            @include high_color1($highcolor-cheng);
            font-weight: normal;
          }
        }
      }
      .el-loading-mask {
        background: #fff;
        opacity: 0.9;
      }
    }
  }
  .iconfont {
    font-size: 18px;
    @include theme_color2($theme-light);
  }
}
</style>
