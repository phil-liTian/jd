<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-edit-box wd-1000">
        <el-form ref="form" :model="form" :rules="rules" label-width="230px" size="large">
          <el-form-item label="角色名称" prop="roleName">
            <span>{{ form.roleName }}</span>
          </el-form-item>
          <el-form-item label="角色简介" prop="roleDesc">
            <span>{{ form.roleDesc }}</span>
          </el-form-item>
          <el-form-item label="授权接口">
            <div class="inner-box">
              <div class="inner-table-box">
                <div v-for="(item, index) in authorityList" :key="index" class="tab-main mg-b-20">
                  <div class="tab-head">
                    <strong>{{ item.name }}</strong>
                  </div>
                  <div class="tab-body">
                    <el-checkbox-group v-model="form.authIdList">
                      <el-checkbox
                        v-for="child in item.authorityDTOList"
                        :label="child.id"
                        :key="child.id"
                        disabled
                      >
                        {{ child.name }}[{{ child.apiName }}]
                      </el-checkbox>
                    </el-checkbox-group>
                  </div>
                </div>
              </div>
            </div>
          </el-form-item>
          <el-form-item>
            <el-button type="primary" @click="$router.go(-1)">返回</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script>
import { getOpenRoleDetail } from "@/api/openRole";
import { getAuthorityList } from "@/api/authority";
import Over from "@/components/Over";
export default {
  components: { Over },
  data() {
    return {
      form: {
        authIdList: []
      },
      rules: {},
      authorityList: []
    };
  },
  created() {},
  mounted() {
    this.getAuthorityList();
    this.getDetail();
  },
  methods: {
    async getAuthorityList() {
      let res = await getAuthorityList({});
      this.authorityList = res.d.data;
    },
    async getDetail() {
      var id = this.$route.query.id;
      if (id > 0) {
        let res = await getOpenRoleDetail({ id: id });
        this.form = res.d.data;
      }
    }
  }
};
</script>
<style lang="scss" scoped>
.mg-main {
  .title {
    line-height: 60px;
    padding: 0 20px;
    font-size: 18px;
  }
  .border-bot {
    border-bottom: 1px solid #ccc;
  }
  .inner-box {
    padding: 20px;
    font-size: 14px;
  }
  ::v-deep .el-dialog__header {
    border-bottom: 1px solid #eee;
  }
  ::v-deep .el-dialog__footer {
    border-top: 1px solid #eee;
  }
  .inner-table-box {
    .tab-main {
      border: 1px solid #dcdfe6;
      border-radius: 2px;
    }
    .tab-head {
      line-height: 40px;
      padding: 0 20px;
      background: #f5f7fa;
      border-bottom: 1px solid #dcdfe6;
      strong {
        margin-right: 10px;
      }
    }
    .tab-body {
      padding: 20px;
      .functionbtn {
        margin-left: 0px;
        margin-right: 10px;
      }
    }
  }
}
</style>