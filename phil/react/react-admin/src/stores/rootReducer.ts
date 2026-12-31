/*
 * @Author: phil
 * @Date: 2025-06-23 18:42:03
 */
import { combineReducers } from '@reduxjs/toolkit';
import userReducer from './user.store';

const rootReducer = combineReducers({
  user: userReducer,
});

export default rootReducer;
