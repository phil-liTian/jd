<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1 style="font-size:18px">{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-search-box">
        <el-form ref="form" :model="form" label-width="120px" :rules="rules">
          <div class="portlet-title">配置管理</div>
          <el-form-item label="是否开启上传消费明细" label-width="170px" prop="isUploadConsumption">
            <!-- <el-input v-model="form.isUploadConsumption" style="width:23%"></el-input> -->
                          <el-switch v-model="form.isUploadConsumption"></el-switch>

          </el-form-item>
          <el-form-item label="拍照积分规则" label-width="170px" prop="photoBonusConfig">
            <quill-editor id="ydg01" ref="text" v-model="form.photoBonusConfig" class="myQuillEditor wd-600"/>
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
import {
  GetBonusConfigByMallID,
  UpdateBonusConfig
} from "@/api/henglong-api";

export default {
  components: {
    QuillEditor
  },
  data() {
    return {
      rules: {
      },
      form: {
        MallID: 0,
        isUploadConsumption: false,
        photoBonusConfig: ""
      },
      options: []
    }
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getConfig();
  },
  methods: {
    saveConfig() {
    //   this.$refs.form.validate(valid => {
    //     if (valid) {
        debugger;
          UpdateBonusConfig(this.form).then(res => {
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
    //     } else {
    //       return false;
    //     }
    //   });
    },
    getConfig() {
      GetBonusConfigByMallID({}).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.form.isUploadConsumption = res.d.data.isUploadConsumption;
            this.form.photoBonusConfig = res.d.data.photoBonusConfig != null?res.d.data.photoBonusConfig : "";

          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.e);
        }
      })
    }

  },
  created() {
    // this.getConfig()
  }

}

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