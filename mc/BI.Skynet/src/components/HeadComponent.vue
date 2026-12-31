<template>
  <div class="headComp dis_flex">
    <div class="logo dis_flex_center">
      <a class="dis_flex_center" target="_self">
        <img src="@/assets/images/eyelogo.png" alt="" />
      </a>
    </div>
    <div class="name dis_flex">
      <el-icon class="color_333" size="20" @click="openLeft">
        <Expand v-if="closecheck" />
        <Fold v-else />
      </el-icon>
      <!-- <h3>数据治理平台</h3> -->
    </div>
    <div class="changespace">
      <div class="spac_flex">
        <h3>{{ project }}</h3>
      </div>
    </div>
    <div class="head-r">
      <ul class="dis_flex">
        <li class="user">
          <el-dropdown trigger="click">
            <div class="el-dropdown-link dis_flex">
              <span v-if="user != null">{{ user.name }}</span>
              <el-icon size="14" class="color_333">
                <ArrowDown />
              </el-icon>
            </div>
            <template #dropdown>
              <el-dropdown-menu>
                <el-dropdown-item><a :href="changepwd">修改密码</a></el-dropdown-item>
                <el-dropdown-item @click="signout"><a>退出</a></el-dropdown-item>
              </el-dropdown-menu>
            </template>
          </el-dropdown>
        </li>
      </ul>
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref, toRefs } from 'vue'
import { removeToken } from '@/utils/auth'
import { mapState } from 'vuex'
import BI_config from '@/utils/config'
import { useRoute, useRouter } from 'vue-router'
export default defineComponent({
  name: 'Head',
  props: ['closeLeft'],
  computed: {
    ...mapState({
      user: (state: any) => state.user,
    }),
  },
  setup(props, context) {
    const _BI_config: any = BI_config
    const changepwd = _BI_config.accountEditpwd

    const signout = () => {
      removeToken()
      location.reload()
    }

    const itemKey = ref(0)
    const handleSelect = (item: any) => {}

    let { closeLeft } = toRefs(props)
    let closecheck = ref()
    const openLeft = () => {
      closecheck.value = !closecheck.value
      context.emit('checkMenu', closecheck.value)
    }
    const route = useRoute()
    let source = route.params.source || 'bi'
    let projects = [{ code: 'bi', name: '云BI项目' }]
    if (window.location.host.includes('.net')) {
      projects = [
        { code: 'bi', name: '云BI项目' },
        { code: 'ob', name: '观星台项目' },
      ]
    }
    let project = projects.find((x) => x.code.toLowerCase() == source.toLocaleString())?.name
    const switchProject = (code: string) => {
      window.location.href = `/${code}`
    }
    return {
      switchProject,
      projects,
      changepwd,
      project,
      signout,
      itemKey,
      handleSelect,
      openLeft,
      closecheck,
    }
  },
})
</script>

<style lang="scss" scoped>
.headComp {
  width: 100%;
  min-width: 1400px;
  height: 60px;
  background: #fff;
  position: fixed;
  z-index: 99;
  color: #fff;
  .logo {
    float: left;
    width: 250px;
    height: 60px;
    background: #5f99ff;
    transition: 0.3s ease-in-out;
    a {
      width: 100%;
      height: 100%;
      img {
        height: 100%;
      }
    }
  }
  .name {
    color: #333;
    font-size: 20px;
    margin-left: 15px;
    z-index: 2;
    span {
      margin-right: 10px;
      margin-top: 4px;
      cursor: pointer;
    }
    h3 {
      font-weight: bold;
      font-size: 20px;
    }
  }
  .head-r {
    position: absolute;
    right: 0;
    height: 60px;
    padding-right: 15px;
    ul {
      height: 100%;
      li {
        margin: 0 10px;
        font-size: 14px;
        cursor: pointer;
        &.user {
          img {
            width: 24px;
            height: 24px;
            border-radius: 12px;
            background: #a6dbff;
            margin-right: 5px;
          }
          .el-dropdown-link {
            span {
              display: inline-block;
              max-width: 110px;
              overflow: hidden;
              text-overflow: ellipsis;
              white-space: nowrap;
            }
          }
        }
        > a {
          color: #444;
        }
        .iconfont {
          font-size: 18px;
        }
      }
    }
  }
}
.changespace {
  display: inline-block;
  margin-left: 10px;
  .spac_flex {
    display: flex;
    margin-right: 10px;
    h3 {
      font-size: 20px;
      line-height: 32px;
      color: #303133;
    }
    a {
      margin-top: 6px;
      padding-left: 2px;
      cursor: pointer;
    }
  }
}
.p_div {
  cursor: pointer;
  margin-top: 8px;
  &:hover {
    color: #5f99ff;
  }
}
</style>
