import Vue from "vue";
import Router from "vue-router";
import Home from "./views/Home.vue";

Vue.use(Router);

export default new Router({
  routes: [
    {
      path: "/",
      name: "home",
      component: Home
    },
    {
      path: "/setting/parklist",
      name: "parklist",
      component: () => import("./views/Setting/ParkList")
    },
    {
      path: "/setting/addpark/:id",
      name: "editpark",
      component: () => import("./views/Setting/AddPark")
    },
    {
      path: "/setting/addpark",
      name: "addpark",
      component: () => import("./views/Setting/AddPark")
    },
    {
      path: "/setting/addparksupplier/:id",
      name: "editparksupplier",
      component: () => import("./views/Setting/AddParkSupplier")
    },
    {
      path: "/setting/addparksupplier",
      name: "addparksupplier",
      component: () => import("./views/Setting/AddParkSupplier")
    },
    {
      path: "/setting/parksupplierlist",
      name: "parksupplierlist",
      component: () => import("./views/Setting/ParkSupplierList")
    },
    {
      path: "/about",
      name: "about",
      // route level code-splitting
      // this generates a separate chunk (about.[hash].js) for this route
      // which is lazy-loaded when the route is visited.
      component: () =>
        import(/* webpackChunkName: "about" */ "./views/About.vue")
    },
    {
      path: "/map",
      name: "map",
      component: () =>
        import("./views/Map.vue")

    },
    {
      path: "/test",
      name: "test",
      component: () =>
        import("./views/Test.vue")
    }
  ]
});
