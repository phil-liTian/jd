<template>
  <div class="login">
    <div class="container">
      <div class="left">
        <img alt="" src="@/assets/svgs/login-box-bg.svg" />
        <div class="left-text">
          <div>湖北交投，欢迎光临</div>
        </div>
      </div>
      <div class="right">
        <el-form :model="ruleForm" ref="ruleFormRef" class="login-form" auto-complete="on" label-position="left" :rules="rules">
          <div class="login-title">交投后台管理系统</div>
          <el-form-item prop="username" class="margint20">
            <el-input size="large" v-clearEmoij maxlength="30" v-model.trim="ruleForm.username" placeholder="账号" name="name">
              <template #prepend>
                <el-icon size="18">
                  <User />
                </el-icon>
              </template>
            </el-input>
          </el-form-item>
          <el-form-item prop="password">
            <el-input v-clearEmoij maxlength="30" v-model.trim="ruleForm.password" type="password" size="large" placeholder="密码" show-password>
              <template #prepend>
                <el-icon size="18">
                  <Lock />
                </el-icon>
              </template>
            </el-input>
          </el-form-item>
          <div class="login-operation">
            <el-button
              :loading="loading"
              type="primary"
              class="btn"
              @click="submit(ruleFormRef)">登录
            </el-button>
          </div>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import CacheUtils from '@/utils/cache';
import { useUserStore } from '@/store/user';
import { loginByUsername } from '@/api/login';
import { FormInstance } from 'element-plus';
import { ref, reactive } from 'vue';
import { Lock, User, UserFilled } from '@element-plus/icons-vue';

import CryptoJS from 'crypto-js';

const userStore = useUserStore();

interface RuleForm {
  username: string;
  password: string;
}

const loginForm = ref({
  username: '',
  password: '',
});
const loading = ref(false);
const passwordType = ref(true);
const router = useRouter();
const menu: any = ref([]);
const ruleFormRef = ref<FormInstance>();
const ruleForm = reactive<RuleForm>({
  username: '',
  password: '',
});

const rules = reactive({
  username: [
    {
      required: true,
      message: '账号为必填项',
      trigger: 'blur',
    },
  ],
  password: [
    {
      required: true,
      message: '密码为必填项',
      trigger: 'blur',
    },
  ],
});

const showPwd = () => passwordType.value = !passwordType.value;

const submit = async (formEl: FormInstance | undefined) => {
  if (!formEl) return;
  formEl.validate(async (valid, fields) => {
    if (valid) {
      await userStore.logout();
      loading.value = true;
      try {
        const plaintext = ruleForm.password;
        const key = '30313233343536373839616263646566';
        const cipher = CryptoJS.AES.encrypt(plaintext, CryptoJS.enc.Hex.parse(key), {
          mode: CryptoJS.mode.ECB,
          padding: CryptoJS.pad.Pkcs7, // 使用PKCS7填充方式
        });
        const ciphertextParams = cipher.toString();

        // 登录
        const res = await loginByUsername(ruleForm.username, ciphertextParams);
        ElMessage.success('登录成功');
        CacheUtils.setItem('token', res.data.data.token);
        const {
          id,
          nickName,
          deptId = '',
          deptName = '',
        } = res.data.data.adminInfo;
        userStore.user.name = nickName;
        userStore.user.deptId = deptId;
        userStore.user.deptName = deptName;
        userStore.user.id = id;
        router.push('/home');
      } catch (err: any) {
        loading.value = false;
        ElMessage.error(err.data.errmsg);
      }
    }
  });
};

const token = localStorage.getItem('token');
// 清除登录状态;
token && userStore.logout();
</script>

<style lang="scss" scoped>
$cursor: #647a86;
$bg: #fff;
$dark_gray: #889aa4;
$light_gray: #fff;

@supports (-webkit-mask: none) and (not (cater-color: $cursor)) {
  .login {
    position: relative;
    height: 100vh;
    min-width: 1280px;

    :deep(.el-input-group__prepend) {
      background-color: white;
      padding: 0 10px;
    }

    :deep(input:-internal-autofill-previewed),
    :deep(input:-internal-autofill-selected) {
      transition: background-color 5000s ease-out 0.5s;
    }

    .switch {
      position: absolute;
      right: 10px;
      top: 10px;
    }

    &::before {
      position: absolute;
      top: 0;
      left: 0;
      width: 100%;
      height: 100%;
      background-image: var(--lz-login-bg);
      background-position: 100%;
      background-repeat: no-repeat;
      background-size: auto 100%;
      margin-left: -48%;
      content: '';
      z-index: -1;

    }

    .container {
      margin: 0 10%;
      height: 100vh;
      display: flex;

      .left {
        flex: 1;
        padding-left: 2%;
        overflow: hidden;
        display: flex;
        justify-content: center;
        flex-direction: column;

        img {
          width: 50%;
          margin-top: -4rem;
          margin-bottom: 3.5rem;
        }

        &-text {
          color: white;
          font-size: 1.8rem;
          font-weight: bold;
        }
      }

      .right {
        flex: 1;
        padding-right: 2%;
        display: flex;
        align-items: center;

        .login-form {
          width: 450px;
          max-width: 100%;
          position: relative;
          margin-left: 5rem;

          &-item {
            border: 1px solid var(--el-border-color);

            &:focus-within {
              border: 1px solid var(--el-color-primary);
            }
          }

          .login-title {
            text-align: center;
            font-size: 2rem;
            margin-bottom: 30px;
            font-weight: bold;
          }
        }

        .login-operation {
          display: flex;
          flex-direction: column;
          justify-content: center;
          align-items: center;
        }

        .svg-container {
          padding: 6px 5px 6px 15px;
          color: $dark_gray;
          vertical-align: middle;
          width: 30px;
          display: inline-block;
        }

        .title-container {
          position: relative;

          .title {
            font-size: 26px;
            color: $cursor;
            margin: 0px auto 40px auto;
            text-align: center;
            font-weight: bold;
          }
        }

        .show-pwd {
          position: absolute;
          right: 10px;
          top: 7px;
          font-size: 16px;
          color: $dark_gray;
          cursor: pointer;
          user-select: none;
        }

        .btn {
          width: 100%;
          margin-bottom: 30px;
          background: #1c50ab !important;
          height: 40px;
          font-size: 12px;
        }

        input {
          width: 80%;
          background: transparent !important;
          border: none;
          -webkit-appearance: none;
          border-radius: 0px;
          padding: 12px 5px 12px 15px;
          color: $cursor;
          caret-color: $cursor;
          box-shadow: none;
          outline: none;
        }
      }
    }
  }
}

</style>
