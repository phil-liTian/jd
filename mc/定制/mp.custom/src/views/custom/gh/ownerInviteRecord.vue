<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable
        ref="customTab"
        v-model="searchData"
        :SearchFun="getInviteRecordList"
        :ResetFun="resetFun"
      >
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="邀请人手机号">
                  <el-input v-model="searchData.InviteMobile" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="被邀人手机号">
                  <el-input v-model="searchData.BeInviteMobile" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <!-- <el-button plain size="small" @click="exportdata" type="primary">导出</el-button> -->
        </template>

        <template #TableContent>
          <el-table-column label="邀请人信息" align="center">
            <el-table-column prop="InviteMobile" label="手机号"></el-table-column>
          </el-table-column>
          <el-table-column label="被邀请人信息" align="center">
            <el-table-column prop="BeInviteMobile" label="手机号"></el-table-column>
          </el-table-column>
          <el-table-column prop="CreateTime" label="邀请时间"></el-table-column>
          <el-table-column prop="StatusName" label="状态">
            <template slot-scope="{ row }">
              邀请成功
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import { getInviteRecordList } from "@/api/gh-api";

import { mapGetters } from "vuex";
import moment from "moment";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      dialogFormVisible: false,
      dialogChangeCardFormVisible: false,
      searchData: {
        InviteMobile: "",
        BeInviteMobile:""
      },
      saveForm: {
        Mobile: "",
        UserName: "",
        Address: ""
      },
      memberCard: [],
      changeCardTypeForm: {
        Id: 0,
        CardTypeId: "",
        CardTypeTitle: ""
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
  },
  mounted() {
  },
  methods: {
    getInviteRecordList: getInviteRecordList,
    resetFun() {
      this.searchData.InviteMobile = "";
      this.searchData.BeInviteMobile = "";
      this.$refs.customTab.getList();
    },
  }
};
</script>
<style scoped></style>
