import Layout from "@/layout";
const demo = [
  {
    path: "/nopurchased",
    component: Layout,
    children: [
      {
        path: "index",
        component: () => import("@/views/auth/nopurchased"),
        meta: { title: "", icon: "list", mall: true, PermissionName: "--" },
      },
    ],
    // hidden: true,
  },
  {
    path: "/noauth",
    component: Layout,
    name:"noauth",
    component: () => import("@/views/auth/noauth"),
  },
  {
    path: "/nonet",
    component: Layout,
    children: [
      {
        path: "index",
        component: () => import("@/views/auth/nonet"),
        meta: { title: "", icon: "list", PermissionName: "--" },
      },
    ],
    // hidden: true,
  },
  {
    path: "/gologin",
    component: () => import("@/views/auth/gologin"),
    meta: { title: "", icon: "list", PermissionName: "--" },
    // hidden: true,
  },
  {
    path: "/mallerror",
    component: () => import("@/views/auth/mallerror"),
    meta: { title: "", icon: "list", PermissionName: "--" },
    // hidden: true,
  },
  {
    path: "/shoperror",
    component: () => import("@/views/auth/shoperror"),
    meta: { title: "", icon: "list", PermissionName: "--" },
    // hidden: true,
  },
  {
    path: "/mallerror",
    component: () => import("@/views/auth/mallerror"),
    meta: { title: "", icon: "list", PermissionName: "--" },
    // hidden: true,
  },
];
export default demo;
