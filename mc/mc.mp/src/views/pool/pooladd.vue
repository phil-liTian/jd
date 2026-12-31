<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="form" :model="form" :rules="rules" label-width="170px">
            <el-form-item label="业务池名称" prop="name">
              <el-input
                v-model.trim="form.name"
                placeholder="请输入业务池名称"
                class="wd-500 mg-b-5"
                maxlength="20"
                clearable
              ></el-input>
            </el-form-item>
            <el-form-item label="所属集团" prop="groupId">
              <el-select
                v-model="form.groupId"
                class="wd-500"
                clearable
                filterable
                @change="bussinessTypeHandle"
              >
                <el-option
                  v-for="item in groupList"
                  :key="item.id"
                  :value="item.id"
                  value-key="id"
                  :label="item.name"
                ></el-option>
              </el-select>
            </el-form-item>
            <el-form-item>
              没有对应的集团？
              <el-link type="primary" @click="createGroup">去创建一个</el-link>
            </el-form-item>
            <el-form-item label="对应业务" prop="businessType" class="businesstype-item">
              <el-checkbox-group v-model="businessPool" @change="typeHandle">
                <el-checkbox :label="1" :disabled="isDisabl">会员</el-checkbox>
                <el-checkbox :label="2" :disabled="isDisabl">积分</el-checkbox>
              </el-checkbox-group>
            </el-form-item>
            <el-form-item label="备注说明" prop="remark">
              <el-input
                type="textarea"
                v-model.trim="form.remark"
                placeholder="请输入备注"
                maxlength="150"
                rows="5"
                class="wd-500"
              ></el-input>
            </el-form-item>
            <el-form-item class="mg-t-40">
              <el-button
                v-if="checkPermission('BusinessPoolAdd')"
                type="primary"
                @click="onSubmit"
                size="medium"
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
import { getGroupBriList } from "@/api/group/groupapi";
import { getMallBriList } from "@/api/mall/mallapi";
import { addPool } from "@/api/pool/poolapi";

export default {
  data() {
    return {
      form: {
        groupId: "",
        name: "",
        remark: "",
        businessType: ""
      },
      businessPool: [],
      groupList: [],
      isDisabl: false,
      rules: {
        name: [{ required: true, message: "请输入业务池名称", trigger: "foucus" }],
        businessType: [{ required: true, message: "请选择对应业务", trigger: "foucus" }],
        groupId: [
          {
            required: true,
            message: "请选择所属集团",
            trigger: "foucus"
          }
        ]
      }
    };
  },
  mounted() {
    this.getGroupBriList();
  },
  methods: {
    //获取集团列表
    getGroupBriList() {
      getGroupBriList({}).then(result => {
        this.groupList = result.d.data || [];
      });
    },
    //去创建集团
    createGroup() {
      this.$router.push({
        name: "groupAdd"
      });
    },
    bussinessTypeHandle(id) {
      if (id) {
        let { groupList } = this;
        let { groupBonusType, crmType } = groupList.find(item => item.id == id);
        if (groupBonusType == 2 && (crmType == 6 || crmType == 5)) {
          this.isDisabl = false;
          this.businessPool = [];
          this.form.businessType = "";
        } else {
          this.isDisabl = true;
          this.businessPool = [1, 2];
          this.form.businessType = 3;
        }
      } else {
        this.isDisabl = false;
        this.businessPool = [];
        this.form.businessType = "";
      }
    },
    //对应业务切换
    typeHandle(arr) {
      let businessType = arr.length == 2 ? 3 : arr[0];
      this.form.businessType = businessType;
    },
    //添加业务池信息
    onSubmit() {
      let data = this.form;
      this.$refs.form.validate(valid => {
        if (!valid) {
          return false;
        }
        addPool(data).then(res => {
          let { bizCode, msg } = res.d;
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
      this.$router.back();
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
