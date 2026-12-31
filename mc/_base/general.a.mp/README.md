# Vue 3 + TypeScript + Vite

<!-- 注意事项 -->

# 1.新增功能直接在src/views 下添加项目会自动生成路由 跳转时候使用openNewPage(url,user_Router) url 为https://m.mallcoo.cn/m/buttler/xxxx主要是适配在app 中的跳转

# 2.新增模块后需要在store/permision 新增自己项目的siteid 便于权限查找

# 3.权限配置在page.ts 中 这里相当于meta 可配置标题权限等

# 4.所有uitls 中方法，api下的api，以及src下的组件，以及安装的vant/nutui (showToast showLoadingToast 除外)无需引用直接可使用

# 5.引入了Micro_app 基座 使用route 跳转页面时候最后使用route.push({name:'',query})，使用route.push({path:'',query})跳转会有问题
