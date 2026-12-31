<!--问答优化-->
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-search-box">
        <!--tab-->
        <div class="step-bars">
          <el-steps :active="1">
            <el-step title="优化策略选择" />
            <el-step title="问答审核" />
          </el-steps>
        </div>

        <!--优化策略-->
        <div class="searchcontent">
          <h4 class="seartit">优化策略</h4>
          <el-form ref="searchFormRef" :model="sessionForm" label-width="170px" size="large">
            <el-form-item label="优化策略：" prop="sessionid">
              <el-input class="wd-320" v-model="sessionForm.typename" clearable placeholder="人工客服问答提取" disabled />
            </el-form-item>
            <el-form-item label="应用场景：" prop="scene">
              <el-select v-model="sessionForm.scene" class="wd-320" style="max-width: 100%" placeholder="请选择应用类型">
                <el-option v-for="(item, index) in optionsScene" :key="item.id" :value="item.id" :label="item.name"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="人工客服：" prop="service">
              <el-select v-model="sessionForm.service" class="wd-320" style="max-width: 100%" placeholder="请选择人工客服账号">
                <el-option v-for="(item, index) in optionsService" :key="item.id" :value="item.id" :label="item.name"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="接待员：" prop="waiter">
              <el-select v-model="sessionForm.waiter" class="wd-320" style="max-width: 100%" placeholder="请选择人工客服账号">
                <el-option v-for="(item, index) in optionswaiter" :key="item.id" :value="item.id" :label="item.name"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="聊天时间：">
              <div class="wd-320">
                <el-date-picker
                  style="width: 100%"
                  v-model="sessionForm.addTimeValue"
                  format="YYYY-MM-DD HH:mm:ss"
                  value-format="YYYY-MM-DD HH:mm:ss"
                  type="datetimerange"
                  range-separator="-"
                  start-placeholder="开始时间"
                  end-placeholder="结束时间"
                />
              </div>
            </el-form-item>
          </el-form>
        </div>

        <!--审核列表-->
        <div class="searchcontent">
          <h4 class="seartit">审核列表</h4>
          <el-alert title="合计生成问答1313条，'点击下一批'展示新一批的问答" type="warning" show-icon> </el-alert>
          <div class="delbtn">
            <el-button plain type="primary" @click="alldelete">批量删除</el-button>
          </div>
          <el-table ref="multipleTableRef" :data="tableData" style="width: 100%" @selection-change="handleSelectionChange">
            <el-table-column type="selection" width="55" />
            <el-table-column label="序号" width="120">
              <template #default="scope">{{ scope.row.date }}</template>
            </el-table-column>
            <el-table-column label="问题内容" width="120" />
            <el-table-column label="人工回复内容" show-overflow-tooltip />
            <el-table-column label="建议回复内容" width="120" />
            <el-table-column fixed="right" label="操作" min-width="350">
            <template v-slot="scope">
              <el-button link type="primary" size="small" @click="deleteData(scope.row.id)">删除</el-button>
            </template>
          </el-table-column>
          </el-table>
        </div>

        <el-form-item label-width="200px">
          <el-button type="primary" style="margin-top: 20px" :disabled="isSubmit" @click="submitForm(formDataRef)">生成问答内容</el-button>
        </el-form-item>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { useRouter, useRoute } from 'vue-router'
import { onMounted, ref, reactive } from 'vue'
interface User {
  date: string
  name: string
  address: string
}
const multipleTableRef = ref<InstanceType<typeof ElTable>>()
const multipleSelection = ref<User[]>([])
const sessionForm = reactive({
  typename: '人工客服问答提取',
  name: '',
  receptionIds: [],
  kfType: 0,
  scene: [],
  shopName: '',
})
const optionsScene = reactive([
  {
    id: 0,
    name: '消费助手',
  },
  {
    id: 1,
    name: '客服助手',
  },
])
const optionsService = reactive([
  {
    id: 0,
    name: '消费助手',
  },
  {
    id: 1,
    name: '客服助手',
  },
])
const optionswaiter = reactive([
  {
    id: 0,
    name: '消费助手',
  },
  {
    id: 1,
    name: '客服助手',
  },
])
</script>
<style lang="scss" scoped>
.step-bars {
  width: 600px;
  margin: 30px auto 0;
}
.searchcontent {
  margin: 40px;
  .seartit {
    border-bottom: 1px solid #e4e7ed;
    padding-bottom: 20px;
  }
}

.delbtn{
  margin:15px 0;
}
</style>
