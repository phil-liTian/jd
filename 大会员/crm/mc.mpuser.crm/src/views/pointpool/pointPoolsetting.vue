<template>
  <el-form
    class="data-form"
    label-width="170px"
    ref="form"
    :model="form"
    :disabled="formDisabled"
    :rules="rules"
  >
    <el-row>
      <el-col :span="8">
        <el-form-item label="积分池id">{{form.id}}</el-form-item>
        <el-form-item label="积分池名称">{{form.name}}</el-form-item>
      </el-col>
    </el-row>
    <el-row style="margin-top: 20px">
      <el-col :span="24">
        <div class="title">
          <strong>积分池包含项目</strong>
        </div>
      </el-col>
    </el-row>
    <el-row>
      <el-col :span="24">
        <div class="text-area-box">
          <el-tag
            type="info"
            size="medium"
            v-for="(item, index) in form.projects"
            :key="index"
          >{{ item.name }}</el-tag>
        </div>
        <p>共{{ form.projects.length }}个项目</p>
      </el-col>
    </el-row>
  </el-form>
</template>

<script>
import { mapGetters } from "vuex";
import { getBonusPoolDetail } from "@/api/pointpool/index";
export default {
  name: "pointValidity",
  props: {
    formDisabled: {
      type: Boolean,
      default: false,
    },
  },
  data() {
    return {
      form: {
        projects: [],
      },
      rules: {},
    };
  },
  computed: {
    ...mapGetters(["groupId", "projectId"]),
  },
  created() {},
  mounted() {
    this.getBonusPoolDetailAsync();
  },
  methods: {
    async getBonusPoolDetailAsync() {
      let res = await getBonusPoolDetail({
        groupId: this.groupId,
        projectId: this.projectId,
        bonusPoolId: this.$route.query.bonusPoolId,
      });
      if (res.bizCode === 1) {
        this.form = res.data ?? {};
      } else {
        this.$message.error(res.msg);
      }
    },
  },
};
</script>

<style lang="scss" scoped>
.data-form {
  .title {
    margin: 20px 0 20px 0;
    font-family: PingFangSC-Medium;
    font-size: 16px;
    color: #303133;
    line-height: 18px;
  }
  .text-area-box {
    border: 1px solid #dcdfe6;
    border-radius: 4px;
    padding: 5px;
    margin-bottom: 10px;
    span {
      margin-right: 10px;
    }
  }
  .el-form-item--small.el-form-item {
    margin-bottom: 0px;
  }
}
</style>
