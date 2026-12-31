# Vue开发规范 (304)

## 规则概述

本规范定义了Vue.js开发的编码规范和最佳实践，旨在提高Vue应用的可维护性、可读性和团队协作效率。适用于Vue 2和Vue 3项目。

## 1. 组件规范 ❤️

### 1.1 组件命名

- 组件名必须始终使用大驼峰命名法（PascalCase）
- 组件名应该始终是多个单词组成（≥2个单词），避免与HTML元素冲突
- 文件名使用小写字母加中划线格式（kebab-case）
- 组件的name属性必须与文件名保持一致

```javascript
// 推荐
// UserProfile.vue
export default {
  name: 'UserProfile',
  // ...
}

// 不推荐
// userprofile.vue
export default {
  name: 'userprofile',
  // ...
}
```

### 1.2 组件结构

- 单文件组件必须按照`<template>`、`<script>`、`<style>`的顺序组织
- 使用作用域样式`<style scoped>`，避免全局样式污染
- 组件模板根元素只能有一个

```vue
<template>
  <div class="user-profile">
    <!-- 组件内容 -->
  </div>
</template>

<script>
export default {
  name: 'UserProfile',
  // 组件逻辑
}
</script>

<style scoped>
.user-profile {
  /* 组件样式 */
}
</style>
```

### 1.3 组件复用性

- 保持组件职责单一，避免组件过大
- 提取可复用逻辑为混入（mixins）或组合式函数（composables）
- 复杂组件应该拆分成多个小组件

## 2. Props规范 ❤️

### 2.1 Props定义

- 必须指定props类型
- 必须添加注释说明其用途
- 必须设置required或default，二选一
- 使用camelCase命名，在模板中使用kebab-case

```javascript
// 推荐
props: {
  // 用户级别，用于显示皇冠个数
  userLevel: {
    type: String,
    required: true
  },
  // 用户头像URL
  avatarUrl: {
    type: String,
    default: ''
  }
}

// 不推荐
props: ['userLevel', 'avatarUrl']
```

### 2.2 Props使用原则

- 避免直接修改props，应通过data创建本地副本
- 复杂数据类型使用函数返回默认值

```javascript
// 推荐
props: {
  userConfig: {
    type: Object,
    default: () => ({
      theme: 'light',
      language: 'zh-CN'
    })
  }
}

// 不推荐
props: {
  userConfig: {
    type: Object,
    default: {}
  }
}
```

## 3. 数据规范

### 3.1 组件data

- 组件的data必须是一个函数，返回一个对象
- 避免在data中定义不必要的复杂对象

```javascript
// 推荐
export default {
  data() {
    return {
      userList: [],
      currentPage: 1,
      isLoading: false
    }
  }
}

// 不推荐
export default {
  data: {
    userList: [],
    currentPage: 1
  }
}
```

### 3.2 响应式数据

- 优先使用Vue 3的Composition API（reactive/ref）
- 合理使用计算属性（computed）缓存复杂计算结果
- 避免在模板中编写复杂表达式

```javascript
// 推荐 - Vue 3 Composition API
import { ref, computed } from 'vue'

export default {
  setup() {
    const firstName = ref('')
    const lastName = ref('')
    
    const fullName = computed(() => {
      return `${firstName.value} ${lastName.value}`
    })
    
    return {
      firstName,
      lastName,
      fullName
    }
  }
}
```

## 4. 事件规范

### 4.1 事件命名

- 使用kebab-case命名自定义事件
- 事件名应该清晰表达事件含义
- 避免使用过于通用的事件名

```javascript
// 推荐
this.$emit('user-selected', user)
this.$emit('form-submitted', formData)

// 不推荐
this.$emit('click', user)
this.$emit('submit')
```

### 4.2 事件处理

- 使用v-on指令绑定事件（缩写为@）
- 复杂事件处理函数应该定义在methods中
- 避免在模板中直接编写复杂的事件处理逻辑

```vue
<!-- 推荐 -->
<template>
  <button @click="handleSubmit">提交</button>
</template>

<script>
export default {
  methods: {
    handleSubmit() {
      // 复杂的提交逻辑
      this.validateForm()
      this.submitData()
    }
  }
}
</script>

<!-- 不推荐 -->
<template>
  <button @click="if (form.valid) { submitData(); showSuccess(); }">
    提交
  </button>
</template>
```

## 5. 模板规范 ❤️

### 5.1 模板语法

- 使用双大括号{{ }}进行文本插值
- 避免在模板中使用复杂的JavaScript表达式
- 使用计算属性或方法处理复杂逻辑

```vue
<!-- 推荐 -->
<template>
  <div>
    <p>{{ fullName }}</p>
    <p>{{ formatDate(birthDate) }}</p>
  </div>
</template>

<!-- 不推荐 -->
<template>
  <div>
    <p>{{ firstName + ' ' + lastName }}</p>
    <p>{{ birthDate.getFullYear() + '-' + (birthDate.getMonth() + 1) + '-' + birthDate.getDate() }}</p>
  </div>
</template>
```

### 5.2 条件渲染

- 使用v-if进行条件渲染，v-show用于频繁切换的场景
- 避免在同一元素上同时使用v-if和v-for

```vue
<!-- 推荐 -->
<template>
  <div v-if="userList.length > 0">
    <user-item 
      v-for="user in userList" 
      :key="user.id"
      :user="user"
    />
  </div>
  <div v-else>
    暂无数据
  </div>
</template>

<!-- 不推荐 -->
<template>
  <user-item 
    v-for="user in userList" 
    v-if="user.isActive"
    :key="user.id"
    :user="user"
  />
</template>
```

### 5.3 列表渲染

- 必须为v-for添加key属性
- key值应该是唯一且稳定的标识符
- 不涉及增删的列表可以使用index作为key

```vue
<!-- 推荐 -->
<template>
  <ul>
    <li v-for="item in itemList" :key="item.id">
      {{ item.name }}
    </li>
  </ul>
</template>

<!-- 不推荐 -->
<template>
  <ul>
    <li v-for="item in itemList">
      {{ item.name }}
    </li>
  </ul>
</template>
```

## 6. 样式规范

### 6.1 作用域样式

- 必须使用scoped属性限制样式作用域
- 避免使用全局样式，除非是必要的全局样式

```vue
<!-- 推荐 -->
<style scoped>
.user-profile {
  padding: 20px;
}

.user-avatar {
  width: 80px;
  height: 80px;
  border-radius: 50%;
}
</style>
```

### 6.2 样式命名

- 使用BEM命名规范（Block-Element-Modifier）
- 类名应该反映组件的用途而非外观

```css
/* 推荐 */
.user-profile {}
.user-profile__header {}
.user-profile__avatar {}
.user-profile--large {}

/* 不推荐 */
.red-text {}
.big-avatar {}
.user-profile-wrapper {}
```

## 7. 生命周期规范

### 7.1 生命周期顺序

- 按照生命周期顺序组织代码：created -> mounted -> updated -> destroyed
- Vue 3中按照：setup -> onMounted -> onUpdated -> onUnmounted

```javascript
// 推荐 - Vue 2
export default {
  created() {
    // 初始化数据
  },
  mounted() {
    // DOM操作
  },
  updated() {
    // 数据更新后
  },
  destroyed() {
    // 清理工作
  }
}

// 推荐 - Vue 3
import { onMounted, onUpdated, onUnmounted } from 'vue'

export default {
  setup() {
    // 组合式逻辑
    
    onMounted(() => {
      // DOM操作
    })
    
    onUpdated(() => {
      // 数据更新后
    })
    
    onUnmounted(() => {
      // 清理工作
    })
  }
}
```

### 7.2 异步操作

- 在created或mounted钩子中进行异步数据获取
- 正确处理异步操作的错误

```javascript
// 推荐
export default {
  async created() {
    try {
      await this.fetchUserData()
    } catch (error) {
      console.error('获取用户数据失败:', error)
      this.showErrorMessage('获取用户数据失败')
    }
  },
  
  methods: {
    async fetchUserData() {
      const response = await api.getUserList()
      this.userList = response.data
    }
  }
}
```

## 8. 路由规范

### 8.1 路由命名

- name属性使用PascalCase命名
- path使用kebab-case命名
- 保持路由名称与组件名称一致

```javascript
// 推荐
const routes = [
  {
    path: '/user-profile',
    name: 'UserProfile',
    component: () => import('@/views/UserProfile.vue')
  },
  {
    path: '/user-list',
    name: 'UserList',
    component: () => import('@/views/UserList.vue')
  }
]

// 不推荐
const routes = [
  {
    path: '/userProfile',
    name: 'user-profile',
    component: UserProfile
  }
]
```

### 8.2 路由组织

- 按功能模块组织路由
- 使用嵌套路由组织相关页面

```javascript
// 推荐
const routes = [
  {
    path: '/user',
    component: UserLayout,
    children: [
      {
        path: 'profile',
        name: 'UserProfile',
        component: () => import('@/views/user/Profile.vue')
      },
      {
        path: 'settings',
        name: 'UserSettings',
        component: () => import('@/views/user/Settings.vue')
      }
    ]
  }
]
```

## 9. 状态管理规范

### 9.1 Vuex规范

- 使用模块化组织store
- mutations必须是同步函数
- actions处理异步操作
- getters用于派生状态

```javascript
// 推荐
const userModule = {
  namespaced: true,
  
  state: () => ({
    userList: [],
    currentUser: null
  }),
  
  mutations: {
    SET_USER_LIST(state, userList) {
      state.userList = userList
    },
    SET_CURRENT_USER(state, user) {
      state.currentUser = user
    }
  },
  
  actions: {
    async fetchUserList({ commit }) {
      try {
        const response = await api.getUserList()
        commit('SET_USER_LIST', response.data)
      } catch (error) {
        console.error('获取用户列表失败:', error)
        throw error
      }
    }
  },
  
  getters: {
    activeUsers: state => state.userList.filter(user => user.isActive),
    userCount: state => state.userList.length
  }
}
```

### 9.2 Pinia规范（Vue 3）

- 使用组合式API风格
- 合理组织store文件结构
- 使用setup store语法

```javascript
// 推荐
import { defineStore } from 'pinia'
import { ref, computed } from 'vue'

export const useUserStore = defineStore('user', () => {
  const userList = ref([])
  const currentUser = ref(null)
  
  const activeUsers = computed(() => 
    userList.value.filter(user => user.isActive)
  )
  
  const userCount = computed(() => userList.value.length)
  
  async function fetchUserList() {
    try {
      const response = await api.getUserList()
      userList.value = response.data
    } catch (error) {
      console.error('获取用户列表失败:', error)
      throw error
    }
  }
  
  return {
    userList,
    currentUser,
    activeUsers,
    userCount,
    fetchUserList
  }
})
```

## 10. 性能优化规范

### 10.1 组件优化

- 使用v-show替代v-if进行频繁切换
- 合理使用keep-alive缓存组件
- 使用异步组件进行代码分割

```javascript
// 推荐
const AsyncUserProfile = () => import('@/components/UserProfile.vue')

export default {
  components: {
    UserProfile: AsyncUserProfile
  }
}
```

### 10.2 响应式优化

- 避免在data中定义深层嵌套的复杂对象
- 使用shallowRef或shallowReactive减少响应式开销
- 合理使用计算属性缓存计算结果

```javascript
// 推荐
import { shallowRef, computed } from 'vue'

export default {
  setup() {
    const largeList = shallowRef([])
    
    const displayList = computed(() => {
      return largeList.value.slice(0, 10)
    })
    
    return {
      largeList,
      displayList
    }
  }
}
```

## 11. 错误处理规范

### 11.1 组件错误处理

- 使用errorCaptured钩子捕获子组件错误
- 设置全局错误处理机制
- 提供友好的错误提示

```javascript
// 推荐
export default {
  errorCaptured(error, component, info) {
    console.error('组件错误:', error)
    console.error('错误组件:', component)
    console.error('错误信息:', info)
    
    // 显示用户友好的错误提示
    this.showErrorMessage('组件加载失败，请刷新页面重试')
    
    // 返回false阻止错误继续向上传播
    return false
  }
}
```

### 11.2 异步错误处理

- 使用try-catch处理异步操作
- 提供错误边界组件
- 记录错误日志

```javascript
// 推荐
export default {
  methods: {
    async handleAsyncOperation() {
      try {
        await this.fetchData()
        await this.processData()
      } catch (error) {
        console.error('异步操作失败:', error)
        this.handleError(error)
      }
    },
    
    handleError(error) {
      // 统一的错误处理逻辑
      if (error.code === 'NETWORK_ERROR') {
        this.showNetworkError()
      } else {
        this.showGenericError()
      }
    }
  }
}
```

## 12. 测试规范

### 12.1 组件测试

- 为复杂组件编写单元测试
- 测试组件的props、事件和状态
- 使用Vue Test Utils进行组件测试

```javascript
// 推荐
import { mount } from '@vue/test-utils'
import UserProfile from '@/components/UserProfile.vue'

describe('UserProfile', () => {
  it('正确渲染用户信息', () => {
    const wrapper = mount(UserProfile, {
      props: {
        user: {
          name: '张三',
          age: 25
        }
      }
    })
    
    expect(wrapper.text()).toContain('张三')
    expect(wrapper.text()).toContain('25岁')
  })
  
  it('触发用户选择事件', async () => {
    const wrapper = mount(UserProfile, {
      props: {
        user: { id: 1, name: '张三' }
      }
    })
    
    await wrapper.find('button').trigger('click')
    
    expect(wrapper.emitted('user-selected')).toBeTruthy()
    expect(wrapper.emitted('user-selected')[0]).toEqual([{ id: 1, name: '张三' }])
  })
})
```

## 13. 代码组织规范

### 13.1 文件结构

```
src/
├── components/          # 公共组件
│   ├── common/         # 通用组件
│   ├── business/       # 业务组件
│   └── layout/         # 布局组件
├── views/              # 页面组件
│   ├── user/          # 用户相关页面
│   ├── product/       # 产品相关页面
│   └── ...
├── router/             # 路由配置
├── store/              # 状态管理
│   ├── modules/       # 状态模块
│   └── index.js       # 主store文件
├── api/                # API接口
├── utils/              # 工具函数
├── assets/             # 静态资源
├── styles/             # 全局样式
└── main.js            # 入口文件
```

### 13.2 导入顺序

- 先导入Vue相关库
- 再导入第三方库
- 然后导入内部模块
- 最后导入相对路径的模块

```javascript
// 推荐
import { ref, computed } from 'vue'
import { useStore } from 'vuex'
import axios from 'axios'

import { formatDate } from '@/utils/date'
import { userApi } from '@/api/user'
import UserAvatar from '@/components/UserAvatar.vue'

// 本地导入
import localConfig from './config'
import UserProfile from './UserProfile.vue'
```

这个Vue规范涵盖了Vue开发的各个方面，包括组件设计、数据管理、事件处理、性能优化等，可以帮助团队编写高质量的Vue代码。