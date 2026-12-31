/*
 * @Author: phil
 * @Date: 2025-10-22 17:55:42
 */
import { defHttp } from "@/http";
import dayjs from "dayjs";

// 用户列表接口
export interface UserItem {
  id: number;
  name: string;
  age: number;
  email: string;
  status: string;
  createTime: string;
}

export interface UserListResponse {
  code: number;
  message: string;
  result: {
    list: UserItem[];
    total: number;
  };
}

// 获取用户列表
export const getUserList = (data = {}) => {
  return defHttp.post<UserListResponse>(
    {
      url: "/api/user/list",
      params: { a: 2, b: 2, date: { a: dayjs() }, ...data },
    }
    // { isReturnNativeResponse: true }
  );
};
