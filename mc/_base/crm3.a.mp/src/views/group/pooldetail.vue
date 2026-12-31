<template>
  <div class="app-container">
    <div class="pg-box">
      <div class="pg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="pg-con-box">
        <div class="pg-edit-box">
          <el-form ref="form" :model="form" :rules="rules" label-width="170px">
            <div class="title secondlevel-title mg-b-10">
              <strong>业务池基础信息</strong>
            </div>
            <el-form-item label="业务池id">{{ form.id }}</el-form-item>
            <el-form-item label="所属集团">{{ form.groupName }}({{ form.groupId }})</el-form-item>
            <el-form-item label="业务池名称" prop="name">
              <el-input
                v-model.trim="form.name"
                placeholder="请输入业务池名称"
                class="wd-500 mg-b-5"
                maxlength="25"
                clearable
              />
            </el-form-item>
            <el-form-item label="对应业务" prop="businessPoolType" class="businesstype-item">
              <el-checkbox-group v-model="form.businessPoolType" @change="typeHandle">
                <el-checkbox :label="1">会员</el-checkbox>
                <el-checkbox :label="2">积分</el-checkbox>
              </el-checkbox-group>
            </el-form-item>
            <el-form-item label="备注说明" prop="remark">
              <el-input
                v-model.trim="form.remark"
                type="textarea"
                placeholder="请输入备注"
                maxlength="150"
                rows="5"
                class="wd-500"
              />
            </el-form-item>

            <div class="title secondlevel-title mg-b-10">
              <strong>业务池设置</strong>
            </div>
            <el-form-item label="业务池包含项目" prop="projectIds">
              <el-select
                v-model="form.projectIds"
                class="wd-500"
                multiple
                filterable
                placeholder="请选择"
              >
                <el-option
                  v-for="item in options"
                  :key="item.id"
                  :label="item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item class="mg-t-40">
              <el-button
                type="primary"
                size="medium"
                :disabled="!checkPermission('BusinessPoolEdit')"
                @click="onSubmit"
                >提交</el-button
              >
              <el-button size="medium" @click="goBack">取消</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import { getPoolDetail, getPoolProjects, updatePool } from "@/api/group/index";

export default {
  data() {
    return {
      form: {
        id: "",
        name: "",
        remark: "",
        businessPoolType: [],
        projectIds: []
      },
      options: [],
      rules: {
        name: [{ required: true, message: "请输入业务池名称", trigger: "foucus" }],
        businessPoolType: [{ required: true, message: "请选择对应业务", trigger: "foucus" }]
      }
    };
  },
  computed: {
    ...mapGetters(["groupId"])
  },
  mounted() {
    const { poolId, from } = this.$route.query;
    const groupId = this.groupId;
    this.form.id = poolId;
    this.groupId = groupId;
    this.fromWhere = from;
    this.getPoolDetail();
  },
  methods: {
    // 获取业务池详情
    getPoolDetail() {
      const { id } = this.form;
      getPoolDetail({ id }).then(async (result = {}) => {
        result = result || {};
        let { businessType, name, remark, projects = [], groupId, groupName } = result.data || {},
          businessPoolType = [1, 2],
          projectIds = projects.map(item => {
            return item.id;
          });
        if (businessType != 3) {
          businessPoolType = [businessType];
        }
        const res = (await this.getPoolProjects(businessPoolType)) || {};
        this.options = res.data;

        this.form = {
          ...this.form,
          name,
          remark,
          businessPoolType,
          projectIds,
          groupId,
          groupName
        };
      });
    },
    // 获取业务池可选择的项目
    async getPoolProjects(res) {
      let { id: businessPoolId } = this.form,
        { groupId } = this,
        businessPoolType = res.length == 2 ? 3 : res[0];
      businessPoolType = businessPoolType || "";
      const data = { businessPoolId, groupId, businessPoolType },
        result = await getPoolProjects(data);
      return result;
    },
    // 对应业务切换
    async typeHandle(arr) {
      if (!arr.length) {
        return;
      }
      const res = await this.getPoolProjects(arr);
      this.options = res.data;
    },
    // 修改业务池信息
    onSubmit() {
      const { businessPoolType: type } = this.form,
        businessPoolType = type.length == 2 ? 3 : type[0];
      const data = { ...this.form, businessPoolType };
      this.$refs.form.validate(valid => {
        if (!valid) {
          return false;
        }
        updatePool(data).then(res => {
          const { bizCode, msg } = res;
          if (bizCode == 1) {
            this.$message({
              message: "提交成功",
              type: "success",
              duration: 2000,
              onClose: () => {
                this.goBack();
              }
            });
          } else {
            this.$message({
              message: msg,
              type: "warning"
            });
          }
        });
      });
    },
    goBack() {
      const groupId = this.groupId,
        fromWhere = this.fromWhere;
      const keytime = this.$route.query.keytime;

      if (fromWhere == 2) {
        this.$router.push({
          name: "listPool",
          query: { keytime }
        });
        return;
      }
      this.$router.push({
        name: "detailGroup",
        query: { groupId, activeName: "infotwo" }
      });
    }
  }
};
</script>
<style scoped lang="scss">
.radio-tip {
  font-size: 14px;
  color: #ddd;
}
::v-deep.businesstype-item {
  .el-form-item__content {
    .el-form-item__error {
      margin-top: -10px;
    }
  }
}
</style>
