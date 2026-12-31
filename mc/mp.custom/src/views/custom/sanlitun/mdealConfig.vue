<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <customTable ref="customTab" v-model="searchData" :SearchFun="searchList">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="勋章">
                  <el-select
                    v-model="searchData.medalId"
                    filterable
                    clearable
                    placeholder="请选择勋章"
                  >
                    <el-option
                      v-for="item in StandardMedal"
                      :key="item.id"
                      :value="item.id"
                      :label="item.name"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="勋章英文名">
                  <el-input
                    v-model="searchData.name_en"
                    filterable
                    clearable
                    autocomplete="off"
                    placeholder="请输入勋章英文名"
                  ></el-input>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="edit()" type="primary">新增</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="id" width="100" label="ID"></el-table-column>
          <el-table-column prop="StandardMedalId" label="关联勋章">
            <template slot-scope="{ row }">
              <span>
                {{ StandardMedalName(row.medalId) }}
              </span>
            </template>
          </el-table-column>
          <el-table-column prop="name_en" label="英文名称"></el-table-column>
          <el-table-column prop="icon" label="跑马灯效果">
            <template slot-scope="{ row }">
              <span class="img144">
                <el-image width="180" height="60" :src="formatImgUrl(row.icon)"> </el-image>
              </span>
            </template>
          </el-table-column>
          <el-table-column prop="gifUrl" label="点亮动效图">
            <template slot-scope="{ row }">
              <span class="img144">
                <el-image width="144" height="144" :src="formatImgUrl(row.gifUrl)"> </el-image>
              </span>
            </template>
          </el-table-column>
          <el-table-column prop="gifUrl" label="动态徽章">
            <template slot-scope="{ row }">
              <span class="img144">
                <el-image width="144" height="144" :src="formatImgUrl(row.dynamicBadge)">
                </el-image>
              </span>
            </template>
          </el-table-column>
          <el-table-column prop="color" label="徽章主色调">
            <template slot-scope="{ row }">
              <span>
                <el-color-picker :disabled="true" v-model="row.color"> </el-color-picker>
              </span>
            </template>
          </el-table-column>
          <el-table-column prop="imsPlanId" label="营销活动id"></el-table-column>

          <el-table-column prop="applyTimeStr" width="280" label="最后修改人/修改时间">
            <template slot-scope="{ row }">
              <span> 【{{ row.updator }}】{{ row.updateTime }} </span>
            </template>
          </el-table-column>
          <el-table-column prop="applyTimeStr" label="操作">
            <template slot-scope="{ row }">
              <el-button @click="edit(row)" type="text" size="small">编辑</el-button>
              <el-button @click="del(row.id)" type="text" size="small">删除</el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
      <el-dialog title="编辑勋章配置" :visible.sync="showEdit">
        <el-form label-position="right" label-width="130px" :model="formData">
          <el-form-item label="关联勋章">
            <el-select
              v-model="formData.medalId"
              filterable
              clearable
              placeholder="请选择勋章"
              style="width: 30%"
            >
              <el-option
                :disabled="validateMedalid(item.id)"
                v-for="item in StandardMedal"
                :key="item.id"
                :value="item.id"
                :label="item.name"
              ></el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="勋章英文名">
            <el-input
              v-model="formData.name_en"
              autocomplete="off"
              placeholder="请输入勋章英文名"
              style="width: 30%"
            ></el-input>
          </el-form-item>

          <el-form-item label="跑马灯" prop="icon">
            <customUpload
              :height="60"
              :Iconfontsize="48"
              checkTip="请上传高度为60px的图片"
              :ShowSty="{
                width: 180,
                height: 60
              }"
              fKey="icon"
              v-model="formData"
            ></customUpload>
          </el-form-item>

          <el-form-item label="点亮动效图" prop="gifUrl">
            <customUpload
              :height="750"
              :width="750"
              :Iconfontsize="48"
              :ShowSty="{
                width: 80,
                height: 80
              }"
              type="gif"
              fKey="gifUrl"
              v-model="formData"
            ></customUpload>
          </el-form-item>
          <el-form-item label="动态徽章" prop="dynamicBadge">
            <customUpload
              :height="750"
              :width="750"
              :Iconfontsize="48"
              :ShowSty="{
                width: 80,
                height: 80
              }"
              fKey="dynamicBadge"
              v-model="formData"
            ></customUpload>
          </el-form-item>
          <el-form-item label="未点亮徽章" prop="greyMedalImg">
            <customUpload
              :height="750"
              :width="750"
              :Iconfontsize="48"
              :ShowSty="{
                width: 80,
                height: 80
              }"
              fKey="greyMedalImg"
              v-model="formData"
            ></customUpload>
          </el-form-item>
          

          <el-form-item label="徽章主色调" prop="color">
            <el-color-picker
              v-model="formData.color"
              color-format="hex"
              show-alpha
              :predefine="predefineColors"
            >
            </el-color-picker>
          </el-form-item>
          <el-form-item label="Ims营销活动Id" prop="color">
            <el-input-number
              style="width: 30%"
              :controls="false"
              placeholder="请输入Ims营销活动Id"
              v-model="formData.imsPlanId"
              :min="1"
            ></el-input-number>
          </el-form-item>
          <el-form-item label="奖励" prop="rewardList">
            <el-link @click="addreward" type="primary">新增</el-link>
            <el-table :data="formData.rewardList" style="width: 100%">
              <el-table-column prop="buttonName" label="按钮名称" width="180">
                <template slot-scope="scope">
                  <el-input v-model="scope.row.buttonName"></el-input>
                </template>
              </el-table-column>
              <el-table-column prop="rewardName" label="奖励名称" width="180">
                <template slot-scope="scope">
                  <el-input v-model="scope.row.rewardName"></el-input>
                </template>
              </el-table-column>
              <el-table-column prop="url" label="Url">
                <template slot-scope="scope">
                  <el-input v-model="scope.row.url"></el-input>
                </template>
              </el-table-column>
              <el-table-column prop="rewardExplain" label="奖励说明">
                <template slot-scope="scope">
                  <el-input v-model="scope.row.rewardExplain"></el-input>
                </template>
              </el-table-column>
              <el-table-column label="操作">
                <template slot-scope="scope">
                  <el-button @click="delreward(scope.index)" type="text" size="small"
                    >删除</el-button
                  >
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>
        </el-form>

        <div slot="footer" class="dialog-footer">
          <el-button @click="showEdit = false">取 消</el-button>
          <el-button type="primary" @click="SaveMedal">确 定</el-button>
        </div>
      </el-dialog>
    </div>
  </div>
</template>
<script>
import customTable from "@/components/customTableV2";
import customUpload from "@/components/customUpload";
import { formatImgUrl } from "@/utils";

import { mapGetters } from "vuex";
import { medalConfigList, delmedalConfig, savemedalConfig, allMedalIds } from "@/api/sanlitun-api";
import { getMedalList } from "@/api/medal-api";

export default {
  components: {
    customTable,
    customUpload
    // customDateTime
  },
  data() {
    return {
      StandardMedal: [],
      formData: {
        color: null,
        gifUrl: null,
        icon: null,
        id: null,
        medalId: null,
        name_en: null,
        dynamicBadge: null,
        imsPlanId: null,
        rewardList: [],
          greyMedalImg:null
      },
      searchData: {
        medalId: null,
        name_en: null
      },
      showEdit: false,
      predefineColors: [
        "#ff4500",
        "#ff8c00",
        "#ffd700",
        "#90ee90",
        "#00ced1",
        "#1e90ff",
        "#c71585",
        "rgba(255, 69, 0, 0.68)",
        "rgb(255, 120, 0)",
        "hsv(51, 100, 98)",
        "hsva(120, 40, 94, 0.5)",
        "hsl(181, 100%, 37%)",
        "hsla(209, 100%, 56%, 0.73)",
        "#c7158577"
      ],
      configMedals: []
    };
  },
  computed: {
    ...mapGetters(["mallid"])
  },
  mounted() {
    this.allMedalIds();
    getMedalList({}, data => {
      data.params.mallID = data.params.MallID;
    }).then(res => {
      this.StandardMedal = res.d;
    });
  },
  methods: {
    searchList: medalConfigList,
    edit(row) {
      if (row) {
        this.formData = row;
      } else {
        this.formData = {
          color: null,
          gifUrl: null,
          icon: null,
          id: null,
          medalId: null,
          name_en: null,
          dynamicBadge: null,
          imsPlanId: null,
          rewardList: [],
          greyMedalImg:null
        };
      }
      if (!this.formData.rewardList) {
        this.formData.rewardList = [];
      }
      this.showEdit = true;
    },
    addreward() {
      this.formData.rewardList.push({
        buttonName: "",
        rewardName: "",
        url: "",
        rewardExplain: ""
      });
    },
    delreward(index) {
      this.formData.rewardList.splice(index, 1);
    },
    del(id) {
      this.$confirm("是否删除配置?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          delmedalConfig({ id: id }).then(res => {
            if (res.d.data) {
              this.$refs.customTab.getList();
              this.allMedalIds();
              this.$message({
                type: "success",
                message: "删除成功!"
              });
            } else {
              this.$message.error(res.e);
            }
          });
        })
        .catch(() => {
          this.$message({
            type: "info",
            message: "已取消删除"
          });
        });
    },
    SaveMedal() {
      savemedalConfig(this.formData).then(res => {
        if (res.d.data) {
          this.showEdit = false;
          this.$refs.customTab.getList();
          this.allMedalIds();
          this.$message({
            message: "保存成功",
            type: "success"
          });
        }
      });
    },
    StandardMedalName(id) {
      let temp = this.StandardMedal.filter(x => x.id == id);
      if (temp.length > 0) {
        return `${id},${temp[0].name}`;
      }
      return "";
    },
    formatImgUrl: formatImgUrl,
    allMedalIds() {
      allMedalIds({}).then(res => {
        this.configMedals = res.d.data;
      });
    },
    validateMedalid(medalid) {
      for (var item in this.configMedals) {
        if (this.configMedals[item] == medalid) {
          return true;
        }
      }
      return false;
    }
  }
};
</script>
<style lang="scss" scoped>
.img144 {
  .el-image {
    width: 80px;
    height: 80px;
  }
}
</style>
