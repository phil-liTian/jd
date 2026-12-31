<template>
  <div class="main-app">
    <nav>
      <router-link to="/">主页</router-link> |
      <router-link to="/sub-vue">子应用</router-link>
    </nav>
    <router-view></router-view>
  </div>
</template>

<style>
.main-app {
  font-family: Arial, sans-serif;
  padding: 20px;
}

nav {
  padding: 20px 0;
  border-bottom: 1px solid #ddd;
}

nav a {
  margin: 0 10px;
  color: #2c3e50;
  text-decoration: none;
}

nav a.router-link-active {
  color: #42b983;
}
</style>