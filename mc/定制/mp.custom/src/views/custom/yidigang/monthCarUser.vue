<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData"  
      downloadUrl="/YiDiGangMp/qryMonthCarUserPageExport"
      :SearchFun="qryMonthCarUserPage">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="用户id">
                  <el-input placeholder="用户id" v-model="searchData.userId" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="会员手机号">
                  <el-input placeholder="会员手机号" v-model="searchData.phone" clearable></el-input>
                </el-form-item>
              </el-col>
              <!-- <el-col :span="8">
                <el-form-item label="姓名">
                  <el-input placeholder="姓名" v-model="searchData.name" clearable></el-input>
                </el-form-item>
              </el-col> -->
              <el-col :span="8">
                <el-form-item label="公司">
                  <el-input placeholder="公司" v-model="searchData.company" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="月租类型">
                  <el-select :style="{ width: '100%' }" v-model="searchData.userType" value-key="id" filterable clearable=""
                        reserve-keyword placeholder="月租类型"  style="width: 70%">
                        <el-option v-for="item in YDGUserTypes" :key="item.id" :label="item.typeName" :value="item.id">
                        </el-option>
                    </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="用户状态">
                  <el-select v-model="searchData.userStatus" clearable placeholder="用户状态" style="width:100%">
                    <el-option
                        v-for="item in options2"
                        :key="item.value"
                        :label="item.label"
                        :value="item.value"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="车牌号">
                  <el-input placeholder="车牌号" v-model="searchData.carNum" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="认证完成时间">
                  <custom-date-time
                      ref="custombeginEnd"
                      v-model="searchData"
                      beginKey="authTimeStart"
                      endKey="authTimeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="楼栋" prop="buildId">
                  <el-select v-model="searchData.buildId" placeholder="请输入关键词" filterable clearable style="width: 100%">
                    <el-option v-for="item in building" :key="item.buildId" :label="item.buildName" :value="item.buildId">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>
        <template #TableContent>
          <el-table-column prop="id" label="id"></el-table-column>
          <el-table-column prop="userId" label="用户id"></el-table-column>
          <el-table-column prop="tJD_userinfoId" label="购买用户id"></el-table-column>
          <el-table-column prop="tJD_cardId" label="卡id"></el-table-column>
          <el-table-column prop="phone" label="会员手机号"></el-table-column>
          <!-- <el-table-column prop="name" label="姓名"></el-table-column> -->
          <el-table-column prop="company" label="公司"></el-table-column>
          <el-table-column prop="userTypeStr" label="月租类型"></el-table-column>          
          <el-table-column prop="buildName" label="楼栋"></el-table-column>
          <el-table-column prop="authTimeStr" width="180" label="认证时间"></el-table-column>
          <el-table-column prop="userStatusStr" label="用户状态"></el-table-column>
          <el-table-column prop="carNumOne" label="车牌号1"></el-table-column>
          <el-table-column prop="carNumTwo" label="车牌号2" :min-width="90"></el-table-column>
          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="updateUser(row)" v-if="row.userStatusStr === '正常'">冻结
              </el-button>
<!--              <el-button type="text" size="small" @click="updateUser(row)" v-if="row.userStatusStr === '冻结'">解冻
              </el-button>-->
                <el-button type="text" size="small" @click="qryUserBindCar(row)"
                         v-if="row.userStatusStr === '正常'
                         && !(row.carNumOne == '' && row.carNumTwo == '')
                         && !(row.carNumOne == null && row.carNumTwo == null)">解绑
              </el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>

      <el-dialog :visible.sync="dialogFormVisible" title="车辆解绑">
        <el-form :model="dialogForm">
          <el-form-item label="用户id：" :label-width="formLabelWidth">
            <el-input v-model="dialogForm.userId" autocomplete="off" readonly style="width: 80%"></el-input>
          </el-form-item>
          <!-- <el-form-item label="姓名：" :label-width="formLabelWidth">
            <el-input v-model="dialogForm.name" autocomplete="off" readonly style="width: 80%"></el-input>
          </el-form-item> -->
          <el-form-item label="公司：" :label-width="formLabelWidth">
            <el-input v-model="dialogForm.company" autocomplete="off" readonly style="width: 80%"></el-input>
          </el-form-item>
          <el-form-item label="车牌号：" :label-width="formLabelWidth">
            <el-select v-model="dialogForm.carNumStr" placeholder="请选择解绑车牌号" style="width: 80%" :multiple="true">
              <el-option
                  v-for="item in carNums"
                  :key="item.value"
                  :label="item.label"
                  :value="item.value"
              >
              </el-option>
            </el-select>
          </el-form-item>

          <el-form-item :label-width="formLabelWidth">
            <el-button type="primary" @click="updateUserBindCar()">确认</el-button>
            <el-button @click="dialogFormVisible = false">取消</el-button>
          </el-form-item>
        </el-form>
      </el-dialog>

    </div>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import {
  qryMonthCarUserPage,
  updateMonthCarUser,
  qryMonthCarUserDetial,
  getYDGUserTypes
} from "@/api/yidifangCompany";
import { BuildMap } from "./buildMap"

import {mapGetters} from "vuex";

export default {
  components: {
    customTable,
    customDateTime
  },
  mounted: function () {
    getYDGUserTypes(this.searchydguserType).then(res => {
      this.YDGUserTypes = res.d.data.data
    })
  },
  data() {
    return {
      dialogFormVisible: false,
      formLabelWidth: '120px',
      dialogForm: {
        id: null,
        userId: null,
        name: '',
        company: '',
        carNumStr: '',
        updateType: null,
        mallID: null,
      },
      searchData: {
        userId: "",
        phone: "",
        name: "",
        company: "",
        userType: null,
        authTimeStart: "",
        authTimeEnd: "",
        userStatus: null,
        carNum: "",
        buildId:null
      },
      updateData: {
        id: null,
        mallID: null,
        updateType: null
      },
      options2: [
        {
          value: '1',
          label: '正常',
        },
        {
          value: '2',
          label: '冻结',
        }
      ],
      carNums: [],
      searchydguserType: { pageIndex: 1, pageSize: 10, typeName: null, status: 1 },
      YDGUserTypes:[]
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    building: function () {
      return BuildMap
    }
  },
  methods: {
    updateUser(row) {
      var message = null;
      if (row.userStatus == 1) {
        this.updateData.updateType = 1;
        message = "冻结";
      } else {
        this.updateData.updateType = 2;
        message = "解冻";
      }
      this.$confirm("此操作将会" + message + "用户, 是否确认?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {
        this.updateData.mallID = this.mallId;
        this.updateData.id = row.id;
        updateMonthCarUser(this.updateData).then(res => {
          if (res.m == 1) {
            if (res.d.bizCode == 1) {
              this.$message.success("更新成功");
              this.$refs.customTab.getList();
            } else {
              this.$message.error(res.d.msg);
            }
          } else {
            this.$message.error(res.m);
          }
        })
      }).catch(() => {
      });
    },
    qryUserBindCar(row){
      this.updateData.mallID = this.mallId;
      this.updateData.id = row.id;
      qryMonthCarUserDetial(this.updateData).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.dialogFormVisible = true;
            this.dialogForm = res.d.data;
            this.carNums = res.d.data.carNums;
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      })
    },
    updateUserBindCar(){
      this.$confirm("此操作将会解绑用户车辆信息, 是否确认?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {
        this.dialogForm.updateType = 3;
        this.dialogForm.mallID = this.mallId;
        updateMonthCarUser(this.dialogForm).then(res => {
          if (res.m == 1) {
            if (res.d.bizCode == 1) {
              this.$message.success("更新成功");
              this.dialogFormVisible = false;
              this.$refs.customTab.getList();
            } else {
              this.$message.error(res.d.msg);
            }
          } else {
            this.$message.error(res.m);
          }
        })
      }).catch(() => {
      });
    },
    qryMonthCarUserPage: qryMonthCarUserPage
  }
};
</script>
<style scoped>
</style>
