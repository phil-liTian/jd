/*
 * @Author: phil
 * @Date: 2025-06-23 18:33:29
 */
import { createSlice } from '@reduxjs/toolkit';
import { type UserState } from '@i/user/user';
import { getGlobalState } from '@u/getGlobal';

const initialState: UserState = {
  ...getGlobalState(),
  locale: 'zh_CN',
  logged: localStorage.getItem('t') ? true : false, // 判断是否登录，t为token
};

const userSlice = createSlice({
  name: 'user',
  initialState,
  reducers: {},
});

export default userSlice.reducer;
