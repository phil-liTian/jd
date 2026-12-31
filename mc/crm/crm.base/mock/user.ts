/*
 * @Author: phil
 * @Date: 2025-10-22 17:42:37
 */
import { MockMethod } from "vite-plugin-mock";

// 用户列表接口
const userMocks: MockMethod[] = [
  {
    url: "/api/user/list",
    method: "post",
    timeout: 1000,
    response: () => {
      const users = Array.from({ length: 10 }, (_, index) => {
        const id = index + 1;
        return {
          id,
          name: `用户${id}`,
          age: Math.floor(Math.random() * 50) + 18,
          email: `user${id}@example.com`,
          status: Math.random() > 0.5 ? "active" : "inactive",
          createTime: new Date(
            Date.now() - Math.random() * 365 * 24 * 60 * 60 * 1000
          ).toISOString(),
        };
      });

      return {
        code: 200,
        m: 1,
        d: {
          data: users,
          totalCount: users.length,
        },
      };
    },
  },
];

export default userMocks;
