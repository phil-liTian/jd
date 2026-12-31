<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box wd-1000">
          <el-form ref="formData" :model="formData" :rules="rules" label-width="230px" size="large">
            <el-form-item label="升降级名称" prop="name">
              <el-input
                v-model="formData.name"
                placeholder="请输入升降级名称"
                maxlength="20"
                class="wd-500"
                show-word-limit
              ></el-input>
            </el-form-item>
            <el-form-item label="升降级关系">
              <div>
                <div
                  :style="
                    formData.medalLevelGroup.length > 1 ? 'margin-left:20px' : 'margin-left:0px'
                  "
                  class="medalselect"
                  v-for="(item, index) in formData.medalLevelGroup"
                  :key="index + Math.random()"
                >
                  <span class="mg-r-10">level{{ index + 1 }}</span>
                  <el-select
                    v-model="item.medalID"
                    placeholder="请选择勋章"
                    style="width: 280px"
                    filterable
                    @change="selectMedal()"
                  >
                    <el-option
                      v-for="medal in medalList"
                      :key="medal.id"
                      :label="'[' + medal.id + ']' + medal.name"
                      :value="medal.id"
                      :disabled="medal.disabled"
                    >
                    </el-option>
                  </el-select>
                  <a v-if="index == 0" class="addmedal" @click="addMedalLevelGroup()">+增加等级</a>
                  <a v-if="index > 0" class="addmedal" @click="removeMedalLevelGroup(index)">X</a>
                </div>
              </div>
            </el-form-item>
            <el-form-item label="支持勋章降级">
              <el-switch
                v-model="formData.degradeFlag"
                :active-value="true"
                :inactive-value="false"
              ></el-switch>
            </el-form-item>
            <el-form-item>
              <el-button type="primary" @click="submitForm('formData')">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import { getMedalLevelByID, saveMedalLevel, addMedalLevel } from "@/api/medalLevel";
import { getMedalDownListByType } from "@/api/medal";
export default {
  components: { Pagination },
  data() {
    return {
      medalList: [],
      formData: {
        name: "",
        medalLevelGroup: [{ key: 0 }, { key: 1 }]
      },
      rules: {
        name: [{ required: true, message: "请输入升降级名称", trigger: "change" }]
      }
    };
  },
  created() {},
  mounted() {
    this.getMedalDownListByType();
    this.getMedalLevelByID();
  },
  methods: {
    selectMedal() {
      this.medalList.forEach(item => {
        let selected = false;
        this.formData.medalLevelGroup.forEach(medal => {
          if (item.id == medal.medalID) {
            item.disabled = true;
            medal.medalName = item.name;
            medal.showEndTime = item.showEndTime;
            selected = true;
          }
        });
        if (!selected) {
          item.disabled = false;
        }
      });
    },
    // 查询升降级类型的勋章
    async getMedalDownListByType() {
      let res = await getMedalDownListByType({
        mallID: this.$route.query.mallID,
        type: 1,
        status: 1
      });
      if (res.m == 1) {
        this.medalList = res.d;
        this.formData.medalLevelGroup.forEach(n => {
          var medal = this.medalList.find(m => m.id == n.medalID);
          if (medal != null) {
            n.showEndTime = medal.showEndTime;
          }
        });
      }
    },
    async getMedalLevelByID() {
      var id = this.$route.query.id;
      if (id) {
        let res = await getMedalLevelByID({ id: id });
        if (res.m == 1) {
          let { d } = res;
          this.formData = { ...d };
          this.formData.medalLevelGroup.forEach(n => {
            var medal = this.medalList.find(m => m.id == n.medalID);
            if (medal != null) {
              n.showEndTime = medal.showEndTime;
            }
          });
        }
      }
    },
    addMedalLevelGroup() {
      if (this.formData.medalLevelGroup.length >= 5) {
        this.$message.error("最多配置五个勋章");
        return;
      }
      this.formData.medalLevelGroup.push({ key: this.formData.medalLevelGroup.length });
    },
    removeMedalLevelGroup(index) {
      if (this.formData.medalLevelGroup.length <= 2) {
        this.$message.error("最少配置两个勋章");
        return;
      }
      let temp = this.formData.medalLevelGroup[index];
      this.medalList.find(item => {
        if (item.id == temp.medalID) {
          item.disabled = false;
        }
      });
      this.formData.medalLevelGroup.splice(index, 1);
    },
    submitForm(formName) {
      this.$refs[formName].validate(valid => {
        if (valid) {
          this.save();
        } else {
          return false;
        }
      });
    },

    async save() {
      let canContinue = true;
      console.log(this.formData.medalLevelGroup);
      this.formData.medalLevelGroup.some(medalLevelGroup => {
        if (!medalLevelGroup.medalID) {
          this.$message.error("请选择勋章");
          canContinue = false;
          return true;
        }
        if (
          this.formData.medalLevelGroup.filter(n => n.showEndTime != medalLevelGroup.showEndTime)
            .length > 0
        ) {
          this.$message.error("保存失败！所选升降级勋章展示时间必须一致");
          canContinue = false;
          return true;
        }
      });

      if (!canContinue) {
        return;
      }

      let res;
      this.formData.mallID = this.$route.query.mallID;
      let id = this.$route.query.id;

      if (id > 0) {
        this.formData.id = id;
        res = await saveMedalLevel(this.formData);
      } else {
        res = await addMedalLevel(this.formData);
      }

      if (res.m == 1) {
        this.$message.success("保存成功");
        this.$router.push({
          name: "MedalLevelList",
          query: { mallID: this.$route.query.mallID }
        });
      }
    }
  }
};
</script>
<style lang="scss">
.condition {
  width: 30px;
  height: 100%;
  position: absolute;
  padding: 20px 0;
  box-sizing: border-box;
  top: 0;
  left: 5px;
}
.conditionin {
  width: 100%;
  height: 100%;
  border-top: 1px solid #ccc;
  border-left: 1px solid #ccc;
  border-bottom: 1px solid #ccc;
}
.conditionin span {
  width: 30px;
  height: 30px;
  display: inline-block;
  text-align: center;
  line-height: 30px;
  background: #efefef;
  border: 1px solid #ccc;
  position: absolute;
  top: 50%;
  left: -15px;
  margin-top: -15px;
  cursor: pointer;
}
.addmedal {
  margin-left: 20px;
  color: #169bd5;
  font-size: 13px;
}
.medalselect {
  margin-bottom: 15px;
  margin-left: 30px;
}
.medalselect:last-child {
  margin-bottom: 0px;
}
.editor-container {
  line-height: normal;
  .ql-editor {
    min-height: 200px;
  }
}
</style>