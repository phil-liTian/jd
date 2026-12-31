<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :ResetFun="resetFun" :SearchFun="getBindCarList">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="车牌号" prop="PlateNo">
                  <el-input placeholder="车牌号" v-model="searchData.PlateNo" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="手机号" prop="Mobile">
                  <el-input placeholder="手机号" v-model="searchData.Mobile" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="会员卡号" prop="CardNo">
                  <el-input placeholder="会员卡号" v-model="searchData.CardNo" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8" v-if="isGroup">
                <el-form-item label="绑定商场">
                  <el-select v-model="searchData.MallID" placeholder="绑定状态" style="width:100%" clearable>
                    <el-option v-for="item in mallList" :key="item.MallID" :label="item.MallName" :value="item.MallID">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="绑定时间">
                  <custom-date-time ref="showTimeStr" v-model="searchData" beginKey="TimeStart"
                    endKey="TimeEnd"></custom-date-time>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="绑定状态">
                  <el-select v-model="searchData.IsBind" placeholder="绑定状态" style="width:100%" clearable>
                    <el-option label="正常" value="true"> </el-option>
                    <el-option label="已解绑" value="false"> </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="gotoSetting()" type="primary" v-if="isGroup">车牌绑定配置</el-button>
          <el-button plain size="small" @click="bindCar()" type="primary"
            v-if="!isGroup && checkPermission('xinghe_bindcar_add')">添加车牌</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="MallName" label="绑定商场" v-if="isGroup"></el-table-column>
          <el-table-column prop="PlateNo" label="车牌号"></el-table-column>
          <el-table-column prop="Mobile" label="手机号"></el-table-column>
          <el-table-column prop="UserId" label="用户UID"></el-table-column>
          <el-table-column prop="UserName" label="姓名"></el-table-column>
          <el-table-column prop="BindTime" label="绑定时间"></el-table-column>
          <el-table-column label="绑定状态">
            <template slot-scope="{ row }">
              {{ row.IsBind ? "正常" : "已解绑" }}
            </template>
          </el-table-column>
          <el-table-column label="绑定方式" prop="SourceName"></el-table-column>
          <el-table-column label="绑定操作人" prop="BindOperator"></el-table-column>
          <el-table-column prop="UnBindTime" label="解绑时间"></el-table-column>
          <el-table-column prop="UnBindTypeName" label="解绑方式"></el-table-column>
          <el-table-column prop="UnBindOperator" label="解绑操作人"></el-table-column>
          <el-table-column prop="UnBindRemarks" label="备注"></el-table-column>
          <el-table-column label="操作">
            <template slot-scope="{ row }">
              <template v-if="row.IsBind">
                <el-button type="text" size="small" @click="unBindCarRow(row)">解绑</el-button>
              </template>
              <template v-else>
                无
              </template>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>
    <el-dialog :visible.sync="unbindCarFormVisible" title="车牌绑定确认" width="30%" v-if="unbindCarFormVisible">
      <el-form :model="unbindCarForm" label-position="right" label-width="180px" ref="unbindCarForm">
        <el-form-item label-width="0px">
          将把{{ unbindCarForm.PlateNo }}从当前用户解绑，请确认
        </el-form-item>
        <el-form-item label="" label-width="0px">
          后台解绑原因备注：
        </el-form-item>
        <el-form-item label-width="0px" prop="UnBindRemarks">
          <el-input type="textarea" :rows="5" placeholder="请输入后台解绑原因，便于记录及追述" v-model="unbindCarForm.UnBindRemarks">
          </el-input>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="doUnBindcar()">确认</el-button>
          <el-button @click="unbindCarFormVisible = false">取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>

    <el-dialog :visible.sync="bindCarFormVisible" title="添加车牌" width="30%" v-if="bindCarFormVisible">
      <el-form :model="bindCarForm" label-position="right" label-width="180px" ref="bindCarForm">
        <el-form-item label="手机号" prop="Mobile" label-width="100px"
          :rules="[{ required: true, message: '请输入手机号', trigger: 'blur' }]">
          <el-input v-model="bindCarForm.Mobile" placeholder="请输入手机号"></el-input>
        </el-form-item>
        <el-form-item label="车牌号" prop="PlateNo" label-width="100px"
          :rules="[{ required: true, message: '请输入车牌号', trigger: 'blur' }]">
          <el-input v-model="bindCarForm.PlateNo" placeholder="请输入车牌号"></el-input>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="doBindcar()">确认</el-button>
          <el-button @click="bindCarFormVisible = false">取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import { mapGetters } from "vuex";
import { getBindCarList, unBindCar, bindCar } from "@/api/xinghe-api";
import { getGroupMallList } from "@/api/common";
import moment from "moment";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      statusTypes: [
        {
          value: 0,
          label: "冻结"
        },
        {
          value: 1,
          label: "正常"
        }
      ],
      searchData: {
        IsBind: "true",
        PlateNo: null,
        Mobile: null,
        CardNo: null,
        TimeStart: null,
        TimeEnd: null
      },
      unbindCarFormVisible: false,
      unbindCarForm: {},
      isGroup: false,
      bindCarFormVisible: false,
      bindCarForm: {},
      mallList: []
    };
  },
  computed: {
    ...mapGetters(["mallId", "mgroupID"])
  },
  mounted() { },
  created() {
    if (this.$route.path.includes("group")) {
      this.searchData.GroupId = this.$route.query.mgroupID;
      this.isGroup = true;
    } else {
      this.searchData.MallID = this.mallId;
    }
    this.searchData.TimeStart = moment(new Date())
      .subtract(1, "month")
      .format("YYYY-MM-DD 00:00:00")
    this.searchData.TimeEnd = moment(new Date())
      .add(1, "day")
      .format("YYYY-MM-DD 00:00:00")
    if (this.isGroup) {
      getGroupMallList({ GroupID: this.searchData.GroupId }).then(res => {
        console.log(res);
        this.mallList = res.d.data ?? [];
      });
    }
  },
  methods: {
    bindCar() {
      this.bindCarFormVisible = true;
      this.bindCarForm = _.cloneDeep({
        Mobile: "",
        PlateNo: "",
        CarInputType: 0,
        MallID: this.mallId
      });
    },
    doBindcar() {
      this.$refs.bindCarForm.validate(valid => {
        if (valid) {
          console.log(this.bindCarForm, "this.bindCarForm");
          bindCar({ ...this.bindCarForm }).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message({
                  message: "保存成功",
                  type: "success",
                  onClose: () => {
                    this.bindCarFormVisible = false;
                    this.$refs.customTab.getList();
                  }
                });
              } else {
                //this.$message.error(res.d.msg);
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
    getBindCarList: getBindCarList,
    resetFun() {
      this.searchData = {
        PlateNo: null,
        Mobile: null,
        CardNo: null,
        IsBind: "true",
        TimeStart: moment(new Date())
      .subtract(1, "month")
      .format("YYYY-MM-DD 00:00:00"),
        TimeEnd : moment(new Date())
      .add(1, "day")
      .format("YYYY-MM-DD 00:00:00")
      };
    },
    doUnBindcar() {
      unBindCar({ ...this.unbindCarForm }).then(response => {
        if (response.m == 1) {
          if (response.d.bizCode == 1) {
            this.$message({
              message: "操作成功",
              type: "success",
              onClose: () => {
                this.unbindCarFormVisible = false;
                this.$refs.customTab.getList();
              }
            });
          } else {
            this.$message.error(response.d.msg);
          }
        } else {
          this.$message.error(response.e);
        }
      });
    },
    unBindCarRow(row) {
      this.unbindCarFormVisible = true;
      this.unbindCarForm = {
        ...row,
        UnBindRemarks: ""
      };
    },
    gotoSetting() {
      if (this.$route.path.includes("group")) {
        this.$router.push(`setting?mgroupID=${this.$route.query.mgroupID}`);
      } else {
        this.$router.push(`setting?mallid=${this.mallId}`);
      }
    }
  }
};
</script>
<style lang="scss" scoped></style>
