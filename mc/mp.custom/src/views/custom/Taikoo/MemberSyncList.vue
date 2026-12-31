<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <customTable ref="customTab" v-model="searchData" :SearchFun="getMemberSyncRecordList">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="手机号：" prop="mobile">
                  <el-input placeholder="手机号" v-model="searchData.mobile" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="同步状态：" prop="status">
                  <el-select v-model="searchData.status" clearable placeholder="请选择同步状态" style="width: 100%">
                    <el-option v-for="item in bindingStatusStr" :key="item.value" :label="item.label"
                      :value="item.value">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="同步时间">
                  <custom-date-time
                    ref="custombeginEnd"
                    v-model="searchData"
                    beginKey="startTime"
                    endKey="endTime"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <!-- <el-button plain size="small" @click="getConfig()" type="primary">车牌绑定配置</el-button> -->
        </template>

        <template #TableContent>
          <el-table-column prop="recordNo" width="150" label="记录编号"></el-table-column>
          <el-table-column prop="mobile" label="手机号"></el-table-column>
          <el-table-column prop="userID" label="用户UID"></el-table-column>
          <el-table-column prop="nickName" label="昵称"></el-table-column>
          <el-table-column prop="partner" label="合作方"></el-table-column>
          <el-table-column prop="amGrade" label="运通卡级"></el-table-column>
          <el-table-column prop="status" label="同步状态">
            <template slot-scope="{ row }">
              <el-tag :type="orderStatusCssInit(row.status)">{{
                  orderStatusStrInit(row.status)
              }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="createTime" label="同步时间"></el-table-column>
          <!-- <el-table-column prop="operation" width="200" label="操作">
            <template slot-scope="{ row }">
              <el-button v-if="row.bindingStatus == 1" type="text" size="small" @click="changeStatus(row.id)">解绑
              </el-button>
              <span v-else>无</span>
            </template>
          </el-table-column> -->
        </template>
      </customTable>
    </div>

  </div>
</template>
  
  
<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";

import { mapGetters } from "vuex";
import { GetMemberSyncRecordList } from "@/api/taikoo-api";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      bindingStatusStr: [
        {
          value: 1,
          label: "成功"
        },
        {
          value: 0,
          label: "失败"
        }
      ],
      searchData: {
        mobile: "",
        status: null,
        startTime: "",
        endTime: ""
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {

  },
  methods: {
    getMemberSyncRecordList: GetMemberSyncRecordList,
    orderStatusCssInit(status) {
      if (status == 1) return "success";
      else return "danger";
    },
    orderStatusStrInit(status) {
      if (status == 1) return "成功";
      else if (status == 2) return "开卡失败";
      else if (status == 3) return "升级失败";
      else if (status == 4) return "保级失败";
      else if (status == 5) return "打标签失败";
      else return "未知";
    }
  }
};
</script>
<style lang="scss" scoped>

</style>