<template>
  <div class="app-container">
    <div class="pg-box">
      <page-head :name="$route.meta.title" link="-1"></page-head>
      <div class="pg-con-box">
        <div class="pg-edit-box">
          <el-tabs v-model="activeName" @tab-click="tabHandle">
            <el-tab-pane label="集团基础信息" name="infoone">
              <el-form ref="form" :model="form" :rules="rules" label-width="170px">
                <el-form-item label="所属集团id">{{ form.id }}</el-form-item>
                <el-form-item label="所属集团名称" prop="name">
                  <el-input
                    v-model.trim="form.name"
                    placeholder="请输入集团名称"
                    class="wd-500 mg-b-5"
                    clearable
                    maxlength="25"
                  ></el-input>
                </el-form-item>
                <el-form-item label="集团会员积分模式">
                  {{ businessPool[businessPoolType] }}
                  <span class="radio-tip mg-l-10">不可修改，如需调整请联系研发</span>
                </el-form-item>
                <el-form-item label="简介">
                  <el-input
                    type="textarea"
                    v-model.trim="form.ogDesc"
                    placeholder="请输入备注"
                    maxlength="150"
                    rows="5"
                    class="wd-500"
                  ></el-input>
                </el-form-item>
                <el-form-item>
                  <el-button
                    type="primary"
                    @click="onSubmit"
                    size="medium"
                    :disabled="!checkPermission('GroupEdit')"
                  >提交</el-button>
                  <el-button size="medium" @click="goBack">取消</el-button>
                </el-form-item>
              </el-form>
            </el-tab-pane>
            <el-tab-pane label="集团业务池" name="infotwo">
              <div class="pg-result-box">
                <el-table
                  v-if="tableData.length"
                  v-loading="loading"
                  :data="tableData"
                  ref="multipleTable"
                  stripe
                >
                  <el-table-column prop="id" label="池ID"></el-table-column>
                  <el-table-column prop="name" label="业务池名称"></el-table-column>
                  <el-table-column label="业务类型" prop="businessType">
                    <template slot-scope="scope">
                      {{
                      businessType[scope.row.businessType]
                      }}
                    </template>
                  </el-table-column>
                  <el-table-column label="包含项目">
                    <template slot-scope="scope">
                      <p>{{ projectHandle(scope.row.projects) }}</p>
                    </template>
                  </el-table-column>
                  <el-table-column label="操作">
                    <template slot-scope="scope">
                      <el-button
                        type="text"
                        size="small"
                        @click="editPool(scope.row.groupId, scope.row.id)"
                      >管理</el-button>
                    </template>
                  </el-table-column>
                </el-table>
                <EmptyArea v-else />
              </div>
            </el-tab-pane>
          </el-tabs>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import {
  updateGroup,
  getGroupDetail,
  getGroupBusinessPool,
} from "@/api/group/index";

import { projectHandle, businessType, businessPool } from "@/utils/enum";
import EmptyArea from "@/components/user/empty";
import storage from "@/utils/storage";

export default {
  components: {
    EmptyArea,
  },
  data() {
    return {
      activeName: "infoone",
      form: {
        id: "",
        name: "",
        ogDesc: "",
      },
      businessPoolType: "",
      rules: {
        name: [
          { required: true, message: "请输入集团名称", trigger: "foucus" },
        ],
      },
      businessPool,
      businessType,
      tableData: [],
      loading: true,
    };
  },
  mounted() {
    let { groupId } = this,
      { activeName } = this.$route.query;
    this.form.id = groupId;
    this.getGroupDetail();
    this.getGroupBusinessPool();
    this.activeName = activeName ? activeName : this.activeName;
  },
  computed: {
    ...mapGetters(["groupId"]),
  },
  methods: {
    //获取集团详情
    getGroupDetail() {
      let { id } = this.form;
      getGroupDetail({ id }).then((result) => {
        let { businessPoolType, name, ogDesc } = result.data;
        this.businessPoolType = businessPoolType;
        this.form = { ...this.form, name, ogDesc };
      });
    },
    //获取集团业务池
    getGroupBusinessPool() {
      let { id: groupId } = this.form;
      getGroupBusinessPool({ groupId }).then((result) => {
        this.loading = false;
        this.tableData = result.data;
      });
    },
    //管理查看业务池
    editPool(groupId, poolId) {
      this.$router.push({
        name: "detailPool",
        query: { groupId, poolId },
      });
    },
    tabHandle() {},
    //修改集团信息
    onSubmit() {
      let data = this.form;
      this.$refs.form.validate((valid) => {
        if (!valid) {
          return false;
        }
        updateGroup(data).then((res) => {
          let { bizCode, msg } = res;
          if (bizCode == 1) {
            this.$message({
              message: "提交成功",
              duration: 2000,
              type: "success",
              onClose: () => {
                storage.remove("groupsLength");
                storage.remove("groupsData");
                this.goBack();
              },
            });
          } else {
            this.$message({
              message: msg,
              type: "warning",
            });
          }
        });
      });
    },
    goBack() {
      const keytime = this.$route.query.keytime;
      this.$router.push({
        name: "groupList",
        query: { keytime },
      });
    },
    projectHandle,
  },
};
</script>
<style scoped>
.radio-tip {
  font-size: 14px;
  color: #ccc;
}
</style>
