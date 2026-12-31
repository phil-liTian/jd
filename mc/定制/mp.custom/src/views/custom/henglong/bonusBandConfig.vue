<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1 style="font-size: 18px">{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-search-box">
        <el-form ref="form" :model="form" label-width="120px" :rules="rules">
          <div class="portlet-title">配置管理</div>

          <el-form-item label="搜索积分区间值：" label-width="170px" prop="searchBandList">
            <el-button type="primary" @click="addBonusBand" icon="el-icon-plus" size="small"
              >增加积分区间</el-button
            >
            <el-table :data="form.searchBandList" style="width: 90%" empty-text="暂未配置参数">
              <el-table-column label="积分区间描述">
                <template slot-scope="{ row, $index }">
                  <el-form-item
                    :prop="'searchBandList[' + $index + '].describe'"
                    :rules="{ required: true, message: '请输入积分区间描述', trigger: 'blur' }"
                    style="height: 32px; width: 320px"
                  >
                    <el-input
                      v-model="row.describe"
                      placeholder="请输入积分区间描述"
                      style="width: 250px"
                      type="text"
                    ></el-input>
                  </el-form-item>
                </template>
              </el-table-column>

              <el-table-column label="最小积分值" width="180">
                <template slot-scope="{ row, $index }">
                  <el-form-item
                    :prop="'searchBandList[' + $index + '].minBonus'"
                    :rules="{ required: true, message: '请输入最小兑换积分', trigger: 'blur' }"
                    style="height: 32px; width: 180px"
                  >
                    <el-input
                      v-model="row.minBonus"
                      placeholder="请输入最小积分值"
                      style="width: 150px"
                      type="number"
                    ></el-input>
                  </el-form-item>
                </template>
              </el-table-column>
              <el-table-column label="最大积分值" width="180">
                <template slot-scope="{ row, $index }">
                  <el-form-item
                    :prop="'searchBandList[' + $index + '].maxBonus'"
                    :rules="{ required: true, message: '请输入最大积分值', trigger: 'blur' }"
                    style="height: 32px"
                  >
                    <el-input
                      v-model="row.maxBonus"
                      placeholder="请输入最大积分值"
                      style="width: 150px"
                      type="number"
                    ></el-input>
                  </el-form-item>
                </template>
              </el-table-column>
              <el-table-column
                prop="operation"
                label="操作"
                width="180"
                fixed="right"
                align="center"
              >
                <template slot-scope="{ $index }">
                  <el-button type="text" size="small" @click="delBonusBand($index)">删除</el-button>
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>
        </el-form>

        <el-divider></el-divider>
        <div class="top20">
          <el-button type="primary" @click="saveConfig()" size="medium" class="wd-80">保 存</el-button>
          <el-button @click="$router.go(-1)" size="medium" class="wd-80">取消</el-button>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import QuillEditor from "@/components/QuillEditor";
import { mapGetters } from "vuex";
import { GetBonusConfigByMallID, UpdateBonusBandConfig } from "@/api/henglong-api";

export default {
  components: {
    QuillEditor
  },
  data() {
    return {
      rules: {},
      form: {
        MallID: 0,
        searchBandList: []
      },
      options: []
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getConfig();
  },
  methods: {
    addBonusBand() {
      this.form.searchBandList.push({ describe: "", minBonus: "", maxBonus: "" });
    },
    delBonusBand(index) {
      this.form.searchBandList.splice(index, 1);
    },
    checkArrayObjectValueRepeat(dataArr, key, keyCN, checkVoid = false) {
      let arr = [];
      let check = "";
      dataArr.some(item => {
        if (item[key] != -1 && arr.includes(item[key]))
          return (check = `${keyCN}${item[key]}不能重复`);
        arr.push(item[key]);
        return false;
      });
      return check;
    },
    saveConfig() {
      this.$refs.form.validate(valid => {
        if (valid) {
          debugger;
          UpdateBonusBandConfig(this.form).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message.success("保存成功");
                this.getConfig();
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        } else {
          return false;
        }
      });
    },
    getConfig() {
      GetBonusConfigByMallID({}).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.form.searchBandList =
              res.d.data.searchBandList != null ? res.d.data.searchBandList : [];
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.e);
        }
      });
    }
  },
  created() {
    // this.getConfig()
  }
};
</script>

<style scoped>
.mg-search-box {
  margin-left: 60px;
  width: 67%;
}

.status {
  font-size: 28px;
  position: relative;
  top: 5px;
}

.status2 {
  color: rgb(255, 0, 0);
}

.status1 {
  color: rgb(132, 135, 138);
}

.status1 {
  color: #00fb00;
}

.statusfalse {
  color: red;
}

.top20 {
  margin-top: 20px;
  margin-left: 170px;
  margin-bottom: 20px;
}

.portlet-title {
  margin-bottom: 10px;
  padding: 0 10px;
  background: #eee;
  color: #666;
  font-size: 16px;
  line-height: 40px;
}
</style>