<template>
  <div class="app-container">

    <el-form ref="formlist" :rules="rules" :model="list">
      <el-form-item label="当前密码" prop="psw">
        <el-input
          v-clearEmoij
          v-model="list.psw"
          :type="isPwd ? 'password' : 'text'"
          placeholder="请输入8-30位的原始密码"
          maxlength="30"
          minlength="8"
          auto-complete="off"
        >
          <template v-slot:append>
            <i :class="isPwd ? 'iconfont icon-iconzidingyi-29' : 'iconfont icon-iconzidingyi-28'" class="cursor-pointer" @click="isPwd = !isPwd" />
          </template>
        </el-input>
      </el-form-item>
      <el-form-item label="新密码" prop="newpsw">
        <!--        <div class="el-form-newpsw-input">-->

        <!--        </div>-->
        <el-input
          v-model="list.newpsw"
          :type="isPwd ? 'password' : 'text'"
          placeholder="请输入8-30位的新密码"
          maxlength="30"
          minlength="8"
          @input="inputData"
          onkeyup="value=value.replace(/\s+/g,'')">
          <template v-slot:append>
            <i :class="isPwd ? 'iconfont icon-iconzidingyi-29' : 'iconfont icon-iconzidingyi-28'" class="cursor-pointer" @click="isPwd = !isPwd" />
          </template>
        </el-input>
        <div class="the-rate-body">
          <div class="the-rate-body-show" :style="{ '--border-color': borderColor }">
            <el-rate
              v-model="strengthLevel"
              :icons="icons"
              :max="3"
              disabled
              :text-color="borderColor"
              disabled-void-icon="SemiSelect"
              :void-icon="'SemiSelect'"
              size="Large"
              :colors="{ 1: '#ec3701', 2: '#f78115', 3: '#6ba001' }"
            />
          </div>
          <div class="the-rate-hite" :style="{ '--border-color': borderColor }">
            {{ strengthLevel === 1 ? '强度低' : strengthLevel === 2 ? '强度中' : strengthLevel === 3 ? '强度高' : '强度' }}
          </div>
        </div>
      </el-form-item>
      <el-form-item label="确认新密码" prop="checkpsw">
        <el-input
          v-clearEmoij
          v-model="list.checkpsw"
          :type="isPwd ? 'password' : 'text'"
          placeholder="请再次输入新密码"
          maxlength="30"
          minlength="8">
          <template v-slot:append>
            <i :class="isPwd ? 'iconfont icon-iconzidingyi-29' : 'iconfont icon-iconzidingyi-28'" class="cursor-pointer" @click="isPwd = !isPwd" />
          </template>
        </el-input>
      </el-form-item>
    </el-form>
    <div class="op-container">
      <el-button @click="handleCancel" style="margin-left: 25%;">重置</el-button>
      <el-button type="primary" v-debounce @click="create">确认修改</el-button>
    </div>
  </div>
</template>

<style scoped>
.app-container {
  padding-bottom: 50px !important;
}

.el-form-newpsw-input {
  width: 100%;
  display: flex;
  flex-direction: column;
  align-items: flex-start;
  margin-left: 15px
}

/deep/ .el-form-item__content {
  display: block;
}

.el-form {
  width: 50%;
  margin: 50px auto 0;
}

.el-form > > > .el-form-item__label {
  width: 100px;
}

.el-input {
  width: 50%;
}

.op-container {
  width: 50%;
  margin: 50px auto 0;
}

.the-rate-body {
  display: flex;
  justify-content: flex-start;
  height: 30px;
  align-items: center;
  width: auto;
}

/deep/ .el-form-item__label {
  width: 150px;
}

.the-rate-body-show {
  border: 2px solid var(--border-color);
  height: 10px;
  display: flex;
  align-items: center;
  border-radius: 5px;
  padding-left: 10px;
}

.the-rate-hite {
  font-size: 15px;
  margin: 0 10px;
  color: var(--border-color);
}
</style>

<script>

import { changePassword } from '@/api/config';
import { SemiSelect } from '@element-plus/icons-vue';

export default {
  name: 'Records',
  components: {},
  filters: {},
  data() {
    const checkValue = (rule, value, callback) => {
      if (this.list.checkpsw === '') {
        callback(new Error('确认新密码不能为空！'));
      }
      if (this.list.newpsw !== this.list.checkpsw) {
        callback(new Error('两次输入的密码不一致！请重新输入！'));
      }
      callback();
    };
    const checkValueNewpsw = (rule, value, callback) => {
      if (this.list.newpsw === '') {
        callback(new Error('新密码不能为空！'));
      }
      if (this.strengthLevel <= 1) {
        callback(new Error('密码强度低！'));
      }
      callback();
    };
    return {
      list: {
        psw: '',
        newpsw: '',
        checkpsw: '',
      },
      isPwd: true,
      btnStatus: false,
      rules: {
        psw: [{
          required: true,
          message: '当前密码不能为空',
          trigger: 'blur',
        }],
        newpsw: [{
          required: true,
          validator: checkValueNewpsw,
          trigger: 'blur',
        }],
        checkpsw: [{
          required: true,
          validator: checkValue,
          trigger: 'blur',
        }],
      },
      strengthLevel: 0,
      borderColor: '#ccc',
      icons: [SemiSelect, SemiSelect, SemiSelect],
    };
  },
  created() {
  },
  methods: {
    savePassword() {
      const list = {
        oldPassword: this.list.psw,
        newPassword: this.list.newpsw,
      };
      changePassword(list)
        .then((response) => {
          this.btnStatus = false;
          ElMessageBox.alert('密码修改成功，请重新登录', '提示', {
            confirmButtonText: '确定',
            showClose: false,
            callback: (action) => {
              localStorage.removeItem('token');
              this.$router.push({ path: '/login' });
            },
          });
        })
        .catch((response) => {
          this.btnStatus = false;
          if (response.data.errno < 501 || response.data.errno > 506) {
            ElMessage.error({
              title: '失败',
              message: response.data.errmsg,
            });
          }
        });
    },

    inputData() {
      const tempStr = this.list.newpsw.toString().replace(/\s+/g, '');
      const filter = /^[A-Za-z0-9\s\`\~\@\-\+\!\#\$\%\^\&\*\(\)\_\[\]{\}\\\|\;\'\'\:\"\"\,\.\/\<\>\?]+$/;
      if (tempStr && !filter.test(tempStr)) {
        ElMessage.warning({
          message: '密码中不能包含汉字或中文字符',
        });
        this.list.newpsw = '';
        return;
      }
      const regexHeight = new RegExp('(?=.*[0-9])(?=.*[A-Z])(?=.*[a-z])(?=.*[^a-zA-Z0-9]).{8,30}');
      const regexCenter = new RegExp('(?=.*[0-9])(?=.*[a-zA-Z])(?=.*[^a-zA-Z0-9]).{8,30}');
      const regex = new RegExp('(?=.*[0-9])(?=.*[a-zA-Z]).{8,30}');
      const regex2 = new RegExp('(?=.*[0-9]).{8,30}');
      const regex3 = new RegExp('(?=.*[a-zA-Z]).{8,30}');
      if (tempStr.length >= 8) {
        if (regexHeight.test(tempStr)) {
          this.borderColor = '#6ba001';
          this.strengthLevel = 3;
          return;
        }
        if (regexCenter.test(tempStr)) {
          this.borderColor = '#f78115';
          this.strengthLevel = 2;
          return;
        }
        if (regex.test(tempStr) || regex2.test(tempStr) || regex3.test(tempStr)) {
          this.borderColor = '#ec3701';
          this.strengthLevel = 1;
        }
      } else {
        this.borderColor = '#ccc';
        this.strengthLevel = 0;
      }
    },

    handleCancel() {
      this.list = {
        psw: '',
        newpsw: '',
        checkpsw: '',
      };
    },
    create() {
      this.$refs.formlist.validate((valid) => {
        console.log('valid', valid);
        if (valid) {
          this.savePassword();
        }
      });
      // this.$refs.formlist.validate((valid) => {
      //   console.log(valid);
      //   if (valid) {
      //     this.savePassword();
      //   }
      // });
    },
  },
};
</script>
