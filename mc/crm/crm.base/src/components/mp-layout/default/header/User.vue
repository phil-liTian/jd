<template>
  <div
    :class="`${prefixCls}`"
    v-if="userInfo.NickName || userInfo.Name"
  >
    <el-popover
      :width="240"
      :show-arrow="false"
      :popper-style="{ padding: 0, boxShadow: '0 1px 3px rgba(0,0,0,.2)' }"
    >
      <template #reference>
        <div class="avatar-wrapper">
          <img
            class="user-avatar"
            :src="userInfo.Avatar || avatar"
            alt=""
          />
          <span class="user-name">{{ userInfo.NickName || userInfo.Name }}</span>

          <span class="iconfont icon-jiantou"></span>
        </div>
      </template>

      <div class="user-drop-list">
        <a :href="`${passwordUrl}/Account/Info`">个人信息</a>
        <a :href="`${passwordUrl}/Account/Password`">修改密码</a>
        <a
          :href="signoutUrl"
          class="logout"
          >退出登录</a
        >
      </div>
    </el-popover>
  </div>
</template>

<script setup>
  import { propTypes } from '@/utils/propTypes';
  import { useDesign } from '@hooks/web/useDesign';
  import avatar from '../../../../assets/avatar.png';
  import { computed } from 'vue';
  import config from '@/utils/config';

  const props = defineProps({
    userInfo: propTypes.object.def({}),
    passwordUrl: propTypes.string.def(config.passwordUrl),
    signoutUrl: propTypes.string.def(config.logoutUrl),
  });
  const { prefixCls } = useDesign('header-user');

  const signoutUrl = computed(() => {
    return `${props.signoutUrl}?callbackUrl=${location.href}`;
  });
</script>

<style scoped lang="less">
  @import '@/design/var/index.less';
  @prefix-cls: ~'@{namespace}-header-user';
  .@{prefix-cls} {
    margin-left: auto;

    .avatar-wrapper {
      display: flex;
      align-items: center;

      .user-avatar {
        cursor: pointer;
        width: 30px;
        height: 30px;
        vertical-align: middle;
        border-radius: 15px;
      }

      .jd-icon-caret-bottom {
        cursor: pointer;
        position: absolute;
        right: -20px;
        top: 20px;
        font-size: 12px;
      }
      .user-name {
        margin-left: 6px;
        margin-right: 6px;
        font-size: 16px;
      }
      .iconfont {
        transform: rotate(90deg);
        font-size: 16px;
        transition: transform 0.3s;
      }

      &:hover {
        .iconfont {
          transform: rotate(270deg);
        }
      }
    }
  }

  .user-drop-list {
    display: flex;
    flex-direction: column;
    align-items: center;
    padding-top: 15px;

    > a {
      display: inline-block;
      height: 30px;
      width: 100%;
      padding-left: 12px;
      line-height: 30px;
      font-size: 16px;
      cursor: pointer;
      color: #333;
      text-decoration: none;
      &:hover {
        background-color: #f5f5f5;
      }
    }

    .logout {
      width: 100%;
      height: 36px;
      line-height: 36px;
      margin-top: 15px;
      color: #ff6a00;
      background-color: #f5f5f5;
      text-align: center;
      cursor: pointer;
      font-size: 15px;
    }
  }
</style>
