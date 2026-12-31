<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="form" :model="form" :rules="rules" label-width="170px">
            <div class="title secondlevel-title mg-b-10">
              <strong>业务池基础信息</strong>
            </div>
            <el-form-item label="业务池ID">{{ form.id }}</el-form-item>
            <el-form-item label="所属集团">{{ form.groupName }}({{ form.groupId }})</el-form-item>
            <el-form-item label="业务池名称" prop="name">
              <el-input
                v-model.trim="form.name"
                placeholder="请输入业务池名称"
                class="wd-500 mg-b-5"
                maxlength="20"
                clearable
              />
            </el-form-item>
            <el-form-item label="对应业务" prop="businessType" class="businesstype-item">
              <el-checkbox-group v-model="form.businessType" @change="typeHandle">
                <el-checkbox :label="1" disabled>会员</el-checkbox>
                <el-checkbox :label="2" disabled>积分</el-checkbox>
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
            <el-form-item label="业务池包含项目" prop="idList">
              <el-select
                v-model="form.idList"
                class="wd-500"
                multiple
                filterable
                placeholder="请选择"
              >
                <el-option
                  v-for="item in projects"
                  :key="item.id"
                  :label="item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item class="mg-t-40">
              <el-button v-if="checkPermission('BusinessPoolEdit')" type="primary" size="medium" @click="onSubmit">提交</el-button>
              <el-button size="medium" @click="goBack">取消</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import { getPool, updatePool } from "@/api/pool/poolapi";
import { getGroupInfo } from "@/api/group/groupapi";
import { getBriListByPoolUnSigned } from "@/api/mall/mallapi";

export default {
  data() {
    return {
      form: {
        id: "",
        name: "",
        remark: "",
        businessType: [],
        idList: []
      },
      projects: [],
      rules: {
        name: [{ required: true, message: "请输入业务池名称", trigger: "foucus" }],
        businessType: [{ required: true, message: "请选择对应业务", trigger: "foucus" }]
      }
    };
  },
  mounted() {
    const { poolId, groupId, from } = this.$route.query;
    this.form.id = poolId;
    this.groupId = groupId;
    this.fromWhere = from;
    this.getPool();
    this.getGroupInfo();
  },
  methods: {
    // 获取业务池详情
    getPool() {
      const { id } = this.form;
      getPool({ id }).then(async (result = {}) => {
        result = result || {};
        let { businessType: type, name, remark, idList, groupId } = result.d.data || {},
          businessType = [1, 2];
        if (type != 3) {
          businessType = [type];
        }

        let { name: groupName } = (await this.getGroupInfo()) || {};

        const res = (await this.getBriListByPoolUnSigned(businessType)) || {};
        this.projects = res.d.data;

        this.form = {
          ...this.form,
          name,
          remark,
          businessType,
          idList,
          groupId,
          groupName
        };
      });
    },
    async getGroupInfo() {
      if (this.groupId > 0) {
        const res = await getGroupInfo({ groupId: this.groupId });
        if (res.m === 1) {
          return res.d.data;
        }
      }
    },
    // 获取业务池可选择的项目
    async getBriListByPoolUnSigned(res) {
      let { id: businessPoolId } = this.form,
        { groupId } = this,
        businessType = res.length == 2 ? 3 : res[0];
      businessType = businessType || "";
      const data = { businessPoolId, groupId, businessType },
        result = await getBriListByPoolUnSigned(data);

      return result;
    },
    // 对应业务切换
    async typeHandle(arr) {
      if (!arr.length) {
        return;
      }
      const res = await this.getBriListByPoolUnSigned(arr);
      this.projects = res.d.data;
    },
    // 修改业务池信息
    onSubmit() {
      let { businessType } = this.form;
      businessType = businessType.length == 2 ? 3 : businessType[0];
      const data = { ...this.form, businessType };
      this.$refs.form.validate(valid => {
        if (!valid) {
          return;
        }
        updatePool(data).then(res => {
          if (res.m == 1) {
            const { bizCode, msg } = res.d;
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
          }
        });
      });
    },
    goBack() {
      this.$router.back();

      // const groupId = this.groupId,
      //   fromWhere = this.fromWhere;
      // const keytime = this.$route.query.keytime;

      // if (fromWhere == 2) {
      //   this.$router.push({
      //     name: "ListPool",
      //     query: { keytime }
      //   });
      //   return;
      // }
      // this.$router.push({
      //   name: "detailGroup",
      //   query: { groupId, activeName: "infotwo" }
      // });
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
