import Layout from "@/layout";
const game = [
  {
    path: "/a/commpage",
    component: Layout,
    children: [
      {
        path: "game",
        component: () => import("@/views/game/gamelist"),
        meta: { title: "", icon: "" }
      }
    ]
  }
];
export default game;
